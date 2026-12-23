# Tasks — Foundation, identity and permissions

**Input** — [Spec](spec.md), [plan](plan.md), [research](research.md), [model](data-model.md), [contracts](contracts/api.md), [catalog](permissions.md), [quickstart](quickstart.md) and [constitution](../../.specify/memory/constitution.md). Revised 2026-12-20.

## Reading the list

Paths start at the Shop POS project root. US numbers follow the eight numbered stories. Priorities are inferred from the delivery sequence because the spec assigns none. US4 comes first so every administration flow can use authenticated requests. Onboarding belongs to US1, profile settings to US6 and attachment-based support to US8.

Each contiguous group marked [P] can start together once preceding prerequisites are complete. Otherwise follow task order within the phase. Write the specified tests first, establish the expected failure and rerun them after implementation. Use the contract for DTOs, status codes, policies and errors. Each feature includes its registration, lazy routes, translations and validators. Generate migration files alongside the named configuration or snapshot. Apply the model's common identifier, timestamp and tenant ownership rules to every mapping.

**Review history** — The 2026-12-15 analysis (legacy T000) completed the acceptance criteria, catalog and constraints. T000b extended coverage to phases 9–10 and logos. Both are historical reviews. The revised inputs require fresh analysis. The [foundation checklist](checklists/foundation.md) remains reviewer-owned.

## Phase 1 — Setup

**Goal** — Prepare the solution and review the revised scope before scaffolding.

**Checkpoint** — Analysis findings have a recorded resolution and both application builds start from a clean checkout.

- [X] T001 Run `$speckit-analyze` and record findings, fixes or approved waivers in `specs/001-foundation-identity-permissions/analysis.md` before code. Reconcile personal language access, live grants and approval timing. Respect the reviewer-owned checklist gate.
- [X] T002 Pin the compatible .NET 11 SDK in `global.json` and the local EF tool version in `.config/dotnet-tools.json`.
- [X] T003 Create the four planned backend projects and both xUnit projects with domain-inward references in `ShopPos.slnx`.
- [X] T004 [P] Pin and reference MediatR, FluentValidation, EF Core, Npgsql, naming conventions, JWT bearer, Web Push, Testcontainers and test tooling per plan.md in `Directory.Packages.props`.
- [X] T005 [P] Scaffold the standalone Angular workspace with compatible Node tooling, typed reactive forms, ngx-translate, PWA support and a committed package lock in `src/shop-pos-web/angular.json`.
- [X] T006 [P] Exclude local secrets, private staging, signing keys and generated build outputs in `.gitignore`.
- [X] T007 Document environment and vault settings, restore commands and local HTTPS proxy setup aligned with quickstart.md in `README.md`.

## Phase 2 — Foundation

**Goal** — Establish shared identity, tenancy and authorization boundaries before any story.

**Checkpoint** — Two seeded shops remain isolated and platform grants cannot cross into shop roles. The initial migration and seed tests pass.

