using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VatTuNongNghiep.Areas.Admin.Models;
using VatTuNongNghiep.Helpers;
using VatTuNongNghiep.Models;
using VatTuNongNghiep.Models.ViewModels;

namespace VatTuNongNghiep.Controllers;

// ĐƠN HÀNG CỦA TÔI (phía khách): danh sách, chi tiết + hành trình giao, tự hủy đơn.
// Khách chỉ thấy đơn của chính mình (luôn lọc theo MAKH). URL: /DonHang
public class DonHangController : KhachHangBaseController
{
    private const int SoDonMoiTrang = 10;

    public DonHangController(QlVatTuNongNghiepContext db) : base(db)
    {
    }

    // ===================== DANH SÁCH =====================
    // GET /DonHang?trangThai=Chờ xác nhận&trang=1
    public async Task<IActionResult> Index(string? trangThai, int trang = 1)
    {
        var kh = await LayKhachHangAsync();
        if (kh == null)
            return KhongCoKhachHang();

        var donCuaToi = _db.Donhangs.AsNoTracking().Where(d => d.Makh == kh.Makh);

        // Đếm số đơn mỗi trạng thái (1 câu GROUP BY) để hiện trên các thẻ lọc
        var vm = new DonHangCuaToiVM
        {
            SoDonTheoTrangThai = await donCuaToi
                .GroupBy(d => d.Trangthaidon)
                .Select(g => new { g.Key, SoDon = g.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.SoDon)
        };
        vm.TongSoDon = vm.SoDonTheoTrangThai.Values.Sum();

        // Chỉ nhận trạng thái có trong danh sách; giá trị lạ trên URL thì coi như "Tất cả"
        if (trangThai != null && TrangThaiDon.DanhSach.Contains(trangThai))
        {
            vm.TrangThai = trangThai;
            donCuaToi = donCuaToi.Where(d => d.Trangthaidon == trangThai);
        }

        vm.PhanTrang = PhanTrangVM.Tao(await donCuaToi.CountAsync(), trang, SoDonMoiTrang, null);
        vm.PhanTrang.ThamSoLoc["trangThai"] = vm.TrangThai;      // giữ bộ lọc khi chuyển trang

        vm.Dongs = await donCuaToi
            .OrderByDescending(d => d.Ngaydat)
            .Skip(vm.PhanTrang.ViTriBatDau)
            .Take(SoDonMoiTrang)
            .Select(d => new DongDonHangCuaToiVM
            {
                Madh = d.Madh,
                NgayDat = d.Ngaydat,
                TongTien = d.Tongtien,
                PhuongThucThanhToan = d.Phuongthucthanhtoan,
                TrangThaiThanhToan = d.Trangthaithanhtoan,
                TrangThaiDon = d.Trangthaidon,
                TenSpDau = d.ChiTietDonHangs.OrderBy(c => c.Masp).Select(c => c.MaspNavigation.Tensp).FirstOrDefault() ?? "",
                SoSanPham = d.ChiTietDonHangs.Count()
            })
            .ToListAsync();

        return View(vm);
    }

    // ===================== CHI TIẾT =====================
    // GET /DonHang/ChiTiet/DH001
    public async Task<IActionResult> ChiTiet(string? id)
    {
        var kh = await LayKhachHangAsync();
        if (kh == null)
            return KhongCoKhachHang();

        var vm = await _db.Donhangs.AsNoTracking()
            .Where(d => d.Madh == id && d.Makh == kh.Makh)        // không xem được đơn người khác
            .ChonChiTiet()                                        // dùng chung với trang quản trị (XuLyDonHang)
            .FirstOrDefaultAsync();

        if (vm == null)
        {
            TempData["Loi"] = $"Không tìm thấy đơn hàng “{id}”.";
            return RedirectToAction(nameof(Index));
        }
        return View(vm);
    }

    // ===================== KHÁCH HỦY ĐƠN =====================
    // POST /DonHang/Huy/DH001 – chỉ khi đơn "Chờ xác nhận" và chưa thanh toán; hủy xong cộng lại tồn kho
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Huy(string? id)
    {
        var kh = await LayKhachHangAsync();
        if (kh == null)
            return KhongCoKhachHang();

        // Hủy + hoàn kho dùng chung với quản trị; khách chỉ hủy được đơn của mình, còn chờ xác nhận, chưa trả tiền
        bool daHuy = await XuLyDonHang.HuyDonAsync(_db, id, d => d.Makh == kh.Makh
                                                                 && d.Trangthaidon == TrangThaiDon.ChoXacNhan
                                                                 && d.Trangthaithanhtoan == TrangThaiThanhToan.ChuaThanhToan);
        if (!daHuy)
        {
            TempData["Loi"] = $"Không hủy được đơn “{id}”: cửa hàng đã xác nhận hoặc đã ghi nhận thanh toán. " +
                              "Vui lòng liên hệ cửa hàng nếu cần hủy.";
            return RedirectToAction(nameof(ChiTiet), new { id });
        }

        TempData["ThongBao"] = $"Đã hủy đơn hàng {id}.";
        return RedirectToAction(nameof(ChiTiet), new { id });
    }
}
