using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Group2_FinalProject_API.Migrations
{
    /// <inheritdoc />
    public partial class AddEvanSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Members",
                columns: new[] { "Id", "Birthdate", "CollegeProgram", "FullName", "YearInProgram" },
                values: new object[,]
                {
                    { 5, new DateTime(2000, 7, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Information Technology", "Evan Bond", "Sophomore" },
                    { 6, new DateTime(2004, 9, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cybersecurity", "Jordan Lee", "Freshman" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 6);
        }
    }
}
