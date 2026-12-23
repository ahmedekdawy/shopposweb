# Permission Catalog & Page Tree (Phase 1 seed — authoritative)

The Phase 1 analysis prepared this catalog on 2026-12-15. It was
updated the same day after Ahmed added multi-tenancy/marketplace (Phase 9),
expenses/treasury/finance (Phase 10), and tenant logo — those permissions
and pages are now in this catalog too, so Phase 1 seeding covers all 10 phases.
Ahmed can change any default role grant; the codes themselves are the
contract every later phase seeds against. Sensitive permissions are
audit-logged with old/new values (constitution principle III).

Role key: **A** = Admin, **M** = Manager, **C** = Cashier,
**S** = Storekeeper. Admin receives every shop permission. Platform permissions cannot be granted to a shop role.
`limit` = grant may carry a `limit_value` (e.g. max discount %).

## Phase 1 — Foundation
| Code | Sensitive | Default roles |
|---|---|---|
| `users.view` | | A, M |
| `users.manage` | yes | A |
| `roles.view` | | A, M |
| `roles.manage` | yes | A |
| `permissions.assign` | yes | A |
| `pages.manage` | yes | A |
| `audit.view` | | A, M |
| `settings.manage` | yes | A |
| `notifications.manage` | | A, M (own preferences: every user, no permission needed) |
| `uploads.manage` | | A, M |
| `tenants.manage` | yes | platform super-admin only (not a tenant role) |
| `store_types.manage` | yes | platform super-admin only |
| `store_types.propose` | | A |
| `tenant_profile.manage` | yes | A, M (includes tenant logo upload/replace/remove) |
| `sharing.manage` | yes | A, M |
| `templates.manage` | | A, M |
| `support.create` | | A, M (own tenant's tickets; help pages: any logged-in user) |
| `support.manage` | yes | platform super-admin only (reply/close any tenant's ticket) |

Personal preferences require the signed-in owner policy. They are outside the assignable role catalog.

## Phase 2 — Catalog
| Code | Sensitive | Default roles |
|---|---|---|
| `items.view` | | A, M, C, S |
| `items.manage` | | A, M |
| `items.price.change` | yes | A, M |
| `items.import` | yes | A, M |
| `categories.manage` | | A, M |
| `items.labels.print` | | A, M, S (barcode label print queue) |

## Phase 3 — AI item generation
| Code | Sensitive | Default roles |
|---|---|---|
| `ai.generate` | | A, M |
| `ai.approve` | yes | A, M |
| `ai.logs.view` | | A |

## Phase 4 — Stock
| Code | Sensitive | Default roles |
|---|---|---|
| `stock.view` | | A, M, S |
| `stock.adjust` | yes | A, M |
| `stock.transfer` | | A, M, S |
| `stock.stocktake` | yes (approve) | A, M, S (count); approve A, M |
| `stock.opening` | yes | A, M |
| `alerts.view` | | A, M, S |

## Phase 5 — Purchases & suppliers
| Code | Sensitive | Default roles |
|---|---|---|
| `suppliers.view` | | A, M |
| `suppliers.manage` | | A, M |
| `suppliers.statement` | | A, M |
| `purchases.view` | | A, M, S |
| `purchases.create` | | A, M |
| `purchases.receive` | | A, M, S |
| `purchases.return` | yes | A, M |
| `purchases.cancel` | yes | A, M |

## Phase 6 — POS & sales, customers, installments
| Code | Sensitive | Default roles |
|---|---|---|
| `sales.create` | | A, M, C |
| `sales.view` | | A, M, C (cashier: own sales/shift only) |
| `sales.void` | yes | A, M |
| `sales.return` | yes | A, M |
| `sales.price_type.switch` | yes | A, M (retail↔wholesale per sale; cashier: no default grant) |
| `sales.discount` | yes, `limit` | A, M, C (see approved limits below) |
| `sales.discount.approve` | yes | A, M (separate above-limit approval) |
| `shifts.manage` | | A, M, C (own shift; manager: all) |
| `customers.view` | | A, M, C |
| `customers.manage` | | A, M, C |
| `customers.statement` | | A, M |
| `installments.view` | | A, M, C |
| `installments.collect` | | A, M, C |
| `installments.reschedule` | yes | A, M |

### Discount approval

The starting limits approved on 2026-12-20 are Cashier 5%, Manager 20% and Admin 100%. Storekeeper has no default discount grant. Zero permits no positive discount. Explicitly uncapped grants allow up to 100%. A missing grant never implies an unlimited discount.

Require a direct grant to request a discount. Above the requester’s effective limit, require a different active user in the same shop with both `sales.discount.approve` and a sufficient current discount limit. Approval does not increase the requester’s standing limit. Deny self-approval and requests above 100%. Record requester, approver, timestamp, sale reference and old/new discount values. Phase 001 seeds and tests this policy. Phase 006 applies it to sales.

## Phase 7 — Dashboard & reports
| Code | Sensitive | Default roles |
|---|---|---|
| `dashboard.view` | | A, M |
| `reports.view` | | A, M |
| `reports.profit` | yes | A, M |
| `reports.export` | | A, M |

## Phase 8 — Hardening
| Code | Sensitive | Default roles |
|---|---|---|
| `system.backup` | yes | A |
| `system.health` | | A, M |

## Phase 9 — Marketplace landing & tenant profiles
| Code | Sensitive | Default roles |
|---|---|---|
| `marketplace.view` | | A, M (public landing itself needs no login) |
| `marketplace.publish` | yes | A, M (tenant/item sharing + hide-price switches) |
| `tenant_profile.view` | | A, M, C, S |

## Phase 10 — Expenses, treasury/safe, finance
| Code | Sensitive | Default roles |
|---|---|---|
| `expenses.view` | | A, M |
| `expenses.create` | | A, M |
| `expenses.approve` | yes | A, M (above tenant threshold) |
| `expenses.reverse` | yes | A, M |
| `treasury.view` | | A, M |
| `treasury.open` | yes | A, M, C (own drawer/safe, counted opening) |
| `treasury.close` | yes | A, M, C (own drawer/safe) |
| `treasury.transfer` | yes | A, M |
| `treasury.variance.approve` | yes | A, M |
| `logs.view` | | A, M (audit/activity/system, append-only) |
| `zakat.view` | | A, M |
| `zakat.calculate` | yes | A, M (manual adjustments audit-logged) |
| `debts.view` | | A, M |
| `debts.write_off` | yes | A (after 180 days overdue, reason required) |
| `debts.recover` | yes | A, M |

Net profit reuses `reports.profit` (Phase 7); cashier never sees it by default.
The Phase 7 profit-and-loss report and the Phase 10 net-profit report are
one calculation with two presentations (P&L statement vs finance summary),
never two formulas: revenue − returns − COGS − discounts − expenses by
category − bad-debt effect, defined once in Phase 10 and surfaced in Phase 7.


## Seeded page tree (title_ar / title_en, required permission)
| Route | Title (ar default) | Required permission |
|---|---|---|
| `/dashboard` | لوحة المتابعة / Dashboard | `dashboard.view` |
| `/pos` | نقطة البيع / POS | `sales.create` |
| `/sales` | المبيعات / Sales | `sales.view` |
| `/customers` | العملاء / Customers | `customers.view` |
| `/installments` | الأقساط / Installments | `installments.view` |
| `/items` | الأصناف / Items | `items.view` |
| `/ai-items` | توليد أصناف بالذكاء الاصطناعي / AI Items | `ai.generate` |
| `/stock` | المخزون / Stock | `stock.view` |
| `/alerts` | التنبيهات / Alerts | `alerts.view` |
| `/purchases` | المشتريات / Purchases | `purchases.view` |
| `/suppliers` | الموردون / Suppliers | `suppliers.view` |
| `/reports` | التقارير / Reports | `reports.view` |
| `/users` | المستخدمون / Users | `users.view` |
| `/roles` | الأدوار والصلاحيات / Roles & Permissions | `roles.view` |
| `/pages` | الصفحات / Pages | `pages.manage` |
| `/audit` | سجل التدقيق / Audit Log | `audit.view` |
| `/settings` | الإعدادات / Settings | `settings.manage` |
| `/notifications` | الإشعارات / Notifications | (any logged-in user) |
| `/tenant-profile` | ملف المحل والشعار / Tenant Profile & Logo | `tenant_profile.manage` |
| `/marketplace` | صفحة العرض العامة / Marketplace Sharing | `marketplace.publish` |
| `/expenses` | المصروفات / Expenses | `expenses.view` |
| `/treasury` | الخزنة / Treasury & Safe | `treasury.view` |
| `/finance/net-profit` | صافي الأرباح / Net Profit | `reports.profit` |
| `/finance/zakat` | حساب الزكاة / Zakat | `zakat.view` |
| `/finance/bad-debts` | الديون المعدومة / Bad Debts | `debts.view` |
| `/logs` | السجلات / Logs | `logs.view` |
| `/support` | الدعم الفني / Support | `support.create` |
| `/reports/profit-loss` | الأرباح والخسائر / Profit & Loss | `reports.profit` |

Pages for later phases are seeded in Phase 1 but stay hidden until their
phase ships (page `is_active` flag, default false for phases 2–10).
Platform pages (tenants, store types) live in the platform-admin area,
not in a tenant's page tree.
