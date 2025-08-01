using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DiaryApp.Migrations
{
    /// <inheritdoc />
    public partial class AddedSeedingDataDiaryEntry : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "DiaryEntries",
                columns: new[] { "Id", "Content", "Created", "Title" },
                values: new object[,]
                {
                    { 1, "With Joe", new DateTime(2025, 7, 24, 0, 1, 39, 479, DateTimeKind.Local).AddTicks(6069), "Went hiking" },
                    { 2, "With Jane", new DateTime(2025, 7, 24, 0, 1, 39, 479, DateTimeKind.Local).AddTicks(6071), "Went to the beach" },
                    { 3, "With Sam", new DateTime(2025, 7, 24, 0, 1, 39, 479, DateTimeKind.Local).AddTicks(6073), "Went to the movies" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "DiaryEntries",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "DiaryEntries",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "DiaryEntries",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
