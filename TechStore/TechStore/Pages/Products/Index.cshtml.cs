using Microsoft.AspNetCore.Mvc.RazorPages;
using TechStore.Models;

namespace TechStore.Pages.Products;

public class IndexModel : PageModel
{
    // список товарів для відображення; заповнюється в обробнику OnGet
    public List<Product> ProductList { get; private set; } = new();

    // поточне подання: "table" або "cards"
    public string ViewMode { get; private set; } = "table";

    // підсумки, обчислені засобами linq
    public int TotalQuantity { get; private set; }
    public decimal AveragePrice { get; private set; }
    public decimal StockValue { get; private set; }

    // параметр view з рядка запиту перемикає подання, параметр empty=true показує порожній список
    public void OnGet(string? view, bool empty = false)
    {
        // будь-яке значення, крім "cards", означає таблицю
        ViewMode = view == "cards" ? "cards" : "table";

        if (!empty)
        {
            // тестові дані в пам'яті (до підключення бази даних)
            ProductList = new List<Product>
            {
                new() { Id = 1, Name = "AMD Ryzen 5 7600", CategoryName = "Процесори", Price = 8499m, Quantity = 14, Description = "6 ядер, 12 потоків, сокет AM5", AddedOn = new DateTime(2026, 9, 12) },
                new() { Id = 2, Name = "Intel Core i5-13400F", CategoryName = "Процесори", Price = 8199m, Quantity = 9, Description = "10 ядер, сокет LGA1700", AddedOn = new DateTime(2026, 9, 20) },
                new() { Id = 3, Name = "NVIDIA GeForce RTX 4060", CategoryName = "Відеокарти", Price = 15999m, Quantity = 3, Description = "8 ГБ GDDR6, для ігор у Full HD", AddedOn = new DateTime(2026, 10, 3) },
                new() { Id = 4, Name = "ASUS PRIME B650M-K", CategoryName = "Материнські плати", Price = 5799m, Quantity = 11, Description = "формат mATX, сокет AM5, DDR5", AddedOn = new DateTime(2026, 10, 15) },
                new() { Id = 5, Name = "Kingston Fury Beast 16 ГБ", CategoryName = "Оперативна пам'ять", Price = 2899m, Quantity = 32, Description = "DDR5, 5600 МГц, один модуль", AddedOn = new DateTime(2026, 10, 28) },
                new() { Id = 6, Name = "Samsung 980 1 ТБ", CategoryName = "Накопичувачі", Price = 3999m, Quantity = 18, Description = "SSD NVMe M.2, читання до 3500 МБ/с", AddedOn = new DateTime(2026, 11, 5) },
                new() { Id = 7, Name = "LG 27MP400", CategoryName = "Монітори", Price = 6299m, Quantity = 4, Description = "27 дюймів, IPS, Full HD, 75 Гц", AddedOn = new DateTime(2026, 11, 14) },
                new() { Id = 8, Name = "Logitech G102", CategoryName = "Периферія", Price = 899.50m, Quantity = 25, Description = "ігрова миша, 8000 DPI", AddedOn = new DateTime(2026, 11, 22) }
            };
        }

        // підсумки обчислюємо лише для непорожнього списку (Average для порожнього кидає виняток)
        if (ProductList.Any())
        {
            TotalQuantity = ProductList.Sum(p => p.Quantity);
            AveragePrice = ProductList.Average(p => p.Price);
            StockValue = ProductList.Sum(p => p.Price * p.Quantity);
        }
    }
}
