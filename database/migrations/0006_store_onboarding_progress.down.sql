DROP POLICY IF EXISTS store_onboarding_steps_tenant_scope ON public.store_onboarding_steps;
DROP TABLE IF EXISTS public.store_onboarding_steps;
-- Keep the shared store.manage permission catalogue entry on rollback, as tenant roles may reference it.
