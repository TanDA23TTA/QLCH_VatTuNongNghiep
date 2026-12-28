using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using VatTuNongNghiep.Areas.Admin.Models;
using VatTuNongNghiep.Helpers;
using VatTuNongNghiep.Models;

namespace VatTuNongNghiep.Areas.Admin.Controllers;

// BÁO CÁO DOANH THU theo tháng / quý / năm, so với năm trước + sản phẩm bán chạy.
// Doanh thu chỉ tính đơn đã giao và đã thanh toán, theo ngày thanh toán.
// Số liệu tính bằng stored procedure T-SQL: sp_DoanhThuTheoThang, sp_SanPhamBanChay (Helpers/ThuTucBaoCao).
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
        // Các năm chọn được: năm có doanh thu + năm hiện tại; năm không hợp lệ → năm hiện tại
        var dsNam = await _db.Donhangs.CoDoanhThu().Select(d => d.Ngaythanhtoan!.Value.Year).Distinct().ToListAsync();
        dsNam.Add(DateTime.Now.Year);
        dsNam = dsNam.Distinct().OrderByDescending(n => n).ToList();
        int namXem = nam != null && dsNam.Contains(nam.Value) ? nam.Value : DateTime.Now.Year;

        // ----- Số liệu lấy từ stored procedure (Database/BaoCao_StoredProcedure.sql) -----
        List<DoanhThuThang> theoThang;      // doanh thu + số đơn từng tháng của năm đang xem và năm trước
        List<SanPhamBanChayVM> banChay;
        try
        {
            theoThang = await _db.DoanhThuTheoThangAsync(namXem);
            banChay = await _db.SanPhamBanChayAsync(namXem, SoSanPhamBanChay);
        }
        catch (SqlException ex) when (ThuTucBaoCao.ChuaCaiDat(ex))
        {
            TempData["Loi"] = ThuTucBaoCao.ThongBaoChuaCaiDat;
            return RedirectToAction("Index", "Home");
        }

        var vm = new BaoCaoVM { Nam = namXem, DsNam = dsNam, BanChay = banChay };
        for (int thang = 1; thang <= 12; thang++)
        {
            var nay = theoThang.FirstOrDefault(x => x.Nam == namXem && x.Thang == thang);
            var truoc = theoThang.FirstOrDefault(x => x.Nam == namXem - 1 && x.Thang == thang);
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

        return View(vm);
    }
}
