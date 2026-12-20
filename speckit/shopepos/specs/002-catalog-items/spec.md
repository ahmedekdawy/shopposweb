# Feature Specification: Catalog - Items, Categories, Barcodes, Prices

**Feature Branch**: `002-catalog-items`  
**Created**: 2026-12-14  
**Status**: Draft - clarification required before planning

## Goal

Manage the items the shop sells: categories, units, barcodes, cost/sale prices, and item search fast enough for POS use.

## User Stories

1. As a manager, I create/edit/deactivate items with category, unit, barcode(s), cost price, and sale price.
2. As a cashier, I find an item instantly by barcode scan or by searching name/code.
3. As a manager, I organize items in a category tree and set reorder level per item.
4. As a manager, I import/export items (Excel/CSV) with validation errors reported per row.

## Acceptance Criteria

- [ ] Barcode is unique among active items; duplicate barcode is rejected with a clear error.
- [ ] Item search by barcode returns in POS-acceptable time and supports scanner input (Enter-terminated).
- [ ] Deactivated items cannot be sold or purchased but remain visible in history/reports.
- [ ] Price changes require the `items.price.change` permission and are audit-logged.
- [ ] Import validates all rows first and reports errors without partially importing invalid rows.

## Out of Scope

- Stock quantities (Phase 4 owns stock; catalog holds item master data only).
- Promotions/discount rules (candidate later phase).
- E-commerce storefront.

## Clarification Questions (answer before `/speckit.plan`)

1. Item variants (size/color) needed, or simple items only?
2. Expiry dates / batch tracking needed (pharmacy/food)? Serial numbers?
3. Weight-based items (scale barcode) needed?
4. Multiple sale prices (retail/wholesale) per item?

## Definition of Done

- Spec, plan, and tasks are consistent (`/speckit.analyze` clean or waivers recorded).
- Acceptance criteria verified by automated tests or recorded manual checks.
- Permissions for every new page/action are seeded and enforced server-side.
- No secrets in code/config; audit logging covers sensitive actions in this phase.

## Clarifications Resolved (2026-12-15, Ahmed)

- Variants yes: a variant is its own SKU/barcode/price/stock (size/colour).
  Expiry/batch, serial number, and weighed quantity are optional per-item
  flags, off by default.
- Barcode is a first-class field: multiple barcodes per item/variant allowed,
  unique among active items, scanner (Enter-terminated) and phone-camera
  scanning in the PWA, printable barcode labels, search by barcode/name/code
  in Arabic or English.
- Bilingual master data: `name_ar` (required, default display) and `name_en`,
  same for categories/units; import/export carries both names.
- Item photos and attachments upload through the TeraBox-backed file storage
  (Phase 1 foundation); the catalog stores file metadata, not binaries.
- Reorder level per item/variant feeds the shortage alerts in Phase 4/7.

## Item Templates & JSON Properties Amendment (2026-12-15, Ahmed)

- Item templates: predefined templates per store type (seeded, e.g.
  clothing: size/colour/material; pharmacy: strength/form/manufacturer;
  electronics: brand/model/warranty). A tenant can create its own template,
  clone a predefined one, and add/edit properties on its templates.
- Template property definition: key, name_ar, name_en, data type
  (text, number, boolean, date, select, multi-select), required flag, unit,
  sort order, and an allowed-values list (value + name_ar/name_en) for
  select/multi-select so item entry is choosing from a list.
- Item values are stored in one JSON object column `properties` (jsonb,
  GIN-indexed); values are validated server-side against the item's
  template (type, required, allowed values). Changing a template does not
  rewrite existing items; items keep the template version they used.
- Item form is generated from the template (bilingual labels, dropdowns for
  allowed values); search/filter can use template properties.
- Each item has `is_shared_to_landing` (default off); effective public
  visibility = tenant sharing enabled AND item shared AND item active.

## Wholesale & Import Amendment (2026-12-15, from حاسبني PRO ad)

- Multiple sale prices per item/variant: retail price and wholesale price
  (سعر الجملة), optional wholesale tiers by quantity; customer has a price
  type (retail/wholesale) and POS applies it automatically, cashier can
  switch price type per sale only with `sales.price_type.switch`
  (no cashier default grant), audit-logged with old/new price type.
- Excel import of products is a headline feature: template download
  (bilingual columns incl. barcode, retail/wholesale prices, opening stock,
  template properties), validation report per row before posting.
- Barcode label printing: label sizes, price/name/barcode on label,
  print queue for a selected item list (`items.labels.print`).
