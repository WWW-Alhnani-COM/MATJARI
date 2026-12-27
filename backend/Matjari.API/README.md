# API Host

The ASP.NET Core API currently exposes:
- `GET /health/live`: process liveness only.
- `GET /api/v1/system/info`: non-sensitive service metadata.
- `GET /api/v1/auth/csrf`: issues an antiforgery request token.
- `POST /api/v1/auth/register`: creates an account and opaque server-side session.
- `POST /api/v1/auth/login`: authenticates credentials and creates a session.
- `POST /api/v1/auth/logout`: revokes the current session.
- `GET /api/v1/auth/me`: returns the authenticated account.
- `GET /api/v1/auth/sessions`: lists active sessions for the current account.
- `DELETE /api/v1/auth/sessions/{sessionId}`: revokes one of the current account's sessions.

## Host-to-store resolution
- With a database connection configured, middleware normalizes the incoming Host as a DNS hostname, including IDN-to-ASCII conversion.
- A host maps to a store only when `store_domains.verification_status = 'verified'` and `ssl_status = 'active'`.
- Resolution uses the narrow PostgreSQL verified-host SELECT policy before tenant context exists; it never trusts a caller-supplied store ID.
- Platform subdomains and custom domains use the same registry. Store provisioning must create platform-subdomain records as verified and TLS-active.
- Unknown, pending, failed, malformed, IP-literal and non-TLS-active hosts do not establish tenant context.
- The middleware clears request tenant context after the downstream pipeline completes.
- Tenant context is routing metadata, not authorization. Merchant operations must verify ownership/membership and run database work through the transaction-local tenant executor.

## Authentication and sessions
- Passwords use PBKDF2-HMAC-SHA256, a unique random salt and a 600,000-iteration work factor.
- The browser receives a cryptographically random opaque token in an HttpOnly cookie. PostgreSQL stores only its SHA-256 hash.
- Production uses a Secure, HttpOnly, host-only `__Host-` cookie with Path=/ and SameSite=Lax.
- Session lifetime is configurable with `Authentication:Session:LifetimeHours`, defaults to 12 hours and is bounded to 1–720 hours.
- Cookie-authenticated unsafe API methods require the antiforgery request token in `X-CSRF-TOKEN`.
- Registration does not prove email ownership. The response explicitly returns `emailVerified: false`; verification delivery remains unimplemented.
- Registration and login are rate-limited per observed remote IP. Trusted proxy forwarding must be configured before relying on client IP rate limits behind a reverse proxy.

## Client flow
1. Call `GET /api/v1/auth/csrf` and retain `requestToken` in memory.
2. Send it in `X-CSRF-TOKEN` on registration, login, logout and other unsafe API calls.
3. Send browser requests with credentials enabled so the HttpOnly session cookie is included.
4. Call `GET /api/v1/auth/me` to restore the current account after reload.

The antiforgery cookie is HttpOnly; JavaScript only handles the returned request token. Production cookies require HTTPS. Development uses non-Secure cookies for localhost.

## Not yet implemented
Store membership authorization, branch-scoped RBAC, email verification delivery, MFA, account recovery, account lockout, platform-admin access, CORS allow-listing and trusted proxy forwarding are not implemented. Account authentication and host resolution alone do not authorize any store operation.

Liveness is not a readiness check for PostgreSQL or external dependencies.


## Merchant store authorization
- `GET /api/v1/merchant/stores/{storeId}/overview` requires the `store.read` policy.
- The policy reads the authenticated user ID from the server-issued session principal and the store ID from the route.
- Primary ownership grants store-level access; other users require an active membership and an assigned store-scoped role containing the requested permission.
- Suspended, invited or removed memberships do not authorize.
- The endpoint rechecks access inside the same transaction that sets `app.current_tenant_id` and reads the store.
- The client-supplied route store ID is only a requested resource identifier; it is never authorization evidence.
- Current least-privilege implementation default: primary owner has implicit store permissions; a `co_owner` record alone does not bypass permission checks and must also have an active membership/role. This default remains subject to product confirmation.
- Branch-scoped permissions and platform-admin access are not implemented by this slice.

- The initial permission catalogue migration seeds `store.read`; additional permission keys will be added with their owning feature slices.


## Store onboarding
- `POST /api/v1/merchant/stores` creates a draft store for an authenticated account.
- Each account may own only one primary store; PostgreSQL enforces this with a unique partial index on primary ownership.
- Store creation and primary ownership are committed atomically inside a transaction with the new store's `app.current_tenant_id`.
- New stores start in `draft`; their owner can access the merchant overview during setup.
- A draft store is not automatically published and no domain is created until domain provisioning is implemented.
- Slugs are normalized to lowercase and checked against reserved names; database uniqueness remains the final concurrency guard.


