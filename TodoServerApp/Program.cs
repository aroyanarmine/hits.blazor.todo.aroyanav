using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TodoServerApp.Components;
using TodoServerApp.Components.Account;
using TodoServerApp.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<IdentityRedirectManager>();
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = IdentityConstants.ApplicationScheme;
    options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
})
    .AddIdentityCookies();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContextFactory<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddIdentityCore<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Stores.SchemaVersion = IdentitySchemaVersions.Version3;
})
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

builder.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();

// Сервис рецептов (видео 4)
// builder.Services.AddScoped<IRecipeService, RecipeServiceInMemory>(); // запасной вариант
builder.Services.AddScoped<IRecipeService, RecipeServiceEfCore>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseStatusCodePagesWithReExecute("/StatusCode/{0}");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapAdditionalIdentityEndpoints();

// Наполнение базы начальными данными (видео 4)
SeedData(app);

app.Run();

// Метод для наполнения базы начальными данными (синхронный, как в видео)
static void SeedData(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<ApplicationDbContext>>();
    using var ctx = factory.CreateDbContext();

    if (!ctx.Recipes.Any())
    {
        ctx.Recipes.AddRange(
            new Recipe
            {
                Name = "Борщ",
                Description = "Классический борщ со свёклой и капустой",
                Ingredients = new List<Ingredient>
                {
                    new() { Name = "Свёкла", Quantity = 2, Unit = "шт" },
                    new() { Name = "Капуста", Quantity = 300, Unit = "г" }
                }
            },
            new Recipe
            {
                Name = "Оливье",
                Description = "Новогодний салат с картофелем и горошком",
                Ingredients = new List<Ingredient>
                {
                    new() { Name = "Картофель", Quantity = 4, Unit = "шт" },
                    new() { Name = "Горошек", Quantity = 1, Unit = "банка" }
                }
            },
            new Recipe
            {
                Name = "Блины",
                Description = "Тонкие блины на молоке",
                Ingredients = new List<Ingredient>
                {
                    new() { Name = "Молоко", Quantity = 500, Unit = "мл" },
                    new() { Name = "Мука", Quantity = 200, Unit = "г" }
                }
            },
            new Recipe
            {
                Name = "Салат Цезарь",
                Description = "Салат с курицей и сухариками",
                Ingredients = new List<Ingredient>
                {
                    new() { Name = "Курица", Quantity = 300, Unit = "г" },
                    new() { Name = "Салат романо", Quantity = 1, Unit = "уп" }
                }
            });
        ctx.SaveChanges();
    }
}



