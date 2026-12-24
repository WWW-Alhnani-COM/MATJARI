# MATJARI Tenant Isolation and Authorization Baseline

## Threats in scope
- IDOR / insecure direct object references.
- Cross-tenant reads or writes through guessed identifiers.
- Missing tenant predicates in queries.
- Incorrect joins between rows belonging to different stores.
- Privilege escalation through membership or role mutation.
- Background jobs processing the wrong tenant.
- Webhook replay or forged provider events.
- Storage object key guessing and cross-store file access.

## Mandatory controls
1. Resolve tenant from verified host/domain or authorized store context.
2. Authenticate the actor before protected operations.
3. Check active membership, permission and branch scope in the application layer.
4. Include tenant keys in repository query predicates.
5. Enforce composite foreign keys for tenant-owned relationships.
6. Enable PostgreSQL RLS on tenant-owned tables as defense in depth.
7. Set tenant context transaction-locally; clear it automatically at transaction end.
8. Use a restricted application DB role; reserve RLS bypass for separately controlled maintenance paths.
9. Treat background jobs and webhook handlers as untrusted entry points and resolve tenant context from validated persisted records.
10. Authorize file access through tenant ownership and short-lived access URLs where private assets are involved.

## RLS implementation notes
- Use a transaction-local setting for the resolved tenant identifier.
- Policies must fail closed when tenant context is absent.
- The application role must not own protected tables or have BYPASSRLS.
- Evaluate `FORCE ROW LEVEL SECURITY` for tenant-owned tables.
- Migration/maintenance roles are separate and tightly controlled.
- RLS is not a substitute for application authorization.

## Composite relationship example
```sql
ALTER TABLE products
  ADD CONSTRAINT uq_products_store_id_id UNIQUE (store_id, id);

ALTER TABLE order_items
  ADD CONSTRAINT fk_order_items_product_same_store
  FOREIGN KEY (store_id, product_id)
  REFERENCES products (store_id, id);
```

## Required negative tests
- Store A member requests Store B order by ID.
- Store A user submits Store B product ID during checkout.
- Store A staff attempts to update Store B inventory.
- Branch-scoped staff requests a resource in another branch.
- A background job payload contains a mismatched tenant/resource pair.
- Missing tenant context attempts to query tenant-owned tables.
- A webhook event is replayed or references an unknown external object.

## Operational safeguards
- Never log passwords, raw session tokens, payment credentials, webhook secrets or full sensitive customer data.
- Audit privilege changes, refunds, inventory adjustments, domain changes and administrative access.
- Rotate integration secrets and support revocation.
- Security tests must run in CI and against a real PostgreSQL instance; mocks alone do not prove RLS behavior.


## Verified host-to-tenant resolution
- Normalize the incoming Host as a DNS name using IDN-to-ASCII; reject malformed names and IP literals.
- Establish tenant context only from a unique `store_domains` record with `verification_status = 'verified'` and `ssl_status = 'active'`.
- Use `IgnoreQueryFilters()` only to bypass the EF convenience filter; PostgreSQL RLS remains active and permits only verified-host SELECT rows before tenant context exists.
- Clear request-scoped tenant context after the request pipeline.
- Treat resolved tenant context as routing metadata, not authorization. Ownership/membership and permission checks remain mandatory before merchant operations.
- Platform-managed subdomains and custom domains share the same registry; provisioning must create platform-subdomain mappings as verified/TLS-active records.


## Store membership authorization
- Authentication and host resolution are not authorization.
- Merchant access is evaluated against an authenticated user ID, a requested store ID, active store status and the tenant-scoped ownership/membership/role/permission graph.
- Primary ownership is treated as implicit store-level authority in the current implementation.
- Other users require an active membership, a store-scoped role assignment and the requested permission key.
- The authorization check is repeated inside the same transaction as the tenant-owned operation to avoid relying on a separate pre-check.
- Every operation sets transaction-local `app.current_tenant_id`; EF query filters are convenience only and RLS remains authoritative.
- Current least-privilege default: co-owner ownership alone does not bypass permission checks; co-owners require an active membership and explicit role permission until the product policy is confirmed.
- Branch-scoped permission evaluation and platform-admin access remain separate work.
