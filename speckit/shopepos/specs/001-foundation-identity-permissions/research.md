# Phase 001 design decisions

Reviewed 2026-12-20 against the [five decisions](spec.md#clarifications) and [permission catalog](permissions.md).

## Current access on every request

**Decision.** Validate issuer, audience, signature and expiry, then use the session ID, subject and tenant to load live session state and grants from the primary database. Share the result only within the request. Reject access when the authority cannot be read.

**Rationale.** [ASP.NET Core token validation](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.authentication.jwtbearer.jwtbearerevents.ontokenvalidated) provides a point to verify live state. The next request after a committed change must see it, including changes to a shared role.

**Alternatives.** Permission snapshots in JWTs, lagging replicas and time-based caches all leave a window of stale access. A distributed version cache adds invalidation paths before there is a measured need.

## Credential lifecycle

**Decision.** Use the framework password hasher. Rotate hashed refresh credentials per session and revoke the family on replay. Serialize login issuance, refresh, password changes and resets on the account row. Reset replaces the hash, increments the credential version and invalidates all sessions and challenges atomically. Return a generated temporary password only once to the authorized Admin over HTTPS. Exchange it for a short-lived change-only challenge.

**Rationale.** A concurrent refresh cannot revive a revoked session. [RFC 9700 §4.14](https://www.rfc-editor.org/rfc/rfc9700.html#section-4.14) describes refresh rotation and replay detection.

**Alternatives.** A normal JWT with a UI redirect leaves API access open during forced change. Email and SMS recovery introduce delivery dependencies outside the selected flow.

## Role composition and tenancy

**Decision.** Aggregate by shop and permission, union grants, choose the broadest scope and maximum explicit limit. Preserve globally unique user names and emails from the existing plan. Use separate platform policies, tenant-bound [EF query filters](https://learn.microsoft.com/en-us/ef/core/querying/filters), write validation and tenant-inclusive foreign keys.

**Rationale.** A user has one shop and many roles. The signed session determines the shop. A request body cannot select another shop. The catalog governs language as a self-service setting.

**Alternatives.** Switching active roles conflicts with the accepted union rule. Filtering in controllers alone leaves workers and detached updates unprotected.

## Concurrent Admin changes

**Decision.** Use PostgreSQL Read Committed. Lock the affected tenant row first, then read current membership in a separate statement. Apply the proposed mutation and verify a remaining active Admin before commit.

**Rationale.** A waiting transaction sees the preceding commit in its next statement. This serializes only changes affecting the same shop. See [row locking](https://www.postgresql.org/docs/current/explicit-locking.html#LOCKING-ROWS) and [transaction isolation](https://www.postgresql.org/docs/current/transaction-iso.html).

**Alternatives.** Independent counts allow two removals to pass. Serializable transactions with retries are viable but require a broader retry policy.

## Application stack and client

**Decision.** Pin a compatible .NET 11 SDK separately from the runtime and EF patch. Validate Npgsql and naming conventions against a real migration. Use MediatR behaviors for common enforcement and FluentValidation for input. Select Angular and Node together from the [compatibility matrix](https://angular.dev/reference/versions). Use typed reactive forms and runtime ngx-translate dictionaries.

**Rationale.** The [runtime schedule](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core) and [EF requirements](https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-11.0/whatsnew) guide patching. Database tests cover behavior an in-memory substitute cannot exercise. Runtime dictionaries preserve form state during language changes.

**Alternatives.** Per-controller authorization duplicates rules. Separate locale builds complicate switching. Separate services would split the identity transaction.

## Offline and push

**Decision.** [Cache](https://angular.dev/ecosystem/service-workers/config) the app shell and allowlisted public reference data only. Use [SwPush](https://angular.dev/api/service-worker/SwPush) after user interaction, with a VAPID public key. Keep the inbox independent of push delivery. Reconcile changed endpoints and detach them on logout.

**Rationale.** Shared terminals must never show the previous user's data. Permission denial and [Home Screen installation on iOS](https://webkit.org/blog/13878/web-push-for-web-apps-on-ios-and-ipados/) affect push availability.

**Alternatives.** Caching all GETs undermines isolation. Push alone misses users without subscriptions.

## Upload delivery

**Decision.** Stage bytes privately and durably, enqueue PostgreSQL metadata and let a worker call the configured provider through IFileStorage. Enable [TeraBox](https://www.terabox.com/integrations) after app approval and verification against the [provider documentation](https://www.terabox.com/integrations/docs/chinese). Use local storage for development and when credentials are unavailable. Serialize OAuth refresh and replace encrypted credentials atomically.

**Rationale.** Provider latency stays outside the request. Persisting the selected provider and a stable object key makes retries traceable.

**Alternatives.** Synchronous uploads couple availability to the provider. Automatic switching mid-transfer can duplicate files. Personal cookies are prohibited.
