# Backend Project Boundaries

The backend is a .NET 10 modular-monolith solution.

- `Matjari.API`: HTTP entry point, middleware and endpoint registration.
- `Matjari.Application`: use cases and ports/contracts.
- `Matjari.Domain`: domain types and business invariants.
- `Matjari.Infrastructure`: database, storage and provider adapters.
- `Matjari.Tests`: automated tests.

## Current implementation status

This is an initial compile-oriented scaffold. It currently exposes liveness and system information endpoints and includes a validated `TenantId` value object.

Not implemented yet:
- PostgreSQL connection and EF Core/Dapper decision.
- Authentication, session management and authorization handlers.
- Tenant resolution middleware.
- RLS policies and database migrations.
- Business modules and production readiness checks.

These capabilities must be delivered in separate reviewed pull requests. Do not treat the current liveness endpoint as a readiness or dependency-health check.
