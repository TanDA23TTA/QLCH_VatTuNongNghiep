using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VatTuNongNghiep.Areas.Admin.Models;
using VatTuNongNghiep.Helpers;
using VatTuNongNghiep.Models;

namespace VatTuNongNghiep.Areas.Admin.Controllers;

// Quản lý danh mục NHÓM CÂY TRỒNG: danh sách + tìm kiếm, thêm, sửa, xóa
// (làm theo mẫu NhomSanPhamController). URL: /Admin/NhomCayTrong
public class NhomCayTrongController : AdminBaseController
{
    private const string TienToMa = "NC";      // mã dạng NC001, NC002...
    private const int SoDongMoiTrang = 10;

    private readonly QlVatTuNongNghiepContext _db;

    public NhomCayTrongController(QlVatTuNongNghiepContext db)
    {
        _db = db;
    }

    // ===================== DANH SÁCH + TÌM KIẾM =====================
    // GET /Admin/NhomCayTrong?tuKhoa=lua&trang=1
    public async Task<IActionResult> Index(string? tuKhoa, int trang = 1)
    {
        var truyVan = _db.Nhomcaytrongs.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            tuKhoa = tuKhoa.Trim();
            // Tìm không dấu theo tên hoặc mô tả (vd gõ "sau rieng" ra "Cây ăn trái"), và theo mã
            truyVan = truyVan.Where(n =>
                EF.Functions.Collate(n.Tennhomcay, "Latin1_General_100_CI_AI").Contains(tuKhoa)
                || EF.Functions.Collate(n.Mota!, "Latin1_General_100_CI_AI").Contains(tuKhoa)
                || n.Manhomcay.Contains(tuKhoa));
        }

        var phanTrang = PhanTrangVM.Tao(await truyVan.CountAsync(), trang, SoDongMoiTrang, tuKhoa);

        var ds = await truyVan
            .OrderBy(n => n.Manhomcay)
            .Skip(phanTrang.ViTriBatDau)
            .Take(SoDongMoiTrang)
            .Select(n => new NhomCayTrongVM
            {
                Manhomcay = n.Manhomcay,
                TenNhomCay = n.Tennhomcay,
                MoTa = n.Mota,
                SoSanPham = n.ApDungChos.Count()       // số sản phẩm có hướng dẫn bón cho nhóm cây này
            })
            .ToListAsync();

