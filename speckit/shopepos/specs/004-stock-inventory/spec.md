# Feature Specification: Stock - Warehouses, Movements, Adjustments, Stocktaking

**Feature Branch**: `004-stock-inventory`  
**Created**: 2026-12-14  
**Status**: Draft - clarification required before planning

## Goal

Track stock truthfully: every quantity change is an auditable movement, with current balance, low-stock alerts, adjustments, and stocktaking.

## User Stories

1. As a storekeeper, I see current quantity per item per warehouse and its movement history.
2. As a manager, I transfer stock between warehouses with a transfer document.
3. As a manager, I adjust stock (damage, loss, correction) with a reason; adjustments need their own permission.
4. As a manager, I run stocktaking: enter counted quantities, review differences, approve to post adjustment movements.
5. As a manager, I get low-stock alerts below reorder level.

## Acceptance Criteria

- [ ] On-hand quantity always equals the sum of posted movements; there is no direct quantity edit anywhere.
- [ ] A movement document posts atomically: all lines or none.
- [ ] Negative stock is blocked or explicitly allowed per a recorded setting, consistently in POS and adjustments.
- [ ] Every movement records document type/number, user, time, warehouse, item, quantity, and reason where applicable.
- [ ] Stocktaking approval creates adjustment movements only for approved differences.

## Out of Scope

- Purchase receiving (Phase 5 posts movements through this module).
- Sale deduction (Phase 6 posts movements through this module).
- Advanced valuation methods beyond the chosen one (clarify).

## Clarification Questions (answer before `/speckit.plan`)

1. One warehouse or many? Branches each with own stock?
2. Inventory valuation: moving average cost, FIFO, or last purchase price?
3. Allow negative stock at POS when system quantity is wrong?

## Definition of Done

- Spec, plan, and tasks are consistent (`/speckit.analyze` clean or waivers recorded).
- Acceptance criteria verified by automated tests or recorded manual checks.
- Permissions for every new page/action are seeded and enforced server-side.
- No secrets in code/config; audit logging covers sensitive actions in this phase.

## Clarifications Resolved (2026-12-15, Ahmed)

- Opening (start) stock: a dedicated opening-stock document per
  warehouse/branch to load starting quantities (with cost) at go-live,
  posted as auditable `opening` movements, importable from Excel/CSV with
  barcode matching, reversible only by a compensating document.
- Barcode-driven stock work: receiving, transfers, adjustments, and
  stocktaking accept scanner and phone-camera barcode entry in the PWA.
- Shortage alerts: when on-hand reaches or falls below reorder level (and
  again at zero), raise an in-app alert + Web Push to users with
  `alerts.view`/stock permissions, in Arabic by default, deduplicated until
  stock rises above the level or the alert is acknowledged; a shortage list
  shows item, on-hand, reorder level, and suggested order quantity.
- Single warehouse/branch in v1 (branch-ready schema per Phase 1);
  valuation and negative-stock setting remain to confirm in this phase's
  clarify step.
