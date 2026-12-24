# MATJARI Persistence Baseline — Implementation Notes

## Implemented in this branch

- EF Core 10.0.16 and Npgsql EF Core provider 10.0.4 are centrally pinned.
- The initial model includes users, stores, store ownership, memberships, roles, permissions, membership-role assignments, role-permission assignments and store domains.
- Membership-role and role-permission relations use composite store-scoped foreign keys.
- Store memberships are unique by (store_id, user_id).
- Store slugs and verified hostnames are unique.
- Store ownership permits multiple ownership records but limits the `primary` ownership type to one row per store.
- Tenant context is request-scoped and absent by default.
- EF query filters fail closed when no tenant is set. They are guardrails only.
- TenantTransactionExecutor sets `app.current_tenant_id` transaction-locally before tenant-owned work.

## Explicitly not implemented yet

- No executable migration has been generated or applied.
- No PostgreSQL RLS policies have been created or tested.
- No tenant/domain resolution middleware exists yet.
- No authentication or membership authorization handlers exist yet.
- No real PostgreSQL integration test has run.
- No production connection string or credentials are included.

## Important implementation rules

- Domain resolution and platform administration may need `IgnoreQueryFilters()`; each such path must be narrow and explicitly authorized.
- Every tenant-owned SQL table must have RLS enabled and fail closed when the tenant setting is absent.
- The application DB role must not own protected tables or have `BYPASSRLS`.
- TenantTransactionExecutor must wrap the full unit of work in the transaction where the transaction-local setting is applied.
- Do not use EF InMemory tests as evidence that PostgreSQL RLS or composite constraints work.
