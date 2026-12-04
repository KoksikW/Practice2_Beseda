using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TechStore.Models;

namespace TechStore.Pages.Products;

public class IndexModel : PageModel
{
    // список товарів для відображення; заповнюється в обробнику OnGet
    public List<Product> ProductList { get; private set; } = new();

    // поточне подання: "table" або "cards"
    public string ViewMode { get; private set; } = "table";

    // текст пошуку з рядка запиту (?search=...); SupportsGet дозволяє прив'язку для get-запитів
    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    // підсумки, обчислені засобами linq
    public int TotalQuantity { get; private set; }
    public decimal AveragePrice { get; private set; }
    public decimal StockValue { get; private set; }

    // параметр view з рядка запиту перемикає подання, параметр empty=true показує порожній список
    public void OnGet(string? view, bool empty = false)
    {
        // будь-яке значення, крім "cards", означає таблицю
        ViewMode = view == "cards" ? "cards" : "table";

        if (!empty)
        {
            // дані беремо зі сховища; якщо задано пошук, лишаємо товари з відповідною назвою
            ProductList = FindProducts();
        }

        // підсумки обчислюємо лише для непорожнього списку (Average для порожнього кидає виняток)
        if (ProductList.Any())
        {
            TotalQuantity = ProductList.Sum(p => p.Quantity);
            AveragePrice = ProductList.Average(p => p.Price);
            StockValue = ProductList.Sum(p => p.Price * p.Quantity);
        }
    }

    // іменований обробник видалення: викликається post-запитом із параметром handler=Delete
    public IActionResult OnPostDelete(int id)
    {
        // повідомлення для сторінки, на яку виконаємо перенаправлення
        TempData["Message"] = ProductStore.Remove(id) ? "Запис видалено." : "Запис не знайдено.";
        // шаблон post-redirect-get: після зміни даних перенаправляємо на цю саму сторінку
        return RedirectToPage();
    }

    // іменований обробник експорту: get-запит із параметром handler=Export повертає файл csv
    public IActionResult OnGetExport()
    {
        var ua = CultureInfo.GetCultureInfo("uk-UA");
        var sb = new StringBuilder();

        // перший рядок файлу: назви стовпців, розділювач «;»
        sb.AppendLine("№;Назва;Категорія;Ціна, грн;Кількість;Додано;Опис");

        foreach (var p in FindProducts())
        {
            sb.AppendLine(string.Join(";",
                p.Id,
                CsvCell(p.Name),
                CsvCell(p.CategoryName),
                p.Price.ToString("F2", ua),
                p.Quantity,
                p.AddedOn.ToString("dd.MM.yyyy"),
                CsvCell(p.Description)));
        }

        // кодування utf-8 з bom (три службові байти на початку), щоб excel правильно прочитав кирилицю
        var utf8Bom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
        var bytes = utf8Bom.GetPreamble().Concat(utf8Bom.GetBytes(sb.ToString())).ToArray();

        return File(bytes, "text/csv", "products.csv");
    }

    // вибирає зі сховища товари, назва яких містить текст пошуку (без урахування регістру)
    private List<Product> FindProducts()
    {
        var items = ProductStore.GetAll().AsEnumerable();

        if (!string.IsNullOrWhiteSpace(Search))
        {
            var text = Search.Trim();
            items = items.Where(p => p.Name.Contains(text, StringComparison.OrdinalIgnoreCase));
        }

        return items.ToList();
    }

    // готує текст до запису в csv: значення з «;», лапками чи переносом рядка беремо в лапки
    private static string CsvCell(string? value)
    {
        value ??= "";
        if (value.IndexOfAny(new[] { ';', '"', '\r', '\n' }) >= 0)
        {
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
        return value;
    }
}
