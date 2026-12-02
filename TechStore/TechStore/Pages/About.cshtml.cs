using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TechStore.Pages;

public class AboutModel : PageModel
{
    // поточний час сервера; змінюється лише всередині класу
    public string ServerTime { get; private set; } = "";

    // обробник get-запиту: записує дату і час сервера у форматованому вигляді
    public void OnGet()
    {
        ServerTime = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
    }
}
