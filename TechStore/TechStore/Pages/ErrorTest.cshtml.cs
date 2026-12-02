using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TechStore.Pages;

public class ErrorTestModel : PageModel
{
    public void OnGet()
    {
        // навмисно створюємо виняток, щоб порівняти сторінку помилки в середовищах Development і Production
        throw new Exception("Тест");
    }
}
