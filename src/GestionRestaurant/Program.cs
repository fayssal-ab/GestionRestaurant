using System.Globalization;
using GestionRestaurant.Data;
using GestionRestaurant.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Base de données SQL Server
builder.Services.AddDbContext<RestaurantContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("RestaurantDb")));

builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<CommandeService>();
builder.Services.AddScoped<VenteService>();
builder.Services.AddScoped<ActivationService>();
builder.Services.AddScoped<MotDePasseOublieService>();
builder.Services.AddMemoryCache();

// Emails : sans compte configuré, en développement, le message s'affiche dans la console
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("Email"));
if (builder.Environment.IsDevelopment() && string.IsNullOrEmpty(builder.Configuration["Email:Utilisateur"]))
{
    builder.Services.AddScoped<IEmailService, ConsoleEmailService>();
}
else
{
    builder.Services.AddScoped<IEmailService, SmtpEmailService>();
}

// Connexion par cookie : où envoyer l'utilisateur s'il n'est pas connecté ou s'il n'a pas le droit
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
    });

var app = builder.Build();

// Même format de nombres sur Windows (français) et Linux :
// le point pour les décimales, comme les champs <input type="number">.
var culture = new CultureInfo("fr-FR");
culture.NumberFormat.NumberDecimalSeparator = ".";
CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;

// Crée / met à jour la base et ajoute le premier gérant
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<RestaurantContext>();
    DbInitializer.Initialiser(db);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
