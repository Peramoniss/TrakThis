using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TrakThis.Migrations
{
    /// <inheritdoc />
    public partial class NewListsMehtod : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UserModelId",
                table: "Lists",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserModelId",
                table: "Lists");
        }
    }
}
