using Microsoft.EntityFrameworkCore;

namespace TechStore.Models;

// список однієї сторінки результату зі службовими даними для посторінкового виведення
public class PaginatedList<T> : List<T>
{
    // номер поточної сторінки (з 1)
    public int PageIndex { get; }

    // загальна кількість сторінок
    public int TotalPages { get; }

    // загальна кількість записів у всьому результаті (а не лише на сторінці)
    public int TotalCount { get; }

    public PaginatedList(List<T> items, int count, int pageIndex, int pageSize)
    {
        PageIndex = pageIndex;
        TotalCount = count;
        TotalPages = (int)Math.Ceiling(count / (double)pageSize);
        AddRange(items);
    }

    public bool HasPreviousPage => PageIndex > 1;

    public bool HasNextPage => PageIndex < TotalPages;

    // виконує два запити: CountAsync (скільки всього записів) і Skip/Take (записи потрібної сторінки)
    public static async Task<PaginatedList<T>> CreateAsync(IQueryable<T> source, int pageIndex, int pageSize)
    {
        var count = await source.CountAsync();
        var totalPages = (int)Math.Ceiling(count / (double)pageSize);

        // номер сторінки тримаємо в межах від 1 до останньої сторінки, щоб неправильний параметр не давав порожню сторінку
        pageIndex = Math.Max(1, Math.Min(pageIndex, Math.Max(totalPages, 1)));

        // Skip пропускає записи попередніх сторінок, Take бере записи поточної; у sql це OFFSET ... FETCH NEXT ...
        var items = await source.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToListAsync();

        return new PaginatedList<T>(items, count, pageIndex, pageSize);
    }
}
