using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Oss.Zakat.Data.Migrations
{
    public partial class CalculatorModelMigration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Calculators",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Title = table.Column<int>(nullable: false),
                    FirstName = table.Column<string>(nullable: true),
                    LastName = table.Column<string>(nullable: true),
                    Email = table.Column<string>(nullable: true),
                    IsCalculated = table.Column<bool>(nullable: true),
                    CalCulated_Amount = table.Column<decimal>(nullable: true),
                    Cash = table.Column<decimal>(nullable: true),
                    Gold = table.Column<decimal>(nullable: true),
                    Silver = table.Column<decimal>(nullable: true),
                    Share = table.Column<decimal>(nullable: true),
                    Pension = table.Column<decimal>(nullable: true),
                    Debts = table.Column<decimal>(nullable: true),
                    BsAsset = table.Column<decimal>(nullable: true),
                    BLiabilities = table.Column<decimal>(nullable: true),
                    PLiabilities = table.Column<decimal>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Calculators", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CalculatorVM",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Title = table.Column<int>(nullable: false),
                    FirstName = table.Column<string>(nullable: true),
                    LastName = table.Column<string>(nullable: true),
                    Email = table.Column<string>(nullable: true),
                    IsCalculated = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CalculatorVM", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Calculators");

            migrationBuilder.DropTable(
                name: "CalculatorVM");
        }
    }
}
