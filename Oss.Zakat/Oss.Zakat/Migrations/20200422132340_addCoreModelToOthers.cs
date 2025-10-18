using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Oss.Zakat.Data.Migrations
{
    public partial class addCoreModelToOthers : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Id",
                table: "success_Stories",
                newName: "ID");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Programs",
                newName: "ID");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Notice_Infos",
                newName: "ID");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Hadith_Classes",
                newName: "ID");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Abouts",
                newName: "ID");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "about_Zakats",
                newName: "ID");

            migrationBuilder.AddColumn<bool>(
                name: "Active",
                table: "success_Stories",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DBDateTime",
                table: "success_Stories",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "DBUser",
                table: "success_Stories",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserID",
                table: "success_Stories",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Active",
                table: "Programs",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DBDateTime",
                table: "Programs",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "DBUser",
                table: "Programs",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserID",
                table: "Programs",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Active",
                table: "Notice_Infos",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DBDateTime",
                table: "Notice_Infos",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "DBUser",
                table: "Notice_Infos",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserID",
                table: "Notice_Infos",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Active",
                table: "Hadith_Classes",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DBDateTime",
                table: "Hadith_Classes",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "DBUser",
                table: "Hadith_Classes",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserID",
                table: "Hadith_Classes",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Active",
                table: "Abouts",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DBDateTime",
                table: "Abouts",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "DBUser",
                table: "Abouts",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserID",
                table: "Abouts",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Active",
                table: "about_Zakats",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DBDateTime",
                table: "about_Zakats",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "DBUser",
                table: "about_Zakats",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserID",
                table: "about_Zakats",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Active",
                table: "success_Stories");

            migrationBuilder.DropColumn(
                name: "DBDateTime",
                table: "success_Stories");

            migrationBuilder.DropColumn(
                name: "DBUser",
                table: "success_Stories");

            migrationBuilder.DropColumn(
                name: "UserID",
                table: "success_Stories");

            migrationBuilder.DropColumn(
                name: "Active",
                table: "Programs");

            migrationBuilder.DropColumn(
                name: "DBDateTime",
                table: "Programs");

            migrationBuilder.DropColumn(
                name: "DBUser",
                table: "Programs");

            migrationBuilder.DropColumn(
                name: "UserID",
                table: "Programs");

            migrationBuilder.DropColumn(
                name: "Active",
                table: "Notice_Infos");

            migrationBuilder.DropColumn(
                name: "DBDateTime",
                table: "Notice_Infos");

            migrationBuilder.DropColumn(
                name: "DBUser",
                table: "Notice_Infos");

            migrationBuilder.DropColumn(
                name: "UserID",
                table: "Notice_Infos");

            migrationBuilder.DropColumn(
                name: "Active",
                table: "Hadith_Classes");

            migrationBuilder.DropColumn(
                name: "DBDateTime",
                table: "Hadith_Classes");

            migrationBuilder.DropColumn(
                name: "DBUser",
                table: "Hadith_Classes");

            migrationBuilder.DropColumn(
                name: "UserID",
                table: "Hadith_Classes");

            migrationBuilder.DropColumn(
                name: "Active",
                table: "Abouts");

            migrationBuilder.DropColumn(
                name: "DBDateTime",
                table: "Abouts");

            migrationBuilder.DropColumn(
                name: "DBUser",
                table: "Abouts");

            migrationBuilder.DropColumn(
                name: "UserID",
                table: "Abouts");

            migrationBuilder.DropColumn(
                name: "Active",
                table: "about_Zakats");

            migrationBuilder.DropColumn(
                name: "DBDateTime",
                table: "about_Zakats");

            migrationBuilder.DropColumn(
                name: "DBUser",
                table: "about_Zakats");

            migrationBuilder.DropColumn(
                name: "UserID",
                table: "about_Zakats");

            migrationBuilder.RenameColumn(
                name: "ID",
                table: "success_Stories",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "ID",
                table: "Programs",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "ID",
                table: "Notice_Infos",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "ID",
                table: "Hadith_Classes",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "ID",
                table: "Abouts",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "ID",
                table: "about_Zakats",
                newName: "Id");
        }
    }
}
