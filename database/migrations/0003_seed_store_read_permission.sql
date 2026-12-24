-- Seed the first permission used by the merchant store overview endpoint.
-- ON CONFLICT DO NOTHING preserves any pre-existing platform-managed permission record.
INSERT INTO public.permissions (id, key, description)
VALUES ('6c1c6e4b-5d4b-4c8a-9a7f-7d7a3a2f0001', 'store.read', 'Read store overview')
ON CONFLICT (key) DO NOTHING;
