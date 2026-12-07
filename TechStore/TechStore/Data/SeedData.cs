using TechStore.Models;

namespace TechStore.Data;

// тестові дані: один набір використовують і HasData у контексті, і ініціалізатор DbInitializer
public static class SeedData
{
    // довідкова сутність: 7 категорій; ключі задано явно, бо HasData цього вимагає
    public static Category[] Categories() => new[]
    {
        new Category { Id = 1, Name = "Процесори", Description = "Центральні процесори для настільних комп'ютерів" },
        new Category { Id = 2, Name = "Відеокарти", Description = "Дискретні графічні адаптери" },
        new Category { Id = 3, Name = "Материнські плати", Description = "Системні плати різних форматів і сокетів" },
        new Category { Id = 4, Name = "Оперативна пам'ять", Description = "Модулі пам'яті DDR4 і DDR5" },
        new Category { Id = 5, Name = "Накопичувачі", Description = "SSD та жорсткі диски" },
        new Category { Id = 6, Name = "Монітори", Description = "Монітори для роботи та ігор" },
        new Category { Id = 7, Name = "Периферія", Description = "Миші, клавіатури та інші пристрої введення" }
    };

    // основна сутність: 10 товарів; дати задано сталими значеннями, бо DateTime.Now у HasData давав би нову міграцію після кожної зміни часу
    public static Product[] Products() => new[]
    {
        new Product { Id = 1, Name = "AMD Ryzen 5 7600", Sku = "CPU-0001", CategoryId = 1, Price = 8499m, Quantity = 14, Description = "6 ядер, 12 потоків, сокет AM5", AddedOn = new DateTime(2026, 9, 12) },
        new Product { Id = 2, Name = "Intel Core i5-13400F", Sku = "CPU-0002", CategoryId = 1, Price = 8199m, Quantity = 9, Description = "10 ядер, сокет LGA1700", AddedOn = new DateTime(2026, 9, 20) },
        new Product { Id = 3, Name = "NVIDIA GeForce RTX 4060", Sku = "GPU-0001", CategoryId = 2, Price = 15999m, Quantity = 3, Description = "8 ГБ GDDR6, для ігор у Full HD", AddedOn = new DateTime(2026, 10, 3) },
        new Product { Id = 4, Name = "ASUS PRIME B650M-K", Sku = "MBO-0001", CategoryId = 3, Price = 5799m, Quantity = 11, Description = "формат mATX, сокет AM5, DDR5", AddedOn = new DateTime(2026, 10, 15) },
        new Product { Id = 5, Name = "Kingston Fury Beast 16 ГБ", Sku = "RAM-0001", CategoryId = 4, Price = 2899m, Quantity = 32, Description = "DDR5, 5600 МГц, один модуль", AddedOn = new DateTime(2026, 10, 28) },
        new Product { Id = 6, Name = "Samsung 980 1 ТБ", Sku = "SSD-0001", CategoryId = 5, Price = 3999m, Quantity = 18, Description = "SSD NVMe M.2, читання до 3500 МБ/с", AddedOn = new DateTime(2026, 11, 5) },
        new Product { Id = 7, Name = "LG 27MP400", Sku = "MON-0001", CategoryId = 6, Price = 6299m, Quantity = 4, Description = "27 дюймів, IPS, Full HD, 75 Гц", AddedOn = new DateTime(2026, 11, 14) },
        new Product { Id = 8, Name = "Logitech G102", Sku = "MSE-0001", CategoryId = 7, Price = 899.50m, Quantity = 25, Description = "ігрова миша, 8000 DPI", AddedOn = new DateTime(2026, 11, 22) },
        new Product { Id = 9, Name = "Corsair K70 RGB Pro", Sku = "KBD-0001", CategoryId = 7, Price = 5499m, Quantity = 7, Description = "механічна клавіатура з RGB-підсвічуванням", AddedOn = new DateTime(2026, 11, 26) },
        new Product { Id = 10, Name = "Seagate Barracuda 2 ТБ", Sku = "HDD-0001", CategoryId = 5, Price = 2299m, Quantity = 2, Description = "жорсткий диск 3,5 дюйма, 7200 об/хв", AddedOn = new DateTime(2026, 11, 28) }
    };
}
