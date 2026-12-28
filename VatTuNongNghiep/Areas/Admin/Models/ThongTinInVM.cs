using VatTuNongNghiep.Helpers;

namespace VatTuNongNghiep.Areas.Admin.Models;

// Nội dung đầu bản in của các trang báo cáo (partial _DauBaoCaoIn)
public record ThongTinInVM(string TieuDe, string KyBaoCao, string GhiChu)
{
    // "từ 01/10/2026 đến 31/12/2026"; kỳ chưa kết thúc → "… đến ngày lập báo cáo".
    // denNgay là ngày ĐẦU kỳ sau (không tính), vd quý 4/2026 → 01/01/2027
    public static string Ky(DateTime tuNgay, DateTime denNgay) =>
        $"từ {tuNgay.Ngay()} đến {(denNgay > DateTime.Now ? "ngày lập báo cáo" : denNgay.AddDays(-1).Ngay())}";
}
