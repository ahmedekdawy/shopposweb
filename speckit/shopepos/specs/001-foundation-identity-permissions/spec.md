# Feature Specification: Foundation - Users, Roles, Pages, Permissions

**Feature Branch**: `001-foundation-identity-permissions`  
**Created**: 2026-12-14  
**Status**: Clarified 2026-12-20. Review the synchronized requirements and design before implementation.

## Goal

Provide secure login and data-driven authorization that every later module uses: users, roles, pages (menu/screens), and named permissions, with audit logging.

## Clarifications

### Session 2026-12-20

- Q: When should disabling a user or removing a permission affect active sessions? → A: Immediately, starting with the next API request.
- Q: Can a user have multiple roles within the same shop? → A: Yes. The user receives the union of permissions granted by all assigned roles in that shop.
- Q: Which data scope and discount limit apply when roles differ? → A: For each permission, use the broadest scope and highest applicable discount limit granted by assigned roles in that shop.
- Q: Should the system prevent a shop from losing its last active Admin? → A: Yes. Block deactivation, deletion or Admin role removal unless another active Admin remains in the same shop.
- Q: What happens when an Admin resets a password? → A: Revoke all sessions, issue a temporary password and require a password change at the next login.

## User Stories

1. As an admin, I create and deactivate users and can assign each user multiple roles within my shop.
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

- [ ] Login with a permanent password issues short-lived JWT + rotated hashed refresh token; logout revokes refresh token.
- [ ] Every operation checks a named server permission. The [contract](contracts/api.md) distinguishes public entry, credential-bound actions, signed-in self-service and assignable grants. Deny unmapped operations. Missing or invalid authentication returns 401, a missing grant returns 403 and foreign shop IDs return the same 404 as absent records.
- [ ] Seeded system roles (Admin, Manager, Cashier, Storekeeper) and a permission catalog covering all planned modules.
- [ ] Menu/pages API returns only pages the current user may open, in display order.
- [ ] Deactivated users cannot log in or refresh a session. Once deactivation is saved, the API rejects the next protected request from every existing session, even with an unexpired access token.
- [ ] A user assigned Cashier and Storekeeper in one shop can use permissions from both roles without switching roles. Removing one role preserves permissions granted by the other.
- [ ] Role and permission changes require no redeployment. Once no assigned role in the shop grants a previously held permission, the next request requiring it returns 403 in every session, even with an unexpired access token.
- [ ] The API rejects deactivating or deleting a user or removing their Admin role if the change would leave the shop without an active Admin. If two concurrent requests would remove the last two active Admins, at most one succeeds. An Admin in another shop does not count.
- [ ] Audit log records who did what, when, with old/new values for sensitive changes.
- [ ] Passwords require at least eight characters. Five failed attempts lock the account for 15 minutes.
- [ ] An Admin reset issues a temporary password and immediately revokes all sessions for that user on every device. The old password, existing access tokens and refresh tokens no longer work.
- [ ] At the next login, the temporary password allows only a password change. The API denies business access until the user sets a new password. After the change, the temporary password no longer works.
- [ ] For each permission, apply the broadest data scope and highest applicable discount limit across roles granting it in the same shop. Cashier alone sees only their own sales and shift. Manager or Admin sees all sales and shifts in that shop, even when also assigned Cashier.
- [ ] Given Cashier and Manager discount limits of 5% and 20% respectively, a user with both roles can discount up to 20% without further approval. Removing Manager leaves only the Cashier scope and a 5% limit on the next request.
- [ ] Seed sensitive `sales.discount.approve` separately from `sales.discount`. Apply the catalog’s limits per shop. Phase 001 verifies the authorization decision and audit fields with fixtures. [Phase 006](../006-pos-sales/spec.md) owns sale execution and approval capture.
- [ ] The permission catalog and page tree are seeded exactly as listed in
      [permissions.md](permissions.md); later-phase pages are seeded inactive.
- [ ] Arabic is the default language (RTL), English switches to LTR at
      runtime; the preference is stored per user; API validation/error
      messages follow `Accept-Language`. Every signed-in user can change their own language without a role grant. Editing another account requires `users.manage`.
- [ ] Every PostgreSQL table/column/index/constraint name is lowercase
      snake_case, enforced by an automated test.
- [ ] The Angular app is responsive and installable as a PWA (service
      worker caches the shell and safe read-only data only).
