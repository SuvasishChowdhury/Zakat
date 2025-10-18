using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Oss.Zakat.Data.Migrations
{
    public partial class nisab_entity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Calculators");

            migrationBuilder.DropTable(
                name: "CalculatorVM");

            migrationBuilder.CreateTable(
                name: "NisabValue",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    NisabAmount = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NisabValue", x => x.ID);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "NisabValue");

            migrationBuilder.CreateTable(
                name: "Calculators",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    BLiabilities = table.Column<decimal>(nullable: true),
                    BsAsset = table.Column<decimal>(nullable: true),
                    CalCulated_Amount = table.Column<decimal>(nullable: true),
                    Cash = table.Column<decimal>(nullable: true),
                    Debts = table.Column<decimal>(nullable: true),
                    Email = table.Column<string>(nullable: true),
                    FirstName = table.Column<string>(nullable: true),
                    Gold = table.Column<decimal>(nullable: true),
                    IsCalculated = table.Column<bool>(nullable: true),
                    LastName = table.Column<string>(nullable: true),
                    PLiabilities = table.Column<decimal>(nullable: true),
                    Pension = table.Column<decimal>(nullable: true),
                    Share = table.Column<decimal>(nullable: true),
                    Silver = table.Column<decimal>(nullable: true),
                    Title = table.Column<int>(nullable: false)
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
                    Email = table.Column<string>(nullable: true),
                    FirstName = table.Column<string>(nullable: true),
                    IsCalculated = table.Column<bool>(nullable: false),
                    LastName = table.Column<string>(nullable: true),
                    Title = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CalculatorVM", x => x.Id);
                });
        }
    }
}
