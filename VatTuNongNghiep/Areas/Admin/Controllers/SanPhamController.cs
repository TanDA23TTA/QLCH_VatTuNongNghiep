using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VatTuNongNghiep.Areas.Admin.Models;
using VatTuNongNghiep.Helpers;
using VatTuNongNghiep.Models;

namespace VatTuNongNghiep.Areas.Admin.Controllers;

// Quản lý SẢN PHẨM PHÂN BÓN: danh sách + tìm kiếm/lọc, thêm, sửa, xóa, upload ảnh
// (làm theo mẫu NhomSanPhamController). URL: /Admin/SanPham
public class SanPhamController : AdminBaseController
{
    private const string TienToMa = "SP";      // mã dạng SP001, SP002...
    private const int SoDongMoiTrang = 10;

    private readonly QlVatTuNongNghiepContext _db;
    private readonly IWebHostEnvironment _moiTruong;   // để lấy đường dẫn thư mục wwwroot

    public SanPhamController(QlVatTuNongNghiepContext db, IWebHostEnvironment moiTruong)
    {
        _db = db;
        _moiTruong = moiTruong;
    }

    // ===================== DANH SÁCH + TÌM KIẾM + LỌC =====================
    // GET /Admin/SanPham?tuKhoa=npk&nhom=NH001&thuongHieu=TH002&trang=1
    public async Task<IActionResult> Index(string? tuKhoa, string? nhom, string? thuongHieu, int trang = 1)
    {
        var truyVan = _db.Sanphams.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            tuKhoa = tuKhoa.Trim();
            // Tìm không dấu theo tên, và theo mã
            truyVan = truyVan.Where(s =>
                EF.Functions.Collate(s.Tensp, "Latin1_General_100_CI_AI").Contains(tuKhoa)
                || s.Masp.Contains(tuKhoa));
        }
        if (!string.IsNullOrEmpty(nhom))
            truyVan = truyVan.Where(s => s.Manhom == nhom);
        if (!string.IsNullOrEmpty(thuongHieu))
            truyVan = truyVan.Where(s => s.Mathuonghieu == thuongHieu);

        var phanTrang = PhanTrangVM.Tao(await truyVan.CountAsync(), trang, SoDongMoiTrang, tuKhoa);
        phanTrang.ThamSoLoc["nhom"] = nhom;               // giữ bộ lọc khi chuyển trang
        phanTrang.ThamSoLoc["thuongHieu"] = thuongHieu;

        var ds = await truyVan
            .OrderBy(s => s.Masp)
            .Skip(phanTrang.ViTriBatDau)
            .Take(SoDongMoiTrang)
            .Select(s => new SanPhamVM
            {
                Masp = s.Masp,
                TenSp = s.Tensp,
                TenNhom = s.ManhomNavigation.Tennhom,
                TenThuongHieu = s.MathuonghieuNavigation.Tenthuonghieu,
                DonViTinh = s.Donvitinh,
                SoLuongTon = s.Soluongton,
                GiaBan = s.Giaban,
                HinhAnh = s.Hinhanh
            })
            .ToListAsync();

