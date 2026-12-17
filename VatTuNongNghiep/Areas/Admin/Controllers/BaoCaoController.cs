using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VatTuNongNghiep.Areas.Admin.Models;
using VatTuNongNghiep.Helpers;
using VatTuNongNghiep.Models;

namespace VatTuNongNghiep.Areas.Admin.Controllers;

// BÁO CÁO DOANH THU theo tháng / quý / năm, so với năm trước + sản phẩm bán chạy.
// Doanh thu chỉ tính đơn đã giao và đã thanh toán, theo ngày thanh toán (XuLyDonHang.CoDoanhThu).
// URL: /Admin/BaoCao?nam=2026
public class BaoCaoController : AdminBaseController
{
    private const int SoSanPhamBanChay = 5;

    private readonly QlVatTuNongNghiepContext _db;

    public BaoCaoController(QlVatTuNongNghiepContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(int? nam)
    {
        var donCoDoanhThu = _db.Donhangs.AsNoTracking().CoDoanhThu();

        // Các năm chọn được: năm có doanh thu + năm hiện tại; năm không hợp lệ → năm hiện tại
        var dsNam = await donCoDoanhThu.Select(d => d.Ngaythanhtoan!.Value.Year).Distinct().ToListAsync();
        dsNam.Add(DateTime.Now.Year);
        dsNam = dsNam.Distinct().OrderByDescending(n => n).ToList();
        int namXem = nam != null && dsNam.Contains(nam.Value) ? nam.Value : DateTime.Now.Year;

        // ----- Doanh thu + số đơn theo từng tháng của năm đang xem và năm trước (GROUP BY trong SQL) -----
        var tuNgay = new DateTime(namXem - 1, 1, 1);
        var denNgay = new DateTime(namXem + 1, 1, 1);
        var theoThang = await donCoDoanhThu
            .Where(d => d.Ngaythanhtoan >= tuNgay && d.Ngaythanhtoan < denNgay)
            .GroupBy(d => new { d.Ngaythanhtoan!.Value.Year, d.Ngaythanhtoan.Value.Month })
            .Select(g => new { g.Key.Year, g.Key.Month, SoDon = g.Count(), DoanhThu = g.Sum(d => d.Tongtien) })
            .ToListAsync();

        var vm = new BaoCaoVM { Nam = namXem, DsNam = dsNam };
        for (int thang = 1; thang <= 12; thang++)
        {
            var nay = theoThang.FirstOrDefault(x => x.Year == namXem && x.Month == thang);
            var truoc = theoThang.FirstOrDefault(x => x.Year == namXem - 1 && x.Month == thang);
            vm.Thangs.Add(new SoLieuKyVM
            {
                Nhan = $"Tháng {thang}",
                NhanNgan = $"T{thang}",
                SoDon = nay?.SoDon ?? 0,
                DoanhThu = nay?.DoanhThu ?? 0,
                SoDonNamTruoc = truoc?.SoDon ?? 0,
                DoanhThuNamTruoc = truoc?.DoanhThu ?? 0
            });
        }

        // Quý = cộng 3 tháng liền nhau
        for (int quy = 1; quy <= 4; quy++)
        {
            var baThang = vm.Thangs.Skip((quy - 1) * 3).Take(3).ToList();
            vm.Quys.Add(new SoLieuKyVM
            {
                Nhan = $"Quý {quy}",
                NhanNgan = $"Q{quy}",
                SoDon = baThang.Sum(t => t.SoDon),
                DoanhThu = baThang.Sum(t => t.DoanhThu),
                SoDonNamTruoc = baThang.Sum(t => t.SoDonNamTruoc),
                DoanhThuNamTruoc = baThang.Sum(t => t.DoanhThuNamTruoc)
            });
        }
        vm.TinhTruc();

        // ----- Sản phẩm bán chạy trong năm: cộng các dòng chi tiết của đơn có doanh thu -----
        var dauNam = new DateTime(namXem, 1, 1);
        var maDonTrongNam = donCoDoanhThu
            .Where(d => d.Ngaythanhtoan >= dauNam && d.Ngaythanhtoan < denNgay)
            .Select(d => d.Madh);
        vm.BanChay = await _db.ChiTietDonHangs
            .Where(c => maDonTrongNam.Contains(c.Madh))
            .GroupBy(c => new { c.Masp, c.MaspNavigation.Tensp, c.MaspNavigation.Donvitinh, c.MaspNavigation.Hinhanh })
            .Select(g => new SanPhamBanChayVM
            {
                Masp = g.Key.Masp,
                TenSp = g.Key.Tensp,
                DonViTinh = g.Key.Donvitinh,
                HinhAnh = g.Key.Hinhanh,
                SoLuong = g.Sum(c => c.Soluong),
                DoanhThu = g.Sum(c => c.Soluong * c.Dongia)
            })
            .OrderByDescending(x => x.DoanhThu)
            .Take(SoSanPhamBanChay)
            .ToListAsync();

        return View(vm);
    }
}
