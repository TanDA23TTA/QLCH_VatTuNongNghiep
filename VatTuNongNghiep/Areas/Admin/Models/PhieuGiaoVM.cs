using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using VatTuNongNghiep.Models.ViewModels;

namespace VatTuNongNghiep.Areas.Admin.Models;

// Form TẠO PHIẾU GIAO (bảng GIAOHANG) cho 1 đơn đã xác nhận
public class PhieuGiaoVM
{
    // Thông tin đơn hiện bên cạnh form – controller tự nạp, không nhận từ form
    [BindNever, ValidateNever]
    public DonHangVM Don { get; set; } = null!;

    [Display(Name = "Đơn vị vận chuyển")]
    [Required(ErrorMessage = "Vui lòng chọn đơn vị vận chuyển.")]
    public string? Madvvc { get; set; }

    // Mã do đơn vị vận chuyển cấp (in trên phiếu gửi); cột MAVANDON varchar(30)
    [Display(Name = "Mã vận đơn")]
    [Required(ErrorMessage = "Vui lòng nhập mã vận đơn.")]
    [StringLength(30, ErrorMessage = "Mã vận đơn tối đa 30 ký tự.")]
    [RegularExpression(@"^[A-Za-z0-9\-]+$", ErrorMessage = "Mã vận đơn chỉ gồm chữ không dấu, số và dấu gạch ngang.")]
    public string MaVanDon { get; set; } = "";

    [Display(Name = "Phí vận chuyển (đồng)")]
    [Required(ErrorMessage = "Vui lòng nhập phí vận chuyển (nhập 0 nếu miễn phí).")]
    [Range(0, 10_000_000, ErrorMessage = "Phí vận chuyển từ 0 đến 10.000.000 đồng.")]
    public decimal? ChiPhi { get; set; }

    [Display(Name = "Ngày gửi hàng")]
    [Required(ErrorMessage = "Vui lòng nhập ngày gửi hàng.")]
    public DateTime? NgayGui { get; set; }

    [Display(Name = "Địa chỉ giao")]
    [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao hàng.")]
    [StringLength(150, ErrorMessage = "Địa chỉ giao tối đa 150 ký tự.")]
    public string DiaChiGiao { get; set; } = "";
}

// Form THÊM 1 ĐIỂM HÀNH TRÌNH (bảng HANHTRINHGIAOHANG) cho phiếu giao đang giao
public class DiemHanhTrinhMoiVM
{
    [BindNever, ValidateNever]
    public DonHangVM Don { get; set; } = null!;

    [Display(Name = "Trạng thái")]
    [Required(ErrorMessage = "Vui lòng chọn trạng thái.")]
    public string? TrangThai { get; set; }

    [Display(Name = "Vị trí")]
    [Required(ErrorMessage = "Vui lòng nhập vị trí (trạm trung chuyển, bưu cục...).")]
    [StringLength(100, ErrorMessage = "Vị trí tối đa 100 ký tự.")]
    public string ViTri { get; set; } = "";

    [Display(Name = "Thời gian")]
    [Required(ErrorMessage = "Vui lòng nhập thời gian.")]
    public DateTime? ThoiGian { get; set; }

    [Display(Name = "Ghi chú")]
    [StringLength(100, ErrorMessage = "Ghi chú tối đa 100 ký tự.")]
    public string? GhiChu { get; set; }
}
