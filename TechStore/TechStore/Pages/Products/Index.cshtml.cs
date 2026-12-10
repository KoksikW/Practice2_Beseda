using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechStore.Data;
using TechStore.Models;

namespace TechStore.Pages.Products;

public class IndexModel : PageModel
{
    // розмір сторінки за замовчуванням і дозволені розміри, які користувач вибирає у випадному списку
    private const int DefaultPageSize = 5;

    // контекст бази даних; його надає контейнер залежностей під час створення моделі сторінки
    private readonly AppDbContext _db;

    public IndexModel(AppDbContext db) => _db = db;

    // товари поточної сторінки; PaginatedList є списком, тому розмітка працює з нею як зі звичайним списком
    public PaginatedList<Product> ProductList { get; private set; } = default!;

    // поточне подання: "table" або "cards"
    public string ViewMode { get; private set; } = "table";

    // текст пошуку з рядка запиту (?search=...); SupportsGet дозволяє прив'язку для get-запитів
    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    // фільтр за категорією (?categoryId=...); null означає «усі категорії»
    [BindProperty(SupportsGet = true)]
    public int? CategoryId { get; set; }

    // фільтр «лише наявні на складі» (?inStock=true)
    [BindProperty(SupportsGet = true)]
    public bool InStock { get; set; }

    // елементи випадного списку категорій у формі пошуку
    public SelectList CategoryOptions { get; private set; } = default!;

    // дозволені розміри сторінки та вибраний розмір
    public int[] PageSizes { get; } = { 5, 10, 20 };
    public int PageSize { get; private set; } = DefaultPageSize;

    // поточне сортування і значення, які передаються в посилання заголовків стовпців (null – сортування за замовчуванням)
    public string? CurrentSort { get; private set; }
    public string? NameSort { get; private set; }
    public string PriceSort { get; private set; } = "price";

    // стрілки поточного напряму сортування в заголовках
    public string NameArrow { get; private set; } = "";
    public string PriceArrow { get; private set; } = "";

    // підсумки за всіма знайденими товарами (не лише за поточною сторінкою)
    public int TotalQuantity { get; private set; }
    public decimal AveragePrice { get; private set; }
    public decimal StockValue { get; private set; }

    // асинхронний get-обробник: параметри рядка запиту задають подання, сортування, сторінку та її розмір
    public async Task OnGetAsync(string? view, bool empty = false, string? sortOrder = null, int? pageIndex = null, int? pageSize = null)
    {
        // будь-яке значення, крім "cards", означає таблицю
        ViewMode = view == "cards" ? "cards" : "table";

        // розмір сторінки приймаємо лише з дозволеного набору
        PageSize = pageSize.HasValue && PageSizes.Contains(pageSize.Value) ? pageSize.Value : DefaultPageSize;

        PrepareSorting(sortOrder);

        // список категорій для фільтра; обираємо лише потрібні дані, відстеження не потрібне
        var categories = await _db.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync();
        CategoryOptions = new SelectList(categories, nameof(Category.Id), nameof(Category.Name));

        if (empty)
        {
            // демонстраційний режим: порожній список
            ProductList = new PaginatedList<Product>(new List<Product>(), 0, 1, PageSize);
            return;
        }

        // поетапна побудова запиту: умови додаються лише тоді, коли користувач їх задав
        IQueryable<Product> found = FilterProducts();

        // Include підтягує категорію (JOIN), AsNoTracking вже задано в FilterProducts, бо сторінка лише читає дані
        ProductList = await PaginatedList<Product>.CreateAsync(
            SortProducts(found).Include(p => p.Category), pageIndex ?? 1, PageSize);

        // підсумки обчислює база даних за всіма знайденими товарами; для порожнього результату Average кидає виняток, тому перевіряємо кількість
        if (ProductList.TotalCount > 0)
        {
            TotalQuantity = await found.SumAsync(p => p.Quantity);
            AveragePrice = await found.AverageAsync(p => p.Price);
            StockValue = await found.SumAsync(p => p.Price * p.Quantity);
        }
    }

    // іменований обробник експорту: get-запит із параметром handler=Export повертає файл csv з усіма знайденими товарами
    public async Task<IActionResult> OnGetExportAsync(string? sortOrder)
    {
        PrepareSorting(sortOrder);

        var ua = CultureInfo.GetCultureInfo("uk-UA");
        var sb = new StringBuilder();

        // перший рядок файлу: назви стовпців, розділювач «;»
        sb.AppendLine("№;Назва;Артикул;Категорія;Ціна, грн;Кількість;Додано;Опис");

        foreach (var p in await SortProducts(FilterProducts()).Include(p => p.Category).ToListAsync())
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

    // значення параметрів для посилань (заголовки стовпців, сторінки, перемикач подання), щоб пошук, фільтри, сортування та розмір сторінки не губилися
    public Dictionary<string, string> Route(string? sortOrder, int? pageIndex = null, string? view = null)
    {
        var data = new Dictionary<string, string> { ["view"] = view ?? ViewMode };

        if (!string.IsNullOrWhiteSpace(Search)) data["search"] = Search.Trim();
        if (CategoryId.HasValue) data["categoryId"] = CategoryId.Value.ToString();
        if (InStock) data["inStock"] = "true";
        if (!string.IsNullOrEmpty(sortOrder)) data["sortOrder"] = sortOrder;
        if (pageIndex.HasValue && pageIndex.Value > 1) data["pageIndex"] = pageIndex.Value.ToString();
        if (PageSize != DefaultPageSize) data["pageSize"] = PageSize.ToString();

        return data;
    }

    // визначає поточне сортування та значення, які отримають посилання заголовків (перемикання за зростанням/спаданням)
    private void PrepareSorting(string? sortOrder)
    {
        // невідомі значення вважаємо відсутніми: сортування за назвою
        CurrentSort = sortOrder is "name_desc" or "price" or "price_desc" ? sortOrder : null;

        NameSort = CurrentSort == null ? "name_desc" : null;
        PriceSort = CurrentSort == "price" ? "price_desc" : "price";

        NameArrow = CurrentSort == null ? "▲" : CurrentSort == "name_desc" ? "▼" : "";
        PriceArrow = CurrentSort == "price" ? "▲" : CurrentSort == "price_desc" ? "▼" : "";
    }

    // умови пошуку й фільтрації; IQueryable лише описує запит, sql виконається під час ToListAsync або CountAsync
    private IQueryable<Product> FilterProducts()
    {
        IQueryable<Product> query = _db.Products.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(Search))
        {
            var text = Search.Trim();
            // Contains перетворюється на sql-оператор like з параметром; регістр залежить від параметрів сортування бази
            query = query.Where(p => p.Name.Contains(text));
        }

        if (CategoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == CategoryId.Value);
        }

        if (InStock)
        {
            query = query.Where(p => p.Quantity > 0);
        }

        return query;
    }

    // сортування за вибраним параметром; другий ключ робить порядок однозначним, що потрібно для коректного Skip/Take
    private IQueryable<Product> SortProducts(IQueryable<Product> query) => CurrentSort switch
    {
        "name_desc" => query.OrderByDescending(p => p.Name).ThenBy(p => p.Id),
        "price" => query.OrderBy(p => p.Price).ThenBy(p => p.Name),
        "price_desc" => query.OrderByDescending(p => p.Price).ThenBy(p => p.Name),
        _ => query.OrderBy(p => p.Name).ThenBy(p => p.Id)
    };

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
