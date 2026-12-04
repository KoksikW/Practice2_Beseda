using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace TechStore.Validation;

// власний атрибут перевірки: артикул має формат AAA-0000 (три великі латинські літери, дефіс, чотири цифри)
public class SkuFormatAttribute : ValidationAttribute
{
    // \z означає кінець рядка; на відміну від $ він не пропускає значення з символом переходу на новий рядок наприкінці
    private static readonly Regex Pattern = new(@"^[A-Z]{3}-[0-9]{4}\z");

    public SkuFormatAttribute()
    {
        // {0} замінюється назвою поля з атрибута [Display]
        ErrorMessage = "Поле «{0}» має формат AAA-0000: три великі латинські літери, дефіс і чотири цифри (наприклад, CPU-0001).";
    }

    // повертає true, якщо значення допустиме
    public override bool IsValid(object? value)
    {
        // порожнє значення не перевіряємо: обов'язковість контролює атрибут [Required]
        if (value is not string text || text.Length == 0) return true;

        return Pattern.IsMatch(text);
    }
}
