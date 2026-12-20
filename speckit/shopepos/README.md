# Shop POS

A point-of-sale and shop management system built phase by phase with
[GitHub Spec Kit](https://github.github.io/spec-kit/quickstart.html)
(spec-driven development): each phase gets its own spec before any code.

## Modules

Items/catalog, POS sales, stock/inventory (opening stock, shortage alerts),
purchases/suppliers, customer & supplier accounts with installment schedules,
dashboard and reports, users, roles, pages, permissions, notifications,
TeraBox uploads, and AI-assisted item generation (drafts approved by a human).
Bilingual Arabic (default) / English responsive PWA.

## Phases (one Spec Kit feature per phase)

| Phase | Feature | Spec |
|---|---|---|
| 1 | Foundation: users, roles, pages, permissions, auth, audit | `specs/001-foundation-identity-permissions/spec.md` |
| 2 | Catalog: items, categories, units, barcodes, prices | `specs/002-catalog-items/spec.md` |
| 3 | AI item generation (draft -> review -> approve) | `specs/003-ai-item-generation/spec.md` |
| 4 | Stock: warehouses, movements, adjustments, stocktaking | `specs/004-stock-inventory/spec.md` |
| 5 | Purchases: suppliers, purchase orders, receiving, returns | `specs/005-purchases-suppliers/spec.md` |
| 6 | POS & sales: cart, payment, receipt, returns, shifts | `specs/006-pos-sales/spec.md` |
| 7 | Dashboard & reports | `specs/007-dashboard-reports/spec.md` |
| 8 | Hardening: backup, deployment, performance, audit review | `specs/008-hardening-deployment/spec.md` |
| 9 | Marketplace landing page, tenant profiles, store types | `specs/009-marketplace-landing/spec.md` |
| 10 | Expenses, treasury/safe, logs, net profit, zakat, bad debts | `specs/010-expenses-treasury-finance/spec.md` |

## How each phase is built (Spec Kit full path)

1. `/speckit.specify` - what and why, no tech stack
2. `/speckit.clarify` - answer the open questions in the spec
3. `/speckit.plan` - stack and architecture for this phase
4. `/speckit.checklist` - requirements quality gate
5. `/speckit.tasks` - ordered, testable tasks
6. `/speckit.analyze` - spec/plan/tasks consistency
7. `/speckit.implement` - build task by task
8. `/speckit.converge` - verify code against spec

The project constitution is in `.specify/memory/constitution.md` and applies
to every phase.

## Decisions (resolved 2026-12-15 by Ahmed)

- Bilingual Arabic/English, Arabic default (RTL/LTR), per-user language.
- PostgreSQL; all table/column names lowercase snake_case.
- Latest stable .NET (11.0.1) + EF Core (11.0.1), Clean Architecture,
  CQRS with MediatR.
- Responsive Angular PWA (installable) with Web Push notifications on
  mobile and web; in-app notification center and alerts.
- Uploads to TeraBox via its official Open Platform (credentials in
  environment/Key Vault) behind an `IFileStorage` abstraction with a
  configuration-switchable fallback provider.
- Multi-tenant (tenant = shop, branch inside tenant); online POS with
  idempotency keys; tenant isolation enforced by query filters + tests.
- EGP; tax as a setting; 80mm browser-printed bilingual receipt.
- Variants yes; expiry/serial/weight as optional per-item flags.
- Opening (start) stock document; barcode everywhere (scanner + camera).
- Payments: cash, credit card, debit card, InstaPay, or mixed split tender.
- Customer accounts and supplier/buyer accounts with scheduled debt:
  installment chunks with due dates, statements, overdue alerts.
- Item shortage alerts (in-app + Web Push) at/below reorder level.
- Other expenses (categories, recurring, approvals, attachments), treasury/
  safe open-close with counted balances and variance, audit/activity/system
  logs, net profit report, zakat calculation statement, and bad-debts
  aging/provision/write-off/recovery report (Phase 10).
- Multi-tenant: each tenant (shop) chooses a store type from a global list
  or proposes a new store-type category (platform-approved).
- Item templates (predefined per store type + tenant-created) with property
  definitions and allowed-value lists; item property values stored as a
  JSON object (`properties` jsonb), validated against the template.
- Public landing page over all tenants: filter store type -> item category
  -> item name; cards show tenant name + product name; shared item details
  open without login; tenant profile with name, address, description,
  mobile, WhatsApp, and geolocation on a map when available; sharing is
  opt-in per tenant and per item.

Phase 1 plan, tasks, and the authoritative permission catalog/page tree:
`specs/001-foundation-identity-permissions/` (`plan.md`, `tasks.md`,
`permissions.md`). Phase 1 analyze ran 2026-12-15; findings fixed.
