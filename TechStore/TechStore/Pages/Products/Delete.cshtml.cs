using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TechStore.Data;
using TechStore.Models;

namespace TechStore.Pages.Products;

public class DeleteModel : PageModel
{
    // контекст бази даних; його надає контейнер залежностей
    private readonly AppDbContext _db;

    public DeleteModel(AppDbContext db) => _db = db;

    // товар, дані якого показано для підтвердження; заповнюється в OnGetAsync
    public Product Product { get; private set; } = default!;

    // get-запит: показуємо дані товару й просимо підтвердження
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var product = await _db.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);
        if (product == null) return NotFound();

        Product = product;
        return Page();
    }

    // post-запит: знаходимо запис за ключем і видаляємо
    public async Task<IActionResult> OnPostAsync(int id)
    {
        // FindAsync шукає за первинним ключем (спершу в кеші контексту)
        var product = await _db.Products.FindAsync(id);
        if (product == null) return NotFound();

        _db.Products.Remove(product);
        // SaveChangesAsync виконує sql-команду delete
        await _db.SaveChangesAsync();

        TempData["Message"] = $"Товар «{product.Name}» видалено.";
        return RedirectToPage("Index");
    }
}
