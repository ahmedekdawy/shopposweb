using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShopPos.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261225091157_OptionalRegistrationNames : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "name_en",
            table: "tenant",
            type: "text",
            nullable: true,
            oldClrType: typeof(string),
            oldType: "text");

        migrationBuilder.AlterColumn<string>(
            name: "name_ar",
            table: "tenant",
            type: "text",
            nullable: true,
            oldClrType: typeof(string),
            oldType: "text");

        migrationBuilder.AlterColumn<string>(
            name: "name_en",
            table: "store_type",
            type: "text",
            nullable: true,
            oldClrType: typeof(string),
            oldType: "text");

        migrationBuilder.AlterColumn<string>(
            name: "name_ar",
            table: "store_type",
            type: "text",
            nullable: true,
            oldClrType: typeof(string),
            oldType: "text");

        migrationBuilder.AlterColumn<string>(
            name: "full_name",
            table: "app_user",
            type: "text",
            nullable: true,
            oldClrType: typeof(string),
            oldType: "text");

        migrationBuilder.AddCheckConstraint(
            name: "ck_tenant_name",
            table: "tenant",
            sql: "coalesce(name_ar, '') ~ '[^[:space:]]' or coalesce(name_en, '') ~ '[^[:space:]]'");

        migrationBuilder.AddCheckConstraint(
            name: "ck_store_type_name",
            table: "store_type",
            sql: "coalesce(name_ar, '') ~ '[^[:space:]]' or coalesce(name_en, '') ~ '[^[:space:]]'");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropCheckConstraint(
            name: "ck_tenant_name",
            table: "tenant");

        migrationBuilder.DropCheckConstraint(
            name: "ck_store_type_name",
            table: "store_type");

        migrationBuilder.AlterColumn<string>(
            name: "name_en",
            table: "tenant",
            type: "text",
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "text",
            oldNullable: true);

        migrationBuilder.AlterColumn<string>(
            name: "name_ar",
            table: "tenant",
            type: "text",
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "text",
            oldNullable: true);

        migrationBuilder.AlterColumn<string>(
            name: "name_en",
            table: "store_type",
            type: "text",
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "text",
            oldNullable: true);

        migrationBuilder.AlterColumn<string>(
            name: "name_ar",
            table: "store_type",
            type: "text",
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "text",
            oldNullable: true);

        migrationBuilder.AlterColumn<string>(
            name: "full_name",
            table: "app_user",
            type: "text",
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "text",
            oldNullable: true);
    }
}
