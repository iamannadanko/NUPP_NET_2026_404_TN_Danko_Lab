using Microsoft.EntityFrameworkCore;
using Library.Common.Services;
using Library.Infrastructure;
using Library.Infrastructure.Models;
using Library.Infrastructure.Repositories;
using Library.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Налаштування контексту бази даних через DI (PostgreSQL / Supabase)
builder.Services.AddDbContext<LibraryContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("Supabase");
    if (!string.IsNullOrEmpty(connectionString))
    {
        options.UseNpgsql(connectionString);
    }
});

// 2. Реєстрація Generic Repository для сутностей через DI
builder.Services.AddScoped<IRepository<BookModel>, Repository<BookModel>>();
builder.Services.AddScoped<IRepository<ReaderModel>, Repository<ReaderModel>>();

// 3. Реєстрація асинхронного CRUD-сервісу через DI
builder.Services.AddScoped<ICrudServiceAsync<BookModel>, DbCrudServiceAsync<BookModel>>();
builder.Services.AddScoped<ICrudServiceAsync<ReaderModel>, DbCrudServiceAsync<ReaderModel>>();

// 4. Додавання MVC контролерів та представлень (Views)
builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Books}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
