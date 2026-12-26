-- MATJARI migration 0014 rollback: remove the tenant-scoped product catalogue.
DROP TABLE IF EXISTS public.products;
