using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TechStore.Data;
using TechStore.Models;

namespace TechStore.Pages.Cart;

public class IndexModel : PageModel
{
    // контекст бази даних; його надає контейнер залежностей
    private readonly AppDbContext _db;

    public IndexModel(AppDbContext db) => _db = db;

    // позиція кошика: товар, кількість і сума
    public record CartLine(Product Product, int Quantity)
    {
        public decimal Sum => Product.Price * Quantity;
    }

    // позиції кошика для таблиці
    public List<CartLine> Lines { get; private set; } = new();

    // підсумки: загальна сума та кількість одиниць
    public decimal Total => Lines.Sum(l => l.Sum);
    public int TotalQuantity => Lines.Sum(l => l.Quantity);

    public async Task OnGetAsync()
    {
        var cart = CartSession.Get(HttpContext.Session);
        var ids = cart.Keys.ToList();

        // один запит за всіма товарами кошика (sql-умова IN); Include підтягує категорію
        var products = await _db.Products.AsNoTracking()
            .Include(p => p.Category)
            .Where(p => ids.Contains(p.Id))
            .ToListAsync();

        // товари, яких уже немає в базі (їх могли видалити), прибираємо з кошика
        var missing = ids.Except(products.Select(p => p.Id)).ToList();
        if (missing.Count > 0)
        {
            foreach (var id in missing) cart.Remove(id);
            CartSession.Save(HttpContext.Session, cart);
        }

        Lines = products.OrderBy(p => p.Name).Select(p => new CartLine(p, cart[p.Id])).ToList();
    }

    // зміна кількості: форма в рядку таблиці надсилає номер товару в маршруті та нову кількість
    public async Task<IActionResult> OnPostUpdateAsync(int id, int quantity)
    {
        var cart = CartSession.Get(HttpContext.Session);
        if (!cart.ContainsKey(id)) return RedirectToPage();

        var product = await _db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        if (product == null)
        {
            // товар видалено з бази
            cart.Remove(id);
            CartSession.Save(HttpContext.Session, cart);
            return RedirectToPage();
        }

        // кількість менше одиниці не приймаємо: для видалення є окрема кнопка
        if (quantity < 1)
        {
            TempData["Warning"] = "Кількість має бути не менше 1. Щоб прибрати товар із кошика, натисніть «Видалити».";
            return RedirectToPage();
        }

        // більше, ніж є на складі, не можна: ставимо максимально можливу кількість
        if (quantity > product.Quantity)
        {
            TempData["Warning"] = product.Quantity == 0
                ? $"Товару «{product.Name}» немає на складі, тому його прибрано з кошика."
                : $"На складі лише {product.Quantity} шт. товару «{product.Name}»: кількість змінено на {product.Quantity}.";
            quantity = product.Quantity;
        }
        else
        {
            TempData["Message"] = $"Кількість товару «{product.Name}» змінено на {quantity}.";
        }

        if (quantity == 0) cart.Remove(id);
        else cart[id] = quantity;

        CartSession.Save(HttpContext.Session, cart);
        return RedirectToPage();
    }

    // видалення однієї позиції з кошика
    public IActionResult OnPostRemove(int id)
    {
        var cart = CartSession.Get(HttpContext.Session);
        if (cart.Remove(id))
        {
            CartSession.Save(HttpContext.Session, cart);
            TempData["Message"] = "Товар видалено з кошика.";
        }

        return RedirectToPage();
    }

    // очищення всього кошика
    public IActionResult OnPostClear()
    {
        CartSession.Clear(HttpContext.Session);
        TempData["Message"] = "Кошик очищено.";
        return RedirectToPage();
    }
}
