-- MATJARI migration 0002: password credentials and opaque server-side sessions.
-- Apply using the dedicated migration owner, never the application runtime login.
ALTER TABLE public.users
    ADD COLUMN IF NOT EXISTS password_hash varchar(512),
    ADD COLUMN IF NOT EXISTS email_verified_at timestamptz;
CREATE TABLE IF NOT EXISTS public.user_sessions (
    id uuid PRIMARY KEY,
    user_id uuid NOT NULL,
    token_hash varchar(64) NOT NULL,
    created_at timestamptz NOT NULL,
    expires_at timestamptz NOT NULL,
    last_seen_at timestamptz,
    revoked_at timestamptz,
    CONSTRAINT fk_user_sessions_user FOREIGN KEY (user_id) REFERENCES public.users (id) ON DELETE RESTRICT,
    CONSTRAINT ck_user_sessions_expiry_after_creation CHECK (expires_at > created_at)
);
CREATE UNIQUE INDEX IF NOT EXISTS ix_user_sessions_token_hash ON public.user_sessions (token_hash);
CREATE INDEX IF NOT EXISTS ix_user_sessions_user_id ON public.user_sessions (user_id);
CREATE INDEX IF NOT EXISTS ix_user_sessions_expires_at ON public.user_sessions (expires_at);
REVOKE ALL ON public.user_sessions FROM PUBLIC;
GRANT SELECT, INSERT, UPDATE, DELETE ON public.user_sessions TO matjari_app;
GRANT SELECT, INSERT, UPDATE, DELETE ON public.users TO matjari_app;
