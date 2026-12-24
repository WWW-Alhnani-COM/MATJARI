using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Matjari.API.Security;
using Matjari.Domain.Identity;
using Matjari.Infrastructure.Persistence;
using Matjari.Infrastructure.Security;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
namespace Matjari.API.Endpoints;
public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/v1/auth").WithTags("Authentication");
        group.MapPost("/register", RegisterAsync).AllowAnonymous().RequireRateLimiting("auth");
        group.MapPost("/login", LoginAsync).AllowAnonymous().RequireRateLimiting("auth");
        group.MapPost("/logout", LogoutAsync).RequireAuthorization();
        group.MapGet("/me", GetCurrentUserAsync).RequireAuthorization();
        group.MapGet("/sessions", GetSessionsAsync).RequireAuthorization();
        group.MapDelete("/sessions/{sessionId:guid}", RevokeSessionAsync).RequireAuthorization();
        return endpoints;
    }
    private static async Task<IResult> RegisterAsync(RegisterRequest request, HttpContext httpContext,
        MatjariDbContext db, PasswordHashService passwordHasher, IOptions<AuthSessionOptions> sessionOptions, CancellationToken cancellationToken)
    {
        var email = NormalizeEmail(request.Email);
        if (email.Length > 320 || !new EmailAddressAttribute().IsValid(email))
            return Results.ValidationProblem(new Dictionary<string, string[]> { ["email"] = ["A valid email address is required."] });
        if (request.Password is null || request.Password.Length is < 12 or > 128)
            return Results.ValidationProblem(new Dictionary<string, string[]> { ["password"] = ["Password must contain between 12 and 128 characters."] });
        if (await db.Users.AnyAsync(user => user.NormalizedEmail == email, cancellationToken))
            return Results.Conflict(new { error = "An account with this email already exists." });
        var now = DateTimeOffset.UtcNow;
        var user = new User(Guid.NewGuid(), email, null, "active", now, passwordHasher.Hash(request.Password));
        var (session, token) = CreateSession(user.Id, sessionOptions.Value);
        db.Users.Add(user);
        db.UserSessions.Add(session);
        await db.SaveChangesAsync(cancellationToken);
        AppendSessionCookie(httpContext, token, session.ExpiresAt);
        return Results.Created("/api/v1/auth/me", new AuthUserResponse(user.Id, user.NormalizedEmail!, false, user.Status, session.ExpiresAt));
    }
    private static async Task<IResult> LoginAsync(LoginRequest request, HttpContext httpContext,
        MatjariDbContext db, PasswordHashService passwordHasher, IOptions<AuthSessionOptions> sessionOptions, CancellationToken cancellationToken)
    {
        var email = NormalizeEmail(request.Email);
        if (email.Length > 320 || request.Password is null || request.Password.Length > 128) return Results.Unauthorized();
        var user = await db.Users.SingleOrDefaultAsync(item => item.NormalizedEmail == email, cancellationToken);
        if (user is null || user.Status != "active" || user.PasswordHash is null ||
            !passwordHasher.Verify(user.PasswordHash, request.Password ?? string.Empty)) return Results.Unauthorized();
        var (session, token) = CreateSession(user.Id, sessionOptions.Value);
        db.UserSessions.Add(session);
        await db.SaveChangesAsync(cancellationToken);
        AppendSessionCookie(httpContext, token, session.ExpiresAt);
        return Results.Ok(new AuthUserResponse(user.Id, user.NormalizedEmail!, user.EmailVerifiedAt is not null, user.Status, session.ExpiresAt));
    }
    private static async Task<IResult> LogoutAsync(HttpContext context, MatjariDbContext db, CancellationToken cancellationToken)
    {
        var sessionId = GetSessionId(context.User);
        var session = await db.UserSessions.SingleOrDefaultAsync(item => item.Id == sessionId && item.RevokedAt == null, cancellationToken);
        if (session is not null) { session.Revoke(DateTimeOffset.UtcNow); await db.SaveChangesAsync(cancellationToken); }
        DeleteSessionCookie(context);
        return Results.NoContent();
    }
    private static async Task<IResult> GetCurrentUserAsync(ClaimsPrincipal principal, MatjariDbContext db, CancellationToken cancellationToken)
    {
        var userId = GetUserId(principal);
        var user = await db.Users.AsNoTracking().SingleOrDefaultAsync(item => item.Id == userId, cancellationToken);
        return user is null ? Results.Unauthorized() :
            Results.Ok(new AuthUserResponse(user.Id, user.NormalizedEmail ?? string.Empty, user.EmailVerifiedAt is not null, user.Status, null));
    }
    private static async Task<IResult> GetSessionsAsync(ClaimsPrincipal principal, MatjariDbContext db, CancellationToken cancellationToken)
    {
        var userId = GetUserId(principal);
        var sessions = await db.UserSessions.AsNoTracking()
            .Where(item => item.UserId == userId && item.RevokedAt == null && item.ExpiresAt > DateTimeOffset.UtcNow)
            .OrderByDescending(item => item.CreatedAt)
            .Select(item => new SessionResponse(item.Id, item.CreatedAt, item.LastSeenAt, item.ExpiresAt))
            .ToListAsync(cancellationToken);
        return Results.Ok(sessions);
    }
    private static async Task<IResult> RevokeSessionAsync(Guid sessionId, ClaimsPrincipal principal, HttpContext context,
        MatjariDbContext db, CancellationToken cancellationToken)
    {
        var userId = GetUserId(principal);
        var session = await db.UserSessions.SingleOrDefaultAsync(
            item => item.Id == sessionId && item.UserId == userId && item.RevokedAt == null, cancellationToken);
        if (session is null) return Results.NotFound();
        session.Revoke(DateTimeOffset.UtcNow);
        await db.SaveChangesAsync(cancellationToken);
        if (sessionId == GetSessionId(principal)) DeleteSessionCookie(context);
        return Results.NoContent();
    }
    private static (UserSession Session, string Token) CreateSession(Guid userId, AuthSessionOptions options)
    {
        var lifetimeHours = Math.Clamp(options.LifetimeHours, 1, 24 * 30);
        var now = DateTimeOffset.UtcNow;
        var expiresAt = now.AddHours(lifetimeHours);
        var token = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
        var tokenHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token))).ToLowerInvariant();
        return (new UserSession(Guid.NewGuid(), userId, tokenHash, now, expiresAt), token);
    }
    private static void AppendSessionCookie(HttpContext context, string token, DateTimeOffset expiresAt)
    {
        var environment = context.RequestServices.GetRequiredService<IHostEnvironment>();
        context.Response.Cookies.Append(AuthCookieDefaults.SessionCookieName(environment), token, new CookieOptions
        { HttpOnly = true, Secure = !environment.IsDevelopment(), SameSite = SameSiteMode.None, Path = "/", IsEssential = true, Expires = expiresAt });
    }
    private static void DeleteSessionCookie(HttpContext context)
    {
        var environment = context.RequestServices.GetRequiredService<IHostEnvironment>();
        context.Response.Cookies.Delete(AuthCookieDefaults.SessionCookieName(environment), new CookieOptions
        { HttpOnly = true, Secure = !environment.IsDevelopment(), SameSite = SameSiteMode.None, Path = "/" });
    }
    private static Guid GetUserId(ClaimsPrincipal principal) =>
        Guid.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id :
            throw new InvalidOperationException("Authenticated principal has no valid user identifier.");
    private static Guid GetSessionId(ClaimsPrincipal principal) =>
        Guid.TryParse(principal.FindFirstValue("matjari:session_id"), out var id) ? id :
            throw new InvalidOperationException("Authenticated principal has no valid session identifier.");
    private static string NormalizeEmail(string? email) => (email ?? string.Empty).Trim().ToLowerInvariant();
    public sealed record RegisterRequest(string? Email, string? Password);
    public sealed record LoginRequest(string? Email, string? Password);
    public sealed record AuthUserResponse(Guid Id, string Email, bool EmailVerified, string Status, DateTimeOffset? SessionExpiresAt);
    public sealed record SessionResponse(Guid Id, DateTimeOffset CreatedAt, DateTimeOffset? LastSeenAt, DateTimeOffset ExpiresAt);
}
