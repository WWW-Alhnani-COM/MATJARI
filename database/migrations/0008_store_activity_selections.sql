-- MATJARI migration 0008: tenant-owned merchant activity selection.
CREATE TABLE public.store_activity_selections (
    store_id uuid PRIMARY KEY,
    activity_category_id uuid NOT NULL,
    selected_at timestamptz NOT NULL,
    CONSTRAINT fk_store_activity_selections_store
        FOREIGN KEY (store_id) REFERENCES public.stores(id) ON DELETE RESTRICT,
    CONSTRAINT fk_store_activity_selections_activity
        FOREIGN KEY (activity_category_id) REFERENCES public.activity_categories(id) ON DELETE RESTRICT
);
CREATE INDEX ix_store_activity_selections_activity
    ON public.store_activity_selections(activity_category_id);

ALTER TABLE public.store_activity_selections ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.store_activity_selections FORCE ROW LEVEL SECURITY;
CREATE POLICY store_activity_selections_tenant_scope
    ON public.store_activity_selections
    USING (store_id = public.matjari_current_tenant_id())
    WITH CHECK (store_id = public.matjari_current_tenant_id());

REVOKE ALL ON public.store_activity_selections FROM PUBLIC;
GRANT SELECT, INSERT, UPDATE ON public.store_activity_selections TO matjari_app;
