using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using Matjari.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
namespace Matjari.API.Security;
public sealed class SessionAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var environment = Context.RequestServices.GetRequiredService<IHostEnvironment>();
        if (!Request.Cookies.TryGetValue(AuthCookieDefaults.SessionCookieName(environment), out var token) ||
            string.IsNullOrWhiteSpace(token)) return AuthenticateResult.NoResult();
        var tokenHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token))).ToLowerInvariant();
        var db = Context.RequestServices.GetRequiredService<MatjariDbContext>();
        var now = DateTimeOffset.UtcNow;
        var session = await db.UserSessions.AsNoTracking()
            .Where(item => item.TokenHash == tokenHash && item.RevokedAt == null && item.ExpiresAt > now)
            .Join(db.Users.AsNoTracking(), item => item.UserId, user => user.Id,
                (item, user) => new { item.Id, UserId = user.Id, user.NormalizedEmail, user.Status })
            .SingleOrDefaultAsync(Context.RequestAborted);
        if (session is null || session.Status != "active") return AuthenticateResult.Fail("The session is invalid or expired.");
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, session.UserId.ToString()),
            new Claim(ClaimTypes.Email, session.NormalizedEmail ?? string.Empty),
            new Claim("matjari:session_id", session.Id.ToString())
        };
        return AuthenticateResult.Success(new AuthenticationTicket(
            new ClaimsPrincipal(new ClaimsIdentity(claims, Scheme.Name)), Scheme.Name));
    }
}
