# Implementation Plan: Foundation - Users, Roles, Pages, Permissions

**Branch**: `001-foundation-identity-permissions` | **Date**: 2026-12-15 |
**Spec**: [spec.md](spec.md) (clarified 2026-12-15)

## Summary

Secure login + data-driven authorization (users, roles, pages, named
permissions, audit), bilingual Arabic-default UI, responsive installable PWA
with Web Push notifications, and TeraBox-backed uploads behind an
`IFileStorage` abstraction — the foundation every later phase builds on.

## Technical Context

- **Backend**: ASP.NET Core Web API, .NET 11.0.1 (latest stable, STS;
  .NET 10 LTS is the fallback if long-term support is preferred over latest —
  Ahmed asked for latest, so 11), C# latest.
- **Architecture**: Clean Architecture — Domain / Application /
  Infrastructure / API (+ Tests). CQRS with MediatR: every use case is a
  Command or Query with its own handler; pipeline behaviors for validation
  (FluentValidation), authorization (named permission), audit, logging,
  and transaction.
- **ORM/DB**: EF Core 11.0.1 + Npgsql, PostgreSQL. All table/column/index/
  constraint names lowercase snake_case via `UseSnakeCaseNamingConvention()`
  (EFCore.NamingConventions), enforced by an integration test over
  `information_schema`.
- **Frontend**: Angular latest stable, standalone components, **Reactive Forms only** (typed FormGroup/
  FormControl/FormArray, custom validators mirroring server rules,
  dynamic forms generated from item templates in Phase 2), lazy-loaded
  feature routes, responsive layout (mobile/tablet/desktop-POS), PWA via
  `@angular/pwa` service worker (app-shell + asset caching; API GET caching
  only for safe read-only endpoints), install prompt.
- **i18n**: Arabic default (RTL) / English (LTR). UI strings in translation
  files (ngx-translate or Angular i18n with runtime switch — runtime switch
  preferred so language changes without reload); `dir`/`lang` on `<html>`
  switch with language; per-user `language` preference; API error/validation
  messages localized via `Accept-Language`; dates/numbers/currency formatted
  per locale (EGP).
- **Auth**: short-lived JWT access token (permissions as claims, re-checked
  server-side per endpoint) + rotated, hashed refresh token (httpOnly cookie
  or secure storage per client), lockout 5 attempts / 15 minutes, admin reset.
- **Notifications**: Web Push (VAPID) for mobile + web; `push_subscription`
  per user/device; in-app `notification` center; per-user preferences;
  notification text localized (Arabic default). HTTPS required; iOS requires
  installed PWA.
- **Uploads**: `IFileStorage` in Application; Infrastructure providers:
  `TeraBoxFileStorage` (official TeraBox Open Platform: OAuth authorization,
  precreate -> sharded upload -> create; client_id/client_secret from
  environment/Key Vault) and `LocalFileStorage` fallback switchable by
  configuration. Uploads queued (background worker) with retry/backoff;
  `uploaded_file` metadata table tracks status (pending/uploading/stored/
  failed), provider, remote path/id, size, content type, owner, entity link.
  No TeraBox password or browser cookie is stored anywhere.
- **API**: versioned REST `/api/v1/...`, DTOs only, pagination, ProblemDetails
  with trace id, OpenAPI.

## Data Model (Phase 1, all lowercase snake_case)

- `branch` (id, name_ar, name_en, is_active) — seeded one branch.
- `app_user` (id, user_name, email, phone, password_hash, full_name,
  language default 'ar', is_active, failed_login_count, locked_until,
  created_at, updated_at)
- `role` (id, name_ar, name_en, is_system), `user_role` (user_id, role_id)
- `permission` (id, code e.g. `sales.void`, module, name_ar, name_en,
  is_sensitive), `role_permission` (role_id, permission_id, limit_value
  nullable — e.g. max discount %)
- `page` (id, parent_id, route unique, title_ar, title_en, icon, sort_order,
  required_permission_id, is_active — later-phase pages seeded inactive)
- `refresh_token` (id, user_id, token_hash, expires_at, revoked_at,
  replaced_by_id, device_info)
- `audit_log` (id, user_id, action, entity, entity_id, old_values jsonb,
  new_values jsonb, created_at)
- `notification` (id, user_id, type, title_ar, title_en, body_ar, body_en,
  link, is_read, created_at)
- `push_subscription` (id, user_id, endpoint, p256dh, auth, device_info,
  created_at, last_seen_at)
