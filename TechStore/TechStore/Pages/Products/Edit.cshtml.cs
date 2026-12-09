using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechStore.Data;
using TechStore.Models;

namespace TechStore.Pages.Products;

public class EditModel : PageModel
{
    // контекст бази даних; його надає контейнер залежностей
    private readonly AppDbContext _db;

    public EditModel(AppDbContext db) => _db = db;

    // товар для форми; [BindProperty] заповнює його з полів форми (зокрема RowVersion із прихованого поля)
    [BindProperty]
    public Product Product { get; set; } = new();

    // get-запит: знаходимо товар за номером із маршруту; AsNoTracking, бо змін на цьому етапі немає
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var product = await _db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        if (product == null) return NotFound();

        Product = product;
        await LoadCategoriesAsync();
        return Page();
    }

    // post-запит: захист від overposting (TryUpdateModelAsync із переліком полів) і контроль паралельності (RowVersion)
    public async Task<IActionResult> OnPostAsync(int id)
    {
        // завантажуємо запис із бази; далі зміни вносимо саме в цей відстежуваний об'єкт
        var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == id);
        if (product == null) return NotFound();

        // початкове значення маркера – з прихованого поля форми (те, що користувач бачив під час відкриття сторінки)
        _db.Entry(product).Property(p => p.RowVersion).OriginalValue = Product.RowVersion;

        // прив'язуємо лише дозволені поля; Id, AddedOn, IsActive та інші зловмисник через форму змінити не зможе
        if (!await TryUpdateModelAsync(product, "Product",
                p => p.Name, p => p.Sku, p => p.CategoryId, p => p.Price, p => p.Quantity, p => p.Description))
        {
            await LoadCategoriesAsync();
            return Page();
        }

        // унікальність артикула; сам товар виключаємо, щоб можна було зберегти його без зміни артикула
        if (await _db.Products.AnyAsync(p => p.Sku == product.Sku && p.Id != id))
        {
            ModelState.AddModelError("Product.Sku", "Товар із таким артикулом уже існує.");
            ModelState.AddModelError(string.Empty, $"Збереження неможливе: артикул {product.Sku} уже використовується іншим товаром.");
            await LoadCategoriesAsync();
            return Page();
        }

        try
        {
            // UPDATE ... WHERE Id = @id AND RowVersion = @original; якщо рядок уже змінено, оновлено 0 рядків
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            ModelState.AddModelError(string.Empty,
                "Запис змінив інший користувач. Перезавантажте сторінку та повторіть редагування.");
            await LoadCategoriesAsync();
            return Page();
        }

        TempData["Message"] = $"Товар «{product.Name}» оновлено.";
        return RedirectToPage("Index");
    }

    // список категорій для випадного списку форми
    private async Task LoadCategoriesAsync()
    {
        var categories = await _db.Categories.OrderBy(c => c.Name).ToListAsync();
        ViewData["CategoryId"] = new SelectList(categories, nameof(Category.Id), nameof(Category.Name));
    }
}
