using System.Globalization;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using BiblioApp.Data;
using BiblioApp.Services;

var builder = WebApplication.CreateBuilder(args);

// ── Culture (French date format) ──────────────────────────────────
var culture = new CultureInfo("fr-FR");
CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new Microsoft.AspNetCore.Localization.RequestCulture(culture);
    options.SupportedCultures = new[] { culture };
    options.SupportedUICultures = new[] { culture };
});

// ── Database ──────────────────────────────────────────────────────
builder.Services.AddDbContext<BiblioContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// ── MVC ───────────────────────────────────────────────────────────
builder.Services.AddControllersWithViews();

// ── Email settings (from appsettings.json) ────────────────────────
builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection("EmailSettings"));

// ── Email service (scoped — new instance per request/scope) ───────
builder.Services.AddScoped<IEmailService, EmailService>();

// ── Background service (singleton — runs for app lifetime) ────────
builder.Services.AddHostedService<DeadlineCheckerService>();

// ─────────────────────────────────────────────────────────────────
var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseRequestLocalization();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();