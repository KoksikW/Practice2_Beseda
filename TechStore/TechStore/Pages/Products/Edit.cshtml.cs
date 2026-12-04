using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TechStore.Models;

namespace TechStore.Pages.Products;

public class EditModel : PageModel
{
    // копія товару для редагування; [BindProperty] заповнює її з полів форми
    [BindProperty]
    public Product Product { get; set; } = new();

    // get-запит: знаходимо товар за номером із маршруту і копіюємо його поля у форму
    public IActionResult OnGet(int id)
    {
        var p = ProductStore.Find(id);
        if (p == null) return NotFound();

        // працюємо з копією, щоб скасування не змінювало дані у сховищі
        Product = new Product
        {
            Id = p.Id,
            Name = p.Name,
            Sku = p.Sku,
            CategoryName = p.CategoryName,
            Price = p.Price,
            Quantity = p.Quantity,
            Description = p.Description,
            AddedOn = p.AddedOn
        };
        return Page();
    }

    // post-запит: ті самі правила перевірки, що й на сторінці створення
    public IActionResult OnPost(int id)
    {
        if (ProductStore.Find(id) == null) return NotFound();

        // номер беремо з маршруту, а не з полів форми
        Product.Id = id;

        // перша перевірка: атрибути Data Annotations
        if (!ModelState.IsValid) return Page();

        // друга перевірка: унікальність артикула; сам товар виключаємо, щоб можна було зберегти його без зміни артикула
        if (ProductStore.SkuExists(Product.Sku, id))
        {
            // помилка поля й помилка всієї форми (порожній ключ), як на сторінці створення
            ModelState.AddModelError("Product.Sku", "Товар із таким артикулом уже існує.");
            ModelState.AddModelError(string.Empty, $"Збереження неможливе: артикул {Product.Sku} уже використовується іншим товаром.");
        }

        if (!ModelState.IsValid) return Page();

        ProductStore.Update(Product);
        TempData["Message"] = $"Товар «{Product.Name}» оновлено.";
        return RedirectToPage("Index");
    }
}
