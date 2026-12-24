# MATJARI Database Invariants and Constraint Patterns

This file records SQL patterns to carry into the physical PostgreSQL schema. The examples are illustrative and must be adapted to final table names and migration ordering.

## Tenant-safe references

Every tenant-owned parent should expose a composite key:

```sql
ALTER TABLE products
  ADD CONSTRAINT uq_products_store_id_id UNIQUE (store_id, id);
```

A child relation must reference both tenant and resource:

```sql
ALTER TABLE order_items
  ADD CONSTRAINT fk_order_items_product_same_store
  FOREIGN KEY (store_id, product_id)
  REFERENCES products (store_id, id);
```

For nullable product/variant references, define separate composite foreign keys and a check constraint so a row cannot point to a resource from another store.

## Product or variant stock identity

```sql
ALTER TABLE inventory_items
  ADD CONSTRAINT ck_inventory_exactly_one_stock_target
  CHECK (num_nonnulls(product_id, variant_id) = 1);
```

The warehouse, product and variant references must each use tenant-safe composite keys. Add tenant-scoped uniqueness for one stock row per warehouse and stock target.

## Quantities and money

- Quantities must be positive for reservations and shipment/return line items.
- Movement deltas may be positive or negative but cannot be zero.
- Money uses `numeric(p,s)` with a documented precision/scale and explicit currency code.
- Prices, discounts, totals and refund amounts must be non-negative.
- A refund's total must not exceed the refundable captured amount; enforce this transactionally in the domain/service layer as well as with database constraints where feasible.

## Stock balance model

`inventory_items` is the materialized balance row with `on_hand` and `reserved`. `inventory_movements` is the immutable ledger. The invariant is:

`available = on_hand - reserved`

Reservation changes must use row locking or an atomic conditional update. A read-then-write sequence without concurrency control is not acceptable.

## RLS tenant context

- Tenant context is set transaction-locally after the API has resolved and authorized the tenant.
- Policies fail closed when tenant context is missing.
- The application role does not own tenant tables and has no `BYPASSRLS`.
- Use a separate, controlled migration role.
- RLS is defense in depth; application authorization remains mandatory.

## Deletion and history

Orders, issued invoices, payment transactions, refunds, inventory movements, loyalty transactions and audit logs are not hard-deleted through normal application operations. Apply retention, archival or anonymization policies only after legal and operational review.
