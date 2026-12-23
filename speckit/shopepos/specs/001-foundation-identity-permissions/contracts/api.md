# Phase 001 REST and client contract

All paths are relative to `/api/v1` over HTTPS. Use JSON DTOs except multipart file intake. Generate OpenAPI from endpoint metadata. Check one named server permission per operation and deny any unmapped operation.

| Permission class | Allowed scope |
|---|---|
| Public entry | `entry.login` and `entry.platform_login` identify the two sign-in routes. `entry.store_types` lists approved types. `entry.register` accepts a new application. These grants expose no private records. |
| Credential-bound | `credential.change` requires a valid change challenge. `credential.refresh` requires refresh proof. `credential.logout` can revoke only the presented session. |
| Self-service | `self.profile` covers current identity, menu, language and help. `self.notifications` covers only the current user's inbox, devices and preferences. Both require a live session. |
| Assignable | All remaining operations require a live session and their named [catalog grant](../permissions.md) within its permitted scope. |

The first three classes are fixed policies outside the role editor. Apply ownership checks even when an ID is supplied. A foreign resource is indistinguishable from a missing one for an otherwise authorized caller.

Return 200 for reads and token responses, 201 with ID for creation, 202 with file ID for queued work and 204 for mutations without a body. Lists use `page` and `pageSize` and return `{items,page,pageSize,total}` within authorized scope. Use localized ProblemDetails with `status`, stable `code`, `traceId` and field errors when applicable. Respect Accept-Language, default Arabic. Never return credentials in errors or logs.

| Status | Meaning |
|---|---|
| 400 / 413 / 415 | Invalid fields / oversized upload / unsupported content |
| 401 | Invalid credentials, locked account, expired or revoked session, challenge or refresh token |
| 403 | Live session lacks permission or allowed scope |
| 404 | Resource absent or outside current shop, with identical response |
| 409 | Last active Admin, duplicate key, invalid state transition or conflicting update |
| 503 | Authority unavailable, fail closed |

## Sessions

| Method and route | Policy and exchange |
|---|---|
| POST `/auth/login` or `/platform/auth/login` | Public sign-in for respective account type. Accept `{userName,password}`. Normal success returns `{accessToken,expiresAt}` plus refresh cookie. Temporary success returns only `{passwordChangeRequired:true,challenge,expiresAt}`. Use generic failure messages. |
| POST `/auth/change-temporary-password` | Challenge only. Accept `{challenge,newPassword}`. Consume once, return 204 and require fresh login. Never accept challenge as a bearer token. |
| POST `/auth/refresh` | Validate refresh cookie and CSRF proof. Rotate cookie and return fresh access token and expiry. Reuse revokes the session family. |
| POST `/auth/logout` | Current session, CSRF proof for cookies. Revoke family, detach device and clear cookie. Repeat logout safely clears cookie. |
| POST `/users/{id}/reset-password` | `users.manage`. Return 200 `{temporaryPassword}` once with Cache-Control no-store. Revoke every session immediately. |
| GET `/me` and `/me/menu` | Current user. Return identity, language and effective grants with scope and limit, or authorized active menu tree in display order. |
| PUT `/me/language` | Current user. Accept `{language}` with ar or en. |

