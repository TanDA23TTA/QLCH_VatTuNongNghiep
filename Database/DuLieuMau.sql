/* =====================================================================
   DỮ LIỆU MẪU – QL_VatTuNongNghiep
   - Tiến độ 2: NHOMSANPHAM, THUONGHIEU, THANHPHAN, CONGDUNG, NHOMCAYTRONG
   - Tiến độ 3: SANPHAM (8 SP, ảnh có sẵn trong wwwroot/images/sanpham),
                CO_THANH_PHAN, CO_CONG_DUNG, AP_DUNG_CHO
   - Tiến độ 4: DONVIVANCHUYEN
   - Chạy lại nhiều lần vẫn an toàn: dòng nào đã có khóa chính thì bỏ qua (NOT EXISTS),
     KHÔNG ghi đè dữ liệu đã sửa trên web.
   - Quy ước mã: NH = nhóm SP, TH = thương hiệu, TP = thành phần,
                 CD = công dụng, NC = nhóm cây trồng, SP = sản phẩm,
                 VC = đơn vị vận chuyển.
   ===================================================================== */
USE QL_VatTuNongNghiep;
GO

SET XACT_ABORT ON;   -- có lỗi thì hủy toàn bộ giao dịch
BEGIN TRANSACTION;

/* ---------- 1. NHÓM SẢN PHẨM ---------- */
INSERT INTO NHOMSANPHAM (MANHOM, TENNHOM, MOTA)
SELECT v.MANHOM, v.TENNHOM, v.MOTA
FROM (VALUES
    ('NH001', N'Phân đạm',            N'Cung cấp đạm (N) giúp cây phát triển thân lá, ví dụ: Urê, SA.'),
    ('NH002', N'Phân lân',            N'Cung cấp lân (P2O5) giúp cây ra rễ, ra hoa, ví dụ: lân nung chảy, super lân.'),
    ('NH003', N'Phân kali',           N'Cung cấp kali (K2O) giúp cứng cây, nuôi trái, tăng chất lượng nông sản.'),
    ('NH004', N'Phân NPK',            N'Phân hỗn hợp chứa cả đạm, lân, kali theo nhiều tỷ lệ khác nhau.'),
    ('NH005', N'Phân hữu cơ',         N'Phân có nguồn gốc hữu cơ, giúp cải tạo đất, tăng độ tơi xốp.'),
    ('NH006', N'Phân vi sinh',        N'Chứa vi sinh vật có ích giúp phân giải dinh dưỡng, cải tạo đất.'),
    ('NH007', N'Phân bón lá',         N'Phân hòa tan phun lên lá, cây hấp thu nhanh.'),
    ('NH008', N'Phân trung vi lượng', N'Bổ sung canxi, magie, kẽm, bo... giúp cây khỏe, hạn chế rụng trái.')
) AS v (MANHOM, TENNHOM, MOTA)
WHERE NOT EXISTS (SELECT 1 FROM NHOMSANPHAM t WHERE t.MANHOM = v.MANHOM);

/* ---------- 2. THƯƠNG HIỆU ---------- */
INSERT INTO THUONGHIEU (MATHUONGHIEU, TENTHUONGHIEU, QUOCGIA, DIACHI)
SELECT v.MATHUONGHIEU, v.TENTHUONGHIEU, v.QUOCGIA, v.DIACHI
FROM (VALUES
    ('TH001', N'Đạm Phú Mỹ',              N'Việt Nam', N'TP. Hồ Chí Minh'),
    ('TH002', N'Đạm Cà Mau',              N'Việt Nam', N'Tỉnh Cà Mau'),
    ('TH003', N'Bình Điền (Đầu Trâu)',    N'Việt Nam', N'TP. Hồ Chí Minh'),
    ('TH004', N'Phân bón Miền Nam',       N'Việt Nam', N'TP. Hồ Chí Minh'),
    ('TH005', N'Lâm Thao',                N'Việt Nam', N'Tỉnh Phú Thọ'),
    ('TH006', N'Văn Điển',                N'Việt Nam', N'TP. Hà Nội'),
    ('TH007', N'Baconco',                 N'Việt Nam', N'TP. Hồ Chí Minh'),
    ('TH008', N'Yara',                    N'Na Uy',    N'Oslo, Na Uy')
) AS v (MATHUONGHIEU, TENTHUONGHIEU, QUOCGIA, DIACHI)
WHERE NOT EXISTS (SELECT 1 FROM THUONGHIEU t WHERE t.MATHUONGHIEU = v.MATHUONGHIEU);

