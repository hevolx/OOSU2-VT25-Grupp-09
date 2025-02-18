using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Datalayer.Migrations
{
    /// <inheritdoc />
    public partial class Migration3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Username",
                table: "Members",
                newName: "UserName");

            migrationBuilder.RenameColumn(
                name: "DateofBirth",
                table: "Members",
                newName: "DateOfBirth");

            migrationBuilder.RenameColumn(
                name: "Username",
                table: "Coaches",
                newName: "UserName");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UserName",
                table: "Members",
                newName: "Username");

            migrationBuilder.RenameColumn(
                name: "DateOfBirth",
                table: "Members",
                newName: "DateofBirth");

            migrationBuilder.RenameColumn(
                name: "UserName",
                table: "Coaches",
                newName: "Username");
        }
    }
}
