-- MATJARI migration 0012: persist order transition idempotency keys.
ALTER TABLE public.order_status_history
    ADD COLUMN request_key uuid NULL;

CREATE UNIQUE INDEX ux_order_status_history_store_order_request_key
    ON public.order_status_history (store_id, order_id, request_key)
    WHERE request_key IS NOT NULL;
