DROP TRIGGER IF EXISTS trg_audit_events_append_only ON public.audit_events;
DROP FUNCTION IF EXISTS public.reject_audit_event_mutation();
DROP POLICY IF EXISTS audit_events_tenant_scope ON public.audit_events;
DROP TABLE IF EXISTS public.audit_events;
