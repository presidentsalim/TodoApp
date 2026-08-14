using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TodoApp.Data;

#nullable disable

namespace TodoApp.Migrations
{
    [DbContext(typeof(AppDbContext))]
    [Migration("20260717162617_InitialCreate")]
    partial class InitialCreate
    {
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder.HasAnnotation("ProductVersion", "8.0.26");

            modelBuilder.Entity("TodoApp.Models.TodoItem", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("INTEGER");

                    b.Property<DateTime?>("CompletedAt")
                        .HasColumnType("TEXT");

                    b.Property<DateTime>("CreatedAt")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("TEXT")
                        .HasDefaultValueSql("datetime('now')");

                    b.Property<string>("Description")
                        .HasMaxLength(1000)
                        .HasColumnType("TEXT");

                    b.Property<bool>("IsCompleted")
                        .HasColumnType("INTEGER");

                    b.Property<string>("Priority")
                        .IsRequired()
                        .ValueGeneratedOnAdd()
                        .HasColumnType("TEXT")
                        .HasDefaultValue("Medium");

                    b.Property<string>("Title")
                        .IsRequired()
                        .HasMaxLength(200)
                        .HasColumnType("TEXT");

                    b.HasKey("Id");

                    b.ToTable("TodoItems");

                    b.HasData(
                        new
                        {
                            Id = 1,
                            CreatedAt = new DateTime(2026, 7, 1, 9, 0, 0, 0, DateTimeKind.Utc),
                            Description = "Study ASP.NET Core Razor Pages architecture and page models.",
                            IsCompleted = false,
                            Priority = "High",
                            Title = "Learn Razor Pages"
                        },
                        new
                        {
                            Id = 2,
                            CompletedAt = new DateTime(2026, 7, 2, 14, 0, 0, 0, DateTimeKind.Utc),
                            CreatedAt = new DateTime(2026, 7, 1, 10, 0, 0, 0, DateTimeKind.Utc),
                            Description = "Configure EF Core with SQLite and create initial migrations.",
                            IsCompleted = true,
                            Priority = "High",
                            Title = "Set up Entity Framework Core"
                        },
                        new
                        {
                            Id = 3,
                            CreatedAt = new DateTime(2026, 7, 3, 8, 0, 0, 0, DateTimeKind.Utc),
                            Description = "Implement Create, Read, Update, Delete for TodoItems.",
                            IsCompleted = false,
                            Priority = "Medium",
                            Title = "Build CRUD operations"
                        },
                        new
                        {
                            Id = 4,
                            CreatedAt = new DateTime(2026, 7, 4, 11, 0, 0, 0, DateTimeKind.Utc),
                            Description = "Add Bootstrap 5 cards, badges, and responsive layout.",
                            IsCompleted = false,
                            Priority = "Low",
                            Title = "Style the UI with Bootstrap"
                        });
                });
#pragma warning restore 612, 618
        }
    }
}
