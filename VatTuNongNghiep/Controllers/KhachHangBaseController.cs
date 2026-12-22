using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using VatTuNongNghiep.Helpers;
using VatTuNongNghiep.Models;

namespace VatTuNongNghiep.Controllers;

// Lớp cha cho các trang CHỈ DÀNH CHO KHÁCH HÀNG đã đăng nhập (Đặt hàng, Đơn hàng của tôi).
// Chưa đăng nhập → tự chuyển sang trang Đăng nhập; tài khoản Admin → trang "Không có quyền".
[Authorize(Roles = VaiTro.KhachHang)]
public abstract class KhachHangBaseController : Controller
{
    protected readonly QlVatTuNongNghiepContext _db;

    protected KhachHangBaseController(QlVatTuNongNghiepContext db)
    {
        _db = db;
    }

    // Chạy trước mỗi action: tài khoản vừa bị quản trị KHÓA trong lúc khách đang đăng nhập
    // (cookie đăng nhập vẫn còn hạn) → đăng xuất ngay, không cho đặt hàng / xem đơn nữa
    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var maTk = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (await _db.Taikhoans.AnyAsync(t => t.Matk == maTk && t.Trangthai == TrangThaiTaiKhoan.BiKhoa))
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["Loi"] = "Tài khoản đã bị khóa. Vui lòng liên hệ cửa hàng.";
            context.Result = RedirectToAction("Login", "Account");
            return;
        }
        await next();
    }

    // Khách hàng ứng với tài khoản đang đăng nhập (claim NameIdentifier = MATK)
    protected Task<Khachhang?> LayKhachHangAsync()
    {
        var maTk = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return _db.Khachhangs.FirstOrDefaultAsync(k => k.Matk == maTk);
    }

    // Tài khoản khách nhưng thiếu dòng KHACHHANG (dữ liệu nhập tay sai) → báo lỗi, về trang chủ
    protected IActionResult KhongCoKhachHang()
    {
        TempData["Loi"] = "Tài khoản chưa có thông tin khách hàng. Vui lòng liên hệ cửa hàng.";
        return RedirectToAction("Index", "Home");
    }
}
