using System.ComponentModel.DataAnnotations;

namespace VatTuNongNghiep.Areas.Admin.Models;

// Dữ liệu hiển thị/nhập cho Nhóm cây trồng
public class NhomCayTrongVM
{
    [Display(Name = "Mã nhóm cây")]
    public string? Manhomcay { get; set; }       // do hệ thống tự sinh

    [Display(Name = "Tên nhóm cây")]
    [Required(ErrorMessage = "Vui lòng nhập tên nhóm cây.")]
    [StringLength(50, ErrorMessage = "Tên nhóm cây tối đa 50 ký tự.")]
    public string TenNhomCay { get; set; } = "";

    [Display(Name = "Mô tả")]
    [StringLength(200, ErrorMessage = "Mô tả tối đa 200 ký tự.")]
    public string? MoTa { get; set; }

    [Display(Name = "Số sản phẩm áp dụng")]
    public int SoSanPham { get; set; }           // số dòng AP_DUNG_CHO, chỉ để hiển thị
}
