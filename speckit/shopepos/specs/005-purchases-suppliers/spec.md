# Feature Specification: Purchases - Suppliers, Orders, Receiving, Returns

**Feature Branch**: `005-purchases-suppliers`  
**Created**: 2026-12-14  
**Status**: Draft - clarification required before planning

## Goal

Buy from suppliers and receive goods into stock with correct cost, supplier balances, and purchase returns.

## User Stories

1. As a manager, I manage suppliers with contact data and opening balance.
2. As a manager, I create a purchase order, then receive it fully or partially into a warehouse.
3. As a manager, I record a direct purchase invoice without a prior order when needed.
4. As a manager, I return goods to a supplier, reducing stock and supplier balance.
5. As an accountant/manager, I see supplier statement: invoices, returns, payments, balance.

## Acceptance Criteria

- [ ] Receiving posts stock movements (Phase 4) and updates item cost by the chosen valuation rule, atomically with the purchase document.
- [ ] Partial receiving keeps the order open with remaining quantities; over-receiving is blocked or permission-gated.
- [ ] Purchase return cannot exceed received quantity for that item/supplier history rules agreed in clarification.
- [ ] Supplier balance always equals sum of its posted documents and payments.
- [ ] Cancelling a posted purchase requires its own permission and reverses stock/balance with compensating movements, never deletes history.

## Out of Scope

- Full accounting/general ledger.
- Supplier portal or EDI.
- Landed cost allocation (shipping/customs) unless clarified as required.

## Clarification Questions (answer before `/speckit.plan`)

1. Purchase approval workflow needed, or single-step posting?
2. Payments to suppliers: cash/bank/cheques with due dates?
3. Tax on purchases: recoverable VAT handling?

## Definition of Done

- Spec, plan, and tasks are consistent (`/speckit.analyze` clean or waivers recorded).
- Acceptance criteria verified by automated tests or recorded manual checks.
- Permissions for every new page/action are seeded and enforced server-side.
- No secrets in code/config; audit logging covers sensitive actions in this phase.

## Clarifications Resolved (2026-12-15, Ahmed)

- Supplier/buyer account: every supplier has an account/statement (invoices,
  returns, payments, balance, opening balance) in Arabic/English.
- Scheduled debt to suppliers: a purchase can be paid partly now and the
  remainder scheduled as installment chunks (amount + due date each);
  chunks can be paid early, partially, or rescheduled with permission +
  audit; overdue and due-soon chunks alert (in-app + Web Push).
- Payments to suppliers support cash, credit card, debit card, InstaPay, or
  a mix (split tender) per payment document, each tender recorded with
  reference (e.g. InstaPay transaction reference) where applicable.
- Supplier invoices/attachments upload through TeraBox-backed storage.
- Barcode receiving: scan items while receiving a purchase into stock.

## Supplier Returns Policy Amendment (2026-12-15, Ahmed)

- Purchase returns follow the same document discipline: reference original
  purchase/receiving, partial quantities, reason (defective, expired,
  wrong item, overstock), disposition, and supplier account credit or
  refund recorded per payment method; defective customer returns can be
  grouped into a supplier return.
- Supplier return window/conditions per supplier agreement fields
  (returnable days, requires original packaging) shown as warnings, with
  manager override permission.