/* ---------- 3. THÀNH PHẦN ---------- */
-- LOAITHANHPHAN: Đa lượng / Trung lượng / Vi lượng / Hữu cơ
INSERT INTO THANHPHAN (MATHANHPHAN, TENTHANHPHAN, DONVIHAMLUONG, LOAITHANHPHAN)
SELECT v.MATHANHPHAN, v.TENTHANHPHAN, v.DONVIHAMLUONG, v.LOAITHANHPHAN
FROM (VALUES
    ('TP001', N'Đạm (N)',          N'%',   N'Đa lượng'),
    ('TP002', N'Lân (P2O5)',       N'%',   N'Đa lượng'),
    ('TP003', N'Kali (K2O)',       N'%',   N'Đa lượng'),
    ('TP004', N'Canxi (CaO)',      N'%',   N'Trung lượng'),
    ('TP005', N'Magie (MgO)',      N'%',   N'Trung lượng'),
    ('TP006', N'Kẽm (Zn)',         N'ppm', N'Vi lượng'),
    ('TP007', N'Bo (B)',           N'ppm', N'Vi lượng'),
    ('TP008', N'Chất hữu cơ',      N'%',   N'Hữu cơ')
) AS v (MATHANHPHAN, TENTHANHPHAN, DONVIHAMLUONG, LOAITHANHPHAN)
WHERE NOT EXISTS (SELECT 1 FROM THANHPHAN t WHERE t.MATHANHPHAN = v.MATHANHPHAN);

/* ---------- 4. CÔNG DỤNG ---------- */
INSERT INTO CONGDUNG (MACONGDUNG, TENCONGDUNG, MOTA)
SELECT v.MACONGDUNG, v.TENCONGDUNG, v.MOTA
FROM (VALUES
    ('CD001', N'Kích thích ra rễ',            N'Giúp cây ra rễ mới, phục hồi sau trồng hoặc sau ngập úng.'),
    ('CD002', N'Phát triển thân lá',          N'Giúp cây xanh lá, đẻ nhánh, sinh trưởng mạnh giai đoạn đầu.'),
    ('CD003', N'Kích thích ra hoa',           N'Hỗ trợ phân hóa mầm hoa, ra hoa đồng loạt.'),
    ('CD004', N'Chống rụng hoa, rụng trái',   N'Tăng khả năng đậu trái, hạn chế rụng hoa và trái non.'),
    ('CD005', N'Nuôi trái lớn',               N'Giúp trái lớn nhanh, chắc hạt, tăng năng suất.'),
    ('CD006', N'Tăng chất lượng nông sản',    N'Cải thiện màu sắc, độ ngọt, mẫu mã sản phẩm.'),
    ('CD007', N'Cải tạo đất',                 N'Tăng độ tơi xốp, giữ ẩm, cân bằng độ pH của đất.'),
    ('CD008', N'Tăng sức đề kháng',           N'Giúp cây cứng cáp, chống chịu sâu bệnh và thời tiết bất lợi.')
) AS v (MACONGDUNG, TENCONGDUNG, MOTA)
WHERE NOT EXISTS (SELECT 1 FROM CONGDUNG t WHERE t.MACONGDUNG = v.MACONGDUNG);

