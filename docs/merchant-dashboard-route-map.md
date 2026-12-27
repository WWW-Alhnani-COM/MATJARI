# Merchant dashboard route map

This document defines the first UI-first navigation contract for the MATJARI merchant workspace.

## Compatibility rules

- Keep the existing public routes unchanged: `/merchant`, `/merchant/orders`, `/merchant/products`, `/merchant/setup`, and `/merchant/preview`.
- Keep the current onboarding, store readiness, publishing, product, order-status, contact-method, and delivery-region flows intact.
- New destinations are registered before their page workflows are implemented.
- A route marked `ui-first` is a navigation/page-shell destination only. It must not display fabricated records, imply that a mutation succeeded, or call an endpoint that has not been verified.
- Do not add payment-provider management as part of this map. Checkout configuration is a separate UI destination and is not a claim that payment processing is implemented.
- This phase changes frontend route metadata only. It does not change API contracts, backend code, database schema, or migrations.

## Navigation groups

| Group | Pages |
|---|---|
| الرئيسية | نظرة عامة |
| المبيعات | الطلبات، المرتجعات والاستردادات |
| الكتالوج | المنتجات، إضافة منتج، التصنيفات، العلامات التجارية |
| العملاء | العملاء |
| التسويق | الكوبونات، الحملات التسويقية |
| المتجر الإلكتروني | تصميم المتجر، القوالب، معاينة المتجر، النطاقات |
| التشغيل | المخزون، تسويات المخزون، الشحن والتوصيل |
| الفريق والصلاحيات | الموظفون، الأدوار والصلاحيات |
| التقارير والتحليلات | نظرة عامة على الأداء، تقارير المبيعات، تقارير المنتجات |
| الإعدادات | وسائل التواصل، الإشعارات، سجل العمليات، إعدادات المتجر، SEO، إعدادات إتمام الطلب |

## Route implementation status

The canonical route definitions live in `apps/web/src/MerchantRoutes.ts`. `apps/web/src/MerchantRoutePage.tsx` provides consistent UI-first page shells, and `App.tsx` resolves registered paths and builds grouped sidebar navigation from the registry.

- `existing`: destination already has a working page or established flow in the current frontend. The setup page remains the canonical home for the current onboarding, identity, template, contact, delivery, and publication steps.
- `ui-first`: destination is registered for the staged UI rollout; backend support must be checked before wiring actions or showing live data.

## Implementation sequence

1. Preserve the existing shell and onboarding behavior while making route resolution use the canonical registry.
2. Add grouped sidebar navigation, active-route state, breadcrumbs, and mobile navigation behavior.
3. Add page shells for the UI-first destinations with honest empty, loading, and unavailable states.
4. Wire only the endpoints that have been verified in the current backend.
5. Extend backend contracts and persistence only in a separately approved phase, with migrations and tests where required.

## Non-goals for this phase

- No backend or database changes.
- No fabricated sales, customer, inventory, returns, campaign, or analytics data.
- No enabling checkout/payment processing that is not already supported.
- No removal or replacement of the current onboarding and publication-readiness workflow.

## Detailed catalog and operations UI

The catalog and operations page designs are implemented in `apps/web/src/MerchantCatalogOperationsPage.tsx` and routed through `MerchantRoutePage.tsx`.

- Categories: hierarchical category workspace, parent selection, localized names, slug, display order, status, search, and empty state.
- Brands: brand identity, description, logo URL, slug, status, and product-association overview.
- Product editor: separate sections for core data/pricing, media, variants, organization, and SEO. Variant rows support local UI editing and removal/addition.
- Inventory: stock-balance, movement, and alert views, plus a separate adjustment workspace with reason and audit context.
- Returns/refunds: request filtering, review decision, receipt condition, resolution method, and review notes.

These screens are intentionally UI-first. The currently verified product API supports only the existing product fields (name, slug, description, price, compare-at price, currency, SKU, JSON attributes, and status). There are no verified API contracts for categories, brands, product media/variants, inventory balances/movements, return requests, or refunds. Therefore all newly introduced form controls are local presentation only; save/approval/stock/refund mutations remain disabled and no demo records or inferred balances are shown.

The existing product list and order workflows remain intact. The product detail route is registered as `/merchant/products/:productId`; the existing `/merchant/products/new` route remains the create-editor entry point.

## Detailed marketing and analytics UI

The detailed marketing and analytics workspaces are implemented in `apps/web/src/MerchantMarketingAnalyticsPage.tsx` and routed through `MerchantRoutePage.tsx`.

- Coupons: code, discount type/value, minimum order, scope, usage limits, validity window, and internal notes.
- Campaigns: objective, channel, audience, optional budget, schedule, destination/content link, and separate campaign/channel/audience/measurement views.
- Analytics overview: period selection, optional previous-period comparison, and dedicated sales, orders, products, conversion, and acquisition-channel views.
- Sales reports: sales, net sales, and order indicators with explicit financial-data prerequisites.
- Product reports: sold units, product sales, and product-performance views with explicit order-line prerequisites.

All new screens remain UI-first. Coupon creation, campaign saving/sending, budget spending, and analytics figures are not active because no verified coupon, campaign, attribution, or analytics API contracts were found in the existing scope. The interfaces do not fabricate campaign outcomes, discount usage, revenue, conversion rates, or product rankings. Analytics indicators remain unavailable until order totals, currencies, line items, refunds, and event/attribution sources are modeled and verified.