## Tenant audit events (initial scope)
- Store creation writes a tenant-scoped store.created audit event in the same PostgreSQL transaction as the store and primary ownership row.
- Events record actor, store, resource, UTC timestamp, request correlation ID, client IP, user agent and non-secret metadata.
- Audit events are append-only for the application database role (SELECT/INSERT only) and database triggers reject UPDATE/DELETE.
- Store-scoped reads are protected by RLS and the EF Core tenant query filter.
- This initial implementation covers store creation only. Authentication, membership/role changes, platform-level events, retention/export and administrative audit browsing remain follow-up work.

## Merchant onboarding progress
- Store creation initializes a persisted ten-step checklist in the same transaction as the store, primary ownership and audit event.
- `GET /api/v1/merchant/stores/{storeId}/onboarding` returns the ordered checklist and completion percentage.
- `PATCH /api/v1/merchant/stores/{storeId}/onboarding/steps/{stepKey}` allows authorized store managers to set a step to `in_progress` or `deferred`.
- Clients cannot mark a step completed. Completion is reserved for server-side feature operations after their underlying data has been validated.
- Progress rows are protected by tenant query filters and forced PostgreSQL RLS.
- Current checklist steps: store_created, activity, store_identity, template, visual_identity, first_product, contact, delivery, preview and publish. Contact and delivery are optional recommendations; the remaining launch requirements continue to gate publication.

## Merchant activity selection
- `GET /api/v1/merchant/stores/{storeId}/activity` returns the store's selected activity, or 204 when none is selected.
- `PUT /api/v1/merchant/stores/{storeId}/activity` accepts `activityCategoryId` and validates that the selected category is an active top-level activity (`level = 1`, `parent_id IS NULL`). Nested categories are rejected in the merchant setup flow. The endpoint stores the selection, completes the persisted onboarding activity step and writes a tenant-scoped audit event in one transaction.
- Global activity taxonomy remains read-only to merchant clients through `GET /api/v1/catalog/activities?locale=ar|en`.

## Merchant store identity
- `GET /api/v1/merchant/stores/{storeId}/identity` returns the store name and optional description.
- `PUT /api/v1/merchant/stores/{storeId}/identity` validates and updates the name/description, completes the persisted `store_identity` step and writes a tenant-scoped audit event in one transaction.
- Logo upload is intentionally not included until the storage provider and upload security workflow are finalized.

## Adaptive master template
- Activity selection assigns the global `master-default` template and matching root activity profile in the same transaction.
- `GET /api/v1/merchant/stores/{storeId}/design` returns the active template metadata, profile key, version, template definition and tenant-specific design overrides.
- The template catalogue is read-only to merchant clients. Store design overrides are tenant-scoped and protected by RLS.


## Merchant order lifecycle
- `GET /api/v1/merchant/stores/{storeId}/orders?page=1&pageSize=25&status=Pending` lists tenant-scoped orders. Page size is limited to 100.
- `GET /api/v1/merchant/stores/{storeId}/orders/{orderId}` returns one order.
- `GET /api/v1/merchant/stores/{storeId}/orders/{orderId}/history` returns the append-only transition history.
- `POST /api/v1/merchant/stores/{storeId}/orders/{orderId}/transitions` requires a unique non-empty `requestKey`; the same key and payload replay the original transition result, while reuse with a different payload returns 409.
- Only the canonical next-step transitions are accepted: Pending → Confirmed → Processing → Shipped → Delivered. Exception outcomes remain unavailable until their dedicated workflows are approved.
- Every transition locks the order row and writes the updated state and history record in the same tenant-scoped transaction.
- `GET/POST/PUT/DELETE /api/v1/merchant/stores/{storeId}/order-statuses` lists, creates, edits localized labels/sort order, and deactivates merchant statuses. A custom status maps to exactly one canonical phase; its phase and key are immutable.
- `orders.read` and `orders.manage` are separate store permissions. Primary owners retain the existing implicit store-level permission behavior; other members need these permissions assigned to an active store role.
- Unsafe requests continue to require the existing antiforgery header. No production database migration is run by this PR.


## Public storefront and publication
- `GET /api/v1/storefront/{slug}` is anonymous and returns customer-facing data only when the store status is `active`.
- The response contains the store identity, visual identity overrides, active products, active contact methods and active delivery regions. Merchant ownership, account, audit and draft data are never returned.
- PostgreSQL RLS allows these public SELECT policies only when no tenant context is set. When a tenant context exists, the existing tenant policies remain the only policies that can expose that tenant's rows; anonymous storefront policies cannot widen tenant-scoped reads.
- Public storefront access is read-only. Existing tenant write policies and privileges are unchanged.
- The web app serves the public storefront at `/store/{slug}`. After publication, the API returns the canonical storefront path (or an absolute URL when `Frontend:Origin` is configured); the dashboard resolves a path against the current web origin so the same route works on the PR preview and production host.
- Contact methods and delivery regions are optional. Missing values appear as non-blocking recommendations in publish readiness; they can be configured after publication.
- EF migrations `20261227010000_PublicStorefrontRead` and `20261227020000_OptionalContactDelivery` apply the RLS and onboarding changes. Both have corresponding down migrations.
