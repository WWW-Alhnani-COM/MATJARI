# MATJARI Web

Arabic RTL merchant entry and onboarding application.

## API configuration

- The app uses same-origin API requests by default.
- Set `VITE_API_BASE_URL` to the API origin when the API is hosted separately.
- When using separate origins, the API must explicitly allow the web origin with credentialed CORS, permit the configured CSRF header, and use a cookie policy compatible with the deployment's site boundaries. Do not use wildcard origins with credentials.
- Prefer hosting the web app and API on the same site behind a reverse proxy where practical.

## Merchant onboarding

- Registration and login use the API's HttpOnly session cookie.
- Unsafe requests first retrieve a CSRF request token and send it in the configured header.
- Store creation creates a draft store.
- The dashboard retrieves server-persisted onboarding progress and can mark a step in progress or defer it.
- The active store ID is cached in browser local storage only as a locator, never as proof of access. The API validates store ownership/permissions on every request.
