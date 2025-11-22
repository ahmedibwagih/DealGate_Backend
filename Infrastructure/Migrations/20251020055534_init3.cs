using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class init3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Users",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "LiveExchange",
                table: "Users");

            migrationBuilder.RenameTable(
                name: "Users",
                newName: "WF_Users");

            migrationBuilder.AddColumn<bool>(
                name: "IsActiveDirectory",
                table: "WF_Users",
                type: "bit",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_WF_Users",
                table: "WF_Users",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_WF_Users",
                table: "WF_Users");

            migrationBuilder.DropColumn(
                name: "IsActiveDirectory",
                table: "WF_Users");

            migrationBuilder.RenameTable(
                name: "WF_Users",
                newName: "Users");

            migrationBuilder.AddColumn<bool>(
                name: "LiveExchange",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Users",
                table: "Users",
                column: "UserId");
        }
    }
}