- [X] T008 Build isolated Testcontainers databases, clock control, two shop fixtures and separate platform identities in `tests/ShopPos.IntegrationTests/Infrastructure/PostgresFixture.cs`.
- [X] T009 [P] Specify migration, snake_case table, column, index and constraint checks and exact catalog seeds across ten phases in `tests/ShopPos.IntegrationTests/Infrastructure/SchemaTests.cs`.
- [X] T010 [P] Cover foreign lists, direct IDs, detached writes, tenant-inclusive references and platform separation in `tests/ShopPos.IntegrationTests/Infrastructure/IsolationTests.cs`.
- [X] T011 [P] Cover missing permissions, overlaps, broadest scope, capped and uncapped grants and the Cashier/Manager example, separate above-limit approval, self-approval denial and audit fields in `tests/ShopPos.UnitTests/Identity/EffectiveGrantTests.cs`.
- [X] T012 Define shop, branch, profiles, configuration and store type lifecycle with value validation in `src/ShopPos.Domain/Tenancy/Tenant.cs`. See [data-model.md](data-model.md) for `tenant.id`, `tenant.slug`, `tenant.status`, `tenant.store_type_id`, `tenant.name_ar`, `tenant.name_en`, `tenant.description_ar`, `tenant.description_en`, `tenant.address`, `tenant.mobile`, `tenant.whatsapp_number`, `tenant.latitude`, `tenant.longitude`, `tenant.publish_profile`, `tenant.share_items_to_landing`, `tenant.published_fields`, `tenant.logo_file_id`, `tenant.rejection_reason`, `branch.id`, `branch.name_ar`, `branch.name_en`, `branch.is_active`, `setting.key`, `setting.value`, `platform_setting.key`, `platform_setting.value`, `store_type.id`, `store_type.name_ar`, `store_type.name_en`, `store_type.proposed_by_tenant_id`, `store_type.status`. See [data-model.md](data-model.md) for `tenant.applicant_user_id`.
- [X] T013 Define shop and platform principals, normalized identifiers and account state in `src/ShopPos.Domain/Identity/AppUser.cs`. See [data-model.md](data-model.md) for `app_user.id`, `app_user.tenant_id`, `app_user.user_name`, `app_user.email`, `app_user.phone`, `app_user.full_name`, `app_user.language`, `app_user.password_hash`, `app_user.credential_version`, `app_user.must_change_password`, `app_user.is_active`, `app_user.failed_login_count`, `app_user.locked_until`, `app_user.created_at`, `app_user.updated_at`. See [data-model.md](data-model.md) for `app_user.temporary_password_expires_at`.
- [X] T014 Define role memberships, grant audiences and protected system roles in `src/ShopPos.Domain/Identity/Role.cs`. See [data-model.md](data-model.md) for `permission.id`, `permission.code`, `permission.module`, `permission.audience`, `permission.name_ar`, `permission.name_en`, `permission.is_sensitive`, `role.id`, `role.system_key`, `role.name_ar`, `role.name_en`, `role.is_system`, `user_role.user_id`, `user_role.role_id`, `role_permission.role_id`, `role_permission.permission_id`, `role_permission.scope`, `role_permission.limit_value`, `platform_grant.user_id`, `platform_grant.permission_id`.
- [X] T015 Define bilingual route hierarchy and activation rules in `src/ShopPos.Domain/Navigation/Page.cs`. See [data-model.md](data-model.md) for `page.id`, `page.parent_id`, `page.route`, `page.title_ar`, `page.title_en`, `page.icon`, `page.sort_order`, `page.required_permission_id`, `page.is_active`.
- [X] T016 Define immutable audit records and actor references in `src/ShopPos.Domain/Audit/AuditEntry.cs`. See [data-model.md](data-model.md) for `audit_log.id`, `audit_log.actor_id`, `audit_log.action`, `audit_log.entity`, `audit_log.entity_id`, `audit_log.old_values`, `audit_log.new_values`, `audit_log.created_at`, `audit_log.trace_id`.
- [X] T017 Aggregate current permissions independently by shop and code using the scope and discount rules. Evaluate sales.discount.approve independently and capture actor, approver, time and old/new values for the audit event in `src/ShopPos.Application/Identity/EffectiveGrants.cs`. See [data-model.md](data-model.md) for `role_permission.scope`, `role_permission.limit_value`.
- [X] T018 Define current user, tenant, clock, persistence and authorization interfaces with separate platform and anonymous contexts in `src/ShopPos.Application/Common/RequestContext.cs`.
- [X] T019 Map foundation entities and declared constraints with snake_case, UTC timestamps, tenant query filters, composite foreign keys and guarded writes including background work in `src/ShopPos.Infrastructure/Persistence/ShopPosDbContext.cs`.
- [X] T020 Generate and apply the initial PostgreSQL migration including unique keys, scoped relationships and exact numeric limits in `src/ShopPos.Infrastructure/Persistence/Migrations/ShopPosDbContextModelSnapshot.cs`.
- [X] T021 Implement idempotent approval seeds from permissions.md including sales.discount.approve and the initial role caps, inactive future pages, default settings, branch and applicant Admin. Bootstrap platform access from protected configuration in `src/ShopPos.Infrastructure/Persistence/ShopSeeder.cs`.
- [X] T022 Register MediatR validation, named authorization, transactions and redacted audit behaviors. Separate platform events and roll back failed changes in `src/ShopPos.Application/Common/RequestPipeline.cs`.
- [X] T023 Wire scoped services, API v1 dispatch, DTO pagination, localized ProblemDetails with trace IDs, OpenAPI, HTTPS, explicit origins and default-deny policies in `src/ShopPos.Api/Program.cs`.
- [X] T024 Prepare lazy feature route composition, shared typed fields, translation dictionaries and a private-data-safe HTTP client for later screens in `src/shop-pos-web/src/app/app.routes.ts`.

