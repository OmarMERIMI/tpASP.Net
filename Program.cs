using Microsoft.AspNetCore.Mvc.Filters;
using tpASP.Net.Filters;
using tpASP.Net.Services;
using tpASP.Net.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Durée d'expiration de la session
    options.Cookie.HttpOnly = true; // Sécurité : cookie accessible uniquement par HTTP
    options.Cookie.IsEssential = true; // Nécessaire même sans consentement RGPD
    options.Cookie.Name = ".tpASP.Net.Session"; // Nom du cookie de session
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // Utiliser HTTPS
});
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ISessionService, SessionService>();
builder.Services.AddScoped<ValidationFilter>();
builder.Services.AddScoped<LoggingFilter>();
builder.Services.AddScoped<ExceptionFilter>();
builder.Services.AddScoped<ThemeFilter>();
builder.Services.AddScoped<AuthFilter>();
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();
builder.Logging.AddFilter("Microsoft", LogLevel.Warning);
builder.Logging.AddFilter("System", LogLevel.Warning);
builder.Logging.AddFilter("tpASP.Net", LogLevel.Debug);

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseSession();

app.UseAuthorization();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Login}/{id?}");

app.Run();