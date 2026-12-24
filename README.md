# MATJARI | متجري

Multi-tenant e-commerce platform focused initially on the Yemeni market.

## Technology baseline
- Frontend: React + TypeScript + Vite.
- Styling and UI: Tailwind CSS v4; shadcn/ui-compatible design system.
- Backend: ASP.NET Core + C# (.NET 10).
- Database: PostgreSQL (schema and provider integration are being designed).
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

Tests:
```bash
dotnet test backend/Matjari.Tests/Matjari.Tests.csproj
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
- `backend/Matjari.Infrastructure`: infrastructure adapters.
- `backend/Matjari.Tests`: automated tests.
- `docs/`: architecture, database, API and operational documentation.

## Engineering workflow
All meaningful work is tracked in GitHub Issues and delivered through focused pull requests. Merge only after review and passing applicable checks.