## Phase 3 — US4 · P1 · Login and authorized navigation

**Goal** — Sign in to an approved shop and see only currently authorized pages.

**Independent test** — Using seeded users, demonstrate lockout and expiry, immediate denial after a fixture grant change, filtered navigation, rotation, replay and logout on two devices.

### Tests

- [X] T025 [P] [US4] Cover both sign-in routes, restricted password change, refresh, logout, current identity and menu contracts including stale tokens and unavailable authority in `tests/ShopPos.IntegrationTests/Identity/SessionContractTests.cs`.
- [X] T026 [P] [US4] Cover password validation, failed-attempt counter boundaries, absolute session and refresh deadlines, temporary credential and challenge expiry, including the exact boundary in `tests/ShopPos.UnitTests/Identity/LoginTests.cs`.

### Implementation

- [X] T027 [US4] Define session, refresh family and single-use password challenge lifecycle in `src/ShopPos.Domain/Identity/AuthSession.cs`. See [data-model.md](data-model.md) for `auth_session.id`, `auth_session.user_id`, `auth_session.credential_version`, `auth_session.device_info`, `auth_session.created_at`, `auth_session.expires_at`, `auth_session.revoked_at`, `refresh_token.id`, `refresh_token.session_id`, `refresh_token.token_hash`, `refresh_token.expires_at`, `refresh_token.revoked_at`, `refresh_token.replaced_by_id`, `password_change_challenge.id`, `password_change_challenge.user_id`, `password_change_challenge.credential_version`, `password_change_challenge.token_hash`, `password_change_challenge.expires_at`, `password_change_challenge.used_at`.
- [X] T028 [US4] Map hashes, family ownership and platform isolation and generate the session migration in `src/ShopPos.Infrastructure/Persistence/SessionConfiguration.cs`.
- [X] T029 [US4] Implement framework password hashing, signed short-lived tokens, hashed challenge and refresh generation, key configuration and expiry checks in `src/ShopPos.Infrastructure/Identity/CredentialService.cs`.
- [X] T030 [US4] Implement login, mandatory password replacement, logout, credential deadlines, single-use challenges, rotation without extending session lifetime and replay revocation under account-before-session locking in `src/ShopPos.Application/Identity/SessionHandlers.cs`.
- [X] T031 [US4] Validate JWT and read current account, tenant, session and effective grants from primary storage on every protected request. Fail closed and distinguish invalid sessions from insufficient grants in `src/ShopPos.Infrastructure/Identity/LiveAuthorization.cs`.
- [X] T032 [US4] Project identity and effective grants and filter active pages, remove empty groups and order by sort order then route in `src/ShopPos.Application/Navigation/CurrentUserQueries.cs`.
- [X] T033 [US4] Expose tenant and platform sign-in, challenge completion, refresh and logout with protected cookies, CSRF checks and no-store responses in `src/ShopPos.Api/Controllers/AuthController.cs`.
- [X] T034 [US4] Expose current identity and menu DTOs with explicit self-service policies in `src/ShopPos.Api/Controllers/MeController.cs`.
- [X] T035 [US4] Handle in-memory access credentials, refresh, logout cleanup and menu refresh on denial in `src/shop-pos-web/src/app/auth/session.service.ts`.
- [X] T036 [US4] Build localized login and restricted password replacement forms with lazy routes and no business access before normal sign-in in `src/shop-pos-web/src/app/auth/login.component.ts`.
- [X] T037 [US4] Bind the shell to authorized pages and enforce signed-in route guards with localized denial messages in `src/shop-pos-web/src/app/navigation/menu.component.ts`.

## Phase 4 — US1 · P1 · Shop onboarding and user administration

**Goal** — Register and approve shops, manage users and protect the last active Admin.

**Independent test** — Register and approve one shop once, assign overlapping roles, reset an account across devices and race two Admin removals. Only one removal succeeds.

