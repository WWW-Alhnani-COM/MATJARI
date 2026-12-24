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
-- matjari_app is a shared, non-login application group role. It may have
-- existed before this migration and is referenced by later migrations.
-- Keep role lifecycle management outside schema rollback.
