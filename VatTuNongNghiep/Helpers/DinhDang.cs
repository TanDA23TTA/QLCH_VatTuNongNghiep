using System.Globalization;

namespace VatTuNongNghiep.Helpers;

// Định dạng hiển thị dùng chung trên giao diện
public static class DinhDang
{
    private static readonly CultureInfo VietNam = CultureInfo.GetCultureInfo("vi-VN");

    // Tiền Việt: 1050000 → "1.050.000 đ" (dấu chấm ngăn cách hàng nghìn, không phụ thuộc ngôn ngữ của máy chủ)
    // Nối bằng khoảng trắng không ngắt dòng ( ) để chữ "đ" không bị rớt xuống dòng riêng
    public static string Tien(this decimal so) => so.ToString("#,0", VietNam) + " đ";

    // Số thập phân kiểu Việt, bỏ số 0 thừa: 0.50 → "0,5"; 20.00 → "20"
    public static string So(this decimal so) => so.ToString("0.##", VietNam);

    // Ngày đầy đủ kiểu Việt: "Thứ Tư, 09/12/2026"
    public static string NgayDayDu(this DateTime ngay) => ngay.ToString("dddd, dd/MM/yyyy", VietNam);

    // Icon Font Awesome theo tên nhóm cây trồng (chỉ để trang trí, không lưu DB)
    public static string IconNhomCay(string tenNhomCay)
    {
        var ten = tenNhomCay.ToLower();
        if (ten.Contains("lúa")) return "fa-wheat-awn";
        if (ten.Contains("ăn trái")) return "fa-apple-whole";
        if (ten.Contains("ngắn ngày")) return "fa-leaf";          // mía, đậu, bắp...
        if (ten.Contains("công nghiệp")) return "fa-mug-hot";     // cà phê, tiêu, điều...
        if (ten.Contains("rau")) return "fa-carrot";
        if (ten.Contains("dừa")) return "fa-tree";
        if (ten.Contains("hoa")) return "fa-spa";
        return "fa-seedling";
    }
}
