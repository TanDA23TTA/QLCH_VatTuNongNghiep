using System.Globalization;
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
                HinhAnh = s.Hinhanh,
                SoThanhPhan = s.CoThanhPhans.Count(),
                SoCongDung = s.Macongdungs.Count(),
                SoNhomCay = s.ApDungChos.Count()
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
                SoPhieuNhap = s.ChiTietPhieuNhaps.Count(),
                DsCongDung = s.Macongdungs.OrderBy(c => c.Macongdung).Select(c => c.Tencongdung).ToList(),
                DsNhomCay = s.ApDungChos.OrderBy(a => a.Manhomcay).Select(a => a.ManhomcayNavigation.Tennhomcay).ToList()
            })
            .FirstOrDefaultAsync();

        // Thành phần + hàm lượng (ghép chuỗi ở C# để định dạng số cho đẹp)
        if (vm != null)
        {
            var dsTp = await _db.CoThanhPhans
                .Where(c => c.Masp == id)
                .OrderBy(c => c.Mathanhphan)
                .Select(c => new { c.MathanhphanNavigation.Tenthanhphan, c.Hamluong, c.MathanhphanNavigation.Donvihamluong })
                .ToListAsync();
            vm.DsThanhPhan = dsTp.Select(t => HienThiThanhPhan(t.Tenthanhphan, t.Hamluong, t.Donvihamluong)).ToList();
        }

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

    // ===================== THÀNH PHẦN & CÔNG DỤNG =====================
    // GET /Admin/SanPham/ThanhPhanCongDung/SP001
    [HttpGet]
    public async Task<IActionResult> ThanhPhanCongDung(string? id)
    {
        var vm = await _db.Sanphams
            .Where(s => s.Masp == id)
            .Select(s => new SanPhamThanhPhanVM
            {
                Masp = s.Masp,
                TenSp = s.Tensp,
                HinhAnh = s.Hinhanh,
                TenNhom = s.ManhomNavigation.Tennhom,
                CongDungDaChon = s.Macongdungs.Select(c => c.Macongdung).ToList()
            })
            .FirstOrDefaultAsync();
        if (vm == null)
            return KhongTimThay(id);

        var dsTp = await _db.CoThanhPhans
            .Where(c => c.Masp == id)
            .OrderBy(c => c.Mathanhphan)
            .ToListAsync();
        // Số hiển thị trong ô nhập luôn dùng dấu chấm (vd 0.5), bỏ số 0 thừa (20.00 → 20)
        vm.ThanhPhans = dsTp.Select(c => new DongThanhPhanVM
        {
            Mathanhphan = c.Mathanhphan,
            HamLuong = c.Hamluong?.ToString("0.##", CultureInfo.InvariantCulture)
        }).ToList();

        await NapDanhMucThanhPhanCongDungAsync();
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ThanhPhanCongDung(string? id, SanPhamThanhPhanVM vm)
    {
        if (string.IsNullOrWhiteSpace(id))
            return KhongTimThay(id);

        var sp = await _db.Sanphams
            .Include(s => s.ManhomNavigation)
            .Include(s => s.CoThanhPhans)
            .Include(s => s.Macongdungs)
            .FirstOrDefaultAsync(s => s.Masp == id);
        if (sp == null)
            return KhongTimThay(id);

        // ----- 1. Kiểm tra các dòng thành phần -----
        var maTpHopLe = (await _db.Thanhphans.Select(t => t.Mathanhphan).ToListAsync()).ToHashSet();
        var tpMoi = new Dictionary<string, decimal?>();      // mã thành phần → hàm lượng
        int soDong = 0;
        foreach (var dong in vm.ThanhPhans)
        {
            soDong++;
            var ma = dong.Mathanhphan?.Trim();
            var chuoiHl = dong.HamLuong?.Trim();

            if (string.IsNullOrEmpty(ma))
            {
                // Dòng trống hoàn toàn thì bỏ qua; có hàm lượng mà chưa chọn thành phần thì báo lỗi
                if (!string.IsNullOrEmpty(chuoiHl))
                    ModelState.AddModelError(string.Empty, $"Dòng {soDong}: chưa chọn thành phần.");
                continue;
            }
            if (!maTpHopLe.Contains(ma))
            {
                ModelState.AddModelError(string.Empty, $"Dòng {soDong}: thành phần không hợp lệ.");
                continue;
            }
            if (tpMoi.ContainsKey(ma))
            {
                ModelState.AddModelError(string.Empty, $"Dòng {soDong}: thành phần này đã được chọn ở dòng trên.");
                continue;
            }

            decimal? hamLuong = null;                          // cột HAMLUONG cho phép để trống
            if (!string.IsNullOrEmpty(chuoiHl))
            {
                if (!DocSoThapPhan(chuoiHl, out var so))
                {
                    ModelState.AddModelError(string.Empty, $"Dòng {soDong}: hàm lượng “{chuoiHl}” không phải là số.");
                    continue;
                }
                // Cột HAMLUONG là decimal(5,2): tối đa 999,99 và 2 chữ số lẻ
                if (so < 0 || so > 999.99m)
                {
                    ModelState.AddModelError(string.Empty, $"Dòng {soDong}: hàm lượng phải từ 0 đến 999,99.");
                    continue;
                }
                if (decimal.Round(so, 2) != so)
                {
                    ModelState.AddModelError(string.Empty, $"Dòng {soDong}: hàm lượng chỉ được tối đa 2 chữ số sau dấu phẩy.");
                    continue;
                }
                hamLuong = so;
            }
            tpMoi[ma] = hamLuong;
        }

        // Chỉ giữ các mã công dụng có thật trong database
        var cdChon = (vm.CongDungDaChon ?? new()).Distinct().ToList();
        var dsCongDungChon = await _db.Congdungs.Where(c => cdChon.Contains(c.Macongdung)).ToListAsync();

        if (!ModelState.IsValid)
        {
            vm.Masp = sp.Masp;
            vm.TenSp = sp.Tensp;
            vm.HinhAnh = sp.Hinhanh;
            vm.TenNhom = sp.ManhomNavigation.Tennhom;
            await NapDanhMucThanhPhanCongDungAsync();
            return View(vm);
        }

        // ----- 2. Cập nhật CO_THANH_PHAN: so sánh cũ/mới → xóa, sửa, thêm -----
        foreach (var cu in sp.CoThanhPhans.ToList())
        {
            if (tpMoi.TryGetValue(cu.Mathanhphan, out var hl))
                cu.Hamluong = hl;                              // vẫn còn → cập nhật hàm lượng
            else
                _db.CoThanhPhans.Remove(cu);                   // bị bỏ → xóa
        }
        var maDaCo = sp.CoThanhPhans.Select(c => c.Mathanhphan).ToHashSet();
        foreach (var (ma, hl) in tpMoi.Where(t => !maDaCo.Contains(t.Key)))
            _db.CoThanhPhans.Add(new CoThanhPhan { Masp = sp.Masp, Mathanhphan = ma, Hamluong = hl });

        // ----- 3. Cập nhật CO_CONG_DUNG (quan hệ nhiều-nhiều Sanpham.Macongdungs) -----
        foreach (var cd in sp.Macongdungs.Where(c => !cdChon.Contains(c.Macongdung)).ToList())
            sp.Macongdungs.Remove(cd);                         // bỏ tích → xóa dòng CO_CONG_DUNG
        foreach (var cd in dsCongDungChon.Where(c => !sp.Macongdungs.Contains(c)))
            sp.Macongdungs.Add(cd);                            // tích mới → thêm dòng CO_CONG_DUNG

        await _db.SaveChangesAsync();

        TempData["ThongBao"] = $"Đã lưu {tpMoi.Count} thành phần và {dsCongDungChon.Count} công dụng cho sản phẩm {sp.Masp} – {sp.Tensp}.";
        return RedirectToAction(nameof(Index));
    }

    // ===================== HƯỚNG DẪN BÓN THEO CÂY TRỒNG =====================
    // GET /Admin/SanPham/HuongDanBon/SP001
    [HttpGet]
    public async Task<IActionResult> HuongDanBon(string? id)
    {
        var vm = await _db.Sanphams
            .Where(s => s.Masp == id)
            .Select(s => new SanPhamHuongDanBonVM
            {
                Masp = s.Masp,
                TenSp = s.Tensp,
                HinhAnh = s.Hinhanh,
                TenNhom = s.ManhomNavigation.Tennhom
            })
            .FirstOrDefaultAsync();
        if (vm == null)
            return KhongTimThay(id);

        var dsCu = await _db.ApDungChos
            .Where(a => a.Masp == id)
            .OrderBy(a => a.Manhomcay)
            .ToListAsync();
        vm.HuongDans = dsCu.Select(a => new DongHuongDanBonVM
        {
            Manhomcay = a.Manhomcay,
            ThoiGianBon = a.Thoigianbon,
            KhoiLuongBon = a.Khoiluongbon.ToString("0.##", CultureInfo.InvariantCulture),  // 100.00 → 100
            DonViKhoiLuong = a.Donvikhoiluong
        }).ToList();

        await NapDanhSachNhomCayAsync();
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> HuongDanBon(string? id, SanPhamHuongDanBonVM vm)
    {
        if (string.IsNullOrWhiteSpace(id))
            return KhongTimThay(id);

        var sp = await _db.Sanphams
            .Include(s => s.ManhomNavigation)
            .Include(s => s.ApDungChos)
            .FirstOrDefaultAsync(s => s.Masp == id);
        if (sp == null)
            return KhongTimThay(id);

        // ----- 1. Kiểm tra từng dòng -----
        var maNcHopLe = (await _db.Nhomcaytrongs.Select(n => n.Manhomcay).ToListAsync()).ToHashSet();
        var hdMoi = new Dictionary<string, (string ThoiGian, decimal KhoiLuong, string? DonVi)>();   // mã nhóm cây → dữ liệu
        int soDong = 0;
        foreach (var dong in vm.HuongDans)
        {
            soDong++;
            var ma = dong.Manhomcay?.Trim();
            var thoiGian = dong.ThoiGianBon?.Trim();
            var chuoiKl = dong.KhoiLuongBon?.Trim();
            var donVi = string.IsNullOrWhiteSpace(dong.DonViKhoiLuong) ? null : dong.DonViKhoiLuong.Trim();

            // Dòng trống hoàn toàn thì bỏ qua
            if (string.IsNullOrEmpty(ma) && string.IsNullOrEmpty(thoiGian) && string.IsNullOrEmpty(chuoiKl) && donVi == null)
                continue;

            var loi = new List<string>();
            if (string.IsNullOrEmpty(ma))
                loi.Add("chưa chọn nhóm cây");
            else if (!maNcHopLe.Contains(ma))
                loi.Add("nhóm cây không hợp lệ");
            else if (hdMoi.ContainsKey(ma))
                loi.Add("nhóm cây này đã có ở dòng trên (mỗi nhóm cây chỉ 1 dòng)");

            if (string.IsNullOrEmpty(thoiGian))
                loi.Add("chưa nhập thời gian bón");
            else if (thoiGian.Length > 100)
                loi.Add("thời gian bón tối đa 100 ký tự");

            decimal khoiLuong = 0;
            if (string.IsNullOrEmpty(chuoiKl))
                loi.Add("chưa nhập khối lượng bón");
            else if (!DocSoThapPhan(chuoiKl, out khoiLuong))
                loi.Add($"khối lượng “{chuoiKl}” không phải là số");
            // Cột KHOILUONGBON là decimal(8,2): tối đa 999.999,99 và 2 chữ số lẻ
            else if (khoiLuong <= 0 || khoiLuong > 999_999.99m)
                loi.Add("khối lượng phải lớn hơn 0 và không quá 999.999,99");
            else if (decimal.Round(khoiLuong, 2) != khoiLuong)
                loi.Add("khối lượng chỉ được tối đa 2 chữ số sau dấu phẩy");

            if (donVi?.Length > 20)
                loi.Add("đơn vị tối đa 20 ký tự");

            if (loi.Any())
            {
                ModelState.AddModelError(string.Empty, $"Dòng {soDong}: {string.Join("; ", loi)}.");
                continue;
            }
            hdMoi[ma!] = (thoiGian!, khoiLuong, donVi);
        }

        if (!ModelState.IsValid)
        {
            vm.Masp = sp.Masp;
            vm.TenSp = sp.Tensp;
            vm.HinhAnh = sp.Hinhanh;
            vm.TenNhom = sp.ManhomNavigation.Tennhom;
            await NapDanhSachNhomCayAsync();
            return View(vm);
        }

        // ----- 2. Cập nhật AP_DUNG_CHO: so sánh cũ/mới → xóa, sửa, thêm (giống Bước 13) -----
        foreach (var cu in sp.ApDungChos.ToList())
        {
            if (hdMoi.TryGetValue(cu.Manhomcay, out var moi))
            {
                cu.Thoigianbon = moi.ThoiGian;                 // vẫn còn → cập nhật
                cu.Khoiluongbon = moi.KhoiLuong;
                cu.Donvikhoiluong = moi.DonVi;
            }
            else
            {
                _db.ApDungChos.Remove(cu);                     // bị bỏ → xóa
            }
        }
        var maDaCo = sp.ApDungChos.Select(a => a.Manhomcay).ToHashSet();
        foreach (var (ma, moi) in hdMoi.Where(h => !maDaCo.Contains(h.Key)))
        {
            _db.ApDungChos.Add(new ApDungCho
            {
                Masp = sp.Masp,
                Manhomcay = ma,
                Thoigianbon = moi.ThoiGian,
                Khoiluongbon = moi.KhoiLuong,
                Donvikhoiluong = moi.DonVi
            });
        }

        await _db.SaveChangesAsync();

        TempData["ThongBao"] = $"Đã lưu hướng dẫn bón cho {hdMoi.Count} nhóm cây của sản phẩm {sp.Masp} – {sp.Tensp}.";
        return RedirectToAction(nameof(Index));
    }

    // ===================== HÀM HỖ TRỢ =====================

    // Danh sách nhóm cây trồng cho ô chọn ở trang Hướng dẫn bón
    private async Task NapDanhSachNhomCayAsync()
    {
        ViewBag.DsNhomCay = await _db.Nhomcaytrongs.AsNoTracking().OrderBy(n => n.Manhomcay).ToListAsync();
    }

    // Danh mục thành phần (kèm đơn vị, loại) và công dụng cho trang Thành phần & công dụng
    private async Task NapDanhMucThanhPhanCongDungAsync()
    {
        ViewBag.DsThanhPhan = await _db.Thanhphans.AsNoTracking().OrderBy(t => t.Mathanhphan).ToListAsync();
        ViewBag.DsCongDung = await _db.Congdungs.AsNoTracking().OrderBy(c => c.Macongdung).ToListAsync();
    }

    // Đọc số thập phân, chấp nhận cả dấu phẩy và dấu chấm (vd "0,5" hoặc "0.5")
    private static bool DocSoThapPhan(string chuoi, out decimal so)
    {
        return decimal.TryParse(chuoi.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out so);
    }

    // Ghép "Đạm (N) 20%" để hiển thị; chưa có hàm lượng thì chỉ hiện tên
    private static string HienThiThanhPhan(string ten, decimal? hamLuong, string? donVi)
    {
        if (hamLuong == null)
            return ten;
        return $"{ten} {hamLuong.Value.ToString("0.##", CultureInfo.GetCultureInfo("vi-VN"))}{(donVi == "%" ? "%" : " " + donVi)}";
    }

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
