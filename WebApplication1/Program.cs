using E_commerce.Services;
using System.Globalization;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("E_commerceContext") ?? throw new InvalidOperationException("Connection string 'E_commerceContext' not found.");

builder.Services.AddDbContext<E_commerceContext>(options => options.UseSqlServer(connectionString));

// Add services to the container.
builder.Services.AddRazorPages();
// Le stockage de la session (en mémoire pour l'instant, Redis à l'étape 4)
builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);   // panier effacé après 30 min d'inactivité
    options.Cookie.HttpOnly = true;                    // le cookie n'est pas lisible en JavaScript
    options.Cookie.IsEssential = true;
});

builder.Services.AddHttpContextAccessor();
//quand une page demande un IPanierService, on lui fournit un PanierService
// c est l injection des dependances
builder.Services.AddScoped<IPanierService, PanierService>();

var app = builder.Build();

var cultures = new[] { "fr-FR", "en-US", "en-GB", "ar-MA", "fr-MA" }
    .Select(c => new CultureInfo(c))
    .ToList();

app.UseRequestLocalization(new RequestLocalizationOptions
{
    ///DefaultRequestCulture = new RequestCulture("fr-FR"),
    SupportedCultures = cultures,
    SupportedUICultures = cultures
});

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();
app.UseSession();
app.MapRazorPages()
   .WithStaticAssets();

app.UseAuthorization();

app.MapStaticAssets();


app.Run();
