using System.ComponentModel.DataAnnotations;

namespace TechStore.Models;

// довідкова сутність («один»): категорія товарів
public class Category
{
    // первинний ключ; за угодою EF Core властивість Id стає ключем з автоінкрементом
    [Display(Name = "№")]
    public int Id { get; set; }

    // назва категорії: обов'язкова, від 2 до 100 символів
    [Required(ErrorMessage = "Поле «{0}» обов'язкове.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Поле «{0}» має містити від {2} до {1} символів.")]
    [Display(Name = "Назва")]
    public string Name { get; set; } = "";

    // короткий опис категорії: необов'язковий, до 500 символів
    [StringLength(500, ErrorMessage = "Поле «{0}» не може перевищувати {1} символів.")]
    [Display(Name = "Опис")]
    public string? Description { get; set; }

    // колекція товарів категорії: сторона «багато» зв'язку «один до багатьох»
    public List<Product> Products { get; set; } = new();
}
