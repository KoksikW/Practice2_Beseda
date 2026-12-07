using TechStore.Models;

namespace TechStore.Data;

// ініціалізатор тестових даних: заповнює порожню базу під час запуску застосунку
public static class DbInitializer
{
    public static void Seed(AppDbContext db)
    {
        // дані вже є (наприклад, додані міграцією через HasData), нічого робити не потрібно
        if (db.Categories.Any() || db.Products.Any()) return;

        // категорії додаємо без Id: ключі видасть база (стовпець IDENTITY), а явні значення Id із SeedData для цього не підходять
        var categories = SeedData.Categories()
            .Select(c => new Category { Name = c.Name, Description = c.Description })
            .ToList();
        db.Categories.AddRange(categories);
        db.SaveChanges();

        // у SeedData категорії мають ключі 1, 2, 3... за порядком, тому нову категорію знаходимо за індексом ключа - 1
        var products = SeedData.Products()
            .Select(p => new Product
            {
                Name = p.Name,
                Sku = p.Sku,
                CategoryId = categories[p.CategoryId - 1].Id,
                Price = p.Price,
                Quantity = p.Quantity,
                Description = p.Description,
                AddedOn = p.AddedOn
            })
            .ToList();
        db.Products.AddRange(products);
        db.SaveChanges();
    }
}
