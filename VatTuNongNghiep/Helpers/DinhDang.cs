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

    // Tiền viết gọn cho trục biểu đồ, nhãn cột: 12500000 → "12,5 tr"; 1200000000 → "1,2 tỷ"; 850000 → "850k"
    public static string TienGon(this decimal so) => so switch
    {
        >= 1_000_000_000 => (so / 1_000_000_000).ToString("0.#", VietNam) + " tỷ",
        >= 1_000_000 => (so / 1_000_000).ToString("0.#", VietNam) + " tr",
        >= 1_000 => (so / 1_000).ToString("0.#", VietNam) + "k",
        _ => so.ToString("0", VietNam)
    };

    // Phần trăm thay đổi có dấu: 12.46 → "+12,5%"; -3 → "-3%"
    public static string PhanTram(this decimal tyLe) => tyLe.ToString("+0.#;-0.#;0", VietNam) + "%";

    // Ngày đầy đủ kiểu Việt: "Thứ Tư, 09/12/2026"
    public static string NgayDayDu(this DateTime ngay) => ngay.ToString("dddd, dd/MM/yyyy", VietNam);

    // Ngày ngắn: "17/12/2026"
    public static string Ngay(this DateTime ngay) => ngay.ToString("dd/MM/yyyy", VietNam);

    // Ngày giờ ngắn: "17/12/2026 13:07"
    public static string NgayGio(this DateTime ngay) => ngay.ToString("dd/MM/yyyy HH:mm", VietNam);

    // Màu nhãn (badge) theo trạng thái đơn – dùng ở danh sách và chi tiết đơn
    public static string MauTrangThaiDon(string trangThai) => trangThai switch
    {
        TrangThaiDon.ChoXacNhan => "text-bg-warning",
        TrangThaiDon.DaXacNhan or TrangThaiDon.DangGiao => "text-bg-info",
        TrangThaiDon.DaGiao => "text-bg-success",
        _ => "text-bg-secondary"                       // Đã hủy
    };

    // Icon cho từng điểm trên hành trình giao hàng
    public static string IconHanhTrinh(string trangThai) => trangThai switch
    {
        TrangThaiHanhTrinh.DaLayHang => "fa-box",
        TrangThaiHanhTrinh.DenTrungChuyen => "fa-warehouse",
        TrangThaiHanhTrinh.RoiTrungChuyen => "fa-truck-arrow-right",
        TrangThaiHanhTrinh.DangGiaoHang => "fa-truck-fast",
        TrangThaiHanhTrinh.GiaoThanhCong => "fa-circle-check",
        TrangThaiHanhTrinh.GiaoThatBai => "fa-circle-xmark",
        _ => "fa-location-dot"
    };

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
