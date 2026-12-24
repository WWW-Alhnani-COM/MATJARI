# Backend Project Boundaries

The backend is a .NET 10 modular-monolith solution.

- `Matjari.API`: HTTP entry point, middleware and endpoint registration.
- `Matjari.Application`: use cases and ports/contracts.
- `Matjari.Domain`: domain types and business invariants.
- `Matjari.Infrastructure`: EF Core/Npgsql persistence, storage and provider adapters.
- `Matjari.Tests`: automated tests.

## Persistence decision

EF Core 10 with Npgsql EF Core provider 10.0.4 is the selected baseline. Exact versions are centrally pinned. PostgreSQL-specific RLS and composite constraints remain explicit; EF global query filters are not considered a security boundary.

## Current implementation status

Implemented in the current persistence branch:
- Tenant ID value object.
- Request-scoped tenant context abstraction.
- Initial identity/tenancy entity model and EF Core mappings.
- Composite membership-role and role-permission foreign keys.
- Tenant query filters that fail closed when tenant context is absent.
- Transaction-local PostgreSQL tenant setting helper.

Not implemented yet:
- Executable migrations and physical schema.
- Authentication, session management and authorization handlers.
- Verified-domain tenant-resolution middleware.
- RLS policies and PostgreSQL integration tests.
- Catalog, commerce and remaining business modules.

Do not treat this baseline as production-ready until migrations, RLS and cross-tenant integration tests are complete.
