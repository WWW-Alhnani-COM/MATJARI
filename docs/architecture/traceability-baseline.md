# MATJARI Requirements Traceability Baseline

This is a representative architecture traceability map. It is not yet a complete requirement-by-requirement SRS traceability matrix; the detailed matrix is an acceptance item for the API/database design issues.

| Capability | Primary data entities | API area | Essential verification |
|---|---|---|---|
| Account registration and sessions | users, user_credentials, user_sessions | Auth | Registration validation, password/session security |
| Store onboarding and ownership | stores, store_ownerships, store_memberships | Platform / Stores | Owner vs member separation |
| Activities and dynamic attributes | activities, categories, attribute_definitions | Platform / Catalog | Dynamic schema validation by activity |
| Products and variants | products, product_variants, product_attributes | Merchant Catalog / Storefront | Variant price/SKU and tenant ownership |
| Design templates and publishing | templates, template_assignments, design_documents, design_versions | Design | Draft/publish/restore without product loss |
| Domains and QR | store_domains, domain_verification_challenges | Domains | Domain ownership verification |
| Customer CRM | customers, identities, addresses, notes, tags, consents | Customers / CRM | Store-level customer isolation |
| Cart and checkout | carts, cart_items, orders, order_items | Storefront / Commerce | Server-side price and availability calculation |
| Order lifecycle | orders, order_status_history | Commerce | Valid state transitions and audit history |
| Inventory | inventory_items, inventory_movements, stock_reservations | Inventory | Atomic reservation and oversell prevention |
| Payments | payments, payment_attempts, payment_transactions | Finance | Idempotency and verified payment state |
| Invoices and tax extension | invoices, invoice_items, tax_configurations | Finance | Immutable snapshots; tax disabled unless configured |
| Refunds | refunds, refund_items | Finance | Partial refund bounds and transaction history |
| Branches and warehouses | branches, branch_memberships, warehouses | Merchant Operations | Branch-scoped authorization |
| Shipping | shipping_providers, methods, shipments, shipment_items | Logistics | Multiple and partial shipments |
| Returns and exchanges | return_requests, return_items, inspections | Returns | Partial return and inventory disposition |
| Reviews and moderation | reviews, replies, reports | Reviews / Admin | Verified purchase and moderation |
| Marketing and loyalty | coupons, discount_rules, campaigns, loyalty_transactions | Marketing | Discount audit and consent enforcement |
| Notifications | preferences, deliveries, attempts | Notifications | Retry and delivery status |
| WhatsApp and webhooks | integration_configs, integration_events, outbox_messages | Integrations / Webhooks | Signature verification and deduplication |
| Plans and subscriptions | plans, subscriptions | Subscriptions / Admin | Free launch and configurable future limits |
| Support | support_tickets, support_messages | Support / Admin | Tenant-scoped support access |
| Audit and privacy | audit_logs, privacy_requests | Platform / Privacy | Redaction, export and deletion workflow |
| Localization and FX | countries, currencies, exchange_rates, administrative_regions | Platform | Currency snapshots and country-scoped regions |

## Cross-cutting acceptance rules

- Every tenant-owned capability has positive and negative cross-tenant tests.
- Every stateful workflow has valid/invalid transition tests.
- Financial and inventory operations have concurrency/idempotency tests.
- Webhooks and background jobs have duplicate/replay and retry tests.
- API DTO validation and authorization are tested independently of UI behavior.
- Migration tests verify constraints and RLS using PostgreSQL, not mocks alone.

## Completion status

The matrix above links major product capabilities to their design areas. The final matrix must map each numbered SRS requirement to exact tables/columns, endpoint IDs, permission keys, and test case IDs before the implementation is considered fully traceable.
