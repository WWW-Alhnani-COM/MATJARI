-- MATJARI migration 0017: expose only customer-facing data for published stores.
-- These SELECT policies remain subject to the application's non-BYPASSRLS role.
-- Existing tenant policies continue to protect all writes and unpublished data.

DROP POLICY IF EXISTS stores_public_published_select ON public.stores;
CREATE POLICY stores_public_published_select ON public.stores
    FOR SELECT
    USING (public.matjari_current_tenant_id() IS NULL AND status = 'active');

DROP POLICY IF EXISTS store_designs_public_published_select ON public.store_designs;
CREATE POLICY store_designs_public_published_select ON public.store_designs
    FOR SELECT
    USING (EXISTS (
        SELECT 1 FROM public.stores AS published_store
        WHERE published_store.id = store_designs.store_id
          AND published_store.status = 'active'
          AND public.matjari_current_tenant_id() IS NULL
    ));

DROP POLICY IF EXISTS products_public_published_select ON public.products;
CREATE POLICY products_public_published_select ON public.products
    FOR SELECT
    USING (status = 'active' AND EXISTS (
        SELECT 1 FROM public.stores AS published_store
        WHERE published_store.id = products.store_id
          AND published_store.status = 'active'
          AND public.matjari_current_tenant_id() IS NULL
    ));

DROP POLICY IF EXISTS store_contact_methods_public_published_select ON public.store_contact_methods;
CREATE POLICY store_contact_methods_public_published_select ON public.store_contact_methods
    FOR SELECT
    USING (is_active AND EXISTS (
        SELECT 1 FROM public.stores AS published_store
        WHERE published_store.id = store_contact_methods.store_id
          AND published_store.status = 'active'
          AND public.matjari_current_tenant_id() IS NULL
    ));

DROP POLICY IF EXISTS store_delivery_regions_public_published_select ON public.store_delivery_regions;
CREATE POLICY store_delivery_regions_public_published_select ON public.store_delivery_regions
    FOR SELECT
    USING (is_active AND EXISTS (
        SELECT 1 FROM public.stores AS published_store
        WHERE published_store.id = store_delivery_regions.store_id
          AND published_store.status = 'active'
          AND public.matjari_current_tenant_id() IS NULL
    ));
