-- MATJARI migration 0009: add optional store description.
ALTER TABLE public.stores
    ADD COLUMN description varchar(1000) NULL;
