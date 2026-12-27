UPDATE public.store_onboarding_steps
SET is_required = true, updated_at = now()
WHERE step_key IN ('contact', 'delivery')
  AND is_required = false;
