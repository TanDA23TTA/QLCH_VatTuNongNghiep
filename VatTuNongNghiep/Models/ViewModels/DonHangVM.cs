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

// Một điểm trên hành trình giao hàng (bảng HANHTRINHGIAOHANG)
public class DiemHanhTrinhVM
{
    public DateTime ThoiGian { get; set; }
    public string ViTri { get; set; } = "";
    public string TrangThai { get; set; } = "";
    public string? GhiChu { get; set; }
}

// Phiếu giao hàng của đơn (bảng GIAOHANG – mỗi đơn tối đa 1 phiếu)
public class GiaoHangVM
{
    public string Magiao { get; set; } = "";
    public string? TrangThaiGiao { get; set; }   // Đang giao / Đã giao / Giao thất bại
    public decimal ChiPhi { get; set; }          // phí vận chuyển – chỉ hiện ở trang quản trị
    public string TenDvvc { get; set; } = "";
    public string? SdtDvvc { get; set; }
    public string MaVanDon { get; set; } = "";
    public DateTime NgayGui { get; set; }
    public DateTime? NgayGiao { get; set; }

    // Mới nhất ở trên
    public List<DiemHanhTrinhVM> HanhTrinhs { get; set; } = new();
}

// Chi tiết một đơn hàng (trang chi tiết đơn của khách và của quản trị)
public class DonHangVM
{
    public string Madh { get; set; } = "";
    public DateTime NgayDat { get; set; }
    public decimal TongTien { get; set; }
    public string? GhiChu { get; set; }
    public string PhuongThucThanhToan { get; set; } = "";
    public string TrangThaiThanhToan { get; set; } = "";
    public DateTime? NgayThanhToan { get; set; }
    public string TrangThaiDon { get; set; } = "";

    // Khách hàng / người nhận (KHACHHANG); khi đã có phiếu giao thì địa chỉ lấy theo phiếu giao
    public string Makh { get; set; } = "";
    public string HoTen { get; set; } = "";
    public string SoDienThoai { get; set; } = "";
    public string? DiaChi { get; set; }

    public List<DongDonHangVM> Dongs { get; set; } = new();
    public GiaoHangVM? GiaoHang { get; set; }

    // Khách chỉ tự hủy được khi cửa hàng chưa xác nhận và chưa ghi nhận tiền
    public bool CoTheHuy => TrangThaiDon == Helpers.TrangThaiDon.ChoXacNhan
                            && TrangThaiThanhToan == Helpers.TrangThaiThanhToan.ChuaThanhToan;

    // Hiện số tài khoản cửa hàng khi khách chọn chuyển khoản mà chưa trả tiền
    public bool CanChuyenKhoan => PhuongThucThanhToan == Helpers.PhuongThucThanhToan.ChuyenKhoan
                                  && TrangThaiThanhToan == Helpers.TrangThaiThanhToan.ChuaThanhToan
                                  && TrangThaiDon != Helpers.TrangThaiDon.DaHuy;
}