## Store design and template workspace

The merchant store-design and template routes now open the dedicated UI workspace in `apps/web/src/StoreDesignWorkspace.tsx`.

- Template gallery: selectable visual cards for the master, boutique, and market concepts. These are presentation examples, not a claim that all templates exist in the backend catalog.
- Design controls: local brand color, Arabic font selection, store title, hero copy, and responsive preview mode.
- Homepage sections: show/hide controls and local ordering for the hero, categories, featured products, benefits, and contact sections.
- Preview: a local responsive mockup that reflects the current editor state without reading or changing the published storefront.

This workspace is intentionally local-first. The verified store setup flow already manages identity, template design configuration, preview generation, and publication readiness. The new workspace does not replace those flows or write to their endpoints. Save, upload, template activation, and publish actions remain unavailable until a single verified design contract is defined and tested. The saved onboarding design and the existing preview remain the source of truth.


## Shipping and contact workspaces

The routes `/merchant/shipping` and `/merchant/settings/contact` now render the dedicated `apps/web/src/MerchantShippingContactWorkspace.tsx` workspace.

- Shipping reads the store's existing delivery-region collection and supports creating a region using the same verified POST contract already used by onboarding: `regionKey`, `name`, `fee`, `currency`, `minDays`, and `maxDays`.
- Contact management reads the existing contact-method collection and supports adding a method using the verified POST contract: `methodType`, `label`, `value`, `sortOrder`, and `isPrimary`.
- Both forms use the existing CSRF token endpoint and refresh the canonical store data after a successful API response.
- Existing onboarding forms and publication-readiness checks remain unchanged.

The UI does not claim support for editing, deleting, activating/deactivating existing records, assigning delivery coverage by city hierarchy, delivery-provider integrations, shipment tracking, or delivery pricing rules beyond the currently modeled flat regional fee and estimated day range. Those require verified API contracts before being exposed as working actions. The current delivery-region currency behavior follows the existing onboarding contract (YER).


## Team, roles, and permissions workspace

The team routes now render the dedicated UI-first workspace in `apps/web/src/TeamAccessWorkspace.tsx`.

- Team members: local search and membership-status filters, an empty state, and a disabled invitation action with a preview-only form.
- Roles: a local role-editor preview with a limited permission selection. It does not create or persist roles.
- Permissions: displays only the permission keys explicitly documented by the current API README (`store.read`, `orders.read`, and `orders.manage`), and labels this list as incomplete.
- Membership states shown in the UI match the database constraint values: `invited`, `active`, `suspended`, and `removed`.

The database migration contains tenant-scoped membership, role, membership-role, permission, and role-permission tables. However, the current API documentation explicitly states that membership authorization management is not implemented and does not document endpoints for listing/inviting members, creating/updating roles, or assigning permissions. Therefore the workspace does not call speculative endpoints, display invented members or roles, send invitations, or persist permission changes. The existing server-side authorization behavior for documented store/order endpoints remains authoritative.

Backend implementation, email invitation delivery, role-management endpoints, permission-catalogue expansion, and audit events for membership/role changes require a separately approved backend phase with tenant-isolation and authorization tests.


## Merchant settings and notifications workspace

The routes `/merchant/settings` and `/merchant/notifications` now render `apps/web/src/MerchantSettingsNotificationsWorkspace.tsx` through the existing merchant shell.

- Store identity settings reuse the existing `GET/PUT /api/v1/merchant/stores/{storeId}/identity` flow for store name and description. Successful saves continue to refresh the persisted onboarding progress and publication-readiness checks through the existing App callbacks.
- Visual identity settings reuse the existing `PUT /api/v1/merchant/stores/{storeId}/design/visual-identity` operation for brand/accent colors, Arabic font family, and logo/cover image URLs. File upload remains unavailable; the current storage provider and secure upload workflow are not finalized.
- General preferences (language, default currency changes, timezone, and date format) are shown as unavailable because no corresponding settings contracts are documented.
- Notifications show a truthful empty state and disabled preference indicators. No notification feed, read/unread state, delivery preferences, or outbound notification service is exposed by the current API.
- Existing onboarding, identity, design, contact-method, and delivery-region flows remain intact. This phase adds no backend, database, or migration changes.

The logical ERD/data dictionary includes future notification-related concepts, but those design references are not evidence of implemented runtime endpoints. Notification persistence, event generation, delivery, retries, and merchant preferences require a separately approved backend phase.


## Activity log and SEO workspaces

The routes `/merchant/activity` and `/merchant/settings/seo` now render the dedicated UI in `apps/web/src/MerchantActivitySeoWorkspace.tsx`.

- Activity log: the database contains an append-only, tenant-scoped `audit_events` table with forced RLS. The API README documents event writes for `store.created`, `store.activity_selected`, and `store.identity_updated`. The current API does not expose a merchant audit-event read endpoint, so the workspace shows the documented event coverage only; it does not display fabricated audit records, actors, timestamps, or counts.
- SEO: provides a local metadata editor and search-result preview for the home, catalog, product, and category page concepts. No SEO persistence, page metadata, sitemap, robots, canonical, Open Graph, or structured-data API contracts are documented; save remains disabled and edits are not persisted.
- No backend, database, or migration changes are included. A future backend phase must define tenant-scoped audit pagination/filtering and per-page SEO metadata contracts before these controls become operational.
