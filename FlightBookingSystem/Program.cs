using Microsoft.EntityFrameworkCore;
using FlightBookingSystem.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// Добавяне на необходимите услуги за приложението
builder.Services.AddControllersWithViews(); // За MVC контролери

// Добавяне на контекста за базата данни
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Други услуги могат да се добавят по-късно (например Identity, аутентикация и т.н.)

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.EnsureCreated(); // Създава базата автоматично, ако не съществува
}
// Настройка на мидълуери за приложението
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage(); // Показване на грешки при разработка
}
else
{
    app.UseExceptionHandler("/Home/Error"); // Обработка на грешки
    app.UseHsts(); // Използване на HSTS (HTTP Strict Transport Security)
}

app.UseHttpsRedirection(); // Пренасочване към HTTPS
app.UseStaticFiles(); // Разрешаваме използването на статични файлове (CSS, JS, изображения)

// Настройка на рутинга (за контролери и изгледи)
app.UseRouting();

// Тук регистрираме рутите директно
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Loading}/{id?}");

app.Run();
