using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShopPos.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261221190705_Notifications : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "notification",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                type = table.Column<string>(type: "text", nullable: false),
                title_ar = table.Column<string>(type: "text", nullable: false),
                title_en = table.Column<string>(type: "text", nullable: false),
                body_ar = table.Column<string>(type: "text", nullable: false),
                body_en = table.Column<string>(type: "text", nullable: false),
                link = table.Column<string>(type: "text", nullable: false),
                is_read = table.Column<bool>(type: "boolean", nullable: false),
                in_app = table.Column<bool>(type: "boolean", nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                user_id = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_notification", x => x.id);
                table.UniqueConstraint("ak_notification_tenant_id_id", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_notification_tenant_tenant_id",
                    column: x => x.tenant_id,
                    principalTable: "tenant",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "notification_preference",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                type = table.Column<string>(type: "text", nullable: false),
                in_app = table.Column<bool>(type: "boolean", nullable: false),
                push = table.Column<bool>(type: "boolean", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                user_id = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_notification_preference", x => x.id);
                table.UniqueConstraint("ak_notification_preference_tenant_id_id", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_notification_preference_tenant_tenant_id",
                    column: x => x.tenant_id,
                    principalTable: "tenant",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "push_subscription",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                session_id = table.Column<Guid>(type: "uuid", nullable: false),
                endpoint = table.Column<string>(type: "text", nullable: false),
                p256dh = table.Column<string>(type: "text", nullable: false),
                auth = table.Column<string>(type: "text", nullable: false),
                device_info = table.Column<string>(type: "text", nullable: true),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                last_seen_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                user_id = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_push_subscription", x => x.id);
                table.UniqueConstraint("ak_push_subscription_tenant_id_id", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_push_subscription_tenant_tenant_id",
                    column: x => x.tenant_id,
                    principalTable: "tenant",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "push_delivery",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                notification_id = table.Column<Guid>(type: "uuid", nullable: false),
                subscription_id = table.Column<Guid>(type: "uuid", nullable: false),
                attempts = table.Column<int>(type: "integer", nullable: false),
                next_attempt_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                status = table.Column<string>(type: "text", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_push_delivery", x => x.id);
                table.UniqueConstraint("ak_push_delivery_tenant_id_id", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_push_delivery_notification_tenant_id_notification_id",
                    columns: x => new { x.tenant_id, x.notification_id },
                    principalTable: "notification",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_push_delivery_push_subscription_tenant_id_subscription_id",
                    columns: x => new { x.tenant_id, x.subscription_id },
                    principalTable: "push_subscription",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_push_delivery_tenant_tenant_id",
                    column: x => x.tenant_id,
                    principalTable: "tenant",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "ix_notification_preference_tenant_id_user_id_type",
            table: "notification_preference",
            columns: new[] { "tenant_id", "user_id", "type" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_push_delivery_status_next_attempt_at",
            table: "push_delivery",
            columns: new[] { "status", "next_attempt_at" });

        migrationBuilder.CreateIndex(
            name: "ix_push_delivery_tenant_id_notification_id",
            table: "push_delivery",
            columns: new[] { "tenant_id", "notification_id" });

        migrationBuilder.CreateIndex(
            name: "ix_push_delivery_tenant_id_subscription_id",
            table: "push_delivery",
            columns: new[] { "tenant_id", "subscription_id" });

        migrationBuilder.CreateIndex(
            name: "ix_push_subscription_endpoint",
            table: "push_subscription",
            column: "endpoint",
            unique: true);
        migrationBuilder.Sql("""
            alter table notification add constraint fk_notification_user foreign key(tenant_id,user_id) references app_user(tenant_id,id);
            alter table notification_preference add constraint fk_notification_preference_user foreign key(tenant_id,user_id) references app_user(tenant_id,id);
            alter table push_subscription add constraint fk_push_subscription_user foreign key(tenant_id,user_id) references app_user(tenant_id,id);
            alter table push_subscription add constraint fk_device_session foreign key(user_id,session_id) references auth_session(user_id,id);
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "notification_preference");

        migrationBuilder.DropTable(
            name: "push_delivery");

        migrationBuilder.DropTable(
            name: "notification");

        migrationBuilder.DropTable(
            name: "push_subscription");
    }
}

