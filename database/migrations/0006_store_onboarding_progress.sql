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


-- Backfill stores created before this migration so every existing merchant gets a resumable checklist.
INSERT INTO public.store_onboarding_steps
    (store_id, step_key, sort_order, status, is_required, updated_at, completed_at)
SELECT store_record.id, step.step_key, step.sort_order, step.status, true,
       store_record.created_at,
       CASE WHEN step.status = 'completed' THEN store_record.created_at ELSE NULL END
FROM public.stores AS store_record
CROSS JOIN (VALUES
    ('store_created', 0, 'completed'),
    ('activity', 1, 'pending'),
    ('store_identity', 2, 'pending'),
    ('template', 3, 'pending'),
    ('visual_identity', 4, 'pending'),
    ('first_product', 5, 'pending'),
    ('contact', 6, 'pending'),
    ('delivery', 7, 'pending'),
    ('preview', 8, 'pending'),
    ('publish', 9, 'pending')
) AS step(step_key, sort_order, status)
ON CONFLICT (store_id, step_key) DO NOTHING;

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
