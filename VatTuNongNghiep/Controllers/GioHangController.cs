using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VatTuNongNghiep.Helpers;
using VatTuNongNghiep.Models;
using VatTuNongNghiep.Models.ViewModels;

namespace VatTuNongNghiep.Controllers;

// GIỎ HÀNG phía người dùng, lưu bằng Session (+ Cookie ghi nhớ). URL: /GioHang
// Chưa đăng nhập vẫn dùng được giỏ; đăng nhập chỉ bắt buộc khi đặt hàng (Tiến độ 4).
public class GioHangController : Controller
{
    private readonly QlVatTuNongNghiepContext _db;
    private readonly GioHangService _gioHang;

    public GioHangController(QlVatTuNongNghiepContext db, GioHangService gioHang)
    {
        _db = db;
        _gioHang = gioHang;
    }

    // ===================== XEM GIỎ =====================
    // GET /GioHang
    public async Task<IActionResult> Index()
    {
        var gio = _gioHang.Lay();
        var vm = new GioHangVM();

        // Đọc thông tin mới nhất của các SP trong giỏ bằng 1 câu truy vấn
        var dsMa = gio.Select(m => m.Masp).ToList();
        var dsSp = await _db.Sanphams.AsNoTracking()
            .Where(s => dsMa.Contains(s.Masp))
            .ToDictionaryAsync(s => s.Masp);

        bool coThayDoi = false;
        foreach (var mon in gio)
        {
            if (!dsSp.TryGetValue(mon.Masp, out var sp))
            {
                // SP đã bị quản trị xóa → bỏ khỏi giỏ
                vm.CanhBaos.Add($"Sản phẩm mã {mon.Masp} không còn kinh doanh nên đã được bỏ khỏi giỏ.");
                mon.SoLuong = 0;
                coThayDoi = true;
                continue;
            }
            if (sp.Soluongton <= 0)
            {
                vm.CanhBaos.Add($"\"{sp.Tensp}\" đã hết hàng nên đã được bỏ khỏi giỏ.");
                mon.SoLuong = 0;
                coThayDoi = true;
                continue;
            }
            if (mon.SoLuong > sp.Soluongton)
            {
                // Tồn kho giảm sau khi khách bỏ vào giỏ → giảm số lượng cho khớp
                vm.CanhBaos.Add($"\"{sp.Tensp}\" chỉ còn {sp.Soluongton} {sp.Donvitinh}, số lượng trong giỏ đã được giảm.");
                mon.SoLuong = sp.Soluongton;
                coThayDoi = true;
            }
            vm.Dongs.Add(new DongGioHangVM
            {
                Masp = sp.Masp,
                TenSp = sp.Tensp,
                HinhAnh = sp.Hinhanh,
                DonViTinh = sp.Donvitinh,
                DonGia = sp.Giaban,
                SoLuong = mon.SoLuong,
                SoLuongTon = sp.Soluongton
            });
        }
        if (coThayDoi)
            _gioHang.Luu(gio);   // Luu() tự loại các món có SoLuong = 0

        return View(vm);
    }

    // ===================== THÊM VÀO GIỎ =====================
    // POST /GioHang/Them  (từ trang chi tiết sản phẩm)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Them(string? masp, int soLuong = 1)
    {
        var sp = string.IsNullOrEmpty(masp) ? null
            : await _db.Sanphams.AsNoTracking().FirstOrDefaultAsync(s => s.Masp == masp);
        if (sp == null)
        {
            TempData["Loi"] = "Sản phẩm không tồn tại.";
            return RedirectToAction("Index", "SanPham");
        }
        if (soLuong < 1)
        {
            TempData["Loi"] = "Số lượng phải từ 1 trở lên.";
            return RedirectToAction("ChiTiet", "SanPham", new { id = sp.Masp });
        }
        if (sp.Soluongton <= 0)
        {
            TempData["Loi"] = $"\"{sp.Tensp}\" đã hết hàng.";
            return RedirectToAction("ChiTiet", "SanPham", new { id = sp.Masp });
        }

        var gio = _gioHang.Lay();
        var mon = gio.FirstOrDefault(m => m.Masp == sp.Masp);
        int daCo = mon?.SoLuong ?? 0;
        int toiDa = Math.Min(sp.Soluongton, GioHangService.SoLuongToiDaMotMon);

        // Tổng (đã có trong giỏ + thêm mới) không được vượt tồn kho
        if (daCo >= toiDa)
        {
            TempData["Loi"] = $"Giỏ đã có {daCo} {sp.Donvitinh} \"{sp.Tensp}\", bằng số lượng tồn kho – không thêm được nữa.";
            return RedirectToAction("ChiTiet", "SanPham", new { id = sp.Masp });
        }
        int themDuoc = Math.Min(soLuong, toiDa - daCo);
        if (mon == null)
            gio.Add(new MucGioHang { Masp = sp.Masp, SoLuong = themDuoc });
        else
            mon.SoLuong += themDuoc;
        _gioHang.Luu(gio);

        TempData["ThongBao"] = themDuoc < soLuong
            ? $"Kho chỉ còn {sp.Soluongton} {sp.Donvitinh} nên chỉ thêm được {themDuoc} {sp.Donvitinh} \"{sp.Tensp}\" vào giỏ."
            : $"Đã thêm {themDuoc} {sp.Donvitinh} \"{sp.Tensp}\" vào giỏ hàng.";
        return RedirectToAction("ChiTiet", "SanPham", new { id = sp.Masp });
    }

    // ===================== SỬA SỐ LƯỢNG =====================
    // POST /GioHang/CapNhat  (số lượng = 0 nghĩa là bỏ món đó)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CapNhat(string? masp, int soLuong)
    {
        var gio = _gioHang.Lay();
        var mon = gio.FirstOrDefault(m => m.Masp == masp);
        if (mon == null)
            return RedirectToAction(nameof(Index));

        if (soLuong <= 0)
        {
            gio.Remove(mon);
            TempData["ThongBao"] = "Đã bỏ sản phẩm khỏi giỏ.";
        }
        else
        {
            var sp = await _db.Sanphams.AsNoTracking().FirstOrDefaultAsync(s => s.Masp == masp);
            int toiDa = Math.Min(sp?.Soluongton ?? 0, GioHangService.SoLuongToiDaMotMon);
            if (sp != null && soLuong > toiDa)
            {
                soLuong = toiDa;
                TempData["Loi"] = $"\"{sp.Tensp}\" chỉ còn {sp.Soluongton} {sp.Donvitinh}, đã đặt số lượng tối đa.";
            }
            mon.SoLuong = soLuong;   // SP không còn (sp == null) thì Index sẽ tự bỏ và báo
        }
        _gioHang.Luu(gio);
        return RedirectToAction(nameof(Index));
    }

    // ===================== XÓA 1 MÓN / XÓA HẾT =====================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Xoa(string? masp)
    {
        var gio = _gioHang.Lay();
        gio.RemoveAll(m => m.Masp == masp);
        _gioHang.Luu(gio);
        TempData["ThongBao"] = "Đã bỏ sản phẩm khỏi giỏ.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult XoaHet()
    {
        _gioHang.XoaHet();
        TempData["ThongBao"] = "Đã xóa toàn bộ giỏ hàng.";
        return RedirectToAction(nameof(Index));
    }
}
