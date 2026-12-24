# Infrastructure Adapters

This project owns implementations for external and persistence-facing ports defined by the Application layer.

## Persistence

- EF Core 10 is the selected ORM.
- Npgsql EF Core provider 10.0.4 connects to PostgreSQL.
- Package versions are centrally pinned in the repository root.
- PostgreSQL-specific constraints and RLS are explicit migration responsibilities.
- Tenant query filters are convenience guardrails, not a security boundary.
- Tenant RLS context is set transaction-locally inside an explicit database transaction.

## Other adapters

Planned adapters include object storage, email, WhatsApp, shipping, payment providers and background dispatch.

No paid provider or external credential is selected. Provider choices require a cost, security, backup, data residency and free-tier capability review. Secrets are supplied through deployment environment configuration and are never committed.
