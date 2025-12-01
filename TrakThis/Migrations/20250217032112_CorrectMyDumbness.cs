using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TrakThis.Migrations
{
    /// <inheritdoc />
    public partial class CorrectMyDumbness : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ListItems_Users_OwnerId",
                table: "ListItems");

            migrationBuilder.DropIndex(
                name: "IX_ListItems_OwnerId",
                table: "ListItems");

            migrationBuilder.DropColumn(
                name: "DateAdded",
                table: "Lists");

            migrationBuilder.DropColumn(
                name: "OwnerId",
                table: "ListItems");

            migrationBuilder.AddColumn<int>(
                name: "OwnerId",
                table: "Lists",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Lists_OwnerId",
                table: "Lists",
                column: "OwnerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Lists_Users_OwnerId",
                table: "Lists",
                column: "OwnerId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Lists_Users_OwnerId",
                table: "Lists");

            migrationBuilder.DropIndex(
                name: "IX_Lists_OwnerId",
                table: "Lists");

            migrationBuilder.DropColumn(
                name: "OwnerId",
                table: "Lists");

            migrationBuilder.AddColumn<DateTime>(
                name: "DateAdded",
                table: "Lists",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OwnerId",
                table: "ListItems",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ListItems_OwnerId",
                table: "ListItems",
                column: "OwnerId");

            migrationBuilder.AddForeignKey(
                name: "FK_ListItems_Users_OwnerId",
                table: "ListItems",
                column: "OwnerId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
