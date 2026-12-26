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
