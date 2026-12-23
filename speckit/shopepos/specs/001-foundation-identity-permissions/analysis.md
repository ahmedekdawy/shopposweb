# Specification analysis report · 001

Reviewed the December 20 revisions against constitution 1.2.0. The owner approved proceeding with 34 review items open. Review markers remain with the reviewer.

| ID | Category | Severity | Sources | Resolution for implementation |
|---|---|---|---|---|
| A1 | Access | Medium | spec language, contract Sessions, T068 | Use self.profile for the caller’s language, users.manage for another account and settings.manage for shop defaults. |
| A2 | Timing | Medium | plan delivery 1–2, T021, T031, T042 | Seed the global catalog separately. Registration creates only the pending application and applicant. Approval invokes the tested seed routine in the activation transaction. Load grants from primary storage per protected request. |
| A3 | Ambiguity | High | model Principals, contract grants, T052 | Require an explicit uncapped choice for unlimited discounts. Reject omitted caps on capped grants. Persist null only for explicitly unlimited discounts or unrelated actions. |
| A4 | Coverage | Medium | contract permission classes and registration routes, T041 | Include credential.application_status in credential-bound checks, with login lockout and no session. |
| A5 | Sequence | Low | plan handoff, tasks dependencies | Exercise approval seeds through fixtures before login. Deliver the platform decision endpoint after login. |

## Coverage

Criteria are numbered by checkbox order in spec.md. Ranges include tests and implementation.

| Criteria | Has tasks | Tasks |
|---|---|---|
| 1–2, 4–5, 7, 10, 22–23 | Yes | T022–037, T039, T051, T100 |
| 3, 6, 13–16, 24 | Yes | T009–021, T051–060 |
| 8, 11–12, 25, 28–29 | Yes | T038–050 |
| 9 | Yes | T016, T022, T061–065 |
| 17–19 | Yes | T019–020, T066–074, T101–104 |
| 20 | Yes | T075–082 |
| 21, 26–27 | Yes | T083–098 |
| 30–32 | Yes | T071, T084, T087–088, T095–099 |
| 33 | Yes | T103 |

33/33 criteria have planned coverage across 105 tasks including setup and verification. One ambiguity, zero duplicate criteria, zero critical conflicts. No unmapped task group. Passing evidence remains required. Follow the existing task sequence and verify A3 with boundary tests.

## Constrained fields

