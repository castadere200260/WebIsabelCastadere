using IsabelCastadere.Infrastructure;
using IsabelCastadere.Infrastructure.Identity;
using IsabelCastadere.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
// An explicit appsettings/environment connection string takes precedence.
// blitz.cloud injects DATABASE_URL when a managed database is linked to the app.
var configuredConnection = builder.Configuration.GetConnectionString("DefaultConnection");
var databaseUrl = Environment.GetEnvironmentVariable("DATABASE_URL");
if (string.IsNullOrWhiteSpace(configuredConnection) && !string.IsNullOrWhiteSpace(databaseUrl))
{
    builder.Configuration["ConnectionStrings:DefaultConnection"] = databaseUrl;
}

var port = Environment.GetEnvironmentVariable("PORT");
if (int.TryParse(port, out var portNumber) && portNumber is > 0 and <= 65535)
    builder.WebHost.UseUrls($"http://0.0.0.0:{portNumber}");

// blitz.cloud terminates HTTPS at its edge proxy and forwards the original scheme.
// Only the scheme is processed; client IP forwarding is deliberately disabled.
var isBlitzRuntime = !string.IsNullOrWhiteSpace(port);
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = isBlitzRuntime
        ? ForwardedHeaders.XForwardedProto
        : ForwardedHeaders.None;
    options.ForwardLimit = 1;

    if (isBlitzRuntime)
    {
        // blitz.cloud proxy addresses are dynamic; traffic reaches the app through platform ingress.
        options.KnownNetworks.Clear();
        options.KnownProxies.Clear();
    }
});

builder.Services.AddControllersWithViews();
builder.Services.AddHealthChecks();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddIdentity<AdminUser, IdentityRole>(options =>
{
    options.Password.RequiredLength = 12;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<PortfolioDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "IsabelCastadere.Admin";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = isBlitzRuntime
        ? CookieSecurePolicy.Always
        : CookieSecurePolicy.SameAsRequest;
    options.LoginPath = "/Admin/Account/Login";
    options.AccessDeniedPath = "/Admin/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("CanManageSite", policy => policy.RequireRole("Admin", "Editor"));
});

var app = builder.Build();

app.UseForwardedHeaders();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/health");
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Management}/{action=Index}/{id?}");
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var db = services.GetRequiredService<PortfolioDbContext>();
    await db.Database.MigrateAsync();
    var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("SiteInitializer");
    await SiteInitializer.InitializeAsync(services, builder.Configuration, logger);
}

if (string.Equals(
    Environment.GetEnvironmentVariable("ADMIN_RESET_ONLY"),
    "true",
    StringComparison.OrdinalIgnoreCase))
{
    app.Logger.LogInformation("Opération de réinitialisation terminée. L'application ne démarre pas en mode ADMIN_RESET_ONLY.");
    return;
}

app.Run();