/* ---------- 5. NHÓM CÂY TRỒNG ---------- */
INSERT INTO NHOMCAYTRONG (MANHOMCAY, TENNHOMCAY, MOTA)
SELECT v.MANHOMCAY, v.TENNHOMCAY, v.MOTA
FROM (VALUES
    ('NC001', N'Cây lúa',                       N'Lúa nước các vụ Đông Xuân, Hè Thu, Thu Đông.'),
    ('NC002', N'Cây ăn trái',                   N'Sầu riêng, xoài, bưởi, cam, chôm chôm...'),
    ('NC003', N'Cây công nghiệp lâu năm',       N'Cà phê, hồ tiêu, điều, cao su...'),
    ('NC004', N'Cây công nghiệp ngắn ngày',     N'Mía, bắp, khoai mì, đậu phộng...'),
    ('NC005', N'Rau màu',                       N'Rau ăn lá, rau ăn quả, dưa leo, ớt, cà chua...'),
    ('NC006', N'Cây dừa',                       N'Dừa ta, dừa xiêm, dừa sáp – cây chủ lực ở Trà Vinh, Bến Tre.'),
    ('NC007', N'Hoa kiểng',                     N'Mai, cúc, lan, hoa hồng và cây cảnh.')
) AS v (MANHOMCAY, TENNHOMCAY, MOTA)
WHERE NOT EXISTS (SELECT 1 FROM NHOMCAYTRONG t WHERE t.MANHOMCAY = v.MANHOMCAY);

/* ================= PHẦN TIẾN ĐỘ 3: SẢN PHẨM ================= */

