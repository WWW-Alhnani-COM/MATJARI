using System.Security.Claims;
using System.Text.RegularExpressions;
using Matjari.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;
using Npgsql;
namespace Matjari.API.Endpoints;
public static class MerchantStoreEndpoints
{
    private static readonly HashSet<string> ReservedSlugs = new(StringComparer.OrdinalIgnoreCase)
    {
        "admin", "api", "app", "auth", "dashboard", "help", "login", "logout", "merchant",
        "matjari", "platform", "register", "root", "static", "store", "stores", "support", "www"
    };

    public static IEndpointRouteBuilder MapMerchantStoreEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/v1/merchant/stores").WithTags("Merchant Stores");
        group.MapPost("/", CreateAsync).RequireAuthorization();
        group.MapGet("/{storeId:guid}/overview", GetOverviewAsync).RequireAuthorization("store.read");
        group.MapGet("/{storeId:guid}/activity", GetActivityAsync).RequireAuthorization("store.read");
        group.MapGet("/{storeId:guid}/identity", GetIdentityAsync).RequireAuthorization("store.read");
        group.MapGet("/{storeId:guid}/design", GetDesignAsync).RequireAuthorization("store.read");
        group.MapPut("/{storeId:guid}/design/visual-identity", SetVisualIdentityAsync).RequireAuthorization("store.manage");
        group.MapPut("/{storeId:guid}/identity", UpdateIdentityAsync).RequireAuthorization("store.manage");
        group.MapPut("/{storeId:guid}/activity", SetActivityAsync).RequireAuthorization("store.manage");
        group.MapGet("/{storeId:guid}/onboarding", GetOnboardingAsync).RequireAuthorization("store.read");
        group.MapGet("/{storeId:guid}/publish-readiness", GetPublishReadinessAsync).RequireAuthorization("store.read");
        group.MapGet("/{storeId:guid}/preview", GetPreviewAsync).RequireAuthorization("store.read");
        group.MapPost("/{storeId:guid}/preview", CreatePreviewAsync).RequireAuthorization("store.manage");
        group.MapPost("/{storeId:guid}/publish", PublishAsync).RequireAuthorization("store.manage");
        group.MapPatch("/{storeId:guid}/onboarding/steps/{stepKey}", UpdateOnboardingStepAsync).RequireAuthorization("store.manage");
        return endpoints;
    }

    private static async Task<IResult> CreateAsync(
        CreateStoreRequest request, HttpContext context, ClaimsPrincipal principal, StoreCreationExecutor creationExecutor, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Results.Unauthorized();
        var name = (request.Name ?? string.Empty).Trim();
        var slug = (request.Slug ?? string.Empty).Trim().ToLowerInvariant();
        var currency = string.IsNullOrWhiteSpace(request.DefaultCurrency) ? "YER" : request.DefaultCurrency.Trim().ToUpperInvariant();
        var locale = string.IsNullOrWhiteSpace(request.DefaultLocale) ? "ar-YE" : request.DefaultLocale.Trim();
        var errors = new Dictionary<string, string[]>();
        if (name.Length is < 2 or > 160) errors["name"] = ["Store name must contain between 2 and 160 characters."];
        if (slug.Length is < 3 or > 80 || !Regex.IsMatch(slug, "^[a-z0-9]+(?:-[a-z0-9]+)*$") || ReservedSlugs.Contains(slug))
            errors["slug"] = ["Slug must be 3–80 lowercase letters/numbers with optional single hyphens and cannot be reserved."];
        if (!Regex.IsMatch(currency, "^[A-Z]{3}$")) errors["defaultCurrency"] = ["Currency must be a three-letter ISO-style code."];
        if (!Regex.IsMatch(locale, "^[a-z]{2}(?:-[A-Z]{2})?$")) errors["defaultLocale"] = ["Locale must use a language code with an optional uppercase region, such as ar-YE."];
        if (errors.Count > 0) return Results.ValidationProblem(errors);
        try
        {
            var store = await creationExecutor.CreateAsync(userId, slug, name, currency, locale, context.TraceIdentifier, context.Connection.RemoteIpAddress?.ToString(), context.Request.Headers.UserAgent.ToString(), cancellationToken);
            var response = new StoreCreatedResponse(store.Id, store.Slug, store.Name, store.Status, store.DefaultCurrency, store.DefaultLocale);
            return Results.Created($"/api/v1/merchant/stores/{store.Id}/overview", response);
        }
        catch (StoreCreationDeniedException) { return Results.Forbid(); }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            return Results.Conflict(new { error = "This account already owns a store or the requested slug is already in use." });
        }
    }

    private static async Task<IResult> GetDesignAsync(
        Guid storeId, ClaimsPrincipal principal, StoreDesignExecutor designExecutor, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Results.Unauthorized();
        try
        {
            var design = await designExecutor.GetAsync(userId, storeId, cancellationToken);
            return design is null ? Results.NoContent() : Results.Ok(design);
        }
        catch (StoreAccessDeniedException) { return Results.Forbid(); }
    }

    private static async Task<IResult> SetVisualIdentityAsync(
        Guid storeId, UpdateStoreVisualIdentityRequest request, HttpContext context,
        ClaimsPrincipal principal, StoreDesignExecutor designExecutor, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Results.Unauthorized();
        try
        {
            var design = await designExecutor.SetVisualIdentityAsync(
                userId, storeId, request.BrandColor ?? string.Empty, request.AccentColor ?? string.Empty,
                request.FontFamily, request.LogoUrl, request.CoverImageUrl, context.TraceIdentifier,
                context.Connection.RemoteIpAddress?.ToString(), context.Request.Headers.UserAgent.ToString(),
                cancellationToken);
            return design is null ? Results.NotFound() : Results.Ok(design);
        }
        catch (StoreAccessDeniedException) { return Results.Forbid(); }
        catch (ArgumentException exception)
        {
            return Results.ValidationProblem(new Dictionary<string, string[]> { ["visualIdentity"] = [exception.Message] });
        }
    }

    private static async Task<IResult> GetIdentityAsync(
        Guid storeId, ClaimsPrincipal principal, StoreIdentityExecutor identityExecutor, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Results.Unauthorized();
        try
        {
            var identity = await identityExecutor.GetAsync(userId, storeId, cancellationToken);
            return identity is null ? Results.NotFound() : Results.Ok(identity);
        }
        catch (StoreAccessDeniedException) { return Results.Forbid(); }
    }

    private static async Task<IResult> UpdateIdentityAsync(
        Guid storeId, UpdateStoreIdentityRequest request, HttpContext context, ClaimsPrincipal principal,
        StoreIdentityExecutor identityExecutor, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Results.Unauthorized();
        var name = (request.Name ?? string.Empty).Trim();
        var description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        var errors = new Dictionary<string, string[]>();
        if (name.Length is < 2 or > 160)
            errors["name"] = ["Store name must contain between 2 and 160 characters."];
        if (description?.Length > 1000)
            errors["description"] = ["Store description cannot exceed 1000 characters."];
        if (errors.Count > 0) return Results.ValidationProblem(errors);
        try
        {
            var identity = await identityExecutor.UpdateAsync(
                userId, storeId, name, description, context.TraceIdentifier,
                context.Connection.RemoteIpAddress?.ToString(), context.Request.Headers.UserAgent.ToString(),
                cancellationToken);
            return identity is null ? Results.NotFound() : Results.Ok(identity);
        }
        catch (StoreAccessDeniedException) { return Results.Forbid(); }
        catch (ArgumentException exception)
        {
            return Results.ValidationProblem(new Dictionary<string, string[]> { ["identity"] = [exception.Message] });
        }
    }

    private static async Task<IResult> GetActivityAsync(
        Guid storeId, ClaimsPrincipal principal, StoreActivityExecutor activityExecutor, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Results.Unauthorized();
        try
        {
            var selection = await activityExecutor.GetSelectionAsync(userId, storeId, cancellationToken);
            return selection is null ? Results.NoContent() : Results.Ok(selection);
        }
        catch (StoreAccessDeniedException) { return Results.Forbid(); }
    }

    private static async Task<IResult> SetActivityAsync(
        Guid storeId, UpdateStoreActivityRequest request, HttpContext context, ClaimsPrincipal principal,
        StoreActivityExecutor activityExecutor, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Results.Unauthorized();
        if (request.ActivityCategoryId == Guid.Empty)
            return Results.ValidationProblem(new Dictionary<string, string[]> { ["activityCategoryId"] = ["Select a valid activity."] });
        try
        {
            var selection = await activityExecutor.SetSelectionAsync(
                userId, storeId, request.ActivityCategoryId, context.TraceIdentifier,
                context.Connection.RemoteIpAddress?.ToString(), context.Request.Headers.UserAgent.ToString(),
                cancellationToken);
            return selection is null ? Results.NotFound() : Results.Ok(selection);
        }
        catch (StoreAccessDeniedException) { return Results.Forbid(); }
        catch (InvalidActivitySelectionException exception)
        {
            return Results.ValidationProblem(new Dictionary<string, string[]> { ["activityCategoryId"] = [exception.Message] });
        }
    }

    private static async Task<IResult> GetOnboardingAsync(
        Guid storeId, ClaimsPrincipal principal, StoreOnboardingExecutor onboardingExecutor, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Results.Unauthorized();
        try
        {
            var progress = await onboardingExecutor.GetProgressAsync(userId, storeId, cancellationToken);
            return Results.Ok(progress);
        }
        catch (StoreAccessDeniedException) { return Results.Forbid(); }
    }

    private static async Task<IResult> UpdateOnboardingStepAsync(
        Guid storeId, string stepKey, UpdateOnboardingStepRequest request, ClaimsPrincipal principal,
        StoreOnboardingExecutor onboardingExecutor, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Results.Unauthorized();
        if (!Regex.IsMatch(stepKey, "^[a-z][a-z0-9_]{1,63}$"))
            return Results.ValidationProblem(new Dictionary<string, string[]> { ["stepKey"] = ["Invalid onboarding step key."] });
        if (request.Status is not ("in_progress" or "deferred"))
            return Results.ValidationProblem(new Dictionary<string, string[]> { ["status"] = ["Status must be in_progress or deferred. Completed status is assigned only by the server after validating the underlying setup."] });
        try
        {
            var step = await onboardingExecutor.UpdateProgressAsync(userId, storeId, stepKey, request.Status, cancellationToken);
            return step is null ? Results.NotFound() : Results.Ok(step);
        }
        catch (StoreAccessDeniedException) { return Results.Forbid(); }
        catch (InvalidOperationException exception) { return Results.Conflict(new { error = exception.Message }); }
    }

    private static async Task<IResult> GetPublishReadinessAsync(
        Guid storeId, ClaimsPrincipal principal, StorePublishReadinessExecutor readinessExecutor,
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Results.Unauthorized();
        try
        {
            var readiness = await readinessExecutor.GetReadinessAsync(userId, storeId, cancellationToken);
            return readiness is null ? Results.NotFound() : Results.Ok(readiness);
        }
        catch (StoreAccessDeniedException) { return Results.Forbid(); }
    }

    private static async Task<IResult> GetPreviewAsync(
        Guid storeId, ClaimsPrincipal principal, StorePublishReadinessExecutor readinessExecutor,
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Results.Unauthorized();
        try
        {
            var preview = await readinessExecutor.GetPreviewAsync(userId, storeId, cancellationToken);
            return preview is null ? Results.NoContent() : Results.Ok(preview);
        }
        catch (StoreAccessDeniedException) { return Results.Forbid(); }
    }

    private static async Task<IResult> CreatePreviewAsync(
        Guid storeId, HttpContext context, ClaimsPrincipal principal,
        StorePublishReadinessExecutor readinessExecutor, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Results.Unauthorized();
        try
        {
            var preview = await readinessExecutor.CreatePreviewAsync(
                userId, storeId, context.TraceIdentifier,
                context.Connection.RemoteIpAddress?.ToString(),
                context.Request.Headers.UserAgent.ToString(), cancellationToken);
            return preview is null ? Results.NotFound() : Results.Ok(preview);
        }
        catch (StoreAccessDeniedException) { return Results.Forbid(); }
        catch (StoreNotReadyException exception)
        {
            return Results.Conflict(new { error = exception.Message, readiness = exception.Readiness });
        }
    }

    private static async Task<IResult> PublishAsync(
        Guid storeId, HttpContext context, ClaimsPrincipal principal, IConfiguration configuration,
        StorePublishReadinessExecutor readinessExecutor, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Results.Unauthorized();
        try
        {
            var result = await readinessExecutor.PublishAsync(
                userId, storeId, context.TraceIdentifier,
                context.Connection.RemoteIpAddress?.ToString(),
                context.Request.Headers.UserAgent.ToString(), cancellationToken);
            return result is null ? Results.NotFound() : Results.Ok(new
            {
                result.StoreId,
                result.StoreSlug,
                result.Status,
                result.PublishedAt,
                result.Checks,
                storefrontUrl = BuildStorefrontUrl(configuration, result.StoreSlug)
            });
        }
        catch (StoreAccessDeniedException) { return Results.Forbid(); }
        catch (StoreNotReadyException exception)
        {
            return Results.Conflict(new
            {
                error = exception.Message,
                readiness = exception.Readiness
            });
        }
    }

    private static async Task<IResult> GetOverviewAsync(
        Guid storeId, ClaimsPrincipal principal, IConfiguration configuration, StoreAccessExecutor accessExecutor, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Results.Unauthorized();
        try
        {
            var overview = await accessExecutor.ExecuteAsync(
                userId, storeId, "store.read",
                (db, ct) => db.Stores.AsNoTracking()
                    .Select(store => new StoreOverviewResponse(store.Id, store.Slug, store.Name, store.Status, store.DefaultCurrency, store.DefaultLocale))
                    .SingleOrDefaultAsync(ct),
                cancellationToken);
            return overview is null ? Results.NotFound() : Results.Ok(overview with
            {
                StorefrontUrl = overview.Status == "active" ? BuildStorefrontUrl(configuration, overview.Slug) : null
            });
        }
        catch (StoreAccessDeniedException) { return Results.Forbid(); }
    }

    private static string BuildStorefrontUrl(IConfiguration configuration, string slug)
    {
        var storefrontPath = $"/store/{Uri.EscapeDataString(slug)}";
        var frontendOrigin = configuration["Frontend:Origin"];
        if (!Uri.TryCreate(frontendOrigin, UriKind.Absolute, out var origin) ||
            origin.Scheme is not ("http" or "https") || string.IsNullOrWhiteSpace(origin.Host))
            return storefrontPath;
        return new Uri(origin, storefrontPath).AbsoluteUri;
    }

    public sealed record CreateStoreRequest(string? Name, string? Slug, string? DefaultCurrency, string? DefaultLocale);
    public sealed record StoreCreatedResponse(Guid StoreId, string Slug, string Name, string Status, string DefaultCurrency, string DefaultLocale);
    public sealed record StoreOverviewResponse(Guid StoreId, string Slug, string Name, string Status, string DefaultCurrency, string DefaultLocale, string? StorefrontUrl = null);
    public sealed record UpdateOnboardingStepRequest(string Status);
    public sealed record UpdateStoreActivityRequest(Guid ActivityCategoryId);
    public sealed record UpdateStoreIdentityRequest(string? Name, string? Description);
    public sealed record UpdateStoreVisualIdentityRequest(string? BrandColor, string? AccentColor, string? FontFamily, string? LogoUrl, string? CoverImageUrl);
}
