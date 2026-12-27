using System.Threading.RateLimiting;
using Matjari.API.Endpoints;
using Matjari.API.Middleware;
using Matjari.API.Security;
using Matjari.Infrastructure;
using Matjari.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;
var builder = WebApplication.CreateBuilder(args);
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    // Render terminates public TLS at its proxy and forwards the original scheme.
    // Render proxy addresses are dynamic, so the app trusts forwarded headers from
    // the hosting ingress rather than maintaining a static proxy IP allowlist.
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});
builder.Services.AddProblemDetails();
var connectionString = builder.Configuration.GetConnectionString("Matjari");
var hasDatabase = !string.IsNullOrWhiteSpace(connectionString);
if (hasDatabase) builder.Services.AddMatjariInfrastructure(connectionString!);
var frontendOrigin = builder.Configuration["Frontend:Origin"];
if (!string.IsNullOrWhiteSpace(frontendOrigin))
{
    builder.Services.AddCors(options => options.AddPolicy("matjari-frontend", policy =>
        policy.WithOrigins(frontendOrigin).AllowAnyHeader().AllowAnyMethod().AllowCredentials()));
}
builder.Services.Configure<AuthSessionOptions>(builder.Configuration.GetSection("Authentication:Session"));
builder.Services.AddAuthentication(AuthCookieDefaults.AuthenticationScheme)
    .AddScheme<AuthenticationSchemeOptions, SessionAuthenticationHandler>(AuthCookieDefaults.AuthenticationScheme, _ => { });
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("store.read", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.AddRequirements(new StorePermissionRequirement("store.read"));
    });
    options.AddPolicy("store.manage", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.AddRequirements(new StorePermissionRequirement("store.manage"));
    });
    options.AddPolicy("orders.read", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.AddRequirements(new StorePermissionRequirement("orders.read"));
    });
    options.AddPolicy("orders.manage", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.AddRequirements(new StorePermissionRequirement("orders.manage"));
    });
});
if (hasDatabase) builder.Services.AddScoped<IAuthorizationHandler, StorePermissionAuthorizationHandler>();
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = AuthCookieDefaults.CsrfHeaderName;
    options.Cookie.Name = builder.Environment.IsDevelopment() ? ".Matjari.Antiforgery" : "__Host-matjari.csrf";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment() ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.None;
    options.Cookie.Path = "/";
});
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("auth", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions
        {
            AutoReplenishment = true, PermitLimit = 10, QueueLimit = 0, Window = TimeSpan.FromMinutes(1)
        }));
});
var app = builder.Build();
// Must run before antiforgery, authentication, tenant resolution, and other
// middleware that relies on the original client scheme or remote address.
app.UseForwardedHeaders();
var migrationConnectionString = builder.Configuration.GetConnectionString("MatjariMigrations");
if (hasDatabase && !string.IsNullOrWhiteSpace(migrationConnectionString))
{
    await using var migrationScope = app.Services.CreateAsyncScope();
    var migrationDb = migrationScope.ServiceProvider.GetRequiredService<MatjariDbContext>();
    migrationDb.Database.SetConnectionString(migrationConnectionString);
    await migrationDb.Database.MigrateAsync();
}
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseRouting();
if (!string.IsNullOrWhiteSpace(frontendOrigin)) app.UseCors("matjari-frontend");
if (hasDatabase) app.UseMiddleware<StoreHostResolutionMiddleware>();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.Use(async (context, next) =>
{
    var method = context.Request.Method;
    var isUnsafe = HttpMethods.IsPost(method) || HttpMethods.IsPut(method) || HttpMethods.IsPatch(method) || HttpMethods.IsDelete(method);
    if (isUnsafe && context.Request.Path.StartsWithSegments("/api/v1"))
    {
        var antiforgery = context.RequestServices.GetRequiredService<IAntiforgery>();
        try { await antiforgery.ValidateRequestAsync(context); }
        catch (AntiforgeryValidationException exception)
        {
            // Log only presence/metadata. Never log request tokens, cookie values, or request bodies.
            var logger = context.RequestServices.GetRequiredService<ILoggerFactory>()
                .CreateLogger("Matjari.Antiforgery");
            var antiforgeryCookieName = context.RequestServices
                .GetRequiredService<Microsoft.Extensions.Options.IOptions<AntiforgeryOptions>>()
                .Value.Cookie.Name;
            var hasAntiforgeryCookie = !string.IsNullOrWhiteSpace(antiforgeryCookieName) &&
                context.Request.Cookies.ContainsKey(antiforgeryCookieName);
            var hasRequestTokenHeader = context.Request.Headers.TryGetValue(AuthCookieDefaults.CsrfHeaderName, out var requestTokenHeader) &&
                !string.IsNullOrWhiteSpace(requestTokenHeader.ToString());
            var origin = context.Request.Headers["Origin"].ToString();
            var originHost = Uri.TryCreate(origin, UriKind.Absolute, out var parsedOrigin)
                ? parsedOrigin.Host
                : "(missing-or-invalid)";
            logger.LogWarning(
                "Antiforgery validation failed. TraceId={TraceId} Method={Method} Path={Path} OriginHost={OriginHost} RequestTokenHeaderPresent={RequestTokenHeaderPresent} AntiforgeryCookiePresent={AntiforgeryCookiePresent} ExceptionType={ExceptionType} FailureReason={FailureReason}",
                context.TraceIdentifier,
                context.Request.Method,
                context.Request.Path,
                originHost,
                hasRequestTokenHeader,
                hasAntiforgeryCookie,
                exception.GetType().Name,
                exception.Message);

            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsJsonAsync(new
            {
                type = "about:blank", title = "A valid antiforgery token is required.", status = StatusCodes.Status400BadRequest
            }, context.RequestAborted);
            return;
        }
    }
    await next();
});
app.MapGet("/health/live", () => Results.Ok(new { status = "ok", service = "matjari-api" }))
    .WithName("Liveness").WithTags("System").AllowAnonymous();
app.MapGet("/api/v1/system/info", () => Results.Ok(new
{
    name = "MATJARI API", version = "0.1.0", environment = app.Environment.EnvironmentName
})).WithName("SystemInfo").WithTags("System").AllowAnonymous();
app.MapGet("/api/v1/auth/csrf", (HttpContext context, IAntiforgery antiforgery) =>
{
    context.Response.Headers["Cache-Control"] = "no-store";
    var tokens = antiforgery.GetAndStoreTokens(context);
    return Results.Ok(new { requestToken = tokens.RequestToken });
}).WithName("GetCsrfToken").WithTags("Authentication").AllowAnonymous();
app.MapAuthEndpoints();
if (hasDatabase) app.MapActivityTaxonomyEndpoints();
if (hasDatabase) app.MapMerchantStoreEndpoints();
if (hasDatabase) app.MapPublicStorefrontEndpoints();
if (hasDatabase) app.MapMerchantProductEndpoints();
if (hasDatabase) app.MapMerchantStoreSetupEndpoints();
if (hasDatabase) app.MapMerchantOrderEndpoints();
app.Run();
public partial class Program { }
