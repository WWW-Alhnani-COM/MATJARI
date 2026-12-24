namespace Matjari.API.Security;
public static class AuthCookieDefaults
{
    public const string AuthenticationScheme = "MatjariSession";
    public const string CsrfHeaderName = "X-CSRF-TOKEN";
    public static string SessionCookieName(IHostEnvironment environment) =>
        environment.IsDevelopment() ? "matjari.session" : "__Host-matjari.session";
}
