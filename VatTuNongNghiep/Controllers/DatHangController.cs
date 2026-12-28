using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VatTuNongNghiep.Helpers;
using VatTuNongNghiep.Models;
using VatTuNongNghiep.Models.ViewModels;

namespace VatTuNongNghiep.Controllers;

// ĐẶT HÀNG từ giỏ. Chỉ khách hàng đã đăng nhập (chưa đăng nhập → tự chuyển sang trang Đăng nhập,
// đăng nhập xong quay lại đây nhờ returnUrl). URL: /DatHang
public class DatHangController : KhachHangBaseController
{
    private const string TienToMa = "DH";      // mã đơn dạng DH001, DH002...

    private readonly GioHangService _gioHang;

    public DatHangController(QlVatTuNongNghiepContext db, GioHangService gioHang) : base(db)
    {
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
            return VeGioTrong(gio);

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
            return VeGioTrong(gio);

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

        // Đặt thành công mới xóa giỏ, rồi sang trang chi tiết đơn (đầu trang báo "Đặt hàng thành công")
        _gioHang.XoaHet();
        TempData["DonVuaDat"] = maDonHang;
        return RedirectToAction("ChiTiet", "DonHang", new { id = maDonHang });
    }

    // Giỏ không còn món nào → về trang Giỏ hàng. Nếu do sản phẩm vừa hết hàng thì nêu rõ lý do:
    // DocChiTietAsync đã bỏ món đó khỏi giỏ nên trang Giỏ hàng không tự biết để báo.
    private IActionResult VeGioTrong(GioHangVM gio)
    {
        TempData["Loi"] = gio.CanhBaos.Any()
            ? string.Join(" ", gio.CanhBaos) + " Hãy chọn sản phẩm khác để đặt hàng."
            : "Giỏ hàng đang trống, hãy chọn sản phẩm trước khi đặt hàng.";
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
