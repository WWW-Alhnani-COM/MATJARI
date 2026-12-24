# MATJARI Data Dictionary Baseline v2.1 — Reconciled

This is a logical dictionary. It defines entity intent and important fields; exact SQL types, nullability, precision and index definitions are finalized in the physical schema.

## Identity and tenancy

| Table | Important fields | Ownership / invariant |
|---|---|---|
| users | id, normalized_email, normalized_phone, status, created_at | Global identity |
| user_credentials | id, user_id, password_hash, password_changed_at | User-scoped; never store plaintext credentials |
| user_sessions | id, user_id, token_hash, expires_at, revoked_at | User-scoped; raw tokens never persisted |
| stores | id, slug, name, activity_id, status, default_currency, default_locale | Platform-owned root |
| store_ownerships | store_id, user_id, ownership_type, created_at | Explicit owner relationship |
| store_memberships | id, store_id, user_id, status | Unique active store/user membership |
| roles | id, store_id nullable, key, name, scope | Global built-in or tenant-defined |
| permissions | id, key, description | Platform permission catalog |
| role_permissions | role_id, permission_id | Unique pair |
| membership_roles | store_id, membership_id, role_id | Tenant-consistent assignment |
| branches | id, store_id, name, status, address_snapshot | Tenant-scoped |
| branch_memberships | store_id, branch_id, membership_id, status | Composite FK to same-store branch and membership |
| warehouses | id, store_id, branch_id, name, status | Composite FK to same-store branch |
| store_domains | id, store_id, hostname, verification_status, ssl_status | Globally unique normalized hostname |
| domain_verification_challenges | id, store_id, domain_id, challenge_type, token_hash, expires_at | Tenant/domain-scoped |

## Platform catalog, products and design

| Table | Important fields | Ownership / invariant |
|---|---|---|
| activities | id, parent_id, key, name, status | Platform hierarchical catalog |
| categories | id, activity_id, parent_id, key, name, status | Platform category definitions |
| attribute_definitions | id, activity_id, key, value_type, is_variant_axis, is_required | Platform-controlled dynamic attributes |
| products | id, store_id, category_id, name, slug, product_type, status | Tenant-scoped; unique store/slug |
| product_variants | id, store_id, product_id, sku, price_amount, currency, status | Composite FK to same-store product |
| product_attributes | id, store_id, product_id, definition_id, value_json | Tenant-scoped product values |
| product_variant_attributes | id, store_id, variant_id, definition_id, value_json | Tenant-scoped variant values |
| product_categories | store_id, product_id, category_id | Tenant-scoped assignment to platform category |
| product_images | id, store_id, product_id, storage_key, sort_order | Tenant-scoped asset reference |
| product_variant_images | id, store_id, variant_id, storage_key, sort_order | Tenant-scoped asset reference |
| templates | id, activity_id nullable, key, version, status | Platform-owned template catalog |
| template_assignments | id, store_id, template_id, assigned_at | Tenant-to-platform template assignment |
| design_documents | id, store_id, schema_version, draft_json, updated_at | Tenant design document |
| design_versions | id, store_id, document_id, version_number, snapshot_json | Immutable version snapshots |
| store_pages | id, store_id, slug, page_type, status | Tenant-owned pages |
| page_versions | id, store_id, page_id, version_number, content_snapshot | Immutable page versions |
| file_assets | id, store_id, storage_key, media_type, size_bytes, visibility | Provider-neutral object reference |

## Customers and commerce

| Table | Important fields | Ownership / invariant |
|---|---|---|
| customers | id, store_id, display_name, normalized_phone, email | Tenant-scoped customer profile |
| customer_identities | id, store_id, customer_id, identity_type, identity_hash | Unique per store/type/hash |
| customer_addresses | id, store_id, customer_id, region_id, address_snapshot | Tenant-scoped address |
| customer_notes | id, store_id, customer_id, author_membership_id, body | Internal CRM note |
| customer_tags | id, store_id, key, name | Tenant-defined tag |
| customer_tag_assignments | store_id, customer_id, tag_id | Tenant-consistent many-to-many |
| customer_consents | id, store_id, customer_id, purpose, status, recorded_at | Append consent history |
| customer_favorites | id, store_id, customer_id, product_id, created_at | Tenant-scoped favorite |
| carts | id, store_id, customer_id nullable, guest_token_hash, status, expires_at | Guest/account cart |
| cart_items | id, store_id, cart_id, product_id, variant_id nullable, quantity | Tenant-consistent item |
| orders | id, store_id, customer_id nullable, order_number, status, currency, totals_snapshot | Tenant-scoped; guest allowed |
| order_items | id, store_id, order_id, product_id nullable, variant_id nullable, name_snapshot, sku_snapshot, quantity, unit_price, total | Immutable purchase snapshots |
| order_status_history | id, store_id, order_id, from_status, to_status, actor_id, occurred_at | Append-only state history |
| stock_reservations | id, store_id, order_id, inventory_item_id, quantity, expires_at, status | Sole stock reservation entity |
| payments | id, store_id, order_id, amount, currency, status, method_key | Payment aggregate |
| payment_attempts | id, store_id, payment_id, idempotency_key, status, provider_reference | Unique scoped idempotency key |
| payment_transactions | id, store_id, payment_id, transaction_type, amount, currency, occurred_at | Append-oriented provider/settlement events |
| invoices | id, store_id, order_id, invoice_number, currency, totals_snapshot, issued_at | Immutable issued invoice |
| invoice_items | id, store_id, invoice_id, description_snapshot, quantity, unit_amount, total_amount | Composite FK; snapshots |
| refunds | id, store_id, payment_id, amount, currency, status, method_key | Bounded by captured refundable amount |
| refund_items | id, store_id, refund_id, order_item_id, quantity, amount | Partial item refund allocation |

