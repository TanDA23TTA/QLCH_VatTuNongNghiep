using Microsoft.AspNetCore.Mvc.Rendering;
using VatTuNongNghiep.Areas.Admin.Models;

namespace VatTuNongNghiep.Models.ViewModels;

// Một "thẻ" sản phẩm hiển thị trên lưới danh sách phía người dùng
public class TheSanPhamVM
{
    public string Masp { get; set; } = "";
    public string TenSp { get; set; } = "";
    public string TenNhom { get; set; } = "";
    public string TenThuongHieu { get; set; } = "";
    public string DonViTinh { get; set; } = "";
    public int SoLuongTon { get; set; }
    public decimal GiaBan { get; set; }
    public string? HinhAnh { get; set; }
}

// Dữ liệu cho trang /SanPham: danh sách thẻ + bộ lọc đang chọn + các ô chọn + phân trang
public class DanhSachSanPhamVM
{
    public List<TheSanPhamVM> SanPhams { get; set; } = new();

    // Bộ lọc đang chọn (giữ lại trên form)
    public string? TuKhoa { get; set; }
    public string? Nhom { get; set; }
    public string? ThuongHieu { get; set; }
    public string? CongDung { get; set; }
    public string? CayTrong { get; set; }

    // Danh sách cho các ô chọn (dropdown)
    public List<SelectListItem> DsNhom { get; set; } = new();
    public List<SelectListItem> DsThuongHieu { get; set; } = new();
    public List<SelectListItem> DsCongDung { get; set; } = new();
    public List<SelectListItem> DsCayTrong { get; set; } = new();

    // Dùng lại lớp phân trang của phần quản trị (giữ từ khóa + bộ lọc khi chuyển trang)
    public PhanTrangVM PhanTrang { get; set; } = new();

    // Có đang lọc/tìm gì không (để hiện nút "Xóa bộ lọc")
    public bool DangLoc =>
        !string.IsNullOrEmpty(TuKhoa) || !string.IsNullOrEmpty(Nhom) || !string.IsNullOrEmpty(ThuongHieu)
        || !string.IsNullOrEmpty(CongDung) || !string.IsNullOrEmpty(CayTrong);
}
