using VatTuNongNghiep.Helpers;

namespace VatTuNongNghiep.Areas.Admin.Models;

// Một dòng trong danh sách khách hàng (trang quản trị)
public class DongKhachHangVM
{
    public string Makh { get; set; } = "";
    public string HoTen { get; set; } = "";
    public string SoDienThoai { get; set; } = "";
    public string TenDangNhap { get; set; } = "";
    public string? Email { get; set; }
    public DateTime? NgayDk { get; set; }
    public int SoDon { get; set; }
    public decimal DaMua { get; set; }          // tổng tiền các đơn đã giao + đã thanh toán
    public string? TrangThai { get; set; }      // TAIKHOAN.TRANGTHAI (NULL coi như đang hoạt động)

    public bool BiKhoa => TrangThai == TrangThaiTaiKhoan.BiKhoa;
}

// Trang chi tiết một khách hàng: thông tin liên hệ, tài khoản, thống kê mua hàng, các đơn đã đặt
public class ChiTietKhachHangVM
{
    public string Makh { get; set; } = "";
    public string HoTen { get; set; } = "";
    public string SoDienThoai { get; set; } = "";
    public string? DiaChi { get; set; }
    public DateTime? NgayDk { get; set; }
    public string Matk { get; set; } = "";
    public string TenDangNhap { get; set; } = "";
    public string? Email { get; set; }
    public string? TrangThai { get; set; }

    public decimal DaMua { get; set; }          // tổng tiền các đơn đã giao + đã thanh toán
    public List<DongDonHangAdminVM> Dons { get; set; } = new();   // mới nhất trước

    public bool BiKhoa => TrangThai == TrangThaiTaiKhoan.BiKhoa;
    public int SoDonDaGiao => Dons.Count(d => d.TrangThaiDon == TrangThaiDon.DaGiao);
    public int SoDonDaHuy => Dons.Count(d => d.TrangThaiDon == TrangThaiDon.DaHuy);
    // Đơn chưa kết thúc (chưa giao xong, chưa hủy) – cảnh báo khi khóa tài khoản
    public int SoDonDangXuLy => Dons.Count - SoDonDaGiao - SoDonDaHuy;
}
