-- MATJARI migration 0015 rollback: remove contact and delivery setup data.
DROP TABLE IF EXISTS public.store_delivery_regions;
DROP TABLE IF EXISTS public.store_contact_methods;
