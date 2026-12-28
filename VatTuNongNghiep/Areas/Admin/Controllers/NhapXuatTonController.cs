using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VatTuNongNghiep.Areas.Admin.Models;
using VatTuNongNghiep.Helpers;
using VatTuNongNghiep.Models;

namespace VatTuNongNghiep.Areas.Admin.Controllers;

// BÁO CÁO NHẬP – XUẤT – TỒN kho theo quý / năm (số lượng theo đơn vị tính của từng sản phẩm).
//  - Nhập: chi tiết phiếu nhập, theo ngày nhập.
//  - Xuất: chi tiết đơn hàng KHÔNG bị hủy, theo ngày đặt (kho bị trừ ngay lúc khách đặt; đơn hủy đã trả lại kho).
//  - Tồn: không có bảng lưu tồn từng ngày nên TÍNH NGƯỢC từ tồn hiện tại (SANPHAM.SOLUONGTON):
//        Tồn cuối kỳ = Tồn hiện tại − Nhập sau kỳ + Xuất sau kỳ
//        Tồn đầu kỳ  = Tồn cuối kỳ − Nhập trong kỳ + Xuất trong kỳ
// URL: /Admin/NhapXuatTon?nam=2026&quy=4   (không có quy = cả năm)
public class NhapXuatTonController : AdminBaseController
{
    private readonly QlVatTuNongNghiepContext _db;

    public NhapXuatTonController(QlVatTuNongNghiepContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(int? nam, int? quy)
    {
        var chiTietNhap = _db.ChiTietPhieuNhaps.AsNoTracking();
        var chiTietXuat = _db.ChiTietDonHangs.AsNoTracking()
            .Where(c => c.MadhNavigation.Trangthaidon != TrangThaiDon.DaHuy);

        // Các năm chọn được: năm có phiếu nhập hoặc đơn hàng + năm hiện tại; năm/quý bậy → năm hiện tại, cả năm
        var dsNam = await chiTietNhap.Select(c => c.MaphieuNavigation.Ngaynhap.Year)
            .Union(chiTietXuat.Select(c => c.MadhNavigation.Ngaydat.Year))
            .ToListAsync();
        dsNam.Add(DateTime.Now.Year);
        dsNam = dsNam.Distinct().OrderByDescending(n => n).ToList();
        int namXem = nam != null && dsNam.Contains(nam.Value) ? nam.Value : DateTime.Now.Year;
        int? quyXem = quy is >= 1 and <= 4 ? quy : null;

        var tuNgay = new DateTime(namXem, quyXem == null ? 1 : (quyXem.Value - 1) * 3 + 1, 1);
        var denNgay = quyXem == null ? tuNgay.AddYears(1) : tuNgay.AddMonths(3);

        // Nhập trong kỳ / sau kỳ của từng sản phẩm (1 câu GROUP BY, CASE WHEN trong SQL)
        var nhap = await chiTietNhap
            .Where(c => c.MaphieuNavigation.Ngaynhap >= tuNgay)
            .GroupBy(c => c.Masp)
            .Select(g => new
            {
                Masp = g.Key,
                Trong = g.Sum(c => c.MaphieuNavigation.Ngaynhap < denNgay ? c.Soluongnhap : 0),
                TienTrong = g.Sum(c => c.MaphieuNavigation.Ngaynhap < denNgay ? c.Soluongnhap * c.Dongianhap : 0),
                Sau = g.Sum(c => c.MaphieuNavigation.Ngaynhap >= denNgay ? c.Soluongnhap : 0)
            })
            .ToDictionaryAsync(x => x.Masp);

        // Xuất trong kỳ / sau kỳ
        var xuat = await chiTietXuat
            .Where(c => c.MadhNavigation.Ngaydat >= tuNgay)
            .GroupBy(c => c.Masp)
            .Select(g => new
            {
                Masp = g.Key,
                Trong = g.Sum(c => c.MadhNavigation.Ngaydat < denNgay ? c.Soluong : 0),
                Sau = g.Sum(c => c.MadhNavigation.Ngaydat >= denNgay ? c.Soluong : 0)
            })
            .ToDictionaryAsync(x => x.Masp);

        var sanPhams = await _db.Sanphams.AsNoTracking()
            .OrderBy(s => s.Manhom).ThenBy(s => s.Masp)
            .Select(s => new { s.Masp, s.Tensp, s.ManhomNavigation.Tennhom, s.Donvitinh, s.Soluongton })
            .ToListAsync();

        var vm = new NhapXuatTonVM { Nam = namXem, Quy = quyXem, DsNam = dsNam, TuNgay = tuNgay, DenNgay = denNgay };
        foreach (var sp in sanPhams)
        {
            var n = nhap.GetValueOrDefault(sp.Masp);
            var x = xuat.GetValueOrDefault(sp.Masp);
            int nhapTrong = n?.Trong ?? 0, xuatTrong = x?.Trong ?? 0;
            int tonCuoi = sp.Soluongton - (n?.Sau ?? 0) + (x?.Sau ?? 0);
            vm.Dongs.Add(new DongNhapXuatTonVM
            {
                Masp = sp.Masp,
                TenSp = sp.Tensp,
                TenNhom = sp.Tennhom,
                DonViTinh = sp.Donvitinh,
                TonCuoi = tonCuoi,
                Nhap = nhapTrong,
                TienNhap = n?.TienTrong ?? 0,
                Xuat = xuatTrong,
                TonDau = tonCuoi - nhapTrong + xuatTrong
            });
        }
        return View(vm);
    }
}
