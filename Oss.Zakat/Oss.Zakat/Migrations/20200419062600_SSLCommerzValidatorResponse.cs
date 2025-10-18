using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Oss.Zakat.Data.Migrations
{
    public partial class SSLCommerzValidatorResponse : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "AspNetUserTokens",
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 128);

            migrationBuilder.AlterColumn<string>(
                name: "LoginProvider",
                table: "AspNetUserTokens",
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 128);

            migrationBuilder.AlterColumn<string>(
                name: "ProviderKey",
                table: "AspNetUserLogins",
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 128);

            migrationBuilder.AlterColumn<string>(
                name: "LoginProvider",
                table: "AspNetUserLogins",
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 128);

            migrationBuilder.CreateTable(
                name: "SSLCommerzValidatorResponse",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    status = table.Column<string>(nullable: true),
                    tran_date = table.Column<string>(nullable: true),
                    tran_id = table.Column<string>(nullable: true),
                    val_id = table.Column<string>(nullable: true),
                    amount = table.Column<string>(nullable: true),
                    store_amount = table.Column<string>(nullable: true),
                    currency = table.Column<string>(nullable: true),
                    bank_tran_id = table.Column<string>(nullable: true),
                    card_type = table.Column<string>(nullable: true),
                    card_no = table.Column<string>(nullable: true),
                    card_issuer = table.Column<string>(nullable: true),
                    card_brand = table.Column<string>(nullable: true),
                    card_issuer_country = table.Column<string>(nullable: true),
                    card_issuer_country_code = table.Column<string>(nullable: true),
                    currency_type = table.Column<string>(nullable: true),
                    currency_amount = table.Column<string>(nullable: true),
                    currency_rate = table.Column<string>(nullable: true),
                    base_fair = table.Column<string>(nullable: true),
                    value_a = table.Column<string>(nullable: true),
                    value_b = table.Column<string>(nullable: true),
                    value_c = table.Column<string>(nullable: true),
                    value_d = table.Column<string>(nullable: true),
                    emi_instalment = table.Column<string>(nullable: true),
                    emi_amount = table.Column<string>(nullable: true),
                    emi_description = table.Column<string>(nullable: true),
                    emi_issuer = table.Column<string>(nullable: true),
                    account_details = table.Column<string>(nullable: true),
                    risk_title = table.Column<string>(nullable: true),
                    risk_level = table.Column<string>(nullable: true),
                    APIConnect = table.Column<string>(nullable: true),
                    validated_on = table.Column<string>(nullable: true),
                    gw_version = table.Column<string>(nullable: true),
                    token_key = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SSLCommerzValidatorResponse", x => x.ID);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SSLCommerzValidatorResponse");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "AspNetUserTokens",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string));

            migrationBuilder.AlterColumn<string>(
                name: "LoginProvider",
                table: "AspNetUserTokens",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string));

            migrationBuilder.AlterColumn<string>(
                name: "ProviderKey",
                table: "AspNetUserLogins",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string));

            migrationBuilder.AlterColumn<string>(
                name: "LoginProvider",
                table: "AspNetUserLogins",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string));
        }
    }
}