- [ ] Web Push subscription per user/device plus an in-app notification
      center, with per-user preferences; a test notification can be sent.
- [ ] Uploads go through `IFileStorage` (TeraBox provider or configured
      fallback), are queued with retry, and track status in PostgreSQL;
      no TeraBox password or browser cookie is stored anywhere.

### Approved defaults

Approved on 2026-12-20 for Phase 001. The following criteria apply alongside the five decisions in [Clarifications](#clarifications).

- [ ] Access tokens expire after 15 minutes or at session expiry, whichever comes first. A session ends seven days after sign-in. Each refresh rotates the credential without extending that deadline. Reuse revokes the family. Deactivation and reset still revoke immediately.
- [ ] Temporary passwords expire 24 hours after reset. Change challenges expire after 10 minutes or at temporary password expiry, whichever comes first. At expiry deny use. A valid temporary password can obtain a fresh challenge. Otherwise another Admin reset is required.
- [ ] Use the [catalog defaults](permissions.md#discount-approval) for shop discount limits and approval authority.
- [ ] Applicants check the decision with their credentials and sign in after approval. No external messaging is required.
- [ ] For transient file errors, retry after 1, 5 and 15 minutes from each preceding failure. Stop after four total attempts or immediately on permanent failure. Surface a safe failure reason and allow a new submission. Keep the original provider per job.
- [ ] Keep the current logo if processing fails. Retain replaced or removed logos privately for 30 days. Daily cleanup deletes only expired, unreferenced objects and thumbnails, retaining audit history. Retry delays and retention are platform settings.

## Out of Scope

- SaaS billing.
- Social login, SSO, LDAP.
- Two-factor authentication (candidate for Phase 8).

## Definition of Done

- Spec, plan, and tasks are consistent (`/speckit.analyze` clean or waivers recorded).
- Acceptance criteria verified by automated tests or recorded manual checks.
- Permissions for every new page/action are seeded and enforced server-side.
- No secrets in code/config; audit logging covers sensitive actions in this phase.

## Clarifications Resolved (2026-12-15, Ahmed)

- Each shop is a separate tenant in v1; `branch` table seeded with one branch per tenant, `branch_id` on
  stock/sales/shifts; users are not branch-restricted in v1.
- The decisions on PostgreSQL naming, credentials, data scope, role grants, localization, offline use and storage are consolidated in [Acceptance Criteria](#acceptance-criteria) and the [catalog](permissions.md).
- Web Push requires HTTPS and Home Screen installation on iOS. Use official TeraBox credentials from the environment or Key Vault.
- Stack: latest stable .NET (11.0.1) + EF Core (11.0.1), Clean Architecture,
  CQRS with MediatR (commands/queries + pipeline behaviors for validation,
  authorization, audit, logging).

## Multi-Tenancy Amendment (2026-12-15, Ahmed)

- Multi-tenant from Phase 1 (each branch remains
  inside a tenant): `tenant` table, `tenant_id` on every tenant-owned
  table, EF Core global query filters, tenant resolved from the signed-in
  user (JWT claim) — never from client-supplied ids alone.
- Platform super-admin role: manage tenants, approve proposed store types,
  manage global lists; platform users are separate from tenant users.
- [ ] Self-service registration creates a pending shop and applicant. Pending and rejected shops have no business or public access. Only the applicant can check the decision with their credentials. A store type proposal can remain pending independently.
- [ ] Platform approval atomically activates the applicant as first Admin and seeds the branch, roles, grants, pages and settings. Repeating approval creates no duplicates. A failure leaves no partial setup. A rejection requires a reason. Audit both decisions.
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
- [ ] Any signed-in user can read bilingual help and contact support by the configured WhatsApp, phone or email links. Provide an Arabic-first onboarding tour and keyboard shortcuts for help and navigation.
- [ ] A user with `support.create` can open a ticket with a subject, description and optional stored attachment from their own shop. Reject foreign attachments. Lists, details and files must never reveal another shop’s tickets.
- [ ] Only platform staff with `support.manage` may reply or close. A reply marks an open ticket answered and creates a notification for the creator in the same transaction, honoring channel preferences. A failure rolls back both. Closing an open or answered ticket makes it read-only.
- [ ] Record protected-read p95 and query counts with the fixture size and device context in T103. The product owner will set numerical budgets after this baseline, before Phase 008 hardening. POS interaction counts and dashboard latency belong to Phases 006 and 007 respectively.
