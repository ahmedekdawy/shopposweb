using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShopPos.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261221180334_Foundation : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "permission",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                code = table.Column<string>(type: "text", nullable: false),
                module = table.Column<string>(type: "text", nullable: false),
                audience = table.Column<string>(type: "text", nullable: false),
                is_sensitive = table.Column<bool>(type: "boolean", nullable: false),
                name_ar = table.Column<string>(type: "text", nullable: false),
                name_en = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_permission", x => x.id);
                table.UniqueConstraint("ak_permission_audience_id", x => new { x.audience, x.id });
            });

        migrationBuilder.CreateTable(
            name: "platform_setting",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                key = table.Column<string>(type: "text", nullable: false),
                value = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_platform_setting", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "app_user",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                user_name = table.Column<string>(type: "text", nullable: false),
                email = table.Column<string>(type: "text", nullable: true),
                phone = table.Column<string>(type: "text", nullable: true),
                full_name = table.Column<string>(type: "text", nullable: false),
                language = table.Column<string>(type: "text", nullable: false),
                password_hash = table.Column<string>(type: "text", nullable: false),
                credential_version = table.Column<long>(type: "bigint", nullable: false),
                must_change_password = table.Column<bool>(type: "boolean", nullable: false),
                temporary_password_expires_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                is_active = table.Column<bool>(type: "boolean", nullable: false),
                failed_login_count = table.Column<int>(type: "integer", nullable: false),
                locked_until = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_app_user", x => x.id);
                table.CheckConstraint("ck_user_language", "language in ('ar','en')");
            });

        migrationBuilder.CreateTable(
            name: "audit_log",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                actor_id = table.Column<Guid>(type: "uuid", nullable: false),
                action = table.Column<string>(type: "text", nullable: false),
                entity = table.Column<string>(type: "text", nullable: false),
                entity_id = table.Column<Guid>(type: "uuid", nullable: false),
                old_values = table.Column<string>(type: "jsonb", nullable: true),
                new_values = table.Column<string>(type: "jsonb", nullable: true),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                trace_id = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_audit_log", x => x.id);
                table.ForeignKey(
                    name: "fk_audit_log_app_user_actor_id",
                    column: x => x.actor_id,
                    principalTable: "app_user",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "platform_grant",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                user_id = table.Column<Guid>(type: "uuid", nullable: false),
                permission_id = table.Column<Guid>(type: "uuid", nullable: false),
                audience = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_platform_grant", x => x.id);
                table.CheckConstraint("ck_platform_grant", "audience = 'platform'");
                table.ForeignKey(
                    name: "fk_platform_grant_app_user_user_id",
                    column: x => x.user_id,
                    principalTable: "app_user",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_platform_grant_permission_audience_permission_id",
                    columns: x => new { x.audience, x.permission_id },
                    principalTable: "permission",
                    principalColumns: new[] { "audience", "id" },
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "branch",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                is_active = table.Column<bool>(type: "boolean", nullable: false),
                name_ar = table.Column<string>(type: "text", nullable: false),
                name_en = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_branch", x => x.id);
                table.UniqueConstraint("ak_branch_tenant_id_id", x => new { x.tenant_id, x.id });
            });

        migrationBuilder.CreateTable(
            name: "page",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                parent_id = table.Column<Guid>(type: "uuid", nullable: true),
                route = table.Column<string>(type: "text", nullable: false),
                title_ar = table.Column<string>(type: "text", nullable: false),
                title_en = table.Column<string>(type: "text", nullable: false),
                icon = table.Column<string>(type: "text", nullable: true),
                sort_order = table.Column<int>(type: "integer", nullable: false),
                required_permission_id = table.Column<Guid>(type: "uuid", nullable: true),
                is_active = table.Column<bool>(type: "boolean", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_page", x => x.id);
                table.UniqueConstraint("ak_page_tenant_id_id", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_page_page_tenant_id_parent_id",
                    columns: x => new { x.tenant_id, x.parent_id },
                    principalTable: "page",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_page_permission_required_permission_id",
                    column: x => x.required_permission_id,
                    principalTable: "permission",
                    principalColumn: "id");
            });

        migrationBuilder.CreateTable(
            name: "role",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                system_key = table.Column<string>(type: "text", nullable: true),
                is_system = table.Column<bool>(type: "boolean", nullable: false),
                name_ar = table.Column<string>(type: "text", nullable: false),
                name_en = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_role", x => x.id);
                table.UniqueConstraint("ak_role_tenant_id_id", x => new { x.tenant_id, x.id });
            });

        migrationBuilder.CreateTable(
            name: "role_permission",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                role_id = table.Column<Guid>(type: "uuid", nullable: false),
                permission_id = table.Column<Guid>(type: "uuid", nullable: false),
                audience = table.Column<string>(type: "text", nullable: false),
                scope = table.Column<string>(type: "text", nullable: false),
                limit_value = table.Column<decimal>(type: "numeric", nullable: true),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_role_permission", x => x.id);
                table.UniqueConstraint("ak_role_permission_tenant_id_id", x => new { x.tenant_id, x.id });
                table.CheckConstraint("ck_shop_grant", "audience = 'shop' and scope in ('own','all') and (limit_value is null or limit_value between 0 and 100)");
                table.ForeignKey(
                    name: "fk_role_permission_permission_audience_permission_id",
                    columns: x => new { x.audience, x.permission_id },
                    principalTable: "permission",
                    principalColumns: new[] { "audience", "id" },
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_role_permission_role_tenant_id_role_id",
                    columns: x => new { x.tenant_id, x.role_id },
                    principalTable: "role",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "setting",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                key = table.Column<string>(type: "text", nullable: false),
                value = table.Column<string>(type: "jsonb", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_setting", x => x.id);
                table.UniqueConstraint("ak_setting_tenant_id_id", x => new { x.tenant_id, x.id });
            });

        migrationBuilder.CreateTable(
            name: "store_type",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                proposed_by_tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                status = table.Column<string>(type: "text", nullable: false),
                name_ar = table.Column<string>(type: "text", nullable: false),
                name_en = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_store_type", x => x.id);
                table.CheckConstraint("ck_store_type_status", "status in ('approved','pending','rejected')");
            });

        migrationBuilder.CreateTable(
            name: "tenant",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                slug = table.Column<string>(type: "text", nullable: false),
                store_type_id = table.Column<Guid>(type: "uuid", nullable: false),
                applicant_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                status = table.Column<string>(type: "text", nullable: false),
                rejection_reason = table.Column<string>(type: "text", nullable: true),
                description_ar = table.Column<string>(type: "text", nullable: true),
                description_en = table.Column<string>(type: "text", nullable: true),
                address = table.Column<string>(type: "text", nullable: true),
                mobile = table.Column<string>(type: "text", nullable: false),
                whatsapp_number = table.Column<string>(type: "text", nullable: true),
                latitude = table.Column<decimal>(type: "numeric", nullable: true),
                longitude = table.Column<decimal>(type: "numeric", nullable: true),
                publish_profile = table.Column<bool>(type: "boolean", nullable: false),
                share_items_to_landing = table.Column<bool>(type: "boolean", nullable: false),
                published_fields = table.Column<string[]>(type: "text[]", nullable: false),
                logo_file_id = table.Column<Guid>(type: "uuid", nullable: true),
                name_ar = table.Column<string>(type: "text", nullable: false),
                name_en = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_tenant", x => x.id);
                table.CheckConstraint("ck_tenant_status", "status in ('active','pending','rejected')");
                table.ForeignKey(
                    name: "fk_tenant_store_type_store_type_id",
                    column: x => x.store_type_id,
                    principalTable: "store_type",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "user_role",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                user_id = table.Column<Guid>(type: "uuid", nullable: false),
                role_id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_user_role", x => x.id);
                table.UniqueConstraint("ak_user_role_tenant_id_id", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_user_role_role_tenant_id_role_id",
                    columns: x => new { x.tenant_id, x.role_id },
                    principalTable: "role",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_user_role_tenant_tenant_id",
                    column: x => x.tenant_id,
                    principalTable: "tenant",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "ix_app_user_email",
            table: "app_user",
            column: "email",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_app_user_tenant_id_id",
            table: "app_user",
            columns: new[] { "tenant_id", "id" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_app_user_user_name",
            table: "app_user",
            column: "user_name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_audit_log_actor_id",
            table: "audit_log",
            column: "actor_id");

        migrationBuilder.CreateIndex(
            name: "ix_page_required_permission_id",
            table: "page",
            column: "required_permission_id");

        migrationBuilder.CreateIndex(
            name: "ix_page_tenant_id_parent_id",
            table: "page",
            columns: new[] { "tenant_id", "parent_id" });

        migrationBuilder.CreateIndex(
            name: "ix_page_tenant_id_route",
            table: "page",
            columns: new[] { "tenant_id", "route" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_permission_code",
            table: "permission",
            column: "code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_platform_grant_audience_permission_id",
            table: "platform_grant",
            columns: new[] { "audience", "permission_id" });

        migrationBuilder.CreateIndex(
            name: "ix_platform_grant_user_id_permission_id",
            table: "platform_grant",
            columns: new[] { "user_id", "permission_id" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_platform_setting_key",
            table: "platform_setting",
            column: "key",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_role_tenant_id_system_key",
            table: "role",
            columns: new[] { "tenant_id", "system_key" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_role_permission_audience_permission_id",
            table: "role_permission",
            columns: new[] { "audience", "permission_id" });

        migrationBuilder.CreateIndex(
            name: "ix_role_permission_tenant_id_role_id_permission_id",
            table: "role_permission",
            columns: new[] { "tenant_id", "role_id", "permission_id" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_setting_tenant_id_key",
            table: "setting",
            columns: new[] { "tenant_id", "key" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_store_type_proposed_by_tenant_id",
            table: "store_type",
            column: "proposed_by_tenant_id");

        migrationBuilder.CreateIndex(
            name: "ix_tenant_slug",
            table: "tenant",
            column: "slug",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_tenant_store_type_id",
            table: "tenant",
            column: "store_type_id");

        migrationBuilder.CreateIndex(
            name: "ix_user_role_tenant_id_role_id",
            table: "user_role",
            columns: new[] { "tenant_id", "role_id" });

        migrationBuilder.CreateIndex(
            name: "ix_user_role_tenant_id_user_id_role_id",
            table: "user_role",
            columns: new[] { "tenant_id", "user_id", "role_id" },
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "fk_app_user_tenant_tenant_id",
            table: "app_user",
            column: "tenant_id",
            principalTable: "tenant",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "fk_branch_tenant_tenant_id",
            table: "branch",
            column: "tenant_id",
            principalTable: "tenant",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "fk_page_tenant_tenant_id",
            table: "page",
            column: "tenant_id",
            principalTable: "tenant",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "fk_role_tenant_tenant_id",
            table: "role",
            column: "tenant_id",
            principalTable: "tenant",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "fk_role_permission_tenant_tenant_id",
            table: "role_permission",
            column: "tenant_id",
            principalTable: "tenant",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "fk_setting_tenant_tenant_id",
            table: "setting",
            column: "tenant_id",
            principalTable: "tenant",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "fk_store_type_tenant_proposed_by_tenant_id",
            table: "store_type",
            column: "proposed_by_tenant_id",
            principalTable: "tenant",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);
        // Nullable platform tenant IDs cannot participate in an EF alternate key.
        // Defer the circular applicant reference until registration commits.
        migrationBuilder.Sql("""
            alter table tenant add constraint fk_tenant_applicant
                foreign key (id, applicant_user_id) references app_user (tenant_id, id)
                deferrable initially deferred;
            alter table user_role add constraint fk_user_role_account
                foreign key (tenant_id, user_id) references app_user (tenant_id, id);
            alter table audit_log add constraint fk_audit_shop_actor
                foreign key (tenant_id, actor_id) references app_user (tenant_id, id);
            alter table app_user add column platform_account boolean generated always as (tenant_id is null) stored;
            alter table app_user add constraint ak_user_platform unique (id, platform_account);
            alter table platform_grant add column platform_account boolean not null default true
                constraint ck_platform_account check (platform_account);
            alter table platform_grant add constraint fk_platform_principal
                foreign key (user_id, platform_account) references app_user (id, platform_account);
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("alter table tenant drop constraint fk_tenant_applicant");
        migrationBuilder.DropForeignKey(
            name: "fk_store_type_tenant_proposed_by_tenant_id",
            table: "store_type");

        migrationBuilder.DropTable(
            name: "audit_log");

        migrationBuilder.DropTable(
            name: "branch");

        migrationBuilder.DropTable(
            name: "page");

        migrationBuilder.DropTable(
            name: "platform_grant");

        migrationBuilder.DropTable(
            name: "platform_setting");

        migrationBuilder.DropTable(
            name: "role_permission");

        migrationBuilder.DropTable(
            name: "setting");

        migrationBuilder.DropTable(
            name: "user_role");

        migrationBuilder.DropTable(
            name: "app_user");

        migrationBuilder.DropTable(
            name: "permission");

        migrationBuilder.DropTable(
            name: "role");

        migrationBuilder.DropTable(
            name: "tenant");

        migrationBuilder.DropTable(
            name: "store_type");
    }
}

