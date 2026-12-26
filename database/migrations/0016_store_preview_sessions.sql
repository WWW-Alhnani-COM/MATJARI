-- MATJARI migration 0016: persist reviewed storefront snapshots and invalidate them when setup data changes.
CREATE TABLE public.store_preview_sessions (
    store_id uuid NOT NULL,
    id uuid NOT NULL,
    configuration_fingerprint varchar(64) NOT NULL,
    created_at timestamptz NOT NULL,
    expires_at timestamptz NOT NULL,
    CONSTRAINT pk_store_preview_sessions PRIMARY KEY (store_id, id),
    CONSTRAINT fk_store_preview_sessions_store FOREIGN KEY (store_id)
        REFERENCES public.stores (id) ON DELETE RESTRICT,
    CONSTRAINT ck_store_preview_sessions_fingerprint
        CHECK (configuration_fingerprint ~ '^[0-9a-f]{64}$'),
    CONSTRAINT ck_store_preview_sessions_expiry CHECK (expires_at > created_at)
);
CREATE INDEX ix_store_preview_sessions_store_fingerprint_expiry
    ON public.store_preview_sessions (store_id, configuration_fingerprint, expires_at DESC);

ALTER TABLE public.store_preview_sessions ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.store_preview_sessions FORCE ROW LEVEL SECURITY;
CREATE POLICY store_preview_sessions_tenant_scope ON public.store_preview_sessions
    USING (store_id = public.matjari_current_tenant_id())
    WITH CHECK (store_id = public.matjari_current_tenant_id());

REVOKE ALL ON public.store_preview_sessions FROM PUBLIC;
GRANT SELECT, INSERT ON public.store_preview_sessions TO matjari_app;
