# Feature Specification: Dashboard & Reports

**Feature Branch**: `007-dashboard-reports`  
**Created**: 2026-12-14  
**Status**: Draft - clarification required before planning

## Goal

Give the owner/manager a clear picture: today's sales, profit, stock value, low stock, top items, and exportable reports - computed from posted documents only.

## User Stories

1. As an owner, I see today/this week/this month sales, invoices count, average invoice, and gross profit.
2. As a manager, I see top-selling items, slow-moving items, and low-stock list.
3. As a manager, I see stock value by warehouse/category and supplier/customer balances summary.
4. As a manager, I filter reports by date/branch/cashier and export to Excel/PDF.

## Acceptance Criteria

- [ ] Dashboard numbers reconcile with posted sales/purchase/stock documents for the same filters.
- [ ] Reports respect permissions: a cashier cannot see profit/cost reports without the report permission.
- [ ] Date filters use shop timezone and a defined business day (shift) boundary.
- [ ] Exports contain the same filtered data shown on screen.

## Out of Scope

- BI/data warehouse.
- Forecasting beyond simple low-stock/reorder suggestions.

## Clarification Questions (answer before `/speckit.plan`)

1. Which 5 reports matter most for v1?
2. Profit definition: sale price minus valuation cost at time of sale?
3. Dashboard refresh: on load only, or near-real-time?

## Definition of Done

- Spec, plan, and tasks are consistent (`/speckit.analyze` clean or waivers recorded).
- Acceptance criteria verified by automated tests or recorded manual checks.
- Permissions for every new page/action are seeded and enforced server-side.
- No secrets in code/config; audit logging covers sensitive actions in this phase.

## Clarifications Resolved (2026-12-15, Ahmed)

- Dashboard and reports are bilingual (Arabic default, RTL) and responsive
  in the PWA; exports (Excel/PDF) follow the selected language.
- Alerts center: item shortage list, overdue installment chunks (customers
  and suppliers), due-soon chunks, and low-stock value, each linking to the
  item/account; alerts also delivered by Web Push per Phase 1 preferences.
- Receivables/payables reports: customer balances, supplier balances,
  installment schedule by due date (chunk calendar), aging of overdue debt.
- Sales-by-payment-method report: cash / credit / debit / InstaPay / mixed.

## Multi-Tenant Amendment (2026-12-15, Ahmed)

- Tenant dashboard shows only its own data; platform admin gets a separate
  platform overview (tenants count, items shared to landing, store types).
- Landing-page insights per tenant: shared items count, item views, and
  WhatsApp/profile clicks (aggregated, no visitor personal data).

## Finance Reports Amendment (2026-12-15, Ahmed)

- Dashboard adds: today's expenses, safe/bank balances, net profit (period),
  overdue debts total, and zakat due reminder near the hawl date.
- Net profit, zakat statement, and bad-debts/aging reports are specified in
  Phase 10 (`specs/010-expenses-treasury-finance/spec.md`) and surfaced here.

## Profit & Loss Amendment (2026-12-15, from حاسبني PRO ad)

- Explicit profit-and-loss (الأرباح والخسائر) report per period/branch:
  revenue, COGS, gross profit, expenses by category, other income,
  net profit/loss, compared with previous period. This is the same
  calculation as the Phase 10 net-profit report, presented as a P&L
  statement — one formula defined in Phase 10, never a second one here; dashboard cards for
  total sales, total purchases, net profit, customers count, sales chart,
  top-selling products, and alerts (low stock, due invoices, customer
  debts) — Arabic default, responsive.
