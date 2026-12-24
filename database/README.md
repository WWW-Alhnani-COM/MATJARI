# Database migrations

EF Core migrations are the schema deployment mechanism. PostgreSQL-specific DDL, RLS policies and role grants are kept as reviewed SQL resources embedded by the corresponding EF migration.

## Local setup

1. Start a local PostgreSQL instance and create an empty database.
2. Set the design-time connection string (never commit it):

```bash
export MATJARI_DB_CONNECTION="Host=localhost;Port=5432;Database=matjari;Username=<migration-owner>;Password=<local-secret>"
```

3. Restore the local EF tool and apply migrations:

```bash
dotnet tool restore
dotnet ef --project backend/Matjari.Infrastructure --startup-project backend/Matjari.API database update
```

4. Generate an idempotent deployment script when needed:

```bash
dotnet ef --project backend/Matjari.Infrastructure --startup-project backend/Matjari.API migrations script --idempotent
```

To roll back the latest migration in a disposable development database:

```bash
dotnet ef --project backend/Matjari.Infrastructure --startup-project backend/Matjari.API database update 0
```

## Roles

- Run migrations with a dedicated schema/migration owner that can create roles and schema objects.
- The migration creates the non-login group role `matjari_app`, which is not a superuser, table owner or BYPASSRLS role.
- Create a separate runtime login in the deployment environment and grant it membership in `matjari_app`. Never use the migration owner or a PostgreSQL superuser as the application connection.
- Platform-wide administration access is not granted by this migration; it requires a separately reviewed, restricted access path.

## Migration 0001

Creates global users/permissions, store roots, ownership, memberships, roles, role assignments and domains. It enables and forces RLS on tenant-owned tables. Verified domain hostnames are the only tenant-domain data visible before a tenant context is set.

This migration is not production-ready until the runtime login/role grants, domain resolver, platform-admin path, backup and recovery process are reviewed for the target deployment.
