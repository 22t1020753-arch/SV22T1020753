using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Options;
using SV22T1020753.Shop.Models;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

// --- TẮT CHÍNH SÁCH CHẶN COOKIE (Bảo hiểm thêm cho Session) ---
builder.Services.Configure<CookiePolicyOptions>(options =>
{
    options.CheckConsentNeeded = context => false;
    options.MinimumSameSitePolicy = SameSiteMode.None;
});

// 1. Thêm các dịch vụ vào Container (builder.Services)
builder.Services.AddHttpContextAccessor();
builder.Services.AddControllersWithViews()
                .AddMvcOptions(option =>
                {
                    option.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
                });

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = "CustomerAuth";
    options.DefaultSignInScheme = "CustomerAuth";
    options.DefaultChallengeScheme = "CustomerAuth";
})
.AddCookie("CustomerAuth", options =>
{
    options.Cookie.Name = "LiteCommerce.Customer";
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromDays(7);
    options.SlidingExpiration = true;
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
});


// Cấu hình Session (CHỈ GỌI 1 LẦN DUY NHẤT)
builder.Services.AddSession(options => {
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true; // Rất quan trọng
    options.Cookie.Name = ".LiteCommerce.Session";
});

var app = builder.Build();

// --- BẬT CÔNG TẮC CHO APPLICATION CONTEXT HOẠT ĐỘNG ---
var httpContextAccessor = app.Services.GetRequiredService<IHttpContextAccessor>();
var env = app.Environment;
var config = app.Configuration;

// GỌI HÀM NÀY ĐỂ TRUYỀN DỮ LIỆU VÀO CẤU HÌNH CONTEXT
SV22T1020753.Shop.ApplicationContext.Configure(httpContextAccessor, env, config);


// 3. Khởi tạo cấu hình BusinessLayers (ConnectionString)
string connectionString = builder.Configuration.GetConnectionString("LiteCommerceDB")
    ?? throw new InvalidOperationException("ConnectionString 'LiteCommerceDB' not found.");
SV22T1020753.BusinessLayers.Configuration.Initialize(connectionString);


// 4. Cấu hình HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();

// Ép dùng Cookie Policy đã cấu hình ở trên
app.UseCookiePolicy();

app.UseRouting();

// Bắt buộc UseSession nằm ở đây
app.UseSession();

// Authentication phải đứng trước Authorization
app.UseAuthentication();
app.UseAuthorization();

// Configure default format (Văn hóa tiếng Việt)
var cultureInfo = new CultureInfo("vi-VN");
CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;

// Configure Routing
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();