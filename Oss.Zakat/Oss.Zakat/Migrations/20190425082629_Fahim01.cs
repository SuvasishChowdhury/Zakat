using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Oss.Zakat.Data.Migrations
{
    public partial class Fahim01 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Payment",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Active = table.Column<bool>(nullable: false),
                    DBUser = table.Column<string>(nullable: true),
                    DBDateTime = table.Column<DateTime>(nullable: false),
                    SenderName = table.Column<string>(nullable: true),
                    SenderPhone = table.Column<string>(nullable: true),
                    PaymentDate = table.Column<DateTime>(nullable: false),
                    PaymentMethod = table.Column<int>(nullable: false),
                    PaymentAmount = table.Column<double>(nullable: false),
                    Note = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payment", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Recepient",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Active = table.Column<bool>(nullable: false),
                    DBUser = table.Column<string>(nullable: true),
                    DBDateTime = table.Column<DateTime>(nullable: false),
                    Name = table.Column<string>(nullable: false),
                    Phone = table.Column<string>(maxLength: 14, nullable: false),
                    Address = table.Column<string>(nullable: false),
                    Email = table.Column<string>(nullable: true),
                    OrganizationName = table.Column<string>(nullable: true),
                    RefName = table.Column<string>(nullable: true),
                    RecepientType = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recepient", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "PaymentRecipients",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Active = table.Column<bool>(nullable: false),
                    DBUser = table.Column<string>(nullable: true),
                    DBDateTime = table.Column<DateTime>(nullable: false),
                    PaymentId = table.Column<int>(nullable: false),
                    RecepientType = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentRecipients", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PaymentRecipients_Payment_PaymentId",
                        column: x => x.PaymentId,
                        principalTable: "Payment",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Disburse",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Active = table.Column<bool>(nullable: false),
                    DBUser = table.Column<string>(nullable: true),
                    DBDateTime = table.Column<DateTime>(nullable: false),
                    DisburseDate = table.Column<DateTime>(nullable: false),
                    DisburseMethod = table.Column<int>(nullable: false),
                    DisburseAmount = table.Column<double>(nullable: false),
                    Note = table.Column<string>(nullable: true),
                    RecepientType = table.Column<int>(nullable: false),
                    RecepientId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Disburse", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Disburse_Recepient_RecepientId",
                        column: x => x.RecepientId,
                        principalTable: "Recepient",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DisbursePaymentMapping",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Active = table.Column<bool>(nullable: false),
                    DBUser = table.Column<string>(nullable: true),
                    DBDateTime = table.Column<DateTime>(nullable: false),
                    PaymentId = table.Column<int>(nullable: false),
                    DisburseId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DisbursePaymentMapping", x => x.ID);
                    table.ForeignKey(
                        name: "FK_DisbursePaymentMapping_Disburse_DisburseId",
                        column: x => x.DisburseId,
                        principalTable: "Disburse",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DisbursePaymentMapping_Payment_PaymentId",
                        column: x => x.PaymentId,
                        principalTable: "Payment",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Disburse_RecepientId",
                table: "Disburse",
                column: "RecepientId");

            migrationBuilder.CreateIndex(
                name: "IX_DisbursePaymentMapping_DisburseId",
                table: "DisbursePaymentMapping",
                column: "DisburseId");

            migrationBuilder.CreateIndex(
                name: "IX_DisbursePaymentMapping_PaymentId",
                table: "DisbursePaymentMapping",
                column: "PaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentRecipients_PaymentId",
                table: "PaymentRecipients",
                column: "PaymentId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DisbursePaymentMapping");

            migrationBuilder.DropTable(
                name: "PaymentRecipients");

            migrationBuilder.DropTable(
                name: "Disburse");

            migrationBuilder.DropTable(
                name: "Payment");

            migrationBuilder.DropTable(
                name: "Recepient");
        }
    }
}
