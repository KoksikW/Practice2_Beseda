using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TechStore.Pages;

public class ReleasesModel : PageModel
{
    // рік із адреси; шаблон маршруту гарантує, що це ціле число від 2000 до 2030
    public int Year { get; private set; }

    public void OnGet(int year)
    {
        Year = year;
    }
}
