# Foundation checklist for Phase 001 — Identity and permissions

**Purpose** — Standard requirements review before revising tasks, emphasizing access decisions and isolation between shops.
**Created** — 2026-12-20
**Feature** — [Foundation, identity and permissions](../spec.md)

**Note** — Generated with `$speckit-checklist` for the five decisions dated 2026-12-20 and the surrounding Phase 001 requirements.

**Review ownership** — The reviewer owns all checkboxes.
**Marker semantics** — Mark `[x]` only when the written requirement satisfies the criterion. Implementation progress is tracked separately.

Sources include the [Spec](../spec.md), [Plan](../plan.md), [Catalog](../permissions.md), [Model](../data-model.md), [Tasks](../tasks.md) and [Research](../research.md).

## Requirement completeness

- [ ] CHK001 Are the rights of pending, approved and rejected shops specified for profile editing, business records and public visibility? [Spec §Multi-Tenancy Amendment, Model §Tenancy and approval]
- [ ] CHK002 Does the specification distinguish shop Admin powers from platform-only powers, including the limits of cross-shop support access? [Spec §Support Amendment, Catalog §Phase 1]
- [ ] CHK003 Are the required audit details for changes to roles, credentials and shop ownership defined alongside the sensitive values that must be excluded? [Spec §Acceptance Criteria, Model §Authentication and audit]
- [ ] CHK004 Are ticket ownership, permitted readers of attachments and responsibility for replies defined for each support role? [Spec §Support Amendment]
- [ ] CHK005 Are the separate consent rules for shop profiles, contact fields, items and logos explicit about what stays private until Phase 009? [Spec §Tenant Logo Amendment, Plan §Summary]

## Requirement clarity

- [ ] CHK006 Does “immediate” mean the first protected request after a saved change on every device, with a stated rule for requests already in progress? [Spec §Clarifications, Ambiguity]
- [ ] CHK007 Is the union of permissions defined per shop, including what remains when only one of two overlapping grants is removed? [Spec §Clarifications]
- [ ] CHK008 Are the broadest scope and highest discount limit defined separately for each permission, including the distinction between zero, missing and uncapped limits? [Spec §Acceptance Criteria, Model §Principals and grants]
- [ ] CHK009 Does “active Admin” have a single definition covering temporary lockout, forced password change and account deactivation? [Spec §Clarifications, Ambiguity]
- [ ] CHK010 Is the boundary between safe offline information and private shop data defined for a shared terminal? [Spec §Acceptance Criteria, Tasks T073–T074]

## Requirement consistency

- [ ] CHK011 Do the spec and catalog agree on which operations require a role grant and which are available through personal access or public registration? [Conflict, Spec §Acceptance Criteria, Catalog §Phase 1]
- [ ] CHK012 Do the plan and tasks require current permissions on the next request even with unexpired credentials? [Plan §Delivery sequence, Tasks T025 and T031]
- [ ] CHK013 Is the timing of first Admin creation consistent with the platform approval requirement across all onboarding descriptions? [Plan §Delivery sequence, Tasks T021 and T042]
- [ ] CHK014 Do the catalog and spec distinguish personal language preferences from editing another account? [Spec §Acceptance Criteria, Catalog §Phase 1, Tasks T044 and T068]
- [ ] CHK015 Do page visibility rules distinguish inactive future pages, personal pages and active pages with a required grant? [Catalog §Seeded page tree, Tasks T032 and T058]

## Acceptance criteria quality

- [ ] CHK016 Are the 5% and 20% examples clearly distinguished from default grants, with explicit expectations at the limit and immediately after loss of Manager access? [Spec §Acceptance Criteria, Catalog §Phase 6]
- [ ] CHK017 Do the criteria specify distinct outcomes for loss of a permission and deactivation of the entire account? [Spec §Acceptance Criteria]
- [ ] CHK018 Is there a stable way to trace each of the five dated decisions to its acceptance criteria and planned tasks? [Traceability, Spec §Clarifications, Plan §Planning handoff]
- [ ] CHK019 Are measurable criteria defined for Arabic and English direction, saved preference and localized errors across phone, tablet and desktop layouts? [Spec §Acceptance Criteria, Tasks T066–T071]

## Scenario coverage

- [ ] CHK020 Are all stages of Admin reset specified, including revocation on every device, restricted temporary access and the point when normal access resumes? [Spec §Acceptance Criteria, Model §Authentication and audit]
- [ ] CHK021 Are recovery requirements defined for a lost temporary password, an expired change window and a second reset before the first is completed? [Gap, Spec §Clarifications]
- [ ] CHK022 Are disclosure limits defined for foreign shop records, including lists, individual records and error messages? [Spec §Multi-Tenancy Amendment, Tasks T010 and T102]
- [ ] CHK023 Are notification requirements explicit about the inbox when push is declined, unavailable or disabled by preference? [Spec §User Stories, Tasks T075–T082]
- [ ] CHK024 Does the spec define what remains visible after a failed logo replacement, removal or withdrawal of publication consent? [Spec §Tenant Logo Amendment]

## Edge cases and recovery

- [ ] CHK025 Do the criteria define the permissible outcomes for concurrent deletion, deactivation and role removal involving the last two Admins of one shop? [Spec §Acceptance Criteria]
- [ ] CHK026 Is the final session state unambiguous when credential renewal overlaps an Admin reset or deactivation? [Model §Authentication and audit, Spec §Clarifications]
- [ ] CHK027 Are the allowed outcomes of interrupted shop approval and repeated approval defined, including partial setup and duplicate ownership? [Model §Tenancy and approval, Gap]
- [ ] CHK028 Are recovery expectations defined for interrupted file transfers, exhausted retries and previously accepted files after a provider change? [Gap, Tasks T085 and T092–T094]

## Non-functional requirements

- [ ] CHK029 Are response-time goals tied to a percentile, workload and device context, or explicitly deferred with an owner for the decision? [Gap, Plan §Technical context]
- [ ] CHK030 Are keyboard access, visible focus and error announcements specified for both reading directions, including mandatory password changes? [Gap, Spec §Support Amendment]
- [ ] CHK031 Are confidentiality requirements defined for stored notifications and device subscriptions after sign-out or reassignment? [Gap, Plan §Planning handoff]

## Dependencies and assumptions

- [ ] CHK032 Are the limits on access during an outage of the authorization source and the conditions for resuming access documented? [Research §Current access on every request]
- [ ] CHK033 Is the permitted file-storage alternative defined if TeraBox approval is delayed, including which acceptance criteria still apply? [Assumption, Spec §Acceptance Criteria, Tasks T089–T092]

## Ambiguities and conflicts

- [ ] CHK034 Is the distinction between a proposed store type and a pending shop clear enough to rule out business access before shop approval? [Ambiguity, Spec §Multi-Tenancy Amendment, Plan §Delivery sequence]

## Notes

- Leave unresolved or unreviewed items unchecked. Record findings and links beside the relevant ID.
- `$speckit-implement` reads checklist state as a gate and must preserve reviewer markers.
- The built-in `checklists/requirements.md` follows the separate `$speckit-specify` and `$speckit-clarify` lifecycle.
