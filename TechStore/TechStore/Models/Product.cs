using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TechStore.Validation;

namespace TechStore.Models;

// основна сутність варіанта 5 («багато»): товар інтернет-вітрини
public class Product
{
    // унікальний номер товару (первинний ключ)
    [Display(Name = "№")]
    public int Id { get; set; }

    // назва товару: обов'язкова, від 2 до 150 символів
    [Required(ErrorMessage = "Поле «{0}» обов'язкове.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Поле «{0}» має містити від {2} до {1} символів.")]
    [Display(Name = "Назва")]
    public string Name { get; set; } = "";

    // артикул (sku) у форматі AAA-0000; на нього в контексті накладено унікальний індекс
    [Required(ErrorMessage = "Поле «{0}» обов'язкове.")]
    [RegularExpression(@"^[A-Z]{3}-[0-9]{4}$", ErrorMessage = "Поле «{0}» має формат AAA-0000: три великі латинські літери, дефіс і чотири цифри (наприклад, CPU-0001).")]
    [SkuFormat]
    [Display(Name = "Артикул (SKU)")]
    public string Sku { get; set; } = "";

    // зовнішній ключ на категорію (за угодою ім'я складається з назви навігаційної властивості та Id)
    [Display(Name = "Категорія")]
    public int CategoryId { get; set; }

    // навігаційна властивість: пов'язана категорія; тип Category? не вимагає її заповнення у формі
    public Category? Category { get; set; }

    // назва категорії рядком; у базі не зберігається ([NotMapped]), потрібна сторінкам, що тимчасово працюють зі старим сховищем ProductStore (до дня 7)
    [NotMapped]
    [Required(ErrorMessage = "Оберіть категорію.")]
    [Display(Name = "Категорія")]
    public string CategoryName { get; set; } = "";

    // ціна товару в гривнях: більша за нуль; тип стовпця в базі задано явно
    [Required(ErrorMessage = "Поле «{0}» обов'язкове.")]
    [Range(0.01, 10000000, ErrorMessage = "Поле «{0}» має бути більшим за нуль.")]
    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Ціна, грн")]
    public decimal Price { get; set; }

    // кількість одиниць на складі: від 0 до 100 000
    [Required(ErrorMessage = "Поле «{0}» обов'язкове.")]
    [Range(0, 100000, ErrorMessage = "Поле «{0}» має бути від {1} до {2}.")]
    [Display(Name = "Кількість")]
    public int Quantity { get; set; }

    // короткий опис товару: необов'язковий, до 1000 символів
    [StringLength(1000, ErrorMessage = "Поле «{0}» не може перевищувати {1} символів.")]
    [Display(Name = "Опис")]
    public string? Description { get; set; }

    // дата додавання товару до вітрини
    [DataType(DataType.Date)]
    [Display(Name = "Дата додавання")]
    public DateTime AddedOn { get; set; }

    // ознака активності товару: нова властивість для другої міграції (рівень 3); за замовчуванням товар активний
    [Display(Name = "Активний")]
    public bool IsActive { get; set; } = true;

    // правило виділення з таблиці варіанта: менше 5 одиниць на складі означає «Закінчується»; властивість без set у базу не потрапляє
    [Display(Name = "Закінчується")]
    public bool IsLowStock => Quantity < 5;
}