/* ---------- 6. SẢN PHẨM ---------- */
-- HINHANH chỉ là TÊN FILE; file ảnh nằm sẵn trong VatTuNongNghiep/wwwroot/images/sanpham/
INSERT INTO SANPHAM (MASP, MANHOM, MATHUONGHIEU, TENSP, DONVITINH, SOLUONGTON, GIABAN, HINHANH, MOTA, HUONGDANSUDUNG)
SELECT v.MASP, v.MANHOM, v.MATHUONGHIEU, v.TENSP, v.DONVITINH, v.SOLUONGTON, v.GIABAN, v.HINHANH, v.MOTA, v.HUONGDANSUDUNG
FROM (VALUES
    ('SP001', 'NH004', 'TH003', N'Phân bón NPK Đầu Trâu 20-20-15', N'Bao 50kg', 50, 1050000, 'SP001_1fe114a8.webp',
     N'Phân NPK cao cấp tỷ lệ 20-20-15 bổ sung trung vi lượng (TE), hạt đồng đều, dễ tan, cân đối đạm – lân – kali, phù hợp nhiều loại cây trồng.',
     N'Lúa: bón thúc đẻ nhánh 7–10 ngày sau sạ và 18–22 ngày sau sạ, 100–150 kg/ha mỗi lần. Rau màu: 20–30 kg/1.000 m², chia 2–3 lần, cách nhau 10–15 ngày. Cây ăn trái: 0,5–1 kg/gốc/lần, 3–4 lần/năm, rải quanh tán rồi tưới nước. Bảo quản nơi khô ráo, tránh ánh nắng trực tiếp.'),
    ('SP002', 'NH001', 'TH001', N'Phân Urê Phú Mỹ', N'Bao 50kg', 80, 580000, 'SP002_91f77313.webp',
     N'Phân đạm Urê hạt trong, hàm lượng đạm (N) 46,3%, tan nhanh, giúp cây xanh lá, đẻ nhánh mạnh, phát triển thân lá.',
     N'Lúa: bón thúc 7–10 ngày và 18–22 ngày sau sạ, 50–70 kg/ha mỗi lần. Rau màu: 10–15 kg/1.000 m², hòa nước tưới hoặc rải gốc. Cây ăn trái: 0,2–0,5 kg/gốc/lần. Không bón khi trời mưa to hoặc nắng gắt; bón xong nên tưới nước để hạn chế thất thoát đạm.'),
    ('SP003', 'NH002', 'TH005', N'Phân Super Lân Lâm Thao', N'Bao 50kg', 60, 250000, 'SP003_c53ea008.jpg',
     N'Phân lân super chứa 16–16,5% P2O5 hữu hiệu, bổ sung canxi và lưu huỳnh, giúp cây ra rễ mạnh, cứng cây, ra hoa tập trung.',
     N'Dùng bón lót là chính. Lúa: 300–400 kg/ha bón lót trước khi sạ cấy. Rau màu: 30–50 kg/1.000 m² trộn đều vào đất khi làm luống. Cây ăn trái: 1–2 kg/gốc/năm, bón theo rãnh quanh tán sau thu hoạch. Nên trộn cùng phân hữu cơ để tăng hiệu quả.'),
    ('SP004', 'NH003', 'TH002', N'Phân Kali Clorua Cà Mau', N'Bao 50kg', 40, 650000, 'SP004_fce44141.jpg',
     N'Phân kali (KCl) hàm lượng K2O 60%, giúp cây cứng cáp, nuôi trái, tăng độ ngọt và màu sắc nông sản, hạn chế đổ ngã.',
     N'Lúa: bón thúc đòng 40–45 ngày sau sạ, 50–80 kg/ha. Cây ăn trái: 0,3–0,5 kg/gốc/lần giai đoạn nuôi trái, 2–3 lần/vụ. Rau ăn củ: 10–15 kg/1.000 m². Không bón quá liều cho cây mẫn cảm với clo như thuốc lá, khoai tây.'),
    ('SP005', 'NH005', 'TH007', N'Phân hữu cơ Con Cò', N'Bao 25kg', 50, 180000, 'SP005_2437a69a.jpg',
     N'Phân hữu cơ từ nguồn nguyên liệu tự nhiên đã ủ hoai, chất hữu cơ trên 20%, giúp cải tạo đất tơi xốp, giữ ẩm, tăng hiệu quả phân hóa học.',
     N'Rau màu: 100–200 kg/1.000 m², bón lót khi làm đất. Cây ăn trái: 3–5 kg/gốc/lần, 2 lần/năm (đầu và cuối mùa mưa), rải quanh tán, lấp đất nhẹ rồi tưới. Cây kiểng, chậu: trộn 20–30% vào giá thể. Dùng được cho mọi loại đất và cây trồng.'),
    ('SP006', 'NH006', 'TH006', N'Phân hữu cơ vi sinh Văn Điển', N'Bao 25kg', 70, 150000, 'SP006_2c5eb8e0.jpg',
     N'Chứa vi sinh vật có ích phân giải lân, cố định đạm cùng chất hữu cơ, giúp phục hồi đất bạc màu, hạn chế nấm bệnh vùng rễ.',
     N'Bón lót trước khi trồng là tốt nhất. Lúa: 500–800 kg/ha. Rau màu: 50–80 kg/1.000 m². Cây ăn trái: 2–3 kg/gốc/lần, 2–3 lần/năm. Không trộn chung với vôi hoặc thuốc diệt nấm. Bảo quản nơi khô mát, dùng hết trong 6 tháng để vi sinh còn hiệu quả.'),
    ('SP007', 'NH007', 'TH003', N'Phân bón lá Đầu Trâu 009', N'Gói 500g', 120, 45000, 'SP007_0d18c40f.webp',
     N'Phân bón lá cao cấp chứa NPK cùng trung vi lượng dạng chelate, cây hấp thu nhanh qua lá, giúp đâm chồi, ra hoa và nuôi trái.',
     N'Pha 20–30 ml cho bình 16 lít nước. Cây ăn trái: phun trước ra hoa 1 lần và khi hoa nở khoảng 30% thêm 1 lần. Rau màu, lúa: phun 1–2 lần giai đoạn trước trổ. Lắc đều chai trước khi dùng, không phun quá liều vì thừa Bo gây cháy lá.'),
    ('SP008', 'NH008', 'TH008', N'Phân trung vi lượng', N'Chai 1 lít', 30, 280000, 'SP008_a4c2d0b5.webp',
     N'Phân bón lá dạng lỏng bổ sung Bo (B) hàm lượng cao, giúp tăng thụ phấn, đậu trái, hạn chế rụng hoa, rụng trái non và nứt trái.',
     N'Pha 20–30 ml cho bình 16 lít nước. Cây ăn trái: phun trước ra hoa 1 lần và khi hoa nở khoảng 30% thêm 1 lần. Rau màu, lúa: phun 1–2 lần giai đoạn trước trổ. Lắc đều chai trước khi dùng, không phun quá liều vì thừa Bo gây cháy lá.')
) AS v (MASP, MANHOM, MATHUONGHIEU, TENSP, DONVITINH, SOLUONGTON, GIABAN, HINHANH, MOTA, HUONGDANSUDUNG)
WHERE NOT EXISTS (SELECT 1 FROM SANPHAM t WHERE t.MASP = v.MASP);

