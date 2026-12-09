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

    // Các bộ lọc đang chọn → hiện thành nhãn có nút × (bấm để bỏ riêng bộ lọc đó, giữ các bộ lọc khác)
    public List<NhanBoLoc> BoLocDangChon
    {
        get
        {
            var ds = new List<NhanBoLoc>();
            void Them(string ten, string? giaTri, string? nhan, string icon)
            {
                if (!string.IsNullOrEmpty(giaTri))
                    ds.Add(new NhanBoLoc(nhan ?? giaTri, icon, ThamSoKhiBo(ten)));
            }
            Them("tuKhoa", TuKhoa, $"\"{TuKhoa}\"", "fa-magnifying-glass");
            Them("nhom", Nhom, TenDaChon(DsNhom), "fa-layer-group");
            Them("thuongHieu", ThuongHieu, TenDaChon(DsThuongHieu), "fa-tag");
            Them("congDung", CongDung, TenDaChon(DsCongDung), "fa-hand-holding-droplet");
            Them("cayTrong", CayTrong, TenDaChon(DsCayTrong), "fa-seedling");
            return ds;
        }
    }

    // Có đang lọc/tìm gì không (để hiện nút "Xóa tất cả")
    public bool DangLoc => BoLocDangChon.Count > 0;

    private static string? TenDaChon(List<SelectListItem> ds) => ds.FirstOrDefault(x => x.Selected)?.Text;

    // Tham số URL của các bộ lọc còn lại sau khi bỏ bộ lọc "bo" (quay về trang 1)
    private Dictionary<string, string> ThamSoKhiBo(string bo) =>
        new Dictionary<string, string?>
        {
            ["tuKhoa"] = TuKhoa, ["nhom"] = Nhom, ["thuongHieu"] = ThuongHieu,
            ["congDung"] = CongDung, ["cayTrong"] = CayTrong
        }
        .Where(kv => kv.Key != bo && !string.IsNullOrEmpty(kv.Value))
        .ToDictionary(kv => kv.Key, kv => kv.Value!);
}

// Một nhãn bộ lọc đang chọn: chữ hiển thị, icon, tham số URL khi bỏ nhãn này
public record NhanBoLoc(string Nhan, string Icon, Dictionary<string, string> ThamSoKhiBo);
