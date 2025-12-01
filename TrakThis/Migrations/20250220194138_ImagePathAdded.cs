using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace TrakThis.Migrations
{
    /// <inheritdoc />
    public partial class ImagePathAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ListItems_Lists_Id",
                table: "ListItems");

            migrationBuilder.AddColumn<string>(
                name: "ImageFilePath",
                table: "Lists",
                type: "text",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "ListItems",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AddColumn<int>(
                name: "OwningListId",
                table: "ListItems",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ListItems_OwningListId",
                table: "ListItems",
                column: "OwningListId");

            migrationBuilder.AddForeignKey(
                name: "FK_ListItems_Lists_OwningListId",
                table: "ListItems",
                column: "OwningListId",
                principalTable: "Lists",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ListItems_Lists_OwningListId",
                table: "ListItems");

            migrationBuilder.DropIndex(
                name: "IX_ListItems_OwningListId",
                table: "ListItems");

            migrationBuilder.DropColumn(
                name: "ImageFilePath",
                table: "Lists");

            migrationBuilder.DropColumn(
                name: "OwningListId",
                table: "ListItems");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "ListItems",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer")
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AddForeignKey(
                name: "FK_ListItems_Lists_Id",
                table: "ListItems",
                column: "Id",
                principalTable: "Lists",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
