using System.ComponentModel.DataAnnotations;
using TechStore.Validation;

namespace TechStore.Models;

// основна сутність варіанта 5: товар інтернет-вітрини
public class Product
{
    // унікальний номер товару
    [Display(Name = "№")]
    public int Id { get; set; }

    // назва товару: обов'язкова, від 2 до 150 символів
    [Required(ErrorMessage = "Поле «{0}» обов'язкове.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Поле «{0}» має містити від {2} до {1} символів.")]
    [Display(Name = "Назва")]
    public string Name { get; set; } = "";

    // артикул (sku) у форматі AAA-0000: формат перевіряють regex (працює й у браузері) та власний атрибут (лише сервер)
    [Required(ErrorMessage = "Поле «{0}» обов'язкове.")]
    [RegularExpression(@"^[A-Z]{3}-[0-9]{4}$", ErrorMessage = "Поле «{0}» має формат AAA-0000: три великі латинські літери, дефіс і чотири цифри (наприклад, CPU-0001).")]
    [SkuFormat]
    [Display(Name = "Артикул (SKU)")]
    public string Sku { get; set; } = "";

    // назва категорії; на цьому етапі зберігається рядком (у день 6 буде замінена на зовнішній ключ)
    [Required(ErrorMessage = "Оберіть категорію.")]
    [Display(Name = "Категорія")]
    public string CategoryName { get; set; } = "";

    // ціна товару в гривнях: більша за нуль (верхня межа технічна, щоб задати діапазон)
    [Required(ErrorMessage = "Поле «{0}» обов'язкове.")]
    [Range(0.01, 10000000, ErrorMessage = "Поле «{0}» має бути більшим за нуль.")]
    [Display(Name = "Ціна, грн")]
    public decimal Price { get; set; }

    // кількість одиниць на складі: від 0 до 100 000
    [Required(ErrorMessage = "Поле «{0}» обов'язкове.")]
    [Range(0, 100000, ErrorMessage = "Поле «{0}» має бути від {1} до {2}.")]
    [Display(Name = "Кількість")]
    public int Quantity { get; set; }

    // короткий опис товару: необов'язковий, до 1000 символів (тип string? означає, що значення може бути порожнім)
    [StringLength(1000, ErrorMessage = "Поле «{0}» не може перевищувати {1} символів.")]
    [Display(Name = "Опис")]
    public string? Description { get; set; }

    // дата додавання товару до вітрини
    [DataType(DataType.Date)]
    [Display(Name = "Дата додавання")]
    public DateTime AddedOn { get; set; }

    // правило виділення з таблиці варіанта: менше 5 одиниць на складі означає «Закінчується»
    [Display(Name = "Закінчується")]
    public bool IsLowStock => Quantity < 5;
}
