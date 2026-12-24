# EF Core package compatibility

The persistence implementation uses .NET 10 with EF Core 10.0.16 and Npgsql EF Core provider 10.0.4. NuGet metadata for provider 10.0.4 declares dependencies on Microsoft.EntityFrameworkCore and Microsoft.EntityFrameworkCore.Relational in the range `>= 10.0.15 && < 11.0.0`, plus Npgsql `>= 10.0.4`. The pinned EF Core 10.0.16 and provider 10.0.4 satisfy those package constraints.

Package versions are centrally managed in `Directory.Packages.props`. The test packages are centrally versioned as well.
