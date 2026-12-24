# Migration 0001 — Identity and tenancy

- Up: `0001_identity_tenancy.sql`
- Down: `0001_identity_tenancy.down.sql`
- Applied by EF migration `202612240001_InitialIdentityTenancy`.

The SQL is embedded into the Infrastructure assembly and executed by EF Core's migration pipeline. Do not execute it manually in addition to `dotnet ef database update` for the same database.

The application role is a non-login group role with no superuser or BYPASSRLS capability. Verified hostnames are exposed through a narrow SELECT policy because hostname resolution happens before tenant context is available. All other tenant-owned rows fail closed without `app.current_tenant_id`.
