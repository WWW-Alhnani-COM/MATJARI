# MATJARI | متجري

Multi-tenant e-commerce platform focused initially on the Yemeni market.

## Technology baseline
- Frontend: React + TypeScript + Vite.
- Styling and UI: Tailwind CSS v4; shadcn/ui-compatible design system.
- Backend: ASP.NET Core + C# (.NET 10).
- Database: PostgreSQL.
- Persistence: EF Core 10 + Npgsql EF Core provider 10.x; PostgreSQL RLS and tenant constraints remain explicit.
- Architecture: modular monolith, REST API.
- Repository: pnpm monorepo with shared packages.

## Product constraints
- Arabic (RTL) first; English as an additional language.
- Yemen-first, with YER and +967 support.
- Free merchant launch and zero operating budget target, subject to verified provider limits.
- Multi-tenant isolation is a security requirement.
- No POS in scope.
- No AI features in the first release.

## Local development

Prerequisites: Node.js 22.12+, pnpm 10.8.1, and .NET 10 SDK.

Frontend:
```bash
pnpm install
pnpm dev:web
```

Backend:
```bash
dotnet run --project backend/Matjari.API/Matjari.API.csproj
```

Optional runtime database connection:
```bash
ConnectionStrings__Matjari="Host=localhost;Port=5432;Database=matjari;Username=<runtime-user>;Password=<local-secret>"
```

EF Core migrations use the design-time variable `MATJARI_DB_CONNECTION`. See [database migration instructions](database/README.md).

Tests:
```bash
dotnet test backend/Matjari.Tests/Matjari.Tests.csproj
MATJARI_TEST_DB="Host=localhost;Port=5432;Database=matjari_test;Username=postgres;Password=<test-secret>" dotnet test backend/Matjari.IntegrationTests/Matjari.IntegrationTests.csproj
```

## Workspace map
- `apps/web`: initial public platform shell.
- `apps/merchant`: reserved merchant console workspace.
- `apps/admin`: reserved central administration workspace.
- `apps/storefront`: reserved multi-tenant storefront workspace.
- `packages/design-system`: shared brand tokens.
- `backend/Matjari.API`: HTTP API host.
- `backend/Matjari.Application`: use cases and application contracts.
- `backend/Matjari.Domain`: domain model and invariants.
- `backend/Matjari.Infrastructure`: EF Core/Npgsql persistence and infrastructure adapters.
- `backend/Matjari.Tests`: unit and model metadata tests.
- `backend/Matjari.IntegrationTests`: PostgreSQL integration tests.
- `database/migrations`: reviewed PostgreSQL migration resources.
- `docs/`: architecture, database, API and operational documentation.

## Engineering workflow
All meaningful work is tracked in GitHub Issues and delivered through focused pull requests. Merge only after review and passing applicable checks.
