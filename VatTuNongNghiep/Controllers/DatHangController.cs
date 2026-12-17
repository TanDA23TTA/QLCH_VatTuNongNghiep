using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VatTuNongNghiep.Helpers;
using VatTuNongNghiep.Models;
using VatTuNongNghiep.Models.ViewModels;

namespace VatTuNongNghiep.Controllers;

// ĐẶT HÀNG từ giỏ. Chỉ khách hàng đã đăng nhập (chưa đăng nhập → tự chuyển sang trang Đăng nhập,
// đăng nhập xong quay lại đây nhờ returnUrl). URL: /DatHang
[Authorize(Roles = VaiTro.KhachHang)]
public class DatHangController : Controller
{
    private const string TienToMa = "DH";      // mã đơn dạng DH001, DH002...

    private readonly QlVatTuNongNghiepContext _db;
    private readonly GioHangService _gioHang;

    public DatHangController(QlVatTuNongNghiepContext db, GioHangService gioHang)
    {
        _db = db;
        _gioHang = gioHang;
    }

    // ===================== FORM ĐẶT HÀNG =====================
    // GET /DatHang
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var kh = await LayKhachHangAsync();
        if (kh == null)
            return KhongCoKhachHang();

        var gio = await _gioHang.DocChiTietAsync();
        if (!gio.Dongs.Any())
        {
            TempData["Loi"] = "Giỏ hàng đang trống, hãy chọn sản phẩm trước khi đặt hàng.";
            return RedirectToAction("Index", "GioHang");
        }

