namespace VatTuNongNghiep.Areas.Admin.Models;

// Một dòng trong danh sách đơn hàng (trang quản trị)
public class DongDonHangAdminVM
{
    public string Madh { get; set; } = "";
    public DateTime NgayDat { get; set; }
    public string HoTen { get; set; } = "";
    public string SoDienThoai { get; set; } = "";
    public int SoSanPham { get; set; }
    public decimal TongTien { get; set; }
    public string PhuongThucThanhToan { get; set; } = "";
    public string TrangThaiThanhToan { get; set; } = "";
    public string TrangThaiDon { get; set; } = "";
}
