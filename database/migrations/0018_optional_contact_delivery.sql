-- MATJARI migration 0018: contact and delivery are recommendations, not publish blockers.
UPDATE public.store_onboarding_steps
SET is_required = false, updated_at = now()
WHERE step_key IN ('contact', 'delivery')
  AND is_required = true;
