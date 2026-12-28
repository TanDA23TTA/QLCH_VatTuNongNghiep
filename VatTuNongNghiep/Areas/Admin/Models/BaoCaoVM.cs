using System.Globalization;

namespace VatTuNongNghiep.Areas.Admin.Models;

// Số liệu trang BÁO CÁO DOANH THU của 1 năm (so với năm trước)
public class BaoCaoVM
{
    public int Nam { get; set; }
    public List<int> DsNam { get; set; } = new();          // các năm chọn được, mới nhất trước

    public List<SoLieuKyVM> Thangs { get; set; } = new();  // 12 tháng
    public List<SoLieuKyVM> Quys { get; set; } = new();    // 4 quý
    public List<SanPhamBanChayVM> BanChay { get; set; } = new();

    // ----- Tổng cả năm -----
    public int SoDon => Thangs.Sum(t => t.SoDon);
    public int SoDonNamTruoc => Thangs.Sum(t => t.SoDonNamTruoc);
    public decimal DoanhThu => Thangs.Sum(t => t.DoanhThu);
    public decimal DoanhThuNamTruoc => Thangs.Sum(t => t.DoanhThuNamTruoc);
    public decimal GiaTriDonTB => SoDon == 0 ? 0 : Math.Round(DoanhThu / SoDon);
    public decimal GiaTriDonTBNamTruoc => SoDonNamTruoc == 0 ? 0 : Math.Round(DoanhThuNamTruoc / SoDonNamTruoc);

    public bool CoSoLieu => DoanhThu > 0 || DoanhThuNamTruoc > 0;

    // ----- Trục tung biểu đồ: chia 0 → TrucMax thành các bước tròn (vd 0, 5 tr, 10 tr, 15 tr) -----
    public decimal BuocChia { get; private set; } = 1;
    public decimal TrucMax { get; private set; } = 1;

    public IEnumerable<decimal> VachChia()
    {
        for (decimal v = 0; v <= TrucMax; v += BuocChia)
            yield return v;
    }

    // Chọn bước tròn 1 / 2 / 2,5 / 5 × 10^n sao cho trục có khoảng 4 khoảng chia
    public void TinhTruc()
    {
        decimal lonNhat = Thangs.Max(t => Math.Max(t.DoanhThu, t.DoanhThuNamTruoc));
        if (lonNhat <= 0) return;

        double tho = (double)lonNhat / 4;
        double coSo = Math.Pow(10, Math.Floor(Math.Log10(tho)));
        double heSo = tho / coSo;
        double buoc = (heSo <= 1 ? 1 : heSo <= 2 ? 2 : heSo <= 2.5 ? 2.5 : heSo <= 5 ? 5 : 10) * coSo;

        BuocChia = (decimal)buoc;
        TrucMax = BuocChia * Math.Ceiling(lonNhat / BuocChia);
    }

    // Chiều cao cột theo % trục, dạng số CSS "37.5" (dấu chấm, không phụ thuộc ngôn ngữ máy chủ)
    public string PhanTramCao(decimal giaTri) =>
        (giaTri / TrucMax * 100).ToString("0.##", CultureInfo.InvariantCulture);

    // Độ dài thanh "bán chạy" theo % sản phẩm đứng đầu (danh sách đã xếp giảm dần)
    public string PhanTramBanChay(SanPhamBanChayVM sp) =>
        BanChay[0].DoanhThu == 0 ? "0"
            : (sp.DoanhThu / BanChay[0].DoanhThu * 100).ToString("0.##", CultureInfo.InvariantCulture);

    // % thay đổi so với năm trước; năm trước = 0 thì không so được (null)
    public static decimal? TyLeThayDoi(decimal nay, decimal truoc) =>
        truoc == 0 ? null : Math.Round((nay - truoc) / truoc * 100, 1);
}

// Số liệu 1 kỳ (tháng hoặc quý) của năm đang xem + cùng kỳ năm trước
public class SoLieuKyVM
{
    public string Nhan { get; set; } = "";          // "Tháng 3", "Quý 1"
    public string NhanNgan { get; set; } = "";      // "T3" – nhãn dưới cột biểu đồ
    public int SoDon { get; set; }
    public decimal DoanhThu { get; set; }
    public int SoDonNamTruoc { get; set; }
    public decimal DoanhThuNamTruoc { get; set; }

    public decimal? TyLeThayDoi => BaoCaoVM.TyLeThayDoi(DoanhThu, DoanhThuNamTruoc);
}

// 1 dòng kết quả của sp_DoanhThuTheoThang
public class DoanhThuThang
{
    public int Nam { get; set; }
    public int Thang { get; set; }
    public int SoDon { get; set; }
    public decimal DoanhThu { get; set; }
}

// 1 dòng "Sản phẩm bán chạy" – kết quả của sp_SanPhamBanChay (xếp theo doanh thu vì mỗi sản phẩm một đơn vị tính khác nhau)
public class SanPhamBanChayVM
{
    public string Masp { get; set; } = "";
    public string TenSp { get; set; } = "";
    public string DonViTinh { get; set; } = "";
    public string? HinhAnh { get; set; }
    public int SoLuong { get; set; }
    public decimal DoanhThu { get; set; }
}
