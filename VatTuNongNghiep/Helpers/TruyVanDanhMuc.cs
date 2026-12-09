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

    // Tất cả nhóm cây trồng + số sản phẩm có hướng dẫn bón (số dòng AP_DUNG_CHO), kể cả nhóm chưa có sản phẩm
    public static Task<List<NhomCayTrangChuVM>> LayNhomCayAsync(this QlVatTuNongNghiepContext db) =>
        db.Nhomcaytrongs
            .OrderBy(n => n.Manhomcay)
            .Select(n => new NhomCayTrangChuVM
            {
                MaNhomCay = n.Manhomcay,
                TenNhomCay = n.Tennhomcay,
                SoSanPham = n.ApDungChos.Count
            })
            .ToListAsync();
}
