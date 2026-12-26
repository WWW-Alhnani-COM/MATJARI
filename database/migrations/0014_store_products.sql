-- MATJARI migration 0014: tenant-scoped product catalogue used by onboarding and storefront publication.
CREATE TABLE public.products (
    store_id uuid NOT NULL,
    id uuid NOT NULL,
    slug varchar(120) NOT NULL,
    name varchar(160) NOT NULL,
    description varchar(4000) NULL,
    price numeric(18,2) NOT NULL,
    compare_at_price numeric(18,2) NULL,
    currency varchar(3) NOT NULL,
    sku varchar(64) NULL,
    attributes jsonb NOT NULL DEFAULT '{}'::jsonb,
    status varchar(16) NOT NULL DEFAULT 'draft',
    created_at timestamptz NOT NULL,
    updated_at timestamptz NOT NULL,
    CONSTRAINT pk_products PRIMARY KEY (store_id, id),
    CONSTRAINT fk_products_store FOREIGN KEY (store_id)
        REFERENCES public.stores (id) ON DELETE RESTRICT,
    CONSTRAINT ck_products_slug_lowercase CHECK (slug = lower(slug)),
    CONSTRAINT ck_products_price_nonnegative CHECK (price >= 0),
    CONSTRAINT ck_products_compare_at_price CHECK (compare_at_price IS NULL OR compare_at_price >= price),
    CONSTRAINT ck_products_currency_uppercase CHECK (currency = upper(currency)),
    CONSTRAINT ck_products_status CHECK (status IN ('draft', 'active', 'archived')),
    CONSTRAINT ck_products_attributes_object CHECK (jsonb_typeof(attributes) = 'object')
);

CREATE UNIQUE INDEX uq_products_store_slug ON public.products (store_id, slug);
CREATE UNIQUE INDEX uq_products_store_sku ON public.products (store_id, sku)
    WHERE sku IS NOT NULL;
CREATE INDEX ix_products_store_status_created ON public.products (store_id, status, created_at DESC);

-- Product data is tenant-owned; forced RLS protects even table owners from accidental cross-store access.
ALTER TABLE public.products ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.products FORCE ROW LEVEL SECURITY;
CREATE POLICY products_tenant_scope ON public.products
    USING (store_id = public.matjari_current_tenant_id())
    WITH CHECK (store_id = public.matjari_current_tenant_id());

REVOKE ALL ON public.products FROM PUBLIC;
GRANT SELECT, INSERT, UPDATE ON public.products TO matjari_app;
