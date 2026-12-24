-- MATJARI migration 0005: tenant-scoped, append-only audit events.
CREATE TABLE public.audit_events (
    id uuid PRIMARY KEY, store_id uuid NOT NULL, actor_user_id uuid NOT NULL,
    action varchar(120) NOT NULL CHECK (length(action) BETWEEN 1 AND 120),
    resource_type varchar(80) NOT NULL CHECK (length(resource_type) BETWEEN 1 AND 80),
    resource_id uuid NOT NULL, occurred_at timestamptz NOT NULL,
    correlation_id varchar(128), ip_address varchar(64), user_agent varchar(512),
    metadata jsonb NOT NULL DEFAULT '{}'::jsonb,
    CONSTRAINT fk_audit_events_store FOREIGN KEY (store_id) REFERENCES public.stores (id) ON DELETE RESTRICT,
    CONSTRAINT fk_audit_events_actor FOREIGN KEY (actor_user_id) REFERENCES public.users (id) ON DELETE RESTRICT
);
CREATE INDEX ix_audit_events_actor ON public.audit_events (actor_user_id);
CREATE INDEX ix_audit_events_store_occurred ON public.audit_events (store_id, occurred_at DESC);
CREATE INDEX ix_audit_events_store_actor_occurred ON public.audit_events (store_id, actor_user_id, occurred_at DESC);
ALTER TABLE public.audit_events ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.audit_events FORCE ROW LEVEL SECURITY;
CREATE POLICY audit_events_tenant_scope ON public.audit_events
    USING (store_id = public.matjari_current_tenant_id())
    WITH CHECK (store_id = public.matjari_current_tenant_id());
CREATE OR REPLACE FUNCTION public.reject_audit_event_mutation()
RETURNS trigger LANGUAGE plpgsql AS $function$
BEGIN
    RAISE EXCEPTION 'audit_events are append-only' USING ERRCODE = '55000';
END;
$function$;
CREATE TRIGGER trg_audit_events_append_only BEFORE UPDATE OR DELETE ON public.audit_events
    FOR EACH ROW EXECUTE FUNCTION public.reject_audit_event_mutation();
REVOKE ALL ON public.audit_events FROM PUBLIC;
GRANT SELECT, INSERT ON public.audit_events TO matjari_app;
