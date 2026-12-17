namespace VatTuNongNghiep.Models.ViewModels;

// Một dòng sản phẩm trong đơn (DONGIA là giá lúc đặt, không đổi theo giá bán sau này)
public class DongDonHangVM
{
    public string Masp { get; set; } = "";
    public string TenSp { get; set; } = "";
    public string DonViTinh { get; set; } = "";
    public int SoLuong { get; set; }
    public decimal DonGia { get; set; }

    public decimal ThanhTien => DonGia * SoLuong;
}

// Thông tin một đơn hàng để khách xem (trang đặt hàng thành công)
public class DonHangVM
{
    public string Madh { get; set; } = "";
    public DateTime NgayDat { get; set; }
    public decimal TongTien { get; set; }
    public string? GhiChu { get; set; }
    public string PhuongThucThanhToan { get; set; } = "";
    public string TrangThaiDon { get; set; } = "";

    // Người nhận (lấy từ KHACHHANG)
    public string HoTen { get; set; } = "";
    public string SoDienThoai { get; set; } = "";
    public string? DiaChi { get; set; }

    public List<DongDonHangVM> Dongs { get; set; } = new();
}
