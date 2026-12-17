namespace VatTuNongNghiep.Helpers;

// Hỗ trợ ô nhập ngày giờ (<input type="datetime-local">) – ô này chỉ tới PHÚT.
// Dùng ở phiếu giao hàng, hành trình giao hàng, phiếu nhập.
public static class ThoiGianNhap
{
    // Cho phép giờ nhập lệch giờ máy chủ vài phút khi kiểm tra "không được ở tương lai"
    private static readonly TimeSpan DoLechChoPhep = TimeSpan.FromMinutes(5);

    // Bỏ phần giây (vd so giờ đặt hàng 13:46:12 với giờ nhập 13:46)
    public static DateTime TronPhut(this DateTime t) => new(t.Year, t.Month, t.Day, t.Hour, t.Minute, 0);

    // Giá trị điền sẵn cho ô nhập
    public static DateTime BayGio() => DateTime.Now.TronPhut();

    public static bool OTuongLai(DateTime t) => t > DateTime.Now + DoLechChoPhep;
}
