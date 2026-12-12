using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FrostBlock.Migrations
{
    /// <inheritdoc />
    public partial class RenameTablesToPacalCase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_focusSessions",
                table: "focusSessions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_blockedItems",
                table: "blockedItems");

            migrationBuilder.RenameTable(
                name: "focusSessions",
                newName: "FocusSessions");

            migrationBuilder.RenameTable(
                name: "blockedItems",
                newName: "BlockedItems");

            migrationBuilder.AddPrimaryKey(
                name: "PK_FocusSessions",
                table: "FocusSessions",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_BlockedItems",
                table: "BlockedItems",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_FocusSessions",
                table: "FocusSessions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_BlockedItems",
                table: "BlockedItems");

            migrationBuilder.RenameTable(
                name: "FocusSessions",
                newName: "focusSessions");

            migrationBuilder.RenameTable(
                name: "BlockedItems",
                newName: "blockedItems");

            migrationBuilder.AddPrimaryKey(
                name: "PK_focusSessions",
                table: "focusSessions",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_blockedItems",
                table: "blockedItems",
                column: "Id");
        }
    }
}
