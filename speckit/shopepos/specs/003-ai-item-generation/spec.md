# Feature Specification: AI Item Generation (Draft -> Review -> Approve)

**Feature Branch**: `003-ai-item-generation`  
**Created**: 2026-12-14  
**Status**: Draft - clarification required before planning

## Goal

Use AI to draft catalog items from a name, photo, supplier list, or free text, so creating many items is fast - while a human approves everything before it becomes real data.

## User Stories

1. As a manager, I type/paste item names (or upload a supplier price list/photo) and AI drafts items with suggested category, unit, description, and price range.
2. As a manager, I review drafts in a grid, edit any field, approve selected drafts into the catalog, or reject them.
3. As an admin, I see AI usage logs: who generated what, model used, cost/tokens if available.

## Acceptance Criteria

- [ ] AI output is always a draft; no draft affects catalog, stock, or POS until approved by a permitted user.
- [ ] Duplicate detection warns when a draft matches an existing item name/barcode.
- [ ] Approval creates items through the same validation as manual creation (Phase 2 rules).
- [ ] AI failures/timeouts leave drafts editable manually and never block catalog work.
- [ ] Prompts, model, input, output, approver, and timestamp are logged.

## Out of Scope

- AI auto-pricing without approval.
- AI purchasing or sales decisions.
- Customer-facing chatbot.

## Clarification Questions (answer before `/speckit.plan`)

1. Which AI provider/model and API key ownership (shop pays per use)?
2. Input types for v1: text list only, or also photo/invoice OCR?
3. Should AI suggest sale price from cost + margin rule, or only describe/categorize?

## Definition of Done

- Spec, plan, and tasks are consistent (`/speckit.analyze` clean or waivers recorded).
- Acceptance criteria verified by automated tests or recorded manual checks.
- Permissions for every new page/action are seeded and enforced server-side.
- No secrets in code/config; audit logging covers sensitive actions in this phase.

## Clarifications Resolved (2026-12-15, Ahmed)

- AI drafts generate both `name_ar` and `name_en` (Arabic primary) plus
  category/unit suggestions; review grid is bilingual and responsive.
- Supplier lists/photos uploaded for AI extraction go through the
  TeraBox-backed file storage; AI input/output logging references the file id.
- Barcode: AI may suggest/extract a barcode from a photo or list, but it is
  validated for uniqueness on approval like manual entry.

## Templates Amendment (2026-12-15, Ahmed)

- AI drafts fill template properties too: given the tenant's store type and
  chosen template, AI proposes property values constrained to the allowed-
  values lists; values outside the list are flagged for human correction,
  never silently accepted.
