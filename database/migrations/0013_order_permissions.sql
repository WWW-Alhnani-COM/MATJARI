-- MATJARI migration 0013: seed merchant order permissions.
INSERT INTO public.permissions (id, key, description)
VALUES
    ('6c1c6e4b-5d4b-4c8a-9a7f-7d7a3a2f0011', 'orders.read', 'Read store orders and order history'),
    ('6c1c6e4b-5d4b-4c8a-9a7f-7d7a3a2f0012', 'orders.manage', 'Manage order transitions and merchant order statuses')
ON CONFLICT (key) DO NOTHING;

-- The permission catalogue is platform-owned reference data. Runtime code may
-- read it and migrations may seed it, but the application role cannot mutate it.
REVOKE INSERT, UPDATE, DELETE ON public.permissions FROM matjari_app;
