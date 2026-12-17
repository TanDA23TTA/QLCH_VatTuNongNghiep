using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VatTuNongNghiep.Areas.Admin.Models;
using VatTuNongNghiep.Helpers;
using VatTuNongNghiep.Models;

namespace VatTuNongNghiep.Areas.Admin.Controllers;

// Quản lý ĐƠN VỊ VẬN CHUYỂN (cửa hàng không tự giao mà gửi qua GHN, Viettel Post...)
// Danh sách + tìm kiếm, thêm, sửa, xóa. URL: /Admin/DonViVanChuyen
public class DonViVanChuyenController : AdminBaseController
{
    private const string TienToMa = "VC";      // mã dạng VC001, VC002...
    private const int SoDongMoiTrang = 10;

    private readonly QlVatTuNongNghiepContext _db;

    public DonViVanChuyenController(QlVatTuNongNghiepContext db)
    {
        _db = db;
    }

    // ===================== DANH SÁCH + TÌM KIẾM =====================
    // GET /Admin/DonViVanChuyen?tuKhoa=viettel&trang=1
    public async Task<IActionResult> Index(string? tuKhoa, int trang = 1)
    {
        var truyVan = _db.Donvivanchuyens.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            tuKhoa = tuKhoa.Trim();
            // Tìm không dấu theo tên, và theo mã hoặc số điện thoại
            truyVan = truyVan.Where(v =>
                EF.Functions.Collate(v.Tendvvc, "Latin1_General_100_CI_AI").Contains(tuKhoa)
                || v.Madvvc.Contains(tuKhoa)
                || v.Sdt!.Contains(tuKhoa));
        }

        var phanTrang = PhanTrangVM.Tao(await truyVan.CountAsync(), trang, SoDongMoiTrang, tuKhoa);

        var ds = await truyVan
            .OrderBy(v => v.Madvvc)
            .Skip(phanTrang.ViTriBatDau)
            .Take(SoDongMoiTrang)
            .Select(v => new DonViVanChuyenVM
            {
                Madvvc = v.Madvvc,
                TenDvvc = v.Tendvvc,
                Sdt = v.Sdt,
                SoLanGiao = v.Giaohangs.Count()
            })
            .ToListAsync();

