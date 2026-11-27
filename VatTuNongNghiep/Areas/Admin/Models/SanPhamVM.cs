using System.ComponentModel.DataAnnotations;

namespace VatTuNongNghiep.Areas.Admin.Models;

// Dữ liệu hiển thị/nhập cho Sản phẩm phân bón
public class SanPhamVM
{
    [Display(Name = "Mã sản phẩm")]
    public string? Masp { get; set; }               // do hệ thống tự sinh

    [Display(Name = "Tên sản phẩm")]
    [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm.")]
    [StringLength(100, ErrorMessage = "Tên sản phẩm tối đa 100 ký tự.")]
    public string TenSp { get; set; } = "";

    [Display(Name = "Nhóm sản phẩm")]
    [Required(ErrorMessage = "Vui lòng chọn nhóm sản phẩm.")]
    public string? Manhom { get; set; }

    [Display(Name = "Thương hiệu")]
    [Required(ErrorMessage = "Vui lòng chọn thương hiệu.")]
    public string? Mathuonghieu { get; set; }

    [Display(Name = "Đơn vị tính")]
    [Required(ErrorMessage = "Vui lòng nhập đơn vị tính.")]
    [StringLength(20, ErrorMessage = "Đơn vị tính tối đa 20 ký tự.")]
    public string DonViTinh { get; set; } = "";

    [Display(Name = "Số lượng tồn")]
    [Required(ErrorMessage = "Vui lòng nhập số lượng tồn.")]
    [Range(0, 1_000_000, ErrorMessage = "Số lượng tồn từ 0 đến 1.000.000.")]
    public int? SoLuongTon { get; set; }

    [Display(Name = "Giá bán (đồng)")]
    [Required(ErrorMessage = "Vui lòng nhập giá bán.")]
    [Range(0, 1_000_000_000, ErrorMessage = "Giá bán từ 0 đến 1 tỷ đồng.")]
    public decimal? GiaBan { get; set; }

    [Display(Name = "Hướng dẫn sử dụng")]
    [StringLength(500, ErrorMessage = "Hướng dẫn sử dụng tối đa 500 ký tự.")]
    public string? HuongDanSuDung { get; set; }

    [Display(Name = "Mô tả")]
    [StringLength(200, ErrorMessage = "Mô tả tối đa 200 ký tự.")]
    public string? MoTa { get; set; }

    // ----- Hình ảnh -----
    public string? HinhAnh { get; set; }            // tên file ảnh hiện tại (để hiển thị)

    [Display(Name = "Hình ảnh")]
    public IFormFile? FileAnh { get; set; }         // file ảnh mới chọn từ máy

    [Display(Name = "Xóa ảnh hiện tại")]
    public bool XoaAnh { get; set; }

    // ----- Chỉ để hiển thị -----
    public string? TenNhom { get; set; }
    public string? TenThuongHieu { get; set; }
    public int SoDonHang { get; set; }              // số đơn hàng có sản phẩm này
    public int SoPhieuNhap { get; set; }            // số phiếu nhập có sản phẩm này
    public int SoThanhPhan { get; set; }            // số dòng trong CO_THANH_PHAN
    public int SoCongDung { get; set; }             // số dòng trong CO_CONG_DUNG
    public List<string> DsThanhPhan { get; set; } = new();   // vd "Đạm (N) 20%"
    public List<string> DsCongDung { get; set; } = new();
    public int SoNhomCay { get; set; }              // số dòng trong AP_DUNG_CHO
    public List<string> DsNhomCay { get; set; } = new();     // tên các nhóm cây có hướng dẫn bón
}
