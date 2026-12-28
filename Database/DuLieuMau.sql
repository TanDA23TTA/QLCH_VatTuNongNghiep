/* =====================================================================
   DỮ LIỆU MẪU – QL_VatTuNongNghiep
   - Tiến độ 2: NHOMSANPHAM, THUONGHIEU, THANHPHAN, CONGDUNG, NHOMCAYTRONG
   - Tiến độ 3: SANPHAM (32 SP, ảnh có sẵn trong wwwroot/images/sanpham),
                CO_THANH_PHAN, CO_CONG_DUNG, AP_DUNG_CHO
   - Tiến độ 4: DONVIVANCHUYEN; tài khoản admin + 5 khách hàng; nhà cung cấp, phiếu nhập;
                đơn hàng 01/2025 – 12/2026 kèm giao hàng, hành trình (để có số liệu báo cáo)
   - Chạy lại nhiều lần vẫn an toàn: dòng nào đã có khóa chính thì bỏ qua (NOT EXISTS),
     KHÔNG ghi đè dữ liệu đã sửa trên web.
   - Quy ước mã: NH = nhóm SP, TH = thương hiệu, TP = thành phần,
                 CD = công dụng, NC = nhóm cây trồng, SP = sản phẩm,
                 VC = đơn vị vận chuyển.
   - Dữ liệu bán hàng / nhập hàng mẫu dùng mã từ 101 (KH101, DH101, GH101, CC101, PN101...)
     để không trùng dữ liệu đã nhập thử trên web (KH001, DH001...). Mã mới tạo trên web
     sẽ tiếp tục sau số lớn nhất (vd DH186).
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
    ('TH008', N'Yara',                    N'Na Uy',    N'Oslo, Na Uy'),
    ('TH009', N'Đồng Gia Trang',          N'Việt Nam', NULL),
    ('TH010', N'An Phát Nông',            N'Việt Nam', NULL),
    ('TH011', N'Hợp Trí',                 N'Việt Nam', NULL)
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
    ('SP006', 'NH006', 'TH005', N'Phân hữu cơ khoáng vi sinh Lâm Thao 3-5-2+2S+TE', N'Bao 25kg', 70, 150000, 'SP006_67968eb6.jpg',
     N'Chứa vi sinh vật có ích phân giải lân, cố định đạm cùng chất hữu cơ, giúp phục hồi đất bạc màu, hạn chế nấm bệnh vùng rễ.',
     N'Bón lót trước khi trồng là tốt nhất. Lúa: 500–800 kg/ha. Rau màu: 50–80 kg/1.000 m². Cây ăn trái: 2–3 kg/gốc/lần, 2–3 lần/năm. Không trộn chung với vôi hoặc thuốc diệt nấm. Bảo quản nơi khô mát, dùng hết trong 6 tháng để vi sinh còn hiệu quả.'),
    ('SP007', 'NH007', 'TH003', N'Phân bón lá Đầu Trâu 009', N'Gói 500g', 120, 45000, 'SP007_0d18c40f.webp',
     N'Phân bón lá cao cấp chứa NPK cùng trung vi lượng dạng chelate, cây hấp thu nhanh qua lá, giúp đâm chồi, ra hoa và nuôi trái.',
     N'Pha 20–30 ml cho bình 16 lít nước. Cây ăn trái: phun trước ra hoa 1 lần và khi hoa nở khoảng 30% thêm 1 lần. Rau màu, lúa: phun 1–2 lần giai đoạn trước trổ. Lắc đều chai trước khi dùng, không phun quá liều vì thừa Bo gây cháy lá.'),
    ('SP008', 'NH008', 'TH008', N'Phân trung vi lượng', N'Chai 1 lít', 30, 280000, 'SP008_a4c2d0b5.webp',
     N'Phân bón lá dạng lỏng bổ sung Bo (B) hàm lượng cao, giúp tăng thụ phấn, đậu trái, hạn chế rụng hoa, rụng trái non và nứt trái.',
     N'Pha 20–30 ml cho bình 16 lít nước. Cây ăn trái: phun trước ra hoa 1 lần và khi hoa nở khoảng 30% thêm 1 lần. Rau màu, lúa: phun 1–2 lần giai đoạn trước trổ. Lắc đều chai trước khi dùng, không phun quá liều vì thừa Bo gây cháy lá.'),
    ('SP009', 'NH001', 'TH001', N'Phân đạm SA Phú Mỹ', N'Bao 50kg', 60, 380000, 'SP009_eb128ab8.jpg',
     N'Phân amoni sunphat (SA) dạng tinh thể, chứa 21% đạm và lưu huỳnh, phù hợp đất thiếu lưu huỳnh, cây lúa, mía, rau màu.',
     N'Lúa: bón thúc đẻ nhánh 40–60 kg/ha mỗi lần, 2 lần/vụ. Mía, bắp: 100–150 kg/ha chia 2 lần bón thúc. Rau màu: 10–15 kg/1.000 m², hòa nước tưới. Không trộn với vôi hoặc phân có tính kiềm. Bảo quản nơi khô ráo, buộc kín miệng bao.'),
    ('SP010', 'NH001', 'TH002', N'Phân Urê Cà Mau hạt đục', N'Bao 50kg', 90, 590000, 'SP010_af82a91d.jpg',
     N'Urê hạt đục cỡ lớn, đạm 46,3%, tan chậm hơn urê hạt trong nên ít thất thoát, thích hợp rải bằng tay hoặc máy trên ruộng lúa.',
     N'Lúa: bón thúc 7–10 ngày và 18–22 ngày sau sạ, 50–70 kg/ha mỗi lần; bón đón đòng 30–40 kg/ha. Mía, bắp: 150–200 kg/ha chia 2–3 lần. Cây công nghiệp lâu năm: 0,3–0,5 kg/gốc/lần, 3 lần/năm. Bón khi ruộng có nước mỏng, không bón lúc mưa to.'),
    ('SP011', 'NH001', 'TH003', N'Phân Urê Đầu Trâu 46A+', N'Bao 50kg', 8, 650000, 'SP011_502f055f.jpg',
     N'Urê có phụ gia giữ đạm giúp giảm bay hơi, cây hấp thu đạm lâu hơn, tiết kiệm 20–30% lượng phân so với urê thường.',
     N'Lúa: bón thúc 2 lần, mỗi lần 40–50 kg/ha (ít hơn urê thường). Rau màu: 8–10 kg/1.000 m², rải gốc rồi tưới nước. Cây ăn trái: 0,2–0,4 kg/gốc/lần, 3–4 lần/năm. Bón xong nên tưới nước hoặc lấp đất để đạt hiệu quả cao.'),
    ('SP012', 'NH002', 'TH006', N'Phân lân nung chảy Văn Điển', N'Bao 50kg', 45, 230000, 'SP012_83bd1c4c.jpg',
     N'Phân lân nung chảy chứa lân, canxi, magie và silic, ít tan trong nước nên không bị rửa trôi, rất hợp đất chua, đất phèn.',
     N'Dùng bón lót là chính. Lúa: 300–400 kg/ha trước khi sạ cấy. Cây công nghiệp lâu năm: 1–2 kg/gốc/năm, bón theo rãnh quanh tán đầu mùa mưa. Cây ăn trái: 1–1,5 kg/gốc sau thu hoạch. Có thể trộn với phân chuồng ủ hoai để bón lót.'),
    ('SP013', 'NH002', 'TH004', N'Phân Supe Lân Long Thành-New dạng hạt', N'Bao 50kg', 0, 240000, 'SP013_904a7e6a.jpg',
     N'Super lân dạng hạt, lân hữu hiệu 16%, ít bụi, dễ bón; bổ sung canxi giúp ra rễ, cứng cây, ra hoa tập trung.',
     N'Bón lót là chính. Lúa: 250–350 kg/ha. Rau màu: 30–40 kg/1.000 m², trộn đều vào đất khi lên luống. Cây ăn trái: 1 kg/gốc/năm. Không trộn chung với vôi; nên bón vôi trước 7–10 ngày rồi mới bón lân.'),
    ('SP014', 'NH002', 'TH004', N'Phân DAP 18-46 Miền Nam', N'Bao 50kg', 35, 1050000, 'SP014_0a399361.jpg',
     N'Phân DAP (diamoni phốt phát) chứa 18% đạm và 46% lân, tan tốt, giúp cây ra rễ mạnh, đẻ nhánh khỏe và phân hóa mầm hoa.',
     N'Lúa: bón lót hoặc thúc lần 1, 50–80 kg/ha. Rau màu: 10–15 kg/1.000 m² bón lót. Cây ăn trái: 0,3–0,5 kg/gốc giai đoạn chuẩn bị ra hoa. Cây công nghiệp lâu năm: 0,3 kg/gốc đầu mùa mưa. Không bón sát gốc, cách gốc 10–15 cm.'),
    ('SP015', 'NH003', 'TH001', N'Phân Kali Phú Mỹ (KCl)', N'Bao 50kg', 55, 640000, 'SP015_25c3ede7.jpg',
     N'Kali clorua dạng miểng màu đỏ, chứa 61% K2O, giúp cứng cây, chắc hạt, trái lớn và tăng khả năng chống đổ ngã.',
     N'Lúa: 50 kg/ha khi bón thúc lần 2 và 50 kg/ha khi đón đòng. Cây ăn trái: 0,5–1 kg/gốc giai đoạn nuôi trái, chia 2–3 lần. Mía, khoai mì: 100–150 kg/ha. Không dùng cho cây kỵ clo như thuốc lá; đất mặn nên thay bằng kali sunphat.'),
    ('SP016', 'NH003', 'TH007', N'Phân Kali Sunphat Baconco', N'Bao 25kg', 25, 520000, 'SP016_39c0d6b3.jpg',
     N'Kali sunphat (SOP) chứa 50% K2O và lưu huỳnh, không chứa clo, phù hợp cây ăn trái, rau màu và đất nhiễm mặn.',
     N'Cây ăn trái: 0,3–0,5 kg/gốc/lần giai đoạn nuôi trái và trước thu hoạch 30 ngày để trái ngọt, đẹp màu. Rau màu: 5–8 kg/1.000 m² khi cây ra hoa, đậu trái. Dừa: 1 kg/gốc/năm chia 2 lần. Có thể hòa nước tưới gốc.'),
    ('SP017', 'NH003', 'TH008', N'Phân Kali Nitrat Yara Krista K', N'Bao 25kg', 18, 950000, 'SP017_66805f69.jpg',
     N'Kali nitrat tan hoàn toàn trong nước, chứa 13% đạm nitrat và 46% K2O, dùng tưới nhỏ giọt hoặc phun lá giai đoạn nuôi trái.',
     N'Tưới gốc hoặc tưới nhỏ giọt: 2–3 kg/1.000 m² mỗi lần, 7–10 ngày/lần giai đoạn nuôi trái. Phun lá: 50–100 g/bình 16 lít. Cây ăn trái: 0,2–0,3 kg/gốc hòa nước tưới. Pha xong dùng ngay, không trộn với phân có canxi đậm đặc.'),
    ('SP018', 'NH004', 'TH001', N'Phân NPK Phú Mỹ 16-16-8+TE', N'Bao 50kg', 70, 820000, 'SP018_dc0dd43b.jpg',
     N'NPK tỷ lệ 16-16-8 bổ sung trung vi lượng (TE), hạt đều, dùng tốt cho lúa, rau màu và cây ăn trái giai đoạn sinh trưởng.',
     N'Lúa: bón thúc lần 1 và lần 2, mỗi lần 100–150 kg/ha. Rau màu: 20–25 kg/1.000 m², chia 2–3 lần. Cây ăn trái: 0,5–1 kg/gốc/lần, 3 lần/năm. Rải đều quanh tán, xới nhẹ lấp phân rồi tưới nước.'),
    ('SP019', 'NH004', 'TH008', N'Phân NPK YaraMila 16-16-16', N'Bao 50kg', 40, 1150000, 'SP019_a75111ea.jpg',
     N'NPK cân đối 16-16-16 dạng hạt đồng nhất, mỗi hạt đủ cả đạm, lân, kali, phân bố đều trên ruộng, thích hợp nhiều loại cây.',
     N'Cây ăn trái: 1–1,5 kg/gốc/lần, 3–4 lần/năm. Cà phê, hồ tiêu: 0,5–0,8 kg/gốc/lần đầu và giữa mùa mưa. Rau màu: 20–30 kg/1.000 m². Lúa: 150 kg/ha bón thúc. Rải phân khi đất đủ ẩm.'),
    ('SP020', 'NH004', 'TH006', N'Phân NPK Văn Điển 5-10-3', N'Bao 25kg', 6, 260000, 'SP020_164e445f.jpg',
     N'NPK 5-10-3 có thêm canxi và lưu huỳnh, chuyên dùng bón lót cho lúa, ngô, khoai và rau màu, giúp cây ra rễ khỏe từ đầu vụ.',
     N'Dùng bón lót. Lúa: 400–500 kg/ha trước khi cấy hoặc sạ. Bắp, khoai, đậu: 400–600 kg/ha. Rau màu: 40–50 kg/1.000 m² khi làm đất. Trộn đều với đất hoặc bón theo hàng rồi lấp đất.'),
    ('SP021', 'NH005', 'TH003', N'Phân hữu cơ khoáng Bình Điền', N'Bao 25kg', 50, 210000, 'SP021_cc26988a.png',
     N'Phân hữu cơ khoáng kết hợp chất hữu cơ với đạm, lân, kali, vừa nuôi cây vừa cải tạo đất, giúp đất tơi xốp và giữ ẩm tốt.',
     N'Cây ăn trái: 2–3 kg/gốc/lần, 2 lần/năm (sau thu hoạch và trước ra hoa). Cây công nghiệp lâu năm: 1–2 kg/gốc/năm. Rau màu: 100–150 kg/1.000 m² bón lót. Rải quanh tán, xới nhẹ cho phân lẫn vào đất rồi tưới.'),
    ('SP022', 'NH005', 'TH009', N'Phân trùn quế SFARM dạng viên', N'Túi 1kg', 80, 30000, 'SP022_2f7bcc8c.webp',
     N'Phân trùn quế 100% dạng viên, giàu chất hữu cơ và axit humic, không mùi hôi, không xót rễ, dùng được cho rau sạch, hoa kiểng và cây con.',
     N'Rau màu: trộn 1 phần phân với 3 phần đất khi trồng, hoặc bón thúc 50–100 kg/1.000 m². Cây ăn trái: 2–4 kg/gốc/lần. Cây trồng chậu: 100–200 g/chậu, 1 tháng/lần. Có thể dùng làm giá thể ươm cây con.'),
    ('SP023', 'NH005', 'TH001', N'Phân hữu cơ Phú Mỹ Organic 70', N'Bao 25kg', 0, 160000, 'SP023_c3d68f90.jpg',
     N'Phân hữu cơ làm từ phân gà lên men theo công nghệ Nhật Bản, hữu cơ 70%, giúp cải tạo đất bạc màu, tơi xốp, giữ ẩm, kích thích cây ra rễ và tăng hiệu quả của phân hóa học.',
     N'Cây ăn trái: 3–5 kg/gốc/lần, bón sau thu hoạch. Sầu riêng, bưởi: kết hợp với NPK để phục hồi cây. Rau màu: 150–200 kg/1.000 m² bón lót. Dừa: 5 kg/gốc/năm. Bón xong phủ rơm hoặc lá khô giữ ẩm.'),
    ('SP024', 'NH006', 'TH005', N'Phân vi sinh cố định đạm Lâm Thao', N'Bao 25kg', 40, 140000, 'SP024_710367bb.jpg',
     N'Chứa vi sinh vật cố định đạm từ không khí và phân giải lân khó tan, giúp giảm lượng phân hóa học, đất bớt chai cứng.',
     N'Lúa: bón lót 300–500 kg/ha. Rau màu, đậu: 30–50 kg/1.000 m² bón lót. Cây ăn trái: 1–2 kg/gốc/năm. Không trộn chung với vôi, thuốc trừ nấm; bón cách phân hóa học ít nhất 5–7 ngày. Bảo quản nơi râm mát.'),
    ('SP025', 'NH006', 'TH003', N'Phân vi sinh Trichoderma Bình Điền', N'Gói 1kg', 100, 65000, 'SP025_d6fb7a9a.webp',
     N'Chế phẩm nấm đối kháng Trichoderma giúp phân hủy xác bã hữu cơ, hạn chế nấm bệnh vùng rễ như thối rễ, chết nhanh, vàng lá.',
     N'Ủ phân chuồng: 1 kg cho 1 tấn phân, ủ 20–30 ngày. Cây ăn trái, hồ tiêu: trộn 50–100 g với phân hữu cơ bón quanh gốc. Rau màu: 1 kg/1.000 m² trộn phân lót. Không dùng chung với thuốc trừ nấm; bón khi đất đủ ẩm.'),
    ('SP026', 'NH006', 'TH004', N'Phân hữu cơ vi sinh Miền Nam', N'Bao 25kg', 9, 135000, 'SP026_89902bca.jpg',
     N'Phân hữu cơ vi sinh chứa vi sinh vật phân giải lân và xenlulo, bổ sung dinh dưỡng nhẹ, phục hồi đất bạc màu sau nhiều vụ.',
     N'Lúa: 300–400 kg/ha bón lót. Cây ăn trái: 2–3 kg/gốc/lần, 2 lần/năm. Dừa: 3 kg/gốc/năm. Rau màu: 80–100 kg/1.000 m². Bón vào đất ẩm, lấp đất sau khi bón; không phơi phân dưới nắng gắt.'),
    ('SP027', 'NH007', 'TH010', N'Phân bón lá APN 10-60-10', N'Gói 1kg', 90, 110000, 'SP027_bc8ba63f.webp',
     N'Phân bón lá giàu lân 10-60-10, tan hoàn toàn trong nước, kích thích phân hóa mầm hoa, ra hoa đồng loạt, hạn chế ra đọt non khi xử lý ra hoa.',
     N'Pha 30–40 g cho bình 16 lít, phun ướt đều hai mặt lá. Cây ăn trái: phun 2–3 lần, cách 7 ngày, giai đoạn chuẩn bị ra hoa. Hoa kiểng: phun trước khi ra nụ 15–20 ngày. Phun lúc sáng sớm hoặc chiều mát.'),
    ('SP028', 'NH007', 'TH011', N'Phân bón lá nuôi trái 7-5-44', N'Gói 500g', 75, 60000, 'SP028_78bcaa58.jpg',
     N'Phân bón lá giàu kali 7-5-44 giúp trái lớn nhanh, chắc ruột, tăng độ ngọt và màu sắc, dùng giai đoạn nuôi trái đến trước thu hoạch.',
     N'Pha 30–40 g cho bình 16 lít. Cây ăn trái: phun 3–4 lần, 10 ngày/lần từ khi trái bằng ngón tay đến trước thu hoạch 15 ngày. Rau ăn quả (dưa, ớt, cà chua): phun 7 ngày/lần khi trái non. Không phun lúc nắng gắt.'),
    ('SP029', 'NH007', 'TH008', N'Phân bón lá YaraVita Bud Booster', N'Gói 20g', 30, 25000, 'SP029_ddc616a8.jpg',
     N'Phân bón lá NPK 5-5-5 bổ sung magie, giàu kẽm (10%) và bo (5%), giúp phân hóa mầm hoa, tăng sức sống hạt phấn, đậu trái tốt.',
     N'Pha 1 gói 20 g cho bình 16 lít (liều tham khảo, làm theo hướng dẫn trên bao bì), phun ướt đều hai mặt lá. Cây ăn trái: phun trước ra hoa và khi hoa nhú. Rau màu: phun trước ra hoa. Lúa: phun trước trổ. Phun lúc sáng sớm hoặc chiều mát.'),
    ('SP030', 'NH008', 'TH008', N'Phân Canxi Nitrat Yara Calcinit', N'Bao 25kg', 22, 560000, 'SP030_12862d4e.jpg',
     N'Canxi nitrat tan hoàn toàn, cung cấp canxi dễ hấp thu và đạm nitrat, giúp chống nứt trái, thối đít trái, tăng độ cứng vỏ trái.',
     N'Cây ăn trái: 0,3–0,5 kg/gốc/lần, hòa nước tưới, 2–3 lần giai đoạn nuôi trái. Rau ăn quả (cà chua, ớt, dưa): 3–5 kg/1.000 m², tưới 10 ngày/lần. Phun lá: 50 g/bình 16 lít. Không trộn với phân chứa lân hoặc sunphat đậm đặc.'),
    ('SP031', 'NH008', 'TH008', N'Phân Magie Sunphat Yara Krista MgS', N'Bao 25kg', 35, 280000, 'SP031_dc43ccb0.jpg',
     N'Magie sunphat cung cấp magie và lưu huỳnh, giúp lá xanh đậm, quang hợp tốt, khắc phục hiện tượng vàng lá gân xanh.',
     N'Cây ăn trái, cà phê, hồ tiêu: 0,2–0,3 kg/gốc/lần, 2 lần/năm. Lúa: 30–50 kg/ha bón cùng phân thúc. Phun lá: 50–100 g/bình 16 lít khi cây vàng lá. Dừa: 0,5 kg/gốc/năm.'),
    ('SP032', 'NH008', 'TH003', N'Phân vi lượng Bo – Kẽm Đầu Trâu', N'Chai 500ml', 60, 75000, 'SP032_ee3333de.webp',
     N'Phân vi lượng dạng lỏng chứa Bo và Kẽm chelate, giúp hạt phấn khỏe, đậu trái tốt, hạn chế lá nhỏ, trái méo và rụng trái non.',
     N'Pha 15–20 ml cho bình 16 lít. Cây ăn trái: phun trước ra hoa và sau khi đậu trái. Lúa: phun giai đoạn làm đòng. Rau màu: phun 1–2 lần khi ra hoa. Không phun quá liều vì thừa Bo gây cháy mép lá.')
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
    ('SP006', 'TP001', 3.00), ('SP006', 'TP002', 5.00), ('SP006', 'TP003', 2.00), ('SP006', 'TP008', 15.00),
    ('SP007', 'TP001', 30.00), ('SP007', 'TP002', 10.00), ('SP007', 'TP003', 10.00),
    ('SP007', 'TP006', 500.00), ('SP007', 'TP007', 300.00),                             -- Zn, B tính ppm
    ('SP008', 'TP004', 5.00), ('SP008', 'TP005', 3.00), ('SP008', 'TP006', 800.00), ('SP008', 'TP007', 900.00),
    ('SP009', 'TP001', 21.00),
    ('SP010', 'TP001', 46.30),
    ('SP011', 'TP001', 46.00),
    ('SP012', 'TP002', 16.00), ('SP012', 'TP004', 28.00), ('SP012', 'TP005', 15.00),
    ('SP013', 'TP002', 16.00), ('SP013', 'TP004', 18.00),
    ('SP014', 'TP001', 18.00), ('SP014', 'TP002', 46.00),
    ('SP015', 'TP003', 61.00),
    ('SP016', 'TP003', 50.00),
    ('SP017', 'TP001', 13.00), ('SP017', 'TP003', 46.00),
    ('SP018', 'TP001', 16.00), ('SP018', 'TP002', 16.00), ('SP018', 'TP003', 8.00), ('SP018', 'TP006', 200.00), ('SP018', 'TP007', 100.00),
    ('SP019', 'TP001', 16.00), ('SP019', 'TP002', 16.00), ('SP019', 'TP003', 16.00),
    ('SP020', 'TP001', 5.00), ('SP020', 'TP002', 10.00), ('SP020', 'TP003', 3.00), ('SP020', 'TP004', 6.00), ('SP020', 'TP005', 1.00),
    ('SP021', 'TP008', 15.00), ('SP021', 'TP001', 3.00), ('SP021', 'TP002', 2.00), ('SP021', 'TP003', 2.00),
    ('SP022', 'TP008', 35.00), ('SP022', 'TP001', 1.50), ('SP022', 'TP002', 1.00), ('SP022', 'TP003', 1.00),
    ('SP023', 'TP008', 70.00), ('SP023', 'TP001', 3.00), ('SP023', 'TP002', 2.00), ('SP023', 'TP003', 2.00),
    ('SP024', 'TP008', 15.00), ('SP024', 'TP002', 1.00),
    ('SP025', 'TP008', 20.00),
    ('SP026', 'TP008', 20.00), ('SP026', 'TP001', 1.00), ('SP026', 'TP002', 1.00), ('SP026', 'TP003', 1.00),
    ('SP027', 'TP001', 10.00), ('SP027', 'TP002', 60.00), ('SP027', 'TP003', 10.00),
    ('SP028', 'TP001', 7.00), ('SP028', 'TP002', 5.00), ('SP028', 'TP003', 44.00),
    ('SP029', 'TP001', 5.00), ('SP029', 'TP002', 5.00), ('SP029', 'TP003', 5.00), ('SP029', 'TP005', 1.00),
    ('SP030', 'TP001', 15.50), ('SP030', 'TP004', 26.50),
    ('SP031', 'TP005', 16.00),
    ('SP032', 'TP006', 900.00), ('SP032', 'TP007', 950.00)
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
    ('SP008', 'CD003'), ('SP008', 'CD004'),
    ('SP009', 'CD002'), ('SP009', 'CD008'),
    ('SP010', 'CD002'),
    ('SP011', 'CD002'), ('SP011', 'CD008'),
    ('SP012', 'CD001'), ('SP012', 'CD007'),
    ('SP013', 'CD001'), ('SP013', 'CD003'),
    ('SP014', 'CD001'), ('SP014', 'CD002'), ('SP014', 'CD003'),
    ('SP015', 'CD005'), ('SP015', 'CD008'),
    ('SP016', 'CD005'), ('SP016', 'CD006'),
    ('SP017', 'CD005'), ('SP017', 'CD006'), ('SP017', 'CD004'),
    ('SP018', 'CD002'), ('SP018', 'CD005'),
    ('SP019', 'CD002'), ('SP019', 'CD005'), ('SP019', 'CD006'),
    ('SP020', 'CD001'), ('SP020', 'CD007'),
    ('SP021', 'CD007'), ('SP021', 'CD001'),
    ('SP022', 'CD007'), ('SP022', 'CD002'),
    ('SP023', 'CD007'), ('SP023', 'CD005'),
    ('SP024', 'CD007'), ('SP024', 'CD002'), ('SP024', 'CD008'),
    ('SP025', 'CD007'), ('SP025', 'CD008'), ('SP025', 'CD001'),
    ('SP026', 'CD007'), ('SP026', 'CD001'),
    ('SP027', 'CD003'), ('SP027', 'CD004'),
    ('SP028', 'CD005'), ('SP028', 'CD006'),
    ('SP029', 'CD003'), ('SP029', 'CD004'),
    ('SP030', 'CD004'), ('SP030', 'CD006'), ('SP030', 'CD008'),
    ('SP031', 'CD008'), ('SP031', 'CD002'),
    ('SP032', 'CD003'), ('SP032', 'CD004')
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
    ('NC007', 'SP008', N'Phun trước khi ra nụ',                          20.00, N'ml/bình 16 lít'),
    ('NC001', 'SP009', N'Thúc đẻ nhánh, 2 lần/vụ', 50.00, N'kg/ha'),
    ('NC004', 'SP009', N'Bón thúc 2 lần khi cây cao 30 cm và 60 cm', 120.00, N'kg/ha'),
    ('NC005', 'SP009', N'Bón thúc, hòa nước tưới gốc', 12.00, N'kg/1.000 m²'),
    ('NC001', 'SP010', N'Thúc 7–10 và 18–22 ngày sau sạ', 60.00, N'kg/ha'),
    ('NC004', 'SP010', N'Chia 2–3 lần trong giai đoạn sinh trưởng', 170.00, N'kg/ha'),
    ('NC003', 'SP010', N'Đầu, giữa và cuối mùa mưa', 0.40, N'kg/gốc'),
    ('NC001', 'SP011', N'Thúc đẻ nhánh và thúc đòng', 45.00, N'kg/ha'),
    ('NC005', 'SP011', N'Bón thúc, rải gốc rồi tưới', 9.00, N'kg/1.000 m²'),
    ('NC002', 'SP011', N'Ra đọt non, 3–4 lần/năm', 0.30, N'kg/gốc'),
    ('NC001', 'SP012', N'Bón lót trước khi sạ cấy', 350.00, N'kg/ha'),
    ('NC003', 'SP012', N'Đầu mùa mưa, bón theo rãnh quanh tán', 1.50, N'kg/gốc'),
    ('NC002', 'SP012', N'Sau thu hoạch, trộn phân chuồng', 1.20, N'kg/gốc'),
    ('NC001', 'SP013', N'Bón lót trước khi sạ cấy', 300.00, N'kg/ha'),
    ('NC005', 'SP013', N'Bón lót khi lên luống', 35.00, N'kg/1.000 m²'),
    ('NC001', 'SP014', N'Bón lót hoặc thúc lần 1 (7–10 ngày sau sạ)', 60.00, N'kg/ha'),
    ('NC002', 'SP014', N'Trước khi xử lý ra hoa', 0.40, N'kg/gốc'),
    ('NC005', 'SP014', N'Bón lót trước khi gieo trồng', 12.00, N'kg/1.000 m²'),
    ('NC001', 'SP015', N'Thúc lần 2 và đón đòng', 50.00, N'kg/ha'),
    ('NC002', 'SP015', N'Nuôi trái, chia 2–3 lần', 0.70, N'kg/gốc'),
    ('NC004', 'SP015', N'Bón thúc khi cây 2–3 tháng tuổi', 120.00, N'kg/ha'),
    ('NC002', 'SP016', N'Nuôi trái và trước thu hoạch 30 ngày', 0.40, N'kg/gốc'),
    ('NC005', 'SP016', N'Khi ra hoa, đậu trái', 6.00, N'kg/1.000 m²'),
    ('NC006', 'SP016', N'2 lần/năm, đầu và cuối mùa mưa', 0.50, N'kg/gốc'),
    ('NC002', 'SP017', N'Nuôi trái, 10–15 ngày/lần, hòa nước tưới', 0.25, N'kg/gốc'),
    ('NC005', 'SP017', N'Phun lá giai đoạn nuôi trái', 80.00, N'g/bình 16 lít'),
    ('NC001', 'SP018', N'Thúc lần 1 và lần 2', 120.00, N'kg/ha'),
    ('NC005', 'SP018', N'Chia 2–3 lần, cách 10–15 ngày', 22.00, N'kg/1.000 m²'),
    ('NC002', 'SP018', N'3 lần/năm, rải quanh tán', 0.80, N'kg/gốc'),
    ('NC002', 'SP019', N'3–4 lần/năm, rải quanh tán', 1.20, N'kg/gốc'),
    ('NC003', 'SP019', N'Đầu và giữa mùa mưa', 0.60, N'kg/gốc'),
    ('NC005', 'SP019', N'Bón thúc 2 lần', 25.00, N'kg/1.000 m²'),
    ('NC001', 'SP020', N'Bón lót trước khi sạ cấy', 450.00, N'kg/ha'),
    ('NC004', 'SP020', N'Bón lót theo hàng khi gieo', 500.00, N'kg/ha'),
    ('NC005', 'SP020', N'Bón lót khi làm đất', 45.00, N'kg/1.000 m²'),
    ('NC002', 'SP021', N'Sau thu hoạch và trước ra hoa', 2.50, N'kg/gốc'),
    ('NC003', 'SP021', N'Đầu mùa mưa', 1.50, N'kg/gốc'),
    ('NC005', 'SP021', N'Bón lót khi làm đất', 120.00, N'kg/1.000 m²'),
    ('NC005', 'SP022', N'Bón lót hoặc bón thúc, 15–20 ngày/lần', 80.00, N'kg/1.000 m²'),
    ('NC007', 'SP022', N'1 tháng/lần quanh gốc', 150.00, N'g/chậu'),
    ('NC002', 'SP022', N'2 lần/năm, rải quanh tán', 3.00, N'kg/gốc'),
    ('NC002', 'SP023', N'Sau thu hoạch, phủ rơm giữ ẩm', 4.00, N'kg/gốc'),
    ('NC006', 'SP023', N'1 lần/năm đầu mùa mưa', 5.00, N'kg/gốc'),
    ('NC005', 'SP023', N'Bón lót khi làm đất', 180.00, N'kg/1.000 m²'),
    ('NC001', 'SP024', N'Bón lót trước khi sạ cấy', 400.00, N'kg/ha'),
    ('NC005', 'SP024', N'Bón lót khi làm đất', 40.00, N'kg/1.000 m²'),
    ('NC004', 'SP024', N'Bón lót theo hàng khi gieo', 300.00, N'kg/ha'),
    ('NC003', 'SP025', N'Trộn phân hữu cơ, đầu và cuối mùa mưa', 80.00, N'g/gốc'),
    ('NC002', 'SP025', N'Trộn phân hữu cơ bón quanh gốc', 100.00, N'g/gốc'),
    ('NC005', 'SP025', N'Trộn phân bón lót', 1.00, N'kg/1.000 m²'),
    ('NC001', 'SP026', N'Bón lót trước khi sạ cấy', 350.00, N'kg/ha'),
    ('NC006', 'SP026', N'2 lần/năm, đầu và cuối mùa mưa', 3.00, N'kg/gốc'),
    ('NC002', 'SP026', N'2 lần/năm, rải quanh tán', 2.50, N'kg/gốc'),
    ('NC002', 'SP027', N'Chuẩn bị ra hoa, phun 2–3 lần cách 7 ngày', 35.00, N'g/bình 16 lít'),
    ('NC007', 'SP027', N'Trước khi ra nụ 15–20 ngày', 30.00, N'g/bình 16 lít'),
    ('NC002', 'SP028', N'Nuôi trái, 10 ngày/lần, ngừng trước thu hoạch 15 ngày', 35.00, N'g/bình 16 lít'),
    ('NC005', 'SP028', N'Rau ăn quả, 7 ngày/lần khi có trái non', 30.00, N'g/bình 16 lít'),
    ('NC001', 'SP029', N'Trước trổ 5–7 ngày', 20.00, N'g/bình 16 lít'),
    ('NC005', 'SP029', N'Trước ra hoa 7–10 ngày', 20.00, N'g/bình 16 lít'),
    ('NC002', 'SP029', N'Trước ra hoa và khi hoa nhú', 20.00, N'g/bình 16 lít'),
    ('NC002', 'SP030', N'Nuôi trái, 2–3 lần, hòa nước tưới', 0.40, N'kg/gốc'),
    ('NC005', 'SP030', N'Rau ăn quả, 10 ngày/lần', 4.00, N'kg/1.000 m²'),
    ('NC003', 'SP031', N'2 lần/năm cùng phân NPK', 0.25, N'kg/gốc'),
    ('NC001', 'SP031', N'Bón cùng phân thúc', 40.00, N'kg/ha'),
    ('NC006', 'SP031', N'1 lần/năm đầu mùa mưa', 0.50, N'kg/gốc'),
    ('NC002', 'SP032', N'Trước ra hoa và sau đậu trái', 20.00, N'ml/bình 16 lít'),
    ('NC001', 'SP032', N'Giai đoạn làm đòng', 15.00, N'ml/bình 16 lít'),
    ('NC005', 'SP032', N'1–2 lần khi ra hoa', 15.00, N'ml/bình 16 lít')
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

/* ================= PHẦN TIẾN ĐỘ 4: BÁN HÀNG – NHẬP HÀNG ================= */

