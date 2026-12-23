using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShopPos.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261221191323_Delivery : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "storage_credential",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                provider = table.Column<string>(type: "text", nullable: false),
                encrypted_tokens = table.Column<string>(type: "text", nullable: false),
                expires_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                version = table.Column<long>(type: "bigint", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_storage_credential", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "uploaded_file",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                provider = table.Column<string>(type: "text", nullable: false),
                staging_key = table.Column<string>(type: "text", nullable: false),
                remote_path = table.Column<string>(type: "text", nullable: true),
                remote_id = table.Column<string>(type: "text", nullable: true),
                checksum = table.Column<string>(type: "text", nullable: false),
                original_name = table.Column<string>(type: "text", nullable: false),
                content_type = table.Column<string>(type: "text", nullable: false),
                size_bytes = table.Column<long>(type: "bigint", nullable: false),
                status = table.Column<string>(type: "text", nullable: false),
                entity_type = table.Column<string>(type: "text", nullable: false),
                entity_id = table.Column<Guid>(type: "uuid", nullable: true),
                uploaded_by = table.Column<Guid>(type: "uuid", nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                attempts = table.Column<int>(type: "integer", nullable: false),
                next_attempt_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                lease_until = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                error = table.Column<string>(type: "text", nullable: true),
                replaced_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_uploaded_file", x => x.id);
                table.UniqueConstraint("ak_uploaded_file_tenant_id_id", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_uploaded_file_tenant_tenant_id",
                    column: x => x.tenant_id,
                    principalTable: "tenant",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "support_ticket",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: false),
                subject = table.Column<string>(type: "text", nullable: false),
                description = table.Column<string>(type: "text", nullable: false),
                attachment_id = table.Column<Guid>(type: "uuid", nullable: true),
                status = table.Column<string>(type: "text", nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_support_ticket", x => x.id);
                table.UniqueConstraint("ak_support_ticket_tenant_id_id", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_support_ticket_tenant_tenant_id",
                    column: x => x.tenant_id,
                    principalTable: "tenant",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_support_ticket_uploaded_file_tenant_id_attachment_id",
                    columns: x => new { x.tenant_id, x.attachment_id },
                    principalTable: "uploaded_file",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "support_reply",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                ticket_id = table.Column<Guid>(type: "uuid", nullable: false),
                platform_actor_id = table.Column<Guid>(type: "uuid", nullable: false),
                body = table.Column<string>(type: "text", nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_support_reply", x => x.id);
                table.UniqueConstraint("ak_support_reply_tenant_id_id", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_support_reply_support_ticket_tenant_id_ticket_id",
                    columns: x => new { x.tenant_id, x.ticket_id },
                    principalTable: "support_ticket",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_support_reply_tenant_tenant_id",
                    column: x => x.tenant_id,
                    principalTable: "tenant",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "ix_storage_credential_provider",
            table: "storage_credential",
            column: "provider",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_support_reply_tenant_id_ticket_id",
            table: "support_reply",
            columns: new[] { "tenant_id", "ticket_id" });

        migrationBuilder.CreateIndex(
            name: "ix_support_ticket_tenant_id_attachment_id",
            table: "support_ticket",
            columns: new[] { "tenant_id", "attachment_id" });

        migrationBuilder.CreateIndex(
            name: "ix_uploaded_file_status_next_attempt_at",
            table: "uploaded_file",
            columns: new[] { "status", "next_attempt_at" });
        migrationBuilder.Sql("""
            alter table uploaded_file add constraint fk_file_owner foreign key(tenant_id,uploaded_by) references app_user(tenant_id,id);
            alter table support_ticket add constraint fk_ticket_creator foreign key(tenant_id,created_by) references app_user(tenant_id,id);
            alter table support_reply add column platform_account boolean not null default true constraint ck_support_platform check(platform_account);
            alter table support_reply add constraint fk_reply_platform foreign key(platform_actor_id,platform_account) references app_user(id,platform_account);
            alter table tenant add constraint fk_shop_logo foreign key(id,logo_file_id) references uploaded_file(tenant_id,id);
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("alter table tenant drop constraint fk_shop_logo");
        migrationBuilder.DropTable(
            name: "storage_credential");

        migrationBuilder.DropTable(
            name: "support_reply");

        migrationBuilder.DropTable(
            name: "support_ticket");

        migrationBuilder.DropTable(
            name: "uploaded_file");
    }
}



