-- MATJARI migration 0015: tenant-scoped customer contact channels and merchant-managed delivery fees.
CREATE TABLE public.store_contact_methods (
    store_id uuid NOT NULL,
    id uuid NOT NULL,
    method_type varchar(24) NOT NULL,
    label varchar(80) NOT NULL,
    value varchar(500) NOT NULL,
    sort_order integer NOT NULL DEFAULT 0,
    is_primary boolean NOT NULL DEFAULT false,
    is_active boolean NOT NULL DEFAULT true,
    created_at timestamptz NOT NULL,
    updated_at timestamptz NOT NULL,
    CONSTRAINT pk_store_contact_methods PRIMARY KEY (store_id, id),
    CONSTRAINT fk_store_contact_methods_store FOREIGN KEY (store_id)
        REFERENCES public.stores (id) ON DELETE RESTRICT,
    CONSTRAINT ck_store_contact_methods_type CHECK (method_type IN ('whatsapp','phone','email','instagram','facebook','tiktok','snapchat','telegram','website','x')),
    CONSTRAINT ck_store_contact_methods_label CHECK (length(btrim(label)) BETWEEN 1 AND 80),
    CONSTRAINT ck_store_contact_methods_value CHECK (length(btrim(value)) BETWEEN 2 AND 500),
    CONSTRAINT ck_store_contact_methods_sort_order CHECK (sort_order BETWEEN 0 AND 10000)
);
CREATE INDEX ix_store_contact_methods_store_sort
    ON public.store_contact_methods (store_id, sort_order);
CREATE UNIQUE INDEX uq_store_contact_methods_primary
    ON public.store_contact_methods (store_id)
    WHERE is_primary = true AND is_active = true;

ALTER TABLE public.store_contact_methods ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.store_contact_methods FORCE ROW LEVEL SECURITY;
CREATE POLICY store_contact_methods_tenant_scope ON public.store_contact_methods
    USING (store_id = public.matjari_current_tenant_id())
    WITH CHECK (store_id = public.matjari_current_tenant_id());
REVOKE ALL ON public.store_contact_methods FROM PUBLIC;
GRANT SELECT, INSERT, UPDATE ON public.store_contact_methods TO matjari_app;

CREATE TABLE public.store_delivery_regions (
    store_id uuid NOT NULL,
    id uuid NOT NULL,
    region_key varchar(80) NOT NULL,
    name varchar(120) NOT NULL,
    fee numeric(18,2) NOT NULL,
    currency varchar(3) NOT NULL,
    min_days smallint NOT NULL DEFAULT 0,
    max_days smallint NOT NULL DEFAULT 0,
    is_active boolean NOT NULL DEFAULT true,
    created_at timestamptz NOT NULL,
    updated_at timestamptz NOT NULL,
    CONSTRAINT pk_store_delivery_regions PRIMARY KEY (store_id, id),
    CONSTRAINT fk_store_delivery_regions_store FOREIGN KEY (store_id)
        REFERENCES public.stores (id) ON DELETE RESTRICT,
    CONSTRAINT ck_store_delivery_regions_key_lowercase CHECK (region_key = lower(region_key)),
    CONSTRAINT ck_store_delivery_regions_fee_nonnegative CHECK (fee >= 0),
    CONSTRAINT ck_store_delivery_regions_currency_uppercase CHECK (currency = upper(currency)),
    CONSTRAINT ck_store_delivery_regions_estimated_days CHECK (min_days BETWEEN 0 AND 90 AND max_days BETWEEN min_days AND 90),
    CONSTRAINT ck_store_delivery_regions_name CHECK (length(btrim(name)) BETWEEN 2 AND 120)
);
CREATE UNIQUE INDEX uq_store_delivery_regions_store_key
    ON public.store_delivery_regions (store_id, region_key);
CREATE INDEX ix_store_delivery_regions_store_active
    ON public.store_delivery_regions (store_id, is_active);

ALTER TABLE public.store_delivery_regions ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.store_delivery_regions FORCE ROW LEVEL SECURITY;
CREATE POLICY store_delivery_regions_tenant_scope ON public.store_delivery_regions
    USING (store_id = public.matjari_current_tenant_id())
    WITH CHECK (store_id = public.matjari_current_tenant_id());
REVOKE ALL ON public.store_delivery_regions FROM PUBLIC;
GRANT SELECT, INSERT, UPDATE ON public.store_delivery_regions TO matjari_app;