/* ---------- 7. THÀNH PHẦN CỦA SẢN PHẨM (CO_THANH_PHAN) ---------- */
-- HAMLUONG decimal(5,2): tối đa 999.99; đơn vị lấy theo THANHPHAN.DONVIHAMLUONG (% hoặc ppm)
INSERT INTO CO_THANH_PHAN (MASP, MATHANHPHAN, HAMLUONG)
SELECT v.MASP, v.MATHANHPHAN, v.HAMLUONG
FROM (VALUES
    ('SP001', 'TP001', 20.00), ('SP001', 'TP002', 20.00), ('SP001', 'TP003', 15.00),   -- NPK 20-20-15
    ('SP002', 'TP001', 46.30),                                                          -- Urê: N 46,3%
    ('SP003', 'TP002', 16.50), ('SP003', 'TP004', 20.00),                               -- Super lân + canxi
    ('SP004', 'TP003', 60.00),                                                          -- KCl: K2O 60%
    ('SP005', 'TP008', 22.00), ('SP005', 'TP001', 2.00), ('SP005', 'TP002', 1.00), ('SP005', 'TP003', 1.00),
    ('SP006', 'TP008', 15.00), ('SP006', 'TP002', 1.50),
    ('SP007', 'TP001', 30.00), ('SP007', 'TP002', 10.00), ('SP007', 'TP003', 10.00),
    ('SP007', 'TP006', 500.00), ('SP007', 'TP007', 300.00),                             -- Zn, B tính ppm
    ('SP008', 'TP004', 5.00), ('SP008', 'TP005', 3.00), ('SP008', 'TP006', 800.00), ('SP008', 'TP007', 900.00)
) AS v (MASP, MATHANHPHAN, HAMLUONG)
WHERE NOT EXISTS (SELECT 1 FROM CO_THANH_PHAN t WHERE t.MASP = v.MASP AND t.MATHANHPHAN = v.MATHANHPHAN);

/* ---------- 8. CÔNG DỤNG CỦA SẢN PHẨM (CO_CONG_DUNG) ---------- */
INSERT INTO CO_CONG_DUNG (MASP, MACONGDUNG)
SELECT v.MASP, v.MACONGDUNG
FROM (VALUES
    ('SP001', 'CD002'), ('SP001', 'CD005'), ('SP001', 'CD008'),
    ('SP002', 'CD002'),
    ('SP003', 'CD001'), ('SP003', 'CD003'),
    ('SP004', 'CD005'), ('SP004', 'CD006'), ('SP004', 'CD008'),
    ('SP005', 'CD007'), ('SP005', 'CD001'),
    ('SP006', 'CD007'), ('SP006', 'CD008'),
    ('SP007', 'CD002'), ('SP007', 'CD003'), ('SP007', 'CD005'),
    ('SP008', 'CD003'), ('SP008', 'CD004')
) AS v (MASP, MACONGDUNG)
WHERE NOT EXISTS (SELECT 1 FROM CO_CONG_DUNG t WHERE t.MASP = v.MASP AND t.MACONGDUNG = v.MACONGDUNG);

