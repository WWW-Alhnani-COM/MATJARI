-- Roll back MATJARI migration 0012.
DROP INDEX IF EXISTS public.ux_order_status_history_store_order_request_key;
ALTER TABLE public.order_status_history
    DROP COLUMN IF EXISTS request_key;
