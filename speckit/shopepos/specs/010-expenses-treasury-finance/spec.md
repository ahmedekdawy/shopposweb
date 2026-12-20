# Feature Specification: Expenses, Treasury/Safe, Net Profit, Zakat, Bad Debts

**Feature Branch**: `010-expenses-treasury-finance`
**Created**: 2026-12-15
**Status**: Clarified 2026-12-15 (zakat inventory at cost, nisab gold 85g, mandatory counted safe opening daily, bad-debt write-off after 180 days with graded provision) - ready for plan when its turn comes

## Goal

Track the shop's other expenses and cash safes, and produce trustworthy
financial outcomes: net profit, zakat calculation, and a bad-debts report —
all computed from posted documents, per tenant (and branch where relevant).

## User Stories

1. As a manager, I record other expenses (rent, salaries, utilities,
   transport, maintenance, marketing, fees...) by category, date, amount,
   payment method, and attachment, including recurring monthly expenses.
2. As a cashier/manager, I open the safe (خزنة) at day/shift start with a
   counted opening balance, record cash in/out during the day, transfer
   between safe and bank, and close with a counted balance and variance.
3. As an owner, I see net profit for a period: gross profit minus expenses,
   discounts, returns effect, and other income/expenses, reconciled to
   posted documents.
4. As an owner, I calculate zakat on its due date (hawl) from zakatable
   assets and liabilities, with a clear statement I can review and print.
5. As a manager, I see a bad-debts report: overdue customer debts by aging,
   expected-loss provision, write-offs with approval, and later recoveries.
6. As an admin, I review logs: audit log (who changed what), activity log
   (logins, safe open/close, approvals), and system/error log.

## Expenses

- Expense categories are data (name_ar/name_en, parent category), seeded
  defaults + tenant additions; expense document: date, category, amount,
  currency EGP, payment method (cash from safe / bank / card / InstaPay),
  paid-to, notes, attachment (TeraBox-backed upload), branch, created-by.
- Recurring expenses: template (amount, category, day of month) generates
  a draft each period for confirmation; never posts silently.
- Approval: expenses above a tenant-set threshold need manager approval
  (`expenses.approve`); editing/deleting a posted expense is by reversal
  document, audit-logged, never hard delete.
- Expenses feed net profit and cash-safe/bank balances by payment method.

## Treasury / Safe (الخزنة)

- Multiple safes/cash boxes per tenant/branch (main safe, POS drawer, bank
  account as a treasury account), each with currency and responsible user.
- Open safe: opening counted balance (denominations optional), date/time,
  opened-by; a safe must be opened before cash sales/expenses post to it
  (tenant setting can relax this for the POS drawer tied to a shift).
- Movements: cash in (sales, collections, deposits), cash out (expenses,
  supplier payments, refunds, withdrawals), transfers safe<->bank and
  safe<->safe; every movement references its source document.
- Close safe: counted balance vs system balance, variance recorded with
  reason and approver; closing report bilingual, printable.
- Safe balance always equals opening + sum of posted movements; no direct
  balance edit. Permissions: `treasury.open`, `treasury.close`,
  `treasury.transfer`, `treasury.view`, variance approval separate.

## Logs

- Audit log (Phase 1): sensitive create/edit/reverse/approve with old/new
  values, user, tenant, time, IP/device where available.
- Activity log: login/logout, failed logins, safe open/close, shift
  open/close, approvals/rejections, sharing/profile changes, exports.
- System log: API errors with trace id, background jobs (uploads, push,
  recurring expenses, alerts), integration failures; searchable by date,
  level, trace id; retention setting; logs are append-only for tenant users.

## Net Profit Report

- Period report (day/week/month/custom, branch filter): sales, returns,
  cost of goods sold (valuation rule), gross profit, discounts, other
  income, expenses by category, bad-debt provision/write-off effect,
  **net profit**, with drill-down to documents; numbers reconcile to posted
  sales/purchases/expenses/returns for the same period.
