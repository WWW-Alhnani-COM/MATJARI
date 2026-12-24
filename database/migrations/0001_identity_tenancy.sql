-- MATJARI migration 0001: identity and tenant boundary.
-- Execute as a dedicated schema/migration owner, never as the application role.

DO $matjari$
DECLARE
    app_role record;
BEGIN
    SELECT rolcanlogin, rolsuper, rolcreatedb, rolcreaterole, rolbypassrls
    INTO app_role
    FROM pg_roles
    WHERE rolname = 'matjari_app';

    IF NOT FOUND THEN
        CREATE ROLE matjari_app NOLOGIN NOSUPERUSER NOCREATEDB NOCREATEROLE NOBYPASSRLS;
    ELSIF app_role.rolcanlogin
       OR app_role.rolsuper
       OR app_role.rolcreatedb
       OR app_role.rolcreaterole
       OR app_role.rolbypassrls THEN
        RAISE EXCEPTION
            'Role matjari_app already exists with unsafe attributes. Configure it as NOLOGIN NOSUPERUSER NOCREATEDB NOCREATEROLE NOBYPASSRLS using an authorized Neon role, then retry the migration.';
    END IF;
END
$matjari$;

CREATE TABLE IF NOT EXISTS public.users (
    id uuid PRIMARY KEY,
    normalized_email varchar(320),
    normalized_phone varchar(32),
    status varchar(32) NOT NULL,
    created_at timestamptz NOT NULL,
    CONSTRAINT ck_users_identifier_present
        CHECK (normalized_email IS NOT NULL OR normalized_phone IS NOT NULL)
);

CREATE UNIQUE INDEX IF NOT EXISTS ux_users_normalized_email
    ON public.users (normalized_email) WHERE normalized_email IS NOT NULL;
CREATE UNIQUE INDEX IF NOT EXISTS ux_users_normalized_phone
    ON public.users (normalized_phone) WHERE normalized_phone IS NOT NULL;

CREATE TABLE IF NOT EXISTS public.stores (
    id uuid PRIMARY KEY,
    slug varchar(80) NOT NULL,
    name varchar(160) NOT NULL,
    status varchar(32) NOT NULL,
    default_currency varchar(3) NOT NULL,
    default_locale varchar(16) NOT NULL,
    created_at timestamptz NOT NULL,
    CONSTRAINT ck_stores_slug_lowercase CHECK (slug = lower(slug)),
    CONSTRAINT ck_stores_currency_uppercase CHECK (default_currency = upper(default_currency)),
    CONSTRAINT uq_stores_slug UNIQUE (slug)
);

CREATE TABLE IF NOT EXISTS public.store_ownerships (
    store_id uuid NOT NULL,
    user_id uuid NOT NULL,
    ownership_type varchar(32) NOT NULL,
    created_at timestamptz NOT NULL,
    CONSTRAINT pk_store_ownerships PRIMARY KEY (store_id, user_id),
    CONSTRAINT fk_store_ownerships_store FOREIGN KEY (store_id)
        REFERENCES public.stores (id) ON DELETE RESTRICT,
    CONSTRAINT fk_store_ownerships_user FOREIGN KEY (user_id)
        REFERENCES public.users (id) ON DELETE RESTRICT,
    CONSTRAINT ck_store_ownerships_type CHECK (ownership_type IN ('primary', 'co_owner'))
);

CREATE UNIQUE INDEX IF NOT EXISTS ux_store_ownerships_primary_owner
    ON public.store_ownerships (store_id) WHERE ownership_type = 'primary';

CREATE TABLE IF NOT EXISTS public.store_memberships (
    id uuid PRIMARY KEY,
    store_id uuid NOT NULL,
    user_id uuid NOT NULL,
    status varchar(32) NOT NULL,
    created_at timestamptz NOT NULL,
    CONSTRAINT uq_store_memberships_store_id_id UNIQUE (store_id, id),
    CONSTRAINT uq_store_memberships_store_user UNIQUE (store_id, user_id),
    CONSTRAINT fk_store_memberships_store FOREIGN KEY (store_id)
        REFERENCES public.stores (id) ON DELETE RESTRICT,
    CONSTRAINT fk_store_memberships_user FOREIGN KEY (user_id)
        REFERENCES public.users (id) ON DELETE RESTRICT,
    CONSTRAINT ck_store_memberships_status
        CHECK (status IN ('invited', 'active', 'suspended', 'removed'))
);

CREATE TABLE IF NOT EXISTS public.roles (
    id uuid PRIMARY KEY,
    store_id uuid NOT NULL,
    key varchar(80) NOT NULL,
    name varchar(120) NOT NULL,
    scope varchar(32) NOT NULL,
    created_at timestamptz NOT NULL,
    CONSTRAINT uq_roles_store_id_id UNIQUE (store_id, id),
    CONSTRAINT uq_roles_store_key UNIQUE (store_id, key),
    CONSTRAINT fk_roles_store FOREIGN KEY (store_id)
        REFERENCES public.stores (id) ON DELETE RESTRICT
);

CREATE TABLE IF NOT EXISTS public.permissions (
    id uuid PRIMARY KEY,
    key varchar(120) NOT NULL,
    description varchar(300) NOT NULL,
    CONSTRAINT uq_permissions_key UNIQUE (key)
);

CREATE TABLE IF NOT EXISTS public.membership_roles (
    store_id uuid NOT NULL,
    membership_id uuid NOT NULL,
    role_id uuid NOT NULL,
    CONSTRAINT pk_membership_roles PRIMARY KEY (store_id, membership_id, role_id),
    CONSTRAINT fk_membership_roles_membership FOREIGN KEY (store_id, membership_id)
        REFERENCES public.store_memberships (store_id, id) ON DELETE RESTRICT,
    CONSTRAINT fk_membership_roles_role FOREIGN KEY (store_id, role_id)
        REFERENCES public.roles (store_id, id) ON DELETE RESTRICT
);

