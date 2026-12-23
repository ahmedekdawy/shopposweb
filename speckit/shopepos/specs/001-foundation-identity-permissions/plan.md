# Implementation plan — Foundation, identity and permissions

**Feature** `001-foundation-identity-permissions` · **Updated** 2026-12-20 · [Specification](spec.md) · [Constitution v1.2.0](../../.specify/memory/constitution.md)

## Summary

Build the shop identity boundary first. Approved shops receive isolated users, roles, pages, settings and audit records. The API checks current session state and grants on every protected request. The Angular client uses that same decision for navigation. Deliver the bilingual PWA, notification center, storage, logos and support tickets on this foundation. Public marketplace reads belong to Phase 009.

## Technical context

| Area | Design |
|---|---|
| Runtime | C# on ASP.NET Core Web API, .NET 11.0.1 and EF Core 11.0.1 baseline. Pin the compatible SDK in global.json and apply supported patches. |
| Architecture | One modular monolith. Thin controllers dispatch MediatR commands and queries. Pipeline behaviors handle logging, validation, authorization, transactions and audit. Domain invariants stay independent of EF. |
| Storage | PostgreSQL via Npgsql, EFCore.NamingConventions and source-controlled migrations. Verify lowercase snake_case tables, columns, indexes and constraints through information_schema and pg_catalog. |
| Web | Latest stable Angular at scaffolding, standalone lazy routes, typed Reactive Forms only, ngx-translate, @angular/pwa and SwPush. Arabic RTL default, English LTR at runtime. Persist language, switch html lang/dir and localize validation and EGP display. |
| Targets | HTTPS server, responsive mobile, tablet and desktop/POS browsers, including installed iOS PWA. Cache shell and explicitly safe public data only. |
| Verification | xUnit domain and handler tests, Testcontainers PostgreSQL API tests, Angular component tests, production PWA and real-device checks. |
| Scale and performance | One database across shops, one branch per shop initially. Test at least two shops, two concurrent Admin writes and two devices per account. Measure protected-request p95 and query counts with realistic grant sets. No approved latency or load target. Bound authorization reads independently of role count and keep provider transfers out of interactive requests. |

## Constitution check

| Gate | Before research | After design |
|---|---|---|
| I. Spec before code | Pass, five answers recorded | Pass for planning. Refresh tasks and analyze before implementation. |
| II. Money and stock | No posting in Phase 001 | Exact numeric discount limits. Later phases own stock and payment transactions. |
| III. Server authorization | Pass, catalog and personal operations identified | Live checks, scoped data, redacted transactional audit and negative API tests. |
| IV. Modular monolith | Pass, one deployable application | Storage, push and current-user services use application interfaces. Platform operations have separate policies. |
| V. Business rules | Pass, acceptance criteria available | Validation scenarios cover races, token reuse, isolation, UI and integrations. Execution pending implementation. |
| VI. AI | Outside scope | Later pages inactive. No AI writes. |
| Tenancy and platform constraints | Pass, shop approval required | Filter tenant reads, constrain writes, isolate platform permissions and opt in to sharing. No billing. |

The [catalog](permissions.md) governs assignable grants. Public entry, credential-bound and self-service permissions are named in the [contract](contracts/api.md). Personal language changes require only the signed-in owner policy.

## Project structure

### Documentation

- [Research](research.md) records technical decisions and alternatives.
- [Data model](data-model.md) defines ownership, constraints and transitions.
- [API and client contract](contracts/api.md) defines endpoints, DTOs, authorization and errors.
- [Quickstart](quickstart.md) maps decisions to validation scenarios.
- [Existing tasks](tasks.md) predate this revision. Synchronize separately.

### Planned source tree

```text
src/
  ShopPos.Domain/           entities, scope and limit rules, invariants
  ShopPos.Application/      CQRS, DTOs, validators, ICurrentUser, IFileStorage, INotificationSender
  ShopPos.Infrastructure/   EF mappings, seeds, migrations, authentication, workers
  ShopPos.Api/              REST v1, localization, ProblemDetails, OpenAPI
  shop-pos-web/             Angular PWA
tests/
  ShopPos.UnitTests/        domain and handler tests
  ShopPos.IntegrationTests/ API, PostgreSQL, provider doubles
```

## Delivery sequence

1. **Establish tenancy before identity CRUD.** Seed the platform principal from protected configuration. Register pending shops and approve them transactionally. Seed the four roles, one branch, settings, applicant Admin and all ten phases of the catalog once per approved shop. Reject platform grants on shop roles. Prove isolation before adding shared services.
2. **Authenticate and revoke.** Use short-lived JWTs, rotated hashed refresh tokens, account lockout and CSRF-protected cookies. Load active account, tenant, session and effective grants from the primary database per request. Never authorize from stale JWT permission claims. Deactivation revokes sessions. Permission removal takes effect on the next request unless another role grants it.
3. **Enforce business rules.** Combine grants per permission using the broadest scope and highest applicable limit. Serialize Admin removals on the tenant row and reject zero remaining active Admins. Serialize reset and refresh on the account row. Reset revokes all sessions and issues a temporary password usable only to start mandatory replacement. Audit sensitive transitions without credentials.
4. **Expose the shop shell.** Render ordered authorized pages, setup tour, localized login and password change, administration forms, help, ticket history and support contacts. Include keyboard shortcuts and responsive controls. Store profile and sharing choices separately. Route platform replies through the notification service.
5. **Deliver background work.** Persist inbox and push work with preferences. Configure VAPID through environment or Key Vault. Stage uploads privately. Use LocalFileStorage until approved TeraBoxFileStorage credentials are available. Keep provider selection stable per job. Validate logo crop and thumbnails before replacing the active file.
6. **Verify before release.** Exercise [validation scenarios](quickstart.md) with real PostgreSQL. Capture evidence for every acceptance criterion. Record external checks still pending. Revisit performance budgets with measurements.

## Planning handoff

Use [tasks.md](tasks.md) for execution. T008–T024 establish tenant isolation and seeding. T025–T055 cover sessions, onboarding and grants. T056–T074 cover pages, audit and localized settings. T075–T099 cover delivery, files and support. T100–T105 collect evidence, including the performance baseline. The product owner will review it before Phase 008. Historical task IDs are mapped at the end of the task list.
