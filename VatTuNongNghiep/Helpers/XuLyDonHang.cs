using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using VatTuNongNghiep.Models;
using VatTuNongNghiep.Models.ViewModels;

namespace VatTuNongNghiep.Helpers;

// Xử lý đơn hàng dùng chung cho phía KHÁCH (Đơn hàng của tôi) và phía QUẢN TRỊ (Quản lý đơn hàng)
public static class XuLyDonHang
{
    // QUY ƯỚC DOANH THU (dùng chung Báo cáo + Tổng quan): chỉ tính đơn ĐÃ GIAO và ĐÃ THANH TOÁN
    // (tiền thực thu), xếp vào kỳ theo NGAYTHANHTOAN – ngày cửa hàng nhận được tiền.
    public static IQueryable<Donhang> CoDoanhThu(this IQueryable<Donhang> truyVan) =>
        truyVan.Where(d => d.Trangthaidon == TrangThaiDon.DaGiao
                           && d.Trangthaithanhtoan == TrangThaiThanhToan.DaThanhToan
                           && d.Ngaythanhtoan != null);

    // Chuyển đơn hàng sang DonHangVM: khách, sản phẩm, phiếu giao + hành trình – EF dịch thành 1 lần truy vấn.
    // Địa chỉ: đã có phiếu giao thì lấy địa chỉ ghi trên phiếu (khách có thể đổi địa chỉ sau đó).
    public static IQueryable<DonHangVM> ChonChiTiet(this IQueryable<Donhang> truyVan)
    {
        return truyVan.Select(d => new DonHangVM
        {
            Madh = d.Madh,
            NgayDat = d.Ngaydat,
            TongTien = d.Tongtien,
            GhiChu = d.Ghichu,
            PhuongThucThanhToan = d.Phuongthucthanhtoan,
            TrangThaiThanhToan = d.Trangthaithanhtoan,
            NgayThanhToan = d.Ngaythanhtoan,
            TrangThaiDon = d.Trangthaidon,
            Makh = d.Makh,
            HoTen = d.MakhNavigation.Hoten,
            SoDienThoai = d.MakhNavigation.Sodienthoai,
            DiaChi = d.Giaohangs.Select(g => g.Diachigiao).FirstOrDefault() ?? d.MakhNavigation.Diachi,
            Dongs = d.ChiTietDonHangs
                .OrderBy(c => c.Masp)
                .Select(c => new DongDonHangVM
                {
                    Masp = c.Masp,
                    TenSp = c.MaspNavigation.Tensp,
                    DonViTinh = c.MaspNavigation.Donvitinh,
                    SoLuong = c.Soluong,
                    DonGia = c.Dongia
                }).ToList(),
            GiaoHang = d.Giaohangs
                .Select(g => new GiaoHangVM
                {
                    Magiao = g.Magiao,
                    TrangThaiGiao = g.Trangthaigiao,
                    ChiPhi = g.Chiphi,
                    TenDvvc = g.MadvvcNavigation.Tendvvc,
                    SdtDvvc = g.MadvvcNavigation.Sdt,
                    MaVanDon = g.Mavandon,
                    NgayGui = g.Ngaygui,
                    NgayGiao = g.Ngaygiao,
                    HanhTrinhs = g.Hanhtrinhgiaohangs
                        .OrderByDescending(h => h.Thoigian).ThenByDescending(h => h.Maht)
                        .Select(h => new DiemHanhTrinhVM
                        {
                            ThoiGian = h.Thoigian,
                            ViTri = h.Vitri,
                            TrangThai = h.Trangthaihanhtrinh,
                            GhiChu = h.Ghichu
                        }).ToList()
                })
                .FirstOrDefault()
        });
    }

    // HỦY ĐƠN + HOÀN TỒN KHO trong 1 giao dịch. Trả về false nếu đơn không thỏa điều kiện được hủy.
    // Đổi trạng thái bằng câu UPDATE có điều kiện: nếu đúng lúc đó đơn vừa đổi trạng thái (vd: vừa được
    // xác nhận / vừa hủy ở tab khác) thì 0 dòng được sửa → không hủy, kho không bị cộng 2 lần.
    public static async Task<bool> HuyDonAsync(QlVatTuNongNghiepContext db, string? madh,
                                               Expression<Func<Donhang, bool>> dieuKienDuocHuy)
    {
        await using var giaoDich = await db.Database.BeginTransactionAsync();

        int soDon = await db.Donhangs
            .Where(d => d.Madh == madh)
            .Where(dieuKienDuocHuy)
            .ExecuteUpdateAsync(s => s.SetProperty(d => d.Trangthaidon, TrangThaiDon.DaHuy));
        if (soDon == 0)
        {
            await giaoDich.RollbackAsync();
            return false;
        }

        // Cộng lại tồn kho từng sản phẩm trong đơn
        var chiTiet = await db.ChiTietDonHangs
            .Where(c => c.Madh == madh)
            .Select(c => new { c.Masp, c.Soluong })
            .ToListAsync();
        foreach (var dong in chiTiet)
        {
            await db.Sanphams
                .Where(s => s.Masp == dong.Masp)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.Soluongton, x => x.Soluongton + dong.Soluong));
        }

        await giaoDich.CommitAsync();
        return true;
    }
}
