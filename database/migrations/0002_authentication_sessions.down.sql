-- MATJARI rollback 0002: authentication sessions.
DROP TABLE IF EXISTS public.user_sessions;
ALTER TABLE public.users DROP COLUMN IF EXISTS email_verified_at, DROP COLUMN IF EXISTS password_hash;
