-- Roll back MATJARI migration 0011.
DROP TRIGGER IF EXISTS trg_order_status_history_append_only ON public.order_status_history;
DROP FUNCTION IF EXISTS public.reject_order_status_history_mutation();
DROP TABLE IF EXISTS public.order_status_history;
DROP TABLE IF EXISTS public.orders;
DROP TABLE IF EXISTS public.merchant_order_statuses;
