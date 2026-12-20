# Feature Specification: Foundation - Users, Roles, Pages, Permissions

**Feature Branch**: `001-foundation-identity-permissions`  
**Created**: 2026-12-14  
**Status**: Clarified 2026-12-15 - plan and tasks drafted, ready for analyze/implement

## Goal

Provide secure login and data-driven authorization that every later module uses: users, roles, pages (menu/screens), and named permissions, with audit logging.

## User Stories

1. As an admin, I create/deactivate users and assign them roles.
2. As an admin, I create roles and grant/revoke named permissions per role.
3. As an admin, I manage the page/menu tree and which permission each page requires.
4. As a user, I log in, see only the pages my permissions allow, and I am denied by the API when I call an operation I am not permitted to do.
5. As an admin, I review an audit log of sensitive actions.
6. As a user, I use the app in Arabic (default, RTL) or English (LTR) on
   mobile, tablet, or desktop, installed as a PWA.
7. As a user, I receive in-app notifications and Web Push alerts according
   to my preferences.
8. As an admin, uploads (photos, attachments) are stored through the
   configured file-storage provider without blocking the user.

## Acceptance Criteria

- [ ] Login issues short-lived JWT + rotated hashed refresh token; logout revokes refresh token.
- [ ] Every API endpoint declares a required permission; a user without it receives 403 even if they know the URL.
- [ ] Seeded system roles (Admin, Manager, Cashier, Storekeeper) and a permission catalog covering all planned modules.
- [ ] Menu/pages API returns only pages the current user may open, in display order.
- [ ] Deactivated users cannot log in; role/permission changes take effect without redeploying.
- [ ] Audit log records who did what, when, with old/new values for sensitive changes.
- [ ] Login lockout: 5 failed attempts lock the account for 15 minutes;
      an admin can reset a password.
- [ ] Data scope: a cashier sees only own sales/shift; manager/admin see all.
- [ ] The permission catalog and page tree are seeded exactly as listed in
      [permissions.md](permissions.md); later-phase pages are seeded inactive.
- [ ] Arabic is the default language (RTL), English switches to LTR at
      runtime; the preference is stored per user; API validation/error
      messages follow `Accept-Language`.
- [ ] Every PostgreSQL table/column/index/constraint name is lowercase
      snake_case, enforced by an automated test.
- [ ] The Angular app is responsive and installable as a PWA (service
      worker caches the shell and safe read-only data only).
- [ ] Web Push subscription per user/device plus an in-app notification
      center, with per-user preferences; a test notification can be sent.
- [ ] Uploads go through `IFileStorage` (TeraBox provider or configured
      fallback), are queued with retry, and track status in PostgreSQL;
      no TeraBox password or browser cookie is stored anywhere.

## Out of Scope

- Multi-tenancy / SaaS billing.
- Social login, SSO, LDAP.
- Two-factor authentication (candidate for Phase 8).

## Clarification Questions (all resolved 2026-12-15 — see below)

1. Single shop or multiple branches? If branches, is a user restricted to one branch?
2. SQL Server or PostgreSQL?
3. Password policy and lockout rules?
4. Should permissions also limit data (e.g. cashier sees only own sales), or only actions/pages?

## Definition of Done

- Spec, plan, and tasks are consistent (`/speckit.analyze` clean or waivers recorded).
- Acceptance criteria verified by automated tests or recorded manual checks.
- Permissions for every new page/action are seeded and enforced server-side.
- No secrets in code/config; audit logging covers sensitive actions in this phase.

## Clarifications Resolved (2026-12-15, Ahmed)

- Single shop in v1; `branch` table seeded with one branch, `branch_id` on
  stock/sales/shifts; users are not branch-restricted in v1.
- PostgreSQL; every table/column/index/constraint name is lowercase
  snake_case, enforced by EF Core naming convention + an integration test
  that fails on any non-snake_case name.
