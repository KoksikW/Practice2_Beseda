using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TechStore.Data;

namespace TechStore.Pages.Categories;

public class IndexModel : PageModel
{
    // контекст бази даних із контейнера залежностей
    private readonly AppDbContext _db;

    public IndexModel(AppDbContext db) => _db = db;

    // рядок таблиці: категорія і кількість її товарів
    public record CategoryRow(int Id, string Name, string? Description, int ProductCount);

    public List<CategoryRow> Rows { get; private set; } = new();

    public async Task OnGetAsync()
    {
        // Select із c.Products.Count ef core перетворює на один sql-запит із підзапитом count
        Rows = await _db.Categories
            .OrderBy(c => c.Name)
            .Select(c => new CategoryRow(c.Id, c.Name, c.Description, c.Products.Count))
            .ToListAsync();
    }
}