### Tests

- [X] T038 [P] [US1] Cover registration, applicant-only status, type proposals, approval, rejection, partial failure, duplicate decisions and platform access boundaries in `tests/ShopPos.IntegrationTests/Tenancy/OnboardingContractTests.cs`.
- [X] T039 [P] [US1] Cover user CRUD, multi-role replacement, foreign role rejection, immediate deactivation, reset during refresh and simultaneous last-Admin changes using separate connections in `tests/ShopPos.IntegrationTests/Identity/UserContractTests.cs`.
- [X] T040 [P] [US1] Cover active Admin counting across lockout, deactivation, retirement and other shops in `tests/ShopPos.UnitTests/Identity/AdminInvariantTests.cs`.

### Implementation

- [X] T041 [US1] Handle public approved-type listing, applicant validation, pending applications and credential-bound status checks, private proposals and separate platform review of shops and types in `src/ShopPos.Application/Tenancy/RegistrationHandlers.cs`.
- [X] T042 [US1] Atomically activate and seed approved shops once, preserving rejection reasons and audit history in `src/ShopPos.Infrastructure/Tenancy/ApprovalService.cs`. See [data-model.md](data-model.md) for `tenant.status`, `tenant.rejection_reason`, `store_type.status`.
- [X] T043 [US1] Serialize every Admin-affecting change on the tenant row, reauthorize, recount after mutation in a separate statement and roll back a zero-Admin outcome in `src/ShopPos.Infrastructure/Identity/AdminMutationGuard.cs`.
- [X] T044 [US1] Implement scoped queries including authorized role summaries in the user editor DTO, creation, edits, retirement, deactivation and distinct role replacement through the guard. Revoke sessions on deactivation in `src/ShopPos.Application/Identity/UserHandlers.cs`.
- [X] T045 [US1] Serialize resets with refresh, set the temporary expiry, replace the hash, invalidate all sessions and challenges and require a new password. Redact credentials from events in `src/ShopPos.Application/Identity/ResetPasswordHandler.cs`. See [data-model.md](data-model.md) for `app_user.credential_version`, `app_user.must_change_password`, `app_user.temporary_password_expires_at`.
- [X] T046 [US1] Expose registration and applicant status, type discovery and proposals, platform tenant decisions and store type management with explicit policies in `src/ShopPos.Api/Controllers/TenantsController.cs`.
- [X] T047 [US1] Expose user administration and one-time no-store temporary password responses under catalog grants in `src/ShopPos.Api/Controllers/UsersController.cs`.
- [X] T048 [US1] Create bilingual registration and proposal forms with credential-protected status, rejection reason and approved sign-in link in `src/shop-pos-web/src/app/tenancy/registration.component.ts`.
- [X] T049 [US1] Implement separate platform shop and store type review screens with reason capture in `src/shop-pos-web/src/app/platform/approvals.component.ts`.
- [X] T050 [US1] Add typed user management, role selection from authorized role summaries, one-time reset display and last-Admin conflict guidance in `src/shop-pos-web/src/app/users/users.component.ts`.

## Phase 5 — US2 · P1 · Roles and grants

**Goal** — Manage shop roles without weakening platform or Admin protections.

**Independent test** — With fixture memberships, combine 5% and 20% grants, then remove the broader grant. The next request uses own scope and 5% while shared permissions survive.

### Tests

- [X] T051 [P] [US2] Cover role and catalog reads, role creation and edits, grant replacement, forbidden platform grants and immediate changes across two sessions in `tests/ShopPos.IntegrationTests/Identity/RoleContractTests.cs`.
- [X] T052 [P] [US2] Cover missing caps, zero, upper boundary, invalid scopes and protected Admin grants in `tests/ShopPos.UnitTests/Identity/GrantValidationTests.cs`.

### Implementation

- [X] T053 [US2] Implement shop role queries, editing and atomic audited replacement of validated grants in `src/ShopPos.Application/Identity/RoleHandlers.cs`. See [data-model.md](data-model.md) for `role_permission.scope`, `role_permission.limit_value`, `role.is_system`.
- [X] T054 [US2] Expose roles, assignable permissions and grant routes with separate read, management and assignment policies in `src/ShopPos.Api/Controllers/RolesController.cs`.
- [X] T055 [US2] Build typed bilingual role and grant editor with scope and limit controls and refresh effective permissions after edits in `src/shop-pos-web/src/app/roles/roles.component.ts`.

