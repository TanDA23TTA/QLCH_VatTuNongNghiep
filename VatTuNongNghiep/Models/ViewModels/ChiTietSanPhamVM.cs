using System.Globalization;
using VatTuNongNghiep.Helpers;

namespace VatTuNongNghiep.Models.ViewModels;

// Dữ liệu cho trang /SanPham/ChiTiet/{id} phía người dùng
public class ChiTietSanPhamVM
{
    public string Masp { get; set; } = "";
    public string TenSp { get; set; } = "";
    public string Manhom { get; set; } = "";
    public string TenNhom { get; set; } = "";
    public string Mathuonghieu { get; set; } = "";
    public string TenThuongHieu { get; set; } = "";
    public string? QuocGia { get; set; }
    public string DonViTinh { get; set; } = "";
    public int SoLuongTon { get; set; }
    public decimal GiaBan { get; set; }
    public string? HinhAnh { get; set; }
    public string? MoTa { get; set; }
    public string? HuongDanSuDung { get; set; }

    public List<DongThanhPhanHienThi> ThanhPhans { get; set; } = new();       // bảng CO_THANH_PHAN
    public List<CongDungHienThi> CongDungs { get; set; } = new();             // bảng CO_CONG_DUNG
    public List<DongHuongDanBonHienThi> HuongDanBons { get; set; } = new();   // bảng AP_DUNG_CHO
    public List<TheSanPhamVM> SanPhamCungNhom { get; set; } = new();

    // Thành phần đa lượng có hàm lượng (đạm, lân, kali) → hiện thành nhãn ngay dưới tên sản phẩm
    public IEnumerable<DongThanhPhanHienThi> ThanhPhanChinh =>
        ThanhPhans.Where(t => t.LoaiThanhPhan == LoaiThanhPhan.DaLuong && t.HamLuong != null);
}

public class DongThanhPhanHienThi
{
    public string MaThanhPhan { get; set; } = "";
    public string TenThanhPhan { get; set; } = "";
    public string LoaiThanhPhan { get; set; } = "";
    public decimal? HamLuong { get; set; }
    public string? DonVi { get; set; }

    // Ghép hàm lượng + đơn vị: 20.00 + "%" → "20%", 500 + "ppm" → "500 ppm"; chưa nhập → "—"
    public string HamLuongHienThi
    {
        get
        {
            if (HamLuong == null) return "—";
            var so = HamLuong.Value.So();   // kiểu Việt, bỏ số 0 thừa: 0.50 → "0,5"
            if (string.IsNullOrEmpty(DonVi)) return so;
            return DonVi == "%" ? so + "%" : so + " " + DonVi;
        }
    }

    // Độ rộng thanh hàm lượng (chỉ với đơn vị %), dạng số CSS "20.5" – null thì không vẽ thanh
    public string? DoRongThanh =>
        DonVi == "%" && HamLuong > 0
            ? Math.Min(HamLuong.Value, 100).ToString("0.##", CultureInfo.InvariantCulture)
            : null;
}

public class CongDungHienThi
{
    public string MaCongDung { get; set; } = "";
    public string TenCongDung { get; set; } = "";
    public string? MoTa { get; set; }
}

public class DongHuongDanBonHienThi
{
    public string MaNhomCay { get; set; } = "";
    public string TenNhomCay { get; set; } = "";
    public string ThoiGianBon { get; set; } = "";
    public decimal KhoiLuongBon { get; set; }
    public string? DonViKhoiLuong { get; set; }

    public string KhoiLuongHienThi => $"{KhoiLuongBon.So()} {DonViKhoiLuong}".Trim();
    public string Icon => DinhDang.IconNhomCay(TenNhomCay);
}
