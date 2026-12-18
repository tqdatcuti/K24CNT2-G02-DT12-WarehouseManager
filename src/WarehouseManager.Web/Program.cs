// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W7-01/W7-02 – 46 ca kiểm thử, rà soát bảo mật, đóng lỗi mức Cao (tuần 7, nhánh feature/tuan-kiem-thu)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WarehouseManager.Services;
using WarehouseManager.Web.Data;
using WarehouseManager.Web.Models.Entities;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// Migration nằm trong project Web (src/WarehouseManager.Web/Migrations)
// nên phải chỉ định rõ assembly chứa migration.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("Default"),
        sql => sql.MigrationsAssembly("WarehouseManager.Web")));

// Băm mật khẩu và các nghiệp vụ dùng chung.
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddScoped<StockLedger>();
builder.Services.AddScoped<WarehouseService>();
builder.Services.AddScoped<ItemService>();
builder.Services.AddScoped<ReceiptService>();
builder.Services.AddScoped<IssueService>();
builder.Services.AddScoped<StockQueryService>();
builder.Services.AddScoped<StocktakeService>();
builder.Services.AddScoped<ReportService>();
builder.Services.AddScoped<ExcelExporter>();
builder.Services.AddScoped<SupportServices>();

// Đăng nhập bằng cookie; ba vai trò được ghi vào claim lúc đăng nhập.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Identity/Account/Login";
        options.LogoutPath = "/Identity/Account/Logout";
        options.AccessDeniedPath = "/Identity/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Cookie.Name = "WarehouseManager.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
    });

builder.Services.AddAuthorization();

// Gửi token chống CSRF qua header để các lời gọi fetch cũng được bảo vệ.
builder.Services.AddAntiforgery(options => options.HeaderName = "X-CSRF-TOKEN");

var app = builder.Build();

// Nâng cấp cơ sở dữ liệu rồi bổ sung vai trò và tài khoản demo nếu còn thiếu.
await DbSeeder.RunAsync(app.Services);

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Identity/Account/AccessDenied");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// Chặn trình duyệt đoán kiểu nội dung và nhúng trang vào khung lạ.
app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    context.Response.Headers["Referrer-Policy"] = "same-origin";
    await next();
});

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Stock}/{action=Index}/{id?}")
    .WithStaticAssets();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Stock}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();

public partial class Program { }
