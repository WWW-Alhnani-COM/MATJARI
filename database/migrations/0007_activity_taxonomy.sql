-- MATJARI migration 0007: global, data-driven three-level activity taxonomy.
CREATE TABLE public.activity_categories (
    id uuid PRIMARY KEY,
    parent_id uuid NULL,
    key varchar(80) NOT NULL,
    level smallint NOT NULL,
    name_ar varchar(160) NOT NULL,
    name_en varchar(160) NOT NULL,
    description_ar varchar(500) NULL,
    description_en varchar(500) NULL,
    is_active boolean NOT NULL DEFAULT true,
    is_selectable boolean NOT NULL DEFAULT false,
    sort_order integer NOT NULL DEFAULT 0,
    created_at timestamptz NOT NULL,
    updated_at timestamptz NOT NULL,
    CONSTRAINT fk_activity_categories_parent FOREIGN KEY (parent_id)
        REFERENCES public.activity_categories (id) ON DELETE RESTRICT,
    CONSTRAINT ck_activity_categories_level CHECK (level BETWEEN 1 AND 3),
    CONSTRAINT ck_activity_categories_parent_level CHECK
        ((level = 1 AND parent_id IS NULL) OR (level IN (2, 3) AND parent_id IS NOT NULL)),
    CONSTRAINT ck_activity_categories_key CHECK (length(key) BETWEEN 1 AND 80 AND key = lower(key) AND key !~ '[^a-z0-9-]' AND key NOT LIKE '-%' AND key NOT LIKE '%-' AND key NOT LIKE '%--%'),
    CONSTRAINT ck_activity_categories_names CHECK (length(btrim(name_ar)) > 0 AND length(btrim(name_en)) > 0)
);
CREATE UNIQUE INDEX ux_activity_categories_root_key
    ON public.activity_categories (key) WHERE parent_id IS NULL;
CREATE UNIQUE INDEX ux_activity_categories_child_key
    ON public.activity_categories (parent_id, key) WHERE parent_id IS NOT NULL;
CREATE INDEX ix_activity_categories_level_active_sort
    ON public.activity_categories (level, is_active, sort_order);
CREATE INDEX ix_activity_categories_parent
    ON public.activity_categories (parent_id);

CREATE FUNCTION public.matjari_validate_activity_parent() RETURNS trigger
LANGUAGE plpgsql AS $$
DECLARE parent_level smallint;
BEGIN
    IF NEW.level = 1 THEN
        IF NEW.parent_id IS NOT NULL THEN
            RAISE EXCEPTION 'Level 1 activity cannot have a parent' USING ERRCODE = '23514';
        END IF;
        RETURN NEW;
    END IF;
    IF NEW.parent_id IS NULL THEN
        RAISE EXCEPTION 'Level 2 and 3 activities require a parent' USING ERRCODE = '23514';
    END IF;
    SELECT level INTO parent_level
    FROM public.activity_categories
    WHERE id = NEW.parent_id
    FOR KEY SHARE;
    IF parent_level IS NULL OR parent_level <> NEW.level - 1 THEN
        RAISE EXCEPTION 'Activity parent must be exactly one level above' USING ERRCODE = '23514';
    END IF;
    RETURN NEW;
END;
$$;
CREATE TRIGGER trg_activity_categories_parent
BEFORE INSERT OR UPDATE OF parent_id, level ON public.activity_categories
FOR EACH ROW EXECUTE FUNCTION public.matjari_validate_activity_parent();

