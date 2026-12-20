# Feature Specification: Hardening - Backup, Deployment, Performance, Security Review

**Feature Branch**: `008-hardening-deployment`  
**Created**: 2026-12-14  
**Status**: Draft - clarification required before planning

## Goal

Make the system safe to run in a real shop: backups/restore drills, deployment pipeline, performance under POS load, and a security/audit review against the constitution.

## User Stories

1. As an owner, I know backups run automatically and a restore has been tested.
2. As an admin, I deploy updates without losing data, with migrations applied safely.
3. As a cashier, POS stays fast with the full catalog and a busy day of invoices.

## Acceptance Criteria

- [ ] Automated database backup with retention, plus one documented and tested restore.
- [ ] CI builds and runs tests; deployment applies EF Core migrations in a controlled step with rollback notes.
- [ ] Permission matrix review: every endpoint/page mapped to a permission; audit log reviewed for sensitive actions.
- [ ] Load/performance check on item search, sale completion, and dashboard with realistic data volume.
- [ ] Secrets only in environment/Key Vault; HTTPS enforced; dependency vulnerabilities checked.

## Out of Scope

- Multi-region hosting.
- Native mobile apps.

## Clarification Questions (answer before `/speckit.plan`)

1. Hosting: shop local server, cloud (Azure), or both?
2. Backup destination and retention period?
3. Who operates updates/support after go-live?

## Definition of Done

- Spec, plan, and tasks are consistent (`/speckit.analyze` clean or waivers recorded).
- Acceptance criteria verified by automated tests or recorded manual checks.
- Permissions for every new page/action are seeded and enforced server-side.
- No secrets in code/config; audit logging covers sensitive actions in this phase.

## Clarifications Resolved (2026-12-15, Ahmed)

- PWA hardening: HTTPS everywhere (required for service worker + Web Push),
  VAPID keys and TeraBox credentials in environment/Key Vault with rotation
  notes, push-subscription cleanup for dead endpoints.
- Upload resilience: TeraBox upload queue monitoring, retry/backoff, alert on
  repeated failure, and a tested switch to the fallback storage provider.
- Database naming audit: automated check that every PostgreSQL table/column
  is lowercase snake_case after each migration.
- Backup includes upload metadata and notification subscriptions; restore
  drill verifies a TeraBox file can still be retrieved after restore.

## Multi-Tenant & Public Surface Amendment (2026-12-15, Ahmed)

- Tenant isolation penetration checks: IDOR attempts across tenants on
  every module, query-filter bypass review, platform vs tenant role tests.
- Public landing endpoints: anonymous, rate-limited, only shared/active
  items and published profile fields; no cost, stock quantity, customer,
  or supplier data ever exposed; abuse/spam controls on proposed store
  types and tenant registration.