        // Điền sẵn SĐT + địa chỉ đã lưu của khách
        var vm = new DatHangVM
        {
            SoDienThoai = kh.Sodienthoai,
            DiaChi = kh.Diachi ?? ""
        };
        DienPhanHienThi(vm, kh, gio);
        return View(vm);
    }

    // ===================== LƯU ĐƠN HÀNG =====================
    // POST /DatHang
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(DatHangVM vm)
    {
        var kh = await LayKhachHangAsync();
        if (kh == null)
            return KhongCoKhachHang();

        // Đọc lại giỏ từ Session + giá/tồn mới nhất từ DB (không tin số liệu gửi từ form)
        var gio = await _gioHang.DocChiTietAsync();
        if (!gio.Dongs.Any())
        {
            TempData["Loi"] = "Giỏ hàng đang trống, hãy chọn sản phẩm trước khi đặt hàng.";
            return RedirectToAction("Index", "GioHang");
        }

        if (!PhuongThucThanhToan.DanhSach.Contains(vm.PhuongThucThanhToan))
            ModelState.AddModelError(nameof(vm.PhuongThucThanhToan), "Phương thức thanh toán không hợp lệ.");

        // Giỏ vừa bị điều chỉnh hoặc giá vừa đổi → không đặt ngay, cho khách xem lại tổng tiền mới
        if (gio.CanhBaos.Any() || gio.TongTien != vm.TongTienDaXem)
            ModelState.AddModelError(string.Empty, "Giỏ hàng vừa thay đổi (giá hoặc số lượng còn trong kho). " +
                                                   "Vui lòng xem lại rồi bấm Xác nhận đặt hàng.");

        if (!ModelState.IsValid)
        {
            DienPhanHienThi(vm, kh, gio);
            return View(vm);
        }

        // ---- Lưu trong 1 GIAO DỊCH (transaction): trừ kho + tạo đơn + cập nhật khách.
        //      Lỗi ở bất kỳ bước nào thì hủy tất cả, kho không bị trừ sai. ----
        string maDonHang;
        await using (var giaoDich = await _db.Database.BeginTransactionAsync())
        {
            try
            {
                // 1. Trừ tồn kho từng món. Câu UPDATE có điều kiện "tồn >= số lượng đặt" nên nếu 2 khách
                //    đặt cùng lúc món sắp hết, SQL Server chỉ cho 1 người trừ được → không bao giờ bị âm kho.
                foreach (var dong in gio.Dongs)
                {
                    int soDongDaSua = await _db.Sanphams
                        .Where(s => s.Masp == dong.Masp && s.Soluongton >= dong.SoLuong)
                        .ExecuteUpdateAsync(s => s.SetProperty(x => x.Soluongton, x => x.Soluongton - dong.SoLuong));

                    if (soDongDaSua == 0)
                    {
                        await giaoDich.RollbackAsync();
                        ModelState.AddModelError(string.Empty, $"\"{dong.TenSp}\" vừa được đặt hết hoặc không còn đủ số lượng. " +
                                                               "Giỏ hàng đã được cập nhật, vui lòng xem lại.");
                        DienPhanHienThi(vm, kh, await _gioHang.DocChiTietAsync());
                        return View(vm);
                    }
                }

                // 2. Tạo DONHANG + CHI_TIET_DON_HANG (DONGIA = giá bán tại thời điểm đặt)
                var donHang = new Donhang
                {
                    Madh = MaTuSinh.TaoMaMoi(await _db.Donhangs.Select(d => d.Madh).ToListAsync(), TienToMa),
                    Makh = kh.Makh,
                    Ngaydat = DateTime.Now,
                    Tongtien = gio.TongTien,
                    Ghichu = string.IsNullOrWhiteSpace(vm.GhiChu) ? null : vm.GhiChu.Trim(),
                    Phuongthucthanhtoan = vm.PhuongThucThanhToan,
                    Trangthaithanhtoan = TrangThaiThanhToan.ChuaThanhToan,
                    Trangthaidon = TrangThaiDon.ChoXacNhan,
                    ChiTietDonHangs = gio.Dongs.Select(d => new ChiTietDonHang
                    {
                        Masp = d.Masp,
                        Soluong = d.SoLuong,
                        Dongia = d.DonGia
                    }).ToList()
                };
                _db.Donhangs.Add(donHang);

                // 3. Lưu SĐT + địa chỉ nhận hàng vào KHACHHANG (EF chỉ ghi khi giá trị thật sự đổi)
                kh.Sodienthoai = vm.SoDienThoai.Trim();
                kh.Diachi = vm.DiaChi.Trim();

                await _db.SaveChangesAsync();
                await giaoDich.CommitAsync();
                maDonHang = donHang.Madh;
            }
            catch (DbUpdateException)
            {
                // Hiếm: 2 đơn lưu cùng lúc bị trùng mã → hủy giao dịch (kho được hoàn lại), khách bấm lại là được
                await giaoDich.RollbackAsync();
                _db.ChangeTracker.Clear();
                ModelState.AddModelError(string.Empty, "Chưa lưu được đơn hàng, vui lòng bấm Xác nhận đặt hàng lần nữa.");
                kh = await LayKhachHangAsync();
                DienPhanHienThi(vm, kh!, await _gioHang.DocChiTietAsync());
                return View(vm);
            }
        }

        // Đặt thành công mới xóa giỏ
        _gioHang.XoaHet();
        return RedirectToAction(nameof(ThanhCong), new { id = maDonHang });
    }

    // ===================== ĐẶT HÀNG THÀNH CÔNG =====================
    // GET /DatHang/ThanhCong/DH001 – chỉ xem được đơn của chính mình
    [HttpGet]
    public async Task<IActionResult> ThanhCong(string? id)
    {
        var kh = await LayKhachHangAsync();
        if (kh == null)
            return KhongCoKhachHang();

        var vm = await _db.Donhangs.AsNoTracking()
            .Where(d => d.Madh == id && d.Makh == kh.Makh)
            .Select(d => new DonHangVM
            {
                Madh = d.Madh,
                NgayDat = d.Ngaydat,
                TongTien = d.Tongtien,
                GhiChu = d.Ghichu,
                PhuongThucThanhToan = d.Phuongthucthanhtoan,
                TrangThaiDon = d.Trangthaidon,
                HoTen = kh.Hoten,
                SoDienThoai = kh.Sodienthoai,
                DiaChi = kh.Diachi,
                Dongs = d.ChiTietDonHangs
                    .OrderBy(c => c.Masp)
                    .Select(c => new DongDonHangVM
                    {
                        Masp = c.Masp,
                        TenSp = c.MaspNavigation.Tensp,
                        DonViTinh = c.MaspNavigation.Donvitinh,
                        SoLuong = c.Soluong,
                        DonGia = c.Dongia
                    }).ToList()
            })
            .FirstOrDefaultAsync();

        if (vm == null)
        {
            TempData["Loi"] = "Không tìm thấy đơn hàng.";
            return RedirectToAction("Index", "Home");
        }
        return View(vm);
    }

    // ===================== HÀM HỖ TRỢ =====================

    // Khách hàng ứng với tài khoản đang đăng nhập (claim NameIdentifier = MATK)
    private Task<Khachhang?> LayKhachHangAsync()
    {
        var maTk = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return _db.Khachhangs.FirstOrDefaultAsync(k => k.Matk == maTk);
    }

    // Tài khoản khách nhưng thiếu dòng KHACHHANG (dữ liệu nhập tay sai) → báo lỗi, không cho đặt
    private IActionResult KhongCoKhachHang()
    {
        TempData["Loi"] = "Tài khoản chưa có thông tin khách hàng. Vui lòng liên hệ cửa hàng.";
        return RedirectToAction("Index", "GioHang");
    }

    // Điền các phần chỉ để hiển thị (họ tên, giỏ hàng, tổng tiền khách đang thấy)
    private static void DienPhanHienThi(DatHangVM vm, Khachhang kh, GioHangVM gio)
    {
        vm.HoTen = kh.Hoten;
        vm.GioHang = gio;
        vm.TongTienDaXem = gio.TongTien;
    }
}