-- Yemen-first seed catalogue. New activities and translations are data changes, not code changes.
INSERT INTO public.activity_categories
(id, parent_id, key, level, name_ar, name_en, is_active, is_selectable, sort_order, created_at, updated_at)
VALUES
('10000000-0000-4000-8000-000000000001', NULL, 'fashion', 1, 'الأزياء والملابس', 'Fashion & Clothing', true, false, 10, now(), now()),
('10000000-0000-4000-8000-000000000002', NULL, 'perfumes', 1, 'العطور', 'Perfumes', true, false, 20, now(), now()),
('10000000-0000-4000-8000-000000000003', NULL, 'electronics', 1, 'الإلكترونيات', 'Electronics', true, false, 30, now(), now()),
('10000000-0000-4000-8000-000000000004', NULL, 'home-living', 1, 'المنزل والأثاث', 'Home & Furniture', true, false, 40, now(), now()),
('10000000-0000-4000-8000-000000000005', NULL, 'beauty', 1, 'الجمال والعناية', 'Beauty & Care', true, false, 50, now(), now()),
('10000000-0000-4000-8000-000000000006', NULL, 'food-grocery', 1, 'الأغذية والبقالة', 'Food & Grocery', true, false, 60, now(), now()),
('10000000-0000-4000-8000-000000000007', NULL, 'gifts', 1, 'الهدايا والإكسسوارات', 'Gifts & Accessories', true, false, 70, now(), now()),
('10000000-0000-4000-8000-000000000008', NULL, 'sports', 1, 'الرياضة والأنشطة الخارجية', 'Sports & Outdoors', true, false, 80, now(), now());

INSERT INTO public.activity_categories
(id, parent_id, key, level, name_ar, name_en, is_active, is_selectable, sort_order, created_at, updated_at)
VALUES
('20000000-0000-4000-8000-000000000001', '10000000-0000-4000-8000-000000000001', 'mens-clothing', 2, 'ملابس رجالية', 'Men''s Clothing', true, true, 10, now(), now()),
('20000000-0000-4000-8000-000000000002', '10000000-0000-4000-8000-000000000001', 'womens-clothing', 2, 'ملابس نسائية', 'Women''s Clothing', true, true, 20, now(), now()),
('20000000-0000-4000-8000-000000000003', '10000000-0000-4000-8000-000000000002', 'mens-perfumes', 2, 'عطور رجالية', 'Men''s Perfumes', true, true, 10, now(), now()),
('20000000-0000-4000-8000-000000000004', '10000000-0000-4000-8000-000000000002', 'womens-perfumes', 2, 'عطور نسائية', 'Women''s Perfumes', true, true, 20, now(), now()),
('20000000-0000-4000-8000-000000000005', '10000000-0000-4000-8000-000000000003', 'phones-accessories', 2, 'الهواتف وملحقاتها', 'Phones & Accessories', true, true, 10, now(), now()),
('20000000-0000-4000-8000-000000000006', '10000000-0000-4000-8000-000000000003', 'computers', 2, 'الحواسيب وملحقاتها', 'Computers & Accessories', true, true, 20, now(), now()),
('20000000-0000-4000-8000-000000000007', '10000000-0000-4000-8000-000000000004', 'furniture', 2, 'الأثاث', 'Furniture', true, true, 10, now(), now()),
('20000000-0000-4000-8000-000000000008', '10000000-0000-4000-8000-000000000004', 'home-tools', 2, 'الأدوات المنزلية', 'Home Tools', true, true, 20, now(), now()),
('20000000-0000-4000-8000-000000000009', '10000000-0000-4000-8000-000000000005', 'skincare', 2, 'العناية بالبشرة', 'Skincare', true, true, 10, now(), now()),
('20000000-0000-4000-8000-000000000010', '10000000-0000-4000-8000-000000000005', 'cosmetics', 2, 'مستحضرات التجميل', 'Cosmetics', true, true, 20, now(), now()),
('20000000-0000-4000-8000-000000000011', '10000000-0000-4000-8000-000000000006', 'grocery', 2, 'مواد غذائية وبقالة', 'Grocery', true, true, 10, now(), now()),
('20000000-0000-4000-8000-000000000012', '10000000-0000-4000-8000-000000000006', 'food-products', 2, 'منتجات غذائية', 'Food Products', true, true, 20, now(), now()),
('20000000-0000-4000-8000-000000000013', '10000000-0000-4000-8000-000000000007', 'gifts', 2, 'هدايا', 'Gifts', true, true, 10, now(), now()),
('20000000-0000-4000-8000-000000000014', '10000000-0000-4000-8000-000000000007', 'accessories', 2, 'إكسسوارات', 'Accessories', true, true, 20, now(), now()),
('20000000-0000-4000-8000-000000000015', '10000000-0000-4000-8000-000000000008', 'sportswear', 2, 'ملابس ومستلزمات رياضية', 'Sportswear', true, true, 10, now(), now()),
('20000000-0000-4000-8000-000000000016', '10000000-0000-4000-8000-000000000008', 'sports-equipment', 2, 'معدات رياضية', 'Sports Equipment', true, true, 20, now(), now());

