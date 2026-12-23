using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShopPos.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261221181305_Sessions : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "auth_session",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                device_info = table.Column<string>(type: "text", nullable: true),
                revoked_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                user_id = table.Column<Guid>(type: "uuid", nullable: false),
                credential_version = table.Column<long>(type: "bigint", nullable: false),
                expires_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_auth_session", x => x.id);
                table.UniqueConstraint("ak_auth_session_user_id_id", x => new { x.user_id, x.id });
                table.ForeignKey(
                    name: "fk_auth_session_app_user_user_id",
                    column: x => x.user_id,
                    principalTable: "app_user",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "password_change_challenge",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                token_hash = table.Column<string>(type: "text", nullable: false),
                used_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                user_id = table.Column<Guid>(type: "uuid", nullable: false),
                credential_version = table.Column<long>(type: "bigint", nullable: false),
                expires_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_password_change_challenge", x => x.id);
                table.ForeignKey(
                    name: "fk_password_change_challenge_app_user_user_id",
                    column: x => x.user_id,
                    principalTable: "app_user",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "refresh_token",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                session_id = table.Column<Guid>(type: "uuid", nullable: false),
                token_hash = table.Column<string>(type: "text", nullable: false),
                revoked_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                replaced_by_id = table.Column<Guid>(type: "uuid", nullable: true),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                user_id = table.Column<Guid>(type: "uuid", nullable: false),
                credential_version = table.Column<long>(type: "bigint", nullable: false),
                expires_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_refresh_token", x => x.id);
                table.UniqueConstraint("ak_refresh_token_session_id_id", x => new { x.session_id, x.id });
                table.ForeignKey(
                    name: "fk_refresh_token_app_user_user_id",
                    column: x => x.user_id,
                    principalTable: "app_user",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_refresh_token_auth_session_user_id_session_id",
                    columns: x => new { x.user_id, x.session_id },
                    principalTable: "auth_session",
                    principalColumns: new[] { "user_id", "id" },
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_refresh_token_refresh_token_session_id_replaced_by_id",
                    columns: x => new { x.session_id, x.replaced_by_id },
                    principalTable: "refresh_token",
                    principalColumns: new[] { "session_id", "id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "ix_password_change_challenge_token_hash",
            table: "password_change_challenge",
            column: "token_hash",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_password_change_challenge_user_id",
            table: "password_change_challenge",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "ix_refresh_token_session_id_replaced_by_id",
            table: "refresh_token",
            columns: new[] { "session_id", "replaced_by_id" });

        migrationBuilder.CreateIndex(
            name: "ix_refresh_token_token_hash",
            table: "refresh_token",
            column: "token_hash",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_refresh_token_user_id_session_id",
            table: "refresh_token",
            columns: new[] { "user_id", "session_id" });
        migrationBuilder.Sql("alter table auth_session add constraint fk_auth_session_owner foreign key (tenant_id, user_id) references app_user (tenant_id, id), add column platform_account boolean generated always as (tenant_id is null) stored, add constraint fk_auth_session_audience foreign key (user_id, platform_account) references app_user (id, platform_account)");
        migrationBuilder.Sql("alter table refresh_token add constraint fk_refresh_token_owner foreign key (tenant_id, user_id) references app_user (tenant_id, id), add column platform_account boolean generated always as (tenant_id is null) stored, add constraint fk_refresh_token_audience foreign key (user_id, platform_account) references app_user (id, platform_account)");
        migrationBuilder.Sql("alter table password_change_challenge add constraint fk_password_change_challenge_owner foreign key (tenant_id, user_id) references app_user (tenant_id, id), add column platform_account boolean generated always as (tenant_id is null) stored, add constraint fk_password_change_challenge_audience foreign key (user_id, platform_account) references app_user (id, platform_account)");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "password_change_challenge");

        migrationBuilder.DropTable(
            name: "refresh_token");

        migrationBuilder.DropTable(
            name: "auth_session");
    }
}

