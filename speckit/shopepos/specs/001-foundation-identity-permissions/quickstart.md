# Phase 001 validation guide

This is a plan for the scaffolded application. No solution, migrations, Angular workspace or automated tests exist yet. Run from the Shop POS project root after implementation. See [API contract](contracts/api.md) and [data model](data-model.md).

## Setup

Use a compatible .NET 11 SDK, repository-local EF tool manifest, Docker for Testcontainers, a disposable PostgreSQL database, and the Node/npm versions selected for Angular. The following configuration keys and URLs are proposed conventions. Inject the development connection string, token signing material, platform bootstrap password and VAPID keys from a private environment or vault. Never commit them. Use local storage initially.

```powershell
dotnet --list-sdks
docker info
dotnet tool restore
dotnet restore
$env:ASPNETCORE_ENVIRONMENT = 'Development'
$env:Storage__Provider = 'Local'
dotnet ef database update --project src/ShopPos.Infrastructure --startup-project src/ShopPos.Api
dotnet test tests/ShopPos.UnitTests
dotnet test tests/ShopPos.IntegrationTests
dotnet run --project src/ShopPos.Api --no-launch-profile --urls https://localhost:7043
```

In a second terminal, configure the development proxy to forward `/api` to the trusted local HTTPS API.

```powershell
Set-Location src/shop-pos-web
npm ci
npm test -- --watch=false
npm run build -- --configuration production
npm start
```

For service worker and push tests, serve the production build and `/api` through one trusted HTTPS origin accessible to the test devices. Verify worker registration in browser developer tools. Never use a production database for these checks.

## Fixtures and expected results

1. **Approval.** Register two shops A and B with distinct applicants. Propose a store type for A. Confirm pending shops cannot access business data or publish. Approve each as platform admin. Repeat approval and verify no duplicate branch, grants, settings or pages. Check a rejected third application retains its reason. Verify proposal visibility before and after approval. Check status with each applicant's own credentials. Expect a generic failure for invalid credentials and no session from the status route.
2. **Isolation and seed.** Compare all seeded roles, codes, page order and activation against [permissions.md](permissions.md). Query and update B's users, files, tickets and settings with A's token. Expect 404 for foreign IDs and no foreign list entries. Confirm platform sessions cannot browse sales or ordinary shop records. Inspect every database identifier, including indexes, for lowercase snake_case.
3. **Immediate revocation.** Sign in on two devices. Retain both access tokens. Remove the last grant for `users.view` and immediately call GET `/api/v1/users` with each token. Both return 403. Restore the grant, deactivate the account and repeat. Expect 401 on both devices and failed refresh. Simulate authority failure and verify no protected response.
4. **Combined roles.** Assign Cashier and Storekeeper. Compare effective permissions with their union. Remove one role and verify overlaps survive. In a policy fixture assign Cashier 5% and Manager 20%. Expect shop-wide scope and 20% maximum, then own scope and 5% immediately after Manager removal. Test above-limit denial through the policy without implementing Phase 006 sales. Check seeded caps separately. Require a distinct authorized approver within their own cap and inspect audit details. Reject self-approval and foreign approvers.
5. **Last Admin.** With one active Admin, try removal, deletion and deactivation separately. Each returns 409. Add a second Admin. Use two separate database connections and synchronize two self-removal requests before lock acquisition. Assert exactly one commits, one conflicts and one active Admin remains. Repeat with another shop's Admin present.
6. **Password reset.** Reset a non-Admin signed in twice while one device refreshes. After commit neither session, any old refresh credential nor the old password works. Temporary login returns only a challenge. Protected calls fail. Replace the password once, reject challenge replay and temporary password reuse, then sign in normally. Inspect audit and logs for redaction.
7. **Authentication boundaries.** Reject passwords below eight characters. Five failures lock the account for 15 minutes. Advance a test clock to expiry. Verify successful sign-in, refresh rotation, replay revocation, missing CSRF rejection and logout. Check localized ProblemDetails and trace IDs. Advance a controlled clock to each [credential deadline](spec.md#approved-defaults). Reject credentials at expiry and prove rotation cannot extend the session.
8. **Client and support.** Test Arabic RTL, English LTR, saved preferences, keyboard navigation, filtered menus and typed form validation at mobile, tablet and desktop widths. Open a ticket with an attachment and reply as platform support. Confirm notification in the right shop only. Deny push and verify the inbox. Enable push on desktop and installed mobile PWA, send a test, sign out and confirm no delivery to the previous user. Offline, reload the shell and check private data is absent. Reject a foreign attachment. Force a reply transaction failure and verify that neither a reply nor a notification persists. Close a ticket and expect 409 on another reply.
9. **Files.** Queue a valid logo, check 64/256 thumbnails, replace and remove it, verify audit and initials. Reject oversized files and invalid content. Simulate provider outage, retry and worker restart. Verify one stored object and no provider switch. Repeat with approved TeraBox credentials when available and record skipped checks explicitly. Check retry intervals, terminal failure and the daily cleanup boundary with a simulated clock. Preserve current files and audit history.

Record commands, browser/device, pass or failure, trace IDs and sanitized evidence against each scenario. Report p95 timings and query counts for protected reads alongside fixture size.
