using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VatTuNongNghiep.Areas.Admin.Models;
using VatTuNongNghiep.Helpers;
using VatTuNongNghiep.Models;

namespace VatTuNongNghiep.Areas.Admin.Controllers;

// QUẢN LÝ KHÁCH HÀNG (quản trị): danh sách + tìm kiếm, chi tiết (thông tin, các đơn đã đặt), khóa / mở khóa tài khoản,
// đặt lại mật khẩu khi khách quên (khách gọi cửa hàng, quản trị đặt mật khẩu mới rồi báo lại cho khách).
// Khách tự đăng ký tài khoản nên quản trị không thêm khách. Không xóa khách (đơn hàng cũ cần giữ lại
// cho báo cáo doanh thu) – muốn ngừng phục vụ thì KHÓA tài khoản.
// URL: /Admin/KhachHang
public class KhachHangController : AdminBaseController
{
    private const int SoDongMoiTrang = 10;

    private readonly QlVatTuNongNghiepContext _db;
    private readonly IPasswordHasher<Taikhoan> _hasher;

    public KhachHangController(QlVatTuNongNghiepContext db, IPasswordHasher<Taikhoan> hasher)
    {
        _db = db;
        _hasher = hasher;
    }

    // ===================== DANH SÁCH + TÌM KIẾM =====================
    // GET /Admin/KhachHang?tuKhoa=&trangThai=&trang=1
    public async Task<IActionResult> Index(string? tuKhoa, string? trangThai, int trang = 1)
    {
        var truyVan = _db.Khachhangs.AsNoTracking();

        // Tìm theo mã, số điện thoại, tên đăng nhập, email hoặc họ tên (không dấu: gõ "nguyen" ra "Nguyễn")
        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            tuKhoa = tuKhoa.Trim();
            truyVan = truyVan.Where(k =>
                k.Makh.Contains(tuKhoa)
                || k.Sodienthoai.Contains(tuKhoa)
                || k.MatkNavigation.Tendangnhap.Contains(tuKhoa)
                || k.MatkNavigation.Email!.Contains(tuKhoa)
                || EF.Functions.Collate(k.Hoten, "Latin1_General_100_CI_AI").Contains(tuKhoa));
        }

        // Đếm số khách từng trạng thái (theo từ khóa đang tìm) để hiện trong ô chọn
        int soTatCa = await truyVan.CountAsync();
        int soBiKhoa = await truyVan.CountAsync(k => k.MatkNavigation.Trangthai == TrangThaiTaiKhoan.BiKhoa);
        ViewBag.SoTheoTrangThai = new Dictionary<string, int>
        {
            [TrangThaiTaiKhoan.HoatDong] = soTatCa - soBiKhoa,
            [TrangThaiTaiKhoan.BiKhoa] = soBiKhoa
        };

        // TRANGTHAI để trống (NULL) được tính là đang hoạt động
        if (trangThai == TrangThaiTaiKhoan.BiKhoa)
            truyVan = truyVan.Where(k => k.MatkNavigation.Trangthai == TrangThaiTaiKhoan.BiKhoa);
        else if (trangThai == TrangThaiTaiKhoan.HoatDong)
            truyVan = truyVan.Where(k => k.MatkNavigation.Trangthai != TrangThaiTaiKhoan.BiKhoa);
        else
            trangThai = null;

        var phanTrang = PhanTrangVM.Tao(await truyVan.CountAsync(), trang, SoDongMoiTrang, tuKhoa);
        phanTrang.ThamSoLoc["trangThai"] = trangThai;                    // giữ bộ lọc khi chuyển trang

        var ds = await truyVan
            .OrderByDescending(k => k.Ngaydk)                             // khách mới đăng ký trước
            .ThenByDescending(k => k.Makh)
            .Skip(phanTrang.ViTriBatDau)
            .Take(SoDongMoiTrang)
            .Select(k => new DongKhachHangVM
            {
                Makh = k.Makh,
                HoTen = k.Hoten,
                SoDienThoai = k.Sodienthoai,
                TenDangNhap = k.MatkNavigation.Tendangnhap,
                Email = k.MatkNavigation.Email,
                NgayDk = k.Ngaydk,
                SoDon = k.Donhangs.Count(),
                TrangThai = k.MatkNavigation.Trangthai
            })
            .ToListAsync();

        // Số tiền đã mua của các khách trên trang: cùng cách tính doanh thu với trang Báo cáo
        var dsMa = ds.Select(k => k.Makh).ToList();
        var daMua = await _db.Donhangs.AsNoTracking().CoDoanhThu()
            .Where(d => dsMa.Contains(d.Makh))
            .GroupBy(d => d.Makh)
            .Select(g => new { g.Key, Tong = g.Sum(d => d.Tongtien) })
            .ToDictionaryAsync(x => x.Key, x => x.Tong);
        foreach (var k in ds)
            k.DaMua = daMua.GetValueOrDefault(k.Makh);

