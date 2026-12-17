using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VatTuNongNghiep.Areas.Admin.Models;
using VatTuNongNghiep.Helpers;
using VatTuNongNghiep.Models;
using VatTuNongNghiep.Models.ViewModels;

namespace VatTuNongNghiep.Areas.Admin.Controllers;

// GIAO HÀNG (quản trị): tạo phiếu giao cho đơn đã xác nhận, cập nhật hành trình kiện hàng qua các trạm.
// Mỗi đơn tối đa 1 phiếu giao nên các trang đi theo MÃ ĐƠN:
//   /Admin/GiaoHang/Tao/DH001        – tạo phiếu giao
//   /Admin/GiaoHang/HanhTrinh/DH001  – thêm điểm hành trình
public class GiaoHangController : AdminBaseController
{
    private const string TienToMa = "GH";

    // Cho phép giờ nhập lệch giờ máy chủ vài phút khi kiểm tra "không được ở tương lai"
    private static readonly TimeSpan DoLechChoPhep = TimeSpan.FromMinutes(5);

    private readonly QlVatTuNongNghiepContext _db;

    public GiaoHangController(QlVatTuNongNghiepContext db)
    {
        _db = db;
    }

    // ===================== TẠO PHIẾU GIAO =====================
    [HttpGet]
    public async Task<IActionResult> Tao(string? id)
    {
        var don = await DocDonAsync(id);
        if (don == null) return KhongTimThayDon(id);
        if (!CoTheTaoPhieu(don)) return KhongTaoDuocPhieu(id);

        await NapDanhSachDvvcAsync();
        return View(new PhieuGiaoVM
        {
            Don = don,
            DiaChiGiao = don.DiaChi ?? "",          // điền sẵn địa chỉ khách nhập khi đặt hàng
            NgayGui = BayGioTronPhut()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Tao(string? id, PhieuGiaoVM vm)
    {
        var don = await DocDonAsync(id);
        if (don == null) return KhongTimThayDon(id);
        if (!CoTheTaoPhieu(don)) return KhongTaoDuocPhieu(id);

        vm.Don = don;
        vm.MaVanDon = vm.MaVanDon?.Trim().ToUpperInvariant() ?? "";   // mã vận đơn thường in HOA
        vm.DiaChiGiao = vm.DiaChiGiao?.Trim() ?? "";
        await KiemTraPhieuGiaoAsync(vm);

        if (!ModelState.IsValid)
        {
            await NapDanhSachDvvcAsync();
            return View(vm);
        }

        string maMoi;
        await using var giaoDich = await _db.Database.BeginTransactionAsync();
        try
        {
            // UPDATE có điều kiện: chỉ đơn còn "Đã xác nhận" và CHƯA có phiếu giao mới chuyển sang "Đang giao".
            // DB không có UNIQUE trên GIAOHANG.MADH nên kiểm tra ở đây (2 người cùng bấm → người sau 0 dòng).
            int soDon = await _db.Donhangs
                .Where(d => d.Madh == id && d.Trangthaidon == TrangThaiDon.DaXacNhan && !d.Giaohangs.Any())
                .ExecuteUpdateAsync(s => s.SetProperty(d => d.Trangthaidon, TrangThaiDon.DangGiao));
            if (soDon == 0)
            {
                await giaoDich.RollbackAsync();
                return KhongTaoDuocPhieu(id);
            }

            maMoi = MaTuSinh.TaoMaMoi(await _db.Giaohangs.Select(g => g.Magiao).ToListAsync(), TienToMa);
            _db.Giaohangs.Add(new Giaohang
            {
                Magiao = maMoi,
                Madh = don.Madh,
                Madvvc = vm.Madvvc!,
                Mavandon = vm.MaVanDon,
                Chiphi = vm.ChiPhi!.Value,
                Ngaygui = vm.NgayGui!.Value,
                Diachigiao = vm.DiaChiGiao,
                Trangthaigiao = TrangThaiGiao.DangGiao
            });
            await _db.SaveChangesAsync();
            await giaoDich.CommitAsync();
        }
        catch (DbUpdateException)
        {
            await giaoDich.RollbackAsync();
            _db.ChangeTracker.Clear();
            ModelState.AddModelError("", "Không lưu được phiếu giao. Vui lòng thử lại.");
            await NapDanhSachDvvcAsync();
            return View(vm);
        }

        TempData["ThongBao"] = $"Đã tạo phiếu giao {maMoi} – đơn {id} chuyển sang “{TrangThaiDon.DangGiao}”. "
                               + "Cập nhật hành trình mỗi khi kiện hàng qua một trạm.";
        return RedirectToAction("ChiTiet", "DonHang", new { id });
    }

    // ===================== THÊM ĐIỂM HÀNH TRÌNH =====================
    [HttpGet]
    public async Task<IActionResult> HanhTrinh(string? id)
    {
        var don = await DocDonAsync(id);
        if (don == null) return KhongTimThayDon(id);
        if (!DangGiao(don)) return KhongCapNhatDuocHanhTrinh(id);

        return View(new DiemHanhTrinhMoiVM { Don = don, ThoiGian = BayGioTronPhut() });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> HanhTrinh(string? id, DiemHanhTrinhMoiVM vm)
    {
        var don = await DocDonAsync(id);
        if (don == null) return KhongTimThayDon(id);
        if (!DangGiao(don)) return KhongCapNhatDuocHanhTrinh(id);

        vm.Don = don;
        vm.ViTri = vm.ViTri?.Trim() ?? "";
        vm.GhiChu = string.IsNullOrWhiteSpace(vm.GhiChu) ? null : vm.GhiChu.Trim();
        KiemTraDiemHanhTrinh(vm, don.GiaoHang!);

        if (!ModelState.IsValid)
            return View(vm);

        var thoiGian = vm.ThoiGian!.Value;
        bool thanhCong = vm.TrangThai == TrangThaiHanhTrinh.GiaoThanhCong;
        bool thatBai = vm.TrangThai == TrangThaiHanhTrinh.GiaoThatBai;

        // Điểm cuối (thành công / thất bại) kết thúc phiếu giao; các điểm khác giữ "Đang giao"
        string trangThaiGiaoMoi = thanhCong ? TrangThaiGiao.DaGiao
                                : thatBai ? TrangThaiGiao.GiaoThatBai
                                : TrangThaiGiao.DangGiao;
        DateTime? ngayGiao = thanhCong ? thoiGian : null;
        string magiao = don.GiaoHang!.Magiao;

        await using var giaoDich = await _db.Database.BeginTransactionAsync();

        // UPDATE có điều kiện: chỉ phiếu còn "Đang giao" mới thêm điểm được
        // (tránh 2 người cùng bấm "Giao thành công" làm xử lý 2 lần)
        int soPhieu = await _db.Giaohangs
            .Where(g => g.Magiao == magiao && g.Trangthaigiao == TrangThaiGiao.DangGiao)
            .ExecuteUpdateAsync(s => s
                .SetProperty(g => g.Trangthaigiao, trangThaiGiaoMoi)
                .SetProperty(g => g.Ngaygiao, ngayGiao));
        if (soPhieu == 0)
        {
            await giaoDich.RollbackAsync();
            return KhongCapNhatDuocHanhTrinh(id);
        }

        _db.Hanhtrinhgiaohangs.Add(new Hanhtrinhgiaohang
        {
            Magiao = magiao,                       // MAHT là IDENTITY – SQL Server tự tăng
            Vitri = vm.ViTri,
            Thoigian = thoiGian,
            Ghichu = vm.GhiChu,
            Trangthaihanhtrinh = vm.TrangThai!
        });
        await _db.SaveChangesAsync();

        if (thanhCong)
        {
            await _db.Donhangs
                .Where(d => d.Madh == don.Madh && d.Trangthaidon == TrangThaiDon.DangGiao)
                .ExecuteUpdateAsync(s => s.SetProperty(d => d.Trangthaidon, TrangThaiDon.DaGiao));

            // Đơn tiền mặt: nhân viên giao hàng đã thu tiền khi giao → ghi nhận đã thanh toán
            await _db.Donhangs
                .Where(d => d.Madh == don.Madh
                            && d.Phuongthucthanhtoan == PhuongThucThanhToan.TienMat
                            && d.Trangthaithanhtoan == TrangThaiThanhToan.ChuaThanhToan)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(d => d.Trangthaithanhtoan, TrangThaiThanhToan.DaThanhToan)
                    .SetProperty(d => d.Ngaythanhtoan, thoiGian));
        }

        await giaoDich.CommitAsync();

        if (thanhCong)
        {
            TempData["ThongBao"] = $"Đơn {id} đã giao thành công."
                + (don.PhuongThucThanhToan == PhuongThucThanhToan.TienMat ? " Đơn tiền mặt đã được ghi nhận đã thanh toán." : "");
            return RedirectToAction("ChiTiet", "DonHang", new { id });
        }
        if (thatBai)
        {
            TempData["ThongBao"] = $"Đã ghi nhận giao thất bại cho đơn {id}.";   // hướng dẫn hủy đơn hiện trong thẻ Giao hàng
            return RedirectToAction("ChiTiet", "DonHang", new { id });
        }

        // Điểm trung gian: ở lại trang để nhập tiếp điểm sau
        TempData["ThongBao"] = $"Đã thêm điểm “{vm.TrangThai}” – {vm.ViTri}.";
        return RedirectToAction(nameof(HanhTrinh), new { id });
    }

    // ===================== HÀM PHỤ =====================

    // Đọc đơn kèm khách, sản phẩm, phiếu giao + hành trình (dùng chung với trang chi tiết đơn)
    private Task<DonHangVM?> DocDonAsync(string? madh) =>
        _db.Donhangs.AsNoTracking()
            .Where(d => d.Madh == madh)
            .ChonChiTiet()
            .FirstOrDefaultAsync();

    private static bool CoTheTaoPhieu(DonHangVM don) =>
        don.TrangThaiDon == TrangThaiDon.DaXacNhan && don.GiaoHang == null;

    private static bool DangGiao(DonHangVM don) =>
        don.GiaoHang?.TrangThaiGiao == TrangThaiGiao.DangGiao;

    private async Task KiemTraPhieuGiaoAsync(PhieuGiaoVM vm)
    {
        if (vm.Madvvc != null && !await _db.Donvivanchuyens.AnyAsync(v => v.Madvvc == vm.Madvvc))
            ModelState.AddModelError(nameof(vm.Madvvc), "Đơn vị vận chuyển không hợp lệ.");
        else if (vm.Madvvc != null && vm.MaVanDon != ""
                 && await _db.Giaohangs.AnyAsync(g => g.Madvvc == vm.Madvvc && g.Mavandon == vm.MaVanDon))
            ModelState.AddModelError(nameof(vm.MaVanDon), "Mã vận đơn này đã có trong một phiếu giao khác của cùng đơn vị vận chuyển.");

        // Cột CHIPHI là decimal(18,0) – chỉ nhận số đồng nguyên
        if (vm.ChiPhi != null && vm.ChiPhi % 1 != 0)
            ModelState.AddModelError(nameof(vm.ChiPhi), "Phí vận chuyển là số đồng nguyên, không có phần lẻ.");

        if (vm.NgayGui != null)
        {
            // Ô nhập chỉ tới phút → so với giờ đặt đã bỏ giây (gửi trong cùng phút đặt hàng vẫn hợp lệ)
            if (vm.NgayGui < TronPhut(vm.Don.NgayDat))
                ModelState.AddModelError(nameof(vm.NgayGui), $"Ngày gửi không được trước lúc khách đặt hàng ({vm.Don.NgayDat.NgayGio()}).");
            else if (vm.NgayGui > DateTime.Now + DoLechChoPhep)
                ModelState.AddModelError(nameof(vm.NgayGui), "Ngày gửi không được ở tương lai.");
        }
    }

    private void KiemTraDiemHanhTrinh(DiemHanhTrinhMoiVM vm, GiaoHangVM giao)
    {
        if (vm.TrangThai != null && !TrangThaiHanhTrinh.DanhSach.Contains(vm.TrangThai))
            ModelState.AddModelError(nameof(vm.TrangThai), "Trạng thái không hợp lệ.");

        if (vm.ThoiGian != null)
        {
            // Hành trình đi tới: không trước lúc gửi hàng và không trước điểm gần nhất (danh sách mới nhất ở đầu)
            var diemGanNhat = giao.HanhTrinhs.FirstOrDefault();
            var mocToiThieu = diemGanNhat?.ThoiGian ?? giao.NgayGui;
            if (vm.ThoiGian < mocToiThieu)
                ModelState.AddModelError(nameof(vm.ThoiGian),
                    $"Thời gian không được trước {mocToiThieu.NgayGio()} ({(diemGanNhat != null ? "điểm hành trình gần nhất" : "lúc gửi hàng")}).");
            else if (vm.ThoiGian > DateTime.Now + DoLechChoPhep)
                ModelState.AddModelError(nameof(vm.ThoiGian), "Thời gian không được ở tương lai.");
        }
    }

    private async Task NapDanhSachDvvcAsync()
    {
        var ds = await _db.Donvivanchuyens.AsNoTracking()
            .OrderBy(v => v.Tendvvc)
            .Select(v => new { v.Madvvc, v.Tendvvc })
            .ToListAsync();
        ViewBag.DsDvvc = new SelectList(ds, "Madvvc", "Tendvvc");
    }

    // Bỏ phần giây – khớp ô nhập ngày giờ (chỉ tới phút)
    private static DateTime TronPhut(DateTime t) => new(t.Year, t.Month, t.Day, t.Hour, t.Minute, 0);

    private static DateTime BayGioTronPhut() => TronPhut(DateTime.Now);

    private IActionResult KhongTimThayDon(string? id)
    {
        TempData["Loi"] = $"Không tìm thấy đơn hàng có mã “{id}”.";
        return RedirectToAction("Index", "DonHang");
    }

    private IActionResult KhongTaoDuocPhieu(string? id)
    {
        TempData["Loi"] = $"Không tạo được phiếu giao cho đơn “{id}”: chỉ tạo cho đơn ở trạng thái “{TrangThaiDon.DaXacNhan}” và chưa có phiếu giao.";
        return RedirectToAction("ChiTiet", "DonHang", new { id });
    }

    private IActionResult KhongCapNhatDuocHanhTrinh(string? id)
    {
        TempData["Loi"] = $"Không cập nhật được hành trình đơn “{id}”: đơn chưa có phiếu giao hoặc kiện hàng đã giao xong / giao thất bại.";
        return RedirectToAction("ChiTiet", "DonHang", new { id });
    }
}
