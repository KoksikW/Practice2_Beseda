using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TechStore.Models;

namespace TechStore.Pages.Products;

public class CreateModel : PageModel
{
    // товар із полів форми; [BindProperty] заповнює його під час post-запиту
    [BindProperty]
    public Product Product { get; set; } = new();

    // get-запит: просто показуємо порожню форму
    public void OnGet() { }

    // post-запит: перевіряємо дані і додаємо товар
    public IActionResult OnPost()
    {
        // перша перевірка: правила з атрибутів Data Annotations; є помилки, тож показуємо форму з повідомленнями
        if (!ModelState.IsValid) return Page();

        // друга перевірка: унікальність артикула; правило не описати атрибутом, бо потрібне звернення до сховища
        if (ProductStore.SkuExists(Product.Sku))
        {
            // помилка поля: з'являється під полем «Артикул»
            ModelState.AddModelError("Product.Sku", "Товар із таким артикулом уже існує.");
            // помилка всієї форми (порожній ключ): виводиться в asp-validation-summary
            ModelState.AddModelError(string.Empty, $"Збереження неможливе: артикул {Product.Sku} уже використовується іншим товаром.");
        }

        if (!ModelState.IsValid) return Page();

        ProductStore.Add(Product);

        // повідомлення для сторінки списку (TempData живе до першого читання)
        TempData["Message"] = $"Товар «{Product.Name}» додано.";

        // шаблон post-redirect-get: після успіху перенаправляємо на список
        return RedirectToPage("Index");
    }
}
