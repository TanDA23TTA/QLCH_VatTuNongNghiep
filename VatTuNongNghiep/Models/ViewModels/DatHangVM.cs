using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace VatTuNongNghiep.Models.ViewModels;

// Trang ĐẶT HÀNG: phần khách nhập + phần chỉ để hiển thị (giỏ hàng, họ tên)
public class DatHangVM
{
    // ----- Khách nhập -----
    // DONHANG không có cột địa chỉ/SĐT → lưu vào KHACHHANG (dùng lại cho lần đặt sau)
    [Display(Name = "Số điện thoại")]
    [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
    [RegularExpression(@"^0\d{9,10}$", ErrorMessage = "Số điện thoại bắt đầu bằng 0, gồm 10–11 chữ số.")]
    public string SoDienThoai { get; set; } = "";

    [Display(Name = "Địa chỉ nhận hàng")]
    [Required(ErrorMessage = "Vui lòng nhập địa chỉ nhận hàng.")]
    [StringLength(150, ErrorMessage = "Địa chỉ tối đa 150 ký tự.")]
    public string DiaChi { get; set; } = "";

    [Display(Name = "Ghi chú cho cửa hàng")]
    [StringLength(100, ErrorMessage = "Ghi chú tối đa 100 ký tự.")]
    public string? GhiChu { get; set; }

    [Display(Name = "Phương thức thanh toán")]
    [Required(ErrorMessage = "Vui lòng chọn phương thức thanh toán.")]
    public string PhuongThucThanhToan { get; set; } = Helpers.PhuongThucThanhToan.TienMat;

    // Tổng tiền khách đã thấy trên trang. Lúc lưu so lại với tổng tính từ DB:
    // khác nhau (giá vừa đổi, tồn kho giảm) thì không đặt mà cho khách xem lại.
    public decimal TongTienDaXem { get; set; }

    // ----- Chỉ để hiển thị (không nhận từ form) -----
    [ValidateNever]
    public string HoTen { get; set; } = "";

    [ValidateNever]
    public GioHangVM GioHang { get; set; } = new();
}
