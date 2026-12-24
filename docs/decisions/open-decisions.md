# MATJARI Open Architecture Decisions

These items are intentionally not silently decided by implementation.

| ID | Decision | Current status | Required outcome |
|---|---|---|---|
| DEC-001 | Merchant-defined order statuses | Open | Define whether custom states are labels only or workflow transitions |
| DEC-002 | RTO/RPO targets | Open | Set measurable recovery objectives |
| DEC-003 | Data retention periods | Open | Approve retention schedule by data class and jurisdiction |
| DEC-004 | Stock reservation TTL | Open | Set expiry and release rules |
| DEC-005 | Discount stacking | Open | Define precedence and compatibility matrix |
| DEC-006 | FX rate source | Open | Choose manual, external feed, or hybrid approach |
| DEC-007 | MFA policy | Open | Mandatory by role/risk or optional |
| DEC-008 | Guest order linking | Open | Select verification and account-claim policy |
| DEC-009 | Production ASP.NET Core hosting | Open | Verify free-tier runtime, uptime, networking and limits |
| DEC-010 | PostgreSQL backup and recovery | Open | Prove backup export, retention, restore and recovery cost |
| DEC-011 | Storage provider | Open | Verify free quota, egress, object access and durability |
| DEC-012 | Payment/WhatsApp/shipping providers | Open | Select only after API, compliance and cost review |

## Cost approval rule
No paid plan, paid API, domain purchase, paid add-on or service that requires a card or can incur charges is adopted without explicit product-owner approval.

## Free-tier verification rule
A provider is not classified as production-suitable merely because it advertises a free plan. Verify limits, suspension/sleep behavior, data retention, backup guarantees, egress, build minutes, bandwidth, and terms at selection time.


## Store owner and co-owner authorization default (provisional)
- Primary `store_ownerships.ownership_type = 'primary'` receives implicit store-level permissions.
- `co_owner` does not independently bypass RBAC; it must also have an active `store_memberships` row and an assigned store-scoped role with the requested permission.
- This is a least-privilege implementation default pending explicit product confirmation. It is not a permanent business-policy decision.


## One primary-owned store per account
- Enforce one primary ownership record per user with a PostgreSQL unique partial index on `store_ownerships.user_id` where `ownership_type = 'primary'`.
- This does not prevent an account from being an employee/member or co-owner in other stores.
- New stores begin in `draft` status and can be managed by their primary owner during setup; public publication is a separate action.
