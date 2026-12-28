/* =====================================================================
   STORED PROCEDURE CHO BÁO CÁO – QL_VatTuNongNghiep
   Trang quản trị gọi các thủ tục này để lấy số liệu báo cáo:
   - fn_DonCoDoanhThu        : hàm trả về các đơn được tính doanh thu trong 1 khoảng ngày
   - sp_DoanhThuTheoThang    : doanh thu + số đơn từng tháng của 1 năm và năm trước đó
   - sp_SanPhamBanChay       : các sản phẩm có doanh thu cao nhất trong 1 năm
   - sp_NhapXuatTon          : tồn đầu kỳ, nhập, xuất, tồn cuối kỳ của từng sản phẩm
   Chạy file này 1 lần sau QL_VatTuNongNghiep.sql. Dùng CREATE OR ALTER nên chạy lại
   bao nhiêu lần cũng được (thủ tục cũ được thay bằng bản mới, dữ liệu không đổi).
   Chuỗi trạng thái ('Đã giao', 'Đã thanh toán', 'Đã hủy') phải khớp Helpers/HangSo.cs.
   ===================================================================== */
USE QL_VatTuNongNghiep;
GO

/* ---------- 1. Đơn có doanh thu ----------
   Doanh thu chỉ tính đơn ĐÃ GIAO và ĐÃ THANH TOÁN, xếp theo ngày thanh toán.
   @DenNgay không tính (vd cả năm 2026: '2026-01-01' → '2027-01-01'). */
CREATE OR ALTER FUNCTION dbo.fn_DonCoDoanhThu (@TuNgay DATETIME, @DenNgay DATETIME)
RETURNS TABLE
AS
RETURN
    SELECT MADH, NGAYTHANHTOAN, TONGTIEN
    FROM DONHANG
    WHERE TRANGTHAIDON = N'Đã giao'
      AND TRANGTHAITHANHTOAN = N'Đã thanh toán'
      AND NGAYTHANHTOAN >= @TuNgay
      AND NGAYTHANHTOAN < @DenNgay;
GO

/* ---------- 2. Doanh thu theo tháng ----------
   Trả về các tháng CÓ doanh thu của năm @Nam và năm @Nam - 1 (để so sánh cùng kỳ).
   Tháng không có đơn thì không có dòng → trang web tự điền 0. */
CREATE OR ALTER PROCEDURE dbo.sp_DoanhThuTheoThang
    @Nam INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT YEAR(NGAYTHANHTOAN)  AS Nam,
           MONTH(NGAYTHANHTOAN) AS Thang,
           COUNT(*)             AS SoDon,
           SUM(TONGTIEN)        AS DoanhThu
    FROM dbo.fn_DonCoDoanhThu(DATEFROMPARTS(@Nam - 1, 1, 1), DATEFROMPARTS(@Nam + 1, 1, 1))
    GROUP BY YEAR(NGAYTHANHTOAN), MONTH(NGAYTHANHTOAN)
    ORDER BY Nam, Thang;
END
GO

/* ---------- 3. Sản phẩm bán chạy ----------
   Xếp theo doanh thu (Σ số lượng × đơn giá lúc đặt) vì mỗi sản phẩm một đơn vị tính khác nhau. */
CREATE OR ALTER PROCEDURE dbo.sp_SanPhamBanChay
    @Nam     INT,
    @SoLuong INT = 5          -- lấy bao nhiêu sản phẩm
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (@SoLuong)
           sp.MASP                    AS Masp,
           sp.TENSP                   AS TenSp,
           sp.DONVITINH               AS DonViTinh,
           sp.HINHANH                 AS HinhAnh,
           SUM(ct.SOLUONG)            AS SoLuong,
           SUM(ct.SOLUONG * ct.DONGIA) AS DoanhThu
    FROM dbo.fn_DonCoDoanhThu(DATEFROMPARTS(@Nam, 1, 1), DATEFROMPARTS(@Nam + 1, 1, 1)) AS dh
    JOIN CHI_TIET_DON_HANG AS ct ON ct.MADH = dh.MADH
    JOIN SANPHAM           AS sp ON sp.MASP = ct.MASP
    GROUP BY sp.MASP, sp.TENSP, sp.DONVITINH, sp.HINHANH
    ORDER BY DoanhThu DESC, sp.MASP;
END
GO

