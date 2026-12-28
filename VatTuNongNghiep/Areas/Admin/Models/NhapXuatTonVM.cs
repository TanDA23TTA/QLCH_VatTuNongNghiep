namespace VatTuNongNghiep.Areas.Admin.Models;

// Báo cáo NHẬP – XUẤT – TỒN kho của 1 kỳ (cả năm hoặc 1 quý)
public class NhapXuatTonVM
{
    public int Nam { get; set; }
    public int? Quy { get; set; }                         // null = cả năm
    public List<int> DsNam { get; set; } = new();         // các năm chọn được, mới nhất trước
    public DateTime TuNgay { get; set; }                  // ngày đầu kỳ
    public DateTime DenNgay { get; set; }                 // ngày đầu kỳ SAU (không tính)
    public List<DongNhapXuatTonVM> Dongs { get; set; } = new();

    public string TenKy => Quy == null ? $"năm {Nam}" : $"quý {Quy}/{Nam}";
    public decimal TongTienNhap => Dongs.Sum(d => d.TienNhap);
    public int SoCoPhatSinh => Dongs.Count(d => d.Nhap > 0 || d.Xuat > 0);
    // Tồn âm chỉ xảy ra khi số tồn bị sửa tay ở trang Sửa sản phẩm (không qua phiếu nhập / đơn hàng)
    public int SoDongAm => Dongs.Count(d => d.TonDau < 0 || d.TonCuoi < 0);
}

// Một sản phẩm trong báo cáo – kết quả của sp_NhapXuatTon:
// Tồn cuối = Tồn đầu + Nhập − Xuất (số lượng theo đơn vị tính của sản phẩm)
public class DongNhapXuatTonVM
{
    public string Masp { get; set; } = "";
    public string TenSp { get; set; } = "";
    public string TenNhom { get; set; } = "";
    public string DonViTinh { get; set; } = "";
    public int TonDau { get; set; }
    public int Nhap { get; set; }
    public decimal TienNhap { get; set; }       // Σ số lượng × đơn giá nhập trong kỳ
    public int Xuat { get; set; }
    public int TonCuoi { get; set; }
}
