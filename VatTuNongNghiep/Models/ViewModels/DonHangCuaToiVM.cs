using VatTuNongNghiep.Areas.Admin.Models;

namespace VatTuNongNghiep.Models.ViewModels;

// Một đơn trong danh sách "Đơn hàng của tôi" (tóm tắt)
public class DongDonHangCuaToiVM
{
    public string Madh { get; set; } = "";
    public DateTime NgayDat { get; set; }
    public decimal TongTien { get; set; }
    public string PhuongThucThanhToan { get; set; } = "";
    public string TrangThaiThanhToan { get; set; } = "";
    public string TrangThaiDon { get; set; } = "";
    public string TenSpDau { get; set; } = "";     // tên SP đầu tiên để khách nhận ra đơn
    public int SoSanPham { get; set; }
}

// Trang "Đơn hàng của tôi": thẻ lọc theo trạng thái + danh sách đơn
public class DonHangCuaToiVM
{
    public string? TrangThai { get; set; }                       // null = tất cả
    public Dictionary<string, int> SoDonTheoTrangThai { get; set; } = new();
    public int TongSoDon { get; set; }
    public List<DongDonHangCuaToiVM> Dongs { get; set; } = new();
    public PhanTrangVM PhanTrang { get; set; } = new();
}
