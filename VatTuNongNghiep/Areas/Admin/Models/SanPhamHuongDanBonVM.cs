namespace VatTuNongNghiep.Areas.Admin.Models;

// Dữ liệu trang "Hướng dẫn bón theo cây trồng" của 1 sản phẩm (ghi vào bảng AP_DUNG_CHO)
public class SanPhamHuongDanBonVM
{
    // ----- Thông tin sản phẩm (chỉ hiển thị) -----
    public string? Masp { get; set; }
    public string? TenSp { get; set; }
    public string? HinhAnh { get; set; }
    public string? TenNhom { get; set; }

    // ----- Dữ liệu nhập: mỗi dòng = 1 nhóm cây -----
    public List<DongHuongDanBonVM> HuongDans { get; set; } = new();
}

// 1 dòng hướng dẫn bón (khóa chính MASP + MANHOMCAY → mỗi nhóm cây chỉ 1 dòng)
public class DongHuongDanBonVM
{
    public string? Manhomcay { get; set; }
    public string? ThoiGianBon { get; set; }

    // Để kiểu chuỗi rồi tự đổi sang số, chấp nhận cả "0,5" và "0.5" (giống hàm lượng ở Bước 13)
    public string? KhoiLuongBon { get; set; }

    public string? DonViKhoiLuong { get; set; }
}
