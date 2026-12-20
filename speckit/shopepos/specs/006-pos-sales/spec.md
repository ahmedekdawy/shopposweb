# Feature Specification: POS & Sales - Cart, Payment, Receipt, Returns, Shifts

**Feature Branch**: `006-pos-sales`  
**Created**: 2026-12-14  
**Status**: Draft - clarification required before planning

## Goal

Fast, reliable selling at the counter: barcode cart, discounts within permission limits, multiple payment methods, receipt printing, sales returns, and cashier shifts with cash reconciliation.

## User Stories

1. As a cashier, I scan/search items into a cart, change quantities, and see totals including tax/discount.
2. As a cashier, I take payment (cash/card/mixed), give change, and print/send the receipt.
3. As a cashier, I hold and resume a sale, and cancel a line/sale only within my permissions.
4. As a manager, I approve discounts above the cashier limit and void/return sales with reasons.
5. As a cashier, I open/close my shift and reconcile expected vs counted cash.

## Acceptance Criteria

- [ ] Completing a sale atomically posts the invoice, payments, and stock movements; a failure leaves no partial sale.
- [ ] Duplicate submission (double click / retry) cannot create two invoices: idempotency key per sale.
- [ ] Discount above role limit requires manager permission/approval and is audit-logged.
- [ ] Sales return references the original invoice, restocks sellable items, and refunds by recorded method.
- [ ] Shift close reports expected cash by payment method vs counted, with difference recorded.
- [ ] POS screen is keyboard/scanner friendly: scan-to-add without mouse, clear totals, fast item search.

## Out of Scope

- Online storefront / delivery apps.
- Loyalty points (candidate later phase).
- Installments/credit sales unless clarified as required.

## Clarification Questions (answer before `/speckit.plan`)

1. Must POS work offline and sync later? This changes the architecture - decide before planning.
2. Receipt printer type (thermal 80mm?), cash drawer, customer display?
3. Tax/VAT: prices tax-inclusive or exclusive? Receipt legal requirements (e.g. e-invoice)?
4. Customers master with credit balances needed in v1?

## Definition of Done

- Spec, plan, and tasks are consistent (`/speckit.analyze` clean or waivers recorded).
- Acceptance criteria verified by automated tests or recorded manual checks.
- Permissions for every new page/action are seeded and enforced server-side.
- No secrets in code/config; audit logging covers sensitive actions in this phase.

## Clarifications Resolved (2026-12-15, Ahmed)

- Online POS in v1 (PWA caches shell/read data; sales need connectivity),
  client-generated idempotency key per sale from day one.
- EGP, decimal money; tax rate is a setting with per-item override,
  tax-inclusive/exclusive by setting; 80mm thermal receipt via browser
  print, bilingual (Arabic default).
- Payment methods: cash, credit card, debit card, InstaPay, or a mix
  (split tender) in one sale; change is computed on the cash part only;
  each tender stores amount + reference; shift reconciliation reports
  expected totals per payment method.
- Customer account: customers master with account/statement; a sale can be
  paid partly now and the remainder scheduled as debt installments (chunk
  amounts + due dates); collect chunks later by any payment method/mix;
  overdue/due-soon chunks alert the shop (in-app + Web Push) and appear on
  the customer statement; credit limit per customer enforced by permission.
- Responsive POS: works on desktop, tablet, and mobile PWA; barcode scanner
  and phone-camera scanning; shortage warning at sale time when an item is
  at/below reorder level.
- Installments/credit sales are IN scope (supersedes the earlier out-of-scope
  note); loyalty and online storefront remain out.

## Returns & Exchange Policy Amendment (2026-12-15, Ahmed)

Returns and exchanges are governed by a per-tenant policy (settings, not
hard-coded), enforced server-side:

### Policy settings (tenant-configurable)
- Return window: number of days from sale date (default 14); after the
  window, return needs manager permission (`sales.return_override`).
- Receipt/invoice required: yes/no (default yes); without invoice, manager
  approval + customer identification recorded.
- Item condition rules: unopened / unused / defective-only; categories or
  items can be marked non-returnable (e.g. hygiene, opened food, expiry
  items past a threshold).
- Refund methods allowed: original payment method, cash, store credit
  (customer account balance), or exchange only; refund to card/InstaPay
  records the refund reference; mixed-payment sales refund per tender
  proportionally or by manager choice, recorded per tender.
- Restocking fee: percentage or fixed amount (default 0), waivable by
  permission, shown on the return document.
- Exchange: replace with same item/variant or a different item; price
  difference is collected or refunded by any payment method/mix; exchange
  is one document linking returned lines and new lines.
- Defective/warranty returns: separate reason path, can bypass condition
  rules within warranty period, routed to supplier return or repair status.

### Workflow & stock
- Return references the original invoice and lines; partial returns allowed;
  cumulative returned quantity can never exceed sold quantity.
- Each returned line gets a disposition: sellable (back to stock),
  damaged (damaged stock/adjustment), quarantine/inspection, or disposal;
  only sellable restocks sellable quantity, all via stock movements.
- Approval: cashier can process within policy; outside policy (window,
  condition, no invoice, fee waiver) requires manager permission/approval,
  audit-logged with reason.
- Money/accounts: return reduces sales/profit reports on return date,
  adjusts customer installment schedule/credit balance when the original
  sale was on account, and store credit is tracked on the customer account
  with expiry setting.
- Customer receives a return/exchange receipt (bilingual, 80mm/A4) showing
  original invoice, returned items, refund/exchange difference, and policy
  summary.
- Landing-page items: the tenant's return policy summary can be published
  on the tenant profile/item page (Phase 9) when the tenant enables it.

### Clarify — RESOLVED 2026-12-15 by Ahmed
1. Default return window **14 days** (tenant-configurable, per-category
   override allowed).
2. Refund default: **original payment method**, store credit as an option.
3. Exchange allowed to **any item**, price difference settled by any
   payment method/mix.

## Safe/Drawer Amendment (2026-12-15, Ahmed)

- POS drawer is a treasury safe (Phase 10): shift open = drawer open with
  counted float, cash sales/refunds/collections post movements to it,
  shift close counts and records variance; card/InstaPay totals reconcile
  separately and never enter the cash safe.