        ViewBag.PhanTrang = phanTrang;
        return View(ds);
    }

    // ===================== THÊM =====================
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        return View(new NhomCayTrongVM { Manhomcay = await SinhMaMoiAsync() });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(NhomCayTrongVM vm)
    {
        vm.TenNhomCay = vm.TenNhomCay?.Trim() ?? "";
        if (await TrungTenAsync(vm.TenNhomCay, null))
            ModelState.AddModelError(nameof(vm.TenNhomCay), "Tên nhóm cây này đã tồn tại.");

        if (!ModelState.IsValid)
        {
            vm.Manhomcay = await SinhMaMoiAsync();
            return View(vm);
        }

        // Sinh mã lại ngay lúc lưu để chắc chắn không trùng
        var nhom = new Nhomcaytrong
        {
            Manhomcay = await SinhMaMoiAsync(),
            Tennhomcay = vm.TenNhomCay,
            Mota = ChuanHoa(vm.MoTa)
        };
        _db.Nhomcaytrongs.Add(nhom);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Không lưu được (có thể mã vừa bị người khác dùng). Vui lòng bấm Lưu lại.");
            vm.Manhomcay = await SinhMaMoiAsync();
            return View(vm);
        }

        TempData["ThongBao"] = $"Đã thêm nhóm cây trồng {nhom.Manhomcay} – {nhom.Tennhomcay}.";
        return RedirectToAction(nameof(Index));
    }

    // ===================== SỬA =====================
    [HttpGet]
    public async Task<IActionResult> Edit(string? id)
    {
        var nhom = await TimNhomCayAsync(id);
        if (nhom == null)
            return KhongTimThay(id);

        return View(new NhomCayTrongVM { Manhomcay = nhom.Manhomcay, TenNhomCay = nhom.Tennhomcay, MoTa = nhom.Mota });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string? id, NhomCayTrongVM vm)
    {
        var nhom = await TimNhomCayAsync(id);
        if (nhom == null)
            return KhongTimThay(id);

        vm.Manhomcay = id;                            // mã không cho sửa
        vm.TenNhomCay = vm.TenNhomCay?.Trim() ?? "";
        if (await TrungTenAsync(vm.TenNhomCay, id))
            ModelState.AddModelError(nameof(vm.TenNhomCay), "Tên nhóm cây này đã tồn tại.");

        if (!ModelState.IsValid)
            return View(vm);

        nhom.Tennhomcay = vm.TenNhomCay;
        nhom.Mota = ChuanHoa(vm.MoTa);
        await _db.SaveChangesAsync();

        TempData["ThongBao"] = $"Đã cập nhật nhóm cây trồng {nhom.Manhomcay} – {nhom.Tennhomcay}.";
        return RedirectToAction(nameof(Index));
    }

    // ===================== XÓA =====================
    // GET: trang xác nhận xóa
    [HttpGet]
    public async Task<IActionResult> Delete(string? id)
    {
        var vm = await _db.Nhomcaytrongs
            .Where(n => n.Manhomcay == id)
            .Select(n => new NhomCayTrongVM
            {
                Manhomcay = n.Manhomcay,
                TenNhomCay = n.Tennhomcay,
                MoTa = n.Mota,
                SoSanPham = n.ApDungChos.Count()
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
        var nhom = await TimNhomCayAsync(id);
        if (nhom == null)
            return KhongTimThay(id);

        // Nhóm cây đang có hướng dẫn bón (bảng AP_DUNG_CHO) thì không cho xóa
        int soSanPham = await _db.ApDungChos.CountAsync(a => a.Manhomcay == id);
        if (soSanPham > 0)
        {
            TempData["Loi"] = $"Không thể xóa nhóm cây “{nhom.Tennhomcay}” vì đang có {soSanPham} sản phẩm có hướng dẫn bón cho nhóm cây này. " +
                              "Hãy xóa các hướng dẫn bón đó trước.";
            return RedirectToAction(nameof(Index));
        }

        _db.Nhomcaytrongs.Remove(nhom);
        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            TempData["Loi"] = $"Không thể xóa nhóm cây “{nhom.Tennhomcay}” vì đang được sản phẩm sử dụng.";
            return RedirectToAction(nameof(Index));
        }

        TempData["ThongBao"] = $"Đã xóa nhóm cây trồng {nhom.Manhomcay} – {nhom.Tennhomcay}.";
        return RedirectToAction(nameof(Index));
    }

    // ===================== HÀM HỖ TRỢ =====================

    // Sinh mã kế tiếp: NC + (số lớn nhất hiện có + 1)
    private async Task<string> SinhMaMoiAsync()
    {
        var dsMa = await _db.Nhomcaytrongs.Select(n => n.Manhomcay).ToListAsync();
        return MaTuSinh.TaoMaMoi(dsMa, TienToMa);
    }

    // Tìm nhóm cây theo mã; thiếu mã trên URL thì coi như không tìm thấy
    private async Task<Nhomcaytrong?> TimNhomCayAsync(string? id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return null;
        return await _db.Nhomcaytrongs.FindAsync(id);
    }

    // Kiểm tra trùng tên (không phân biệt hoa/thường); khi sửa thì bỏ qua chính nó
    private Task<bool> TrungTenAsync(string ten, string? boQuaMa)
    {
        return _db.Nhomcaytrongs.AnyAsync(n => n.Tennhomcay == ten && n.Manhomcay != boQuaMa);
    }

    // Chuỗi rỗng/khoảng trắng → null, ngược lại cắt khoảng trắng 2 đầu
    private static string? ChuanHoa(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

    private IActionResult KhongTimThay(string? id)
    {
        TempData["Loi"] = $"Không tìm thấy nhóm cây trồng có mã “{id}”. Có thể nhóm cây đã bị xóa.";
        return RedirectToAction(nameof(Index));
    }
}
