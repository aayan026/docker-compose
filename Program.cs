using Microsoft.EntityFrameworkCore;
using TodoApp.Mvc.Data;

var builder = WebApplication.CreateBuilder(args);

// Connection string: env dəyişənlərdən və ya appsettings-dən gəlir
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Host=db;Port=5432;Database=todoapp_db;Username=postgres;Password=postgres";

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Tətbiq açılanda verilənlər bazasını avtomatik yaratmaq/migrasiya etmək
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    for (int i = 0; i < 10; i++)
    {
        try
        {
            db.Database.EnsureCreated();
            break;
        }
        catch
        {
            Thread.Sleep(2000); // DB hələ hazır olmaya bilər, gözləyirik
        }
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();

app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Tasks}/{action=Index}/{id?}");

app.Run();
