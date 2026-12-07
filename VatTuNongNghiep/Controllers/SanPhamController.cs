using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VatTuNongNghiep.Areas.Admin.Models;
using VatTuNongNghiep.Helpers;
using VatTuNongNghiep.Models;
using VatTuNongNghiep.Models.ViewModels;

namespace VatTuNongNghiep.Controllers;

// Trang SẢN PHẨM phía người dùng (khách không cần đăng nhập vẫn xem được). URL: /SanPham
// Khác với Areas/Admin/Controllers/SanPhamController (trang quản trị) vì khác namespace + khác Area.
public class SanPhamController : Controller
{
    private const int SoSanPhamMoiTrang = 12;   // lưới 4 cột x 3 hàng

    private readonly QlVatTuNongNghiepContext _db;

    public SanPhamController(QlVatTuNongNghiepContext db)
    {
        _db = db;
    }

    // ===================== DANH SÁCH + TÌM KIẾM + LỌC =====================
    // GET /SanPham?tuKhoa=npk&nhom=NH001&thuongHieu=TH002&congDung=CD001&cayTrong=NC003&trang=1
    public async Task<IActionResult> Index(string? tuKhoa, string? nhom, string? thuongHieu,
                                           string? congDung, string? cayTrong, int trang = 1)
    {
        var truyVan = _db.Sanphams.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            tuKhoa = tuKhoa.Trim();
            // Tìm không dấu (gõ "dam ure" ra "Đạm Urê") theo tên sản phẩm và tên thương hiệu
            truyVan = truyVan.Where(s =>
                EF.Functions.Collate(s.Tensp, "Latin1_General_100_CI_AI").Contains(tuKhoa)
                || EF.Functions.Collate(s.MathuonghieuNavigation.Tenthuonghieu, "Latin1_General_100_CI_AI").Contains(tuKhoa));
        }
        if (!string.IsNullOrEmpty(nhom))
            truyVan = truyVan.Where(s => s.Manhom == nhom);
        if (!string.IsNullOrEmpty(thuongHieu))
            truyVan = truyVan.Where(s => s.Mathuonghieu == thuongHieu);
        // Công dụng: quan hệ nhiều-nhiều qua bảng CO_CONG_DUNG
        if (!string.IsNullOrEmpty(congDung))
            truyVan = truyVan.Where(s => s.Macongdungs.Any(c => c.Macongdung == congDung));
        // Cây trồng: sản phẩm có hướng dẫn bón cho nhóm cây đó (bảng AP_DUNG_CHO)
        if (!string.IsNullOrEmpty(cayTrong))
            truyVan = truyVan.Where(s => s.ApDungChos.Any(a => a.Manhomcay == cayTrong));

        var phanTrang = PhanTrangVM.Tao(await truyVan.CountAsync(), trang, SoSanPhamMoiTrang, tuKhoa);
        phanTrang.ThamSoLoc["nhom"] = nhom;               // giữ bộ lọc khi chuyển trang
        phanTrang.ThamSoLoc["thuongHieu"] = thuongHieu;
        phanTrang.ThamSoLoc["congDung"] = congDung;
        phanTrang.ThamSoLoc["cayTrong"] = cayTrong;

        var vm = new DanhSachSanPhamVM
        {
            TuKhoa = tuKhoa,
            Nhom = nhom,
            ThuongHieu = thuongHieu,
            CongDung = congDung,
            CayTrong = cayTrong,
            PhanTrang = phanTrang,
            SanPhams = await truyVan
                .OrderBy(s => s.Tensp)
                .Skip(phanTrang.ViTriBatDau)
                .Take(SoSanPhamMoiTrang)
                .Select(s => new TheSanPhamVM
                {
                    Masp = s.Masp,
                    TenSp = s.Tensp,
                    TenNhom = s.ManhomNavigation.Tennhom,
                    TenThuongHieu = s.MathuonghieuNavigation.Tenthuonghieu,
                    DonViTinh = s.Donvitinh,
                    SoLuongTon = s.Soluongton,
                    GiaBan = s.Giaban,
                    HinhAnh = s.Hinhanh
                })
                .ToListAsync(),

            // Các ô chọn: mục đang lọc được đánh dấu sẵn (Selected)
            DsNhom = await _db.Nhomsanphams.AsNoTracking().OrderBy(n => n.Tennhom)
                .Select(n => new SelectListItem(n.Tennhom, n.Manhom, n.Manhom == nhom)).ToListAsync(),
            DsThuongHieu = await _db.Thuonghieus.AsNoTracking().OrderBy(t => t.Tenthuonghieu)
                .Select(t => new SelectListItem(t.Tenthuonghieu, t.Mathuonghieu, t.Mathuonghieu == thuongHieu)).ToListAsync(),
            DsCongDung = await _db.Congdungs.AsNoTracking().OrderBy(c => c.Tencongdung)
                .Select(c => new SelectListItem(c.Tencongdung, c.Macongdung, c.Macongdung == congDung)).ToListAsync(),
            DsCayTrong = await _db.Nhomcaytrongs.AsNoTracking().OrderBy(c => c.Tennhomcay)
                .Select(c => new SelectListItem(c.Tennhomcay, c.Manhomcay, c.Manhomcay == cayTrong)).ToListAsync()
        };

