using System.ComponentModel.DataAnnotations;

namespace VatTuNongNghiep.Areas.Admin.Models;

// ===== Form LẬP PHIẾU NHẬP (PHIEUNHAP + nhiều dòng CHI_TIET_PHIEU_NHAP) =====
public class PhieuNhapVM
{
    [Display(Name = "Nhà cung cấp")]
    [Required(ErrorMessage = "Vui lòng chọn nhà cung cấp.")]
    public string? Mancc { get; set; }

    [Display(Name = "Ngày nhập")]
    [Required(ErrorMessage = "Vui lòng nhập ngày nhập.")]
    public DateTime? NgayNhap { get; set; }

    [Display(Name = "Ghi chú")]
    [StringLength(100, ErrorMessage = "Ghi chú tối đa 100 ký tự.")]
    public string? GhiChu { get; set; }

    // Mỗi dòng = 1 sản phẩm (khóa chính MAPHIEU + MASP → mỗi sản phẩm chỉ 1 dòng)
    public List<DongPhieuNhapVM> Dongs { get; set; } = new();
}

// 1 dòng nhập: số lượng + đơn giá để kiểu chuỗi rồi tự đọc, để báo lỗi rõ theo số dòng
public class DongPhieuNhapVM
{
    public string? Masp { get; set; }
    public string? SoLuong { get; set; }
    public string? DonGia { get; set; }
}

// ===== Một dòng ở trang danh sách phiếu nhập =====
public class DongDanhSachPhieuNhapVM
{
    public string Maphieu { get; set; } = "";
    public DateTime NgayNhap { get; set; }
    public string TenNcc { get; set; } = "";
    public string NguoiLap { get; set; } = "";        // tên đăng nhập của tài khoản lập phiếu
    public int SoSanPham { get; set; }
    public decimal TongTien { get; set; }
}

// ===== Trang chi tiết phiếu nhập =====
public class ChiTietPhieuNhapVM
{
    public string Maphieu { get; set; } = "";
    public DateTime NgayNhap { get; set; }
    public string? GhiChu { get; set; }
    public decimal TongTien { get; set; }
    public string NguoiLap { get; set; } = "";

    public string Mancc { get; set; } = "";
    public string TenNcc { get; set; } = "";
    public string? SdtNcc { get; set; }
    public string? DiaChiNcc { get; set; }

    public List<DongChiTietPhieuNhapVM> Dongs { get; set; } = new();
}

public class DongChiTietPhieuNhapVM
{
    public string Masp { get; set; } = "";
    public string TenSp { get; set; } = "";
    public string DonViTinh { get; set; } = "";
    public string? HinhAnh { get; set; }
    public int SoLuong { get; set; }
    public decimal DonGia { get; set; }

    public decimal ThanhTien => DonGia * SoLuong;
}