- `notification_preference` (user_id, type, in_app, push)
- `uploaded_file` (id, provider, remote_path, remote_id, original_name,
  content_type, size_bytes, status, entity_type, entity_id, uploaded_by,
  created_at, error)
- `setting` (key primary key, value jsonb) — tax rate, tax-inclusive flag, shop name
  ar/en, receipt header, default language, etc.

Seed: Admin/Manager/Cashier/Storekeeper roles, the permission catalog and
page tree exactly as listed in [permissions.md](permissions.md) (the
authoritative list — do not invent codes during implementation), one
branch, admin user (password from environment on first run).

Constraints: `app_user.user_name` and `app_user.email` unique;
`permission.code` unique; `push_subscription.endpoint` unique (re-subscribe
updates the row); `uploaded_file` carries `checksum`, and upload size/type
limits come from `setting` (defaults: 20 MB, images/PDF/Excel/CSV).
Refresh-token cookie: httpOnly + SameSite=Lax + Secure, with CSRF
protection on cookie-authenticated endpoints; CORS restricted to the PWA
origin. TeraBox OAuth access/refresh tokens are stored encrypted
(Data Protection) in a `storage_credential` row — never in config, never a
browser cookie/password.

## Project Structure

```text
src/
  ShopPos.Domain/          entities, value objects, domain rules
  ShopPos.Application/     CQRS commands/queries + handlers (MediatR),
                           DTOs, validators, interfaces (IFileStorage,
                           INotificationSender, ICurrentUser)
  ShopPos.Infrastructure/  EF Core DbContext + configurations (snake_case),
                           migrations, seed, TeraBox/local file storage,
                           Web Push sender, JWT/refresh services
  ShopPos.Api/             controllers (thin, MediatR dispatch),
                           middleware (ProblemDetails, localization),
                           Program.cs, appsettings (no secrets)
  shop-pos-web/            Angular PWA (responsive, ar/en, RTL/LTR)
tests/
  ShopPos.UnitTests/       handlers, validators, permission logic
  ShopPos.IntegrationTests/ API + PostgreSQL (Testcontainers): login,
                           403 without permission, snake_case naming audit,
                           menu filtering, push subscription, upload queue
```

## Constitution Check

- Spec before code: spec clarified 2026-12-15; this plan + tasks next;
  analyze before implement. PASS
- Money/stock: no money/stock in Phase 1; settings hold tax/currency. PASS
- Server-side permissions: every endpoint declares a permission; pipeline
  behavior enforces; menu filtering is presentation only. PASS
- Modular monolith: Identity module first; notifications/uploads are shared
  foundation services behind interfaces. PASS
- Tests: unit + integration per acceptance criteria (see tasks). PASS
- AI: none in Phase 1. N/A
- Bilingual/PWA/push/TeraBox/snake_case/latest .NET+EF: covered above. PASS

## Risks / Notes

- .NET 11 is STS, so its support window is shorter than .NET 10 LTS;
  "latest" was Ahmed's choice — confirm the exact support end date at
  implementation time and revisit at Phase 8.
- TeraBox Open Platform access must be applied for (client_id/secret);
  until granted, the local provider runs and TeraBox is switched on by
  configuration. Uploads must never depend on a personal browser session.
- Web Push on iOS works only for installed PWAs (16.4+); in-app notification
  center is the guaranteed channel, push is best-effort.

## Multi-Tenancy Amendment (2026-12-15, Ahmed)

- `tenant` and `store_type` tables join Phase 1; every tenant-owned table
  gains `tenant_id`; EF Core global query filters + a tenant-resolution
  middleware (JWT `tenant_id` claim) scope all data access. Platform
  super-admin is a separate role with `tenants.manage`/`store_types.manage`.
- Tenant onboarding flow: register shop -> choose store type from global
  list or propose new category (pending approval) -> seed roles/permissions/
  pages/settings for the tenant -> set public profile + sharing opt-ins.
- Tenant profile fields: name_ar/name_en, slug, description_ar/en, address,
  mobile, whatsapp_number, latitude, longitude, share_items_to_landing,
  publish_profile. Public exposure is Phase 9; Phase 1 stores and edits them.
- Isolation integration tests: tenant A token cannot read/write tenant B
  users/roles/pages/settings by id or list; platform token can manage
  tenants but not tenant business data.
- Tenant registration is self-service with platform approval (Ahmed, 2026-12-15): pending tenant has no business access and nothing public until approved.