        return View(vm);
    }

    // ===================== CHI TIẾT SẢN PHẨM =====================
    // GET /SanPham/ChiTiet/SP001
    public async Task<IActionResult> ChiTiet(string? id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return View("KhongTimThay", id);

        // Chỉ lấy đúng các cột cần hiển thị (Select → EF tự JOIN các bảng liên quan)
        var vm = await _db.Sanphams.AsNoTracking()
            .Where(s => s.Masp == id)
            .Select(s => new ChiTietSanPhamVM
            {
                Masp = s.Masp,
                TenSp = s.Tensp,
                Manhom = s.Manhom,
                TenNhom = s.ManhomNavigation.Tennhom,
                Mathuonghieu = s.Mathuonghieu,
                TenThuongHieu = s.MathuonghieuNavigation.Tenthuonghieu,
                QuocGia = s.MathuonghieuNavigation.Quocgia,
                DonViTinh = s.Donvitinh,
                SoLuongTon = s.Soluongton,
                GiaBan = s.Giaban,
                HinhAnh = s.Hinhanh,
                MoTa = s.Mota,
                HuongDanSuDung = s.Huongdansudung,
                ThanhPhans = s.CoThanhPhans.Select(c => new DongThanhPhanHienThi
                {
                    MaThanhPhan = c.Mathanhphan,
                    TenThanhPhan = c.MathanhphanNavigation.Tenthanhphan,
                    LoaiThanhPhan = c.MathanhphanNavigation.Loaithanhphan,
                    HamLuong = c.Hamluong,
                    DonVi = c.MathanhphanNavigation.Donvihamluong
                }).ToList(),
                CongDungs = s.Macongdungs.OrderBy(c => c.Tencongdung).Select(c => new CongDungHienThi
                {
                    MaCongDung = c.Macongdung,
                    TenCongDung = c.Tencongdung,
                    MoTa = c.Mota
                }).ToList(),
                HuongDanBons = s.ApDungChos.OrderBy(a => a.ManhomcayNavigation.Tennhomcay).Select(a => new DongHuongDanBonHienThi
                {
                    MaNhomCay = a.Manhomcay,
                    TenNhomCay = a.ManhomcayNavigation.Tennhomcay,
                    ThoiGianBon = a.Thoigianbon,
                    KhoiLuongBon = a.Khoiluongbon,
                    DonViKhoiLuong = a.Donvikhoiluong
                }).ToList()
            })
            .FirstOrDefaultAsync();

        if (vm == null)
            return View("KhongTimThay", id);

        // Sắp thành phần theo thứ tự loại: Đa lượng → Trung lượng → Vi lượng → Hữu cơ → Vi sinh,
        // trong cùng loại xếp theo mã (TP001 Đạm, TP002 Lân, TP003 Kali → đúng thứ tự N-P-K)
        vm.ThanhPhans = vm.ThanhPhans
            .OrderBy(t => ThuTuLoai(t.LoaiThanhPhan))
            .ThenBy(t => t.MaThanhPhan)
            .ToList();

        // Gợi ý tối đa 4 sản phẩm khác cùng nhóm (còn hàng xếp trước)
        vm.SanPhamCungNhom = await _db.Sanphams.AsNoTracking()
            .Where(s => s.Manhom == vm.Manhom && s.Masp != vm.Masp)
            .OrderByDescending(s => s.Soluongton > 0)
            .ThenBy(s => s.Tensp)
            .Take(4)
            .Select(s => new TheSanPhamVM
            {
                Masp = s.Masp,
                TenSp = s.Tensp,
                TenNhom = s.ManhomNavigation.Tennhom,
                TenThuongHieu = s.MathuonghieuNavigation.Tenthuonghieu,
                DonViTinh = s.Donvitinh,
                SoLuongTon = s.Soluongton,
                GiaBan = s.Giaban,
                HinhAnh = s.Hinhanh
            })
            .ToListAsync();

        return View(vm);
    }

    // Vị trí của loại thành phần trong HangSo (loại lạ xếp cuối)
    private static int ThuTuLoai(string loai)
    {
        int viTri = Array.IndexOf(LoaiThanhPhan.DanhSach, loai);
        return viTri < 0 ? int.MaxValue : viTri;
    }
}
