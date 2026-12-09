using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TechStore.Data;
using TechStore.Models;

namespace TechStore.Pages.Categories;

public class EditModel : PageModel
{
    // контекст бази даних; його надає контейнер залежностей
    private readonly AppDbContext _db;

    public EditModel(AppDbContext db) => _db = db;

    // категорія для форми; [BindProperty] заповнює її з полів форми
    [BindProperty]
    public Category Category { get; set; } = new();

    // get-запит: знаходимо категорію за номером із маршруту
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var category = await _db.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
        if (category == null) return NotFound();

        Category = category;
        return Page();
    }

    // post-запит: захист від overposting – прив'язуємо лише назву й опис до завантаженого запису
    public async Task<IActionResult> OnPostAsync(int id)
    {
        var category = await _db.Categories.FirstOrDefaultAsync(c => c.Id == id);
        if (category == null) return NotFound();

        if (!await TryUpdateModelAsync(category, "Category", c => c.Name, c => c.Description))
        {
            return Page();
        }

        await _db.SaveChangesAsync();

        TempData["Message"] = $"Категорію «{category.Name}» оновлено.";
        return RedirectToPage("Index");
    }
}
