// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W3-01 – xác thực cookie, ba vai trò, chặn truy cập trái quyền ở máy chủ (tuần 3, nhánh feature/tuan-xac-thuc)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WarehouseManager.Web.Data;
using WarehouseManager.Web.Models.Entities;

namespace WarehouseManager.Web.Areas.Identity.Pages.Account;

public class LoginModel(AppDbContext context, IPasswordHasher<User> passwordHasher) : PageModel
{

    [BindProperty]
    public string UserName { get; set; } = string.Empty;

    [BindProperty]
    public string Password { get; set; } = string.Empty;

    public string? Error { get; private set; }

    public void OnGet(string? returnUrl = null) { }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        if (string.IsNullOrWhiteSpace(UserName) || string.IsNullOrWhiteSpace(Password))
        {
            Error = "Vui lòng nhập đủ tên đăng nhập và mật khẩu.";
            return Page();
        }

        var user = await context.Users.Include(u => u.Role)
            .SingleOrDefaultAsync(u => u.UserName == UserName);
        if (user is null || !user.IsActive)
        {
            Error = "Tài khoản không tồn tại hoặc đã bị khoá.";
            return Page();
        }

        var check = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, Password);
        if (check == PasswordVerificationResult.Failed)
        {
            Error = "Mật khẩu không đúng.";
            return Page();
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.UserName),
            new(ClaimTypes.GivenName, user.FullName),
            new(ClaimTypes.Role, user.Role?.Code ?? "NhanVienKho"),
        };
        var principal = new ClaimsPrincipal(
            new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme, principal,
            new AuthenticationProperties { IsPersistent = false });

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }
        // Bản đầy đủ: chỉ định rõ area rỗng, nếu không RedirectToAction sẽ thừa hưởng
        // area Identity của trang đăng nhập và chuyển tới /Identity/Stock (404).
        return RedirectToAction("Index", "Stock", new { area = "" });
    }
}