## Phase 6 — US3 · P1 · Page administration

**Goal** — Maintain the bilingual menu and its access requirements.

**Independent test** — Using seeded grants, reject cycles and duplicate routes, then compare ordered authorized menus with inactive pages and empty groups excluded.

### Tests

- [X] T056 [P] [US3] Cover protected tree reads, atomic replacements, foreign parents and immediate visibility changes in `tests/ShopPos.IntegrationTests/Navigation/PageContractTests.cs`.
- [X] T057 [P] [US3] Cover cycles, ordering ties, personal pages and empty groups in `tests/ShopPos.UnitTests/Navigation/PageTreeTests.cs`.

### Implementation

- [X] T058 [US3] Validate and audit tenant page replacements and prevent premature activation of future features in `src/ShopPos.Application/Navigation/PageHandlers.cs`. See [data-model.md](data-model.md) for `page.parent_id`, `page.route`, `page.required_permission_id`, `page.is_active`.
- [X] T059 [US3] Expose page reads and replacement under pages.manage in `src/ShopPos.Api/Controllers/PagesController.cs`.
- [X] T060 [US3] Build typed bilingual tree editing with parent selection, access requirements, sorting and menu refresh in `src/shop-pos-web/src/app/pages/pages.component.ts`.

## Phase 7 — US5 · P1 · Audit review

**Goal** — Allow authorized review of sensitive changes within one shop.

**Independent test** — Using seeded audit events, filter by actor, action and time. Exclude other shops, platform events and all credential material.

### Tests

- [X] T061 [P] [US5] Cover audit pagination, filters, forbidden reads, transaction rollback and redaction of sensitive changes in `tests/ShopPos.IntegrationTests/Audit/AuditContractTests.cs`.
- [X] T062 [P] [US5] Cover old and new values, hashes, temporary passwords, keys, authentication tokens and device endpoints in `tests/ShopPos.UnitTests/Audit/RedactionTests.cs`.

### Implementation

- [X] T063 [US5] Implement scoped audit projection, filters and stable pagination in `src/ShopPos.Application/Audit/AuditQuery.cs`. See [data-model.md](data-model.md) for `audit_log.actor_id`, `audit_log.created_at`, `audit_log.trace_id`.
- [X] T064 [US5] Expose the audit query under audit.view in `src/ShopPos.Api/Controllers/AuditController.cs`.
- [X] T065 [US5] Build localized audit filters and before/after detail view with empty and denied states in `src/shop-pos-web/src/app/audit/audit.component.ts`.

## Phase 8 — US6 · P2 · Bilingual responsive PWA

**Goal** — Provide Arabic-first and English layouts, accessible installation, personal preferences and shop settings.

**Independent test** — Using one seeded user, switch direction without losing form state, sign in again, inspect localized validation and ensure offline mode exposes no private information.

### Tests

- [X] T066 [P] [US6] Cover personal language, protected settings, tenant profile and separate sharing consent including foreign shop rejection in `tests/ShopPos.IntegrationTests/Settings/SettingsContractTests.cs`.
- [X] T067 [P] [US6] Cover default Arabic, direction switching, saved language, keyboard access and private state cleanup in `src/shop-pos-web/src/app/shell/shell.component.spec.ts`.

### Implementation

