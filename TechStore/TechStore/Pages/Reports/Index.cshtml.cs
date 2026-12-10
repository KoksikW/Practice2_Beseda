using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TechStore.Data;

namespace TechStore.Pages.Reports;

// рядок статистики: категорія, кількість товарів, середня ціна, сумарна кількість на складі
public record CategoryStat(string Category, int Count, decimal AvgPrice, int TotalQuantity);

public class IndexModel : PageModel
{
    // контекст бази даних; його надає контейнер залежностей
    private readonly AppDbContext _db;

    public IndexModel(AppDbContext db) => _db = db;

    // результат для таблиці
    public List<CategoryStat> Stats { get; private set; } = new();

    public async Task OnGetAsync()
    {
        // групування й агрегати виконує база даних: один запит GROUP BY за ключем категорії
        var groups = await _db.Products
            .AsNoTracking()
            .GroupBy(p => p.CategoryId)
            .Select(g => new
            {
                CategoryId = g.Key,
                Count = g.Count(),
                AvgPrice = g.Average(p => p.Price),
                TotalQuantity = g.Sum(p => p.Quantity)
            })
            .ToListAsync();

        var categories = await _db.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync();

        // у результат потрапляє кожна категорія, зокрема й без товарів (для неї значення нульові)
        Stats = categories.Select(c =>
        {
            var g = groups.FirstOrDefault(x => x.CategoryId == c.Id);
            return new CategoryStat(c.Name, g?.Count ?? 0, g?.AvgPrice ?? 0, g?.TotalQuantity ?? 0);
        }).ToList();
    }
}
