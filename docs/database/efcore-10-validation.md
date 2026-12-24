# EF Core 10 validation notes

- The persistence provider is Npgsql EF Core 10.0.4.
- EF Core and EF Core Relational are both centrally pinned to 10.0.16 to avoid assembly-version unification warnings.
- EF Core 10 exposes `GetDeclaredQueryFilters()`; tests use this API rather than the obsolete singular `GetQueryFilter()`.
- Model metadata tests validate the composite store/membership foreign key.
- These metadata tests do not prove PostgreSQL RLS behavior. That requires an actual PostgreSQL integration test environment and RLS-enabled migrations.
