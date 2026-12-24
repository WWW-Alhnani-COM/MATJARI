-- MATJARI migration 0008: persist the selected global activity on each merchant store.
ALTER TABLE public.stores
    ADD COLUMN activity_category_id uuid NULL;

ALTER TABLE public.stores
    ADD CONSTRAINT fk_stores_activity_category
    FOREIGN KEY (activity_category_id)
    REFERENCES public.activity_categories (id)
    ON DELETE RESTRICT;

CREATE INDEX ix_stores_activity_category_id
    ON public.stores (activity_category_id);
