# MATJARI Logical ERD v2.1 — Reconciled Baseline

Status: reconciled logical design for review. This is not an executable SQL migration.

## 1. Identity, tenancy and access

```mermaid
erDiagram
  USERS ||--o{ USER_CREDENTIALS : authenticates
  USERS ||--o{ USER_SESSIONS : holds
  USERS ||--o{ STORE_OWNERSHIPS : owns
  STORES ||--o{ STORE_OWNERSHIPS : ownership
  USERS ||--o{ STORE_MEMBERSHIPS : joins
  STORES ||--o{ STORE_MEMBERSHIPS : has
  STORE_MEMBERSHIPS ||--o{ MEMBERSHIP_ROLES : assigned
  ROLES ||--o{ MEMBERSHIP_ROLES : grants
  ROLES ||--o{ ROLE_PERMISSIONS : contains
  PERMISSIONS ||--o{ ROLE_PERMISSIONS : maps
  STORES ||--o{ BRANCHES : operates
  STORE_MEMBERSHIPS ||--o{ BRANCH_MEMBERSHIPS : scoped
  BRANCHES ||--o{ BRANCH_MEMBERSHIPS : includes
  BRANCHES ||--o{ WAREHOUSES : contains
  STORES ||--o{ STORE_DOMAINS : resolves
  STORE_DOMAINS ||--o{ DOMAIN_VERIFICATION_CHALLENGES : verifies
```

Ownership is separate from membership. A membership may be scoped to one or more branches. Platform administrator roles are distinct from merchant roles.

## 2. Activity catalog, products and design

```mermaid
erDiagram
  ACTIVITIES ||--o{ ACTIVITIES : parent
  ACTIVITIES ||--o{ ATTRIBUTE_DEFINITIONS : defines
  ACTIVITIES ||--o{ CATEGORIES : organizes
  CATEGORIES ||--o{ CATEGORIES : parent
  STORES ||--o{ PRODUCTS : owns
  PRODUCTS ||--o{ PRODUCT_VARIANTS : has
  PRODUCTS ||--o{ PRODUCT_IMAGES : displays
  PRODUCT_VARIANTS ||--o{ PRODUCT_VARIANT_IMAGES : displays
  PRODUCTS ||--o{ PRODUCT_ATTRIBUTES : describes
  PRODUCT_VARIANTS ||--o{ PRODUCT_VARIANT_ATTRIBUTES : configures
  ATTRIBUTE_DEFINITIONS ||--o{ PRODUCT_ATTRIBUTES : defines
  ATTRIBUTE_DEFINITIONS ||--o{ PRODUCT_VARIANT_ATTRIBUTES : defines
  PRODUCTS ||--o{ PRODUCT_CATEGORIES : assigned
  CATEGORIES ||--o{ PRODUCT_CATEGORIES : classifies
  STORES ||--o{ TEMPLATE_ASSIGNMENTS : selects
  TEMPLATES ||--o{ TEMPLATE_ASSIGNMENTS : assigned
  STORES ||--o{ DESIGN_DOCUMENTS : customizes
  DESIGN_DOCUMENTS ||--o{ DESIGN_VERSIONS : versions
  STORES ||--o{ STORE_PAGES : publishes
  STORE_PAGES ||--o{ PAGE_VERSIONS : versions
```

Activities, global category definitions and attribute definitions are platform catalog data. Merchant products and store-specific assignments are tenant-owned. A template assignment references a platform template without copying its global ownership into the store.

## 3. Customers, orders and finance

```mermaid
erDiagram
  STORES ||--o{ CUSTOMERS : owns
  CUSTOMERS ||--o{ CUSTOMER_IDENTITIES : identifies
  CUSTOMERS ||--o{ CUSTOMER_ADDRESSES : saves
  CUSTOMERS ||--o{ CUSTOMER_NOTES : has
  CUSTOMERS ||--o{ CUSTOMER_TAG_ASSIGNMENTS : tagged
  CUSTOMER_TAGS ||--o{ CUSTOMER_TAG_ASSIGNMENTS : applies
  CUSTOMERS ||--o{ CUSTOMER_CONSENTS : consents
  CUSTOMERS ||--o{ CUSTOMER_FAVORITES : saves
  STORES ||--o{ CARTS : owns
  CARTS ||--o{ CART_ITEMS : contains
  STORES ||--o{ ORDERS : receives
  CUSTOMERS o|--o{ ORDERS : places
  ORDERS ||--|{ ORDER_ITEMS : contains
  ORDERS ||--o{ ORDER_STATUS_HISTORY : tracks
  ORDERS ||--o{ STOCK_RESERVATIONS : reserves
  ORDERS ||--o{ PAYMENTS : paid_by
  PAYMENTS ||--o{ PAYMENT_ATTEMPTS : attempts
  PAYMENTS ||--o{ PAYMENT_TRANSACTIONS : records
  ORDERS ||--o{ INVOICES : invoices
  INVOICES ||--|{ INVOICE_ITEMS : contains
  PAYMENTS ||--o{ REFUNDS : refunds
  REFUNDS ||--o{ REFUND_ITEMS : allocates
```

