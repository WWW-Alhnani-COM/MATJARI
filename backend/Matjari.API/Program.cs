using Matjari.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();

var connectionString = builder.Configuration.GetConnectionString("Matjari");
if (!string.IsNullOrWhiteSpace(connectionString))
{
    builder.Services.AddMatjariInfrastructure(connectionString);
}

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

app.MapGet("/health/live", () => Results.Ok(new
{
    status = "ok",
    service = "matjari-api",
}))
.WithName("Liveness")
.WithTags("System")
.AllowAnonymous();

app.MapGet("/api/v1/system/info", () => Results.Ok(new
{
    name = "MATJARI API",
    version = "0.1.0",
    environment = app.Environment.EnvironmentName,
}))
.WithName("SystemInfo")
.WithTags("System")
.AllowAnonymous();

app.Run();

public partial class Program
{
}
