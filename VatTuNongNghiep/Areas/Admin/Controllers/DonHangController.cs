using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VatTuNongNghiep.Areas.Admin.Models;
using VatTuNongNghiep.Helpers;
using VatTuNongNghiep.Models;

namespace VatTuNongNghiep.Areas.Admin.Controllers;

// QUẢN LÝ ĐƠN HÀNG (quản trị): danh sách + lọc, chi tiết, xác nhận, hủy, ghi nhận đã thanh toán.
// URL: /Admin/DonHang. Tạo phiếu giao + hành trình làm ở GiaoHangController.
public class DonHangController : AdminBaseController
{
    private const int SoDongMoiTrang = 10;

    private readonly QlVatTuNongNghiepContext _db;

    public DonHangController(QlVatTuNongNghiepContext db)
    {
        _db = db;
    }

    // ===================== DANH SÁCH + LỌC =====================
    // GET /Admin/DonHang?tuKhoa=&trangThai=&tuNgay=2026-12-01&denNgay=2026-12-31&trang=1
    public async Task<IActionResult> Index(string? tuKhoa, string? trangThai, DateTime? tuNgay, DateTime? denNgay, int trang = 1)
    {
        var truyVan = _db.Donhangs.AsNoTracking();

        // Tìm theo mã đơn, số điện thoại, hoặc tên khách (không dấu)
        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            tuKhoa = tuKhoa.Trim();
            truyVan = truyVan.Where(d =>
                d.Madh.Contains(tuKhoa)
                || d.MakhNavigation.Sodienthoai.Contains(tuKhoa)
                || EF.Functions.Collate(d.MakhNavigation.Hoten, "Latin1_General_100_CI_AI").Contains(tuKhoa));
        }

        // Khoảng ngày đặt (tính trọn ngày cuối); nhập ngược thì tự đổi chỗ
        if (tuNgay > denNgay)
            (tuNgay, denNgay) = (denNgay, tuNgay);
        if (tuNgay != null)
            truyVan = truyVan.Where(d => d.Ngaydat >= tuNgay.Value.Date);
        if (denNgay != null)
            truyVan = truyVan.Where(d => d.Ngaydat < denNgay.Value.Date.AddDays(1));

        // Đếm số đơn từng trạng thái (theo từ khóa + ngày đang lọc) để hiện trong ô chọn trạng thái
        ViewBag.SoDonTheoTrangThai = await truyVan
            .GroupBy(d => d.Trangthaidon)
            .Select(g => new { g.Key, SoDon = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.SoDon);

        if (trangThai != null && TrangThaiDon.DanhSach.Contains(trangThai))
            truyVan = truyVan.Where(d => d.Trangthaidon == trangThai);
        else
            trangThai = null;

        var phanTrang = PhanTrangVM.Tao(await truyVan.CountAsync(), trang, SoDongMoiTrang, tuKhoa);
        phanTrang.ThamSoLoc["trangThai"] = trangThai;                    // giữ bộ lọc khi chuyển trang
        phanTrang.ThamSoLoc["tuNgay"] = tuNgay?.ToString("yyyy-MM-dd");
        phanTrang.ThamSoLoc["denNgay"] = denNgay?.ToString("yyyy-MM-dd");

        var ds = await truyVan
            .OrderByDescending(d => d.Ngaydat)
            .Skip(phanTrang.ViTriBatDau)
            .Take(SoDongMoiTrang)
            .Select(d => new DongDonHangAdminVM
            {
                Madh = d.Madh,
                NgayDat = d.Ngaydat,
                HoTen = d.MakhNavigation.Hoten,
                SoDienThoai = d.MakhNavigation.Sodienthoai,
                SoSanPham = d.ChiTietDonHangs.Count(),
                TongTien = d.Tongtien,
                PhuongThucThanhToan = d.Phuongthucthanhtoan,
                TrangThaiThanhToan = d.Trangthaithanhtoan,
                TrangThaiDon = d.Trangthaidon
            })
            .ToListAsync();

        ViewBag.PhanTrang = phanTrang;
        ViewBag.TrangThai = trangThai;
        ViewBag.TuNgay = tuNgay?.ToString("yyyy-MM-dd");      // định dạng của ô <input type="date">
        ViewBag.DenNgay = denNgay?.ToString("yyyy-MM-dd");
        return View(ds);
    }

