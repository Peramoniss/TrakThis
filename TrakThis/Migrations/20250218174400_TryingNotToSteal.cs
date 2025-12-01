using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TrakThis.Migrations
{
    /// <inheritdoc />
    public partial class TryingNotToSteal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "passwordConfirm",
                table: "Users");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "passwordConfirm",
                table: "Users",
                type: "text",
                nullable: false,
                defaultValue: "");
        }
    }
}