- [X] T068 [US6] Separate personal language from shop settings, profile fields and sharing opt-ins. Validate coordinates and prohibit public reads in this phase in `src/ShopPos.Application/Settings/PreferenceHandlers.cs`. See [data-model.md](data-model.md) for `app_user.language`, `tenant.latitude`, `tenant.longitude`, `tenant.publish_profile`, `tenant.published_fields`, `tenant.share_items_to_landing`.
- [X] T069 [US6] Expose personal language, settings, profile and sharing DTOs under their distinct policies in `src/ShopPos.Api/Controllers/SettingsController.cs`.
- [X] T070 [US6] Persist locale, synchronize lang, dir and Accept-Language and format dates, numbers and EGP with runtime dictionaries in `src/shop-pos-web/src/app/i18n/language.service.ts`.
- [X] T071 [US6] Complete responsive layouts, keyboard shortcuts, Arabic-first tour and accessible error handling across existing routes in `src/shop-pos-web/src/app/shell/shell.component.ts`.
- [X] T072 [US6] Add typed settings, profile, coordinates and independent sharing controls with opt-in defaults in `src/shop-pos-web/src/app/settings/settings.component.ts`.
- [X] T073 [US6] Allowlist shell and safe public assets, exclude authenticated content and configure localized manifest and icons in src/shop-pos-web/public/manifest.webmanifest in `src/shop-pos-web/ngsw-config.json`.
- [X] T074 [US6] Connect service worker installation, update prompts, offline notices and protected-write restrictions in `src/shop-pos-web/src/app/shell/install.service.ts`.

## Phase 9 — US7 · P2 · Inbox and push

**Goal** — Deliver localized notifications according to personal preferences on shared devices.

**Independent test** — Send a permitted test notification. With push denied the enabled inbox remains available. After sign-out the previous user receives no device delivery.

### Tests

- [X] T075 [P] [US7] Cover own inbox and preferences, device registration and removal, test authorization, endpoint takeover and shop boundaries in `tests/ShopPos.IntegrationTests/Notifications/NotificationContractTests.cs`.
- [X] T076 [P] [US7] Cover channel preferences, localization, retry timing and expired subscriptions in `tests/ShopPos.UnitTests/Notifications/DeliveryTests.cs`.

### Implementation

- [X] T077 [US7] Define inbox, preferences, device ownership and independent push work in `src/ShopPos.Domain/Notifications/Notification.cs`. See [data-model.md](data-model.md) for `notification.id`, `notification.user_id`, `notification.type`, `notification.title_ar`, `notification.title_en`, `notification.body_ar`, `notification.body_en`, `notification.link`, `notification.is_read`, `notification.created_at`, `notification_preference.user_id`, `notification_preference.type`, `notification_preference.in_app`, `notification_preference.push`, `push_subscription.id`, `push_subscription.user_id`, `push_subscription.endpoint`, `push_subscription.p256dh`, `push_subscription.auth`, `push_subscription.device_info`, `push_subscription.created_at`, `push_subscription.last_seen_at`, `push_delivery.id`, `push_delivery.notification_id`, `push_delivery.subscription_id`, `push_delivery.attempts`, `push_delivery.next_attempt_at`, `push_delivery.status`.
- [X] T078 [US7] Map preference and endpoint uniqueness, scoped ownership and delivery records and generate migration in `src/ShopPos.Infrastructure/Persistence/NotificationConfiguration.cs`.
- [X] T079 [US7] Implement transactional inbox and delivery creation, read state, preference updates and authorized test sends via INotificationSender in `src/ShopPos.Application/Notifications/NotificationHandlers.cs`.
- [X] T080 [US7] Implement tenant-bound delivery, VAPID from protected configuration, bounded retries and expired endpoint cleanup in `src/ShopPos.Infrastructure/Notifications/PushWorker.cs`.
- [X] T081 [US7] Expose inbox, preferences, subscription and test routes with verified device ownership and logout detachment in `src/ShopPos.Api/Controllers/NotificationsController.cs`.
- [X] T082 [US7] Build localized inbox and preferences, user-initiated subscription, endpoint reconciliation and device cleanup on logout in `src/shop-pos-web/src/app/notifications/inbox.component.ts`.

## Phase 10 — US8 · P2 · Files, shop logos and support attachments

**Goal** — Queue private files, replace logos safely and support ticket attachments and replies.

**Independent test** — Using local storage and fixture devices, recover one interrupted job, replace a logo, attach a file and receive a support reply. A second shop cannot access the ticket or files.

### Tests

- [X] T083 [P] [US8] Cover general and logo intake, status, content, replacement, removal, size and content rejection and cross-shop isolation in `tests/ShopPos.IntegrationTests/Files/FileContractTests.cs`.
- [X] T084 [P] [US8] Cover help, contact settings, ticket ownership, attachments, platform-only reply and closure, refusal of closed-ticket replies and atomic notification rollback in `tests/ShopPos.IntegrationTests/Support/TicketContractTests.cs`.
- [X] T085 [P] [US8] Cover transient and permanent failures, retry schedule, retention boundaries, preservation of referenced objects, lease recovery, thumbnail dimensions and failed replacement retention in `tests/ShopPos.UnitTests/Files/UploadPolicyTests.cs`.