CREATE TABLE IF NOT EXISTS public.role_permissions (
    store_id uuid NOT NULL,
    role_id uuid NOT NULL,
    permission_id uuid NOT NULL,
    CONSTRAINT pk_role_permissions PRIMARY KEY (store_id, role_id, permission_id),
    CONSTRAINT fk_role_permissions_role FOREIGN KEY (store_id, role_id)
        REFERENCES public.roles (store_id, id) ON DELETE RESTRICT,
    CONSTRAINT fk_role_permissions_permission FOREIGN KEY (permission_id)
        REFERENCES public.permissions (id) ON DELETE RESTRICT
);

CREATE TABLE IF NOT EXISTS public.store_domains (
    id uuid PRIMARY KEY,
    store_id uuid NOT NULL,
    hostname varchar(253) NOT NULL,
    verification_status varchar(32) NOT NULL,
    ssl_status varchar(32) NOT NULL,
    created_at timestamptz NOT NULL,
    CONSTRAINT uq_store_domains_store_id_id UNIQUE (store_id, id),
    CONSTRAINT uq_store_domains_hostname UNIQUE (hostname),
    CONSTRAINT fk_store_domains_store FOREIGN KEY (store_id)
        REFERENCES public.stores (id) ON DELETE RESTRICT,
    CONSTRAINT ck_store_domains_hostname_lowercase CHECK (hostname = lower(hostname)),
    CONSTRAINT ck_store_domains_verification_status
        CHECK (verification_status IN ('pending', 'verified', 'failed')),
    CONSTRAINT ck_store_domains_ssl_status
        CHECK (ssl_status IN ('pending', 'active', 'failed', 'not_configured'))
);

CREATE OR REPLACE FUNCTION public.matjari_current_tenant_id()
RETURNS uuid
LANGUAGE sql
STABLE
PARALLEL SAFE
AS $function$
    SELECT NULLIF(current_setting('app.current_tenant_id', true), '')::uuid
$function$;

-- Tenant-owned tables are protected even when queried by their owner.
ALTER TABLE public.stores ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.stores FORCE ROW LEVEL SECURITY;
ALTER TABLE public.store_ownerships ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.store_ownerships FORCE ROW LEVEL SECURITY;
ALTER TABLE public.store_memberships ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.store_memberships FORCE ROW LEVEL SECURITY;
ALTER TABLE public.roles ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.roles FORCE ROW LEVEL SECURITY;
ALTER TABLE public.membership_roles ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.membership_roles FORCE ROW LEVEL SECURITY;
ALTER TABLE public.role_permissions ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.role_permissions FORCE ROW LEVEL SECURITY;
ALTER TABLE public.store_domains ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.store_domains FORCE ROW LEVEL SECURITY;

DROP POLICY IF EXISTS stores_tenant_scope ON public.stores;
CREATE POLICY stores_tenant_scope ON public.stores
    USING (id = public.matjari_current_tenant_id())
    WITH CHECK (id = public.matjari_current_tenant_id());

DROP POLICY IF EXISTS store_ownerships_tenant_scope ON public.store_ownerships;
CREATE POLICY store_ownerships_tenant_scope ON public.store_ownerships
    USING (store_id = public.matjari_current_tenant_id())
    WITH CHECK (store_id = public.matjari_current_tenant_id());

DROP POLICY IF EXISTS store_memberships_tenant_scope ON public.store_memberships;
CREATE POLICY store_memberships_tenant_scope ON public.store_memberships
    USING (store_id = public.matjari_current_tenant_id())
    WITH CHECK (store_id = public.matjari_current_tenant_id());

DROP POLICY IF EXISTS roles_tenant_scope ON public.roles;
CREATE POLICY roles_tenant_scope ON public.roles
    USING (store_id = public.matjari_current_tenant_id())
    WITH CHECK (store_id = public.matjari_current_tenant_id());

DROP POLICY IF EXISTS membership_roles_tenant_scope ON public.membership_roles;
CREATE POLICY membership_roles_tenant_scope ON public.membership_roles
    USING (store_id = public.matjari_current_tenant_id())
    WITH CHECK (store_id = public.matjari_current_tenant_id());

DROP POLICY IF EXISTS role_permissions_tenant_scope ON public.role_permissions;
CREATE POLICY role_permissions_tenant_scope ON public.role_permissions
    USING (store_id = public.matjari_current_tenant_id())
    WITH CHECK (store_id = public.matjari_current_tenant_id());

DROP POLICY IF EXISTS store_domains_tenant_scope ON public.store_domains;
CREATE POLICY store_domains_tenant_scope ON public.store_domains
    USING (store_id = public.matjari_current_tenant_id())
    WITH CHECK (store_id = public.matjari_current_tenant_id());

-- Verified hostnames are public routing metadata. This SELECT-only policy lets
-- the resolver map a verified Host header before a tenant context exists.
DROP POLICY IF EXISTS store_domains_verified_host_lookup ON public.store_domains;
CREATE POLICY store_domains_verified_host_lookup ON public.store_domains
    FOR SELECT
    USING (verification_status = 'verified');

REVOKE ALL ON public.users, public.stores, public.store_ownerships,
    public.store_memberships, public.roles, public.permissions,
    public.membership_roles, public.role_permissions, public.store_domains
    FROM PUBLIC;

GRANT USAGE ON SCHEMA public TO matjari_app;
GRANT SELECT, INSERT, UPDATE, DELETE ON public.users, public.stores,
    public.store_ownerships, public.store_memberships, public.roles,
    public.permissions, public.membership_roles, public.role_permissions,
    public.store_domains
    TO matjari_app;