    // ===================== CHI TIẾT =====================
    // GET /Admin/DonHang/ChiTiet/DH001
    public async Task<IActionResult> ChiTiet(string? id)
    {
        var vm = await _db.Donhangs.AsNoTracking()
            .Where(d => d.Madh == id)
            .ChonChiTiet()                       // dùng chung với trang chi tiết đơn của khách
            .FirstOrDefaultAsync();

        if (vm == null)
        {
            TempData["Loi"] = $"Không tìm thấy đơn hàng có mã “{id}”.";
            return RedirectToAction(nameof(Index));
        }
        return View(vm);
    }

    // ===================== XÁC NHẬN ĐƠN =====================
    // POST: Chờ xác nhận → Đã xác nhận (sau khi gọi điện xác nhận với khách)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> XacNhan(string? id)
    {
        // UPDATE có điều kiện: đơn vừa bị khách hủy thì 0 dòng → báo lỗi, không xác nhận nhầm
        int soDon = await _db.Donhangs
            .Where(d => d.Madh == id && d.Trangthaidon == TrangThaiDon.ChoXacNhan)
            .ExecuteUpdateAsync(s => s.SetProperty(d => d.Trangthaidon, TrangThaiDon.DaXacNhan));

        if (soDon == 0)
            TempData["Loi"] = $"Không xác nhận được đơn “{id}”: đơn không còn ở trạng thái “{TrangThaiDon.ChoXacNhan}” (có thể khách vừa hủy).";
        else
            TempData["ThongBao"] = $"Đã xác nhận đơn hàng {id}. Bước tiếp theo: tạo phiếu giao cho đơn vị vận chuyển.";
        return RedirectToAction(nameof(ChiTiet), new { id });
    }

    // ===================== HỦY ĐƠN =====================
    // POST: hủy đơn và cộng lại tồn kho. Được hủy khi: chưa gửi đi (Chờ xác nhận / Đã xác nhận),
    // hoặc đang giao nhưng phiếu giao "Giao thất bại" (hàng được hoàn về cửa hàng)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Huy(string? id)
    {
        bool daHuy = await XuLyDonHang.HuyDonAsync(_db, id, d =>
            d.Trangthaidon == TrangThaiDon.ChoXacNhan
            || d.Trangthaidon == TrangThaiDon.DaXacNhan
            || (d.Trangthaidon == TrangThaiDon.DangGiao && d.Giaohangs.Any(g => g.Trangthaigiao == TrangThaiGiao.GiaoThatBai)));
        if (!daHuy)
            TempData["Loi"] = $"Không hủy được đơn “{id}”: đơn đang trên đường giao, đã giao xong hoặc đã hủy.";
        else
            TempData["ThongBao"] = $"Đã hủy đơn hàng {id} và trả lại số lượng sản phẩm vào kho.";
        return RedirectToAction(nameof(ChiTiet), new { id });
    }

    // ===================== GHI NHẬN ĐÃ THANH TOÁN =====================
    // POST: đơn chuyển khoản – quản trị kiểm tra tài khoản ngân hàng thấy tiền về thì bấm ghi nhận (mô phỏng).
    // Đơn tiền mặt được tự ghi nhận khi giao thành công (GiaoHangController.HanhTrinh).
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GhiNhanThanhToan(string? id)
    {
        int soDon = await _db.Donhangs
            .Where(d => d.Madh == id
                        && d.Phuongthucthanhtoan == PhuongThucThanhToan.ChuyenKhoan
                        && d.Trangthaithanhtoan == TrangThaiThanhToan.ChuaThanhToan
                        && d.Trangthaidon != TrangThaiDon.DaHuy)
            .ExecuteUpdateAsync(s => s
                .SetProperty(d => d.Trangthaithanhtoan, TrangThaiThanhToan.DaThanhToan)
                .SetProperty(d => d.Ngaythanhtoan, DateTime.Now));

        if (soDon == 0)
            TempData["Loi"] = $"Không ghi nhận được thanh toán cho đơn “{id}” (không phải đơn chuyển khoản, đã ghi nhận trước đó hoặc đơn đã hủy).";
        else
            TempData["ThongBao"] = $"Đã ghi nhận đơn {id} đã thanh toán.";
        return RedirectToAction(nameof(ChiTiet), new { id });
    }
}
