-- MATJARI migration 0010: adaptive master template and tenant store design.
CREATE TABLE public.store_templates (
    id uuid PRIMARY KEY,
    key varchar(80) NOT NULL UNIQUE,
    name_ar varchar(160) NOT NULL,
    name_en varchar(160) NOT NULL,
    description_ar varchar(500) NULL,
    description_en varchar(500) NULL,
    is_active boolean NOT NULL DEFAULT true,
    is_master boolean NOT NULL DEFAULT false,
    definition jsonb NOT NULL,
    created_at timestamptz NOT NULL,
    updated_at timestamptz NOT NULL
);

CREATE UNIQUE INDEX ux_store_templates_single_master
    ON public.store_templates (is_master) WHERE is_master = true;
CREATE INDEX ix_store_templates_active_master ON public.store_templates (is_active, is_master);

CREATE TABLE public.store_designs (
    store_id uuid PRIMARY KEY,
    template_id uuid NOT NULL,
    activity_profile_key varchar(80) NOT NULL,
    design_config jsonb NOT NULL DEFAULT '{"overrides":{}}'::jsonb,
    version integer NOT NULL DEFAULT 1 CHECK (version >= 1),
    updated_at timestamptz NOT NULL,
    CONSTRAINT fk_store_designs_store FOREIGN KEY (store_id)
        REFERENCES public.stores (id) ON DELETE RESTRICT,
    CONSTRAINT fk_store_designs_template FOREIGN KEY (template_id)
        REFERENCES public.store_templates (id) ON DELETE RESTRICT
);

CREATE INDEX ix_store_designs_template_id ON public.store_designs (template_id);

INSERT INTO public.store_templates
(id, key, name_ar, name_en, description_ar, description_en, is_active, is_master, definition, created_at, updated_at)
VALUES
('30000000-0000-4000-8000-000000000001', 'master-default', 'القالب الرئيسي الذكي', 'Smart Master Template',
 'قالب افتراضي تتكيف أقسامه مع النشاط التجاري المختار.', 'A default template whose sections adapt to the selected business activity.',
 true, true, '{"schemaVersion":1,"baseSections":["announcement","header","hero","categories","featured-products","footer"],"sections":[{"key":"announcement","labelAr":"شريط الإعلان","labelEn":"Announcement bar"},{"key":"header","labelAr":"رأس المتجر","labelEn":"Store header"},{"key":"hero","labelAr":"واجهة رئيسية","labelEn":"Hero"},{"key":"fashion-hero","labelAr":"واجهة الأزياء","labelEn":"Fashion hero"},{"key":"perfume-hero","labelAr":"واجهة العطور","labelEn":"Perfume hero"},{"key":"electronics-hero","labelAr":"واجهة الإلكترونيات","labelEn":"Electronics hero"},{"key":"home-hero","labelAr":"واجهة المنزل","labelEn":"Home hero"},{"key":"beauty-hero","labelAr":"واجهة الجمال","labelEn":"Beauty hero"},{"key":"grocery-hero","labelAr":"واجهة المنتجات الغذائية","labelEn":"Grocery hero"},{"key":"gifts-hero","labelAr":"واجهة الهدايا","labelEn":"Gifts hero"},{"key":"sports-hero","labelAr":"واجهة الرياضة","labelEn":"Sports hero"},{"key":"categories","labelAr":"التصنيفات","labelEn":"Categories"},{"key":"new-arrivals","labelAr":"وصل حديثاً","labelEn":"New arrivals"},{"key":"best-sellers","labelAr":"الأكثر مبيعاً","labelEn":"Best sellers"},{"key":"featured-products","labelAr":"منتجات مميزة","labelEn":"Featured products"},{"key":"brands","labelAr":"العلامات التجارية","labelEn":"Brands"},{"key":"room-inspiration","labelAr":"إلهام المنزل","labelEn":"Room inspiration"},{"key":"skincare-routine","labelAr":"روتين العناية","labelEn":"Skincare routine"},{"key":"fresh-products","labelAr":"منتجات طازجة","labelEn":"Fresh products"},{"key":"gift-collections","labelAr":"مجموعات الهدايا","labelEn":"Gift collections"},{"key":"sports-collections","labelAr":"المجموعات الرياضية","labelEn":"Sports collections"},{"key":"footer","labelAr":"تذييل المتجر","labelEn":"Store footer"}],"activityProfiles":{"fashion":{"sections":["announcement","header","fashion-hero","categories","new-arrivals","featured-products","brands","footer"]},"perfumes":{"sections":["announcement","header","perfume-hero","categories","best-sellers","featured-products","brands","footer"]},"electronics":{"sections":["announcement","header","electronics-hero","categories","best-sellers","featured-products","brands","footer"]},"home-living":{"sections":["announcement","header","home-hero","categories","room-inspiration","featured-products","footer"]},"beauty":{"sections":["announcement","header","beauty-hero","categories","skincare-routine","new-arrivals","featured-products","footer"]},"food-grocery":{"sections":["announcement","header","grocery-hero","categories","fresh-products","best-sellers","footer"]},"gifts":{"sections":["announcement","header","gifts-hero","categories","gift-collections","featured-products","footer"]},"sports":{"sections":["announcement","header","sports-hero","categories","sports-collections","best-sellers","footer"]}}}'::jsonb, now(), now());

-- Existing stores with an activity receive the master template without losing any store data.
WITH RECURSIVE store_activity AS (
    SELECT s.id AS store_id, c.id AS category_id, c.parent_id, c.key, c.level
    FROM public.stores s
    JOIN public.activity_categories c ON c.id = s.activity_category_id
    UNION ALL
    SELECT sa.store_id, parent.id, parent.parent_id, parent.key, parent.level
    FROM store_activity sa
    JOIN public.activity_categories parent ON parent.id = sa.parent_id
)
INSERT INTO public.store_designs (store_id, template_id, activity_profile_key, design_config, version, updated_at)
SELECT DISTINCT ON (sa.store_id)
    sa.store_id, template.id, sa.key, '{"overrides":{}}'::jsonb, 1, now()
FROM store_activity sa
CROSS JOIN public.store_templates template
WHERE sa.level = 1 AND template.key = 'master-default' AND template.is_active
ORDER BY sa.store_id;

REVOKE ALL ON public.store_templates FROM PUBLIC;
GRANT SELECT ON public.store_templates TO matjari_app;
REVOKE INSERT, UPDATE, DELETE ON public.store_templates FROM matjari_app;

ALTER TABLE public.store_designs ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.store_designs FORCE ROW LEVEL SECURITY;
CREATE POLICY store_designs_tenant_scope ON public.store_designs
    USING (store_id = public.matjari_current_tenant_id())
    WITH CHECK (store_id = public.matjari_current_tenant_id());

REVOKE ALL ON public.store_designs FROM PUBLIC;
GRANT SELECT, INSERT, UPDATE ON public.store_designs TO matjari_app;
REVOKE DELETE ON public.store_designs FROM matjari_app;
