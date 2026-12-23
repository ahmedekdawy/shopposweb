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

## Local development for feature 001

Run from the folder containing ShopPos.slnx. Install the SDK selected by
global.json, Node 24.24.0 with npm 11, and Docker Desktop with Linux
containers for PostgreSQL integration tests. Use a disposable database.

For local PostgreSQL, copy `src/ShopPos.Api/appsettings.Development.example.json` to `appsettings.Development.json` in the same directory. Git ignores the local copy. Set `PGPASSWORD` privately.

Inject configuration as environment variables from a private terminal or
your vault's secret injector. Keep values outside the working tree.

| Variable | Purpose |
| --- | --- |
| ConnectionStrings__ShopPos | Overrides the PostgreSQL connection string in the API's appsettings.Development.json |
| PGPASSWORD | Local PostgreSQL password when using the development connection string |
| Jwt__SigningKey | Private base64 signing key, at least 32 random bytes |
| Jwt__Issuer, Jwt__Audience | API issuer and PWA audience |
| Cors__Origins__0 | Allowed HTTPS web origin, locally https://localhost:4200 |
| Bootstrap__Id (stable UUID), Bootstrap__UserName, Bootstrap__Password | Initial platform principal only |
| Storage__Provider, Storage__Root | Local and an absolute private directory outside the web root |
| Vapid__Subject, Vapid__PublicKey, Vapid__PrivateKey | Web Push contact and key pair |

Use a trusted development certificate for localhost. The Node proxy needs
to trust the API certificate too. Use NODE_EXTRA_CA_CERTS with the trusted
public PEM if the local CA is absent from Node's trust store.

```powershell
dotnet dev-certs https --trust
dotnet tool restore
dotnet restore ShopPos.slnx
dotnet build ShopPos.slnx
dotnet test ShopPos.slnx
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet ef database update --project src/ShopPos.Infrastructure --startup-project src/ShopPos.Api
dotnet run --project src/ShopPos.Api --no-launch-profile --urls https://localhost:7043
```

Start the Angular development server in a second terminal. Provide a trusted
localhost certificate and private key outside the project via the CLI flags.

```powershell
Set-Location src/shop-pos-web
npm ci
npm test -- --watch=false
npm run build -- --configuration production
npm start -- --ssl --ssl-cert "$env:SHOPPOS_CERT" --ssl-key "$env:SHOPPOS_KEY" --proxy-config proxy.conf.json
```

Open https://localhost:4200. The proxy forwards /api/** to
https://localhost:7043 with certificate verification enabled. For installed
PWA checks serve the production output and API under one trusted HTTPS
origin. See [feature verification](specs/001-foundation-identity-permissions/quickstart.md)
for migrations and device scenarios as those modules become available.
