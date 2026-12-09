namespace VatTuNongNghiep.Models.ViewModels;

// Dữ liệu cho trang chủ phía người dùng (tất cả đọc từ database)
public class TrangChuVM
{
    // Sản phẩm nổi bật trượt ở đầu trang: tối đa 5 sản phẩm còn hàng và có ảnh
    public List<BannerSanPhamVM> Banners { get; set; } = new();

    // Ô "Nhóm phân bón" (bảng NHOMSANPHAM)
    public List<NhomPhanVM> NhomPhans { get; set; } = new();

    // "Bà con đang trồng cây gì?": chỉ các nhóm cây đã có sản phẩm (bảng AP_DUNG_CHO)
    public List<NhomCayTrangChuVM> NhomCays { get; set; } = new();

    // "Sản phẩm của cửa hàng": 8 thẻ, dùng lại partial _TheSanPham
    public List<TheSanPhamVM> SanPhams { get; set; } = new();
}

// Một sản phẩm nổi bật
public class BannerSanPhamVM
{
    public string Masp { get; set; } = "";
    public string TenSp { get; set; } = "";
    public string TenNhom { get; set; } = "";
    public string TenThuongHieu { get; set; } = "";
    public decimal GiaBan { get; set; }
    public string DonViTinh { get; set; } = "";
    public string HinhAnh { get; set; } = "";

    // Thành phần đa lượng (đạm/lân/kali), vd "Đạm (N) 20%"
    public List<string> ThanhPhanChinh { get; set; } = new();
}

// Nhóm phân bón (dùng cho trang chủ và menu danh mục)
public class NhomPhanVM
{
    public string MaNhom { get; set; } = "";
    public string TenNhom { get; set; } = "";
    public int SoSanPham { get; set; }

    // Ký hiệu ngắn theo kiểu ký hiệu hóa học (N, P, K, NPK...) để hiển thị trên ô nhóm – không lưu DB
    public string KyHieu
    {
        get
        {
            var ten = TenNhom.ToLower();
            if (ten.Contains("npk")) return "NPK";
            if (ten.Contains("trung vi lượng")) return "TVL";
            if (ten.Contains("vi sinh")) return "VS";
            if (ten.Contains("hữu cơ")) return "HC";
            if (ten.Contains("bón lá")) return "BL";
            if (ten.Contains("đạm")) return "N";
            if (ten.Contains("lân")) return "P";
            if (ten.Contains("kali")) return "K";
            // Nhóm khác: lấy chữ cái đầu của tên (bỏ chữ "Phân")
            var conLai = TenNhom.Replace("Phân", "", StringComparison.OrdinalIgnoreCase).Trim();
            return conLai.Length > 0 ? conLai[..1].ToUpper() : "?";
        }
    }
}

// Nhóm cây trồng (dùng cho trang chủ và menu danh mục)
public class NhomCayTrangChuVM
{
    public string MaNhomCay { get; set; } = "";
    public string TenNhomCay { get; set; } = "";
    public int SoSanPham { get; set; }

    // Chọn icon Font Awesome theo tên nhóm cây (chỉ để trang trí, không lưu DB)
    public string Icon
    {
        get
        {
            var ten = TenNhomCay.ToLower();
            if (ten.Contains("lúa")) return "fa-wheat-awn";
            if (ten.Contains("ăn trái")) return "fa-apple-whole";
            if (ten.Contains("công nghiệp")) return "fa-mug-hot";
            if (ten.Contains("rau")) return "fa-carrot";
            if (ten.Contains("dừa")) return "fa-tree";
            if (ten.Contains("hoa")) return "fa-spa";
            return "fa-seedling";
        }
    }
}

// Dữ liệu cho menu danh mục thả xuống trên thanh menu (ViewComponent MenuDanhMuc)
public class MenuDanhMucVM
{
    public List<NhomPhanVM> NhomPhans { get; set; } = new();
    public List<NhomCayTrangChuVM> NhomCays { get; set; } = new();
}
