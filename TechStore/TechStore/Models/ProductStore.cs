namespace TechStore.Models;

// статичне сховище товарів у пам'яті; після дня 6 його використовують лише сторінки Details, Create і Edit (у день 7 їх буде переписано на базу даних)
public static class ProductStore
{
    // допустимі назви категорій для списку у формі додавання
    public static readonly string[] Categories =
    {
        "Процесори", "Відеокарти", "Материнські плати", "Оперативна пам'ять",
        "Накопичувачі", "Монітори", "Периферія"
    };

    // список товарів; живе, доки працює застосунок, і спільний для всіх користувачів
    private static readonly List<Product> _items = new()
    {
        new() { Id = 1, Name = "AMD Ryzen 5 7600", Sku = "CPU-0001", CategoryName = "Процесори", Price = 8499m, Quantity = 14, Description = "6 ядер, 12 потоків, сокет AM5", AddedOn = new DateTime(2026, 9, 12) },
        new() { Id = 2, Name = "Intel Core i5-13400F", Sku = "CPU-0002", CategoryName = "Процесори", Price = 8199m, Quantity = 9, Description = "10 ядер, сокет LGA1700", AddedOn = new DateTime(2026, 9, 20) },
        new() { Id = 3, Name = "NVIDIA GeForce RTX 4060", Sku = "GPU-0001", CategoryName = "Відеокарти", Price = 15999m, Quantity = 3, Description = "8 ГБ GDDR6, для ігор у Full HD", AddedOn = new DateTime(2026, 10, 3) },
        new() { Id = 4, Name = "ASUS PRIME B650M-K", Sku = "MBO-0001", CategoryName = "Материнські плати", Price = 5799m, Quantity = 11, Description = "формат mATX, сокет AM5, DDR5", AddedOn = new DateTime(2026, 10, 15) },
        new() { Id = 5, Name = "Kingston Fury Beast 16 ГБ", Sku = "RAM-0001", CategoryName = "Оперативна пам'ять", Price = 2899m, Quantity = 32, Description = "DDR5, 5600 МГц, один модуль", AddedOn = new DateTime(2026, 10, 28) },
        new() { Id = 6, Name = "Samsung 980 1 ТБ", Sku = "SSD-0001", CategoryName = "Накопичувачі", Price = 3999m, Quantity = 18, Description = "SSD NVMe M.2, читання до 3500 МБ/с", AddedOn = new DateTime(2026, 11, 5) },
        new() { Id = 7, Name = "LG 27MP400", Sku = "MON-0001", CategoryName = "Монітори", Price = 6299m, Quantity = 4, Description = "27 дюймів, IPS, Full HD, 75 Гц", AddedOn = new DateTime(2026, 11, 14) },
        new() { Id = 8, Name = "Logitech G102", Sku = "MSE-0001", CategoryName = "Периферія", Price = 899.50m, Quantity = 25, Description = "ігрова миша, 8000 DPI", AddedOn = new DateTime(2026, 11, 22) },
        new() { Id = 9, Name = "Corsair K70 RGB Pro", Sku = "KBD-0001", CategoryName = "Периферія", Price = 5499m, Quantity = 7, Description = "механічна клавіатура з RGB-підсвічуванням", AddedOn = new DateTime(2026, 11, 26) },
        new() { Id = 10, Name = "Seagate Barracuda 2 ТБ", Sku = "HDD-0001", CategoryName = "Накопичувачі", Price = 2299m, Quantity = 2, Description = "жорсткий диск 3,5 дюйма, 7200 об/хв", AddedOn = new DateTime(2026, 11, 28) }
    };

    // усі товари; повертаємо лише для читання, щоб зовнішній код не змінював список напряму
    public static IReadOnlyList<Product> GetAll() => _items;

    // пошук товару за номером; null, якщо такого немає
    public static Product? Find(int id) => _items.FirstOrDefault(p => p.Id == id);

    // додає товар: призначає наступний вільний номер і дату додавання
    public static void Add(Product p)
    {
        p.Id = _items.Count == 0 ? 1 : _items.Max(x => x.Id) + 1;
        p.AddedOn = DateTime.Today;
        _items.Add(p);
    }

    // перевіряє, чи вже є товар із таким артикулом (без урахування регістру); exceptId виключає сам товар під час редагування
    public static bool SkuExists(string sku, int? exceptId = null) =>
        _items.Any(p => p.Id != exceptId && string.Equals(p.Sku, sku, StringComparison.OrdinalIgnoreCase));

    // оновлює поля наявного товару; дата додавання залишається незмінною
    public static void Update(Product updated)
    {
        var p = Find(updated.Id);
        if (p == null) return;

        p.Name = updated.Name;
        p.Sku = updated.Sku;
        p.CategoryName = updated.CategoryName;
        p.Price = updated.Price;
        p.Quantity = updated.Quantity;
        p.Description = updated.Description;
    }

    // видаляє товар за номером; true, якщо запис було знайдено і видалено
    public static bool Remove(int id) => _items.RemoveAll(p => p.Id == id) > 0;
}
