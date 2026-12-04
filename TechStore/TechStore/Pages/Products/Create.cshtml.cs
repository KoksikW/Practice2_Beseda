using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using TechStore.Models;

namespace TechStore.Pages.Products;

public class CreateModel : PageModel
{
    // товар із полів форми; [BindProperty] заповнює його під час post-запиту
    [BindProperty]
    public Product Product { get; set; } = new();

    // елементи випадного списку категорій
    public List<SelectListItem> CategoryItems =>
        ProductStore.Categories.Select(c => new SelectListItem(c, c)).ToList();

    // get-запит: просто показуємо порожню форму
    public void OnGet() { }

    // post-запит: перевіряємо дані і додаємо товар
    public IActionResult OnPost()
    {
        // обов'язкова перевірка варіанта 5: кількість не може бути від'ємною
        if (Product.Quantity < 0)
        {
            ModelState.AddModelError("Product.Quantity", "Кількість не може бути від'ємною.");
        }

        // мінімальні перевірки обов'язкових текстових полів (повну валідацію зробимо в день 5)
        if (string.IsNullOrWhiteSpace(Product.Name))
        {
            ModelState.AddModelError("Product.Name", "Вкажіть назву товару.");
        }
        if (string.IsNullOrWhiteSpace(Product.CategoryName))
        {
            ModelState.AddModelError("Product.CategoryName", "Оберіть категорію.");
        }

        // є помилки: показуємо форму повторно з уже введеними значеннями
        if (ModelState.ErrorCount > 0)
        {
            return Page();
        }

        // порожній опис зберігаємо як порожній рядок, а не null
        Product.Description ??= "";

        ProductStore.Add(Product);

        // повідомлення для сторінки списку (TempData живе до першого читання)
        TempData["Message"] = $"Товар «{Product.Name}» додано.";

        // шаблон post-redirect-get: після успіху перенаправляємо на список
        return RedirectToPage("Index");
    }
}
