-- Restore the previous non-unique lookup index.
DROP INDEX IF EXISTS public."IX_store_ownerships_user_id";
CREATE INDEX "IX_store_ownerships_user_id" ON public.store_ownerships (user_id);
