-- MATJARI migration 0011: tenant-scoped order records, merchant status definitions and immutable status history.
CREATE TABLE public.merchant_order_statuses (
    id uuid NOT NULL,
    store_id uuid NOT NULL,
    key varchar(50) NOT NULL,
    arabic_label varchar(80) NOT NULL,
    english_label varchar(80) NOT NULL,
    phase smallint NOT NULL CHECK (phase BETWEEN 1 AND 5),
    sort_order integer NOT NULL DEFAULT 0 CHECK (sort_order >= 0),
    is_active boolean NOT NULL DEFAULT true,
    created_at timestamptz NOT NULL,
    CONSTRAINT pk_merchant_order_statuses PRIMARY KEY (store_id, id),
    CONSTRAINT uq_merchant_order_statuses_store_key UNIQUE (store_id, key),
    CONSTRAINT fk_merchant_order_statuses_store FOREIGN KEY (store_id) REFERENCES public.stores (id) ON DELETE RESTRICT,
    CONSTRAINT ck_merchant_order_statuses_key CHECK (key ~ '^[a-z][a-z0-9_]{1,47}$'),
    CONSTRAINT ck_merchant_order_statuses_ar_label CHECK (length(btrim(arabic_label)) BETWEEN 2 AND 80),
    CONSTRAINT ck_merchant_order_statuses_en_label CHECK (length(btrim(english_label)) BETWEEN 2 AND 80)
);
CREATE INDEX ix_merchant_order_statuses_store_phase_sort
    ON public.merchant_order_statuses (store_id, phase, sort_order);

CREATE TABLE public.orders (
    id uuid NOT NULL,
    store_id uuid NOT NULL,
    status varchar(32) NOT NULL DEFAULT 'Pending',
    merchant_status_id uuid NULL,
    created_at timestamptz NOT NULL,
    updated_at timestamptz NOT NULL,
    CONSTRAINT pk_orders PRIMARY KEY (store_id, id),
    CONSTRAINT fk_orders_store FOREIGN KEY (store_id) REFERENCES public.stores (id) ON DELETE RESTRICT,
    CONSTRAINT fk_orders_merchant_status FOREIGN KEY (store_id, merchant_status_id)
        REFERENCES public.merchant_order_statuses (store_id, id) ON DELETE RESTRICT,
    CONSTRAINT ck_orders_status CHECK (status IN ('Pending','Confirmed','Processing','Shipped','Delivered','Cancelled','Rejected','DeliveryFailed','ReturnRequested','Returned'))
);
CREATE INDEX ix_orders_store_created ON public.orders (store_id, created_at DESC);
CREATE INDEX ix_orders_store_status_created ON public.orders (store_id, status, created_at DESC);
CREATE INDEX ix_orders_store_merchant_status ON public.orders (store_id, merchant_status_id)
    WHERE merchant_status_id IS NOT NULL;

CREATE TABLE public.order_status_history (
    id uuid NOT NULL,
    store_id uuid NOT NULL,
    order_id uuid NOT NULL,
    from_status varchar(32) NULL,
    to_status varchar(32) NOT NULL,
    merchant_status_id uuid NULL,
    actor_user_id uuid NULL,
    occurred_at timestamptz NOT NULL,
    note varchar(500) NULL,
    CONSTRAINT pk_order_status_history PRIMARY KEY (store_id, id),
    CONSTRAINT fk_order_status_history_order FOREIGN KEY (store_id, order_id)
        REFERENCES public.orders (store_id, id) ON DELETE RESTRICT,
    CONSTRAINT fk_order_status_history_merchant_status FOREIGN KEY (store_id, merchant_status_id)
        REFERENCES public.merchant_order_statuses (store_id, id) ON DELETE RESTRICT,
    CONSTRAINT fk_order_status_history_actor FOREIGN KEY (actor_user_id)
        REFERENCES public.users (id) ON DELETE RESTRICT,
    CONSTRAINT ck_order_status_history_from_status CHECK (from_status IS NULL OR from_status IN ('Pending','Confirmed','Processing','Shipped','Delivered','Cancelled','Rejected','DeliveryFailed','ReturnRequested','Returned')),
    CONSTRAINT ck_order_status_history_to_status CHECK (to_status IN ('Pending','Confirmed','Processing','Shipped','Delivered','Cancelled','Rejected','DeliveryFailed','ReturnRequested','Returned')),
    CONSTRAINT ck_order_status_history_note CHECK (note IS NULL OR length(note) <= 500)
);
CREATE INDEX ix_order_status_history_store_order_time
    ON public.order_status_history (store_id, order_id, occurred_at DESC);
CREATE INDEX ix_order_status_history_store_time
    ON public.order_status_history (store_id, occurred_at DESC);
CREATE INDEX ix_order_status_history_actor_user
    ON public.order_status_history (actor_user_id);
CREATE INDEX ix_order_status_history_store_merchant_status
    ON public.order_status_history (store_id, merchant_status_id);

-- All tenant-owned commerce records fail closed without a transaction-local tenant identifier.
ALTER TABLE public.merchant_order_statuses ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.merchant_order_statuses FORCE ROW LEVEL SECURITY;
CREATE POLICY merchant_order_statuses_tenant_scope ON public.merchant_order_statuses
    USING (store_id = public.matjari_current_tenant_id())
    WITH CHECK (store_id = public.matjari_current_tenant_id());

ALTER TABLE public.orders ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.orders FORCE ROW LEVEL SECURITY;
CREATE POLICY orders_tenant_scope ON public.orders
    USING (store_id = public.matjari_current_tenant_id())
    WITH CHECK (store_id = public.matjari_current_tenant_id());

ALTER TABLE public.order_status_history ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.order_status_history FORCE ROW LEVEL SECURITY;
CREATE POLICY order_status_history_tenant_scope ON public.order_status_history
    USING (store_id = public.matjari_current_tenant_id())
    WITH CHECK (store_id = public.matjari_current_tenant_id());

-- Status history is append-only, including for the runtime application role.
CREATE OR REPLACE FUNCTION public.reject_order_status_history_mutation()
RETURNS trigger LANGUAGE plpgsql AS $function$
BEGIN
    RAISE EXCEPTION 'order_status_history is append-only' USING ERRCODE = '55000';
END;
$function$;
CREATE TRIGGER trg_order_status_history_append_only
    BEFORE UPDATE OR DELETE ON public.order_status_history
    FOR EACH ROW EXECUTE FUNCTION public.reject_order_status_history_mutation();

REVOKE ALL ON public.merchant_order_statuses, public.orders, public.order_status_history FROM PUBLIC;
GRANT SELECT, INSERT, UPDATE ON public.merchant_order_statuses TO matjari_app;
REVOKE DELETE ON public.merchant_order_statuses FROM matjari_app;
GRANT SELECT, INSERT, UPDATE ON public.orders TO matjari_app;
REVOKE DELETE ON public.orders FROM matjari_app;
GRANT SELECT, INSERT ON public.order_status_history TO matjari_app;
