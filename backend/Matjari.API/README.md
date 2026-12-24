# API Host

The initial ASP.NET Core host exposes:
- `GET /health/live`: process liveness only.
- `GET /api/v1/system/info`: non-sensitive service metadata.

It does not yet expose readiness checks for PostgreSQL or external dependencies, because those adapters are not configured. OpenAPI generation is intentionally deferred until the complete contract is ready and the dependency graph can be pinned to patched versions.

Do not expose health endpoints as proof that the full platform is ready for production.
