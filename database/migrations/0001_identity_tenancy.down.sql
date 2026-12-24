-- MATJARI rollback 0001: identity and tenant boundary.
DROP TABLE IF EXISTS public.membership_roles CASCADE;
DROP TABLE IF EXISTS public.role_permissions CASCADE;
DROP TABLE IF EXISTS public.store_domains CASCADE;
DROP TABLE IF EXISTS public.roles CASCADE;
DROP TABLE IF EXISTS public.store_memberships CASCADE;
DROP TABLE IF EXISTS public.store_ownerships CASCADE;
DROP TABLE IF EXISTS public.permissions CASCADE;
DROP TABLE IF EXISTS public.stores CASCADE;
DROP TABLE IF EXISTS public.users CASCADE;
DROP FUNCTION IF EXISTS public.matjari_current_tenant_id();
DROP OWNED BY matjari_app;
DROP ROLE IF EXISTS matjari_app;
