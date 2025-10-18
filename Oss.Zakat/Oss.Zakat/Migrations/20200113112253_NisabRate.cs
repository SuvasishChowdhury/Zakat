using Microsoft.EntityFrameworkCore.Migrations;

namespace Oss.Zakat.Data.Migrations
{
    public partial class NisabRate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "NisabRate",
                table: "NisabValue",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NisabRate",
                table: "NisabValue");
        }
    }
}