/* ---------- 11. TÀI KHOẢN: admin + 5 khách hàng mẫu ---------- */
-- MATKHAU là chuỗi đã BĂM sẵn bằng PasswordHasher của ASP.NET Core (giống khi đăng ký trên web).
-- admin / Admin@123 ; khachhang1 … khachhang5 / Khach@123
-- Admin được tạo ở đây vì phiếu nhập mẫu cần người lập; nếu đã có "admin" (do chương trình tạo) thì bỏ qua.
INSERT INTO TAIKHOAN (MATK, TENDANGNHAP, MATKHAU, EMAIL, TRANGTHAI, VAITRO)
SELECT 'TK001', 'admin', 'AQAAAAIAAYagAAAAEE8Rx0oE0gLZ/tsqRIfsqpCKUDAAJRwAG+3DZAL/D33ElJPNZD6NLF8FAj0rzzHzSw==', 'admin@vattunongnghiep.local', N'Hoạt động', 'Admin'
WHERE NOT EXISTS (SELECT 1 FROM TAIKHOAN WHERE TENDANGNHAP = 'admin' OR MATK = 'TK001');

INSERT INTO TAIKHOAN (MATK, TENDANGNHAP, MATKHAU, EMAIL, TRANGTHAI, VAITRO)
SELECT v.MATK, v.TENDANGNHAP, v.MATKHAU, v.EMAIL, N'Hoạt động', 'KhachHang'
FROM (VALUES
    ('TK101', 'khachhang1', 'AQAAAAIAAYagAAAAEOy2wbPmxGis1APHi0NzYmjXPYYeu+nN8IGe9j5hbeqyThOCrBfJmeHJ+XwdDAkbxA==', 'khachhang1@example.com'),
    ('TK102', 'khachhang2', 'AQAAAAIAAYagAAAAEFlau0+STfbilCKZd0OYz2QE2BKHe3ORhsQHtPgBzNQmiRM4Z8ZGGv4Hq76q4KpgBQ==', 'khachhang2@example.com'),
    ('TK103', 'khachhang3', 'AQAAAAIAAYagAAAAEH1GEm6qCxWeD9+JFAAs2m/xdW7PzhTuDgDUvD2FPFaegWyN+6h2nWr/UnJGQ3XsFw==', 'khachhang3@example.com'),
    ('TK104', 'khachhang4', 'AQAAAAIAAYagAAAAEPYp0Kg2kNYBUwk7T7ZePof7h1Al+sNapFWzIWJzRZQX0Tv2NnuVIJK3qRgKT1UpQQ==', 'khachhang4@example.com'),
    ('TK105', 'khachhang5', 'AQAAAAIAAYagAAAAEC5mPd9VeXUHTflwo/zPJbWISmY5tRC4RmYVFMy0yfuBZztyaHlFu/NXr2q0KpOIug==', 'khachhang5@example.com')
) AS v (MATK, TENDANGNHAP, MATKHAU, EMAIL)
WHERE NOT EXISTS (SELECT 1 FROM TAIKHOAN t WHERE t.MATK = v.MATK OR t.TENDANGNHAP = v.TENDANGNHAP);