Guest orders may have no customer account. Order and invoice lines preserve immutable purchase-time snapshots. Payment attempts and transactions are separate from the current payment aggregate.

## 4. Inventory, branches and logistics

```mermaid
erDiagram
  WAREHOUSES ||--o{ INVENTORY_ITEMS : stores
  PRODUCTS o|--o{ INVENTORY_ITEMS : simple_product_stock
  PRODUCT_VARIANTS o|--o{ INVENTORY_ITEMS : variant_stock
  INVENTORY_ITEMS ||--o{ INVENTORY_MOVEMENTS : ledger
  INVENTORY_ITEMS ||--o{ STOCK_RESERVATIONS : reserves
  ORDERS ||--o{ STOCK_RESERVATIONS : source
  STORES ||--o{ SHIPPING_PROVIDERS : configures
  SHIPPING_PROVIDERS ||--o{ SHIPPING_METHODS : offers
  ORDERS ||--o{ SHIPMENTS : fulfilled_by
  SHIPMENTS ||--|{ SHIPMENT_ITEMS : contains
  SHIPMENTS ||--o{ SHIPMENT_STATUS_HISTORY : tracks
  ORDERS ||--o{ RETURN_REQUESTS : returned
  RETURN_REQUESTS ||--|{ RETURN_ITEMS : contains
  RETURN_ITEMS ||--o{ RETURN_INSPECTIONS : inspected
  RETURN_REQUESTS ||--o{ RETURN_STATUS_HISTORY : tracks
```

**Single source of truth for stock:** `inventory_items` stores the current materialized `on_hand` and `reserved` quantities for one warehouse and exactly one stock identity (simple product or variant). `inventory_movements` is the append-only movement ledger. There is no separate `inventory_balances` table in this model. `stock_reservations` is the sole reservation entity; the earlier duplicate `order_reservations` name is removed.

## 5. Integrations, notifications and platform governance

```mermaid
erDiagram
  STORES ||--o{ INTEGRATION_CONFIGS : configures
  INTEGRATION_CONFIGS ||--o{ INTEGRATION_EVENTS : receives
  STORES ||--o{ WEBHOOK_ENDPOINTS : registers
  WEBHOOK_ENDPOINTS ||--o{ WEBHOOK_DELIVERIES : sends
  STORES ||--o{ OUTBOX_MESSAGES : queues
  OUTBOX_MESSAGES ||--o{ OUTBOX_ATTEMPTS : retries
  STORES ||--o{ NOTIFICATION_PREFERENCES : configures
  STORES ||--o{ NOTIFICATION_DELIVERIES : sends
  NOTIFICATION_DELIVERIES ||--o{ NOTIFICATION_ATTEMPTS : retries
  STORES ||--o{ REVIEWS : receives
  REVIEWS ||--o{ REVIEW_REPLIES : replies
  REVIEWS ||--o{ REVIEW_REPORTS : reported
  STORES ||--o{ COUPONS : offers
  STORES ||--o{ MARKETING_CAMPAIGNS : runs
  STORES ||--o{ LOYALTY_ACCOUNTS : rewards
  LOYALTY_ACCOUNTS ||--o{ LOYALTY_TRANSACTIONS : ledger
  STORES ||--o{ SUPPORT_TICKETS : requests
  SUPPORT_TICKETS ||--o{ SUPPORT_MESSAGES : contains
  STORES ||--o{ AUDIT_LOGS : records
  USERS o|--o{ AUDIT_LOGS : actor
  USERS ||--o{ PRIVACY_REQUESTS : requests
```

## 6. Relational invariants

1. Tenant-owned rows carry `store_id`, or inherit ownership through a parent relation that is protected by a composite foreign key.
2. Tenant-owned parent tables expose `UNIQUE(store_id, id)`.
3. Child relations use composite FKs, e.g. `(store_id, product_id) -> products(store_id, id)`.
4. Tenant-scoped business identifiers use tenant-scoped uniqueness, e.g. `UNIQUE(store_id, sku)`.
5. Platform-global activities, categories, templates, permissions, countries and currencies remain platform-owned.
6. Tenant-owned joins must include tenant consistency, not merely a foreign key to an ID.
7. Order/invoice snapshots remain immutable after issue.
8. Payment/refund, stock movement, audit and loyalty ledgers are append-oriented.
9. Deletion of financial and audit records is controlled by retention and legal policies, not ordinary CRUD.
10. POS and AI entities are excluded.

## 7. Stock and finance invariants

[
Available = OnHand - Reserved
]

Reservation must be atomic. A stock item references exactly one of `product_id` or `variant_id`. Refund totals cannot exceed captured refundable amounts. Each monetary value stores an explicit currency code and fixed-precision amount.

## 8. Deferred implementation choices

Exact SQL types, UUID generation, decimal precision, timestamp precision, RLS SQL policies, index definitions, delete rules, reservation TTL, journal posting rules and state transition tables are finalized in the physical schema/migration phase.
