# Tasks: Foundation - Users, Roles, Pages, Permissions

**Input**: spec.md (clarified 2026-12-15), plan.md, constitution v1.2.0
Order: setup -> domain/data -> auth/permissions -> i18n/PWA/notifications/
uploads -> tests/verify. Each task is small and testable.

## Gate (before any code)
- [x] T000 `/speckit.analyze` spec/plan/tasks consistency — run 2026-12-15,
  findings fixed (acceptance criteria completed, permission catalog and
  page tree written to permissions.md, constraints added to plan).
  Re-run if spec/plan/tasks change before implement.
- [x] T000b Re-analyze after Phases 9/10 + tenant logo (2026-12-15):
  permissions.md extended to all 10 phases (tenant/platform, marketplace,
  expenses/treasury/zakat/bad-debts, logo under `tenant_profile.manage`)
  and page tree extended; T028 added for logo. No code written.

## Setup

- [ ] T001 Create solution `ShopPos` (.NET 11.0.1): Domain, Application,
  Infrastructure, Api, UnitTests, IntegrationTests; `global.json` pins SDK.
- [ ] T002 Add packages: MediatR, FluentValidation, EF Core 11.0.1 +
  Npgsql + EFCore.NamingConventions, JWT bearer, WebPush, xUnit,
  Testcontainers (PostgreSQL).
- [ ] T003 Angular workspace `shop-pos-web` (latest stable), standalone
  components, lazy routes, `@angular/pwa`, responsive shell layout,
  **Reactive Forms only** (typed forms; shared form components for
  inputs/selects/date/money with bilingual validation messages).

## Data & Domain

- [ ] T004 Domain entities: Branch, AppUser, Role, Permission, Page,
  RefreshToken, AuditLog, Notification, PushSubscription,
  NotificationPreference, UploadedFile, Setting.
- [ ] T005 EF Core configurations + DbContext with snake_case naming
  convention; initial migration; verify every table/column is lowercase
  snake_case.
- [ ] T006 Seed: one branch, roles (Admin/Manager/Cashier/Storekeeper),
  permission catalog + default role grants + page tree exactly as in
  permissions.md (later-phase pages inactive), default settings,
  admin user from environment password.

## Auth & Permissions (CQRS/MediatR)

- [ ] T007 MediatR pipeline behaviors: validation, authorization (named
  permission), audit, logging, transaction.
- [ ] T008 Login command: JWT access token (permission claims) + rotated
  hashed refresh token; lockout 5/15min; deactivated user denied.
- [ ] T009 Refresh/logout commands: rotation, revocation, reuse detection.
- [ ] T010 Users CRUD commands/queries (create, edit, deactivate, assign
  roles, set language) gated by `users.*` permissions.
- [ ] T011 Roles/permissions commands/queries (create role, grant/revoke
  permission, set limit value) gated by `roles.*`/`permissions.assign`,
  audit-logged.
- [ ] T012 Pages/menu: manage page tree (`pages.manage`); menu query returns
  only pages the current user may open, titles in user language.
- [ ] T013 Audit log query (`audit.view`) with filters and pagination.

## Bilingual, Responsive PWA, Notifications, Uploads

- [ ] T014 i18n: ar (default, RTL) / en (LTR) translation files, runtime
  language switch, per-user preference, localized API errors/validation
  (`Accept-Language`), locale date/number/EGP formatting.
- [ ] T015 Responsive shell: sidebar/bottom-nav by breakpoint, login,
  users/roles/pages screens, notification center; works mobile/tablet/
  desktop.
- [ ] T016 PWA: manifest (ar/en names, icons), service worker (shell +
  asset cache, safe read-only API cache), install prompt, update prompt.
- [ ] T017 Web Push: VAPID keys from environment, subscribe/unsubscribe API,
  `push_subscription` storage, send service, dead-endpoint cleanup,
  per-user notification preferences, test notification.
- [ ] T018 Uploads: `IFileStorage`, `LocalFileStorage`, `TeraBoxFileStorage`
  (Open Platform OAuth + precreate/shard/create, credentials from
  environment), queued upload worker with retry, `uploaded_file` status
  API, provider switch by configuration.

## Tests & Verify

- [ ] T019 Unit tests: login/lockout, permission check, refresh rotation,
  menu filtering, language default ar.
- [ ] T020 Integration tests (Testcontainers PostgreSQL): 403 without
  permission even with known URL, snake_case naming audit over
  information_schema, seed completeness, upload queue with local provider,
  push subscription CRUD.
- [ ] T021 Manual verification checklist: install PWA on Android + iOS,
  push received on mobile + web, RTL/LTR switch, responsive breakpoints,
  TeraBox upload once credentials are granted.
- [ ] T022 `/speckit.converge`: verify implemented code against spec.md
  acceptance criteria and permissions.md; record any waiver explicitly.

## Multi-Tenancy (added 2026-12-15)

- [ ] T023 `tenant` + `store_type` entities/tables (snake_case), seed global
  store types, tenant_id on all tenant-owned tables, global query filters,
  tenant resolution from JWT claim.
- [ ] T024 Platform super-admin: tenants CRUD, approve/reject proposed store
  types, global lists; separate from tenant roles/permissions.
- [ ] T025 Tenant onboarding: register shop, choose/propose store type, seed
  tenant roles/permissions/pages/settings/branch, admin user creation.
- [ ] T026 Tenant profile + sharing settings screen/API (name, address,
  description, mobile, WhatsApp, geolocation, share/publish switches).
- [ ] T027 Tenant isolation integration tests (cross-tenant IDOR, list
  scoping, platform boundaries) — Phase 1 acceptance gate.
- [ ] T028 Tenant logo: upload/replace/remove from tenant profile
  (`tenant_profile.manage`, audit-logged), PNG/JPG/WebP default max 2 MB,
  square crop, 64/256 px thumbnails via T018 file storage,
  `tenant.logo_file_id`, initials-avatar fallback, logo in app header;
  public serving only when profile/items are published (Phase 9).
