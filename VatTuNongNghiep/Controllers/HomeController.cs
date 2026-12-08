using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VatTuNongNghiep.Models;
using VatTuNongNghiep.Models.ViewModels;

namespace VatTuNongNghiep.Controllers;

public class HomeController : Controller
{
    private readonly QlVatTuNongNghiepContext _db;

    // DbContext được ASP.NET Core tự truyền vào (Dependency Injection)
    public HomeController(QlVatTuNongNghiepContext db)
    {
        _db = db;
    }

    private const int SoBanner = 5;        // số sản phẩm tối đa trên banner
    private const int SoSanPhamTrangChu = 8;

    // Trang chủ: banner, nhóm phân, nhóm cây trồng, sản phẩm — chỉ đọc dữ liệu
    public async Task<IActionResult> Index()
    {
        var vm = new TrangChuVM();

        // 1. Banner: sản phẩm còn hàng và có ảnh
        vm.Banners = await _db.Sanphams
            .Where(s => s.Soluongton > 0 && s.Hinhanh != null && s.Hinhanh != "")
            .OrderBy(s => s.Masp)
            .Take(SoBanner)
            .Select(s => new BannerSanPhamVM
            {
                Masp = s.Masp,
                TenSp = s.Tensp,
                TenNhom = s.ManhomNavigation.Tennhom,
                TenThuongHieu = s.MathuonghieuNavigation.Tenthuonghieu,
                MoTa = s.Mota,
                GiaBan = s.Giaban,
                DonViTinh = s.Donvitinh,
                HinhAnh = s.Hinhanh!
            })
            .ToListAsync();

        // Thành phần đa lượng (đạm, lân, kali) của các SP trên banner — 1 truy vấn cho tất cả
        var dsMaBanner = vm.Banners.Select(b => b.Masp).ToList();
        var dsThanhPhan = await _db.CoThanhPhans
            .Where(c => dsMaBanner.Contains(c.Masp)
                        && c.MathanhphanNavigation.Loaithanhphan == "Đa lượng"
                        && c.Hamluong != null)
            .OrderBy(c => c.Mathanhphan)
            .Select(c => new
            {
                c.Masp,
                Ten = c.MathanhphanNavigation.Tenthanhphan,
                DonVi = c.MathanhphanNavigation.Donvihamluong,
                c.Hamluong
            })
            .ToListAsync();
        foreach (var b in vm.Banners)
        {
            b.ThanhPhanChinh = dsThanhPhan
                .Where(t => t.Masp == b.Masp)
                .Select(t => $"{t.Ten} {t.Hamluong!.Value:0.##}{(t.DonVi == "%" ? "%" : " " + t.DonVi)}".Trim())
                .ToList();
        }

        // 2. Nhóm phân
        vm.NhomPhans = await _db.Nhomsanphams
            .OrderBy(n => n.Manhom)
            .Select(n => new NhomPhanVM { MaNhom = n.Manhom, TenNhom = n.Tennhom })
            .ToListAsync();

        // 3. Nhóm cây trồng đã có sản phẩm (đếm số dòng AP_DUNG_CHO = số sản phẩm)
        vm.NhomCays = await _db.Nhomcaytrongs
            .Where(n => n.ApDungChos.Any())
            .OrderBy(n => n.Manhomcay)
            .Select(n => new NhomCayTrangChuVM
            {
                MaNhomCay = n.Manhomcay,
                TenNhomCay = n.Tennhomcay,
                SoSanPham = n.ApDungChos.Count
            })
            .ToListAsync();

        // 4. Sản phẩm: còn hàng xếp trước, rồi theo mã
        vm.SanPhams = await _db.Sanphams
            .OrderBy(s => s.Soluongton > 0 ? 0 : 1)
            .ThenBy(s => s.Masp)
            .Take(SoSanPhamTrangChu)
            .Select(s => new TheSanPhamVM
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

        return View(vm);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
