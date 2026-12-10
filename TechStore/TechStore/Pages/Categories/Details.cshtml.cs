using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TechStore.Data;
using TechStore.Models;

namespace TechStore.Pages.Categories;

public class DetailsModel : PageModel
{
    // контекст бази даних; його надає контейнер залежностей
    private readonly AppDbContext _db;

    public DetailsModel(AppDbContext db) => _db = db;

    // категорія разом зі своїми товарами; заповнюється в OnGetAsync
    public Category Category { get; private set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        // Include завантажує колекцію Products (жадібне завантаження); сторінка лише читає дані, тому AsNoTracking
        var category = await _db.Categories
            .Include(c => c.Products)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category == null) return NotFound();

        Category = category;
        return Page();
    }
}
