-- Enforce the SRS rule: one primary-owned store per account.
-- Employee memberships and co-owner relationships across other stores remain permitted.
DROP INDEX IF EXISTS public."IX_store_ownerships_user_id";
CREATE UNIQUE INDEX "IX_store_ownerships_user_id"
    ON public.store_ownerships (user_id)
    WHERE ownership_type = 'primary';
