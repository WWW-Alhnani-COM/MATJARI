# MATJARI Architecture Baseline v2.1

## Status
Design baseline for review. This document does not claim production readiness.

## Product boundaries
- Yemen-first, Arabic RTL by default, English additional locale.
- YER and +967 supported in the initial market model.
- Merchant launch is free; operating budget target is zero. Provider free-tier limits must be verified before deployment.
- No POS capability in the product scope.
- No AI capability in the first release.
- Storefront is centrally hosted and resolves a store from its hostname/domain; it is not one deployment per merchant.

## Logical applications
1. **Platform web**: public platform website, onboarding, account management.
2. **Merchant console**: store configuration, catalog, orders, staff, reports.
3. **Storefront**: public multi-tenant shopping experience.
4. **Platform administration**: central catalog, templates, providers, moderation, support and platform settings.

These are logical applications. They may share a frontend monorepo and backend deployment while retaining explicit module boundaries.

## Backend architecture
Start with a modular monolith, not microservices:
- API/Presentation
- Application/use cases
- Domain
- Infrastructure/adapters

Suggested bounded contexts:
Identity, Tenancy, Authorization, Catalog, StoreDesign, Customers, Commerce, Payments, Invoicing, Inventory, Logistics, Returns, Reviews, Marketing, Notifications, Subscriptions, Integrations, Analytics, Support, PlatformAdministration, Localization, Audit.

Modules communicate through application contracts and domain events. Cross-module database access must not bypass module ownership rules.

## Data architecture
- PostgreSQL is the system of record.
- Shared database and schema with tenant-scoped rows for merchant-owned data.
- Composite tenant keys and PostgreSQL RLS provide defense in depth.
- Platform-owned data is explicitly distinguished from tenant-owned data.
- Background work uses durable database-backed queues/outbox initially; an external queue/cache is optional only after capacity evidence and free-tier verification.
- Files use a provider-neutral storage adapter.

## Request flow
1. Resolve the host to a verified store domain or platform hostname.
2. Authenticate the user where required.
3. Resolve tenant context on the server.
4. Verify membership, role, permission and optional branch scope.
5. Execute the application use case.
6. Apply tenant-aware database constraints and RLS.
7. Record audit/outbox events where required.
8. Return a stable API response/problem detail.

A client-supplied store identifier is never an authorization boundary.

## Deployment principles
- Separate local, test, staging and production configuration.
- No secrets in source control.
- No paid dependency without explicit approval.
- A free tier is not assumed to be production-grade: document sleeping, quotas, backup, egress, storage, execution and database retention limits.
- Production hosting remains an open decision until ASP.NET Core hosting, durable PostgreSQL, backups and recovery are verified together.

## Quality gates
Pull requests must run applicable build, formatting/lint, unit, integration, OpenAPI validation and tenant-isolation checks. A passing build alone is not evidence of security or production readiness.

## Explicit exclusions
POS and AI are excluded from release one and from the roadmap unless the product owner changes scope explicitly.
