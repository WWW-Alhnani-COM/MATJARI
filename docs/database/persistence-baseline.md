# MATJARI Persistence Baseline — Implementation Notes

## Implemented in this branch

- EF Core 10.0.16 and Npgsql EF Core provider 10.0.4 are centrally pinned.
- The initial model includes users, stores, store ownership, memberships, roles, permissions, membership-role assignments and store domains.
- Composite tenant-safe foreign keys protect membership-role and role-permission assignments.
- Tenant query filters fail closed when no tenant is set.
- Transaction-local PostgreSQL tenant context helper sets `app.current_tenant_id`.
- EF migration `202612240001_InitialIdentityTenancy` embeds the reviewed SQL migration.
- RLS is enabled and forced on stores, ownerships, memberships, roles, role assignments and domains.
- The application group role is non-login, non-superuser and NOBYPASSRLS.
- Verified store domains have a narrow SELECT policy for host resolution before tenant context is established.
- PostgreSQL integration tests validate no-context denial, tenant-scoped reads, blocked cross-tenant writes and composite-FK enforcement.

## Explicitly not implemented yet

- Authentication and membership authorization middleware.
- Verified-host resolver that calls the public domain lookup path and then sets tenant context.
- Platform administrator cross-tenant access path.
- Full business-domain migrations beyond identity/tenancy.
- Production credentials, backups and recovery verification.

## Important implementation rules

- `IgnoreQueryFilters()` does not bypass PostgreSQL RLS.
- The runtime login must not own protected tables or have BYPASSRLS.
- Domain resolution can read only verified hostnames before tenant context; it must not expose unrelated tenant records.
- Every tenant-owned unit of work must run within the transaction where the tenant setting is applied.
- The CI integration database is disposable and uses a superuser only to apply migrations and seed fixtures; tests switch to the restricted `matjari_app` role for assertions.
