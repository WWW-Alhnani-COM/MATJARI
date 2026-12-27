# Migration 0001 — Identity and tenancy

- Up: `0001_identity_tenancy.sql`
- Down: `0001_identity_tenancy.down.sql`
- Applied by EF migration `202612240001_InitialIdentityTenancy`.

The SQL is embedded into the Infrastructure assembly and executed by EF Core's migration pipeline. Do not execute it manually in addition to `dotnet ef database update` for the same database.

The application role is a non-login group role with no superuser, CREATEDB, CREATEROLE or BYPASSRLS capability. Migration 0001 creates it only when absent; if it already exists, the migration validates these attributes and fails clearly if they are unsafe rather than attempting to alter a role it may not own. The role is shared by later migrations, so rollback leaves role lifecycle management outside schema rollback. Verified hostnames are exposed through a narrow SELECT policy because hostname resolution happens before tenant context is available. All other tenant-owned rows fail closed without `app.current_tenant_id`.

# Migration 0005 — Tenant audit events
- Up: `0005_tenant_audit_events.sql`
- Down: `0005_tenant_audit_events.down.sql`
- Applied by EF migration `20261224050000_TenantAuditEvents`.
- Audit rows are tenant-scoped, protected by forced RLS and append-only triggers.

# Migration 0006 — Store onboarding progress
- Up: `0006_store_onboarding_progress.sql`
- Down: `0006_store_onboarding_progress.down.sql`
- Applied by EF migration `20261224060000_StoreOnboardingProgress`.
- Checklist rows are tenant-scoped, protected by forced RLS and writable only through authorized onboarding operations.
- The migration seeds the shared `store.manage` permission catalogue entry; rollback intentionally retains the shared permission entry.

# Migration 0007 — Global activity taxonomy
- Up: `0007_activity_taxonomy.sql`
- Down: `0007_activity_taxonomy.down.sql`
- Applied by EF migration `20261224070000_ActivityTaxonomy`.
- The catalogue is global platform data (not tenant-owned). The runtime application role receives SELECT only.
- The migration seeds the initial Yemen-first activity groups; platform-admin mutation APIs require a separate, reviewed authorization path and are not included in this read-only API slice.

# Migration 0008 — Store activity selection
- Up: `0008_store_activity_selection.sql`
- Down: `0008_store_activity_selection.down.sql`
- Applied by EF migration `20261224080000_StoreActivitySelection`.
- Adds a nullable reference from each store to the global activity taxonomy. Existing stores remain valid and can complete onboarding later.
- Selection is written only through the authorized merchant activity endpoint, which validates active/selectable taxonomy nodes and completes the activity checklist step in the same transaction.

# Migration 0009 — Store identity
- Up: `0009_store_identity.sql`
- Down: `0009_store_identity.down.sql`
- Applied by EF migration `20261224090000_StoreIdentity`.
- Adds an optional bounded description to each store; existing store names remain unchanged.

# Migration 0010 — Adaptive master template
- Up: `0010_adaptive_master_template.sql`
- Down: `0010_adaptive_master_template.down.sql`
- Applied by EF migration `20261224100000_AdaptiveMasterTemplate`.
- Seeds the global read-only `master-default` template with activity-specific section profiles.
- Adds tenant-scoped `store_designs` protected by forced RLS. The runtime role can read/create/update a store design but cannot delete it or modify the global template catalogue.
- Existing stores with an activity selection are backfilled with the master template and root activity profile.


# Migration 0011 — Order lifecycle persistence
- Up: `0011_order_lifecycle_persistence.sql`
- Down: `0011_order_lifecycle_persistence.down.sql`
- Applied by EF migration `20261225110000_OrderLifecyclePersistence`.
- Adds tenant-scoped merchant status definitions, orders and append-only status history.
- All three tables use forced RLS based on `app.current_tenant_id`; order/history references include `store_id` in their foreign keys to prevent cross-store references.
- Exception statuses are representable, but this migration does not define exception transition rules.
- History rows are immutable to all runtime-role updates and deletes.

# Migration 0014 — Store products
- Up: `0014_store_products.sql`
- Down: `0014_store_products.down.sql`
- Applied by EF migration `20261226140000_StoreProducts`.
- Adds a tenant-scoped product catalogue with bounded pricing, optional SKU, currency, publication status, and JSONB attributes for activity-specific product data.
- Product rows use a composite `(store_id, id)` key, tenant-scoped unique slug/SKU indexes, forced RLS, and no runtime hard-delete grant.
- This migration is required before deploying the product API or using products as a publication-readiness signal.

# Migration 0015 — Store contact and delivery settings
- Up: `0015_store_contact_delivery.sql`
- Down: `0015_store_contact_delivery.down.sql`
- Applied by EF migration `20261226150000_StoreContactDelivery`.
- Adds tenant-scoped contact channels (WhatsApp, phone, email and social profiles) and merchant-managed delivery regions with per-region fees and delivery estimates.
- Both tables use composite tenant keys, forced RLS and runtime SELECT/INSERT/UPDATE grants only. Contact primary selection is protected by a partial unique index; delivery regions are unique by tenant and region key.
- This migration is required before deploying the contact and delivery onboarding APIs.

# Migration 0016 — Store preview sessions
- Up: `0016_store_preview_sessions.sql`
- Down: `0016_store_preview_sessions.down.sql`
- Applied by EF migration `20261226160000_StorePreviewSessions`.
- Persists a short-lived SHA-256 fingerprint of the store configuration reviewed by the merchant. A subsequent change to identity, design, products, contact methods, or delivery regions invalidates the previous preview.
- Preview sessions are tenant-scoped, protected by forced RLS, and runtime role can only SELECT/INSERT them.
- Required before enabling the final preview and publication gates.


# Migration 0017 — Published public storefront reads
- Up: `0017_public_storefront_read.sql`
- Down: `0017_public_storefront_read.down.sql`
- Applied by EF migration `20261227010000_PublicStorefrontRead`.
- Adds SELECT-only RLS policies for active published stores and their active storefront-facing design, product, contact and delivery records. Draft stores and inactive records remain invisible to the application role without tenant context; existing tenant write policies remain unchanged.

# Migration 0018 — Optional contact and delivery onboarding
- Up: `0018_optional_contact_delivery.sql`
- Down: `0018_optional_contact_delivery.down.sql`
- Applied by EF migration `20261227020000_OptionalContactDelivery`.
- Marks contact and delivery onboarding steps optional for existing stores. New stores receive the same optional defaults; readiness treats missing values as recommendations, not publication blockers.
