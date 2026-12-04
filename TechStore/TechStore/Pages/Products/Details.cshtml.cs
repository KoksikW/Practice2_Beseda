using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TechStore.Models;

namespace TechStore.Pages.Products;

public class DetailsModel : PageModel
{
    // товар, який показує сторінка; заповнюється в OnGet
    public Product Product { get; private set; } = default!;

    // номер товару береться з маршруту /Products/Details/{id}
    public IActionResult OnGet(int id)
    {
        var product = ProductStore.Find(id);

        // товару з таким номером немає: повертаємо код 404
        if (product == null) return NotFound();

        Product = product;
        return Page();
    }

    // іменований обробник кнопки «Додати до кошика»: post-запит із параметром handler=AddToCart
    public IActionResult OnPostAddToCart(int id)
    {
        // перевіряємо, що товар існує
        if (ProductStore.Find(id) == null) return NotFound();

        // повідомлення, яке макет покаже після перенаправлення
        TempData["Message"] = "Додано до кошика";

        // повертаємося на ту саму сторінку, передаючи номер товару в маршруті
        return RedirectToPage(new { id });
    }
}
