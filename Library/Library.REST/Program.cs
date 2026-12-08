using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Library.Common.Services;
using Library.Infrastructure;
using Library.Infrastructure.Models;
using Library.Infrastructure.Repositories;
using Library.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Налаштування контексту бази даних через DI (PostgreSQL / Supabase)
builder.Services.AddDbContext<LibraryContext>(options =>
{
    var connectionString = Environment.GetEnvironmentVariable("SUPABASE_CONNECTION_STRING")
        ?? builder.Configuration.GetConnectionString("Supabase");

    if (!string.IsNullOrEmpty(connectionString))
    {
        options.UseNpgsql(connectionString);
    }
});

// 2. Реєстрація ASP.NET Core Identity з підтримкою Bearer-токенів та ролей
builder.Services.AddAuthorization();
builder.Services.AddIdentityApiEndpoints<LibraryUser>(options =>
    {
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequiredLength = 6;
        options.User.RequireUniqueEmail = true;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<LibraryContext>();

// 3. Реєстрація Generic Repository для сутностей через DI
builder.Services.AddScoped<IRepository<BookModel>, Repository<BookModel>>();
builder.Services.AddScoped<IRepository<ReaderModel>, Repository<ReaderModel>>();
builder.Services.AddScoped<IRepository<BookRentalModel>, Repository<BookRentalModel>>();

// 4. Реєстрація асинхронного CRUD-сервісу через DI
builder.Services.AddScoped<ICrudServiceAsync<BookModel>, DbCrudServiceAsync<BookModel>>();
builder.Services.AddScoped<ICrudServiceAsync<ReaderModel>, DbCrudServiceAsync<ReaderModel>>();

// 5. Додавання контролерів
builder.Services.AddControllers();

// 6. Налаштування Swagger документації з підтримкою Bearer-авторизації
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Library REST API (Lab 5 — Identity & Roles)",
        Version = "v1",
        Description = "REST API бібліотеки з ASP.NET Core Identity, Bearer-токенами та ролями (User, Librarian, Admin)."
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "Bearer",
        In = ParameterLocation.Header,
        Description = "Введіть Bearer-токен, отриманий після виклику POST /login (без слова Bearer — Swagger додасть його автоматично)."
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});

var app = builder.Build();

// 7. Автоматичне створення ролей (User, Librarian, Admin) та тестових акаунтів при старті
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var dbContext = services.GetRequiredService<LibraryContext>();
        await dbContext.Database.MigrateAsync();

        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<LibraryUser>>();

        string[] roles = { "User", "Librarian", "Admin" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        await SeedUserAsync(userManager, "user@library.com", "User123!", "Звичайний Користувач", "User");
        await SeedUserAsync(userManager, "librarian@library.com", "Librarian123!", "Бібліотекар Олена", "Librarian");
        await SeedUserAsync(userManager, "admin@library.com", "Admin123!", "Адміністратор Анна", "Admin");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[Seed Warning]: {ex.Message}");
    }
}

// 8. Налаштування Swagger UI (доступний на кореневій адресі "/" та "/swagger")
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Library REST API v1");
    c.RoutePrefix = string.Empty;
});

app.UseHttpsRedirection();

// 9. Middleware аутентифікації та авторизації (обов'язково у такому порядку!)
app.UseAuthentication();
app.UseAuthorization();

// 10. Вбудовані кінцеві точки ASP.NET Core Identity (/register, /login, /refresh тощо)
app.MapIdentityApi<LibraryUser>();

app.MapControllers();

app.Run();

static async Task SeedUserAsync(
    UserManager<LibraryUser> userManager,
    string email,
    string password,
    string fullName,
    string role)
{
    var existing = await userManager.FindByEmailAsync(email);
    if (existing == null)
    {
        var user = new LibraryUser
        {
            UserName = email,
            Email = email,
            FullName = fullName,
            EmailConfirmed = true,
            IsActive = true
        };
        var result = await userManager.CreateAsync(user, password);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, role);
        }
    }
    else if (!await userManager.IsInRoleAsync(existing, role))
    {
        await userManager.AddToRoleAsync(existing, role);
    }
}
