// створюємо будівельник застосунку; він завантажує конфігурацію, налаштовує журналювання і вебсервер kestrel
var builder = WebApplication.CreateBuilder(args);

// реєструємо в контейнері залежностей сервіси, потрібні для роботи сторінок razor
builder.Services.AddRazorPages();

// будуємо застосунок; після цього рядка нові сервіси вже не додаються
var app = builder.Build();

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

// перенаправляємо запити з http на https (код стану 307)
app.UseHttpsRedirection();
// віддаємо статичні файли з папки wwwroot і завершуємо обробку, якщо файл знайдено
app.UseStaticFiles();

// визначаємо, яка кінцева точка відповідає адресі запиту
app.UseRouting();

// перевіряємо права доступу до знайденої кінцевої точки
app.UseAuthorization();

// створюємо кінцеві точки для всіх сторінок із папки Pages
app.MapRazorPages();

// найпростіша кінцева точка без сторінки: перевірка працездатності сайту
app.MapGet("/ping", () => $"pong {DateTime.Now:HH:mm:ss}");

// запускаємо вебсервер і блокуємо потік до зупинки застосунку
app.Run();
