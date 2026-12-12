// простір імен для класів культури (мови й формату чисел)
using System.Globalization;
// простір імен для налаштування культури запиту
using Microsoft.AspNetCore.Localization;
// простір імен ef core (метод UseSqlServer)
using Microsoft.EntityFrameworkCore;
// простір імен із класом контексту бази даних
using TechStore.Data;

// створюємо будівельник застосунку; він завантажує конфігурацію, налаштовує журналювання і вебсервер kestrel
var builder = WebApplication.CreateBuilder(args);

// реєструємо в контейнері залежностей сервіси, потрібні для роботи сторінок razor
builder.Services.AddRazorPages()
    .AddMvcOptions(options =>
    {
        // не вважаємо поля типу string без знака «?» обов'язковими автоматично: обов'язковість задано атрибутами [Required]
        options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
        // повідомлення прив'язки моделі українською (порожнє або нечислове значення в числовому полі)
        options.ModelBindingMessageProvider.SetValueMustNotBeNullAccessor(_ => "Вкажіть значення.");
        options.ModelBindingMessageProvider.SetValueMustBeANumberAccessor(field => $"Поле «{field}» має бути числом.");
        options.ModelBindingMessageProvider.SetAttemptedValueIsInvalidAccessor((value, field) => $"Значення «{value}» некоректне для поля «{field}».");
        options.ModelBindingMessageProvider.SetValueIsInvalidAccessor(value => $"Значення «{value}» некоректне.");
    });

// реєструємо контекст бази даних: провайдер sql server і рядок підключення з appsettings.json (час життя Scoped: один екземпляр на запит)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// сесія: сервер зберігає вміст кошика між запитами; для зберігання даних сесії потрібен кеш (тут – у пам'яті застосунку)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    // сесія закінчується після 30 хвилин без запитів
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    // файл cookie сесії недоступний для скриптів на сторінці
    options.Cookie.HttpOnly = true;
    // cookie потрібен для роботи кошика, тому не залежить від згоди на cookie
    options.Cookie.IsEssential = true;
    options.Cookie.Name = ".TechStore.Session";
});

// будуємо застосунок; після цього рядка нові сервіси вже не додаються
var app = builder.Build();

// під час запуску заповнюємо базу тестовими даними, якщо таблиці порожні (рівень 3)
using (var scope = app.Services.CreateScope())
{
    // scope потрібен, бо контекст має час життя Scoped, а застосунок ще не обробляє запитів
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    DbInitializer.Seed(db);
}

// власний middleware: вимірює час обробки кожного запиту і записує його в журнал
app.Use(async (context, next) =>
{
    // запускаємо секундомір перед передачею запиту далі по конвеєру
    var sw = System.Diagnostics.Stopwatch.StartNew();
    // передаємо запит наступному компоненту і чекаємо, поки він завершить обробку
    await next(context);
    // записуємо в журнал метод, шлях, код стану і час обробки запиту в мілісекундах
    app.Logger.LogInformation("{Method} {Path} -> {Status} ({Ms} мс)",
        context.Request.Method, context.Request.Path,
        context.Response.StatusCode, sw.ElapsedMilliseconds);
});

// перевіряємо, чи застосунок працює не в середовищі розробки
if (!app.Environment.IsDevelopment())
{
    // замість детального опису помилки показуємо сторінку /Error
    app.UseExceptionHandler("/Error");
    // додаємо заголовок hsts: браузер надалі працюватиме з сайтом лише через https
    app.UseHsts();
}

// для відповідей без тіла (404, 400 тощо) показуємо власну сторінку замість порожньої сторінки браузера; код стану відповіді зберігається
app.UseStatusCodePagesWithReExecute("/StatusCode", "?code={0}");

// перенаправляємо запити з http на https (код стану 307)
app.UseHttpsRedirection();
// віддаємо статичні файли з папки wwwroot і завершуємо обробку, якщо файл знайдено
app.UseStaticFiles();

// фіксуємо культуру запиту en-US: поле type="number" надсилає дробові числа з крапкою (899.50),
// а прив'язка моделі за культури uk-UA очікувала б кому
var requestCulture = new CultureInfo("en-US");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(requestCulture),
    SupportedCultures = new List<CultureInfo> { requestCulture },
    SupportedUICultures = new List<CultureInfo> { requestCulture }
});

// визначаємо, яка кінцева точка відповідає адресі запиту
app.UseRouting();

// підключаємо сесію; вона має стояти до кінцевих точок, інакше сторінки не зможуть читати кошик
app.UseSession();

// перевіряємо права доступу до знайденої кінцевої точки
app.UseAuthorization();

// створюємо кінцеві точки для всіх сторінок із папки Pages
app.MapRazorPages();

// найпростіша кінцева точка без сторінки: перевірка працездатності сайту
app.MapGet("/ping", () => $"pong {DateTime.Now:HH:mm:ss}");

// запускаємо вебсервер і блокуємо потік до зупинки застосунку
app.Run();