/* ---------- 12. KHÁCH HÀNG ---------- */
INSERT INTO KHACHHANG (MAKH, MATK, HOTEN, SODIENTHOAI, DIACHI, NGAYDK)
SELECT v.MAKH, v.MATK, v.HOTEN, v.SODIENTHOAI, v.DIACHI, v.NGAYDK
FROM (VALUES
    ('KH101', 'TK101', N'Nguyễn Văn Hùng', '0907111201', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', '2024-12-20 08:15'),
    ('KH102', 'TK102', N'Trần Thị Mai', '0918222302', N'Ấp Bình La, xã Châu Thành, tỉnh Vĩnh Long', '2025-01-05 19:40'),
    ('KH103', 'TK103', N'Lê Văn Phúc', '0939333403', N'Ấp Hòa Hảo, xã Tiểu Cần, tỉnh Vĩnh Long', '2025-02-11 07:30'),
    ('KH104', 'TK104', N'Phạm Thị Lan', '0971444504', N'Ấp Phước Hảo, xã Châu Thành, tỉnh Vĩnh Long', '2025-04-02 20:05'),
    ('KH105', 'TK105', N'Võ Minh Trí', '0388555605', N'Ấp Tân Ngại, phường Vĩnh Long, tỉnh Vĩnh Long', '2025-07-18 16:20')
) AS v (MAKH, MATK, HOTEN, SODIENTHOAI, DIACHI, NGAYDK)
WHERE NOT EXISTS (SELECT 1 FROM KHACHHANG t WHERE t.MAKH = v.MAKH)
  AND EXISTS (SELECT 1 FROM TAIKHOAN t WHERE t.MATK = v.MATK);

/* ---------- 13. NHÀ CUNG CẤP ---------- */
INSERT INTO NHACUNGCAP (MANCC, TENNCC, DIACHI, SODIENTHOAI)
SELECT v.MANCC, v.TENNCC, v.DIACHI, v.SODIENTHOAI
FROM (VALUES
    ('CC101', N'Công ty CP Phân bón Bình Điền',                  N'Huyện Bình Chánh, TP. Hồ Chí Minh', NULL),
    ('CC102', N'Tổng Công ty Phân bón và Hóa chất Dầu khí',      N'Quận 1, TP. Hồ Chí Minh',          NULL),
    ('CC103', N'Công ty CP Phân bón Dầu khí Cà Mau',             N'Phường 1, TP. Cà Mau, tỉnh Cà Mau', NULL),
    ('CC104', N'Nhà phân phối vật tư nông nghiệp Tây Nam Bộ',    N'Quận Ninh Kiều, TP. Cần Thơ',      NULL)
) AS v (MANCC, TENNCC, DIACHI, SODIENTHOAI)
WHERE NOT EXISTS (SELECT 1 FROM NHACUNGCAP t WHERE t.MANCC = v.MANCC);

/* ---------- 14. PHIẾU NHẬP (đầu mỗi quý) ---------- */
-- Người lập = tài khoản admin. Đây là LỊCH SỬ nhập hàng: KHÔNG cộng lại tồn kho
-- (SOLUONGTON ở mục 6 đã là số tồn hiện tại). Số lượng nhập được tính cho khớp với đơn hàng mẫu
-- và tồn hiện tại: mỗi lần nhập đủ bán tới lần nhập sau → báo cáo nhập – xuất – tồn không có tồn âm.
INSERT INTO PHIEUNHAP (MAPHIEU, MANCC, MATK, NGAYNHAP, TONGTIENNHAP, GHICHU)
SELECT v.MAPHIEU, v.MANCC, (SELECT MATK FROM TAIKHOAN WHERE TENDANGNHAP = 'admin'), v.NGAYNHAP, v.TONGTIENNHAP, v.GHICHU
FROM (VALUES
    ('PN101', 'CC101', '2025-01-03 08:00',   4860000, NULL),
    ('PN102', 'CC104', '2025-01-08 08:30',   3530000, NULL),
    ('PN103', 'CC101', '2025-04-03 08:00',   8980000, NULL),
    ('PN104', 'CC102', '2025-04-07 08:00',   4760000, NULL),
    ('PN105', 'CC103', '2025-04-08 08:30',   2665000, N'Nhập hàng đầu quý'),
    ('PN106', 'CC104', '2025-04-03 08:00',   4555000, N'Nhập hàng đầu quý'),
    ('PN107', 'CC101', '2025-07-07 08:00',   4490000, N'Chuẩn bị mùa vụ'),
    ('PN108', 'CC102', '2025-07-02 08:30',   9520000, NULL),
    ('PN109', 'CC103', '2025-07-06 08:00',   2665000, NULL),
    ('PN110', 'CC104', '2025-07-06 08:00',   3530000, NULL),
    ('PN111', 'CC101', '2025-10-05 08:00',  10090000, N'Chuẩn bị mùa vụ'),
    ('PN112', 'CC103', '2025-10-07 08:00',   7995000, N'Chuẩn bị mùa vụ'),
    ('PN113', 'CC104', '2025-10-08 08:30',   6320000, N'Nhập hàng đầu quý'),
    ('PN114', 'CC101', '2026-01-02 08:00',   9720000, NULL),
    ('PN115', 'CC102', '2026-01-05 08:00',   2380000, N'Chuẩn bị mùa vụ'),
    ('PN116', 'CC101', '2026-04-05 08:30',   9535000, N'Chuẩn bị mùa vụ'),
    ('PN117', 'CC102', '2026-04-02 08:30',   4760000, N'Chuẩn bị mùa vụ'),
    ('PN118', 'CC104', '2026-04-08 08:30',  15555000, NULL),
    ('PN119', 'CC101', '2026-07-06 08:30',   4490000, N'Chuẩn bị mùa vụ'),
    ('PN120', 'CC102', '2026-07-03 08:00',  47600000, NULL),
    ('PN121', 'CC103', '2026-07-05 08:00',  29315000, N'Chuẩn bị mùa vụ'),
    ('PN122', 'CC101', '2026-10-02 08:00',  51425000, N'Nhập hàng đầu quý'),
    ('PN123', 'CC104', '2026-10-08 08:00',  27945000, N'Chuẩn bị mùa vụ')
) AS v (MAPHIEU, MANCC, NGAYNHAP, TONGTIENNHAP, GHICHU)
WHERE NOT EXISTS (SELECT 1 FROM PHIEUNHAP t WHERE t.MAPHIEU = v.MAPHIEU);

/* ---------- 15. CHI TIẾT PHIẾU NHẬP ---------- */
INSERT INTO CHI_TIET_PHIEU_NHAP (MAPHIEU, MASP, SOLUONGNHAP, DONGIANHAP)
SELECT v.MAPHIEU, v.MASP, v.SOLUONGNHAP, v.DONGIANHAP
FROM (VALUES
    ('PN101', 'SP001',   5,  861000),
    ('PN101', 'SP007',  15,   37000),
    ('PN102', 'SP003',   5,  205000),
    ('PN102', 'SP005',   5,  148000),
    ('PN102', 'SP006',   5,  123000),
    ('PN102', 'SP008',   5,  230000),
    ('PN103', 'SP001',  10,  861000),
    ('PN103', 'SP007',  10,   37000),
    ('PN104', 'SP002',  10,  476000),
    ('PN105', 'SP004',   5,  533000),
    ('PN106', 'SP003',  10,  205000),
    ('PN106', 'SP005',   5,  148000),
    ('PN106', 'SP006',   5,  123000),
    ('PN106', 'SP008',   5,  230000),
    ('PN107', 'SP001',   5,  861000),
    ('PN107', 'SP007',   5,   37000),
    ('PN108', 'SP002',  20,  476000),
    ('PN109', 'SP004',   5,  533000),
    ('PN110', 'SP003',   5,  205000),
    ('PN110', 'SP005',   5,  148000),
    ('PN110', 'SP006',   5,  123000),
    ('PN110', 'SP008',   5,  230000),
    ('PN111', 'SP001',  10,  861000),
    ('PN111', 'SP007',  40,   37000),
    ('PN112', 'SP004',  15,  533000),
    ('PN113', 'SP003',  15,  205000),
    ('PN113', 'SP005',  10,  148000),
    ('PN113', 'SP006',   5,  123000),
    ('PN113', 'SP008',   5,  230000),
    ('PN114', 'SP001',  10,  861000),
    ('PN114', 'SP007',  30,   37000),
    ('PN115', 'SP002',   5,  476000),
    ('PN116', 'SP001',  10,  861000),
    ('PN116', 'SP007',  25,   37000),
    ('PN117', 'SP002',  10,  476000),
    ('PN118', 'SP003',  30,  205000),
    ('PN118', 'SP005',  35,  148000),
    ('PN118', 'SP006',  25,  123000),
    ('PN118', 'SP008',   5,  230000),
    ('PN119', 'SP001',   5,  861000),
    ('PN119', 'SP007',   5,   37000),
    ('PN120', 'SP002', 100,  476000),
    ('PN121', 'SP004',  55,  533000),
    ('PN122', 'SP001',  55,  861000),
    ('PN122', 'SP007', 110,   37000),
    ('PN123', 'SP003',  50,  205000),
    ('PN123', 'SP005',  50,  148000),
    ('PN123', 'SP006',  65,  123000),
    ('PN123', 'SP008',  10,  230000)
) AS v (MAPHIEU, MASP, SOLUONGNHAP, DONGIANHAP)
WHERE NOT EXISTS (SELECT 1 FROM CHI_TIET_PHIEU_NHAP t WHERE t.MAPHIEU = v.MAPHIEU AND t.MASP = v.MASP);

/* ---------- 16. ĐƠN HÀNG (01/2025 – 12/2026) ---------- */
-- Đơn đã giao: tiền mặt → NGAYTHANHTOAN = lúc giao thành công; chuyển khoản → vài giờ sau khi đặt.
-- Báo cáo doanh thu chỉ tính đơn "Đã giao" + "Đã thanh toán", theo NGAYTHANHTOAN.
-- Cuối danh sách có vài đơn tháng 12/2026 đang xử lý để thử quy trình trên web.
-- Đây là LỊCH SỬ bán hàng: KHÔNG trừ tồn kho.
INSERT INTO DONHANG (MADH, MAKH, NGAYDAT, TONGTIEN, GHICHU, PHUONGTHUCTHANHTOAN, TRANGTHAITHANHTOAN, NGAYTHANHTOAN, TRANGTHAIDON)
SELECT v.MADH, v.MAKH, v.NGAYDAT, v.TONGTIEN, v.GHICHU, v.PTTT, v.TTTT, v.NGAYTHANHTOAN, v.TTDON
FROM (VALUES
    ('DH101', 'KH101', '2025-01-05 10:12',  5210000, N'Giao giờ hành chính', N'Chuyển khoản', N'Đã thanh toán', '2025-01-05 13:12', N'Đã giao'),
    ('DH102', 'KH101', '2025-01-06 09:12',  2020000, NULL, N'Chuyển khoản', N'Đã thanh toán', '2025-01-06 12:12', N'Đã giao'),
    ('DH103', 'KH101', '2025-01-06 14:48',  3260000, NULL, N'Chuyển khoản', N'Đã thanh toán', '2025-01-06 17:48', N'Đã giao'),
    ('DH104', 'KH101', '2025-01-17 08:34',  1550000, N'Giao trước mùa xuống giống', N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2025-01-19 16:45', N'Đã giao'),
    ('DH105', 'KH101', '2025-02-05 16:20',  3920000, N'Giao giờ hành chính', N'Chuyển khoản', N'Chưa thanh toán', NULL, N'Đã hủy'),
    ('DH106', 'KH102', '2025-02-15 12:48',  3760000, NULL, N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2025-02-17 14:00', N'Đã giao'),
    ('DH107', 'KH101', '2025-02-20 15:05',   270000, NULL, N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2025-02-22 14:30', N'Đã giao'),
    ('DH108', 'KH101', '2025-03-09 14:41',  1950000, N'Giao trước mùa xuống giống', N'Tiền mặt khi nhận hàng', N'Chưa thanh toán', NULL, N'Đã hủy'),
    ('DH109', 'KH102', '2025-03-12 14:20',  4870000, NULL, N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2025-03-14 16:00', N'Đã giao'),
    ('DH110', 'KH101', '2025-04-10 19:48',  3180000, N'Giao giờ hành chính', N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2025-04-12 13:00', N'Đã giao'),
    ('DH111', 'KH102', '2025-04-25 16:48',  6330000, NULL, N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2025-04-27 15:30', N'Đã giao'),
    ('DH112', 'KH101', '2025-04-27 08:48',  1630000, N'Giao giờ hành chính', N'Tiền mặt khi nhận hàng', N'Chưa thanh toán', NULL, N'Đã hủy'),
    ('DH113', 'KH102', '2025-05-02 15:12',  5180000, N'Gọi trước khi giao', N'Chuyển khoản', N'Đã thanh toán', '2025-05-02 18:12', N'Đã giao'),
    ('DH114', 'KH101', '2025-05-04 07:05',  2790000, N'Giao trước mùa xuống giống', N'Chuyển khoản', N'Chưa thanh toán', NULL, N'Đã hủy'),
    ('DH115', 'KH101', '2025-05-08 12:20',  2100000, N'Giao giờ hành chính', N'Chuyển khoản', N'Đã thanh toán', '2025-05-08 15:20', N'Đã giao'),
    ('DH116', 'KH104', '2025-05-19 09:12',  3730000, N'Giao giờ hành chính', N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2025-05-21 11:30', N'Đã giao'),
    ('DH117', 'KH103', '2025-06-17 17:34',  3000000, N'Giao giờ hành chính', N'Chuyển khoản', N'Đã thanh toán', '2025-06-17 20:34', N'Đã giao'),
    ('DH118', 'KH102', '2025-06-26 13:55',   495000, N'Gọi trước khi giao', N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2025-06-28 16:45', N'Đã giao'),
    ('DH119', 'KH104', '2025-06-27 19:34',   580000, N'Gọi trước khi giao', N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2025-06-29 17:30', N'Đã giao'),
    ('DH120', 'KH101', '2025-07-18 20:05',  5290000, N'Giao trước mùa xuống giống', N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2025-07-20 15:30', N'Đã giao'),
    ('DH121', 'KH102', '2025-07-22 17:34',  5000000, N'Giao giờ hành chính', N'Tiền mặt khi nhận hàng', N'Chưa thanh toán', NULL, N'Đã hủy'),
    ('DH122', 'KH104', '2025-08-06 15:12',  2580000, NULL, N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2025-08-08 14:00', N'Đã giao'),
    ('DH123', 'KH104', '2025-08-27 16:05',  3150000, N'Gọi trước khi giao', N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2025-08-29 13:15', N'Đã giao'),
    ('DH124', 'KH101', '2025-09-01 09:12',  1530000, NULL, N'Chuyển khoản', N'Đã thanh toán', '2025-09-01 12:12', N'Đã giao'),
    ('DH125', 'KH105', '2025-09-27 15:48',  1160000, NULL, N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2025-09-29 11:00', N'Đã giao'),
    ('DH126', 'KH105', '2025-10-11 17:12',  3575000, NULL, N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2025-10-13 12:15', N'Đã giao'),
    ('DH127', 'KH104', '2025-10-13 07:20',   540000, NULL, N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2025-10-15 16:45', N'Đã giao'),
    ('DH128', 'KH101', '2025-10-27 13:20',  4980000, NULL, N'Chuyển khoản', N'Chưa thanh toán', NULL, N'Đã hủy'),
    ('DH129', 'KH101', '2025-11-03 09:05',  1050000, NULL, N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2025-11-05 17:00', N'Đã giao'),
    ('DH130', 'KH101', '2025-11-11 10:05',  3420000, NULL, N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2025-11-13 15:15', N'Đã giao'),
    ('DH131', 'KH104', '2025-11-12 14:12',  2940000, N'Giao giờ hành chính', N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2025-11-14 15:00', N'Đã giao'),
    ('DH132', 'KH102', '2025-11-27 11:41',  2600000, NULL, N'Chuyển khoản', N'Đã thanh toán', '2025-11-27 14:41', N'Đã giao'),
    ('DH133', 'KH105', '2025-12-06 08:41',  6610000, N'Giao trước mùa xuống giống', N'Chuyển khoản', N'Đã thanh toán', '2025-12-06 11:41', N'Đã giao'),
    ('DH134', 'KH101', '2025-12-16 19:05',  2820000, NULL, N'Chuyển khoản', N'Đã thanh toán', '2025-12-16 22:05', N'Đã giao'),
    ('DH135', 'KH104', '2025-12-20 10:41',  1740000, NULL, N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2025-12-22 16:30', N'Đã giao'),
    ('DH136', 'KH101', '2025-12-22 16:20',  1880000, NULL, N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2025-12-24 13:00', N'Đã giao'),
    ('DH137', 'KH102', '2025-12-23 17:41',  4570000, NULL, N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2025-12-25 14:00', N'Đã giao'),
    ('DH138', 'KH102', '2026-01-02 15:20',  2640000, NULL, N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2026-01-04 16:45', N'Đã giao'),
    ('DH139', 'KH101', '2026-01-03 17:05',  1050000, NULL, N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2026-01-05 13:00', N'Đã giao'),
    ('DH140', 'KH102', '2026-01-11 15:55',  1950000, N'Giao giờ hành chính', N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2026-01-13 14:45', N'Đã giao'),
    ('DH141', 'KH101', '2026-01-14 15:05',  2100000, NULL, N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2026-01-16 15:30', N'Đã giao'),
    ('DH142', 'KH101', '2026-01-16 10:48',  1410000, N'Gọi trước khi giao', N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2026-01-18 13:30', N'Đã giao'),
    ('DH143', 'KH102', '2026-02-02 16:55',  4335000, N'Giao giờ hành chính', N'Chuyển khoản', N'Đã thanh toán', '2026-02-02 19:55', N'Đã giao'),
    ('DH144', 'KH105', '2026-02-08 09:48',   495000, N'Giao giờ hành chính', N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2026-02-10 15:30', N'Đã giao'),
    ('DH145', 'KH105', '2026-02-10 19:34',  2950000, N'Giao giờ hành chính', N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2026-02-12 15:15', N'Đã giao'),
    ('DH146', 'KH101', '2026-02-18 14:12',  3000000, NULL, N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2026-02-20 12:30', N'Đã giao'),
    ('DH147', 'KH101', '2026-03-06 11:48',   360000, NULL, N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2026-03-08 16:00', N'Đã giao'),
    ('DH148', 'KH101', '2026-03-13 14:41',  4200000, NULL, N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2026-03-15 13:00', N'Đã giao'),
    ('DH149', 'KH105', '2026-03-20 13:20',  2680000, NULL, N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2026-03-22 17:00', N'Đã giao'),
    ('DH150', 'KH101', '2026-04-11 10:20',  3330000, N'Giao trước mùa xuống giống', N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2026-04-13 15:45', N'Đã giao'),
    ('DH151', 'KH103', '2026-04-14 11:41',  1660000, NULL, N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2026-04-16 17:00', N'Đã giao'),
    ('DH152', 'KH103', '2026-04-20 11:34',  2190000, NULL, N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2026-04-22 15:15', N'Đã giao'),
    ('DH153', 'KH105', '2026-04-21 11:48',  3805000, N'Giao giờ hành chính', N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2026-04-23 15:45', N'Đã giao'),
    ('DH154', 'KH104', '2026-05-03 09:48',  2080000, NULL, N'Chuyển khoản', N'Đã thanh toán', '2026-05-03 12:48', N'Đã giao'),
    ('DH155', 'KH102', '2026-05-13 19:48',   720000, NULL, N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2026-05-15 14:45', N'Đã giao'),
    ('DH156', 'KH101', '2026-05-15 17:05',  5185000, NULL, N'Tiền mặt khi nhận hàng', N'Chưa thanh toán', NULL, N'Đã hủy'),
    ('DH157', 'KH103', '2026-05-17 11:41',  2285000, NULL, N'Chuyển khoản', N'Đã thanh toán', '2026-05-17 14:41', N'Đã giao'),
    ('DH158', 'KH101', '2026-05-22 07:48',  3375000, NULL, N'Tiền mặt khi nhận hàng', N'Chưa thanh toán', NULL, N'Đã hủy'),
    ('DH159', 'KH101', '2026-06-13 18:20',  7100000, N'Giao trước mùa xuống giống', N'Chuyển khoản', N'Đã thanh toán', '2026-06-13 21:20', N'Đã giao'),
    ('DH160', 'KH105', '2026-06-16 07:41',   750000, NULL, N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2026-06-18 13:45', N'Đã giao'),
    ('DH161', 'KH101', '2026-06-19 15:34',   560000, NULL, N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2026-06-21 12:30', N'Đã giao'),
    ('DH162', 'KH102', '2026-07-10 18:41',  4680000, NULL, N'Chuyển khoản', N'Đã thanh toán', '2026-07-10 21:41', N'Đã giao'),
    ('DH163', 'KH104', '2026-07-18 09:05',  2600000, NULL, N'Chuyển khoản', N'Đã thanh toán', '2026-07-18 12:05', N'Đã giao'),
    ('DH164', 'KH101', '2026-07-27 07:05',  1250000, N'Gọi trước khi giao', N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2026-07-29 15:30', N'Đã giao'),
    ('DH165', 'KH105', '2026-08-05 09:34',  2085000, N'Giao trước mùa xuống giống', N'Chuyển khoản', N'Đã thanh toán', '2026-08-05 12:34', N'Đã giao'),
    ('DH166', 'KH105', '2026-08-09 09:41',  5370000, NULL, N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2026-08-11 14:15', N'Đã giao'),
    ('DH167', 'KH103', '2026-08-19 09:20',  2320000, NULL, N'Tiền mặt khi nhận hàng', N'Chưa thanh toán', NULL, N'Đã hủy'),
    ('DH168', 'KH102', '2026-08-22 19:34',  8360000, N'Giao trước mùa xuống giống', N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2026-08-24 14:30', N'Đã giao'),
    ('DH169', 'KH102', '2026-09-01 09:20',   580000, NULL, N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2026-09-03 15:15', N'Đã giao'),
    ('DH170', 'KH105', '2026-09-21 10:20',  3300000, NULL, N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2026-09-23 13:45', N'Đã giao'),
    ('DH171', 'KH105', '2026-10-03 18:05',  4310000, N'Giao trước mùa xuống giống', N'Chuyển khoản', N'Đã thanh toán', '2026-10-03 21:05', N'Đã giao'),
    ('DH172', 'KH104', '2026-10-05 18:20',  6730000, NULL, N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2026-10-07 14:00', N'Đã giao'),
    ('DH173', 'KH101', '2026-10-13 13:34',  2320000, NULL, N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2026-10-15 14:45', N'Đã giao'),
    ('DH174', 'KH103', '2026-10-25 12:12',  1250000, NULL, N'Chuyển khoản', N'Đã thanh toán', '2026-10-25 15:12', N'Đã giao'),
    ('DH175', 'KH102', '2026-11-02 17:34',  3650000, N'Gọi trước khi giao', N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2026-11-04 15:30', N'Đã giao'),
    ('DH176', 'KH102', '2026-11-07 20:41',   580000, NULL, N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2026-11-09 15:30', N'Đã giao'),
    ('DH177', 'KH105', '2026-11-19 19:34',  7490000, NULL, N'Chuyển khoản', N'Đã thanh toán', '2026-11-19 22:34', N'Đã giao'),
    ('DH178', 'KH104', '2026-11-24 08:48',  4020000, NULL, N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2026-11-26 16:45', N'Đã giao'),
    ('DH179', 'KH101', '2026-11-27 12:20',  4250000, N'Giao trước mùa xuống giống', N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2026-11-29 15:00', N'Đã giao'),
    ('DH180', 'KH104', '2026-12-06 15:20',  1160000, NULL, N'Tiền mặt khi nhận hàng', N'Đã thanh toán', '2026-12-08 13:30', N'Đã giao'),
    ('DH181', 'KH101', '2026-12-11 08:40',  3820000, NULL, N'Tiền mặt khi nhận hàng', N'Chưa thanh toán', NULL, N'Đang giao'),
    ('DH182', 'KH104', '2026-12-12 15:10',  1160000, N'Giao giờ hành chính', N'Chuyển khoản', N'Đã thanh toán', '2026-12-12 18:10', N'Đang giao'),
    ('DH183', 'KH102', '2026-12-14 10:25',  1950000, NULL, N'Tiền mặt khi nhận hàng', N'Chưa thanh toán', NULL, N'Đã xác nhận'),
    ('DH184', 'KH105', '2026-12-15 19:05',  3260000, NULL, N'Chuyển khoản', N'Chưa thanh toán', NULL, N'Chờ xác nhận'),
    ('DH185', 'KH103', '2026-12-16 07:50',  5235000, NULL, N'Tiền mặt khi nhận hàng', N'Chưa thanh toán', NULL, N'Chờ xác nhận')
) AS v (MADH, MAKH, NGAYDAT, TONGTIEN, GHICHU, PTTT, TTTT, NGAYTHANHTOAN, TTDON)
WHERE NOT EXISTS (SELECT 1 FROM DONHANG t WHERE t.MADH = v.MADH)
  AND EXISTS (SELECT 1 FROM KHACHHANG t WHERE t.MAKH = v.MAKH);

/* ---------- 17. CHI TIẾT ĐƠN HÀNG (DONGIA = giá bán lúc đặt) ---------- */
INSERT INTO CHI_TIET_DON_HANG (MASP, MADH, SOLUONG, DONGIA)
SELECT v.MASP, v.MADH, v.SOLUONG, v.DONGIA
FROM (VALUES
    ('SP001', 'DH101',  2, 1050000),
    ('SP002', 'DH101',  2,  580000),
    ('SP004', 'DH101',  3,  650000),
    ('SP002', 'DH102',  1,  580000),
    ('SP005', 'DH102',  8,  180000),
    ('SP003', 'DH103',  8,  250000),
    ('SP005', 'DH103',  7,  180000),
    ('SP003', 'DH104',  5,  250000),
    ('SP006', 'DH104',  2,  150000),
    ('SP001', 'DH105',  1, 1050000),
    ('SP004', 'DH105',  4,  650000),
    ('SP007', 'DH105',  6,   45000),
    ('SP001', 'DH106',  2, 1050000),
    ('SP002', 'DH106',  2,  580000),
    ('SP003', 'DH106',  2,  250000),
    ('SP007', 'DH107',  6,   45000),
    ('SP004', 'DH108',  3,  650000),
    ('SP001', 'DH109',  2, 1050000),
    ('SP002', 'DH109',  4,  580000),
    ('SP007', 'DH109', 10,   45000),
    ('SP002', 'DH110',  5,  580000),
    ('SP008', 'DH110',  1,  280000),
    ('SP001', 'DH111',  3, 1050000),
    ('SP002', 'DH111',  1,  580000),
    ('SP004', 'DH111',  4,  650000),
    ('SP001', 'DH112',  1, 1050000),
    ('SP002', 'DH112',  1,  580000),
    ('SP002', 'DH113',  1,  580000),
    ('SP003', 'DH113',  8,  250000),
    ('SP004', 'DH113',  4,  650000),
    ('SP001', 'DH114',  1, 1050000),
    ('SP002', 'DH114',  3,  580000),
    ('SP001', 'DH115',  2, 1050000),
    ('SP001', 'DH116',  3, 1050000),
    ('SP002', 'DH116',  1,  580000),
    ('SP001', 'DH117',  2, 1050000),
    ('SP005', 'DH117',  5,  180000),
    ('SP007', 'DH118', 11,   45000),
    ('SP002', 'DH119',  1,  580000),
    ('SP001', 'DH120',  3, 1050000),
    ('SP004', 'DH120',  2,  650000),
    ('SP008', 'DH120',  3,  280000),
    ('SP001', 'DH121',  2, 1050000),
    ('SP002', 'DH121',  5,  580000),
    ('SP002', 'DH122',  3,  580000),
    ('SP008', 'DH122',  3,  280000),
    ('SP001', 'DH123',  3, 1050000),
    ('SP005', 'DH124',  6,  180000),
    ('SP006', 'DH124',  3,  150000),
    ('SP002', 'DH125',  2,  580000),
    ('SP002', 'DH126',  5,  580000),
    ('SP005', 'DH126',  2,  180000),
    ('SP007', 'DH126',  7,   45000),
    ('SP007', 'DH127', 12,   45000),
    ('SP001', 'DH128',  3, 1050000),
    ('SP002', 'DH128',  1,  580000),
    ('SP003', 'DH128',  5,  250000),
    ('SP001', 'DH129',  1, 1050000),
    ('SP001', 'DH130',  2, 1050000),
    ('SP006', 'DH130',  7,  150000),
    ('SP007', 'DH130',  6,   45000),
    ('SP002', 'DH131',  3,  580000),
    ('SP006', 'DH131',  8,  150000),
    ('SP004', 'DH132',  4,  650000),
    ('SP001', 'DH133',  4, 1050000),
    ('SP002', 'DH133',  2,  580000),
    ('SP003', 'DH133',  5,  250000),
    ('SP003', 'DH134',  5,  250000),
    ('SP004', 'DH134',  2,  650000),
    ('SP007', 'DH134',  6,   45000),
    ('SP003', 'DH135',  3,  250000),
    ('SP006', 'DH135',  3,  150000),
    ('SP007', 'DH135', 12,   45000),
    ('SP002', 'DH136',  1,  580000),
    ('SP004', 'DH136',  2,  650000),
    ('SP001', 'DH137',  2, 1050000),
    ('SP003', 'DH137',  7,  250000),
    ('SP005', 'DH137',  4,  180000),
    ('SP002', 'DH138',  2,  580000),
    ('SP004', 'DH138',  2,  650000),
    ('SP007', 'DH138',  4,   45000),
    ('SP001', 'DH139',  1, 1050000),
    ('SP004', 'DH140',  3,  650000),
    ('SP005', 'DH141',  7,  180000),
    ('SP008', 'DH141',  3,  280000),
    ('SP001', 'DH142',  1, 1050000),
    ('SP007', 'DH142',  8,   45000),
    ('SP001', 'DH143',  4, 1050000),
    ('SP007', 'DH143',  3,   45000),
    ('SP007', 'DH144', 11,   45000),
    ('SP003', 'DH145',  4,  250000),
    ('SP004', 'DH145',  3,  650000),
    ('SP001', 'DH146',  1, 1050000),
    ('SP004', 'DH146',  3,  650000),
    ('SP007', 'DH147',  8,   45000),
    ('SP001', 'DH148',  4, 1050000),
    ('SP001', 'DH149',  2, 1050000),
    ('SP002', 'DH149',  1,  580000),
    ('SP001', 'DH150',  3, 1050000),
    ('SP007', 'DH150',  4,   45000),
    ('SP002', 'DH151',  2,  580000),
    ('SP003', 'DH151',  2,  250000),
    ('SP002', 'DH152',  3,  580000),
    ('SP006', 'DH152',  3,  150000),
    ('SP002', 'DH153',  5,  580000),
    ('SP003', 'DH153',  2,  250000),
    ('SP007', 'DH153',  9,   45000),
    ('SP003', 'DH154',  4,  250000),
    ('SP005', 'DH154',  6,  180000),
    ('SP005', 'DH155',  4,  180000),
    ('SP001', 'DH156',  4, 1050000),
    ('SP002', 'DH156',  1,  580000),
    ('SP007', 'DH156',  9,   45000),
    ('SP002', 'DH157',  2,  580000),
    ('SP005', 'DH157',  4,  180000),
    ('SP007', 'DH157',  9,   45000),
    ('SP001', 'DH158',  3, 1050000),
    ('SP007', 'DH158',  5,   45000),
    ('SP001', 'DH159',  4, 1050000),
    ('SP002', 'DH159',  5,  580000),
    ('SP006', 'DH160',  5,  150000),
    ('SP008', 'DH161',  2,  280000),
    ('SP002', 'DH162',  1,  580000),
    ('SP003', 'DH162',  6,  250000),
    ('SP004', 'DH162',  4,  650000),
    ('SP004', 'DH163',  4,  650000),
    ('SP003', 'DH164',  5,  250000),
    ('SP001', 'DH165',  1, 1050000),
    ('SP006', 'DH165',  6,  150000),
    ('SP007', 'DH165',  3,   45000),
    ('SP001', 'DH166',  1, 1050000),
    ('SP002', 'DH166',  4,  580000),
    ('SP003', 'DH166',  8,  250000),
    ('SP002', 'DH167',  4,  580000),
    ('SP001', 'DH168',  4, 1050000),
    ('SP002', 'DH168',  5,  580000),
    ('SP005', 'DH168',  7,  180000),
    ('SP002', 'DH169',  1,  580000),
    ('SP005', 'DH170',  7,  180000),
    ('SP006', 'DH170',  8,  150000),
    ('SP008', 'DH170',  3,  280000),
    ('SP001', 'DH171',  3, 1050000),
    ('SP002', 'DH171',  2,  580000),
    ('SP001', 'DH172',  3, 1050000),
    ('SP002', 'DH172',  4,  580000),
    ('SP005', 'DH172',  7,  180000),
    ('SP002', 'DH173',  4,  580000),
    ('SP004', 'DH174',  1,  650000),
    ('SP006', 'DH174',  4,  150000),
    ('SP001', 'DH175',  1, 1050000),
    ('SP004', 'DH175',  4,  650000),
    ('SP002', 'DH176',  1,  580000),
    ('SP001', 'DH177',  3, 1050000),
    ('SP002', 'DH177',  3,  580000),
    ('SP004', 'DH177',  4,  650000),
    ('SP001', 'DH178',  1, 1050000),
    ('SP002', 'DH178',  4,  580000),
    ('SP004', 'DH178',  1,  650000),
    ('SP004', 'DH179',  4,  650000),
    ('SP006', 'DH179',  8,  150000),
    ('SP007', 'DH179', 10,   45000),
    ('SP002', 'DH180',  2,  580000),
    ('SP001', 'DH181',  2, 1050000),
    ('SP005', 'DH181',  8,  180000),
    ('SP008', 'DH181',  1,  280000),
    ('SP002', 'DH182',  2,  580000),
    ('SP004', 'DH183',  3,  650000),
    ('SP002', 'DH184',  3,  580000),
    ('SP003', 'DH184',  5,  250000),
    ('SP007', 'DH184',  6,   45000),
    ('SP001', 'DH185',  4, 1050000),
    ('SP005', 'DH185',  5,  180000),
    ('SP007', 'DH185',  3,   45000)
) AS v (MASP, MADH, SOLUONG, DONGIA)
WHERE NOT EXISTS (SELECT 1 FROM CHI_TIET_DON_HANG t WHERE t.MADH = v.MADH AND t.MASP = v.MASP)
  AND EXISTS (SELECT 1 FROM DONHANG t WHERE t.MADH = v.MADH);

/* ---------- 18. GIAO HÀNG (mỗi đơn tối đa 1 phiếu giao) ---------- */
INSERT INTO GIAOHANG (MAGIAO, MADVVC, MADH, CHIPHI, NGAYGIAO, TRANGTHAIGIAO, DIACHIGIAO, MAVANDON, NGAYGUI)
SELECT v.MAGIAO, v.MADVVC, v.MADH, v.CHIPHI, v.NGAYGIAO, v.TRANGTHAIGIAO, v.DIACHIGIAO, v.MAVANDON, v.NGAYGUI
FROM (VALUES
    ('GH101', 'VC005', 'DH101', 40000, '2025-01-07 13:30', N'Đã giao', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', 'GHTK250106001', '2025-01-06 08:30'),
    ('GH102', 'VC001', 'DH102', 30000, '2025-01-08 13:30', N'Đã giao', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', 'GHN250107001', '2025-01-07 09:30'),
    ('GH103', 'VC004', 'DH103', 25000, '2025-01-08 15:30', N'Đã giao', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', 'JNT250107001', '2025-01-07 10:30'),
    ('GH104', 'VC005', 'DH104', 35000, '2025-01-19 16:45', N'Đã giao', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', 'GHTK250118001', '2025-01-18 10:45'),
    ('GH105', 'VC004', 'DH106', 30000, '2025-02-17 14:00', N'Đã giao', N'Ấp Bình La, xã Châu Thành, tỉnh Vĩnh Long', 'JNT250216001', '2025-02-16 10:00'),
    ('GH106', 'VC001', 'DH107', 30000, '2025-02-22 14:30', N'Đã giao', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', 'GHN250221001', '2025-02-21 10:30'),
    ('GH107', 'VC005', 'DH109', 40000, '2025-03-14 16:00', N'Đã giao', N'Ấp Bình La, xã Châu Thành, tỉnh Vĩnh Long', 'GHTK250313001', '2025-03-13 10:00'),
    ('GH108', 'VC002', 'DH110', 30000, '2025-04-12 13:00', N'Đã giao', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', 'VTP250411001', '2025-04-11 10:00'),
    ('GH109', 'VC003', 'DH111', 40000, '2025-04-27 15:30', N'Đã giao', N'Ấp Bình La, xã Châu Thành, tỉnh Vĩnh Long', 'VNP250426001', '2025-04-26 09:30'),
    ('GH110', 'VC003', 'DH113', 30000, '2025-05-04 15:00', N'Đã giao', N'Ấp Bình La, xã Châu Thành, tỉnh Vĩnh Long', 'VNP250503001', '2025-05-03 09:00'),
    ('GH111', 'VC005', 'DH115', 40000, '2025-05-10 13:00', N'Đã giao', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', 'GHTK250509001', '2025-05-09 10:00'),
    ('GH112', 'VC004', 'DH116', 35000, '2025-05-21 11:30', N'Đã giao', N'Ấp Phước Hảo, xã Châu Thành, tỉnh Vĩnh Long', 'JNT250520001', '2025-05-20 08:30'),
    ('GH113', 'VC002', 'DH117', 35000, '2025-06-19 15:45', N'Đã giao', N'Ấp Hòa Hảo, xã Tiểu Cần, tỉnh Vĩnh Long', 'VTP250618001', '2025-06-18 08:45'),
    ('GH114', 'VC003', 'DH118', 30000, '2025-06-28 16:45', N'Đã giao', N'Ấp Bình La, xã Châu Thành, tỉnh Vĩnh Long', 'VNP250627001', '2025-06-27 10:45'),
    ('GH115', 'VC002', 'DH119', 40000, '2025-06-29 17:30', N'Đã giao', N'Ấp Phước Hảo, xã Châu Thành, tỉnh Vĩnh Long', 'VTP250628001', '2025-06-28 10:30'),
    ('GH116', 'VC004', 'DH120', 35000, '2025-07-20 15:30', N'Đã giao', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', 'JNT250719001', '2025-07-19 08:30'),
    ('GH117', 'VC004', 'DH122', 35000, '2025-08-08 14:00', N'Đã giao', N'Ấp Phước Hảo, xã Châu Thành, tỉnh Vĩnh Long', 'JNT250807001', '2025-08-07 10:00'),
    ('GH118', 'VC005', 'DH123', 35000, '2025-08-29 13:15', N'Đã giao', N'Ấp Phước Hảo, xã Châu Thành, tỉnh Vĩnh Long', 'GHTK250828001', '2025-08-28 10:15'),
    ('GH119', 'VC001', 'DH124', 30000, '2025-09-03 17:15', N'Đã giao', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', 'GHN250902001', '2025-09-02 10:15'),
    ('GH120', 'VC002', 'DH125', 35000, '2025-09-29 11:00', N'Đã giao', N'Ấp Tân Ngại, phường Vĩnh Long, tỉnh Vĩnh Long', 'VTP250928001', '2025-09-28 08:00'),
    ('GH121', 'VC003', 'DH126', 30000, '2025-10-13 12:15', N'Đã giao', N'Ấp Tân Ngại, phường Vĩnh Long, tỉnh Vĩnh Long', 'VNP251012001', '2025-10-12 08:15'),
    ('GH122', 'VC002', 'DH127', 40000, '2025-10-15 16:45', N'Đã giao', N'Ấp Phước Hảo, xã Châu Thành, tỉnh Vĩnh Long', 'VTP251014001', '2025-10-14 10:45'),
    ('GH123', 'VC002', 'DH129', 30000, '2025-11-05 17:00', N'Đã giao', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', 'VTP251104001', '2025-11-04 10:00'),
    ('GH124', 'VC005', 'DH130', 30000, '2025-11-13 15:15', N'Đã giao', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', 'GHTK251112001', '2025-11-12 08:15'),
    ('GH125', 'VC005', 'DH131', 25000, '2025-11-14 15:00', N'Đã giao', N'Ấp Phước Hảo, xã Châu Thành, tỉnh Vĩnh Long', 'GHTK251113001', '2025-11-13 09:00'),
    ('GH126', 'VC003', 'DH132', 35000, '2025-11-29 15:15', N'Đã giao', N'Ấp Bình La, xã Châu Thành, tỉnh Vĩnh Long', 'VNP251128001', '2025-11-28 08:15'),
    ('GH127', 'VC004', 'DH133', 30000, '2025-12-08 15:30', N'Đã giao', N'Ấp Tân Ngại, phường Vĩnh Long, tỉnh Vĩnh Long', 'JNT251207001', '2025-12-07 09:30'),
    ('GH128', 'VC004', 'DH134', 40000, '2025-12-18 14:45', N'Đã giao', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', 'JNT251217001', '2025-12-17 08:45'),
    ('GH129', 'VC001', 'DH135', 35000, '2025-12-22 16:30', N'Đã giao', N'Ấp Phước Hảo, xã Châu Thành, tỉnh Vĩnh Long', 'GHN251221001', '2025-12-21 10:30'),
    ('GH130', 'VC005', 'DH136', 40000, '2025-12-24 13:00', N'Đã giao', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', 'GHTK251223001', '2025-12-23 09:00'),
    ('GH131', 'VC002', 'DH137', 35000, '2025-12-25 14:00', N'Đã giao', N'Ấp Bình La, xã Châu Thành, tỉnh Vĩnh Long', 'VTP251224001', '2025-12-24 08:00'),
    ('GH132', 'VC002', 'DH138', 25000, '2026-01-04 16:45', N'Đã giao', N'Ấp Bình La, xã Châu Thành, tỉnh Vĩnh Long', 'VTP260103001', '2026-01-03 10:45'),
    ('GH133', 'VC005', 'DH139', 30000, '2026-01-05 13:00', N'Đã giao', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', 'GHTK260104001', '2026-01-04 10:00'),
    ('GH134', 'VC005', 'DH140', 40000, '2026-01-13 14:45', N'Đã giao', N'Ấp Bình La, xã Châu Thành, tỉnh Vĩnh Long', 'GHTK260112001', '2026-01-12 10:45'),
    ('GH135', 'VC005', 'DH141', 25000, '2026-01-16 15:30', N'Đã giao', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', 'GHTK260115001', '2026-01-15 10:30'),
    ('GH136', 'VC002', 'DH142', 30000, '2026-01-18 13:30', N'Đã giao', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', 'VTP260117001', '2026-01-17 10:30'),
    ('GH137', 'VC004', 'DH143', 30000, '2026-02-04 15:30', N'Đã giao', N'Ấp Bình La, xã Châu Thành, tỉnh Vĩnh Long', 'JNT260203001', '2026-02-03 09:30'),
    ('GH138', 'VC004', 'DH144', 25000, '2026-02-10 15:30', N'Đã giao', N'Ấp Tân Ngại, phường Vĩnh Long, tỉnh Vĩnh Long', 'JNT260209001', '2026-02-09 10:30'),
    ('GH139', 'VC003', 'DH145', 35000, '2026-02-12 15:15', N'Đã giao', N'Ấp Tân Ngại, phường Vĩnh Long, tỉnh Vĩnh Long', 'VNP260211001', '2026-02-11 10:15'),
    ('GH140', 'VC003', 'DH146', 40000, '2026-02-20 12:30', N'Đã giao', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', 'VNP260219001', '2026-02-19 08:30'),
    ('GH141', 'VC001', 'DH147', 35000, '2026-03-08 16:00', N'Đã giao', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', 'GHN260307001', '2026-03-07 09:00'),
    ('GH142', 'VC005', 'DH148', 30000, '2026-03-15 13:00', N'Đã giao', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', 'GHTK260314001', '2026-03-14 09:00'),
    ('GH143', 'VC001', 'DH149', 35000, '2026-03-22 17:00', N'Đã giao', N'Ấp Tân Ngại, phường Vĩnh Long, tỉnh Vĩnh Long', 'GHN260321001', '2026-03-21 10:00'),
    ('GH144', 'VC001', 'DH150', 25000, '2026-04-13 15:45', N'Đã giao', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', 'GHN260412001', '2026-04-12 10:45'),
    ('GH145', 'VC001', 'DH151', 30000, '2026-04-16 17:00', N'Đã giao', N'Ấp Hòa Hảo, xã Tiểu Cần, tỉnh Vĩnh Long', 'GHN260415001', '2026-04-15 10:00'),
    ('GH146', 'VC001', 'DH152', 40000, '2026-04-22 15:15', N'Đã giao', N'Ấp Hòa Hảo, xã Tiểu Cần, tỉnh Vĩnh Long', 'GHN260421001', '2026-04-21 10:15'),
    ('GH147', 'VC005', 'DH153', 40000, '2026-04-23 15:45', N'Đã giao', N'Ấp Tân Ngại, phường Vĩnh Long, tỉnh Vĩnh Long', 'GHTK260422001', '2026-04-22 09:45'),
    ('GH148', 'VC001', 'DH154', 35000, '2026-05-05 16:15', N'Đã giao', N'Ấp Phước Hảo, xã Châu Thành, tỉnh Vĩnh Long', 'GHN260504001', '2026-05-04 09:15'),
    ('GH149', 'VC002', 'DH155', 35000, '2026-05-15 14:45', N'Đã giao', N'Ấp Bình La, xã Châu Thành, tỉnh Vĩnh Long', 'VTP260514001', '2026-05-14 08:45'),
    ('GH150', 'VC002', 'DH157', 25000, '2026-05-19 14:15', N'Đã giao', N'Ấp Hòa Hảo, xã Tiểu Cần, tỉnh Vĩnh Long', 'VTP260518001', '2026-05-18 09:15'),
    ('GH151', 'VC004', 'DH159', 35000, '2026-06-15 14:00', N'Đã giao', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', 'JNT260614001', '2026-06-14 08:00'),
    ('GH152', 'VC004', 'DH160', 40000, '2026-06-18 13:45', N'Đã giao', N'Ấp Tân Ngại, phường Vĩnh Long, tỉnh Vĩnh Long', 'JNT260617001', '2026-06-17 10:45'),
    ('GH153', 'VC003', 'DH161', 30000, '2026-06-21 12:30', N'Đã giao', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', 'VNP260620001', '2026-06-20 09:30'),
    ('GH154', 'VC003', 'DH162', 30000, '2026-07-12 11:15', N'Đã giao', N'Ấp Bình La, xã Châu Thành, tỉnh Vĩnh Long', 'VNP260711001', '2026-07-11 08:15'),
    ('GH155', 'VC001', 'DH163', 30000, '2026-07-20 16:45', N'Đã giao', N'Ấp Phước Hảo, xã Châu Thành, tỉnh Vĩnh Long', 'GHN260719001', '2026-07-19 09:45'),
    ('GH156', 'VC002', 'DH164', 25000, '2026-07-29 15:30', N'Đã giao', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', 'VTP260728001', '2026-07-28 10:30'),
    ('GH157', 'VC002', 'DH165', 25000, '2026-08-07 15:30', N'Đã giao', N'Ấp Tân Ngại, phường Vĩnh Long, tỉnh Vĩnh Long', 'VTP260806001', '2026-08-06 08:30'),
    ('GH158', 'VC003', 'DH166', 25000, '2026-08-11 14:15', N'Đã giao', N'Ấp Tân Ngại, phường Vĩnh Long, tỉnh Vĩnh Long', 'VNP260810001', '2026-08-10 09:15'),
    ('GH159', 'VC004', 'DH167', 35000, NULL, N'Giao thất bại', N'Ấp Hòa Hảo, xã Tiểu Cần, tỉnh Vĩnh Long', 'JNT260820001', '2026-08-20 10:00'),
    ('GH160', 'VC004', 'DH168', 35000, '2026-08-24 14:30', N'Đã giao', N'Ấp Bình La, xã Châu Thành, tỉnh Vĩnh Long', 'JNT260823001', '2026-08-23 09:30'),
    ('GH161', 'VC005', 'DH169', 40000, '2026-09-03 15:15', N'Đã giao', N'Ấp Bình La, xã Châu Thành, tỉnh Vĩnh Long', 'GHTK260902001', '2026-09-02 09:15'),
    ('GH162', 'VC004', 'DH170', 35000, '2026-09-23 13:45', N'Đã giao', N'Ấp Tân Ngại, phường Vĩnh Long, tỉnh Vĩnh Long', 'JNT260922001', '2026-09-22 10:45'),
    ('GH163', 'VC001', 'DH171', 25000, '2026-10-05 12:00', N'Đã giao', N'Ấp Tân Ngại, phường Vĩnh Long, tỉnh Vĩnh Long', 'GHN261004001', '2026-10-04 08:00'),
    ('GH164', 'VC001', 'DH172', 30000, '2026-10-07 14:00', N'Đã giao', N'Ấp Phước Hảo, xã Châu Thành, tỉnh Vĩnh Long', 'GHN261006001', '2026-10-06 10:00'),
    ('GH165', 'VC002', 'DH173', 25000, '2026-10-15 14:45', N'Đã giao', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', 'VTP261014001', '2026-10-14 09:45'),
    ('GH166', 'VC005', 'DH174', 40000, '2026-10-27 13:30', N'Đã giao', N'Ấp Hòa Hảo, xã Tiểu Cần, tỉnh Vĩnh Long', 'GHTK261026001', '2026-10-26 08:30'),
    ('GH167', 'VC002', 'DH175', 40000, '2026-11-04 15:30', N'Đã giao', N'Ấp Bình La, xã Châu Thành, tỉnh Vĩnh Long', 'VTP261103001', '2026-11-03 08:30'),
    ('GH168', 'VC002', 'DH176', 40000, '2026-11-09 15:30', N'Đã giao', N'Ấp Bình La, xã Châu Thành, tỉnh Vĩnh Long', 'VTP261108001', '2026-11-08 09:30'),
    ('GH169', 'VC004', 'DH177', 40000, '2026-11-21 15:15', N'Đã giao', N'Ấp Tân Ngại, phường Vĩnh Long, tỉnh Vĩnh Long', 'JNT261120001', '2026-11-20 08:15'),
    ('GH170', 'VC004', 'DH178', 25000, '2026-11-26 16:45', N'Đã giao', N'Ấp Phước Hảo, xã Châu Thành, tỉnh Vĩnh Long', 'JNT261125001', '2026-11-25 09:45'),
    ('GH171', 'VC005', 'DH179', 30000, '2026-11-29 15:00', N'Đã giao', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', 'GHTK261128001', '2026-11-28 10:00'),
    ('GH172', 'VC002', 'DH180', 35000, '2026-12-08 13:30', N'Đã giao', N'Ấp Phước Hảo, xã Châu Thành, tỉnh Vĩnh Long', 'VTP261207001', '2026-12-07 09:30'),
    ('GH173', 'VC001', 'DH181', 40000, NULL, N'Đang giao', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', 'GHN261212001', '2026-12-12 09:45'),
    ('GH174', 'VC005', 'DH182', 25000, NULL, N'Đang giao', N'Ấp Phước Hảo, xã Châu Thành, tỉnh Vĩnh Long', 'GHTK261213001', '2026-12-13 08:30')
) AS v (MAGIAO, MADVVC, MADH, CHIPHI, NGAYGIAO, TRANGTHAIGIAO, DIACHIGIAO, MAVANDON, NGAYGUI)
WHERE NOT EXISTS (SELECT 1 FROM GIAOHANG t WHERE t.MAGIAO = v.MAGIAO)
  AND EXISTS (SELECT 1 FROM DONHANG t WHERE t.MADH = v.MADH);

/* ---------- 19. HÀNH TRÌNH GIAO HÀNG (qua trạm trung chuyển) ---------- */
-- MAHT tự tăng nên kiểm tra theo MAGIAO: phiếu giao nào chưa có hành trình mới thêm.
INSERT INTO HANHTRINHGIAOHANG (MAGIAO, VITRI, THOIGIAN, GHICHU, TRANGTHAIHANHTRINH)
SELECT v.MAGIAO, v.VITRI, v.THOIGIAN, v.GHICHU, v.TRANGTHAI
FROM (VALUES
    ('GH101', N'Bưu cục Trà Vinh', '2025-01-06 10:30', NULL, N'Đã lấy hàng'),
    ('GH101', N'Trung tâm khai thác Vĩnh Long', '2025-01-06 15:30', NULL, N'Đến trạm trung chuyển'),
    ('GH101', N'Bưu cục Càng Long', '2025-01-07 09:30', NULL, N'Đang giao hàng'),
    ('GH101', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', '2025-01-07 13:30', NULL, N'Giao thành công'),
    ('GH102', N'Bưu cục Trà Vinh', '2025-01-07 11:30', NULL, N'Đã lấy hàng'),
    ('GH102', N'Trung tâm khai thác Vĩnh Long', '2025-01-07 16:30', NULL, N'Đến trạm trung chuyển'),
    ('GH102', N'Bưu cục Càng Long', '2025-01-08 10:30', NULL, N'Đang giao hàng'),
    ('GH102', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', '2025-01-08 13:30', NULL, N'Giao thành công'),
    ('GH103', N'Bưu cục Trà Vinh', '2025-01-07 12:30', NULL, N'Đã lấy hàng'),
    ('GH103', N'Trung tâm khai thác Vĩnh Long', '2025-01-07 17:30', NULL, N'Đến trạm trung chuyển'),
    ('GH103', N'Bưu cục Càng Long', '2025-01-08 11:30', NULL, N'Đang giao hàng'),
    ('GH103', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', '2025-01-08 15:30', NULL, N'Giao thành công'),
    ('GH104', N'Bưu cục Trà Vinh', '2025-01-18 12:45', NULL, N'Đã lấy hàng'),
    ('GH104', N'Trung tâm khai thác Vĩnh Long', '2025-01-18 17:45', NULL, N'Đến trạm trung chuyển'),
    ('GH104', N'Bưu cục Càng Long', '2025-01-19 11:45', NULL, N'Đang giao hàng'),
    ('GH104', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', '2025-01-19 16:45', NULL, N'Giao thành công'),
    ('GH105', N'Bưu cục Trà Vinh', '2025-02-16 12:00', NULL, N'Đã lấy hàng'),
    ('GH105', N'Trung tâm khai thác Vĩnh Long', '2025-02-16 17:00', NULL, N'Đến trạm trung chuyển'),
    ('GH105', N'Bưu cục Châu Thành', '2025-02-17 11:00', NULL, N'Đang giao hàng'),
    ('GH105', N'Ấp Bình La, xã Châu Thành, tỉnh Vĩnh Long', '2025-02-17 14:00', NULL, N'Giao thành công'),
    ('GH106', N'Bưu cục Trà Vinh', '2025-02-21 12:30', NULL, N'Đã lấy hàng'),
    ('GH106', N'Trung tâm khai thác Vĩnh Long', '2025-02-21 17:30', NULL, N'Đến trạm trung chuyển'),
    ('GH106', N'Bưu cục Càng Long', '2025-02-22 11:30', NULL, N'Đang giao hàng'),
    ('GH106', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', '2025-02-22 14:30', NULL, N'Giao thành công'),
    ('GH107', N'Bưu cục Trà Vinh', '2025-03-13 12:00', NULL, N'Đã lấy hàng'),
    ('GH107', N'Trung tâm khai thác Vĩnh Long', '2025-03-13 17:00', NULL, N'Đến trạm trung chuyển'),
    ('GH107', N'Bưu cục Châu Thành', '2025-03-14 11:00', NULL, N'Đang giao hàng'),
    ('GH107', N'Ấp Bình La, xã Châu Thành, tỉnh Vĩnh Long', '2025-03-14 16:00', NULL, N'Giao thành công'),
    ('GH108', N'Bưu cục Trà Vinh', '2025-04-11 12:00', NULL, N'Đã lấy hàng'),
    ('GH108', N'Trung tâm khai thác Vĩnh Long', '2025-04-11 17:00', NULL, N'Đến trạm trung chuyển'),
    ('GH108', N'Bưu cục Càng Long', '2025-04-12 11:00', NULL, N'Đang giao hàng'),
    ('GH108', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', '2025-04-12 13:00', NULL, N'Giao thành công'),
    ('GH109', N'Bưu cục Trà Vinh', '2025-04-26 11:30', NULL, N'Đã lấy hàng'),
    ('GH109', N'Trung tâm khai thác Vĩnh Long', '2025-04-26 16:30', NULL, N'Đến trạm trung chuyển'),
    ('GH109', N'Bưu cục Châu Thành', '2025-04-27 10:30', NULL, N'Đang giao hàng'),
    ('GH109', N'Ấp Bình La, xã Châu Thành, tỉnh Vĩnh Long', '2025-04-27 15:30', NULL, N'Giao thành công'),
    ('GH110', N'Bưu cục Trà Vinh', '2025-05-03 11:00', NULL, N'Đã lấy hàng'),
    ('GH110', N'Trung tâm khai thác Vĩnh Long', '2025-05-03 16:00', NULL, N'Đến trạm trung chuyển'),
    ('GH110', N'Bưu cục Châu Thành', '2025-05-04 10:00', NULL, N'Đang giao hàng'),
    ('GH110', N'Ấp Bình La, xã Châu Thành, tỉnh Vĩnh Long', '2025-05-04 15:00', NULL, N'Giao thành công'),
    ('GH111', N'Bưu cục Trà Vinh', '2025-05-09 12:00', NULL, N'Đã lấy hàng'),
    ('GH111', N'Trung tâm khai thác Vĩnh Long', '2025-05-09 17:00', NULL, N'Đến trạm trung chuyển'),
    ('GH111', N'Bưu cục Càng Long', '2025-05-10 11:00', NULL, N'Đang giao hàng'),
    ('GH111', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', '2025-05-10 13:00', NULL, N'Giao thành công'),
    ('GH112', N'Bưu cục Trà Vinh', '2025-05-20 10:30', NULL, N'Đã lấy hàng'),
    ('GH112', N'Trung tâm khai thác Vĩnh Long', '2025-05-20 15:30', NULL, N'Đến trạm trung chuyển'),
    ('GH112', N'Bưu cục Châu Thành', '2025-05-21 09:30', NULL, N'Đang giao hàng'),
    ('GH112', N'Ấp Phước Hảo, xã Châu Thành, tỉnh Vĩnh Long', '2025-05-21 11:30', NULL, N'Giao thành công'),
    ('GH113', N'Bưu cục Trà Vinh', '2025-06-18 10:45', NULL, N'Đã lấy hàng'),
    ('GH113', N'Trung tâm khai thác Vĩnh Long', '2025-06-18 15:45', NULL, N'Đến trạm trung chuyển'),
    ('GH113', N'Bưu cục Tiểu Cần', '2025-06-19 09:45', NULL, N'Đang giao hàng'),
    ('GH113', N'Ấp Hòa Hảo, xã Tiểu Cần, tỉnh Vĩnh Long', '2025-06-19 15:45', NULL, N'Giao thành công'),
    ('GH114', N'Bưu cục Trà Vinh', '2025-06-27 12:45', NULL, N'Đã lấy hàng'),
    ('GH114', N'Trung tâm khai thác Vĩnh Long', '2025-06-27 17:45', NULL, N'Đến trạm trung chuyển'),
    ('GH114', N'Bưu cục Châu Thành', '2025-06-28 11:45', NULL, N'Đang giao hàng'),
    ('GH114', N'Ấp Bình La, xã Châu Thành, tỉnh Vĩnh Long', '2025-06-28 16:45', NULL, N'Giao thành công'),
    ('GH115', N'Bưu cục Trà Vinh', '2025-06-28 12:30', NULL, N'Đã lấy hàng'),
    ('GH115', N'Trung tâm khai thác Vĩnh Long', '2025-06-28 17:30', NULL, N'Đến trạm trung chuyển'),
    ('GH115', N'Bưu cục Châu Thành', '2025-06-29 11:30', NULL, N'Đang giao hàng'),
    ('GH115', N'Ấp Phước Hảo, xã Châu Thành, tỉnh Vĩnh Long', '2025-06-29 17:30', NULL, N'Giao thành công'),
    ('GH116', N'Bưu cục Trà Vinh', '2025-07-19 10:30', NULL, N'Đã lấy hàng'),
    ('GH116', N'Trung tâm khai thác Vĩnh Long', '2025-07-19 15:30', NULL, N'Đến trạm trung chuyển'),
    ('GH116', N'Bưu cục Càng Long', '2025-07-20 09:30', NULL, N'Đang giao hàng'),
    ('GH116', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', '2025-07-20 15:30', NULL, N'Giao thành công'),
    ('GH117', N'Bưu cục Trà Vinh', '2025-08-07 12:00', NULL, N'Đã lấy hàng'),
    ('GH117', N'Trung tâm khai thác Vĩnh Long', '2025-08-07 17:00', NULL, N'Đến trạm trung chuyển'),
    ('GH117', N'Bưu cục Châu Thành', '2025-08-08 11:00', NULL, N'Đang giao hàng'),
    ('GH117', N'Ấp Phước Hảo, xã Châu Thành, tỉnh Vĩnh Long', '2025-08-08 14:00', NULL, N'Giao thành công'),
    ('GH118', N'Bưu cục Trà Vinh', '2025-08-28 12:15', NULL, N'Đã lấy hàng'),
    ('GH118', N'Trung tâm khai thác Vĩnh Long', '2025-08-28 17:15', NULL, N'Đến trạm trung chuyển'),
    ('GH118', N'Bưu cục Châu Thành', '2025-08-29 11:15', NULL, N'Đang giao hàng'),
    ('GH118', N'Ấp Phước Hảo, xã Châu Thành, tỉnh Vĩnh Long', '2025-08-29 13:15', NULL, N'Giao thành công'),
    ('GH119', N'Bưu cục Trà Vinh', '2025-09-02 12:15', NULL, N'Đã lấy hàng'),
    ('GH119', N'Trung tâm khai thác Vĩnh Long', '2025-09-02 17:15', NULL, N'Đến trạm trung chuyển'),
    ('GH119', N'Bưu cục Càng Long', '2025-09-03 11:15', NULL, N'Đang giao hàng'),
    ('GH119', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', '2025-09-03 17:15', NULL, N'Giao thành công'),
    ('GH120', N'Bưu cục Trà Vinh', '2025-09-28 10:00', NULL, N'Đã lấy hàng'),
    ('GH120', N'Trung tâm khai thác Vĩnh Long', '2025-09-28 15:00', NULL, N'Đến trạm trung chuyển'),
    ('GH120', N'Bưu cục Vĩnh Long', '2025-09-29 09:00', NULL, N'Đang giao hàng'),
    ('GH120', N'Ấp Tân Ngại, phường Vĩnh Long, tỉnh Vĩnh Long', '2025-09-29 11:00', NULL, N'Giao thành công'),
    ('GH121', N'Bưu cục Trà Vinh', '2025-10-12 10:15', NULL, N'Đã lấy hàng'),
    ('GH121', N'Trung tâm khai thác Vĩnh Long', '2025-10-12 15:15', NULL, N'Đến trạm trung chuyển'),
    ('GH121', N'Bưu cục Vĩnh Long', '2025-10-13 09:15', NULL, N'Đang giao hàng'),
    ('GH121', N'Ấp Tân Ngại, phường Vĩnh Long, tỉnh Vĩnh Long', '2025-10-13 12:15', NULL, N'Giao thành công'),
    ('GH122', N'Bưu cục Trà Vinh', '2025-10-14 12:45', NULL, N'Đã lấy hàng'),
    ('GH122', N'Trung tâm khai thác Vĩnh Long', '2025-10-14 17:45', NULL, N'Đến trạm trung chuyển'),
    ('GH122', N'Bưu cục Châu Thành', '2025-10-15 11:45', NULL, N'Đang giao hàng'),
    ('GH122', N'Ấp Phước Hảo, xã Châu Thành, tỉnh Vĩnh Long', '2025-10-15 16:45', NULL, N'Giao thành công'),
    ('GH123', N'Bưu cục Trà Vinh', '2025-11-04 12:00', NULL, N'Đã lấy hàng'),
    ('GH123', N'Trung tâm khai thác Vĩnh Long', '2025-11-04 17:00', NULL, N'Đến trạm trung chuyển'),
    ('GH123', N'Bưu cục Càng Long', '2025-11-05 11:00', NULL, N'Đang giao hàng'),
    ('GH123', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', '2025-11-05 17:00', NULL, N'Giao thành công'),
    ('GH124', N'Bưu cục Trà Vinh', '2025-11-12 10:15', NULL, N'Đã lấy hàng'),
    ('GH124', N'Trung tâm khai thác Vĩnh Long', '2025-11-12 15:15', NULL, N'Đến trạm trung chuyển'),
    ('GH124', N'Bưu cục Càng Long', '2025-11-13 09:15', NULL, N'Đang giao hàng'),
    ('GH124', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', '2025-11-13 15:15', NULL, N'Giao thành công'),
    ('GH125', N'Bưu cục Trà Vinh', '2025-11-13 11:00', NULL, N'Đã lấy hàng'),
    ('GH125', N'Trung tâm khai thác Vĩnh Long', '2025-11-13 16:00', NULL, N'Đến trạm trung chuyển'),
    ('GH125', N'Bưu cục Châu Thành', '2025-11-14 10:00', NULL, N'Đang giao hàng'),
    ('GH125', N'Ấp Phước Hảo, xã Châu Thành, tỉnh Vĩnh Long', '2025-11-14 15:00', NULL, N'Giao thành công'),
    ('GH126', N'Bưu cục Trà Vinh', '2025-11-28 10:15', NULL, N'Đã lấy hàng'),
    ('GH126', N'Trung tâm khai thác Vĩnh Long', '2025-11-28 15:15', NULL, N'Đến trạm trung chuyển'),
    ('GH126', N'Bưu cục Châu Thành', '2025-11-29 09:15', NULL, N'Đang giao hàng'),
    ('GH126', N'Ấp Bình La, xã Châu Thành, tỉnh Vĩnh Long', '2025-11-29 15:15', NULL, N'Giao thành công'),
    ('GH127', N'Bưu cục Trà Vinh', '2025-12-07 11:30', NULL, N'Đã lấy hàng'),
    ('GH127', N'Trung tâm khai thác Vĩnh Long', '2025-12-07 16:30', NULL, N'Đến trạm trung chuyển'),
    ('GH127', N'Bưu cục Vĩnh Long', '2025-12-08 10:30', NULL, N'Đang giao hàng'),
    ('GH127', N'Ấp Tân Ngại, phường Vĩnh Long, tỉnh Vĩnh Long', '2025-12-08 15:30', NULL, N'Giao thành công'),
    ('GH128', N'Bưu cục Trà Vinh', '2025-12-17 10:45', NULL, N'Đã lấy hàng'),
    ('GH128', N'Trung tâm khai thác Vĩnh Long', '2025-12-17 15:45', NULL, N'Đến trạm trung chuyển'),
    ('GH128', N'Bưu cục Càng Long', '2025-12-18 09:45', NULL, N'Đang giao hàng'),
    ('GH128', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', '2025-12-18 14:45', NULL, N'Giao thành công'),
    ('GH129', N'Bưu cục Trà Vinh', '2025-12-21 12:30', NULL, N'Đã lấy hàng'),
    ('GH129', N'Trung tâm khai thác Vĩnh Long', '2025-12-21 17:30', NULL, N'Đến trạm trung chuyển'),
    ('GH129', N'Bưu cục Châu Thành', '2025-12-22 11:30', NULL, N'Đang giao hàng'),
    ('GH129', N'Ấp Phước Hảo, xã Châu Thành, tỉnh Vĩnh Long', '2025-12-22 16:30', NULL, N'Giao thành công'),
    ('GH130', N'Bưu cục Trà Vinh', '2025-12-23 11:00', NULL, N'Đã lấy hàng'),
    ('GH130', N'Trung tâm khai thác Vĩnh Long', '2025-12-23 16:00', NULL, N'Đến trạm trung chuyển'),
    ('GH130', N'Bưu cục Càng Long', '2025-12-24 10:00', NULL, N'Đang giao hàng'),
    ('GH130', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', '2025-12-24 13:00', NULL, N'Giao thành công'),
    ('GH131', N'Bưu cục Trà Vinh', '2025-12-24 10:00', NULL, N'Đã lấy hàng'),
    ('GH131', N'Trung tâm khai thác Vĩnh Long', '2025-12-24 15:00', NULL, N'Đến trạm trung chuyển'),
    ('GH131', N'Bưu cục Châu Thành', '2025-12-25 09:00', NULL, N'Đang giao hàng'),
    ('GH131', N'Ấp Bình La, xã Châu Thành, tỉnh Vĩnh Long', '2025-12-25 14:00', NULL, N'Giao thành công'),
    ('GH132', N'Bưu cục Trà Vinh', '2026-01-03 12:45', NULL, N'Đã lấy hàng'),
    ('GH132', N'Trung tâm khai thác Vĩnh Long', '2026-01-03 17:45', NULL, N'Đến trạm trung chuyển'),
    ('GH132', N'Bưu cục Châu Thành', '2026-01-04 11:45', NULL, N'Đang giao hàng'),
    ('GH132', N'Ấp Bình La, xã Châu Thành, tỉnh Vĩnh Long', '2026-01-04 16:45', NULL, N'Giao thành công'),
    ('GH133', N'Bưu cục Trà Vinh', '2026-01-04 12:00', NULL, N'Đã lấy hàng'),
    ('GH133', N'Trung tâm khai thác Vĩnh Long', '2026-01-04 17:00', NULL, N'Đến trạm trung chuyển'),
    ('GH133', N'Bưu cục Càng Long', '2026-01-05 11:00', NULL, N'Đang giao hàng'),
    ('GH133', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', '2026-01-05 13:00', NULL, N'Giao thành công'),
    ('GH134', N'Bưu cục Trà Vinh', '2026-01-12 12:45', NULL, N'Đã lấy hàng'),
    ('GH134', N'Trung tâm khai thác Vĩnh Long', '2026-01-12 17:45', NULL, N'Đến trạm trung chuyển'),
    ('GH134', N'Bưu cục Châu Thành', '2026-01-13 11:45', NULL, N'Đang giao hàng'),
    ('GH134', N'Ấp Bình La, xã Châu Thành, tỉnh Vĩnh Long', '2026-01-13 14:45', NULL, N'Giao thành công'),
    ('GH135', N'Bưu cục Trà Vinh', '2026-01-15 12:30', NULL, N'Đã lấy hàng'),
    ('GH135', N'Trung tâm khai thác Vĩnh Long', '2026-01-15 17:30', NULL, N'Đến trạm trung chuyển'),
    ('GH135', N'Bưu cục Càng Long', '2026-01-16 11:30', NULL, N'Đang giao hàng'),
    ('GH135', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', '2026-01-16 15:30', NULL, N'Giao thành công'),
    ('GH136', N'Bưu cục Trà Vinh', '2026-01-17 12:30', NULL, N'Đã lấy hàng'),
    ('GH136', N'Trung tâm khai thác Vĩnh Long', '2026-01-17 17:30', NULL, N'Đến trạm trung chuyển'),
    ('GH136', N'Bưu cục Càng Long', '2026-01-18 11:30', NULL, N'Đang giao hàng'),
    ('GH136', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', '2026-01-18 13:30', NULL, N'Giao thành công'),
    ('GH137', N'Bưu cục Trà Vinh', '2026-02-03 11:30', NULL, N'Đã lấy hàng'),
    ('GH137', N'Trung tâm khai thác Vĩnh Long', '2026-02-03 16:30', NULL, N'Đến trạm trung chuyển'),
    ('GH137', N'Bưu cục Châu Thành', '2026-02-04 10:30', NULL, N'Đang giao hàng'),
    ('GH137', N'Ấp Bình La, xã Châu Thành, tỉnh Vĩnh Long', '2026-02-04 15:30', NULL, N'Giao thành công'),
    ('GH138', N'Bưu cục Trà Vinh', '2026-02-09 12:30', NULL, N'Đã lấy hàng'),
    ('GH138', N'Trung tâm khai thác Vĩnh Long', '2026-02-09 17:30', NULL, N'Đến trạm trung chuyển'),
    ('GH138', N'Bưu cục Vĩnh Long', '2026-02-10 11:30', NULL, N'Đang giao hàng'),
    ('GH138', N'Ấp Tân Ngại, phường Vĩnh Long, tỉnh Vĩnh Long', '2026-02-10 15:30', NULL, N'Giao thành công'),
    ('GH139', N'Bưu cục Trà Vinh', '2026-02-11 12:15', NULL, N'Đã lấy hàng'),
    ('GH139', N'Trung tâm khai thác Vĩnh Long', '2026-02-11 17:15', NULL, N'Đến trạm trung chuyển'),
    ('GH139', N'Bưu cục Vĩnh Long', '2026-02-12 11:15', NULL, N'Đang giao hàng'),
    ('GH139', N'Ấp Tân Ngại, phường Vĩnh Long, tỉnh Vĩnh Long', '2026-02-12 15:15', NULL, N'Giao thành công'),
    ('GH140', N'Bưu cục Trà Vinh', '2026-02-19 10:30', NULL, N'Đã lấy hàng'),
    ('GH140', N'Trung tâm khai thác Vĩnh Long', '2026-02-19 15:30', NULL, N'Đến trạm trung chuyển'),
    ('GH140', N'Bưu cục Càng Long', '2026-02-20 09:30', NULL, N'Đang giao hàng'),
    ('GH140', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', '2026-02-20 12:30', NULL, N'Giao thành công'),
    ('GH141', N'Bưu cục Trà Vinh', '2026-03-07 11:00', NULL, N'Đã lấy hàng'),
    ('GH141', N'Trung tâm khai thác Vĩnh Long', '2026-03-07 16:00', NULL, N'Đến trạm trung chuyển'),
    ('GH141', N'Bưu cục Càng Long', '2026-03-08 10:00', NULL, N'Đang giao hàng'),
    ('GH141', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', '2026-03-08 16:00', NULL, N'Giao thành công'),
    ('GH142', N'Bưu cục Trà Vinh', '2026-03-14 11:00', NULL, N'Đã lấy hàng'),
    ('GH142', N'Trung tâm khai thác Vĩnh Long', '2026-03-14 16:00', NULL, N'Đến trạm trung chuyển'),
    ('GH142', N'Bưu cục Càng Long', '2026-03-15 10:00', NULL, N'Đang giao hàng'),
    ('GH142', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', '2026-03-15 13:00', NULL, N'Giao thành công'),
    ('GH143', N'Bưu cục Trà Vinh', '2026-03-21 12:00', NULL, N'Đã lấy hàng'),
    ('GH143', N'Trung tâm khai thác Vĩnh Long', '2026-03-21 17:00', NULL, N'Đến trạm trung chuyển'),
    ('GH143', N'Bưu cục Vĩnh Long', '2026-03-22 11:00', NULL, N'Đang giao hàng'),
    ('GH143', N'Ấp Tân Ngại, phường Vĩnh Long, tỉnh Vĩnh Long', '2026-03-22 17:00', NULL, N'Giao thành công'),
    ('GH144', N'Bưu cục Trà Vinh', '2026-04-12 12:45', NULL, N'Đã lấy hàng'),
    ('GH144', N'Trung tâm khai thác Vĩnh Long', '2026-04-12 17:45', NULL, N'Đến trạm trung chuyển'),
    ('GH144', N'Bưu cục Càng Long', '2026-04-13 11:45', NULL, N'Đang giao hàng'),
    ('GH144', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', '2026-04-13 15:45', NULL, N'Giao thành công'),
    ('GH145', N'Bưu cục Trà Vinh', '2026-04-15 12:00', NULL, N'Đã lấy hàng'),
    ('GH145', N'Trung tâm khai thác Vĩnh Long', '2026-04-15 17:00', NULL, N'Đến trạm trung chuyển'),
    ('GH145', N'Bưu cục Tiểu Cần', '2026-04-16 11:00', NULL, N'Đang giao hàng'),
    ('GH145', N'Ấp Hòa Hảo, xã Tiểu Cần, tỉnh Vĩnh Long', '2026-04-16 17:00', NULL, N'Giao thành công'),
    ('GH146', N'Bưu cục Trà Vinh', '2026-04-21 12:15', NULL, N'Đã lấy hàng'),
    ('GH146', N'Trung tâm khai thác Vĩnh Long', '2026-04-21 17:15', NULL, N'Đến trạm trung chuyển'),
    ('GH146', N'Bưu cục Tiểu Cần', '2026-04-22 11:15', NULL, N'Đang giao hàng'),
    ('GH146', N'Ấp Hòa Hảo, xã Tiểu Cần, tỉnh Vĩnh Long', '2026-04-22 15:15', NULL, N'Giao thành công'),
    ('GH147', N'Bưu cục Trà Vinh', '2026-04-22 11:45', NULL, N'Đã lấy hàng'),
    ('GH147', N'Trung tâm khai thác Vĩnh Long', '2026-04-22 16:45', NULL, N'Đến trạm trung chuyển'),
    ('GH147', N'Bưu cục Vĩnh Long', '2026-04-23 10:45', NULL, N'Đang giao hàng'),
    ('GH147', N'Ấp Tân Ngại, phường Vĩnh Long, tỉnh Vĩnh Long', '2026-04-23 15:45', NULL, N'Giao thành công'),
    ('GH148', N'Bưu cục Trà Vinh', '2026-05-04 11:15', NULL, N'Đã lấy hàng'),
    ('GH148', N'Trung tâm khai thác Vĩnh Long', '2026-05-04 16:15', NULL, N'Đến trạm trung chuyển'),
    ('GH148', N'Bưu cục Châu Thành', '2026-05-05 10:15', NULL, N'Đang giao hàng'),
    ('GH148', N'Ấp Phước Hảo, xã Châu Thành, tỉnh Vĩnh Long', '2026-05-05 16:15', NULL, N'Giao thành công'),
    ('GH149', N'Bưu cục Trà Vinh', '2026-05-14 10:45', NULL, N'Đã lấy hàng'),
    ('GH149', N'Trung tâm khai thác Vĩnh Long', '2026-05-14 15:45', NULL, N'Đến trạm trung chuyển'),
    ('GH149', N'Bưu cục Châu Thành', '2026-05-15 09:45', NULL, N'Đang giao hàng'),
    ('GH149', N'Ấp Bình La, xã Châu Thành, tỉnh Vĩnh Long', '2026-05-15 14:45', NULL, N'Giao thành công'),
    ('GH150', N'Bưu cục Trà Vinh', '2026-05-18 11:15', NULL, N'Đã lấy hàng'),
    ('GH150', N'Trung tâm khai thác Vĩnh Long', '2026-05-18 16:15', NULL, N'Đến trạm trung chuyển'),
    ('GH150', N'Bưu cục Tiểu Cần', '2026-05-19 10:15', NULL, N'Đang giao hàng'),
    ('GH150', N'Ấp Hòa Hảo, xã Tiểu Cần, tỉnh Vĩnh Long', '2026-05-19 14:15', NULL, N'Giao thành công'),
    ('GH151', N'Bưu cục Trà Vinh', '2026-06-14 10:00', NULL, N'Đã lấy hàng'),
    ('GH151', N'Trung tâm khai thác Vĩnh Long', '2026-06-14 15:00', NULL, N'Đến trạm trung chuyển'),
    ('GH151', N'Bưu cục Càng Long', '2026-06-15 09:00', NULL, N'Đang giao hàng'),
    ('GH151', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', '2026-06-15 14:00', NULL, N'Giao thành công'),
    ('GH152', N'Bưu cục Trà Vinh', '2026-06-17 12:45', NULL, N'Đã lấy hàng'),
    ('GH152', N'Trung tâm khai thác Vĩnh Long', '2026-06-17 17:45', NULL, N'Đến trạm trung chuyển'),
    ('GH152', N'Bưu cục Vĩnh Long', '2026-06-18 11:45', NULL, N'Đang giao hàng'),
    ('GH152', N'Ấp Tân Ngại, phường Vĩnh Long, tỉnh Vĩnh Long', '2026-06-18 13:45', NULL, N'Giao thành công'),
    ('GH153', N'Bưu cục Trà Vinh', '2026-06-20 11:30', NULL, N'Đã lấy hàng'),
    ('GH153', N'Trung tâm khai thác Vĩnh Long', '2026-06-20 16:30', NULL, N'Đến trạm trung chuyển'),
    ('GH153', N'Bưu cục Càng Long', '2026-06-21 10:30', NULL, N'Đang giao hàng'),
    ('GH153', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', '2026-06-21 12:30', NULL, N'Giao thành công'),
    ('GH154', N'Bưu cục Trà Vinh', '2026-07-11 10:15', NULL, N'Đã lấy hàng'),
    ('GH154', N'Trung tâm khai thác Vĩnh Long', '2026-07-11 15:15', NULL, N'Đến trạm trung chuyển'),
    ('GH154', N'Bưu cục Châu Thành', '2026-07-12 09:15', NULL, N'Đang giao hàng'),
    ('GH154', N'Ấp Bình La, xã Châu Thành, tỉnh Vĩnh Long', '2026-07-12 11:15', NULL, N'Giao thành công'),
    ('GH155', N'Bưu cục Trà Vinh', '2026-07-19 11:45', NULL, N'Đã lấy hàng'),
    ('GH155', N'Trung tâm khai thác Vĩnh Long', '2026-07-19 16:45', NULL, N'Đến trạm trung chuyển'),
    ('GH155', N'Bưu cục Châu Thành', '2026-07-20 10:45', NULL, N'Đang giao hàng'),
    ('GH155', N'Ấp Phước Hảo, xã Châu Thành, tỉnh Vĩnh Long', '2026-07-20 16:45', NULL, N'Giao thành công'),
    ('GH156', N'Bưu cục Trà Vinh', '2026-07-28 12:30', NULL, N'Đã lấy hàng'),
    ('GH156', N'Trung tâm khai thác Vĩnh Long', '2026-07-28 17:30', NULL, N'Đến trạm trung chuyển'),
    ('GH156', N'Bưu cục Càng Long', '2026-07-29 11:30', NULL, N'Đang giao hàng'),
    ('GH156', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', '2026-07-29 15:30', NULL, N'Giao thành công'),
    ('GH157', N'Bưu cục Trà Vinh', '2026-08-06 10:30', NULL, N'Đã lấy hàng'),
    ('GH157', N'Trung tâm khai thác Vĩnh Long', '2026-08-06 15:30', NULL, N'Đến trạm trung chuyển'),
    ('GH157', N'Bưu cục Vĩnh Long', '2026-08-07 09:30', NULL, N'Đang giao hàng'),
    ('GH157', N'Ấp Tân Ngại, phường Vĩnh Long, tỉnh Vĩnh Long', '2026-08-07 15:30', NULL, N'Giao thành công'),
    ('GH158', N'Bưu cục Trà Vinh', '2026-08-10 11:15', NULL, N'Đã lấy hàng'),
    ('GH158', N'Trung tâm khai thác Vĩnh Long', '2026-08-10 16:15', NULL, N'Đến trạm trung chuyển'),
    ('GH158', N'Bưu cục Vĩnh Long', '2026-08-11 10:15', NULL, N'Đang giao hàng'),
    ('GH158', N'Ấp Tân Ngại, phường Vĩnh Long, tỉnh Vĩnh Long', '2026-08-11 14:15', NULL, N'Giao thành công'),
    ('GH159', N'Bưu cục Trà Vinh', '2026-08-20 12:00', NULL, N'Đã lấy hàng'),
    ('GH159', N'Trung tâm khai thác Vĩnh Long', '2026-08-20 17:00', NULL, N'Đến trạm trung chuyển'),
    ('GH159', N'Bưu cục Tiểu Cần', '2026-08-21 11:00', NULL, N'Đang giao hàng'),
    ('GH159', N'Ấp Hòa Hảo, xã Tiểu Cần, tỉnh Vĩnh Long', '2026-08-21 16:00', N'Không liên lạc được người nhận, hàng hoàn về cửa hàng', N'Giao thất bại'),
    ('GH160', N'Bưu cục Trà Vinh', '2026-08-23 11:30', NULL, N'Đã lấy hàng'),
    ('GH160', N'Trung tâm khai thác Vĩnh Long', '2026-08-23 16:30', NULL, N'Đến trạm trung chuyển'),
    ('GH160', N'Bưu cục Châu Thành', '2026-08-24 10:30', NULL, N'Đang giao hàng'),
    ('GH160', N'Ấp Bình La, xã Châu Thành, tỉnh Vĩnh Long', '2026-08-24 14:30', NULL, N'Giao thành công'),
    ('GH161', N'Bưu cục Trà Vinh', '2026-09-02 11:15', NULL, N'Đã lấy hàng'),
    ('GH161', N'Trung tâm khai thác Vĩnh Long', '2026-09-02 16:15', NULL, N'Đến trạm trung chuyển'),
    ('GH161', N'Bưu cục Châu Thành', '2026-09-03 10:15', NULL, N'Đang giao hàng'),
    ('GH161', N'Ấp Bình La, xã Châu Thành, tỉnh Vĩnh Long', '2026-09-03 15:15', NULL, N'Giao thành công'),
    ('GH162', N'Bưu cục Trà Vinh', '2026-09-22 12:45', NULL, N'Đã lấy hàng'),
    ('GH162', N'Trung tâm khai thác Vĩnh Long', '2026-09-22 17:45', NULL, N'Đến trạm trung chuyển'),
    ('GH162', N'Bưu cục Vĩnh Long', '2026-09-23 11:45', NULL, N'Đang giao hàng'),
    ('GH162', N'Ấp Tân Ngại, phường Vĩnh Long, tỉnh Vĩnh Long', '2026-09-23 13:45', NULL, N'Giao thành công'),
    ('GH163', N'Bưu cục Trà Vinh', '2026-10-04 10:00', NULL, N'Đã lấy hàng'),
    ('GH163', N'Trung tâm khai thác Vĩnh Long', '2026-10-04 15:00', NULL, N'Đến trạm trung chuyển'),
    ('GH163', N'Bưu cục Vĩnh Long', '2026-10-05 09:00', NULL, N'Đang giao hàng'),
    ('GH163', N'Ấp Tân Ngại, phường Vĩnh Long, tỉnh Vĩnh Long', '2026-10-05 12:00', NULL, N'Giao thành công'),
    ('GH164', N'Bưu cục Trà Vinh', '2026-10-06 12:00', NULL, N'Đã lấy hàng'),
    ('GH164', N'Trung tâm khai thác Vĩnh Long', '2026-10-06 17:00', NULL, N'Đến trạm trung chuyển'),
    ('GH164', N'Bưu cục Châu Thành', '2026-10-07 11:00', NULL, N'Đang giao hàng'),
    ('GH164', N'Ấp Phước Hảo, xã Châu Thành, tỉnh Vĩnh Long', '2026-10-07 14:00', NULL, N'Giao thành công'),
    ('GH165', N'Bưu cục Trà Vinh', '2026-10-14 11:45', NULL, N'Đã lấy hàng'),
    ('GH165', N'Trung tâm khai thác Vĩnh Long', '2026-10-14 16:45', NULL, N'Đến trạm trung chuyển'),
    ('GH165', N'Bưu cục Càng Long', '2026-10-15 10:45', NULL, N'Đang giao hàng'),
    ('GH165', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', '2026-10-15 14:45', NULL, N'Giao thành công'),
    ('GH166', N'Bưu cục Trà Vinh', '2026-10-26 10:30', NULL, N'Đã lấy hàng'),
    ('GH166', N'Trung tâm khai thác Vĩnh Long', '2026-10-26 15:30', NULL, N'Đến trạm trung chuyển'),
    ('GH166', N'Bưu cục Tiểu Cần', '2026-10-27 09:30', NULL, N'Đang giao hàng'),
    ('GH166', N'Ấp Hòa Hảo, xã Tiểu Cần, tỉnh Vĩnh Long', '2026-10-27 13:30', NULL, N'Giao thành công'),
    ('GH167', N'Bưu cục Trà Vinh', '2026-11-03 10:30', NULL, N'Đã lấy hàng'),
    ('GH167', N'Trung tâm khai thác Vĩnh Long', '2026-11-03 15:30', NULL, N'Đến trạm trung chuyển'),
    ('GH167', N'Bưu cục Châu Thành', '2026-11-04 09:30', NULL, N'Đang giao hàng'),
    ('GH167', N'Ấp Bình La, xã Châu Thành, tỉnh Vĩnh Long', '2026-11-04 15:30', NULL, N'Giao thành công'),
    ('GH168', N'Bưu cục Trà Vinh', '2026-11-08 11:30', NULL, N'Đã lấy hàng'),
    ('GH168', N'Trung tâm khai thác Vĩnh Long', '2026-11-08 16:30', NULL, N'Đến trạm trung chuyển'),
    ('GH168', N'Bưu cục Châu Thành', '2026-11-09 10:30', NULL, N'Đang giao hàng'),
    ('GH168', N'Ấp Bình La, xã Châu Thành, tỉnh Vĩnh Long', '2026-11-09 15:30', NULL, N'Giao thành công'),
    ('GH169', N'Bưu cục Trà Vinh', '2026-11-20 10:15', NULL, N'Đã lấy hàng'),
    ('GH169', N'Trung tâm khai thác Vĩnh Long', '2026-11-20 15:15', NULL, N'Đến trạm trung chuyển'),
    ('GH169', N'Bưu cục Vĩnh Long', '2026-11-21 09:15', NULL, N'Đang giao hàng'),
    ('GH169', N'Ấp Tân Ngại, phường Vĩnh Long, tỉnh Vĩnh Long', '2026-11-21 15:15', NULL, N'Giao thành công'),
    ('GH170', N'Bưu cục Trà Vinh', '2026-11-25 11:45', NULL, N'Đã lấy hàng'),
    ('GH170', N'Trung tâm khai thác Vĩnh Long', '2026-11-25 16:45', NULL, N'Đến trạm trung chuyển'),
    ('GH170', N'Bưu cục Châu Thành', '2026-11-26 10:45', NULL, N'Đang giao hàng'),
    ('GH170', N'Ấp Phước Hảo, xã Châu Thành, tỉnh Vĩnh Long', '2026-11-26 16:45', NULL, N'Giao thành công'),
    ('GH171', N'Bưu cục Trà Vinh', '2026-11-28 12:00', NULL, N'Đã lấy hàng'),
    ('GH171', N'Trung tâm khai thác Vĩnh Long', '2026-11-28 17:00', NULL, N'Đến trạm trung chuyển'),
    ('GH171', N'Bưu cục Càng Long', '2026-11-29 11:00', NULL, N'Đang giao hàng'),
    ('GH171', N'Ấp Long Bình, xã Càng Long, tỉnh Vĩnh Long', '2026-11-29 15:00', NULL, N'Giao thành công'),
    ('GH172', N'Bưu cục Trà Vinh', '2026-12-07 11:30', NULL, N'Đã lấy hàng'),
    ('GH172', N'Trung tâm khai thác Vĩnh Long', '2026-12-07 16:30', NULL, N'Đến trạm trung chuyển'),
    ('GH172', N'Bưu cục Châu Thành', '2026-12-08 10:30', NULL, N'Đang giao hàng'),
    ('GH172', N'Ấp Phước Hảo, xã Châu Thành, tỉnh Vĩnh Long', '2026-12-08 13:30', NULL, N'Giao thành công'),
    ('GH173', N'Bưu cục Trà Vinh', '2026-12-12 11:45', NULL, N'Đã lấy hàng'),
    ('GH173', N'Trung tâm khai thác Vĩnh Long', '2026-12-12 16:45', NULL, N'Đến trạm trung chuyển'),
    ('GH174', N'Bưu cục Trà Vinh', '2026-12-13 10:30', NULL, N'Đã lấy hàng'),
    ('GH174', N'Trung tâm khai thác Vĩnh Long', '2026-12-13 15:30', NULL, N'Đến trạm trung chuyển')
) AS v (MAGIAO, VITRI, THOIGIAN, GHICHU, TRANGTHAI)
WHERE NOT EXISTS (SELECT 1 FROM HANHTRINHGIAOHANG t WHERE t.MAGIAO = v.MAGIAO)
  AND EXISTS (SELECT 1 FROM GIAOHANG t WHERE t.MAGIAO = v.MAGIAO);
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
UNION ALL SELECT N'DONVIVANCHUYEN', COUNT(*) FROM DONVIVANCHUYEN
UNION ALL SELECT N'TAIKHOAN',     COUNT(*) FROM TAIKHOAN
UNION ALL SELECT N'KHACHHANG',    COUNT(*) FROM KHACHHANG
UNION ALL SELECT N'NHACUNGCAP',   COUNT(*) FROM NHACUNGCAP
UNION ALL SELECT N'PHIEUNHAP',    COUNT(*) FROM PHIEUNHAP
UNION ALL SELECT N'CHI_TIET_PHIEU_NHAP', COUNT(*) FROM CHI_TIET_PHIEU_NHAP
UNION ALL SELECT N'DONHANG',      COUNT(*) FROM DONHANG
UNION ALL SELECT N'CHI_TIET_DON_HANG', COUNT(*) FROM CHI_TIET_DON_HANG
UNION ALL SELECT N'GIAOHANG',     COUNT(*) FROM GIAOHANG
UNION ALL SELECT N'HANHTRINHGIAOHANG', COUNT(*) FROM HANHTRINHGIAOHANG;
GO

/* =====================================================================
   (TÙY CHỌN) XÓA DỮ LIỆU MẪU trước khi nhập dữ liệu thật.
   Bỏ dấu chú thích rồi chạy riêng đoạn này. Xóa bảng con trước, bảng cha sau.
   Sản phẩm đã có trong đơn hàng / phiếu nhập thì không xóa được (lỗi khóa ngoại).
   Chỉ xóa đúng dải mã mẫu (vd DH101–DH185); đơn, phiếu tạo trên web (DH186...) giữ nguyên.
   Tài khoản admin giữ lại (chương trình cần để đăng nhập).
   =====================================================================
DELETE FROM HANHTRINHGIAOHANG   WHERE MAGIAO  BETWEEN 'GH101' AND 'GH174';
DELETE FROM GIAOHANG            WHERE MAGIAO  BETWEEN 'GH101' AND 'GH174';
DELETE FROM CHI_TIET_DON_HANG   WHERE MADH    BETWEEN 'DH101' AND 'DH185';
DELETE FROM DONHANG             WHERE MADH    BETWEEN 'DH101' AND 'DH185';
DELETE FROM KHACHHANG           WHERE MAKH    BETWEEN 'KH101' AND 'KH105';
DELETE FROM TAIKHOAN            WHERE MATK    BETWEEN 'TK101' AND 'TK105';
DELETE FROM CHI_TIET_PHIEU_NHAP WHERE MAPHIEU BETWEEN 'PN101' AND 'PN123';
DELETE FROM PHIEUNHAP           WHERE MAPHIEU BETWEEN 'PN101' AND 'PN123';
DELETE FROM NHACUNGCAP          WHERE MANCC   BETWEEN 'CC101' AND 'CC104';
DELETE FROM DONVIVANCHUYEN WHERE MADVVC IN ('VC001','VC002','VC003','VC004','VC005');
DELETE FROM AP_DUNG_CHO   WHERE MASP BETWEEN 'SP001' AND 'SP032';
DELETE FROM CO_CONG_DUNG  WHERE MASP BETWEEN 'SP001' AND 'SP032';
DELETE FROM CO_THANH_PHAN WHERE MASP BETWEEN 'SP001' AND 'SP032';
DELETE FROM SANPHAM       WHERE MASP BETWEEN 'SP001' AND 'SP032';
DELETE FROM NHOMCAYTRONG WHERE MANHOMCAY    IN ('NC001','NC002','NC003','NC004','NC005','NC006','NC007');
DELETE FROM CONGDUNG     WHERE MACONGDUNG   IN ('CD001','CD002','CD003','CD004','CD005','CD006','CD007','CD008');
DELETE FROM THANHPHAN    WHERE MATHANHPHAN  IN ('TP001','TP002','TP003','TP004','TP005','TP006','TP007','TP008');
DELETE FROM THUONGHIEU   WHERE MATHUONGHIEU IN ('TH001','TH002','TH003','TH004','TH005','TH006','TH007','TH008','TH009','TH010','TH011');
DELETE FROM NHOMSANPHAM  WHERE MANHOM       IN ('NH001','NH002','NH003','NH004','NH005','NH006','NH007','NH008');
*/
