using System.ComponentModel.DataAnnotations;

namespace VatTuNongNghiep.Areas.Admin.Models;

// Dữ liệu hiển thị/nhập cho Nhà cung cấp (công ty/đại lý bán phân bón cho cửa hàng)
public class NhaCungCapVM
{
    [Display(Name = "Mã nhà cung cấp")]
    public string? Mancc { get; set; }           // do hệ thống tự sinh

    [Display(Name = "Tên nhà cung cấp")]
    [Required(ErrorMessage = "Vui lòng nhập tên nhà cung cấp.")]
    [StringLength(100, ErrorMessage = "Tên nhà cung cấp tối đa 100 ký tự.")]
    public string TenNcc { get; set; } = "";

    [Display(Name = "Địa chỉ")]
    [StringLength(150, ErrorMessage = "Địa chỉ tối đa 150 ký tự.")]
    public string? DiaChi { get; set; }

    // Số di động (10 số), số bàn có mã vùng (11 số) hoặc tổng đài 1800/1900; cột SODIENTHOAI varchar(12)
    [Display(Name = "Số điện thoại")]
    [RegularExpression(@"^\d{8,12}$", ErrorMessage = "Chỉ gồm 8–12 chữ số, không có khoảng trắng (vd: 02943855123).")]
    public string? SoDienThoai { get; set; }

    [Display(Name = "Số phiếu nhập")]
    public int SoPhieuNhap { get; set; }         // chỉ để hiển thị
}