### Implementation

- [X] T086 [US8] Define private metadata, provider selection, job lifecycle, replacement and credential versioning in `src/ShopPos.Domain/Files/UploadedFile.cs`. See [data-model.md](data-model.md) for `uploaded_file.id`, `uploaded_file.provider`, `uploaded_file.staging_key`, `uploaded_file.remote_path`, `uploaded_file.remote_id`, `uploaded_file.checksum`, `uploaded_file.original_name`, `uploaded_file.content_type`, `uploaded_file.size_bytes`, `uploaded_file.status`, `uploaded_file.entity_type`, `uploaded_file.entity_id`, `uploaded_file.uploaded_by`, `uploaded_file.created_at`, `uploaded_file.attempts`, `uploaded_file.next_attempt_at`, `uploaded_file.lease_until`, `uploaded_file.error`, `uploaded_file.replaced_at`, `storage_credential.provider`, `storage_credential.encrypted_tokens`, `storage_credential.expires_at`, `storage_credential.version`.
- [X] T087 [US8] Define ticket, attachment ownership and reply transitions in `src/ShopPos.Domain/Support/Ticket.cs`. See [data-model.md](data-model.md) for `support_ticket.id`, `support_ticket.created_by`, `support_ticket.subject`, `support_ticket.description`, `support_ticket.attachment_id`, `support_ticket.status`, `support_ticket.created_at`, `support_reply.id`, `support_reply.ticket_id`, `support_reply.platform_actor_id`, `support_reply.body`, `support_reply.created_at`.
- [X] T088 [US8] Map scoped file links, logo, ticket and reply relationships and protected provider credentials and generate migration in `src/ShopPos.Infrastructure/Persistence/DeliveryConfiguration.cs`. See [data-model.md](data-model.md) for `tenant.logo_file_id`.
- [X] T089 [US8] Define provider and staging contracts with stable object keys and idempotent retry outcomes in `src/ShopPos.Application/Files/IFileStorage.cs`.
- [X] T090 [P] [US8] Implement private local staging and storage scoped by shop and file in `src/ShopPos.Infrastructure/Files/LocalFileStorage.cs`.
- [ ] T091 [P] [US8] Implement official authorized transfer and serialized OAuth renewal with encrypted token replacement and provider doubles pending approval in `src/ShopPos.Infrastructure/Files/TeraBoxFileStorage.cs`.
- [X] T092 [US8] Claim jobs per tenant, reclaim expired leases, retain provider choice and apply configured backoff and terminal failure rules with safe error codes in `src/ShopPos.Infrastructure/Files/UploadWorker.cs`.
- [X] T093 [US8] Validate content, configured limits and purpose, stage and enqueue intake, enforce owner-scoped status and content reads in `src/ShopPos.Application/Files/FileHandlers.cs`.
- [X] T094 [US8] Process square crop and thumbnails, switch only on success and audit replacement or removal with a daily cleanup job for expired unreferenced originals and thumbnails in `src/ShopPos.Application/Files/LogoHandlers.cs`.
- [X] T095 [US8] Implement localized help and contacts, shop tickets and attachment access, platform replies with atomic notifications and read-only closed tickets in `src/ShopPos.Application/Support/TicketHandlers.cs`.
- [X] T096 [US8] Expose upload, status, content, logo and support attachment operations with purpose-specific permissions in `src/ShopPos.Api/Controllers/FilesController.cs`.
- [X] T097 [US8] Expose help, tenant tickets and dedicated platform ticket and attachment routes in `src/ShopPos.Api/Controllers/SupportController.cs`.
- [X] T098 [US8] Integrate progress, polling, retry, logo crop and removal with profile settings and header initials fallback in `src/shop-pos-web/src/app/files/uploads.component.ts`.
- [X] T099 [US8] Implement bilingual help, contact links, tenant ticket forms and history, separate platform review, replies and closure in `src/shop-pos-web/src/app/support/tickets.component.ts`.

