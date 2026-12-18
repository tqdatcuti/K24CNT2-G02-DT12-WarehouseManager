// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WarehouseManager.Controllers;

[Authorize(Roles = "Admin")]
public class UsersController(UserManager<IdentityUser> userMgr, RoleManager<IdentityRole> roleMgr) : Controller
{
    public async Task<IActionResult> Index()
    {
        var users = await userMgr.Users.AsNoTracking().ToListAsync();
        var userRoles = new Dictionary<string, string>();

        foreach (var u in users)
        {
            var roles = await userMgr.GetRolesAsync(u);
            userRoles[u.Id] = roles.FirstOrDefault() ?? "";
        }

        ViewData["Title"] = "Quản trị tài khoản";
        ViewBag.UserRoles = userRoles;
        return View(users);
    }

    public async Task<IActionResult> Create()
    {
        ViewData["Title"] = "Tạo tài khoản mới";
        ViewBag.Roles = await roleMgr.Roles.Select(r => r.Name!).ToListAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string email, string password, string fullName, string role)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            ModelState.AddModelError("", "Email và mật khẩu là bắt buộc.");
        }

        if (ModelState.IsValid)
        {
            var user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            var result = await userMgr.CreateAsync(user, password);

            if (result.Succeeded)
            {
                if (!string.IsNullOrWhiteSpace(role))
                    await userMgr.AddToRoleAsync(user, role);

                // Store fullName as a claim
                if (!string.IsNullOrWhiteSpace(fullName))
                {
                    await userMgr.AddClaimAsync(user, new System.Security.Claims.Claim("FullName", fullName));
                }

                TempData["Message"] = "Đã tạo tài khoản.";
                return RedirectToAction(nameof(Index));
            }

            foreach (var e in result.Errors)
                ModelState.AddModelError("", e.Description);
        }

        ViewData["Title"] = "Tạo tài khoản mới";
        ViewBag.Roles = await roleMgr.Roles.Select(r => r.Name!).ToListAsync();
        return View();
    }

    public async Task<IActionResult> Edit(string id)
    {
        var user = await userMgr.FindByIdAsync(id);
        if (user is null) return NotFound();

        var roles = await userMgr.GetRolesAsync(user);
        var allRoles = await roleMgr.Roles.Select(r => r.Name!).ToListAsync();
        var claims = await userMgr.GetClaimsAsync(user);
        var fullName = claims.FirstOrDefault(c => c.Type == "FullName")?.Value ?? "";

        ViewData["Title"] = $"Sửa tài khoản {user.Email}";
        ViewBag.Roles = allRoles;
        ViewBag.UserId = id;
        ViewBag.FullName = fullName;
        ViewBag.CurrentRole = roles.FirstOrDefault() ?? "";
        ViewBag.IsActive = !(user.LockoutEnd is not null && user.LockoutEnd > DateTimeOffset.UtcNow);
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, string role, string fullName, bool isActive, string? newPassword)
    {
        var user = await userMgr.FindByIdAsync(id);
        if (user is null) return NotFound();

        var currentRoles = await userMgr.GetRolesAsync(user);
        if (currentRoles.FirstOrDefault() != role)
        {
            await userMgr.RemoveFromRolesAsync(user, currentRoles);
            if (!string.IsNullOrWhiteSpace(role))
                await userMgr.AddToRoleAsync(user, role);
        }

        if (!string.IsNullOrWhiteSpace(newPassword))
        {
            var token = await userMgr.GeneratePasswordResetTokenAsync(user);
            await userMgr.ResetPasswordAsync(user, token, newPassword);
        }

        // Update fullName claim
        var claims = await userMgr.GetClaimsAsync(user);
        var fullNameClaim = claims.FirstOrDefault(c => c.Type == "FullName");
        if (fullNameClaim != null)
        {
            await userMgr.ReplaceClaimAsync(user, fullNameClaim, new System.Security.Claims.Claim("FullName", fullName ?? ""));
        }
        else if (!string.IsNullOrWhiteSpace(fullName))
        {
            await userMgr.AddClaimAsync(user, new System.Security.Claims.Claim("FullName", fullName));
        }

        // Handle lockout for IsActive (using LockoutEnd)
        if (!isActive)
        {
            await userMgr.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow.AddYears(100));
        }
        else
        {
            await userMgr.SetLockoutEndDateAsync(user, null);
        }

        TempData["Message"] = "Đã cập nhật tài khoản.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleLock(string id)
    {
        var user = await userMgr.FindByIdAsync(id);
        if (user is null) return NotFound();

        if (user.LockoutEnd is null || user.LockoutEnd < DateTimeOffset.UtcNow)
            await userMgr.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow.AddYears(100));
        else
            await userMgr.SetLockoutEndDateAsync(user, null);

        TempData["Message"] = user.LockoutEnd > DateTimeOffset.UtcNow ? "Đã khóa tài khoản." : "Đã mở khóa tài khoản.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        var user = await userMgr.FindByIdAsync(id);
        if (user is null) return NotFound();
        if (user.Email == "admin@warehouse.local")
        {
            TempData["Error"] = "Không thể xóa tài khoản Admin mặc định.";
            return RedirectToAction(nameof(Index));
        }

        var result = await userMgr.DeleteAsync(user);
        TempData[result.Succeeded ? "Message" : "Error"] = result.Succeeded ? "Đã xóa tài khoản." : "Không xóa được tài khoản.";
        return RedirectToAction(nameof(Index));
    }
}