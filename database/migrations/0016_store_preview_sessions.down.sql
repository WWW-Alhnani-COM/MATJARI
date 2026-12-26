-- MATJARI migration 0016 rollback: remove persisted storefront preview sessions.
DROP TABLE IF EXISTS public.store_preview_sessions;
