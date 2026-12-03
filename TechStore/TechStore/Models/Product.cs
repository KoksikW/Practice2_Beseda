namespace TechStore.Models;

// основна сутність варіанта 5: товар інтернет-вітрини
public class Product
{
    // унікальний номер товару
    public int Id { get; set; }

    // назва товару
    public string Name { get; set; } = "";

    // назва категорії; на цьому етапі зберігається рядком (у день 6 буде замінена на зовнішній ключ)
    public string CategoryName { get; set; } = "";

    // ціна товару в гривнях
    public decimal Price { get; set; }

    // кількість одиниць на складі
    public int Quantity { get; set; }

    // короткий опис товару
    public string Description { get; set; } = "";

    // дата додавання товару до вітрини
    public DateTime AddedOn { get; set; }

    // правило виділення з таблиці варіанта: менше 5 одиниць на складі означає «Закінчується»
    public bool IsLowStock => Quantity < 5;
}