/* ---------- 4. Nhập – xuất – tồn ----------
   Kỳ báo cáo: từ @TuNgay đến trước @DenNgay (1 quý hoặc 1 năm).
   - Nhập: chi tiết phiếu nhập, theo ngày nhập.
   - Xuất: chi tiết đơn hàng KHÔNG bị hủy, theo ngày đặt (kho bị trừ lúc đặt; hủy đơn thì hoàn kho).
   - Không có bảng lưu tồn từng ngày nên TÍNH NGƯỢC từ tồn hiện tại (SANPHAM.SOLUONGTON):
         Tồn cuối kỳ = Tồn hiện tại − Nhập sau kỳ + Xuất sau kỳ
         Tồn đầu kỳ  = Tồn cuối kỳ − Nhập trong kỳ + Xuất trong kỳ */
CREATE OR ALTER PROCEDURE dbo.sp_NhapXuatTon
    @TuNgay  DATETIME,
    @DenNgay DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    WITH Nhap AS (          -- nhập trong kỳ / sau kỳ của từng sản phẩm
        SELECT ct.MASP,
               SUM(CASE WHEN pn.NGAYNHAP <  @DenNgay THEN ct.SOLUONGNHAP ELSE 0 END)                  AS NhapTrong,
               SUM(CASE WHEN pn.NGAYNHAP <  @DenNgay THEN ct.SOLUONGNHAP * ct.DONGIANHAP ELSE 0 END) AS TienNhapTrong,
               SUM(CASE WHEN pn.NGAYNHAP >= @DenNgay THEN ct.SOLUONGNHAP ELSE 0 END)                  AS NhapSau
        FROM CHI_TIET_PHIEU_NHAP AS ct
        JOIN PHIEUNHAP AS pn ON pn.MAPHIEU = ct.MAPHIEU
        WHERE pn.NGAYNHAP >= @TuNgay
        GROUP BY ct.MASP
    ),
    Xuat AS (               -- xuất trong kỳ / sau kỳ của từng sản phẩm
        SELECT ct.MASP,
               SUM(CASE WHEN dh.NGAYDAT <  @DenNgay THEN ct.SOLUONG ELSE 0 END) AS XuatTrong,
               SUM(CASE WHEN dh.NGAYDAT >= @DenNgay THEN ct.SOLUONG ELSE 0 END) AS XuatSau
        FROM CHI_TIET_DON_HANG AS ct
        JOIN DONHANG AS dh ON dh.MADH = ct.MADH
        WHERE dh.NGAYDAT >= @TuNgay
          AND dh.TRANGTHAIDON <> N'Đã hủy'
        GROUP BY ct.MASP
    ),
    Dong AS (               -- mọi sản phẩm, kể cả sản phẩm không phát sinh
        SELECT sp.MANHOM, sp.MASP, sp.TENSP, nh.TENNHOM, sp.DONVITINH,
               ISNULL(n.NhapTrong, 0)     AS Nhap,
               ISNULL(n.TienNhapTrong, 0) AS TienNhap,
               ISNULL(x.XuatTrong, 0)     AS Xuat,
               sp.SOLUONGTON - ISNULL(n.NhapSau, 0) + ISNULL(x.XuatSau, 0) AS TonCuoi
        FROM SANPHAM AS sp
        JOIN NHOMSANPHAM AS nh ON nh.MANHOM = sp.MANHOM
        LEFT JOIN Nhap   AS n  ON n.MASP = sp.MASP
        LEFT JOIN Xuat   AS x  ON x.MASP = sp.MASP
    )
    SELECT MASP      AS Masp,
           TENSP     AS TenSp,
           TENNHOM   AS TenNhom,
           DONVITINH AS DonViTinh,
           TonCuoi - Nhap + Xuat AS TonDau,
           Nhap,
           TienNhap,
           Xuat,
           TonCuoi
    FROM Dong
    ORDER BY MANHOM, MASP;
END
GO

/* ---------- Thử trong SSMS (bôi đen 1 dòng rồi F5) ----------
EXEC dbo.sp_DoanhThuTheoThang @Nam = 2026;
EXEC dbo.sp_SanPhamBanChay @Nam = 2026, @SoLuong = 5;
EXEC dbo.sp_NhapXuatTon @TuNgay = '2026-10-01', @DenNgay = '2027-01-01';   -- quý 4/2026
SELECT * FROM dbo.fn_DonCoDoanhThu('2026-01-01', '2027-01-01');
*/
