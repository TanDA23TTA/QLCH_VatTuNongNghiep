using Microsoft.EntityFrameworkCore;
using VatTuNongNghiep.Models;
using VatTuNongNghiep.Models.ViewModels;

namespace VatTuNongNghiep.Helpers;

// Truy vấn danh mục dùng chung cho trang chủ (HomeController) và menu danh mục (MenuDanhMucViewComponent)
public static class TruyVanDanhMuc
{
    // Tất cả nhóm phân bón + số sản phẩm của mỗi nhóm
    public static Task<List<NhomPhanVM>> LayNhomPhanAsync(this QlVatTuNongNghiepContext db) =>
        db.Nhomsanphams
            .OrderBy(n => n.Manhom)
            .Select(n => new NhomPhanVM
            {
                MaNhom = n.Manhom,
                TenNhom = n.Tennhom,
                SoSanPham = n.Sanphams.Count
            })
            .ToListAsync();

    // Nhóm cây trồng đã có sản phẩm (số dòng AP_DUNG_CHO = số sản phẩm có hướng dẫn bón)
    public static Task<List<NhomCayTrangChuVM>> LayNhomCayCoSanPhamAsync(this QlVatTuNongNghiepContext db) =>
        db.Nhomcaytrongs
            .Where(n => n.ApDungChos.Any())
            .OrderBy(n => n.Manhomcay)
            .Select(n => new NhomCayTrangChuVM
            {
                MaNhomCay = n.Manhomcay,
                TenNhomCay = n.Tennhomcay,
                SoSanPham = n.ApDungChos.Count
            })
            .ToListAsync();
}
