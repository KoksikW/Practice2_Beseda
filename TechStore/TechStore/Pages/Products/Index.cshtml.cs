using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TechStore.Data;
using TechStore.Models;

namespace TechStore.Pages.Products;

public class IndexModel : PageModel
{
    // контекст бази даних; його надає контейнер залежностей під час створення моделі сторінки
    private readonly AppDbContext _db;

    public IndexModel(AppDbContext db) => _db = db;

    // список товарів для відображення; заповнюється в обробнику OnGetAsync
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

    // асинхронний get-обробник: параметр view перемикає подання, параметр empty=true показує порожній список
    public async Task OnGetAsync(string? view, bool empty = false)
    {
        // будь-яке значення, крім "cards", означає таблицю
        ViewMode = view == "cards" ? "cards" : "table";

        if (!empty)
        {
            // дані беремо з бази; якщо задано пошук, лишаємо товари з відповідною назвою
            ProductList = await FindProductsAsync();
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
    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        // FindAsync шукає запис за первинним ключем
        var product = await _db.Products.FindAsync(id);
        if (product != null)
        {
            _db.Products.Remove(product);
            // SaveChangesAsync виконує sql-команду delete
            await _db.SaveChangesAsync();
        }

        // повідомлення для сторінки, на яку виконаємо перенаправлення
        TempData["Message"] = product != null ? "Запис видалено." : "Запис не знайдено.";
        // шаблон post-redirect-get: після зміни даних перенаправляємо на цю саму сторінку
        return RedirectToPage();
    }

    // іменований обробник експорту: get-запит із параметром handler=Export повертає файл csv
    public async Task<IActionResult> OnGetExportAsync()
    {
        var ua = CultureInfo.GetCultureInfo("uk-UA");
        var sb = new StringBuilder();

        // перший рядок файлу: назви стовпців, розділювач «;»
        sb.AppendLine("№;Назва;Артикул;Категорія;Ціна, грн;Кількість;Додано;Опис");

        foreach (var p in await FindProductsAsync())
        {
            sb.AppendLine(string.Join(";",
                p.Id,
                CsvCell(p.Name),
                CsvCell(p.Sku),
                CsvCell(p.Category?.Name),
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

    // вибирає з бази товари разом із категорією (Include), за потреби відфільтровані за назвою, і сортує їх за назвою
    private async Task<List<Product>> FindProductsAsync()
    {
        IQueryable<Product> query = _db.Products.Include(p => p.Category);

        if (!string.IsNullOrWhiteSpace(Search))
        {
            var text = Search.Trim();
            // Contains перетворюється на sql-оператор like; регістр залежить від параметрів сортування бази
            query = query.Where(p => p.Name.Contains(text));
        }

        return await query.OrderBy(p => p.Name).ToListAsync();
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
