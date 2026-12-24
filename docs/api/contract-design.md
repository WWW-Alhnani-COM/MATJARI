# MATJARI API Contract Design v2.1

## Contract conventions
- Base path: `/api/v1`.
- JSON request/response bodies.
- OpenAPI 3.1 is the source contract.
- Errors use RFC 9457 Problem Details.
- Pagination is cursor-based for large or mutable collections; offset pagination may be used for bounded administrative lists.
- Money is represented as decimal strings or integer minor units with an explicit ISO currency code; one representation must be selected consistently in the final schema.
- Dates are ISO 8601 timestamps in UTC.
- Client input never controls authoritative tenant ID, final price, discount, tax, payment status or inventory balance.

## Security
- Session cookie authentication for browser applications.
- CSRF token required for state-changing cookie-authenticated requests.
- MFA endpoints are available; mandatory/optional policy remains undecided.
- Every protected operation declares a permission key and optional branch scope.
- Idempotency keys are required for order creation, payment initiation, refunds and external shipment creation where retries can cause duplicate effects.
- Webhooks require provider-specific signature/verification and replay protection.

## API groups
| Group | Responsibility |
|---|---|
| Auth | Registration, sessions, MFA, CSRF |
| Platform | Onboarding, countries, activities, platform content |
| Merchant | Store settings, catalog, staff, reports |
| Storefront | Public catalog, cart, checkout, customer access |
| Commerce | Orders, status transitions, invoices |
| Finance | Payment attempts, transactions, refunds |
| Inventory | Balances, movements, reservations, transfers |
| Logistics | Methods, shipments, tracking, returns |
| Design | Templates, documents, versions, publish |
| CRM | Customers, notes, tags, favorites, consent |
| Marketing | Coupons, rules, campaigns, loyalty |
| Reviews | Ratings, replies, reports, moderation |
| Notifications | Preferences, templates, deliveries |
| Integrations | WhatsApp, shipping, payment provider configs |
| Admin | Tenant administration, moderation, provider management |
| Privacy | Data export and deletion requests |
| Webhooks | Verified provider event ingress |

## State transitions
State changes use explicit command endpoints (confirm, cancel, fulfill, approve, complete) and domain transition rules. Do not expose a generic PATCH status field for sensitive workflows.

## Core response shape
Success responses should have stable resource schemas and identifiers. Errors follow:
```json
{
  "type": "https://matjari.example/problems/validation",
  "title": "Validation failed",
  "status": 400,
  "detail": "One or more fields are invalid.",
  "instance": "/api/v1/products",
  "errors": {
    "name": ["Name is required."]
  }
}
```
The example hostname is illustrative and must be replaced with a controlled documentation URI.

## Contract completion checklist
- [ ] Define all paths and HTTP methods.
- [ ] Define request/response DTOs for every operation.
- [ ] Define validation limits and business rules.
- [ ] Define permission key for each protected operation.
- [ ] Define CSRF cookie/header behavior.
- [ ] Define idempotency scope, expiry and replay response.
- [ ] Define webhook signatures, timestamps and deduplication.
- [ ] Validate with an OpenAPI 3.1 validator in CI.
- [ ] Generate client/server contract checks without treating generated code as source of truth.
