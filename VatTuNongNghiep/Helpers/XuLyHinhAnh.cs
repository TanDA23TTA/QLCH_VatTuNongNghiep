namespace VatTuNongNghiep.Helpers;

// Lưu / xóa file ảnh upload trong thư mục wwwroot/images/...
// Trong database chỉ lưu TÊN FILE (cột HINHANH varchar(100)), không lưu cả đường dẫn.
public static class XuLyHinhAnh
{
    public const string ThuMucSanPham = "images/sanpham";        // thư mục con trong wwwroot
    public const long DungLuongToiDa = 2 * 1024 * 1024;          // 2 MB
    public static readonly string[] DuoiChoPhep = { ".jpg", ".jpeg", ".png", ".webp", ".gif" };

    // Kiểm tra file hợp lệ; trả về câu báo lỗi, hoặc null nếu hợp lệ
    public static string? KiemTra(IFormFile file)
    {
        var duoi = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!DuoiChoPhep.Contains(duoi))
            return "Chỉ chấp nhận ảnh " + string.Join(", ", DuoiChoPhep) + ".";
        if (file.Length > DungLuongToiDa)
            return "Ảnh tối đa 2 MB.";
        if (file.Length == 0)
            return "File ảnh rỗng.";
        return null;
    }

    // Lưu file với tên mới dạng SP001_a1b2c3d4.jpg (thêm chuỗi ngẫu nhiên để
    // trình duyệt không hiện ảnh cũ trong bộ nhớ đệm khi đổi ảnh). Trả về tên file.
    public static async Task<string> LuuAsync(IFormFile file, string webRootPath, string thuMuc, string tienTo)
    {
        var duoi = Path.GetExtension(file.FileName).ToLowerInvariant();
        var tenFile = $"{tienTo}_{Guid.NewGuid().ToString("N")[..8]}{duoi}";
        var thuMucDayDu = Path.Combine(webRootPath, thuMuc);
        Directory.CreateDirectory(thuMucDayDu);

        await using var luong = new FileStream(Path.Combine(thuMucDayDu, tenFile), FileMode.Create);
        await file.CopyToAsync(luong);
        return tenFile;
    }

    // Xóa file ảnh cũ (bỏ qua nếu không có). Path.GetFileName chặn tên file chứa "../"
    public static void Xoa(string? tenFile, string webRootPath, string thuMuc)
    {
        if (string.IsNullOrWhiteSpace(tenFile))
            return;
        var duongDan = Path.Combine(webRootPath, thuMuc, Path.GetFileName(tenFile));
        if (File.Exists(duongDan))
            File.Delete(duongDan);
    }
}
