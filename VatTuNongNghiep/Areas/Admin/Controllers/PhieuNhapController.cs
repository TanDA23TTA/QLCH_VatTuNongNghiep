using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VatTuNongNghiep.Areas.Admin.Models;
using VatTuNongNghiep.Helpers;
using VatTuNongNghiep.Models;

namespace VatTuNongNghiep.Areas.Admin.Controllers;

// PHIẾU NHẬP KHO: danh sách + tìm kiếm, lập phiếu (nhiều sản phẩm, cộng tồn kho), xem chi tiết.
// Phiếu nhập là chứng từ nên KHÔNG sửa/xóa (giữ đúng lịch sử kho). URL: /Admin/PhieuNhap
public class PhieuNhapController : AdminBaseController
{
    private const string TienToMa = "PN";      // mã dạng PN001, PN002...
    private const int SoDongMoiTrang = 10;
    private const int SoLuongToiDa = 100_000;
    private const long DonGiaToiDa = 1_000_000_000;

    private readonly QlVatTuNongNghiepContext _db;

    public PhieuNhapController(QlVatTuNongNghiepContext db)
    {
        _db = db;
    }

    // ===================== DANH SÁCH + TÌM KIẾM =====================
    // GET /Admin/PhieuNhap?tuKhoa=PN001&ncc=CC001&trang=1
    public async Task<IActionResult> Index(string? tuKhoa, string? ncc, int trang = 1)
    {
        var truyVan = _db.Phieunhaps.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            tuKhoa = tuKhoa.Trim();
            // Tìm theo mã phiếu hoặc tên nhà cung cấp (không dấu)
            truyVan = truyVan.Where(p =>
                p.Maphieu.Contains(tuKhoa)
                || EF.Functions.Collate(p.ManccNavigation.Tenncc, "Latin1_General_100_CI_AI").Contains(tuKhoa));
        }
        if (!string.IsNullOrEmpty(ncc))
            truyVan = truyVan.Where(p => p.Mancc == ncc);

        var phanTrang = PhanTrangVM.Tao(await truyVan.CountAsync(), trang, SoDongMoiTrang, tuKhoa);
        phanTrang.ThamSoLoc["ncc"] = ncc;              // giữ bộ lọc khi chuyển trang

        var ds = await truyVan
            .OrderByDescending(p => p.Ngaynhap).ThenByDescending(p => p.Maphieu)
            .Skip(phanTrang.ViTriBatDau)
            .Take(SoDongMoiTrang)
            .Select(p => new DongDanhSachPhieuNhapVM
            {
                Maphieu = p.Maphieu,
                NgayNhap = p.Ngaynhap,
                TenNcc = p.ManccNavigation.Tenncc,
                NguoiLap = p.MatkNavigation.Tendangnhap,
                SoSanPham = p.ChiTietPhieuNhaps.Count(),
                TongTien = p.Tongtiennhap
            })
            .ToListAsync();

