using Microsoft.EntityFrameworkCore.Migrations;

namespace Oss.Zakat.Data.Migrations
{
    public partial class extendedHeadingTitle : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Heading",
                table: "Hadith_Classes",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Heading",
                table: "about_Zakats",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Heading",
                table: "Hadith_Classes");

            migrationBuilder.DropColumn(
                name: "Heading",
                table: "about_Zakats");
        }
    }
}