| Model field | Model line | Implementing task |
|---|---|---|
| store_type.id | 7 | T012 |
| store_type.name_ar | 7 | T012 |
| store_type.name_en | 7 | T012 |
| store_type.proposed_by_tenant_id | 7 | T012 |
| store_type.status | 7 | T012, T042 |
| tenant.id | 8 | T012 |
| tenant.slug | 8 | T012 |
| tenant.status | 8 | T012, T042 |
| tenant.store_type_id | 8 | T012 |
| tenant.applicant_user_id | 8 | T012 |
| tenant.name_ar | 8 | T012 |
| tenant.name_en | 8 | T012 |
| tenant.description_ar | 8 | T012 |
| tenant.description_en | 8 | T012 |
| tenant.address | 8 | T012 |
| tenant.mobile | 8 | T012 |
| tenant.whatsapp_number | 8 | T012 |
| tenant.latitude | 8 | T012, T068 |
| tenant.longitude | 8 | T012, T068 |
| tenant.publish_profile | 8 | T012, T068 |
| tenant.share_items_to_landing | 8 | T012, T068 |
| tenant.published_fields | 8 | T012, T068 |
| tenant.logo_file_id | 8 | T012, T088 |
| tenant.rejection_reason | 8 | T012, T042 |
| branch.id | 10 | T012 |
| branch.name_ar | 10 | T012 |
| branch.name_en | 10 | T012 |
| branch.is_active | 10 | T012 |
| setting.key | 10 | T012 |
| setting.value | 10 | T012 |
| platform_setting.key | 10 | T012 |
| platform_setting.value | 10 | T012 |
| app_user.id | 14 | T013 |
| app_user.tenant_id | 14 | T013 |
| app_user.user_name | 14 | T013 |
| app_user.email | 14 | T013 |
| app_user.phone | 14 | T013 |
| app_user.full_name | 14 | T013 |
| app_user.language | 14 | T013, T068 |
| app_user.password_hash | 14 | T013 |
| app_user.credential_version | 14 | T013, T045 |
| app_user.must_change_password | 14 | T013, T045 |
| app_user.temporary_password_expires_at | 14 | T013, T045 |
| app_user.is_active | 14 | T013 |
| app_user.failed_login_count | 14 | T013 |
| app_user.locked_until | 14 | T013 |
| app_user.created_at | 14 | T013 |
| app_user.updated_at | 14 | T013 |
| permission.id | 15 | T014 |
| permission.code | 15 | T014 |
| permission.module | 15 | T014 |
| permission.audience | 15 | T014 |
| permission.name_ar | 15 | T014 |
| permission.name_en | 15 | T014 |
| permission.is_sensitive | 15 | T014 |
| platform_grant.user_id | 15 | T014 |
| platform_grant.permission_id | 15 | T014 |
| role.id | 16 | T014 |
| role.system_key | 16 | T014 |
| role.name_ar | 16 | T014 |
| role.name_en | 16 | T014 |
| role.is_system | 16 | T014, T053 |
| user_role.user_id | 16 | T014 |
| user_role.role_id | 16 | T014 |
| role_permission.role_id | 16 | T014 |
| role_permission.permission_id | 16 | T014 |
| role_permission.scope | 16 | T014, T017, T053 |
| role_permission.limit_value | 16 | T014, T017, T053 |
| page.id | 17 | T015 |
| page.parent_id | 17 | T015, T058 |
| page.route | 17 | T015, T058 |
| page.title_ar | 17 | T015 |
| page.title_en | 17 | T015 |
| page.icon | 17 | T015 |
| page.sort_order | 17 | T015 |
| page.required_permission_id | 17 | T015, T058 |
| page.is_active | 17 | T015, T058 |
| auth_session.id | 25 | T027 |
| auth_session.user_id | 25 | T027 |
| auth_session.credential_version | 25 | T027 |
| auth_session.device_info | 25 | T027 |
| auth_session.created_at | 25 | T027 |
| auth_session.expires_at | 25 | T027 |
| auth_session.revoked_at | 25 | T027 |
| refresh_token.id | 25 | T027 |
| refresh_token.session_id | 25 | T027 |
| refresh_token.token_hash | 25 | T027 |
| refresh_token.expires_at | 25 | T027 |
| refresh_token.revoked_at | 25 | T027 |
| refresh_token.replaced_by_id | 25 | T027 |
| password_change_challenge.id | 26 | T027 |
| password_change_challenge.user_id | 26 | T027 |
| password_change_challenge.credential_version | 26 | T027 |
| password_change_challenge.token_hash | 26 | T027 |
| password_change_challenge.expires_at | 26 | T027 |
| password_change_challenge.used_at | 26 | T027 |
| audit_log.id | 28 | T016 |
| audit_log.actor_id | 28 | T016, T063 |
| audit_log.action | 28 | T016 |
| audit_log.entity | 28 | T016 |
| audit_log.entity_id | 28 | T016 |
| audit_log.old_values | 28 | T016 |
| audit_log.new_values | 28 | T016 |
| audit_log.created_at | 28 | T016, T063 |
| audit_log.trace_id | 28 | T016, T063 |
| notification.id | 32 | T077 |
| notification.user_id | 32 | T077 |
| notification.type | 32 | T077 |
| notification.title_ar | 32 | T077 |
| notification.title_en | 32 | T077 |
| notification.body_ar | 32 | T077 |
| notification.body_en | 32 | T077 |
| notification.link | 32 | T077 |
| notification.is_read | 32 | T077 |
| notification.created_at | 32 | T077 |
| notification_preference.user_id | 32 | T077 |
| notification_preference.type | 32 | T077 |
| notification_preference.in_app | 32 | T077 |
| notification_preference.push | 32 | T077 |
| push_subscription.id | 32 | T077 |
| push_subscription.user_id | 32 | T077 |
| push_subscription.endpoint | 32 | T077 |
| push_subscription.p256dh | 32 | T077 |
| push_subscription.auth | 32 | T077 |
| push_subscription.device_info | 32 | T077 |
| push_subscription.created_at | 32 | T077 |
| push_subscription.last_seen_at | 32 | T077 |
| push_delivery.id | 32 | T077 |
| push_delivery.notification_id | 32 | T077 |
| push_delivery.subscription_id | 32 | T077 |
| push_delivery.attempts | 32 | T077 |
| push_delivery.next_attempt_at | 32 | T077 |
| push_delivery.status | 32 | T077 |
| uploaded_file.id | 33 | T086 |
| uploaded_file.provider | 33 | T086 |
| uploaded_file.staging_key | 33 | T086 |
| uploaded_file.remote_path | 33 | T086 |
| uploaded_file.remote_id | 33 | T086 |
| uploaded_file.checksum | 33 | T086 |
| uploaded_file.original_name | 33 | T086 |
| uploaded_file.content_type | 33 | T086 |
| uploaded_file.size_bytes | 33 | T086 |
| uploaded_file.status | 33 | T086 |
| uploaded_file.entity_type | 33 | T086 |
| uploaded_file.entity_id | 33 | T086 |
| uploaded_file.uploaded_by | 33 | T086 |
| uploaded_file.created_at | 33 | T086 |
| uploaded_file.attempts | 33 | T086 |
| uploaded_file.next_attempt_at | 33 | T086 |
| uploaded_file.lease_until | 33 | T086 |
| uploaded_file.error | 33 | T086 |
| uploaded_file.replaced_at | 33 | T086 |
| storage_credential.provider | 33 | T086 |
| storage_credential.encrypted_tokens | 33 | T086 |
| storage_credential.expires_at | 33 | T086 |
| storage_credential.version | 33 | T086 |
| support_ticket.id | 35 | T087 |
| support_ticket.created_by | 35 | T087 |
| support_ticket.subject | 35 | T087 |
| support_ticket.description | 35 | T087 |
| support_ticket.attachment_id | 35 | T087 |
| support_ticket.status | 35 | T087 |
| support_ticket.created_at | 35 | T087 |
| support_reply.id | 35 | T087 |
| support_reply.ticket_id | 35 | T087 |
| support_reply.platform_actor_id | 35 | T087 |
| support_reply.body | 35 | T087 |
| support_reply.created_at | 35 | T087 |