        ViewBag.PhanTrang = phanTrang;
        await NapDanhSachNccAsync(ncc);
        return View(ds);
    }

    // ===================== LẬP PHIẾU NHẬP =====================
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await NapDanhSachChonAsync();
        return View(new PhieuNhapVM { NgayNhap = ThoiGianNhap.BayGio() });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PhieuNhapVM vm)
    {
        vm.GhiChu = string.IsNullOrWhiteSpace(vm.GhiChu) ? null : vm.GhiChu.Trim();

        if (vm.Mancc != null && !await _db.Nhacungcaps.AnyAsync(n => n.Mancc == vm.Mancc))
            ModelState.AddModelError(nameof(vm.Mancc), "Nhà cung cấp không hợp lệ.");
        if (vm.NgayNhap != null && ThoiGianNhap.OTuongLai(vm.NgayNhap.Value))
            ModelState.AddModelError(nameof(vm.NgayNhap), "Ngày nhập không được ở tương lai.");

        var dongs = await KiemTraCacDongAsync(vm);

        if (!ModelState.IsValid)
        {
            await NapDanhSachChonAsync();
            return View(vm);
        }

        decimal tongTien = dongs.Sum(d => d.Value.SoLuong * d.Value.DonGia);
        string maPhieu;

        await using var giaoDich = await _db.Database.BeginTransactionAsync();
        try
        {
            maPhieu = MaTuSinh.TaoMaMoi(await _db.Phieunhaps.Select(p => p.Maphieu).ToListAsync(), TienToMa);
            var phieu = new Phieunhap
            {
                Maphieu = maPhieu,
                Mancc = vm.Mancc!,
                Matk = User.FindFirstValue(ClaimTypes.NameIdentifier)!,    // admin đang đăng nhập lập phiếu
                Ngaynhap = vm.NgayNhap!.Value,
                Tongtiennhap = tongTien,
                Ghichu = vm.GhiChu
            };
            foreach (var (masp, dong) in dongs)
                phieu.ChiTietPhieuNhaps.Add(new ChiTietPhieuNhap { Masp = masp, Soluongnhap = dong.SoLuong, Dongianhap = dong.DonGia });

            _db.Phieunhaps.Add(phieu);
            await _db.SaveChangesAsync();

            // Cộng tồn kho bằng UPDATE ... SET SOLUONGTON = SOLUONGTON + @sl ngay trong SQL
            // (không đọc rồi ghi lại → không mất số nếu đúng lúc đó có khách đặt hàng trừ kho)
            foreach (var (masp, dong) in dongs)
            {
                int soLuong = dong.SoLuong;
                await _db.Sanphams
                    .Where(s => s.Masp == masp)
                    .ExecuteUpdateAsync(s => s.SetProperty(x => x.Soluongton, x => x.Soluongton + soLuong));
            }

            await giaoDich.CommitAsync();
        }
        catch (DbUpdateException)
        {
            await giaoDich.RollbackAsync();
            _db.ChangeTracker.Clear();
            ModelState.AddModelError(string.Empty, "Không lưu được phiếu nhập (có thể sản phẩm vừa bị xóa hoặc mã phiếu vừa bị dùng). Vui lòng thử lại.");
            await NapDanhSachChonAsync();
            return View(vm);
        }

        TempData["ThongBao"] = $"Đã lập phiếu nhập {maPhieu} ({dongs.Count} sản phẩm, tổng {tongTien.Tien()}) và cộng số lượng vào tồn kho.";
        return RedirectToAction(nameof(ChiTiet), new { id = maPhieu });
    }

    // ===================== CHI TIẾT =====================
    // GET /Admin/PhieuNhap/ChiTiet/PN001
    public async Task<IActionResult> ChiTiet(string? id)
    {
        var vm = await _db.Phieunhaps.AsNoTracking()
            .Where(p => p.Maphieu == id)
            .Select(p => new ChiTietPhieuNhapVM
            {
                Maphieu = p.Maphieu,
                NgayNhap = p.Ngaynhap,
                GhiChu = p.Ghichu,
                TongTien = p.Tongtiennhap,
                NguoiLap = p.MatkNavigation.Tendangnhap,
                Mancc = p.Mancc,
                TenNcc = p.ManccNavigation.Tenncc,
                SdtNcc = p.ManccNavigation.Sodienthoai,
                DiaChiNcc = p.ManccNavigation.Diachi,
                Dongs = p.ChiTietPhieuNhaps
                    .OrderBy(c => c.Masp)
                    .Select(c => new DongChiTietPhieuNhapVM
                    {
                        Masp = c.Masp,
                        TenSp = c.MaspNavigation.Tensp,
                        DonViTinh = c.MaspNavigation.Donvitinh,
                        HinhAnh = c.MaspNavigation.Hinhanh,
                        SoLuong = c.Soluongnhap,
                        DonGia = c.Dongianhap
                    }).ToList()
            })
            .FirstOrDefaultAsync();

        if (vm == null)
        {
            TempData["Loi"] = $"Không tìm thấy phiếu nhập có mã “{id}”.";
            return RedirectToAction(nameof(Index));
        }
        return View(vm);
    }

    // ===================== HÀM HỖ TRỢ =====================

    // Kiểm tra từng dòng sản phẩm, gộp lỗi theo số dòng; trả về các dòng hợp lệ (mã SP → số lượng, đơn giá)
    private async Task<Dictionary<string, (int SoLuong, decimal DonGia)>> KiemTraCacDongAsync(PhieuNhapVM vm)
    {
        var maSpHopLe = (await _db.Sanphams.Select(s => s.Masp).ToListAsync()).ToHashSet();
        var ketQua = new Dictionary<string, (int SoLuong, decimal DonGia)>();
        int soDong = 0;
        bool coLoi = false;

        foreach (var dong in vm.Dongs)
        {
            soDong++;
            var masp = dong.Masp?.Trim();
            var chuoiSl = dong.SoLuong?.Trim();
            var chuoiGia = dong.DonGia?.Trim();

            // Dòng trống hoàn toàn thì bỏ qua
            if (string.IsNullOrEmpty(masp) && string.IsNullOrEmpty(chuoiSl) && string.IsNullOrEmpty(chuoiGia))
                continue;

            var loi = new List<string>();
            if (string.IsNullOrEmpty(masp))
                loi.Add("chưa chọn sản phẩm");
            else if (!maSpHopLe.Contains(masp))
                loi.Add("sản phẩm không hợp lệ");
            else if (ketQua.ContainsKey(masp))
                loi.Add("sản phẩm này đã có ở dòng trên (mỗi sản phẩm chỉ 1 dòng, hãy cộng gộp số lượng)");

            // Chỉ nhận số nguyên viết liền (ô nhập kiểu số luôn gửi dạng này, vd 250000)
            int soLuong = 0;
            if (string.IsNullOrEmpty(chuoiSl))
                loi.Add("chưa nhập số lượng");
            else if (!int.TryParse(chuoiSl, NumberStyles.None, CultureInfo.InvariantCulture, out soLuong))
                loi.Add($"số lượng “{chuoiSl}” phải là số nguyên");
            else if (soLuong < 1 || soLuong > SoLuongToiDa)
                loi.Add("số lượng từ 1 đến 100.000");

            long donGia = 0;
            if (string.IsNullOrEmpty(chuoiGia))
                loi.Add("chưa nhập đơn giá nhập");
            else if (!long.TryParse(chuoiGia, NumberStyles.None, CultureInfo.InvariantCulture, out donGia))
                loi.Add($"đơn giá “{chuoiGia}” phải là số đồng nguyên");
            else if (donGia > DonGiaToiDa)
                loi.Add("đơn giá tối đa 1 tỷ đồng");

            if (loi.Any())
            {
                ModelState.AddModelError(string.Empty, $"Dòng {soDong}: {string.Join("; ", loi)}.");
                coLoi = true;
                continue;
            }
            ketQua[masp!] = (soLuong, donGia);
        }

        if (!coLoi && ketQua.Count == 0)
            ModelState.AddModelError(string.Empty, "Phiếu nhập phải có ít nhất 1 sản phẩm.");
        return ketQua;
    }

    // Nạp ô chọn nhà cung cấp + danh sách sản phẩm cho form lập phiếu
    private async Task NapDanhSachChonAsync()
    {
        await NapDanhSachNccAsync(null);
        ViewBag.DsSanPham = await _db.Sanphams.AsNoTracking().OrderBy(s => s.Tensp).ToListAsync();
    }

    private async Task NapDanhSachNccAsync(string? nccChon)
    {
        var ds = await _db.Nhacungcaps.AsNoTracking()
            .OrderBy(n => n.Tenncc)
            .Select(n => new { n.Mancc, n.Tenncc })
            .ToListAsync();
        ViewBag.DsNcc = new SelectList(ds, "Mancc", "Tenncc", nccChon);
    }
}