- Passwords: min 8 chars, lock 15 minutes after 5 failed attempts, admin reset.
- Permissions gate actions/pages plus narrow data scope: Cashier sees only
  own sales/shift; Manager/Admin see all.
- Seeded roles Admin/Manager/Cashier/Storekeeper and the full `module.action`
  permission catalog, including new permissions: `customers.manage`,
  `customers.statement`, `installments.view`, `installments.collect`,
  `suppliers.statement`, `alerts.view`, `notifications.manage`,
  `uploads.manage`, `settings.language`.
- Bilingual Arabic/English, Arabic default: login, menus, pages, validation
  and error messages localized; RTL/LTR switches with language; per-user
  language preference stored on the user.
- Responsive PWA foundation: installable app shell, service worker, Web Push
  subscription per user/device (VAPID), notification preferences, in-app
  notification center. Push requires HTTPS; on iOS the PWA must be installed
  to the home screen first.
- Uploads foundation: `IFileStorage` abstraction with TeraBox provider
  (official Open Platform credentials from environment/Key Vault), queued
  uploads with retry, upload metadata/status in PostgreSQL, fallback
  provider by configuration. No TeraBox password/cookie is ever stored.
- Stack: latest stable .NET (11.0.1) + EF Core (11.0.1), Clean Architecture,
  CQRS with MediatR (commands/queries + pipeline behaviors for validation,
  authorization, audit, logging).

## Multi-Tenancy Amendment (2026-12-15, Ahmed)

- Multi-tenant from Phase 1 (supersedes "single shop in v1"; branch remains
  inside a tenant): `tenant` table, `tenant_id` on every tenant-owned
  table, EF Core global query filters, tenant resolved from the signed-in
  user (JWT claim) — never from client-supplied ids alone.
- Platform super-admin role: manage tenants, approve proposed store types,
  manage global lists; platform users are separate from tenant users.
- Tenant onboarding: register shop, choose store type from the global list
  or propose a new store-type category (pending platform approval), set
  public profile (name, address, description, mobile, WhatsApp,
  geolocation) and sharing opt-ins; seeded roles/permissions per tenant.
- New permissions: `tenants.manage` (platform), `store_types.manage`
  (platform), `store_types.propose`, `tenant_profile.manage`,
  `sharing.manage`, `templates.manage`.
- Tenant isolation tests are a Phase 1 acceptance gate: cross-tenant read/
  write attempts return 403/404 and leak nothing.

## Tenant Logo Amendment (2026-12-15, Ahmed)

- Each tenant can upload its own logo from tenant profile settings
  (`tenant_profile.manage`), stored through the TeraBox-backed file storage
  with metadata in `uploaded_file`; `tenant.logo_file_id` points to it.
- Accepted: PNG/JPG/WebP (SVG only if sanitized server-side), max size and
  dimensions tenant/platform setting (default 2 MB), square crop in UI,
  generated thumbnails (e.g. 64/256 px) for lists/cards/receipts.
- Logo appears in: tenant app header, landing-page item cards next to the
  tenant name, tenant public profile, item details, and printed receipts/
  invoices/reports. No logo => generated initials avatar with tenant color.
- Replacing/removing the logo is audit-logged; old file is marked replaced
  (not hard-deleted until retention cleanup); public pages serve the logo
  only when the tenant profile/items are published.

## Support Amendment (2026-12-15, from حاسبني PRO ad)

- In-app help/support: help pages (bilingual), contact support action
  (WhatsApp/phone/email from platform settings), and support tickets per
  tenant (subject, description, attachment, status, platform replies),
  with notifications on reply; tenant Admin/Manager create and follow their
  own tenant's tickets (`support.create`), platform admin manages all
  tickets (`support.manage`, platform super-admin only). A tenant never
  sees another tenant's tickets.
- Ease/speed is an acceptance theme: POS sale in minimal taps/scans,
  dashboard loads fast, keyboard shortcuts, Arabic-first onboarding tour.