/* ---------- 9. HƯỚNG DẪN BÓN THEO NHÓM CÂY (AP_DUNG_CHO) ---------- */
-- Mỗi (sản phẩm, nhóm cây) 1 dòng; THOIGIANBON ≤ 100 ký tự; KHOILUONGBON decimal(8,2)
INSERT INTO AP_DUNG_CHO (MANHOMCAY, MASP, THOIGIANBON, KHOILUONGBON, DONVIKHOILUONG)
SELECT v.MANHOMCAY, v.MASP, v.THOIGIANBON, v.KHOILUONGBON, v.DONVIKHOILUONG
FROM (VALUES
    ('NC001', 'SP001', N'Thúc đẻ nhánh 7–10 và 18–22 ngày sau sạ',      100.00, N'kg/ha'),
    ('NC002', 'SP001', N'Nuôi trái, 3–4 lần/năm, rải quanh tán',          0.50, N'kg/gốc'),
    ('NC005', 'SP001', N'Bón thúc 2–3 lần, cách nhau 10–15 ngày',        25.00, N'kg/1.000 m²'),
    ('NC001', 'SP002', N'Thúc 7–10 và 18–22 ngày sau sạ',                60.00, N'kg/ha'),
    ('NC002', 'SP002', N'Sau thu hoạch, giai đoạn ra đọt non',            0.30, N'kg/gốc'),
    ('NC005', 'SP002', N'Bón thúc, hòa nước tưới hoặc rải gốc',          12.00, N'kg/1.000 m²'),
    ('NC001', 'SP003', N'Bón lót trước khi sạ cấy',                     350.00, N'kg/ha'),
    ('NC002', 'SP003', N'Sau thu hoạch, bón theo rãnh quanh tán',         1.50, N'kg/gốc'),
    ('NC005', 'SP003', N'Bón lót khi làm luống',                         40.00, N'kg/1.000 m²'),
    ('NC001', 'SP004', N'Thúc đòng 40–45 ngày sau sạ',                   60.00, N'kg/ha'),
    ('NC002', 'SP004', N'Nuôi trái, 2–3 lần/vụ',                          0.40, N'kg/gốc'),
    ('NC006', 'SP004', N'2 lần/năm, đầu và cuối mùa mưa',                 1.00, N'kg/gốc'),
    ('NC002', 'SP005', N'Đầu và cuối mùa mưa, rải quanh tán',             4.00, N'kg/gốc'),
    ('NC005', 'SP005', N'Bón lót khi làm đất',                          150.00, N'kg/1.000 m²'),
    ('NC007', 'SP005', N'Trộn 20–30% vào giá thể khi trồng',              0.50, N'kg/chậu'),
    ('NC001', 'SP006', N'Bón lót trước khi gieo sạ',                    600.00, N'kg/ha'),
    ('NC003', 'SP006', N'2–3 lần/năm, rải quanh gốc',                     2.50, N'kg/gốc'),
    ('NC005', 'SP006', N'Bón lót trước khi trồng',                       60.00, N'kg/1.000 m²'),
    ('NC001', 'SP007', N'Phun 1–2 lần giai đoạn trước trổ',              25.00, N'ml/bình 16 lít'),
    ('NC002', 'SP007', N'Phun trước ra hoa và khi hoa nở khoảng 30%',    25.00, N'ml/bình 16 lít'),
    ('NC005', 'SP007', N'Phun 1–2 lần giai đoạn sinh trưởng',            25.00, N'ml/bình 16 lít'),
    ('NC002', 'SP008', N'Phun trước ra hoa và khi hoa nở khoảng 30%',    25.00, N'ml/bình 16 lít'),
    ('NC007', 'SP008', N'Phun trước khi ra nụ',                          20.00, N'ml/bình 16 lít')
) AS v (MANHOMCAY, MASP, THOIGIANBON, KHOILUONGBON, DONVIKHOILUONG)
WHERE NOT EXISTS (SELECT 1 FROM AP_DUNG_CHO t WHERE t.MASP = v.MASP AND t.MANHOMCAY = v.MANHOMCAY);

