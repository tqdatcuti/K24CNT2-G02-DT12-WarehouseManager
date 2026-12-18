// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W7-01/W7-02 – 46 ca kiểm thử, rà soát bảo mật, đóng lỗi mức Cao (tuần 7, nhánh feature/tuan-kiem-thu)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;
using Xunit;

namespace WarehouseManager.Tests;

/// <summary>W7-02: rà soát phân quyền – action quản lý phải có [Authorize(Roles=…)].</summary>
public class AuthorizationTests
{
    private static IEnumerable<Type> Controllers =>
        typeof(WarehouseManager.Web.Controllers.StockController).Assembly
            .GetTypes().Where(t => typeof(Controller).IsAssignableFrom(t) && !t.IsAbstract);

    [Fact]
    public void EveryControllerRequiresLogin()
    {
        foreach (var type in Controllers)
        {
            var hasAuthorize = type.GetCustomAttributes<AuthorizeAttribute>(true).Any()
                || type.GetCustomAttributes<AuthorizeAttribute>(true).Any(a => a.Roles is not null);
            Assert.True(hasAuthorize, $"{type.Name} chưa có [Authorize].");
        }
    }

    [Theory]
    [InlineData("ReportsController", "Admin,QuanLyKho")]
    [InlineData("StocktakesController", "Admin,QuanLyKho")]
    public void ReportActionsAreManagerOnly(string controller, string roles)
    {
        var type = typeof(WarehouseManager.Web.Controllers.StockController).Assembly
            .GetType("WarehouseManager.Web.Controllers." + controller);
        Assert.NotNull(type);
        var attr = type!.GetCustomAttributes<AuthorizeAttribute>(true)
            .FirstOrDefault(a => a.Roles is not null);
        Assert.NotNull(attr);
        Assert.Equal(roles, attr!.Roles);
    }

    [Fact]
    public void LoginPageIsAnonymous()
    {
        var type = typeof(WarehouseManager.Web.Areas.Identity.Pages.Account.LoginModel);
        Assert.DoesNotContain(type.GetCustomAttributes<AuthorizeAttribute>(true), a => a.Roles is not null);
    }
}
