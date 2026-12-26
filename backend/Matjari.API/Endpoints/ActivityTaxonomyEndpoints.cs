using Matjari.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matjari.API.Endpoints;

public static class ActivityTaxonomyEndpoints
{
    public static IEndpointRouteBuilder MapActivityTaxonomyEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/v1/catalog/activities", GetActiveActivitiesAsync)
            .WithTags("Catalog")
            .WithName("GetActivityTaxonomy")
            .AllowAnonymous();
        return endpoints;
    }

    private static async Task<IResult> GetActiveActivitiesAsync(
        string? locale, string? scope, MatjariDbContext db, CancellationToken cancellationToken)
    {
        var language = string.IsNullOrWhiteSpace(locale) ? "ar" : locale.Trim().ToLowerInvariant();
        if (language is not ("ar" or "en"))
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["locale"] = ["Supported locales are ar and en."]
            });

        var mainOnly = string.Equals(scope, "main", StringComparison.OrdinalIgnoreCase);
        if (!string.IsNullOrWhiteSpace(scope) && !mainOnly)
            return Results.ValidationProblem(new Dictionary<string, string[]> { ["scope"] = ["Supported scope is main."] });

        var all = await db.ActivityCategories.AsNoTracking()
            .OrderBy(item => item.Level)
            .ThenBy(item => item.SortOrder)
            .ThenBy(item => item.NameAr)
            .ToListAsync(cancellationToken);

        var active = all.Where(item => item.IsActive).ToDictionary(item => item.Id);
        bool HasActiveAncestors(Guid? parentId)
        {
            if (parentId is null) return true;
            if (!active.TryGetValue(parentId.Value, out var parent)) return false;
            return HasActiveAncestors(parent.ParentId);
        }

        var items = active.Values
            .Where(item => !mainOnly || item.ParentId is null)
            .OrderBy(item => item.Level)
            .ThenBy(item => item.SortOrder)
            .ThenBy(item => item.NameAr)
            .Select(item => new ActivityCategoryResponse(
                item.Id, item.ParentId, item.Key, item.Level,
                item.NameAr, item.NameEn,
                language == "ar" ? item.NameAr : item.NameEn,
                item.DescriptionAr, item.DescriptionEn,
                mainOnly || item.IsSelectable, item.SortOrder))
            .ToArray();

        return Results.Ok(new ActivityTaxonomyResponse(language, items));
    }

    public sealed record ActivityTaxonomyResponse(string Locale, IReadOnlyList<ActivityCategoryResponse> Items);
    public sealed record ActivityCategoryResponse(
        Guid Id, Guid? ParentId, string Key, short Level,
        string NameAr, string NameEn, string Name,
        string? DescriptionAr, string? DescriptionEn,
        bool IsSelectable, int SortOrder);
}