        ViewBag.PhanTrang = phanTrang;
        return View(ds);
    }

    // ===================== THÊM =====================
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        return View(new DonViVanChuyenVM { Madvvc = await SinhMaMoiAsync() });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DonViVanChuyenVM vm)
    {
        vm.TenDvvc = vm.TenDvvc?.Trim() ?? "";
        if (await TrungTenAsync(vm.TenDvvc, null))
            ModelState.AddModelError(nameof(vm.TenDvvc), "Đơn vị vận chuyển này đã có trong danh sách.");

        if (!ModelState.IsValid)
        {
            vm.Madvvc = await SinhMaMoiAsync();
            return View(vm);
        }

        // Sinh mã lại ngay lúc lưu để chắc chắn không trùng
        var dvvc = new Donvivanchuyen
        {
            Madvvc = await SinhMaMoiAsync(),
            Tendvvc = vm.TenDvvc,
            Sdt = string.IsNullOrWhiteSpace(vm.Sdt) ? null : vm.Sdt
        };
        _db.Donvivanchuyens.Add(dvvc);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Không lưu được (có thể mã vừa bị người khác dùng). Vui lòng bấm Lưu lại.");
            vm.Madvvc = await SinhMaMoiAsync();
            return View(vm);
        }

        TempData["ThongBao"] = $"Đã thêm đơn vị vận chuyển {dvvc.Madvvc} – {dvvc.Tendvvc}.";
        return RedirectToAction(nameof(Index));
    }

    // ===================== SỬA =====================
    [HttpGet]
    public async Task<IActionResult> Edit(string? id)
    {
        var dvvc = await TimDvvcAsync(id);
        if (dvvc == null)
            return KhongTimThay(id);

        return View(new DonViVanChuyenVM { Madvvc = dvvc.Madvvc, TenDvvc = dvvc.Tendvvc, Sdt = dvvc.Sdt });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string? id, DonViVanChuyenVM vm)
    {
        var dvvc = await TimDvvcAsync(id);
        if (dvvc == null)
            return KhongTimThay(id);

        vm.Madvvc = id;                               // mã không cho sửa
        vm.TenDvvc = vm.TenDvvc?.Trim() ?? "";
        if (await TrungTenAsync(vm.TenDvvc, id))
            ModelState.AddModelError(nameof(vm.TenDvvc), "Đơn vị vận chuyển này đã có trong danh sách.");

        if (!ModelState.IsValid)
            return View(vm);

        dvvc.Tendvvc = vm.TenDvvc;
        dvvc.Sdt = string.IsNullOrWhiteSpace(vm.Sdt) ? null : vm.Sdt;
        await _db.SaveChangesAsync();

        TempData["ThongBao"] = $"Đã cập nhật đơn vị vận chuyển {dvvc.Madvvc} – {dvvc.Tendvvc}.";
        return RedirectToAction(nameof(Index));
    }

    // ===================== XÓA =====================
    // GET: trang xác nhận xóa (cho biết đơn vị đã dùng để giao hàng chưa)
    [HttpGet]
    public async Task<IActionResult> Delete(string? id)
    {
        var vm = await _db.Donvivanchuyens
            .Where(v => v.Madvvc == id)
            .Select(v => new DonViVanChuyenVM
            {
                Madvvc = v.Madvvc,
                TenDvvc = v.Tendvvc,
                Sdt = v.Sdt,
                SoLanGiao = v.Giaohangs.Count()
            })
            .FirstOrDefaultAsync();

        if (vm == null)
            return KhongTimThay(id);

        return View(vm);
    }

    // POST: thực hiện xóa
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string? id)
    {
        var dvvc = await TimDvvcAsync(id);
        if (dvvc == null)
            return KhongTimThay(id);

        // Đã có phiếu giao hàng dùng đơn vị này thì không cho xóa (khóa ngoại GIAOHANG.MADVVC)
        int soLanGiao = await _db.Giaohangs.CountAsync(g => g.Madvvc == id);
        if (soLanGiao > 0)
        {
            TempData["Loi"] = $"Không thể xóa “{dvvc.Tendvvc}” vì đã có {soLanGiao} phiếu giao hàng dùng đơn vị này " +
                              "(cần giữ lại để tra cứu hành trình đơn hàng).";
            return RedirectToAction(nameof(Index));
        }

        _db.Donvivanchuyens.Remove(dvvc);
        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // Phòng trường hợp vừa có phiếu giao được tạo giữa lúc kiểm tra và lúc xóa
            TempData["Loi"] = $"Không thể xóa “{dvvc.Tendvvc}” vì đang được phiếu giao hàng sử dụng.";
            return RedirectToAction(nameof(Index));
        }

        TempData["ThongBao"] = $"Đã xóa đơn vị vận chuyển {dvvc.Madvvc} – {dvvc.Tendvvc}.";
        return RedirectToAction(nameof(Index));
    }

    // ===================== HÀM HỖ TRỢ =====================

    // Sinh mã kế tiếp: VC + (số lớn nhất hiện có + 1)
    private async Task<string> SinhMaMoiAsync()
    {
        var dsMa = await _db.Donvivanchuyens.Select(v => v.Madvvc).ToListAsync();
        return MaTuSinh.TaoMaMoi(dsMa, TienToMa);
    }

    // Tìm đơn vị theo mã; thiếu mã trên URL thì coi như không tìm thấy
    private async Task<Donvivanchuyen?> TimDvvcAsync(string? id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return null;
        return await _db.Donvivanchuyens.FindAsync(id);
    }

    // Kiểm tra trùng tên (không phân biệt hoa/thường); khi sửa thì bỏ qua chính nó
    private Task<bool> TrungTenAsync(string ten, string? boQuaMa)
    {
        return _db.Donvivanchuyens.AnyAsync(v => v.Tendvvc == ten && v.Madvvc != boQuaMa);
    }

    // Mã không tồn tại (vd: đã bị xóa ở tab khác) → quay về danh sách và báo lỗi
    private IActionResult KhongTimThay(string? id)
    {
        TempData["Loi"] = $"Không tìm thấy đơn vị vận chuyển có mã “{id}”. Có thể đơn vị đã bị xóa.";
        return RedirectToAction(nameof(Index));
    }
}
