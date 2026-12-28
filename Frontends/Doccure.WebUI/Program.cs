using Doccure.WebUI.Infrastructure.Http;
using Doccure.WebUI.Services.AdvancedSearchServices;
using Doccure.WebUI.Services.AppointmentServices;
using Doccure.WebUI.Services.BranchServices;
using Doccure.WebUI.Services.CartServices;
using Doccure.WebUI.Services.DoctorServices;
using Doccure.WebUI.Services.LoginServices;
using Doccure.WebUI.Services.MedicineServices;
using Doccure.WebUI.Services.OrderServices;
using Doccure.WebUI.Services.PatientServices;
using Doccure.WebUI.Services.ProductServices;
using Doccure.WebUI.Services.PrescriptionServices;
using Doccure.WebUI.Services.QueueServices;
using Doccure.WebUI.Services.RegisterServices;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

var gatewayUrl = builder.Configuration["ApiGateway:BaseUrl"];
if (!Uri.TryCreate(gatewayUrl, UriKind.Absolute, out var gatewayUri) ||
    (gatewayUri.Scheme != Uri.UriSchemeHttp && gatewayUri.Scheme != Uri.UriSchemeHttps))
{
    throw new InvalidOperationException(
        "ApiGateway:BaseUrl must be a valid absolute HTTP(S) URL.");
}

gatewayUri = new Uri(gatewayUri.AbsoluteUri.TrimEnd('/') + "/");

builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<SessionBearerTokenHandler>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = ".Doccure.WebUI.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.IsEssential = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.LoginPath = "/Login/SignIn";
        options.AccessDeniedPath = "/Error/Forbidden403";
        options.ExpireTimeSpan = TimeSpan.FromDays(14);
        options.SlidingExpiration = false;
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireAuthenticatedUser().RequireRole("Admin"));
    options.AddPolicy("PatientOnly", policy => policy.RequireAuthenticatedUser().RequireRole("Patient"));
    options.AddPolicy("AdminOrPatient", policy => policy.RequireAuthenticatedUser().RequireRole("Admin", "Patient"));
});

var redisConnection =
    builder.Configuration.GetConnectionString("Redis")
    ?? builder.Configuration["Redis:ConnectionString"]
    ?? "localhost:6379,abortConnect=false";

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = redisConnection;
    options.InstanceName = "Doccure:WebUI:";
});

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromDays(14);

    options.Cookie.Name = ".Doccure.WebUI.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
});

builder.Services.AddHttpClient("IdentityRefresh", client =>
{
    client.BaseAddress = gatewayUri;
    client.Timeout = TimeSpan.FromSeconds(20);
});

builder.Services.AddHttpClient<ILoginService, LoginService>(client =>
{
    client.BaseAddress = gatewayUri;
    client.Timeout = TimeSpan.FromSeconds(30);
});

builder.Services.AddHttpClient<IRegisterService, RegisterService>(client =>
{
    client.BaseAddress = gatewayUri;
    client.Timeout = TimeSpan.FromSeconds(30);
});

void AddGatewayClient<TService, TImplementation>()
    where TService : class
    where TImplementation : class, TService
{
    builder.Services
        .AddHttpClient<TService, TImplementation>(client =>
        {
            client.BaseAddress = gatewayUri;
            client.Timeout = TimeSpan.FromSeconds(30);
        })
        .AddHttpMessageHandler<SessionBearerTokenHandler>();
}

AddGatewayClient<IAdvancedSearchService, AdvancedSearchService>();
AddGatewayClient<IAppointmentService, AppointmentService>();
AddGatewayClient<IBranchService, BranchService>();
AddGatewayClient<IDoctorService, DoctorService>();
AddGatewayClient<IMedicineService, MedicineService>();
AddGatewayClient<IProductService, ProductService>();
AddGatewayClient<IOrderService, OrderService>();
AddGatewayClient<IPatientService, PatientService>();
AddGatewayClient<ICartService, CartService>();
AddGatewayClient<IQueueService, QueueService>();
AddGatewayClient<IPrescriptionService, PrescriptionService>();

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
app.UseAuthentication();
app.UseAuthorization();
app.UseStatusCodePagesWithReExecute("/Error/NotFound404");

app.MapStaticAssets();
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
