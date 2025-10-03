using DocShare.Options;
using DocShare.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<DocumentOptions>(builder.Configuration.GetSection("DocumentOptions"));

//builder.Services.AddSingleton<IAdAuthService, AdAuthService>();
builder.Services.AddSingleton<IAdAuthService, DummyAuthService>();
builder.Services.AddSingleton<IPdfService, PdfService>();
builder.Services.AddSingleton<IOfficeConversionService, OfficeConversionService>();

builder.Services.AddHttpClient();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.Cookie.Name = "DocAuth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Strict;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
    });

builder.Services.AddAuthorization();

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = 429; // Limit aþýldýðýnda dönecek HTTP kodu
    options.AddPolicy("LoginPolicy", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            // partition key: istemcinin IP adresi (string)
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            partition => new FixedWindowRateLimiterOptions
            {
                Window = TimeSpan.FromMinutes(1), //1 dakikalýk sabit bir zaman penceresi tanýmlandý
                PermitLimit = 10, //Bu bir dakikada en fazla 10 istek yapýlabilir
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 0 //10 istekten sonrasý kuyruða alýnmayacak red edilecek
            }));
    options.AddPolicy("GlobalPolicy", context =>
       RateLimitPartition.GetTokenBucketLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            partition => new TokenBucketRateLimiterOptions
            {
                TokenLimit = 100,
                TokensPerPeriod = 20, //Her 10 saniyede 20 token yenileniyor
                ReplenishmentPeriod = TimeSpan.FromSeconds(10),
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 0
            }));
});

builder.Services.AddControllersWithViews();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Documents}/{action=Index}/{id?}");

app.Run();