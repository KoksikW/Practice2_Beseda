using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TechStore.Pages.Categories;

public class InfoModel : PageModel
{
    // назва категорії з адреси; null, якщо параметр не передано
    public string? Category { get; private set; }

    // параметр category береться з сегмента маршруту або з рядка запиту
    public void OnGet(string? category)
    {
        Category = category;
    }
}
