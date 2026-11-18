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

// 4. Додавання контролерів
builder.Services.AddControllers();

// 5. Налаштування Swagger документації
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 6. Налаштування Swagger UI (доступний на кореневій адресі "/" та "/swagger")
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Library REST API v1");
    c.RoutePrefix = string.Empty;
});

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
