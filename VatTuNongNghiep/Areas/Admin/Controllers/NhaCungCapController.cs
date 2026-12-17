using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VatTuNongNghiep.Areas.Admin.Models;
using VatTuNongNghiep.Helpers;
using VatTuNongNghiep.Models;

namespace VatTuNongNghiep.Areas.Admin.Controllers;

// Quản lý NHÀ CUNG CẤP (nơi cửa hàng nhập phân bón về bán)
// Danh sách + tìm kiếm, thêm, sửa, xóa. URL: /Admin/NhaCungCap
public class NhaCungCapController : AdminBaseController
{
    private const string TienToMa = "CC";      // mã dạng CC001, CC002...
    private const int SoDongMoiTrang = 10;

    private readonly QlVatTuNongNghiepContext _db;

    public NhaCungCapController(QlVatTuNongNghiepContext db)
    {
        _db = db;
    }

    // ===================== DANH SÁCH + TÌM KIẾM =====================
    // GET /Admin/NhaCungCap?tuKhoa=can tho&trang=1
    public async Task<IActionResult> Index(string? tuKhoa, int trang = 1)
    {
        var truyVan = _db.Nhacungcaps.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            tuKhoa = tuKhoa.Trim();
            // Tìm không dấu theo tên + địa chỉ, và theo mã hoặc số điện thoại
            truyVan = truyVan.Where(n =>
                EF.Functions.Collate(n.Tenncc, "Latin1_General_100_CI_AI").Contains(tuKhoa)
                || EF.Functions.Collate(n.Diachi!, "Latin1_General_100_CI_AI").Contains(tuKhoa)
                || n.Mancc.Contains(tuKhoa)
                || n.Sodienthoai!.Contains(tuKhoa));
        }

        var phanTrang = PhanTrangVM.Tao(await truyVan.CountAsync(), trang, SoDongMoiTrang, tuKhoa);

        var ds = await truyVan
            .OrderBy(n => n.Mancc)
            .Skip(phanTrang.ViTriBatDau)
            .Take(SoDongMoiTrang)
            .Select(n => new NhaCungCapVM
            {
                Mancc = n.Mancc,
                TenNcc = n.Tenncc,
                DiaChi = n.Diachi,
                SoDienThoai = n.Sodienthoai,
                SoPhieuNhap = n.Phieunhaps.Count()
            })
            .ToListAsync();

