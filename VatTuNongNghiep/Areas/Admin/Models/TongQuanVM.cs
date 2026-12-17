namespace VatTuNongNghiep.Areas.Admin.Models;

// Số liệu trang Tổng quan quản trị
public class TongQuanVM
{
    // Còn từ số này trở xuống thì xem là "sắp hết hàng"
    public const int NguongSapHet = 10;

    // Bán hàng
    public int SoDonChoXacNhan { get; set; }
    public decimal DoanhThuThangNay { get; set; }      // cùng quy ước với Báo cáo (đã giao + đã thanh toán)
    public int SoDonThangNay { get; set; }

    // Hàng hóa
    public int SoSanPham { get; set; }
    public int SoHetHang { get; set; }
    public decimal GiaTriTonKho { get; set; }          // tổng (giá bán × số lượng tồn)
    public int SoThieuThongTin { get; set; }           // SP chưa có thành phần/công dụng/hướng dẫn bón
    public int SoNhomCay { get; set; }
    public int SoNhomCayCoHuongDan { get; set; }

    public int SoNhom { get; set; }
    public int SoThuongHieu { get; set; }
    public int SoThanhPhan { get; set; }
    public int SoCongDung { get; set; }

    public List<SanPhamCanXemVM> SapHetHang { get; set; } = new();
    public List<SanPhamCanXemVM> ThieuThongTin { get; set; } = new();
}

// Một sản phẩm trong 2 danh sách "Sắp hết hàng" và "Cần bổ sung thông tin"
public class SanPhamCanXemVM
{
    public string Masp { get; set; } = "";
    public string TenSp { get; set; } = "";
    public string? HinhAnh { get; set; }
    public string DonViTinh { get; set; } = "";
    public int SoLuongTon { get; set; }
    public int SoThanhPhan { get; set; }
    public int SoCongDung { get; set; }
    public int SoNhomCay { get; set; }
}