-- The runtime role may read the global catalogue but cannot mutate it.
REVOKE ALL ON public.activity_categories FROM PUBLIC;
GRANT SELECT ON public.activity_categories TO matjari_app;
REVOKE INSERT, UPDATE, DELETE ON public.activity_categories FROM matjari_app;
),
    CONSTRAINT ck_activity_categories_names CHECK (length(btrim(name_ar)) > 0 AND length(btrim(name_en)) > 0)
);
CREATE UNIQUE INDEX ux_activity_categories_root_key
    ON public.activity_categories (key) WHERE parent_id IS NULL;
CREATE UNIQUE INDEX ux_activity_categories_child_key
    ON public.activity_categories (parent_id, key) WHERE parent_id IS NOT NULL;
CREATE INDEX ix_activity_categories_level_active_sort
    ON public.activity_categories (level, is_active, sort_order);
CREATE INDEX ix_activity_categories_parent
    ON public.activity_categories (parent_id);

CREATE FUNCTION public.matjari_validate_activity_parent() RETURNS trigger
LANGUAGE plpgsql AS $$
DECLARE parent_level smallint;
BEGIN
    IF NEW.level = 1 THEN
        IF NEW.parent_id IS NOT NULL THEN
            RAISE EXCEPTION 'Level 1 activity cannot have a parent' USING ERRCODE = '23514';
        END IF;
        RETURN NEW;
    END IF;
    IF NEW.parent_id IS NULL THEN
        RAISE EXCEPTION 'Level 2 and 3 activities require a parent' USING ERRCODE = '23514';
    END IF;
    SELECT level INTO parent_level
    FROM public.activity_categories
    WHERE id = NEW.parent_id
    FOR KEY SHARE;
    IF parent_level IS NULL OR parent_level <> NEW.level - 1 THEN
        RAISE EXCEPTION 'Activity parent must be exactly one level above' USING ERRCODE = '23514';
    END IF;
    RETURN NEW;
END;
$$;
CREATE TRIGGER trg_activity_categories_parent
BEFORE INSERT OR UPDATE OF parent_id, level ON public.activity_categories
FOR EACH ROW EXECUTE FUNCTION public.matjari_validate_activity_parent();

