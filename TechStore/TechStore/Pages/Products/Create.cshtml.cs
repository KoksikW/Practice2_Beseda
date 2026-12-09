using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechStore.Data;
using TechStore.Models;

namespace TechStore.Pages.Products;

public class CreateModel : PageModel
{
    // контекст бази даних; його надає контейнер залежностей
    private readonly AppDbContext _db;

    public CreateModel(AppDbContext db) => _db = db;

    // новий товар; [BindProperty] заповнює його з полів форми під час post-запиту
    [BindProperty]
    public Product Product { get; set; } = new();

    // get-запит: показуємо порожню форму зі списком категорій
    public async Task<IActionResult> OnGetAsync()
    {
        await LoadCategoriesAsync();
        return Page();
    }

    // post-запит: перевірка, збереження в базі і перенаправлення (шаблон post-redirect-get)
    public async Task<IActionResult> OnPostAsync()
    {
        // перша перевірка: атрибути Data Annotations
        if (ModelState.IsValid)
        {
            // друга перевірка: унікальність артикула (на нього також накладено унікальний індекс у базі)
            if (await _db.Products.AnyAsync(p => p.Sku == Product.Sku))
            {
                // помилка поля й помилка всієї форми (порожній ключ)
                ModelState.AddModelError("Product.Sku", "Товар із таким артикулом уже існує.");
                ModelState.AddModelError(string.Empty, $"Збереження неможливе: артикул {Product.Sku} уже використовується іншим товаром.");
            }
        }

        if (!ModelState.IsValid)
        {
            // форма відображається знову: список категорій потрібно підготувати ще раз
            await LoadCategoriesAsync();
            return Page();
        }

        // дати немає у формі, тому її призначає сервер
        Product.AddedOn = DateTime.Today;

        _db.Products.Add(Product);
        // SaveChangesAsync виконує sql-команду insert; ключ Id видає база
        await _db.SaveChangesAsync();

        TempData["Message"] = $"Товар «{Product.Name}» додано.";
        return RedirectToPage("Index");
    }

    // список категорій для випадного списку форми
    private async Task LoadCategoriesAsync()
    {
        var categories = await _db.Categories.OrderBy(c => c.Name).ToListAsync();
        ViewData["CategoryId"] = new SelectList(categories, nameof(Category.Id), nameof(Category.Name));
    }
}
