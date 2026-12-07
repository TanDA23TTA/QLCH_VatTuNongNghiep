namespace VatTuNongNghiep.Models.ViewModels;

// Một dòng trong trang giỏ hàng (thông tin đọc lại từ DB theo mã)
public class DongGioHangVM
{
    public string Masp { get; set; } = "";
    public string TenSp { get; set; } = "";
    public string? HinhAnh { get; set; }
    public string DonViTinh { get; set; } = "";
    public decimal DonGia { get; set; }
    public int SoLuong { get; set; }
    public int SoLuongTon { get; set; }

    public decimal ThanhTien => DonGia * SoLuong;
}

// Toàn bộ trang giỏ hàng
public class GioHangVM
{
    public List<DongGioHangVM> Dongs { get; set; } = new();

    // Các điều chỉnh tự động khi mở giỏ (SP bị xóa, tồn kho giảm...) để báo cho khách
    public List<string> CanhBaos { get; set; } = new();

    public int TongSoLuong => Dongs.Sum(d => d.SoLuong);
    public decimal TongTien => Dongs.Sum(d => d.ThanhTien);
}