## Inventory, shipping and returns

| Table | Important fields | Ownership / invariant |
|---|---|---|
| inventory_items | id, store_id, warehouse_id, product_id nullable, variant_id nullable, on_hand, reserved | Exactly one of product_id/variant_id; materialized current balance |
| inventory_movements | id, store_id, inventory_item_id, movement_type, quantity_delta, source_type, source_id, occurred_at | Append-only inventory ledger |
| shipping_providers | id, store_id nullable, key, name, status | Platform provider catalog or approved tenant-local provider |
| shipping_methods | id, store_id, provider_id nullable, name, pricing_rules, status | Tenant-configured method |
| shipments | id, store_id, order_id, provider_id nullable, status, tracking_number | Multiple shipments per order |
| shipment_items | id, store_id, shipment_id, order_item_id, quantity | Partial fulfillment |
| shipment_status_history | id, store_id, shipment_id, status, source, occurred_at | Append-only tracking |
| return_requests | id, store_id, order_id, status, reason | Supports partial returns |
| return_items | id, store_id, return_request_id, order_item_id, quantity, disposition | Partial item quantities |
| return_inspections | id, store_id, return_item_id, inspected_by, condition, outcome | Inspection history |
| return_status_history | id, store_id, return_request_id, from_status, to_status, occurred_at | Append-only return history |

## Reviews, marketing and loyalty

| Table | Important fields | Ownership / invariant |
|---|---|---|
| reviews | id, store_id, customer_id, product_id nullable, rating, verified_purchase, status | Tenant-scoped moderation |
| review_replies | id, store_id, review_id, author_membership_id, body | Tenant-scoped merchant response |
| review_reports | id, store_id, review_id, reporter_id, reason, status | Moderation workflow |
| coupons | id, store_id, code, discount_type, value, starts_at, ends_at, status | Unique code per store |
| discount_rules | id, store_id, priority, conditions_json, actions_json, status | Tenant discount logic |
| discount_applications | id, store_id, order_id, rule_id, amount, currency | Immutable applied discount snapshot |
| marketing_campaigns | id, store_id, channel, status, scheduled_at | Consent-aware campaigns |
| abandoned_carts | id, store_id, cart_id, detected_at, recovery_status | Recovery workflow |
| loyalty_accounts | id, store_id, customer_id, balance_snapshot | Tenant customer loyalty account |
| loyalty_transactions | id, store_id, loyalty_account_id, points_delta, source_type, source_id | Append-only points ledger |

## Integrations, notifications and platform operations

| Table | Important fields | Ownership / invariant |
|---|---|---|
| integration_configs | id, store_id, provider_key, status, secret_reference | Secret values stored outside source-controlled DB fields where possible |
| integration_events | id, store_id, integration_id, external_event_id, status, received_at | Deduplicated inbound events |
| webhook_endpoints | id, store_id, event_filter, secret_reference, status | Tenant endpoint configuration |
| webhook_deliveries | id, store_id, endpoint_id, event_id, status, attempt_count | Outbound delivery history |
| outbox_messages | id, store_id nullable, event_type, payload_json, deduplication_key, status, available_at | Durable dispatch queue |
| outbox_attempts | id, message_id, attempt_number, result, attempted_at | Retry history |
| notification_preferences | id, store_id, recipient_id, channel, event_key, enabled | Channel/event preferences |
| notification_deliveries | id, store_id, recipient_id, channel, template_key, status | Delivery record |
| notification_attempts | id, store_id, delivery_id, attempt_number, result, attempted_at | Delivery retry history |
| subscriptions | id, store_id, plan_id, status, starts_at, ends_at | Free launch with future configurable plans |
| plans | id, key, name, limits_json, features_json, status | Platform-owned plan definitions |
| support_tickets | id, store_id nullable, requester_id, category, priority, status | Tenant or platform support |
| support_messages | id, ticket_id, author_id, body, created_at | Ticket conversation |
| audit_logs | id, store_id nullable, actor_id nullable, action, resource_type, resource_id, metadata_json, occurred_at | Append-only, sensitive data redacted |
| privacy_requests | id, store_id nullable, user_id, request_type, status, completed_at | Verified export/deletion workflow |

## Localization and financial configuration

| Table | Important fields | Ownership / invariant |
|---|---|---|
| countries | code, name, default_currency, phone_prefix | Platform reference data |
| currencies | code, name, minor_unit | Platform reference data |
| exchange_rates | base_currency, quote_currency, rate, effective_at, source | Immutable rate snapshots |
| administrative_regions | id, country_code, parent_id, region_type, name | Country-specific hierarchy |
| tax_configurations | id, store_id, country_code, enabled, price_mode | Future-capable; disabled unless configured |
| tax_rates | id, store_id, tax_type, rate, effective_from, effective_to | Versioned rate configuration |
| invoice_sequences | id, store_id, sequence_key, next_number | Transaction-safe invoice numbering |

## Global conventions

- Store timestamps in UTC and render in the store/user locale.
- Use fixed-precision decimal for money; never floating point.
- Store currency code alongside every monetary amount.
- Preserve normalized phone/email values for matching and display values for presentation.
- Store provider-neutral object keys, not provider-specific URLs, as canonical file references.
- Use JSON only for extensible attributes, rules and immutable snapshots; relational invariants remain relational.
- Index tenant queries with `store_id` leading where appropriate.
- Every state field requires an explicit transition policy.
- Composite tenant keys must be present on tenant-owned joins and child relationships.
- This dictionary intentionally does not define POS entities or AI entities.
