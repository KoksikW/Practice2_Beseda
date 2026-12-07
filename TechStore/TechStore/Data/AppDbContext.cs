using Microsoft.EntityFrameworkCore;
using TechStore.Models;

namespace TechStore.Data;

// контекст бази даних: сеанс роботи з базою, відправна точка запитів і збереження змін
public class AppDbContext : DbContext
{
    // параметри (провайдер, рядок підключення) надходять із Program.cs через впровадження залежностей
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // таблиця категорій
    public DbSet<Category> Categories => Set<Category>();

    // таблиця товарів
    public DbSet<Product> Products => Set<Product>();

    // налаштування моделі засобами fluent api
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(entity =>
        {
            // довжина артикула потрібна для індексу: стовпець nvarchar(max) не може бути ключем індексу
            entity.Property(p => p.Sku).HasMaxLength(8);

            // унікальний індекс: два товари не можуть мати однаковий артикул
            entity.HasIndex(p => p.Sku).IsUnique();

            // зв'язок «один до багатьох»; Restrict забороняє видаляти категорію, у якій є товари
            entity.HasOne(p => p.Category)
                  .WithMany(c => c.Products)
                  .HasForeignKey(p => p.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // початкові дані потрапляють до бази разом із міграцією (методи HasData)
        modelBuilder.Entity<Category>().HasData(SeedData.Categories());
        modelBuilder.Entity<Product>().HasData(SeedData.Products());
    }
}
