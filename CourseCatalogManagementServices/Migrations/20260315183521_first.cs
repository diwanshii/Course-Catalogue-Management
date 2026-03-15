using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CourseCatalogManagementServices.Migrations
{
    /// <inheritdoc />
    public partial class first : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Courses",
                columns: table => new
                {
                    CourseID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CourseTitle = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    CourseDescription = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CourseCategory = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Instructor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Capacity = table.Column<int>(type: "int", nullable: false),
                    CourseTag = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Courses", x => x.CourseID);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordHashed = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserID);
                });

            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "CourseID", "Capacity", "CourseCategory", "CourseDescription", "CourseTag", "CourseTitle", "EndDate", "Instructor", "StartDate" },
                values: new object[,]
                {
                    { 1, 20, "Programming", "Introduction to C# programming and .NET basics", "Beginner", "C# Fundamentals", new DateTime(2025, 4, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "John Smith", new DateOnly(2025, 4, 1) },
                    { 2, 25, "Web Development", "Build web apps using ASP.NET Core MVC framework", "Intermediate", "ASP.NET Core MVC", new DateTime(2025, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Emily Johnson", new DateOnly(2025, 5, 10) },
                    { 3, 15, "Database", "Learn ORM concepts using EF Core", "Backend", "Entity Framework Core", new DateTime(2025, 7, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Michael Brown", new DateOnly(2025, 6, 5) },
                    { 4, 30, "Frontend", "Learn fundamentals of JavaScript programming", "Beginner", "JavaScript Basics", new DateTime(2025, 7, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sarah Davis", new DateOnly(2025, 7, 1) },
                    { 5, 18, "Database", "Database querying and optimization using SQL", "SQL", "SQL for Developers", new DateTime(2025, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "David Wilson", new DateOnly(2025, 8, 15) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Courses");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
