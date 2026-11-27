namespace VatTuNongNghiep.Areas.Admin.Models;

// Dữ liệu trang "Thành phần & công dụng" của 1 sản phẩm
// (ghi vào 2 bảng trung gian CO_THANH_PHAN và CO_CONG_DUNG)
public class SanPhamThanhPhanVM
{
    // ----- Thông tin sản phẩm (chỉ hiển thị) -----
    public string? Masp { get; set; }
    public string? TenSp { get; set; }
    public string? HinhAnh { get; set; }
    public string? TenNhom { get; set; }

    // ----- Dữ liệu nhập -----
    // Các dòng thành phần: mỗi dòng = 1 thành phần + hàm lượng
    public List<DongThanhPhanVM> ThanhPhans { get; set; } = new();

    // Mã các công dụng được tích chọn
    public List<string> CongDungDaChon { get; set; } = new();
}

// 1 dòng trong bảng thành phần
public class DongThanhPhanVM
{
    public string? Mathanhphan { get; set; }

    // Để kiểu chuỗi rồi tự đổi sang số, chấp nhận cả "0,5" và "0.5"
    // (nếu để decimal, ASP.NET đọc theo ngôn ngữ Windows nên "0.5" có thể bị hiểu thành 5)
    public string? HamLuong { get; set; }
}
