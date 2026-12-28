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
    public static readonly string[] DanhSach = { HoatDong, BiKhoa };
}

// Độ dài mật khẩu – dùng chung cho Đăng ký và Admin đặt lại mật khẩu khách hàng
public static class DoDaiMatKhau
{
    public const int ToiThieu = 6;
    public const int ToiDa = 100;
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

// ===== Tiến độ 4: giá trị các cột trạng thái (dùng hằng số để mọi nơi ghi giống nhau) =====

// Cột DONHANG.TRANGTHAIDON – luồng: Chờ xác nhận → Đã xác nhận → Đang giao → Đã giao (hoặc Đã hủy)
public static class TrangThaiDon
{
    public const string ChoXacNhan = "Chờ xác nhận";
    public const string DaXacNhan = "Đã xác nhận";
    public const string DangGiao = "Đang giao";
    public const string DaGiao = "Đã giao";
    public const string DaHuy = "Đã hủy";
    public static readonly string[] DanhSach = { ChoXacNhan, DaXacNhan, DangGiao, DaGiao, DaHuy };
}

// Cột DONHANG.PHUONGTHUCTHANHTOAN (thanh toán mô phỏng, không có cổng thanh toán thật)
public static class PhuongThucThanhToan
{
    public const string TienMat = "Tiền mặt khi nhận hàng";
    public const string ChuyenKhoan = "Chuyển khoản";
    public static readonly string[] DanhSach = { TienMat, ChuyenKhoan };
}

// Cột DONHANG.TRANGTHAITHANHTOAN
public static class TrangThaiThanhToan
{
    public const string ChuaThanhToan = "Chưa thanh toán";
    public const string DaThanhToan = "Đã thanh toán";
}

// Cột GIAOHANG.TRANGTHAIGIAO
public static class TrangThaiGiao
{
    public const string DangGiao = "Đang giao";
    public const string DaGiao = "Đã giao";
    public const string GiaoThatBai = "Giao thất bại";
}

// Cột HANHTRINHGIAOHANG.TRANGTHAIHANHTRINH – mỗi điểm trên đường đi của kiện hàng
public static class TrangThaiHanhTrinh
{
    public const string DaLayHang = "Đã lấy hàng";
    public const string DenTrungChuyen = "Đến trạm trung chuyển";
    public const string RoiTrungChuyen = "Rời trạm trung chuyển";
    public const string DangGiaoHang = "Đang giao hàng";
    public const string GiaoThanhCong = "Giao thành công";
    public const string GiaoThatBai = "Giao thất bại";
    public static readonly string[] DanhSach = { DaLayHang, DenTrungChuyen, RoiTrungChuyen, DangGiaoHang, GiaoThanhCong, GiaoThatBai };
}

// Tài khoản nhận chuyển khoản của cửa hàng – MÔ PHỎNG (không kết nối ngân hàng thật).
// Khách chuyển khoản với nội dung là mã đơn, quản trị kiểm tra rồi ghi nhận "Đã thanh toán" thủ công.
public static class ThongTinChuyenKhoan
{
    public const string NganHang = "Agribank – Chi nhánh Trà Vinh";
    public const string SoTaiKhoan = "7400 2050 12345";
    public const string ChuTaiKhoan = "CUA HANG VAT TU NONG NGHIEP";
}

// Thông tin liên hệ cửa hàng – hiện ở chân trang và trang Đăng nhập (khách quên mật khẩu thì gọi cửa hàng
// để quản trị đặt lại). Địa chỉ dùng địa chỉ Trường Đại học Trà Vinh.
public static class ThongTinCuaHang
{
    public const string DiaChi = "Số 126 Nguyễn Thiện Thành, phường Hòa Thuận, tỉnh Vĩnh Long";
    public const string SoDienThoai = "0345 771 031";
    public const string Email = "tan167205@gmail.com";
    public const string GioMoCua = "7:00 – 17:00, Thứ Hai – Thứ Bảy";
}