        ViewBag.PhanTrang = phanTrang;
        ViewBag.TrangThai = trangThai;
        return View(ds);
    }

    // ===================== CHI TIẾT =====================
    // GET /Admin/KhachHang/ChiTiet/KH101
    public async Task<IActionResult> ChiTiet(string? id)
    {
        var vm = await _db.Khachhangs.AsNoTracking()
            .Where(k => k.Makh == id)
            .Select(k => new ChiTietKhachHangVM
            {
                Makh = k.Makh,
                HoTen = k.Hoten,
                SoDienThoai = k.Sodienthoai,
                DiaChi = k.Diachi,
                NgayDk = k.Ngaydk,
                Matk = k.Matk,
                TenDangNhap = k.MatkNavigation.Tendangnhap,
                Email = k.MatkNavigation.Email,
                TrangThai = k.MatkNavigation.Trangthai,
                Dons = k.Donhangs
                    .OrderByDescending(d => d.Ngaydat)
                    .Select(d => new DongDonHangAdminVM
                    {
                        Madh = d.Madh,
                        NgayDat = d.Ngaydat,
                        HoTen = k.Hoten,
                        SoDienThoai = k.Sodienthoai,
                        SoSanPham = d.ChiTietDonHangs.Count(),
                        TongTien = d.Tongtien,
                        PhuongThucThanhToan = d.Phuongthucthanhtoan,
                        TrangThaiThanhToan = d.Trangthaithanhtoan,
                        TrangThaiDon = d.Trangthaidon
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();

        if (vm == null)
        {
            TempData["Loi"] = $"Không tìm thấy khách hàng có mã “{id}”.";
            return RedirectToAction(nameof(Index));
        }

        vm.DaMua = await _db.Donhangs.AsNoTracking().CoDoanhThu()
            .Where(d => d.Makh == id)
            .SumAsync(d => d.Tongtien);
        return View(vm);
    }

    // ===================== KHÓA / MỞ KHÓA TÀI KHOẢN =====================
    // Khóa: khách không đăng nhập, không đặt hàng được nữa (kể cả đang đăng nhập sẵn – xem KhachHangBaseController).
    // Các đơn đã đặt vẫn được xử lý bình thường.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Khoa(string? id) => DoiTrangThaiAsync(id, TrangThaiTaiKhoan.BiKhoa);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> MoKhoa(string? id) => DoiTrangThaiAsync(id, TrangThaiTaiKhoan.HoatDong);

    // ===================== ĐẶT LẠI MẬT KHẨU =====================
    // Khách quên mật khẩu: quản trị nhập mật khẩu mới, lưu dạng BĂM (như lúc đăng ký), rồi báo cho khách qua điện thoại.
    // Không gửi email/SMS vì chương trình chạy trong mạng nội bộ. Không đổi trạng thái khóa của tài khoản.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DatLaiMatKhau(string? id, string? matKhauMoi)
    {
        if (string.IsNullOrWhiteSpace(matKhauMoi)
            || matKhauMoi.Length < DoDaiMatKhau.ToiThieu || matKhauMoi.Length > DoDaiMatKhau.ToiDa)
        {
            TempData["Loi"] = $"Mật khẩu mới phải dài từ {DoDaiMatKhau.ToiThieu} đến {DoDaiMatKhau.ToiDa} ký tự.";
            return RedirectToAction(nameof(ChiTiet), new { id });
        }

        // Chỉ tài khoản vai trò Khách hàng (không đặt lại nhầm mật khẩu Admin)
        var tk = await _db.Taikhoans
            .FirstOrDefaultAsync(t => t.Vaitro == VaiTro.KhachHang && t.Khachhangs.Any(k => k.Makh == id));
        if (tk == null)
        {
            TempData["Loi"] = $"Không tìm thấy khách hàng có mã “{id}”.";
            return RedirectToAction(nameof(Index));
        }

        tk.Matkhau = _hasher.HashPassword(tk, matKhauMoi);
        await _db.SaveChangesAsync();

        TempData["ThongBao"] = $"Đã đặt lại mật khẩu cho tài khoản {tk.Tendangnhap}. Hãy báo mật khẩu mới cho khách và nhắc khách giữ kín.";
        return RedirectToAction(nameof(ChiTiet), new { id });
    }

    private async Task<IActionResult> DoiTrangThaiAsync(string? id, string trangThaiMoi)
    {
        // UPDATE có điều kiện: chỉ tài khoản vai trò Khách hàng (không khóa nhầm Admin) và đang ở trạng thái khác
        int soTk = await _db.Taikhoans
            .Where(t => t.Vaitro == VaiTro.KhachHang
                        && t.Khachhangs.Any(k => k.Makh == id)
                        && t.Trangthai != trangThaiMoi)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.Trangthai, trangThaiMoi));

        bool khoa = trangThaiMoi == TrangThaiTaiKhoan.BiKhoa;
        if (soTk == 0)
            TempData["Loi"] = $"Không {(khoa ? "khóa" : "mở khóa")} được tài khoản của khách hàng “{id}” (không tồn tại hoặc đã ở trạng thái “{trangThaiMoi}”).";
        else
            TempData["ThongBao"] = khoa
                ? $"Đã khóa tài khoản của khách hàng {id}. Khách không đăng nhập và đặt hàng được nữa."
                : $"Đã mở khóa tài khoản của khách hàng {id}.";
        return RedirectToAction(nameof(ChiTiet), new { id });
    }
}