        ViewBag.PhanTrang = phanTrang;
        ViewBag.Nhom = nhom;
        ViewBag.ThuongHieu = thuongHieu;
        await NapDanhSachChonAsync(nhom, thuongHieu);   // đánh dấu sẵn mục đang lọc
        return View(ds);
    }

    // ===================== THÊM =====================
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await NapDanhSachChonAsync();
        return View(new SanPhamVM { Masp = await SinhMaMoiAsync(), SoLuongTon = 0 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SanPhamVM vm)
    {
        vm.TenSp = vm.TenSp?.Trim() ?? "";
        await KiemTraDuLieuAsync(vm, null);

        if (!ModelState.IsValid)
        {
            vm.Masp = await SinhMaMoiAsync();
            await NapDanhSachChonAsync();
            return View(vm);
        }

        // Sinh mã lại ngay lúc lưu để chắc chắn không trùng
        var sp = new Sanpham { Masp = await SinhMaMoiAsync() };
        GanDuLieu(sp, vm);

        // Có chọn ảnh thì lưu file vào wwwroot/images/sanpham, DB chỉ giữ tên file
        if (vm.FileAnh != null)
            sp.Hinhanh = await XuLyHinhAnh.LuuAsync(vm.FileAnh, _moiTruong.WebRootPath, XuLyHinhAnh.ThuMucSanPham, sp.Masp);

        _db.Sanphams.Add(sp);
        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // Lưu DB lỗi thì xóa luôn file ảnh vừa lưu để không bị file "mồ côi"
            XuLyHinhAnh.Xoa(sp.Hinhanh, _moiTruong.WebRootPath, XuLyHinhAnh.ThuMucSanPham);
            ModelState.AddModelError(string.Empty, "Không lưu được (có thể mã vừa bị người khác dùng). Vui lòng bấm Lưu lại.");
            vm.Masp = await SinhMaMoiAsync();
            await NapDanhSachChonAsync();
            return View(vm);
        }

        TempData["ThongBao"] = $"Đã thêm sản phẩm {sp.Masp} – {sp.Tensp}.";
        return RedirectToAction(nameof(Index));
    }

    // ===================== SỬA =====================
    [HttpGet]
    public async Task<IActionResult> Edit(string? id)
    {
        var sp = await TimSanPhamAsync(id);
        if (sp == null)
            return KhongTimThay(id);

        await NapDanhSachChonAsync();
        return View(new SanPhamVM
        {
            Masp = sp.Masp,
            TenSp = sp.Tensp,
            Manhom = sp.Manhom,
            Mathuonghieu = sp.Mathuonghieu,
            DonViTinh = sp.Donvitinh,
            SoLuongTon = sp.Soluongton,
            GiaBan = sp.Giaban,
            HuongDanSuDung = sp.Huongdansudung,
            MoTa = sp.Mota,
            HinhAnh = sp.Hinhanh
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string? id, SanPhamVM vm)
    {
        var sp = await TimSanPhamAsync(id);
        if (sp == null)
            return KhongTimThay(id);

        vm.Masp = id;                                   // mã không cho sửa
        vm.HinhAnh = sp.Hinhanh;                        // ảnh hiện tại lấy từ DB, không tin form
        vm.TenSp = vm.TenSp?.Trim() ?? "";
        await KiemTraDuLieuAsync(vm, id);

        if (!ModelState.IsValid)
        {
            await NapDanhSachChonAsync();
            return View(vm);
        }

        GanDuLieu(sp, vm);

        // Xử lý ảnh: chọn ảnh mới → thay ảnh cũ; tích "Xóa ảnh" → bỏ ảnh
        string? anhCanXoa = null;
        if (vm.FileAnh != null)
        {
            anhCanXoa = sp.Hinhanh;
            sp.Hinhanh = await XuLyHinhAnh.LuuAsync(vm.FileAnh, _moiTruong.WebRootPath, XuLyHinhAnh.ThuMucSanPham, sp.Masp);
        }
        else if (vm.XoaAnh)
        {
            anhCanXoa = sp.Hinhanh;
            sp.Hinhanh = null;
        }

        await _db.SaveChangesAsync();
        // Chỉ xóa file cũ SAU KHI lưu DB thành công
        XuLyHinhAnh.Xoa(anhCanXoa, _moiTruong.WebRootPath, XuLyHinhAnh.ThuMucSanPham);

        TempData["ThongBao"] = $"Đã cập nhật sản phẩm {sp.Masp} – {sp.Tensp}.";
        return RedirectToAction(nameof(Index));
    }

    // ===================== XÓA =====================
    // GET: trang xác nhận xóa
    [HttpGet]
    public async Task<IActionResult> Delete(string? id)
    {
        var vm = await _db.Sanphams
            .Where(s => s.Masp == id)
            .Select(s => new SanPhamVM
            {
                Masp = s.Masp,
                TenSp = s.Tensp,
                TenNhom = s.ManhomNavigation.Tennhom,
                TenThuongHieu = s.MathuonghieuNavigation.Tenthuonghieu,
                DonViTinh = s.Donvitinh,
                SoLuongTon = s.Soluongton,
                GiaBan = s.Giaban,
                HinhAnh = s.Hinhanh,
                SoDonHang = s.ChiTietDonHangs.Count(),
                SoPhieuNhap = s.ChiTietPhieuNhaps.Count()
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
        if (string.IsNullOrWhiteSpace(id))
            return KhongTimThay(id);

        // Lấy sản phẩm kèm các bảng chi tiết "thuộc về" sản phẩm để xóa cùng
        var sp = await _db.Sanphams
            .Include(s => s.CoThanhPhans)
            .Include(s => s.ApDungChos)
            .Include(s => s.Macongdungs)
            .FirstOrDefaultAsync(s => s.Masp == id);
        if (sp == null)
            return KhongTimThay(id);

        // Sản phẩm đã có trong đơn hàng / phiếu nhập thì KHÔNG xóa (giữ lịch sử mua bán)
        int soDon = await _db.ChiTietDonHangs.CountAsync(c => c.Masp == id);
        int soPhieu = await _db.ChiTietPhieuNhaps.CountAsync(c => c.Masp == id);
        if (soDon > 0 || soPhieu > 0)
        {
            TempData["Loi"] = $"Không thể xóa sản phẩm “{sp.Tensp}” vì đã có trong {soDon} đơn hàng và {soPhieu} phiếu nhập. " +
                              "Có thể đặt số lượng tồn về 0 để ngừng bán.";
            return RedirectToAction(nameof(Index));
        }

        // Xóa thành phần, cây trồng áp dụng, công dụng của sản phẩm rồi mới xóa sản phẩm
        _db.CoThanhPhans.RemoveRange(sp.CoThanhPhans);
        _db.ApDungChos.RemoveRange(sp.ApDungChos);
        sp.Macongdungs.Clear();                         // xóa dòng trong bảng CO_CONG_DUNG
        _db.Sanphams.Remove(sp);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            TempData["Loi"] = $"Không thể xóa sản phẩm “{sp.Tensp}” vì đang được dữ liệu khác sử dụng.";
            return RedirectToAction(nameof(Index));
        }

        XuLyHinhAnh.Xoa(sp.Hinhanh, _moiTruong.WebRootPath, XuLyHinhAnh.ThuMucSanPham);
        TempData["ThongBao"] = $"Đã xóa sản phẩm {sp.Masp} – {sp.Tensp}.";
        return RedirectToAction(nameof(Index));
    }

    // ===================== HÀM HỖ TRỢ =====================

    // Kiểm tra thêm những gì Data Annotation không làm được
    private async Task KiemTraDuLieuAsync(SanPhamVM vm, string? boQuaMa)
    {
        // Nhóm / thương hiệu phải tồn tại thật (phòng sửa form bằng công cụ trình duyệt)
        if (!string.IsNullOrEmpty(vm.Manhom) && !await _db.Nhomsanphams.AnyAsync(n => n.Manhom == vm.Manhom))
            ModelState.AddModelError(nameof(vm.Manhom), "Nhóm sản phẩm không hợp lệ.");
        if (!string.IsNullOrEmpty(vm.Mathuonghieu) && !await _db.Thuonghieus.AnyAsync(t => t.Mathuonghieu == vm.Mathuonghieu))
            ModelState.AddModelError(nameof(vm.Mathuonghieu), "Thương hiệu không hợp lệ.");

        // Cùng thương hiệu thì không được trùng tên sản phẩm (khác thương hiệu thì được)
        if (!string.IsNullOrEmpty(vm.TenSp) && await _db.Sanphams.AnyAsync(s =>
                s.Tensp == vm.TenSp && s.Mathuonghieu == vm.Mathuonghieu && s.Masp != boQuaMa))
            ModelState.AddModelError(nameof(vm.TenSp), "Thương hiệu này đã có sản phẩm cùng tên.");

        if (vm.FileAnh != null && XuLyHinhAnh.KiemTra(vm.FileAnh) is string loiAnh)
            ModelState.AddModelError(nameof(vm.FileAnh), loiAnh);
    }

    // Chép dữ liệu từ form sang entity (dùng chung cho Thêm và Sửa)
    private static void GanDuLieu(Sanpham sp, SanPhamVM vm)
    {
        sp.Tensp = vm.TenSp;
        sp.Manhom = vm.Manhom!;
        sp.Mathuonghieu = vm.Mathuonghieu!;
        sp.Donvitinh = vm.DonViTinh.Trim();
        sp.Soluongton = vm.SoLuongTon ?? 0;
        sp.Giaban = vm.GiaBan ?? 0;
        sp.Huongdansudung = ChuanHoa(vm.HuongDanSuDung);
        sp.Mota = ChuanHoa(vm.MoTa);
    }

    // Nạp danh sách nhóm sản phẩm và thương hiệu cho các ô chọn (dropdown).
    // nhomChon, thChon: giá trị được chọn sẵn (dùng cho bộ lọc ở trang danh sách)
    private async Task NapDanhSachChonAsync(string? nhomChon = null, string? thChon = null)
    {
        ViewBag.DsNhom = new SelectList(
            await _db.Nhomsanphams.AsNoTracking().OrderBy(n => n.Tennhom).ToListAsync(), "Manhom", "Tennhom", nhomChon);
        ViewBag.DsThuongHieu = new SelectList(
            await _db.Thuonghieus.AsNoTracking().OrderBy(t => t.Tenthuonghieu).ToListAsync(), "Mathuonghieu", "Tenthuonghieu", thChon);
    }

    // Sinh mã kế tiếp: SP + (số lớn nhất hiện có + 1)
    private async Task<string> SinhMaMoiAsync()
    {
        var dsMa = await _db.Sanphams.Select(s => s.Masp).ToListAsync();
        return MaTuSinh.TaoMaMoi(dsMa, TienToMa);
    }

    // Tìm sản phẩm theo mã; thiếu mã trên URL thì coi như không tìm thấy
    private async Task<Sanpham?> TimSanPhamAsync(string? id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return null;
        return await _db.Sanphams.FindAsync(id);
    }

    // Chuỗi rỗng/khoảng trắng → null, ngược lại cắt khoảng trắng 2 đầu
    private static string? ChuanHoa(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

    private IActionResult KhongTimThay(string? id)
    {
        TempData["Loi"] = $"Không tìm thấy sản phẩm có mã “{id}”. Có thể sản phẩm đã bị xóa.";
        return RedirectToAction(nameof(Index));
    }
}
