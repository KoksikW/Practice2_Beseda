using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TechStore.Data;
using TechStore.Models;

namespace TechStore.Pages.Products;

public class DetailsModel : PageModel
{
    // контекст бази даних; його надає контейнер залежностей
    private readonly AppDbContext _db;

    public DetailsModel(AppDbContext db) => _db = db;

    // товар, який показує сторінка; заповнюється в OnGetAsync
    public Product Product { get; private set; } = default!;

    // номер товару береться з маршруту /Products/Details/{id}; Include підвантажує категорію
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var product = await _db.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);

        // товару з таким номером немає: повертаємо код 404
        if (product == null) return NotFound();

        Product = product;
        return Page();
    }

    // іменований обробник кнопки «Додати до кошика»: post-запит із параметром handler=AddToCart
    public async Task<IActionResult> OnPostAddToCartAsync(int id)
    {
        // перевіряємо, що товар існує
        if (!await _db.Products.AnyAsync(p => p.Id == id)) return NotFound();

        // повідомлення, яке макет покаже після перенаправлення
        TempData["Message"] = "Додано до кошика";

        // повертаємося на ту саму сторінку, передаючи номер товару в маршруті
        return RedirectToPage(new { id });
    }
}
