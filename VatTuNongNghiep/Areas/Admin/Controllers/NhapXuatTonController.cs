using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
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
// Phần tính toán nằm trong stored procedure T-SQL sp_NhapXuatTon (Database/BaoCao_StoredProcedure.sql).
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

        var vm = new NhapXuatTonVM { Nam = namXem, Quy = quyXem, DsNam = dsNam, TuNgay = tuNgay, DenNgay = denNgay };
        try
        {
            vm.Dongs = await _db.NhapXuatTonAsync(tuNgay, denNgay);
        }
        catch (SqlException ex) when (ThuTucBaoCao.ChuaCaiDat(ex))
        {
            TempData["Loi"] = ThuTucBaoCao.ThongBaoChuaCaiDat;
            return RedirectToAction("Index", "Home");
        }
        return View(vm);
    }
}
