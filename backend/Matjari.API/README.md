# API Host

The ASP.NET Core API currently exposes:
- `GET /health/live`: process liveness only.
- `GET /api/v1/system/info`: non-sensitive service metadata.
- `GET /api/v1/auth/csrf`: issues an antiforgery request token.
- `POST /api/v1/auth/register`: creates an account and opaque server-side session.
- `POST /api/v1/auth/login`: authenticates credentials and creates a session.
- `POST /api/v1/auth/logout`: revokes the current session.
- `GET /api/v1/auth/me`: returns the authenticated account.
- `GET /api/v1/auth/sessions`: lists active sessions for the current account.
- `DELETE /api/v1/auth/sessions/{sessionId}`: revokes one of the current account's sessions.

## Authentication and sessions
- Passwords use PBKDF2-HMAC-SHA256, a unique random salt and a 600,000-iteration work factor.
- The browser receives a cryptographically random opaque token in an HttpOnly cookie. PostgreSQL stores only its SHA-256 hash.
- Production uses a Secure, HttpOnly, host-only `__Host-` cookie with Path=/ and SameSite=Lax.
- Session lifetime is configurable with `Authentication:Session:LifetimeHours`, defaults to 12 hours and is bounded to 1–720 hours.
- Cookie-authenticated unsafe API methods require the antiforgery request token in `X-CSRF-TOKEN`.
- Registration does not prove email ownership. The response explicitly returns `emailVerified: false`; verification delivery remains unimplemented.
- Registration and login are rate-limited per observed remote IP. Trusted proxy forwarding must be configured before relying on client IP rate limits behind a reverse proxy.

## Client flow
1. Call `GET /api/v1/auth/csrf` and retain `requestToken` in memory.
2. Send it in `X-CSRF-TOKEN` on registration, login, logout and other unsafe API calls.
3. Send browser requests with credentials enabled so the HttpOnly cookie is included.
4. Call `GET /api/v1/auth/me` to restore the current account after reload.

The antiforgery cookie is HttpOnly; JavaScript only handles the returned request token. Production cookies require HTTPS. Development uses non-Secure cookies for localhost.

## Not yet implemented
Verified-host tenant resolution, store membership authorization, branch-scoped RBAC, email verification delivery, MFA, account recovery, account lockout and platform-admin access are not implemented. Account authentication alone is not authorization to any store. No tenant-owned merchant operations are exposed yet.

Liveness is not a readiness check for PostgreSQL or external dependencies.
