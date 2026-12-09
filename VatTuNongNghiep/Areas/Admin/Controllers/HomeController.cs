using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VatTuNongNghiep.Areas.Admin.Models;
using VatTuNongNghiep.Models;

namespace VatTuNongNghiep.Areas.Admin.Controllers;

// Kế thừa AdminBaseController → thuộc Area Admin và chỉ Admin truy cập được. URL: /Admin
public class HomeController : AdminBaseController
{
    private readonly QlVatTuNongNghiepContext _db;

    public HomeController(QlVatTuNongNghiepContext db)
    {
        _db = db;
    }

    // Trang tổng quan: số liệu sản phẩm, tồn kho, danh mục + 2 danh sách cần xử lý
    public async Task<IActionResult> Index()
    {
        // Chiếu sẵn số thành phần/công dụng/nhóm cây của từng SP (EF dịch thành COUNT trong SQL)
        var sanPhams = _db.Sanphams.Select(s => new SanPhamCanXemVM
        {
            Masp = s.Masp,
            TenSp = s.Tensp,
            HinhAnh = s.Hinhanh,
            DonViTinh = s.Donvitinh,
            SoLuongTon = s.Soluongton,
            SoThanhPhan = s.CoThanhPhans.Count,
            SoCongDung = s.Macongdungs.Count,
            SoNhomCay = s.ApDungChos.Count
        });
        var thieuThongTin = sanPhams.Where(s => s.SoThanhPhan == 0 || s.SoCongDung == 0 || s.SoNhomCay == 0);

        var vm = new TongQuanVM
        {
            SoSanPham = await _db.Sanphams.CountAsync(),
            SoHetHang = await _db.Sanphams.CountAsync(s => s.Soluongton == 0),
            GiaTriTonKho = await _db.Sanphams.SumAsync(s => s.Giaban * s.Soluongton),
            SoThieuThongTin = await thieuThongTin.CountAsync(),
            SoNhomCay = await _db.Nhomcaytrongs.CountAsync(),
            SoNhomCayCoHuongDan = await _db.Nhomcaytrongs.CountAsync(n => n.ApDungChos.Any()),
            SoNhom = await _db.Nhomsanphams.CountAsync(),
            SoThuongHieu = await _db.Thuonghieus.CountAsync(),
            SoThanhPhan = await _db.Thanhphans.CountAsync(),
            SoCongDung = await _db.Congdungs.CountAsync(),
            SapHetHang = await sanPhams.Where(s => s.SoLuongTon <= TongQuanVM.NguongSapHet)
                                       .OrderBy(s => s.SoLuongTon).ThenBy(s => s.TenSp).Take(5).ToListAsync(),
            ThieuThongTin = await thieuThongTin.OrderBy(s => s.Masp).Take(5).ToListAsync()
        };
        return View(vm);
    }
}
