using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixPaymentTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Payments_VnpTxnRef",
                table: "Payments");


            migrationBuilder.DropColumn(
                name: "VnpBankCode",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "VnpPayDate",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "VnpResponseCode",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "VnpTransactionNo",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "VnpTxnRef",
                table: "Payments");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "VnpBankCode",
                table: "Payments",
                type: "varchar(20)",
                maxLength: 20,
                nullable: true,
                comment: "Bank code",
                collation: "utf8mb4_unicode_ci")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<DateTime>(
                name: "VnpPayDate",
                table: "Payments",
                type: "datetime",
                nullable: true,
                comment: "VNPay payment date");

            migrationBuilder.AddColumn<string>(
                name: "VnpResponseCode",
                table: "Payments",
                type: "varchar(10)",
                maxLength: 10,
                nullable: true,
                comment: "VNPay response code",
                collation: "utf8mb4_unicode_ci")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "VnpTransactionNo",
                table: "Payments",
                type: "varchar(100)",
                maxLength: 100,
                nullable: true,
                comment: "VNPay transaction number",
                collation: "utf8mb4_unicode_ci")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "VnpTxnRef",
                table: "Payments",
                type: "varchar(100)",
                maxLength: 100,
                nullable: true,
                comment: "VNPay transaction reference",
                collation: "utf8mb4_unicode_ci")
                .Annotation("MySql:CharSet", "utf8mb4");


            migrationBuilder.CreateIndex(
                name: "IX_Payments_VnpTxnRef",
                table: "Payments",
                column: "VnpTxnRef");
        }
    }
}
