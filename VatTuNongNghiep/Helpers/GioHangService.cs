using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using VatTuNongNghiep.Models;
using VatTuNongNghiep.Models.ViewModels;

namespace VatTuNongNghiep.Helpers;

// Một món trong giỏ: chỉ lưu MÃ + SỐ LƯỢNG. Tên, giá, ảnh luôn đọc lại từ DB khi hiển thị
// → giá trong giỏ luôn là giá mới nhất, Session/Cookie nhỏ gọn.
public class MucGioHang
{
    public string Masp { get; set; } = "";
    public int SoLuong { get; set; }
}

// Đọc/ghi giỏ hàng.
//  - Nơi lưu chính: SESSION (dữ liệu nằm trên server, trình duyệt chỉ giữ cookie mã phiên).
//  - Bản sao: COOKIE "VatTuNongNghiep.GioHang" sống 7 ngày → tắt trình duyệt / hết phiên
//    rồi vào lại vẫn còn giỏ (lần đọc đầu tiên sẽ khôi phục từ cookie vào Session).
public class GioHangService
{
    private const string KhoaSession = "GioHang";
    private const string TenCookie = "VatTuNongNghiep.GioHang";
    private const int SoNgayNhoCookie = 7;
    public const int SoLuongToiDaMotMon = 999;   // chặn số lượng vô lý (ngoài giới hạn tồn kho)

    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly QlVatTuNongNghiepContext _db;

    public GioHangService(IHttpContextAccessor httpContextAccessor, QlVatTuNongNghiepContext db)
    {
        _httpContextAccessor = httpContextAccessor;
        _db = db;
    }

    private HttpContext Http => _httpContextAccessor.HttpContext
        ?? throw new InvalidOperationException("Không có HttpContext.");

    // Lấy giỏ hiện tại (Session → nếu trống thì thử khôi phục từ Cookie)
    public List<MucGioHang> Lay()
    {
        var json = Http.Session.GetString(KhoaSession);
        if (json != null)
            return JsonSerializer.Deserialize<List<MucGioHang>>(json) ?? new();

        var gio = DocCookie();
        if (gio.Count > 0)
            Http.Session.SetString(KhoaSession, JsonSerializer.Serialize(gio));
        return gio;
    }

    // Lưu giỏ vào Session + Cookie (giỏ rỗng thì xóa cookie)
    public void Luu(List<MucGioHang> gio)
    {
        gio = gio.Where(m => m.SoLuong > 0).ToList();
        Http.Session.SetString(KhoaSession, JsonSerializer.Serialize(gio));

        if (gio.Count == 0)
        {
            Http.Response.Cookies.Delete(TenCookie);
            return;
        }
        // Định dạng gọn: "SP001:2|SP003:1"
        var giaTri = string.Join("|", gio.Select(m => $"{m.Masp}:{m.SoLuong}"));
        Http.Response.Cookies.Append(TenCookie, giaTri, new CookieOptions
        {
            Expires = DateTimeOffset.Now.AddDays(SoNgayNhoCookie),
            HttpOnly = true,                 // JavaScript không đọc/sửa được
            IsEssential = true,
            SameSite = SameSiteMode.Lax
        });
    }

    public void XoaHet() => Luu(new List<MucGioHang>());

    // Số món (số sản phẩm khác nhau) để hiện trên navbar
    public int SoMon() => Lay().Count;

    // Đọc giỏ kèm thông tin MỚI NHẤT của sản phẩm (1 câu truy vấn) và tự điều chỉnh:
    // SP đã bị xóa / hết hàng → bỏ khỏi giỏ; số lượng vượt tồn kho → giảm xuống.
    // Mỗi điều chỉnh ghi vào CanhBaos để báo cho khách. Dùng chung cho trang Giỏ hàng và Đặt hàng.
    public async Task<GioHangVM> DocChiTietAsync()
    {
        var gio = Lay();
        var vm = new GioHangVM();

        var dsMa = gio.Select(m => m.Masp).ToList();
        var dsSp = await _db.Sanphams.AsNoTracking()
            .Where(s => dsMa.Contains(s.Masp))
            .ToDictionaryAsync(s => s.Masp);

        bool coThayDoi = false;
        foreach (var mon in gio)
        {
            if (!dsSp.TryGetValue(mon.Masp, out var sp))
            {
                vm.CanhBaos.Add($"Sản phẩm mã {mon.Masp} không còn kinh doanh nên đã được bỏ khỏi giỏ.");
                mon.SoLuong = 0;
                coThayDoi = true;
                continue;
            }
            if (sp.Soluongton <= 0)
            {
                vm.CanhBaos.Add($"\"{sp.Tensp}\" đã hết hàng nên đã được bỏ khỏi giỏ.");
                mon.SoLuong = 0;
                coThayDoi = true;
                continue;
            }
            if (mon.SoLuong > sp.Soluongton)
            {
                vm.CanhBaos.Add($"\"{sp.Tensp}\" chỉ còn {sp.Soluongton} {sp.Donvitinh}, số lượng trong giỏ đã được giảm.");
                mon.SoLuong = sp.Soluongton;
                coThayDoi = true;
            }
            vm.Dongs.Add(new DongGioHangVM
            {
                Masp = sp.Masp,
                TenSp = sp.Tensp,
                HinhAnh = sp.Hinhanh,
                DonViTinh = sp.Donvitinh,
                DonGia = sp.Giaban,
                SoLuong = mon.SoLuong,
                SoLuongTon = sp.Soluongton
            });
        }
        if (coThayDoi)
            Luu(gio);   // Luu() tự loại các món có SoLuong = 0

        return vm;
    }

    // Đọc cookie. Cookie do trình duyệt gửi lên nên KHÔNG tin tưởng: bỏ qua phần sai định dạng.
    private List<MucGioHang> DocCookie()
    {
        var gio = new List<MucGioHang>();
        if (!Http.Request.Cookies.TryGetValue(TenCookie, out var giaTri) || string.IsNullOrEmpty(giaTri))
            return gio;

        foreach (var phan in giaTri.Split('|', StringSplitOptions.RemoveEmptyEntries))
        {
            var t = phan.Split(':');
            if (t.Length == 2 && t[0].Length is > 0 and <= 10
                && int.TryParse(t[1], out int sl) && sl is > 0 and <= SoLuongToiDaMotMon
                && !gio.Any(m => m.Masp == t[0]))
            {
                gio.Add(new MucGioHang { Masp = t[0], SoLuong = sl });
            }
        }
        return gio;
    }
}
