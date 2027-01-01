using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sales.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAuditFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreatorId",
                table: "Sales",
                type: "text",
                nullable: false,
                defaultValue: "system");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Sales",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Sales",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.AddColumn<string>(
                name: "UpdatorId",
                table: "Sales",
                type: "text",
                nullable: false,
                defaultValue: "system");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "SaleLine",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.AddColumn<string>(
                name: "CreatorId",
                table: "SaleLine",
                type: "text",
                nullable: false,
                defaultValue: "system");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "SaleLine",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "SaleLine",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.AddColumn<string>(
                name: "UpdatorId",
                table: "SaleLine",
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
                table: "Sales");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Sales");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Sales");

            migrationBuilder.DropColumn(
                name: "UpdatorId",
                table: "Sales");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "SaleLine");

            migrationBuilder.DropColumn(
                name: "CreatorId",
                table: "SaleLine");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "SaleLine");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "SaleLine");

            migrationBuilder.DropColumn(
                name: "UpdatorId",
                table: "SaleLine");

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