Validate the bearer token and live authorization on every protected request. Never accept shop selection from a request body. Return 403 on the next request after loss of a grant. Use Secure, HttpOnly, SameSite=Lax refresh cookies, CSRF validation and an explicit PWA origin allowlist. Keep access tokens in memory. Exclude all private responses from browser and worker caches. Follow the [session and challenge deadlines](../spec.md#approved-defaults). Return 401 at or after expiry. Include `temporaryPasswordExpiresAt` alongside the one-time reset password.

## Shop administration

| Method and route | Grant and semantics |
|---|---|
| GET `/users` or `/users/{id}` | `users.view`. Omit credential fields. |
| POST `/users`, PATCH or DELETE `/users/{id}` | `users.manage`. Create, edit, deactivate or retire. Apply last-Admin guard. |
| PUT `/users/{id}/roles` | `users.manage`. Replace with distinct `{roleIds}` belonging to this shop. Guard removal of last Admin. |
| GET `/roles` or `/permissions` | `roles.view`. Return shop roles or assignable shop catalog. |
| POST `/roles` or PATCH `/roles/{id}` | `roles.manage`. Edit names only for permitted roles. |
| PUT `/roles/{id}/grants` | `permissions.assign`. Replace `{grants:[{code,scope,limitValue}]}` atomically. Reject platform codes and changes to protected Admin grants. |
| GET or PUT `/pages` | `pages.manage`. Read or replace validated tree. |
| GET `/audit` | `audit.view`. Filter by actor, action and date. |
| GET or PUT `/settings` | `settings.manage`. Validate against supported setting keys. |

## Onboarding and support

| Method and route | Policy and semantics |
|---|---|
| GET `/store-types`, POST `/registrations` | Public registration. Return approved types only. Accept the registration DTO below. Return 201 with pending status and no business tokens. |
| POST `/registrations/status` | `credential.application_status` validates the applicant’s user name and password under the login lockout rules. Return only their own status and rejection reason if applicable. Generic 401 on failure. Never issue a session here. |
| GET `/platform/tenants`, POST `/platform/tenants/{id}/decision` | `tenants.manage`. Approve or reject with reason. Activate and seed atomically on approval. |
| POST `/store-types/proposals` | `store_types.propose`. Allow private use pending review. |
| GET or POST `/platform/store-types`, PATCH `/platform/store-types/{id}` | `store_types.manage`. Maintain global list and review proposals. |
| GET or PUT `/tenant/profile`, POST or DELETE `/tenant/logo` | `tenant_profile.manage`. Profile fields and coordinates only. Queue logo upload or remove current logo. |
| PUT `/tenant/sharing` | `sharing.manage`. Set explicit profile, contact field and item sharing flags. No public publishing in this phase. |
| GET `/help` | Current user. Localized help and configured support contacts. |
| GET or POST `/support/tickets`, GET `/support/tickets/{id}` | `support.create`. Shop tickets only. Accept subject, description and optional owned attachment ID. |
| GET `/platform/tickets`, GET `/platform/tickets/{id}`, POST `/platform/tickets/{id}/replies` or `/close` under that ticket | `support.manage`. Reply triggers notification. No general access to shop records. |

Registration requires `nameAr`, `nameEn`, `slug`, `mobile`, exactly one of `storeTypeId` or `proposedType: {nameAr,nameEn}`, and `applicant: {fullName,userName,password}`. Optional fields are `whatsappNumber` and applicant email. Follow account uniqueness and password rules. Use HTTPS and no-store, never log secrets. The applicant signs in normally after approval.

Tickets require a nonblank subject and description. An optional attachment must belong to the submitting user and shop and have stored status and ticket purpose. Only the dedicated platform support routes may cross shops for a ticket and its linked file. Closing a closed ticket or replying to it returns 409. Reject empty replies.

## Notifications and uploads

- Self-service GET `/me/notifications`, PATCH `/me/notifications/{id}` for read status, GET/PUT `/me/notification-preferences` and PUT/DELETE `/me/push-subscriptions/{deviceId}`. Bind user and device server-side. Subscribe with endpoint and browser keys.
- POST `/notifications/test` requires `notifications.manage`. Send to the calling user according to preferences. Report queued or skipped channels.
- POST `/uploads` and GET `/uploads/{id}` require `uploads.manage` for general files. Multipart intake receives a file and intended purpose. Logo and ticket attachment operations instead require their owning permission, including status reads and downloads. POST `/support/attachments` requires `support.create`. GET `/uploads/{id}/content` streams stored content only after ownership and purpose checks. Platform ticket attachments use GET `/platform/tickets/{id}/attachment` under `support.manage`.
- Status returns ID, processing state, safe error code and available thumbnail metadata. Hide provider paths. The client polls to a terminal state and offers retry after failure. Push failure never hides an enabled inbox. Use the [file retry and retention rules](../spec.md#approved-defaults). A new submission creates a separate job.

## Client behavior

Show Arabic RTL by default. Switch language and direction without reload. Use typed reactive forms, inline translated errors and keyboard-accessible controls. On 401 clear private state and request login when refresh fails. On 403 reload menu and grants and show an access message. On last_admin conflict retain the form and explain how to assign another Admin. Offline, show only the cached shell and safe public data. Disable protected writes.
