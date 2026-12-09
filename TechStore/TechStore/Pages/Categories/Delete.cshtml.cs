using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TechStore.Data;
using TechStore.Models;

namespace TechStore.Pages.Categories;

public class DeleteModel : PageModel
{
    // контекст бази даних; його надає контейнер залежностей
    private readonly AppDbContext _db;

    public DeleteModel(AppDbContext db) => _db = db;

    // категорія, дані якої показано для підтвердження
    public Category Category { get; private set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var category = await _db.Categories.FirstOrDefaultAsync(c => c.Id == id);
        if (category == null) return NotFound();

        Category = category;
        return Page();
    }

    // post-запит: спершу перевіряємо, чи немає товарів цієї категорії; зв'язок налаштовано як Restrict, тож без перевірки база повернула б виняток
    public async Task<IActionResult> OnPostAsync(int id)
    {
        var category = await _db.Categories.FindAsync(id);
        if (category == null) return NotFound();

        if (await _db.Products.AnyAsync(p => p.CategoryId == id))
        {
            Category = category;
            ModelState.AddModelError(string.Empty,
                $"Видалити категорію «{category.Name}» неможливо: до неї належать товари. Спершу видаліть їх або перенесіть в іншу категорію.");
            return Page();
        }

        _db.Categories.Remove(category);
        await _db.SaveChangesAsync();

        TempData["Message"] = $"Категорію «{category.Name}» видалено.";
        return RedirectToPage("Index");
    }
}