-- Yemen-first seed catalogue. New activities and translations are data changes, not code changes.
INSERT INTO public.activity_categories
(id, parent_id, key, level, name_ar, name_en, is_active, is_selectable, sort_order, created_at, updated_at)
VALUES
('10000000-0000-4000-8000-000000000001', NULL, 'fashion', 1, 'الأزياء والملابس', 'Fashion & Clothing', true, false, 10, now(), now()),
('10000000-0000-4000-8000-000000000002', NULL, 'perfumes', 1, 'العطور', 'Perfumes', true, false, 20, now(), now()),
('10000000-0000-4000-8000-000000000003', NULL, 'electronics', 1, 'الإلكترونيات', 'Electronics', true, false, 30, now(), now()),
('10000000-0000-4000-8000-000000000004', NULL, 'home-living', 1, 'المنزل والأثاث', 'Home & Furniture', true, false, 40, now(), now()),
('10000000-0000-4000-8000-000000000005', NULL, 'beauty', 1, 'الجمال والعناية', 'Beauty & Care', true, false, 50, now(), now()),
('10000000-0000-4000-8000-000000000006', NULL, 'food-grocery', 1, 'الأغذية والبقالة', 'Food & Grocery', true, false, 60, now(), now()),
('10000000-0000-4000-8000-000000000007', NULL, 'gifts', 1, 'الهدايا والإكسسوارات', 'Gifts & Accessories', true, false, 70, now(), now()),
('10000000-0000-4000-8000-000000000008', NULL, 'sports', 1, 'الرياضة والأنشطة الخارجية', 'Sports & Outdoors', true, false, 80, now(), now()),
('20000000-0000-4000-8000-000000000001', '10000000-0000-4000-8000-000000000001', 'mens-clothing', 2, 'ملابس رجالية', 'Men''s Clothing', true, true, 10, now(), now()),
('20000000-0000-4000-8000-000000000002', '10000000-0000-4000-8000-000000000001', 'womens-clothing', 2, 'ملابس نسائية', 'Women''s Clothing', true, true, 20, now(), now()),
('20000000-0000-4000-8000-000000000003', '10000000-0000-4000-8000-000000000002', 'mens-perfumes', 2, 'عطور رجالية', 'Men''s Perfumes', true, true, 10, now(), now()),
('20000000-0000-4000-8000-000000000004', '10000000-0000-4000-8000-000000000002', 'womens-perfumes', 2, 'عطور نسائية', 'Women''s Perfumes', true, true, 20, now(), now()),
('20000000-0000-4000-8000-000000000005', '10000000-0000-4000-8000-000000000003', 'phones-accessories', 2, 'الهواتف وملحقاتها', 'Phones & Accessories', true, true, 10, now(), now()),
('20000000-0000-4000-8000-000000000006', '10000000-0000-4000-8000-000000000003', 'computers', 2, 'الحواسيب وملحقاتها', 'Computers & Accessories', true, true, 20, now(), now()),
('20000000-0000-4000-8000-000000000007', '10000000-0000-4000-8000-000000000004', 'furniture', 2, 'الأثاث', 'Furniture', true, true, 10, now(), now()),
('20000000-0000-4000-8000-000000000008', '10000000-0000-4000-8000-000000000004', 'home-tools', 2, 'الأدوات المنزلية', 'Home Tools', true, true, 20, now(), now()),
('20000000-0000-4000-8000-000000000009', '10000000-0000-4000-8000-000000000005', 'skincare', 2, 'العناية بالبشرة', 'Skincare', true, true, 10, now(), now()),
('20000000-0000-4000-8000-000000000010', '10000000-0000-4000-8000-000000000005', 'cosmetics', 2, 'مستحضرات التجميل', 'Cosmetics', true, true, 20, now(), now()),
('20000000-0000-4000-8000-000000000011', '10000000-0000-4000-8000-000000000006', 'grocery', 2, 'مواد غذائية وبقالة', 'Grocery', true, true, 10, now(), now()),
('20000000-0000-4000-8000-000000000012', '10000000-0000-4000-8000-000000000006', 'food-products', 2, 'منتجات غذائية', 'Food Products', true, true, 20, now(), now()),
('20000000-0000-4000-8000-000000000013', '10000000-0000-4000-8000-000000000007', 'gifts', 2, 'هدايا', 'Gifts', true, true, 10, now(), now()),
('20000000-0000-4000-8000-000000000014', '10000000-0000-4000-8000-000000000007', 'accessories', 2, 'إكسسوارات', 'Accessories', true, true, 20, now(), now()),
('20000000-0000-4000-8000-000000000015', '10000000-0000-4000-8000-000000000008', 'sportswear', 2, 'ملابس ومستلزمات رياضية', 'Sportswear', true, true, 10, now(), now()),
('20000000-0000-4000-8000-000000000016', '10000000-0000-4000-8000-000000000008', 'sports-equipment', 2, 'معدات رياضية', 'Sports Equipment', true, true, 20, now(), now());

-- The runtime role may read the global catalogue but cannot mutate it.
REVOKE ALL ON public.activity_categories FROM PUBLIC;
GRANT SELECT ON public.activity_categories TO matjari_app;
REVOKE INSERT, UPDATE, DELETE ON public.activity_categories FROM matjari_app;
