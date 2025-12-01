using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TrakThis.Migrations
{
    /// <inheritdoc />
    public partial class ComplexItems : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImageFilePath",
                table: "ListItems",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PositionInList",
                table: "ListItems",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Rating",
                table: "ListItems",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Timestamp",
                table: "ListItems",
                type: "timestamp with time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageFilePath",
                table: "ListItems");

            migrationBuilder.DropColumn(
                name: "PositionInList",
                table: "ListItems");

            migrationBuilder.DropColumn(
                name: "Rating",
                table: "ListItems");

            migrationBuilder.DropColumn(
                name: "Timestamp",
                table: "ListItems");
        }
    }
}
