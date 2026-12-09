using CampusEvents.Data;
using CampusEvents.Services;
using CampusEvents.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Temporary academic demonstration with fictional data only.
var allowInsecureDemo =
    builder.Environment.IsProduction() &&
    builder.Configuration.GetValue<bool>("Demo:AllowInsecureHttp");

builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<TimeProvider>(new CampusTimeProvider());

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
	?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
	options.User.RequireUniqueEmail = true;
	options.Password.RequiredLength = 8;
	options.Password.RequireDigit = true;
	options.Password.RequireLowercase = true;
	options.Password.RequireUppercase = true;
	options.Password.RequireNonAlphanumeric = false;
	options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.ConfigureApplicationCookie(options =>
{
	options.LoginPath = "/Account/Login";
	options.AccessDeniedPath = "/Account/AccessDenied";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = allowInsecureDemo
        ? CookieSecurePolicy.SameAsRequest
        : CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Lax;
});

builder.Services.AddScoped<RegistrationService>();
builder.Services.Configure<SecurityStampValidatorOptions>(options => options.ValidationInterval = TimeSpan.Zero);
var app = builder.Build();

// Explicit offline operator command; never reachable over HTTP.
if (app.Configuration["Bootstrap:Enabled"] == "true")
{
    using var scope = app.Services.CreateScope();
    await ProductionBootstrap.RunAsync(scope.ServiceProvider, app.Configuration);
    return;
}

if (!app.Environment.IsDevelopment())
{
	app.UseExceptionHandler("/Home/Error");
	app.UseHsts();
}

if (!allowInsecureDemo)
{
    app.UseHttpsRedirection();
}
app.UseStaticFiles();

// Production HTTP read-only protection.
if (app.Environment.IsProduction() && !allowInsecureDemo)
{
    app.Use(async (context, next) =>
    {
        if (!context.Request.IsHttps)
        {
            var path = context.Request.Path;

            var publicPage =
                path == "/" ||
                path == "/Home" ||
                path == "/Home/Index" ||
                path == "/Home/Privacy" ||
                path == "/Events" ||
                path == "/Events/Index" ||
                path.StartsWithSegments("/Events/Details");

            var readMethod =
                HttpMethods.IsGet(context.Request.Method) ||
                HttpMethods.IsHead(context.Request.Method);

            if (!publicPage || !readMethod)
            {
                context.Response.StatusCode = 403;
                context.Response.ContentType = "text/plain; charset=utf-8";
                context.Response.Headers["Cache-Control"] = "no-store";

                await context.Response.WriteAsync(
                    "Secure HTTPS access is required for this operation. " +
                    "The public event catalog remains available.");

                return;
            }
        }

        await next(context);
    });
}

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}").WithStaticAssets();

if (app.Environment.IsDevelopment() && app.Configuration["SeedAccounts:Enabled"] == "true")
{
	using var scope = app.Services.CreateScope();
	var services = scope.ServiceProvider;
	var context = services.GetRequiredService<ApplicationDbContext>();
	await DbInitializer.SeedAsync(context, services.GetRequiredService<TimeProvider>());
	await IdentitySeedData.SeedAsync(services, builder.Configuration);
}

app.Run();

// Allows the existing integration-test project to host the real application.
public partial class Program { }
