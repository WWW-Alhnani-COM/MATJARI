# ADR-0001: EF Core and Npgsql for PostgreSQL persistence

- Status: Proposed for implementation baseline
- Date: 2026-12-24
- Decision owners: MATJARI product/engineering

## Context

MATJARI uses ASP.NET Core and PostgreSQL in a modular monolith. The persistence layer must support typed domain mappings, migrations, composite tenant keys, PostgreSQL-specific RLS and transaction-local tenant context.

## Decision

Use:
- .NET 10.
- Entity Framework Core 10.0.16.
- Npgsql.EntityFrameworkCore.PostgreSQL 10.0.4.
- EF Core CLI tool 10.0.16 for migration generation.

The Npgsql 10.0.4 provider requires EF Core 10.0.15 or later within the 10.x line. The selected EF Core 10.0.16 satisfies that declared dependency range. Package versions are centrally pinned in `Directory.Packages.props`.

## Security and tenant isolation

- EF global query filters are convenience guardrails, not the authorization boundary.
- Tenant-owned relations require composite foreign keys and tenant-scoped uniqueness.
- PostgreSQL RLS is mandatory for tenant-owned tables.
- Tenant ID is set transaction-locally with `set_config('app.current_tenant_id', ..., true)` inside an explicit database transaction.
- Application authorization and membership checks remain mandatory.
- Migrations use a separate controlled role; the application role must not own protected tables or have `BYPASSRLS`.

## Consequences

- Infrastructure owns EF Core and Npgsql dependencies.
- Domain and Application remain provider-independent.
- PostgreSQL-specific behavior is isolated in Infrastructure and migrations.
- Integration tests must use PostgreSQL to validate composite constraints and RLS; EF InMemory tests are not sufficient evidence.

## Reconsideration triggers

Revisit this decision if EF Core cannot express a required PostgreSQL feature safely, provider compatibility becomes a blocker, or measured query behavior justifies a targeted SQL/Dapper path for a specific bounded context.
