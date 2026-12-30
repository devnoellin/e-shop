using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EShop.Infrastructure.Persistence.Migrations;
    /// <inheritdoc />
    public partial class AddInvoiceAndReturnFlow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CompanyTaxId",
                table: "orders",
                type: "character varying(16)",
                maxLength: 16,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CompanyTitle",
                table: "orders",
                type: "character varying(120)",
                maxLength: 120,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DonationCode",
                table: "orders",
                type: "character varying(16)",
                maxLength: 16,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InvoiceCarrier",
                table: "orders",
                type: "character varying(32)",
                maxLength: 32,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InvoiceType",
                table: "orders",
                type: "character varying(24)",
                maxLength: 24,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "RefundedAt",
                table: "orders",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReturnNote",
                table: "orders",
                type: "character varying(400)",
                maxLength: 400,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReturnReason",
                table: "orders",
                type: "character varying(80)",
                maxLength: 80,
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ReturnRequestedAt",
                table: "orders",
                type: "timestamp with time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CompanyTaxId",
                table: "orders");

            migrationBuilder.DropColumn(
                name: "CompanyTitle",
                table: "orders");

            migrationBuilder.DropColumn(
                name: "DonationCode",
                table: "orders");

            migrationBuilder.DropColumn(
                name: "InvoiceCarrier",
                table: "orders");

            migrationBuilder.DropColumn(
                name: "InvoiceType",
                table: "orders");

            migrationBuilder.DropColumn(
                name: "RefundedAt",
                table: "orders");

            migrationBuilder.DropColumn(
                name: "ReturnNote",
                table: "orders");

            migrationBuilder.DropColumn(
                name: "ReturnReason",
                table: "orders");

            migrationBuilder.DropColumn(
                name: "ReturnRequestedAt",
                table: "orders");
        }
    }
