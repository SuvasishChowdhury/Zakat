using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Oss.Zakat.Data.Migrations
{
    public partial class test : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Active",
                table: "SSLCommerzValidatorResponse",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DBDateTime",
                table: "SSLCommerzValidatorResponse",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "DBUser",
                table: "SSLCommerzValidatorResponse",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UserID",
                table: "SSLCommerzValidatorResponse",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UserID",
                table: "Recepient",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UserID",
                table: "PaymentRecipients",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UserID",
                table: "Payment",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UserID",
                table: "DisbursePaymentMapping",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UserID",
                table: "Disburse",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Active",
                table: "SSLCommerzValidatorResponse");

            migrationBuilder.DropColumn(
                name: "DBDateTime",
                table: "SSLCommerzValidatorResponse");

            migrationBuilder.DropColumn(
                name: "DBUser",
                table: "SSLCommerzValidatorResponse");

            migrationBuilder.DropColumn(
                name: "UserID",
                table: "SSLCommerzValidatorResponse");

            migrationBuilder.DropColumn(
                name: "UserID",
                table: "Recepient");

            migrationBuilder.DropColumn(
                name: "UserID",
                table: "PaymentRecipients");

            migrationBuilder.DropColumn(
                name: "UserID",
                table: "Payment");

            migrationBuilder.DropColumn(
                name: "UserID",
                table: "DisbursePaymentMapping");

            migrationBuilder.DropColumn(
                name: "UserID",
                table: "Disburse");
        }
    }
}
