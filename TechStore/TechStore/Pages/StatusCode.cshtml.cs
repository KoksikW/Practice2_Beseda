using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TechStore.Pages;

[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
public class StatusCodeModel : PageModel
{
    // код стану відповіді, який передає middleware повторного виконання (?code=404)
    [BindProperty(SupportsGet = true)]
    public int Code { get; set; }

    // заголовок і пояснення залежно від коду
    public string Heading { get; private set; } = "";
    public string Text { get; private set; } = "";

    public void OnGet()
    {
        switch (Code)
        {
            case 404:
                Heading = "Сторінку не знайдено";
                Text = "Запис або адреса, які ви шукаєте, не існують. Перевірте адресу або поверніться до каталогу.";
                break;
            case 400:
                Heading = "Некоректний запит";
                Text = "Сервер не зміг обробити запит. Поверніться на попередню сторінку й повторіть дію.";
                break;
            default:
                Heading = "Сталася помилка";
                Text = $"Не вдалося виконати запит (код {Code}). Поверніться на головну сторінку.";
                break;
        }
    }
}
