namespace VatTuNongNghiep.Helpers;

// Giá trị cột TAIKHOAN.VAITRO – dùng hằng số để tránh gõ sai chính tả
public static class VaiTro
{
    public const string Admin = "Admin";
    public const string KhachHang = "KhachHang";
}

// Giá trị cột THANHPHAN.LOAITHANHPHAN (dùng cho ô chọn khi thêm/sửa thành phần)
public static class LoaiThanhPhan
{
    public const string DaLuong = "Đa lượng";   // đạm, lân, kali – hiện thành nhãn ở trang chủ/chi tiết
    public static readonly string[] DanhSach = { DaLuong, "Trung lượng", "Vi lượng", "Hữu cơ", "Vi sinh" };
}

// Gợi ý đơn vị hàm lượng (người dùng vẫn được gõ đơn vị khác)
public static class DonViHamLuong
{
    public static readonly string[] GoiY = { "%", "ppm", "mg/kg", "CFU/g" };
}

// Giá trị cột TAIKHOAN.TRANGTHAI
public static class TrangThaiTaiKhoan
{
    public const string HoatDong = "Hoạt động";
    public const string BiKhoa = "Bị khóa";
}

// Gợi ý đơn vị tính của sản phẩm phân bón (người dùng vẫn được gõ đơn vị khác)
public static class DonViTinh
{
    public static readonly string[] GoiY = { "Bao 50kg", "Bao 25kg", "Bao 10kg", "Gói 1kg", "Gói 500g", "Chai 1 lít", "Chai 500ml", "Kg" };
}

// Gợi ý đơn vị khối lượng bón trong hướng dẫn bón theo cây trồng (vẫn được gõ đơn vị khác)
public static class DonViKhoiLuongBon
{
    public static readonly string[] GoiY = { "kg/ha", "kg/1.000 m²", "kg/gốc", "g/gốc", "g/bình 16 lít", "ml/bình 16 lít", "g/chậu" };
}
