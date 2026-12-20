# Shop POS — Spec Files Index

Constitution: `.specify/memory/constitution.md` (v1.2.0)

| Phase | Spec file | Status |
|---|---|---|
| 1 Foundation: tenants, users, roles, pages, permissions, auth, audit, i18n, PWA, notifications, uploads, tenant logo | `specs/001-foundation-identity-permissions/spec.md` (+ `plan.md`, `tasks.md`, `permissions.md`) | Clarified, plan+tasks ready |
| 2 Catalog: items, categories, barcodes, prices, templates, JSON properties | `specs/002-catalog-items/spec.md` | Draft + amendments |
| 3 AI item generation (draft -> review -> approve) | `specs/003-ai-item-generation/spec.md` | Draft + amendments |
| 4 Stock: opening stock, movements, adjustments, stocktaking, shortage alerts | `specs/004-stock-inventory/spec.md` | Draft + amendments |
| 5 Purchases: suppliers/buyer accounts, orders, receiving, returns, installments | `specs/005-purchases-suppliers/spec.md` | Draft + amendments |
| 6 POS & sales: cart, split payments, customer accounts/installments, returns/exchange, shifts/safe drawer | `specs/006-pos-sales/spec.md` | Draft + amendments, returns defaults approved |
| 7 Dashboard & reports | `specs/007-dashboard-reports/spec.md` | Draft + amendments |
| 8 Hardening: backup, deployment, performance, security, tenant isolation | `specs/008-hardening-deployment/spec.md` | Draft + amendments |
| 9 Marketplace landing page, tenant profiles, store types, SEO | `specs/009-marketplace-landing/spec.md` | Clarified |
| 10 Expenses, treasury/safe, logs, net profit, zakat, bad debts | `specs/010-expenses-treasury-finance/spec.md` | Clarified |

Each phase follows Spec Kit: specify -> clarify -> plan -> checklist ->
tasks -> analyze -> implement -> converge. Phase 1 is next to implement.
