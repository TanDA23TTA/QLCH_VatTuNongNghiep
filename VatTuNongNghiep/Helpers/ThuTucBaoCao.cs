using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using VatTuNongNghiep.Areas.Admin.Models;
using VatTuNongNghiep.Models;

namespace VatTuNongNghiep.Helpers;

// Gọi các stored procedure báo cáo (tạo bằng Database/BaoCao_StoredProcedure.sql).
// SqlQuery<T>: cột trả về đặt tên trùng thuộc tính của class → EF tự gán vào object.
// Giá trị {nam}, {tuNgay}... được EF truyền thành tham số SqlParameter, không ghép chuỗi → chống SQL injection.
public static class ThuTucBaoCao
{
    public const string ThongBaoChuaCaiDat =
        "Database chưa có stored procedure báo cáo. Hãy chạy file Database/BaoCao_StoredProcedure.sql trong SSMS rồi mở lại trang.";

    public static Task<List<DoanhThuThang>> DoanhThuTheoThangAsync(this QlVatTuNongNghiepContext db, int nam) =>
        db.Database.SqlQuery<DoanhThuThang>($"EXEC dbo.sp_DoanhThuTheoThang @Nam = {nam}").ToListAsync();

    public static Task<List<SanPhamBanChayVM>> SanPhamBanChayAsync(this QlVatTuNongNghiepContext db, int nam, int soLuong) =>
        db.Database.SqlQuery<SanPhamBanChayVM>($"EXEC dbo.sp_SanPhamBanChay @Nam = {nam}, @SoLuong = {soLuong}").ToListAsync();

    public static Task<List<DongNhapXuatTonVM>> NhapXuatTonAsync(this QlVatTuNongNghiepContext db, DateTime tuNgay, DateTime denNgay) =>
        db.Database.SqlQuery<DongNhapXuatTonVM>($"EXEC dbo.sp_NhapXuatTon @TuNgay = {tuNgay}, @DenNgay = {denNgay}").ToListAsync();

    // Lỗi 2812 của SQL Server = "Could not find stored procedure" (chưa chạy file tạo thủ tục)
    public static bool ChuaCaiDat(SqlException ex) => ex.Number == 2812;
}
