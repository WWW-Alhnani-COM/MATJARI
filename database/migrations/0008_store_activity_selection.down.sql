DROP INDEX IF EXISTS public.ix_stores_activity_category_id;
ALTER TABLE public.stores DROP CONSTRAINT IF EXISTS fk_stores_activity_category;
ALTER TABLE public.stores DROP COLUMN IF EXISTS activity_category_id;
