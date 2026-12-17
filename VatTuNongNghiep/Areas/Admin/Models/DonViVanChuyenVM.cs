using System.ComponentModel.DataAnnotations;

namespace VatTuNongNghiep.Areas.Admin.Models;

// Dữ liệu hiển thị/nhập cho Đơn vị vận chuyển (GHN, Viettel Post...)
public class DonViVanChuyenVM
{
    [Display(Name = "Mã đơn vị")]
    public string? Madvvc { get; set; }          // do hệ thống tự sinh

    [Display(Name = "Tên đơn vị vận chuyển")]
    [Required(ErrorMessage = "Vui lòng nhập tên đơn vị vận chuyển.")]
    [StringLength(50, ErrorMessage = "Tên đơn vị tối đa 50 ký tự.")]
    public string TenDvvc { get; set; } = "";

    // Tổng đài thường dạng 1900xxxx (8–10 số) hoặc số di động 10 số; cột SDT varchar(12)
    [Display(Name = "Số điện thoại / tổng đài")]
    [RegularExpression(@"^\d{8,12}$", ErrorMessage = "Chỉ gồm 8–12 chữ số, không có khoảng trắng (vd: 19006092).")]
    public string? Sdt { get; set; }

    [Display(Name = "Số lần giao")]
    public int SoLanGiao { get; set; }           // số phiếu GIAOHANG dùng đơn vị này – chỉ để hiển thị
}
