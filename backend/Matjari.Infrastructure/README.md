# Infrastructure Adapters

This project owns implementations for external and persistence-facing ports defined by the Application layer.

Planned adapters include PostgreSQL persistence, object storage, email, WhatsApp, shipping, payment providers and background dispatch.

No provider or ORM is selected in this scaffold. Provider selection must follow a cost, security, backup, data residency and free-tier capability review. Secrets are supplied through deployment environment configuration and are never committed.
