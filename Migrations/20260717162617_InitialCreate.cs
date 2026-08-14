using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 

namespace TodoApp.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TodoItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    IsCompleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false, defaultValueSql: "datetime('now')"),
                    CompletedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Priority = table.Column<string>(type: "TEXT", nullable: false, defaultValue: "Medium")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TodoItems", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "TodoItems",
                columns: new[] { "Id", "CompletedAt", "CreatedAt", "Description", "IsCompleted", "Priority", "Title" },
                values: new object[,]
                {
                    { 1, null, new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Utc), "Study ASP.NET Core Razor Pages architecture and page models.", false, "High", "Learn Razor Pages" },
                    { 2, new DateTime(2026, 7, 2, 14, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 7, 1, 10, 0, 0, 0, DateTimeKind.Utc), "Configure EF Core with SQLite and create initial migrations.", true, "High", "Set up Entity Framework Core" },
                    { 3, null, new DateTime(2026, 7, 3, 8, 0, 0, 0, DateTimeKind.Utc), "Implement Create, Read, Update, Delete for TodoItems.", false, "Medium", "Build CRUD operations" },
                    { 4, null, new DateTime(2026, 7, 4, 11, 0, 0, 0, DateTimeKind.Utc), "Add Bootstrap 5 cards, badges, and responsive layout.", false, "Low", "Style the UI with Bootstrap" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TodoItems");
        }
    }
}
