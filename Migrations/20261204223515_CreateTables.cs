using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Group2_FinalProject_API.Migrations
{
    /// <inheritdoc />
    public partial class CreateTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Foods",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FavoriteMealOfTheDay = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MealDescription = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Calories = table.Column<int>(type: "int", nullable: false),
                    TasteRating = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Foods", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Hobbies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HobbyName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    HobbyCategory = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    HoursPerWeek = table.Column<int>(type: "int", nullable: false),
                    IsOutdoor = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hobbies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Members",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Birthdate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CollegeProgram = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    YearInProgram = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Members", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Movies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Genre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ReleaseYear = table.Column<int>(type: "int", nullable: false),
                    Director = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    YourRating = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Movies", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Foods",
                columns: new[] { "Id", "Calories", "FavoriteMealOfTheDay", "MealDescription", "TasteRating" },
                values: new object[,]
                {
                    { 1, 91, "Breakfast", "Scrambled Eggs", 3 },
                    { 2, 250, "Lunch", "Turkey Sandwich", 4 },
                    { 3, 140, "Dinner", "Steaks", 5 },
                    { 4, 400, "Lunch", "Peanut Butter & Jelly", 3 },
                    { 5, 520, "Dinner", "Burger", 4 },
                    { 6, 200, "Breakfast", "Cereal", 3 }
                });

            migrationBuilder.InsertData(
                table: "Hobbies",
                columns: new[] { "Id", "HobbyCategory", "HobbyName", "HoursPerWeek", "IsOutdoor" },
                values: new object[,]
                {
                    { 1, "Sports", "Basketball", 5, false },
                    { 2, "Gaming", "Video Games", 12, false },
                    { 3, "Sports", "Running", 5, true },
                    { 4, "Art", "Painting", 7, false },
                    { 5, "Sports", "Shooting", 1, true },
                    { 6, "Sports", "Hiking", 3, true }
                });

            migrationBuilder.InsertData(
                table: "Members",
                columns: new[] { "Id", "Birthdate", "CollegeProgram", "FullName", "YearInProgram" },
                values: new object[,]
                {
                    { 1, new DateTime(2001, 8, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Game Development and Simulation", "Ryan Griffin", "Junior" },
                    { 2, new DateTime(2006, 5, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Information Technology", "Brody Gehring", "Sophomore" },
                    { 3, new DateTime(2002, 2, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Software Development", "Billy Club", "Sophomore" },
                    { 4, new DateTime(2003, 3, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Information Technology", "Betty Clair", "Senior" }
                });

            migrationBuilder.InsertData(
                table: "Movies",
                columns: new[] { "Id", "Director", "Genre", "ReleaseYear", "Title", "YourRating" },
                values: new object[,]
                {
                    { 1, "Christopher Nolan", "Sci Fi", 2014, "Interstellar", 10 },
                    { 2, "James Gunn", "Super Hero", 2026, "Superman", 9 },
                    { 3, "Destin Daniel Cretton", "Super Hero", 2026, "Spider Man: Brand New Day", 8 },
                    { 4, "Christopher Nolan", "Action & Adventure", 2026, "The Odyssey", 9 },
                    { 5, "Curry Barker", "Horror", 2026, "Obsession", 8 },
                    { 6, "Phil Lord", "Sci Fi", 2026, "Project Hail Mary", 8 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Foods");

            migrationBuilder.DropTable(
                name: "Hobbies");

            migrationBuilder.DropTable(
                name: "Members");

            migrationBuilder.DropTable(
                name: "Movies");
        }
    }
}