## Phase 11 — Polish and cross-cutting review

**Goal** — Collect release evidence for every acceptance criterion.

**Checkpoint** — All automated and manual evidence is linked, with unresolved issues and external dependencies explicitly identified.

- [X] T100 [P] Compare OpenAPI operations with contracts/api.md and enforce the public, credential-bound, owner and assignable policy matrix with default denial, DTO boundaries and catalog completeness in `tests/ShopPos.IntegrationTests/Infrastructure/EndpointPolicyTests.cs`.
- [X] T101 [P] Cover keyboard flow, bilingual errors, focus and direction across the completed forms in `src/shop-pos-web/src/app/shell/accessibility.spec.ts`.
- [X] T102 Apply all migrations to fresh PostgreSQL and repeat naming, tenant ownership, seed and isolation checks across all modules in `tests/ShopPos.IntegrationTests/Infrastructure/FinalSchemaTests.cs`.
- [ ] T103 Run backend and Angular suites and production build per quickstart.md. Record sanitized results, device context, fixture size, protected read p95 and query counts without inventing thresholds in `specs/001-foundation-identity-permissions/validation.md`.
- [ ] T104 Record desktop, tablet, Android and installed iOS PWA checks, shared-device privacy, push and approved TeraBox outcomes. Mark unavailable provider checks pending in `specs/001-foundation-identity-permissions/device-review.md`.
- [ ] T105 Run $speckit-converge against spec.md and permissions.md, linking each acceptance criterion to evidence and recording outstanding gaps or approved waivers in `specs/001-foundation-identity-permissions/validation.md`.

## Dependencies and execution order

```text
Setup T001–T007 → Foundation T008–T024 → US4 T025–T037
US4 → US1 T038–T050 → US2 T051–T055 → US3 T056–T060
US4 → US5 T061–T065
US1 + US2 + US3 + US5 → US6 T066–T074 → US7 T075–T082 → US8 T083–T099
All stories → Polish T100–T105
```

The main sequence is the recommended integration order. US1 can use seeded roles, and US2 and US3 can use fixture accounts and catalog entries. US5 can proceed once the audit pipeline and sign-in exist. US8 needs US6 profile settings and US7 reply notifications. Serialize migrations and shared route registration. A story passes its checkpoint only after its tests and independent scenario pass.

### Parallel examples

| Story | Independent test files to start together |
|---|---|
| US4 | T025 and T026 |
| US1 | T038 and T039 |
| US2 | T051 and T052 |
| US3 | T056 and T057 |
| US5 | T061 and T062 |
| US6 | T066 and T067 |
| US7 | T075 and T076 |
| US8 | T083 and T084 |

After T089, the local and TeraBox providers can proceed independently in T090 and T091 against the same storage interface.

## Implementation strategy

1. **MVP** — Finish T001–T037 and demonstrate US4 with seeded approved shops, filtered menus and denial on the next request. Self-service onboarding follows in US1.
2. **Administration** — Add US1, US2, US3 and US5. Demonstrate the five decisions with two shops, two devices and the concurrent Admin scenario.
3. **Client and delivery** — Complete US6, US7 and US8. Validate every increment with its independent test and the corresponding [quickstart scenarios](quickstart.md).
4. **Readiness** — Complete the final phase. Record pending external checks separately from passing evidence.

## Legacy task references

Use this translation for the December 15 IDs still cited in the plan and checklist.

| Prior ID | Revised work |
|---|---|
| T000, T000b | Historical reviews above, fresh gate T001 |
| T001–T003 | T002–T007 |
| T004–T007 | T008–T024 and story-specific models |
| T008–T009 | T025–T037, T045–T047 |
| T010 | T039–T040, T043–T047, T050, T068–T070 |
| T011–T013 | T051–T065 |
| T014–T016 | T066–T074 |
| T017 | T075–T082 |
| T018 | T083–T098 |
| T019–T022 | Tests in each phase and T100–T105 |
| T023–T025 | T008–T023, T038–T049 |
| T026 | T068–T072 |
| T027 | T010, story contracts and T102 |
| T028 | T083, T085–T086, T088–T094, T096, T098 |
