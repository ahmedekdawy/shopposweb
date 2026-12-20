# Feature Specification: Marketplace Landing Page & Tenant Profiles

**Feature Branch**: `009-marketplace-landing`
**Created**: 2026-12-15
**Status**: Clarified 2026-12-15 (OSM/Leaflet map, hide-price allowed, SEO prerender, self-service registration with platform approval) - ready for plan when its turn comes

## Goal

A public home/landing page over all tenants: visitors discover shared items
from every shop, filter by store type then item category then item name,
open item details without login, and view the tenant's public profile with
contact info, WhatsApp, and location on a map.

## User Stories

1. As a visitor (no login), I open the landing page and see shared items
   from all tenants, each card showing tenant (shop) name + product name,
   price, and photo.
2. As a visitor, I filter by store type, then item category, then search by
   item name (Arabic or English); filters cascade and can be cleared.
3. As a visitor, I open a shared item's details without login: photos,
   bilingual name/description, template properties, price, category, and
   the selling tenant.
4. As a visitor, I open the tenant profile: shop name, address, description,
   mobile, WhatsApp tap-to-chat, and geolocation on a map when available;
   I can browse that tenant's other shared items.
5. As a tenant admin, I allow or disallow sharing my items to the landing
   page (tenant-level switch + per-item `is_shared_to_landing`), and I
   control which profile fields are published.
6. As a tenant, I choose my store type from the global list or propose a
   new store-type category; as platform admin, I approve/reject proposals.

## Acceptance Criteria

- [ ] Anonymous landing API returns only items where tenant sharing is on,
  item is shared, and item is active; cost/stock/customer data never exposed.
- [ ] Filters cascade store type -> category -> name search (ar/en),
  paginated, responsive, Arabic default RTL with English switch.
- [ ] Item card and details show tenant name with product name; details
  page works without login and has a shareable URL (SEO-friendly slug).
- [ ] Tenant profile shows only published fields: name, address,
  description, mobile, WhatsApp link (`https://wa.me/<number>`), and a map
  pin when latitude/longitude exist; missing geolocation hides the map.
- [ ] Turning sharing off (tenant or item) removes items from the landing
  page immediately; direct detail URL then returns 404 for visitors.
- [ ] Proposed store types are pending until platform approval; approved
  ones join the global list for all tenants.
- [ ] Template-property filters appear for the selected store type/category
  where properties define allowed values (e.g. size, brand).
- [ ] Public endpoints are rate-limited; landing page is fast with cached
  read models and image thumbnails.

## Data (lowercase snake_case)

- `store_type` (id, name_ar, name_en, icon, is_active, status
  approved/pending, proposed_by_tenant_id)
- `tenant` additions: store_type_id, description_ar, description_en,
  address, mobile, whatsapp_number, latitude, longitude,
  share_items_to_landing (bool), publish_profile (bool), slug
- `item` additions: template_id, properties jsonb, is_shared_to_landing,
  slug
- `item_template` (id, tenant_id nullable for predefined, store_type_id,
  name_ar, name_en, version), `template_property` (id, template_id, key,
  name_ar, name_en, data_type, is_required, unit, sort_order,
  allowed_values jsonb)

## Out of Scope

- Online ordering/payment on the landing page (discovery + contact only;
  candidate later phase).
- Visitor accounts, reviews, ratings (candidate later phase).
- Delivery/shipping calculation.

## Clarification Questions (answer before `/speckit.plan`)

1. ~~Map provider?~~ Resolved 2026-12-15 by Ahmed: **OpenStreetMap / Leaflet (free)** — no API key or per-load cost; tenant profile map and geolocation picker use Leaflet with OSM tiles, attribution shown.
2. ~~Hide price?~~ Resolved 2026-12-15 by Ahmed: **tenant can hide price** — per-tenant setting with per-item override (`hide_price_on_landing`); hidden price shows "call for price" / «اتصل لمعرفة السعر» with mobile/WhatsApp actions, and the price value is not sent in the public API response at all.
3. ~~SEO?~~ Resolved 2026-12-15 by Ahmed: **yes, SEO prerender** — landing, item details, and tenant profile pages are prerendered/SSR (Angular SSR for public routes) with bilingual meta tags, Open Graph, canonical slug URLs, sitemap of shared items/tenants, and structured data; the authenticated POS stays a client PWA.
4. ~~Tenant registration?~~ Resolved 2026-12-15 by Ahmed: **self-service registration, platform approves** — shop registers (name, store type or proposed type, mobile/WhatsApp, admin user), tenant stays `pending` (no login to business data, nothing public) until platform admin approves; approval seeds roles/permissions/pages/settings and activates the tenant; rejection keeps an audit record with reason.

## Definition of Done

- Spec, plan, and tasks are consistent (`/speckit.analyze` clean or waivers
  recorded).
- Acceptance criteria verified by automated tests or recorded manual checks.
- Permissions seeded and enforced server-side; anonymous surface reviewed
  for data leaks (Phase 8 checks).

## Tenant Logo Amendment (2026-12-15, Ahmed)

- Item cards, item details, and tenant profile show the tenant's uploaded
  logo beside the shop name (thumbnail sizes, lazy-loaded, alt text in the
  visitor's language); tenants without a logo show an initials avatar.