        ViewBag.PhanTrang = phanTrang;
        return View(ds);
    }

    // ===================== THÊM =====================
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        return View(new NhaCungCapVM { Mancc = await SinhMaMoiAsync() });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(NhaCungCapVM vm)
    {
        vm.TenNcc = vm.TenNcc?.Trim() ?? "";
        if (await TrungTenAsync(vm.TenNcc, null))
            ModelState.AddModelError(nameof(vm.TenNcc), "Nhà cung cấp này đã có trong danh sách.");

        if (!ModelState.IsValid)
        {
            vm.Mancc = await SinhMaMoiAsync();
            return View(vm);
        }

        // Sinh mã lại ngay lúc lưu để chắc chắn không trùng
        var ncc = new Nhacungcap { Mancc = await SinhMaMoiAsync() };
        GanDuLieu(ncc, vm);
        _db.Nhacungcaps.Add(ncc);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Không lưu được (có thể mã vừa bị người khác dùng). Vui lòng bấm Lưu lại.");
            vm.Mancc = await SinhMaMoiAsync();
            return View(vm);
        }

        TempData["ThongBao"] = $"Đã thêm nhà cung cấp {ncc.Mancc} – {ncc.Tenncc}.";
        return RedirectToAction(nameof(Index));
    }

    // ===================== SỬA =====================
    [HttpGet]
    public async Task<IActionResult> Edit(string? id)
    {
        var ncc = await TimNccAsync(id);
        if (ncc == null)
            return KhongTimThay(id);

        return View(new NhaCungCapVM
        {
            Mancc = ncc.Mancc,
            TenNcc = ncc.Tenncc,
            DiaChi = ncc.Diachi,
            SoDienThoai = ncc.Sodienthoai
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string? id, NhaCungCapVM vm)
    {
        var ncc = await TimNccAsync(id);
        if (ncc == null)
            return KhongTimThay(id);

        vm.Mancc = id;                                // mã không cho sửa
        vm.TenNcc = vm.TenNcc?.Trim() ?? "";
        if (await TrungTenAsync(vm.TenNcc, id))
            ModelState.AddModelError(nameof(vm.TenNcc), "Nhà cung cấp này đã có trong danh sách.");

        if (!ModelState.IsValid)
            return View(vm);

        GanDuLieu(ncc, vm);
        await _db.SaveChangesAsync();

        TempData["ThongBao"] = $"Đã cập nhật nhà cung cấp {ncc.Mancc} – {ncc.Tenncc}.";
        return RedirectToAction(nameof(Index));
    }

    // ===================== XÓA =====================
    // GET: trang xác nhận xóa (cho biết đã có phiếu nhập từ nhà cung cấp này chưa)
    [HttpGet]
    public async Task<IActionResult> Delete(string? id)
    {
        var vm = await _db.Nhacungcaps
            .Where(n => n.Mancc == id)
            .Select(n => new NhaCungCapVM
            {
                Mancc = n.Mancc,
                TenNcc = n.Tenncc,
                DiaChi = n.Diachi,
                SoDienThoai = n.Sodienthoai,
                SoPhieuNhap = n.Phieunhaps.Count()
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
        var ncc = await TimNccAsync(id);
        if (ncc == null)
            return KhongTimThay(id);

        // Đã có phiếu nhập thì không cho xóa (khóa ngoại PHIEUNHAP.MANCC)
        int soPhieu = await _db.Phieunhaps.CountAsync(p => p.Mancc == id);
        if (soPhieu > 0)
        {
            TempData["Loi"] = $"Không thể xóa “{ncc.Tenncc}” vì đã có {soPhieu} phiếu nhập từ nhà cung cấp này " +
                              "(cần giữ lại để tra cứu lịch sử nhập hàng).";
            return RedirectToAction(nameof(Index));
        }

        _db.Nhacungcaps.Remove(ncc);
        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // Phòng trường hợp vừa có phiếu nhập được lập giữa lúc kiểm tra và lúc xóa
            TempData["Loi"] = $"Không thể xóa “{ncc.Tenncc}” vì đang được phiếu nhập sử dụng.";
            return RedirectToAction(nameof(Index));
        }

        TempData["ThongBao"] = $"Đã xóa nhà cung cấp {ncc.Mancc} – {ncc.Tenncc}.";
        return RedirectToAction(nameof(Index));
    }

    // ===================== HÀM HỖ TRỢ =====================

    // Chép dữ liệu từ form vào entity (dùng chung Thêm + Sửa); ô trống lưu NULL
    private static void GanDuLieu(Nhacungcap ncc, NhaCungCapVM vm)
    {
        ncc.Tenncc = vm.TenNcc;
        ncc.Diachi = string.IsNullOrWhiteSpace(vm.DiaChi) ? null : vm.DiaChi.Trim();
        ncc.Sodienthoai = string.IsNullOrWhiteSpace(vm.SoDienThoai) ? null : vm.SoDienThoai;
    }

    // Sinh mã kế tiếp: CC + (số lớn nhất hiện có + 1)
    private async Task<string> SinhMaMoiAsync()
    {
        var dsMa = await _db.Nhacungcaps.Select(n => n.Mancc).ToListAsync();
        return MaTuSinh.TaoMaMoi(dsMa, TienToMa);
    }

    // Tìm nhà cung cấp theo mã; thiếu mã trên URL thì coi như không tìm thấy
    private async Task<Nhacungcap?> TimNccAsync(string? id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return null;
        return await _db.Nhacungcaps.FindAsync(id);
    }

    // Kiểm tra trùng tên (không phân biệt hoa/thường); khi sửa thì bỏ qua chính nó
    private Task<bool> TrungTenAsync(string ten, string? boQuaMa)
    {
        return _db.Nhacungcaps.AnyAsync(n => n.Tenncc == ten && n.Mancc != boQuaMa);
    }

    // Mã không tồn tại (vd: đã bị xóa ở tab khác) → quay về danh sách và báo lỗi
    private IActionResult KhongTimThay(string? id)
    {
        TempData["Loi"] = $"Không tìm thấy nhà cung cấp có mã “{id}”. Có thể nhà cung cấp đã bị xóa.";
        return RedirectToAction(nameof(Index));
    }
}
