using Microsoft.EntityFrameworkCore;
using TodoApp.Models;

namespace TodoApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<TodoItem> TodoItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TodoItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Description).HasMaxLength(1000);
                entity.Property(e => e.Priority).IsRequired().HasDefaultValue("Medium");
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("datetime('now')");
            });

            // Seed some initial data
            modelBuilder.Entity<TodoItem>().HasData(
                new TodoItem
                {
                    Id = 1,
                    Title = "Learn Razor Pages",
                    Description = "Study ASP.NET Core Razor Pages architecture and page models.",
                    Priority = "High",
                    IsCompleted = false,
                    CreatedAt = new DateTime(2026, 7, 1, 9, 0, 0, DateTimeKind.Utc)
                },
                new TodoItem
                {
                    Id = 2,
                    Title = "Set up Entity Framework Core",
                    Description = "Configure EF Core with SQLite and create initial migrations.",
                    Priority = "High",
                    IsCompleted = true,
                    CompletedAt = new DateTime(2026, 7, 2, 14, 0, 0, DateTimeKind.Utc),
                    CreatedAt = new DateTime(2026, 7, 1, 10, 0, 0, DateTimeKind.Utc)
                },
                new TodoItem
                {
                    Id = 3,
                    Title = "Build CRUD operations",
                    Description = "Implement Create, Read, Update, Delete for TodoItems.",
                    Priority = "Medium",
                    IsCompleted = false,
                    CreatedAt = new DateTime(2026, 7, 3, 8, 0, 0, DateTimeKind.Utc)
                },
                new TodoItem
                {
                    Id = 4,
                    Title = "Style the UI with Bootstrap",
                    Description = "Add Bootstrap 5 cards, badges, and responsive layout.",
                    Priority = "Low",
                    IsCompleted = false,
                    CreatedAt = new DateTime(2026, 7, 4, 11, 0, 0, DateTimeKind.Utc)
                }
            );
        }
    }
}
