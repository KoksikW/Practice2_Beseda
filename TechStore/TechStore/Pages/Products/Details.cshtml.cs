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
        var product = await _db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        if (product == null) return NotFound();

        // кошик зберігається в сесії; inCart – скільки одиниць цього товару вже є в кошику
        var cart = CartSession.Get(HttpContext.Session);
        cart.TryGetValue(id, out var inCart);

        // у кошик не можна покласти більше, ніж є на складі
        if (inCart + 1 > product.Quantity)
        {
            TempData["Warning"] = product.Quantity == 0
                ? $"Товару «{product.Name}» немає на складі."
                : $"На складі лише {product.Quantity} шт. товару «{product.Name}»: більше додати не можна.";
            return RedirectToPage(new { id });
        }

        cart[id] = inCart + 1;
        CartSession.Save(HttpContext.Session, cart);

        // повідомлення, яке макет покаже після перенаправлення
        TempData["Message"] = $"Товар «{product.Name}» додано до кошика (у кошику: {inCart + 1}).";

        // повертаємося на ту саму сторінку, передаючи номер товару в маршруті
        return RedirectToPage(new { id });
    }
}
