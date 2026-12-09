using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TechStore.Data;
using TechStore.Models;

namespace TechStore.Pages.Categories;

public class CreateModel : PageModel
{
    // контекст бази даних; його надає контейнер залежностей
    private readonly AppDbContext _db;

    public CreateModel(AppDbContext db) => _db = db;

    // нова категорія; [BindProperty] заповнює її з полів форми під час post-запиту
    [BindProperty]
    public Category Category { get; set; } = new();

    public IActionResult OnGet() => Page();

    // post-запит: перевірка, збереження і перенаправлення (шаблон post-redirect-get)
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        _db.Categories.Add(Category);
        await _db.SaveChangesAsync();

        TempData["Message"] = $"Категорію «{Category.Name}» додано.";
        return RedirectToPage("Index");
    }
}
