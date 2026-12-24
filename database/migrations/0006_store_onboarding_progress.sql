-- MATJARI migration 0006: persisted merchant onboarding checklist.
CREATE TABLE public.store_onboarding_steps (
    store_id uuid NOT NULL,
    step_key varchar(64) NOT NULL CHECK (length(step_key) BETWEEN 1 AND 64),
    sort_order integer NOT NULL CHECK (sort_order >= 0),
    status varchar(24) NOT NULL CHECK (status IN ('pending', 'in_progress', 'deferred', 'completed')),
    is_required boolean NOT NULL DEFAULT true,
    updated_at timestamptz NOT NULL,
    completed_at timestamptz,
    CONSTRAINT pk_store_onboarding_steps PRIMARY KEY (store_id, step_key),
    CONSTRAINT uq_store_onboarding_steps_store_sort UNIQUE (store_id, sort_order),
    CONSTRAINT fk_store_onboarding_steps_store FOREIGN KEY (store_id)
        REFERENCES public.stores (id) ON DELETE RESTRICT,
    CONSTRAINT ck_store_onboarding_completed_timestamp
        CHECK ((status = 'completed' AND completed_at IS NOT NULL) OR (status <> 'completed' AND completed_at IS NULL))
);
CREATE INDEX ix_store_onboarding_steps_store_status
    ON public.store_onboarding_steps (store_id, status);

ALTER TABLE public.store_onboarding_steps ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.store_onboarding_steps FORCE ROW LEVEL SECURITY;
CREATE POLICY store_onboarding_steps_tenant_scope ON public.store_onboarding_steps
    USING (store_id = public.matjari_current_tenant_id())
    WITH CHECK (store_id = public.matjari_current_tenant_id());

REVOKE ALL ON public.store_onboarding_steps FROM PUBLIC;
GRANT SELECT, INSERT, UPDATE ON public.store_onboarding_steps TO matjari_app;

INSERT INTO public.permissions (id, key, description)
VALUES ('6c1c6e4b-5d4b-4c8a-9a7f-7d7a3a2f0002', 'store.manage', 'Manage store settings and onboarding')
ON CONFLICT (key) DO NOTHING;