- Cash-flow view alongside: cash in/out by method and safe/bank balances,
  so profit vs cash difference (credit sales, installments, stock) is clear.
- Permission-gated (`reports.profit`); cashier never sees profit by default.

## Zakat Calculation (حساب الزكاة)

- Tenant settings: zakat due date (hawl, Hijri date supported with
  Gregorian equivalent), nisab basis (gold 85g / silver 595g) with gold/
  silver price entered or fetched by setting, rate default 2.5%.
- Zakatable assets at calculation date: cash in safes + bank balances,
  inventory value (valuation basis setting: cost or expected sale price),
  collectible customer receivables (excluding doubtful/bad debts),
  other zakatable assets entered manually with notes.
- Deductible liabilities: supplier payables due, installment chunks due,
  expenses payable, other debts entered manually.
- Statement shows each line with its source (safe, bank, inventory report,
  receivables aging), nisab check (below nisab => no zakat due, shown
  clearly), zakat amount, previous payments, remaining; printable bilingual.
- The calculation is a report/aid, not a fatwa: assumptions are printed on
  the statement and every manual adjustment is audit-logged.

## Bad Debts Report (الديون المعدومة)

- Aging of customer receivables: current, 1-30, 31-60, 61-90, 90+ days
  overdue, by customer with last payment date and contact/WhatsApp action.
- Provision: tenant-set percentage per aging bucket; provision total feeds
  net profit view as an estimate line (clearly labelled, reversible).
- Write-off: marking a debt (or part) as bad requires `debts.write_off`
  permission + reason; it moves the amount out of receivables into a
  bad-debts account, audit-logged, never deletes the original documents.
- Recovery: collecting a written-off debt later is recorded as recovery
  income linked to the original write-off; customer statement shows it.
- Report totals reconcile: receivables = current + overdue + provision
  view + written-off - recoveries, for the chosen date.

## Acceptance Criteria

- [ ] Expense, safe movement, and write-off documents post atomically and
  reverse only by compensating documents; balances always reconcile.
- [ ] Safe cannot close with unexplained variance above tenant threshold
  without approver + reason.
- [ ] Net profit for a period equals the sum of its drill-down documents.
- [ ] Zakat statement lines trace to safe/bank/inventory/receivables
  sources; below-nisab case shows zero due with explanation.
- [ ] Bad-debts aging buckets sum to total receivables; write-off and
  recovery keep full history.
- [ ] Logs are searchable, append-only, and permission-gated; exports
  (Excel/PDF) match screen filters and language (Arabic default).

## Out of Scope

- Full double-entry general ledger / chart of accounts (candidate later).
- Payroll calculation (salaries recorded as expenses only, for now).
- Tax filing integration (e-invoice/tax reports candidate later phase).

## Clarification Questions (answer before `/speckit.plan`)

1. ~~Zakat inventory basis?~~ Resolved 2026-12-15 by Ahmed: **cost price** (tenant setting can switch to expected sale price).
2. ~~Nisab basis?~~ Resolved 2026-12-15 by Ahmed: **gold, 85 grams** default (silver 595g available as setting).
3. ~~Bad-debt provision/write-off timing?~~ Resolved 2026-12-15 by Ahmed: write-off allowed after **180 days overdue** (permission + reason); provision defaults by aging: current 0%, 1-30 days 10%, 31-60 25%, 61-90 50%, 90+ 100% — all tenant settings.
4. ~~Safe opening?~~ Resolved 2026-12-15 by Ahmed: **mandatory counted opening every day** — the safe/drawer cannot accept cash movements until opened with a counted balance; difference vs yesterday's closing is recorded as opening variance with reason.

## Definition of Done

- Spec, plan, and tasks consistent (`/speckit.analyze` clean or waivers).
- Acceptance criteria verified by tests/manual checks; permissions seeded
  and enforced server-side; bilingual responsive screens.
