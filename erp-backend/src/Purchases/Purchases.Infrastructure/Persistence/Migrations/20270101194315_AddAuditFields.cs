using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Purchases.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAuditFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreatorId",
                table: "Purchases",
                type: "text",
                nullable: false,
                defaultValue: "system");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Purchases",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Purchases",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.AddColumn<string>(
                name: "UpdatorId",
                table: "Purchases",
                type: "text",
                nullable: false,
                defaultValue: "system");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "PurchaseLine",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.AddColumn<string>(
                name: "CreatorId",
                table: "PurchaseLine",
                type: "text",
                nullable: false,
                defaultValue: "system");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "PurchaseLine",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "PurchaseLine",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.AddColumn<string>(
                name: "UpdatorId",
                table: "PurchaseLine",
                type: "text",
                nullable: false,
                defaultValue: "system");

            migrationBuilder.AddColumn<string>(
                name: "CreatorId",
                table: "OutboxMessages",
                type: "text",
                nullable: false,
                defaultValue: "system");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "OutboxMessages",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "OutboxMessages",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.AddColumn<string>(
                name: "UpdatorId",
                table: "OutboxMessages",
                type: "text",
                nullable: false,
                defaultValue: "system");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatorId",
                table: "Purchases");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Purchases");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Purchases");

            migrationBuilder.DropColumn(
                name: "UpdatorId",
                table: "Purchases");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "PurchaseLine");

            migrationBuilder.DropColumn(
                name: "CreatorId",
                table: "PurchaseLine");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "PurchaseLine");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "PurchaseLine");

            migrationBuilder.DropColumn(
                name: "UpdatorId",
                table: "PurchaseLine");

            migrationBuilder.DropColumn(
                name: "CreatorId",
                table: "OutboxMessages");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "OutboxMessages");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "OutboxMessages");

            migrationBuilder.DropColumn(
                name: "UpdatorId",
                table: "OutboxMessages");
        }
    }
}