/* ---------- 10. ĐƠN VỊ VẬN CHUYỂN ---------- */
-- SDT là số tổng đài chăm sóc khách hàng của hãng
INSERT INTO DONVIVANCHUYEN (MADVVC, TENDVVC, SDT)
SELECT v.MADVVC, v.TENDVVC, v.SDT
FROM (VALUES
    ('VC001', N'Giao Hàng Nhanh (GHN)',      '1900636677'),
    ('VC002', N'Viettel Post',               '19008095'),
    ('VC003', N'Bưu điện Việt Nam (VNPost)', '1900545481'),
    ('VC004', N'J&T Express',                '19001088'),
    ('VC005', N'Giao Hàng Tiết Kiệm (GHTK)', '19006092')
) AS v (MADVVC, TENDVVC, SDT)
WHERE NOT EXISTS (SELECT 1 FROM DONVIVANCHUYEN t WHERE t.MADVVC = v.MADVVC);

COMMIT TRANSACTION;
GO

/* ---------- Kiểm tra số dòng mỗi bảng ---------- */
SELECT N'NHOMSANPHAM'  AS Bang, COUNT(*) AS SoDong FROM NHOMSANPHAM
UNION ALL SELECT N'THUONGHIEU',   COUNT(*) FROM THUONGHIEU
UNION ALL SELECT N'THANHPHAN',    COUNT(*) FROM THANHPHAN
UNION ALL SELECT N'CONGDUNG',     COUNT(*) FROM CONGDUNG
UNION ALL SELECT N'NHOMCAYTRONG', COUNT(*) FROM NHOMCAYTRONG
UNION ALL SELECT N'SANPHAM',      COUNT(*) FROM SANPHAM
UNION ALL SELECT N'CO_THANH_PHAN',COUNT(*) FROM CO_THANH_PHAN
UNION ALL SELECT N'CO_CONG_DUNG', COUNT(*) FROM CO_CONG_DUNG
UNION ALL SELECT N'AP_DUNG_CHO',  COUNT(*) FROM AP_DUNG_CHO
UNION ALL SELECT N'DONVIVANCHUYEN', COUNT(*) FROM DONVIVANCHUYEN;
GO

/* =====================================================================
   (TÙY CHỌN) XÓA DỮ LIỆU MẪU trước khi nhập dữ liệu thật.
   Bỏ dấu chú thích rồi chạy riêng đoạn này. Xóa bảng con trước, bảng cha sau.
   Sản phẩm đã có trong đơn hàng / phiếu nhập thì không xóa được (lỗi khóa ngoại).
   =====================================================================
DELETE FROM DONVIVANCHUYEN WHERE MADVVC IN ('VC001','VC002','VC003','VC004','VC005');
DELETE FROM AP_DUNG_CHO   WHERE MASP IN ('SP001','SP002','SP003','SP004','SP005','SP006','SP007','SP008');
DELETE FROM CO_CONG_DUNG  WHERE MASP IN ('SP001','SP002','SP003','SP004','SP005','SP006','SP007','SP008');
DELETE FROM CO_THANH_PHAN WHERE MASP IN ('SP001','SP002','SP003','SP004','SP005','SP006','SP007','SP008');
DELETE FROM SANPHAM       WHERE MASP IN ('SP001','SP002','SP003','SP004','SP005','SP006','SP007','SP008');
DELETE FROM NHOMCAYTRONG WHERE MANHOMCAY    IN ('NC001','NC002','NC003','NC004','NC005','NC006','NC007');
DELETE FROM CONGDUNG     WHERE MACONGDUNG   IN ('CD001','CD002','CD003','CD004','CD005','CD006','CD007','CD008');
DELETE FROM THANHPHAN    WHERE MATHANHPHAN  IN ('TP001','TP002','TP003','TP004','TP005','TP006','TP007','TP008');
DELETE FROM THUONGHIEU   WHERE MATHUONGHIEU IN ('TH001','TH002','TH003','TH004','TH005','TH006','TH007','TH008');
DELETE FROM NHOMSANPHAM  WHERE MANHOM       IN ('NH001','NH002','NH003','NH004','NH005','NH006','NH007','NH008');
*/
