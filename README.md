# Website quản lý cửa hàng vật tư nông nghiệp (phân bón)

Đồ án chuyên ngành – Đại học Trà Vinh. Xây dựng bằng **ASP.NET Core MVC (.NET 9)**, **SQL Server**, **Entity Framework Core** (Database First), giao diện **Bootstrap 5** + icon **Font Awesome 6** + font **Be Vietnam Pro** (tất cả tải sẵn trong project, không cần Internet).

## Trạng thái: đã hoàn thành (28/12/2026)

Đã làm xong cả 4 tiến độ theo kế hoạch và đối chiếu lại đủ các yêu cầu của đề tài:

- **Phần quản trị:**
  - danh mục nhóm sản phẩm, thương hiệu, thành phần, công dụng, nhóm cây trồng;
  - sản phẩm phân bón kèm thành phần, công dụng, thời điểm và khối lượng bón theo cây trồng;
  - đơn hàng, giao hàng qua đơn vị vận chuyển (hành trình qua các trạm), khách hàng, nhà cung cấp và phiếu nhập kho;
  - báo cáo doanh thu và nhập – xuất – tồn theo quý / năm, in được khổ A4.
- **Phần người dùng:** xem, tìm, lọc sản phẩm theo nhóm, thương hiệu, công dụng, cây trồng; giỏ hàng (Session + Cookie); đặt hàng; thanh toán mô phỏng; theo dõi đơn và hành trình giao hàng.
- **Kỹ thuật:**
  - hai giao diện (Master page) riêng cho người dùng và quản trị;
  - phân quyền 2 nhóm Admin / Khách hàng;
  - mật khẩu lưu dạng băm;
  - số liệu báo cáo tính bằng **stored procedure T-SQL**.

Ảnh và thông tin của các sản phẩm mẫu lấy theo sản phẩm đang bán trên thị trường, chỉ dùng làm ví dụ minh họa (đề tài cho phép).

## Tiến độ 2 (09/11 – 15/11) – đã hoàn thành

- Khung dự án MVC, solution `.sln` mở bằng Visual Studio.
- Hai giao diện riêng: người dùng (`_Layout`) và quản trị (`Area Admin` – `_AdminLayout`).
- Đăng nhập / đăng xuất / đăng ký khách hàng; phân quyền **Admin** – **KhachHang** (Cookie Authentication, mật khẩu băm bằng `PasswordHasher`).
- Quản lý danh mục (Thêm / Sửa / Xóa / Tìm kiếm không dấu / Phân trang): **Nhóm sản phẩm, Thương hiệu, Thành phần, Công dụng**.
  Mã tự sinh không trùng (NH001, TH001, TP001, CD001…), báo lỗi dễ hiểu khi xóa danh mục đang được sản phẩm sử dụng.

## Tiến độ 3 (30/11 – 06/12) – đã hoàn thành

Phần quản trị:

- **Sản phẩm phân bón**: Thêm / Sửa / Xóa / Tìm kiếm không dấu, lọc theo nhóm và thương hiệu, **upload ảnh** (lưu trong `wwwroot/images/sanpham/`, có xem trước). Không cho xóa sản phẩm đã có trong đơn hàng / phiếu nhập.
- **Thành phần & công dụng** của từng sản phẩm (bảng `CO_THANH_PHAN` kèm hàm lượng, `CO_CONG_DUNG`).
- **Nhóm cây trồng**: Thêm / Sửa / Xóa / Tìm kiếm (tìm cả theo mô tả, vd. `sau rieng` → Cây ăn trái).
- **Hướng dẫn bón theo cây trồng** của từng sản phẩm (bảng `AP_DUNG_CHO`: thời gian bón, khối lượng, đơn vị).

Phần người dùng (không cần đăng nhập):

- **Danh sách sản phẩm** (`/SanPham`): lưới thẻ có ảnh, giá; tìm kiếm không dấu theo tên / thương hiệu; lọc theo **nhóm, thương hiệu, công dụng, cây trồng**; phân trang. Trang chủ bấm vào nhóm → danh sách đã lọc.
- **Chi tiết sản phẩm**: ảnh, giá, tồn kho, mô tả, hướng dẫn sử dụng, bảng thành phần (vd. Đạm 20%), nhãn công dụng, bảng hướng dẫn bón theo cây trồng, sản phẩm cùng nhóm.
- **Giỏ hàng** lưu bằng **Session**, có bản sao trong **Cookie** 7 ngày (tắt trình duyệt mở lại vẫn còn giỏ): thêm, sửa số lượng, xóa; không cho vượt số lượng tồn kho; số món hiện trên menu.

## Tiến độ 4 (21/12 – 27/12, hoàn thiện thêm đến 28/12) – đã hoàn thành

Phần người dùng (khách hàng đăng nhập):

- **Đặt hàng** từ giỏ: nhập số điện thoại, địa chỉ nhận hàng, ghi chú; chọn **tiền mặt khi nhận hàng** hoặc **chuyển khoản** (mô phỏng, không qua cổng thanh toán). Lưu đơn trong một transaction: trừ tồn kho có điều kiện (không bán quá số tồn), giá lưu theo lúc đặt; giá hoặc tồn kho vừa thay đổi thì báo khách xem lại.
- **Đơn hàng của tôi**: lọc theo trạng thái, xem chi tiết (tiến trình đơn, sản phẩm, hành trình giao hàng qua các trạm), thông tin chuyển khoản; **tự hủy đơn** khi còn *Chờ xác nhận* (hoàn lại tồn kho).

Phần quản trị:

- **Đơn hàng**: tìm theo mã đơn / tên khách / SĐT, lọc trạng thái và khoảng ngày; **xác nhận**, **ghi nhận đã thanh toán** (chuyển khoản), **hủy đơn** (hoàn tồn kho).
- **Giao hàng**: tạo phiếu giao cho đơn vị vận chuyển (mã vận đơn, phí, ngày gửi), cập nhật **hành trình** qua các trạm trung chuyển; *Giao thành công* → đơn *Đã giao* (đơn tiền mặt tự ghi nhận đã thanh toán); *Giao thất bại* → được hủy đơn, hoàn kho.
- **Đơn vị vận chuyển**, **Nhà cung cấp**: Thêm / Sửa / Xóa / Tìm kiếm.
- **Khách hàng**: tìm theo mã / họ tên (không dấu) / SĐT / tên đăng nhập / email, lọc trạng thái tài khoản; chi tiết khách (liên hệ, tài khoản, số đơn, tổng tiền đã mua, các đơn đã đặt); **khóa / mở khóa tài khoản** (khách bị khóa không đăng nhập, không đặt hàng được – kể cả đang đăng nhập sẵn); **đặt lại mật khẩu** khi khách quên (khách gọi cửa hàng, quản trị nhập mật khẩu mới – lưu dạng băm – rồi báo lại cho khách; không gửi email/SMS vì chương trình chạy trong mạng nội bộ). Số điện thoại, địa chỉ, email, giờ mở cửa của cửa hàng hiện ở **chân trang** (mục Liên hệ) và dưới ô mật khẩu ở trang **Đăng nhập**. Không xóa khách để giữ lịch sử đơn hàng.
- **Phiếu nhập kho**: lập phiếu nhiều sản phẩm (tự tính tổng tiền), lưu xong **cộng tồn kho**; phiếu nhập không sửa/xóa (giữ lịch sử kho).
- **Báo cáo doanh thu theo quý / năm**: chọn năm; doanh thu, số đơn, giá trị trung bình mỗi đơn so với năm trước; biểu đồ cột 12 tháng (so sánh 2 năm); bảng theo quý; sản phẩm bán chạy. Chỉ tính đơn **Đã giao + Đã thanh toán**, theo ngày thanh toán. Nút **In báo cáo** → bản in khổ A4 (đầu báo cáo có tên cửa hàng, kỳ báo cáo, ngày lập; đủ bảng 12 tháng; chỗ ký Người lập biểu / Chủ cửa hàng), lưu được thành PDF.
- **Báo cáo nhập – xuất – tồn** theo quý / năm: mỗi sản phẩm có tồn đầu kỳ, số lượng nhập (+ tiền nhập), xuất, tồn cuối kỳ. Nhập = phiếu nhập kho; xuất = đơn hàng không bị hủy (tính theo ngày đặt, vì kho bị trừ lúc đặt). Tồn được **tính ngược từ tồn hiện tại**: tồn cuối kỳ = tồn hiện tại − nhập sau kỳ + xuất sau kỳ; tồn đầu kỳ = tồn cuối kỳ − nhập trong kỳ + xuất trong kỳ. Có nút **In báo cáo** (bản in A4 như báo cáo doanh thu).
- Số liệu của 2 báo cáo tính bằng **stored procedure T-SQL** (`Database/BaoCao_StoredProcedure.sql`); app gọi thủ tục qua EF Core `SqlQuery` có tham số (`Helpers/ThuTucBaoCao.cs`).
- **Tổng quan**: thêm số đơn chờ xác nhận và doanh thu tháng này.

Luồng trạng thái đơn: **Chờ xác nhận → Đã xác nhận → Đang giao → Đã giao** (hoặc **Đã hủy**).

## Giao diện (làm lại 09/12)

- **Hệ thống thiết kế dùng chung** `wwwroot/css/theme.css` cho cả hai phía: màu xanh lá rừng (chủ đạo) + vàng lúa chín (điểm nhấn), font Be Vietnam Pro, bo góc, bóng đổ; tùy biến Bootstrap 5.3 bằng biến CSS (không cần Sass). Tương phản chữ đạt chuẩn WCAG AA, có viền focus khi dùng bàn phím.
- **Logo và favicon** mới (`wwwroot/images/logo.svg`, `wwwroot/favicon.ico`).
- **Phía người dùng** (`site.css`): đầu trang có ô tìm kiếm, menu danh mục thả xuống, trang chủ có khối giới thiệu + sản phẩm nổi bật, bộ lọc trượt trên điện thoại, nhãn bộ lọc đang chọn, ô số lượng −/+, giỏ hàng dạng dòng, trang lỗi 403/404/500 thống nhất. Giá tiền kiểu Việt Nam: `1.050.000 đ`.
- **Phía quản trị** (`admin.css`): menu trái có icon (thành ngăn trượt trên điện thoại), trang **Tổng quan** (số sản phẩm, giá trị hàng tồn, sản phẩm sắp hết hàng, sản phẩm còn thiếu thành phần/công dụng/hướng dẫn bón), các trang danh sách/thêm/sửa/xóa dùng chung một mẫu.
- Xem tốt trên máy tính và điện thoại (đã kiểm tra ở bề rộng 1280px và 390px).

## Yêu cầu

| Phần mềm | Phiên bản |
|---|---|
| Visual Studio 2022 (workload *ASP.NET and web development*) | 17.12 trở lên (hỗ trợ .NET 9) |
| .NET SDK | 9.0 |
| SQL Server + SSMS | 2019 trở lên (bản Express cũng được) |

## Cách chạy

**1. Tạo cơ sở dữ liệu (trong SSMS, chạy lần lượt):**

1. `Database/QL_VatTuNongNghiep.sql` – tạo database `QL_VatTuNongNghiep` và 19 bảng.
2. `Database/DuLieuMau.sql` – dữ liệu mẫu:
   - danh mục: **8 nhóm sản phẩm**, **11 thương hiệu** (Đạm Phú Mỹ, Đạm Cà Mau, Bình Điền, Phân bón Miền Nam, Lâm Thao, Văn Điển, Baconco, Yara, Đồng Gia Trang, An Phát Nông, Hợp Trí), **8 thành phần**, **8 công dụng**, **7 nhóm cây trồng**;
   - **32 sản phẩm** (mỗi nhóm phân 4 sản phẩm), phần lớn là sản phẩm đang bán trên thị trường, thông tin lấy theo nhãn bao bì. Kèm theo là 85 dòng thành phần, 71 dòng công dụng và 90 dòng hướng dẫn bón theo cây trồng. Mỗi sản phẩm có một ảnh riêng trong `wwwroot/images/sanpham/` (muốn đổi ảnh thì vào **Sửa sản phẩm** chọn ảnh mới). Có 2 sản phẩm hết hàng và vài sản phẩm sắp hết để thử cảnh báo tồn kho;
   - **5 đơn vị vận chuyển** (GHN, Viettel Post, VNPost, J&T, GHTK), **4 nhà cung cấp**, **23 phiếu nhập** (số lượng nhập khớp với đơn hàng mẫu và tồn kho → báo cáo nhập – xuất – tồn không bị tồn âm);
   - tài khoản **admin** + **5 khách hàng**, **85 đơn hàng** từ 01/2025 đến 12/2026 kèm phiếu giao và hành trình → trang **Báo cáo doanh thu** có số liệu đủ các quý của 2 năm. Vài đơn tháng 12/2026 đang ở trạng thái chờ xác nhận / đã xác nhận / đang giao để thử quy trình.

   Chạy lại nhiều lần vẫn an toàn, không ghi đè dữ liệu đã sửa. Đơn hàng, phiếu nhập mẫu là **lịch sử**, không làm thay đổi tồn kho. Mã mẫu của phần bán hàng / nhập hàng bắt đầu từ 101 (DH101, PN101…) để không trùng dữ liệu nhập trên web.
3. `Database/BaoCao_StoredProcedure.sql` – tạo các **stored procedure T-SQL** mà trang báo cáo gọi (`sp_DoanhThuTheoThang`, `sp_SanPhamBanChay`, `sp_NhapXuatTon` + hàm `fn_DonCoDoanhThu`). Chạy lại nhiều lần vẫn an toàn (`CREATE OR ALTER`). Nếu quên chạy, trang báo cáo sẽ báo cần chạy file này. Cuối file có sẵn lệnh `EXEC` để thử trực tiếp trong SSMS.

**2. Kiểm tra chuỗi kết nối** trong `VatTuNongNghiep/appsettings.json`:

```json
"DefaultConnection": "Server=.;Database=QL_VatTuNongNghiep;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
```

`Server=.` là SQL Server mặc định trên máy. Nếu máy dùng tên khác, thay bằng đúng ô **Server name** khi đăng nhập SSMS, ví dụ:

- SQL Server Express: `Server=.\\SQLEXPRESS;`
- LocalDB: `Server=(localdb)\\MSSQLLocalDB;`

(Trong file JSON, dấu `\` phải viết thành `\\`.)

**3. Chạy chương trình:** mở `VatTuNongNghiep.sln` bằng Visual Studio → nhấn **F5**.
Hoặc dùng dòng lệnh: `dotnet run --project VatTuNongNghiep` rồi mở http://localhost:5050.

Khi khởi động, cửa sổ console in dòng **"Kết nối database QL_VatTuNongNghiep thành công."** và tự tạo tài khoản Admin nếu chưa có.

## Tài khoản dùng thử

| Vai trò | Tên đăng nhập | Mật khẩu |
|---|---|---|
| Quản trị | `admin` | `Admin@123` |
| Khách hàng mẫu | `khachhang1` … `khachhang5` | `Khach@123` |
| Khách hàng mới | bấm **Tạo tài khoản** trên trang web | |

Trang Đăng nhập có ô **"Tài khoản dùng thử"** với nút *Điền sẵn* (chỉ hiện khi chạy ở chế độ Development). Khách hàng mẫu và đơn hàng mẫu có sau khi chạy `DuLieuMau.sql`.

## Các chức năng nên thử

1. Vào `/Admin` khi chưa đăng nhập → bị chuyển về trang Đăng nhập.
2. Đăng nhập `admin` → trang **Tổng quan** (chỉ số, sắp hết hàng, cần bổ sung thông tin) → menu trái: Nhóm sản phẩm, Thương hiệu, Thành phần, Công dụng.
3. Mỗi danh mục: tìm kiếm (gõ không dấu, vd. `phan dam`), thêm (mã tự sinh), sửa, xóa; thêm tên trùng → báo lỗi.
4. Menu **Sản phẩm phân bón**: thêm sản phẩm có ảnh; bấm nút bình hóa chất để gắn thành phần (vd. Đạm 20, Lân 20, Kali 15) và công dụng; bấm nút hình cây để nhập hướng dẫn bón (vd. Cây lúa – 100 kg/ha).
5. Xóa thành phần / công dụng / nhóm cây / thương hiệu đang được sản phẩm dùng → bị chặn, có thông báo lý do.
6. Phía người dùng, menu **Sản phẩm**: gõ `dam` (không dấu) → ra phân đạm; lọc theo cây trồng *Cây lúa* hoặc công dụng *Cải tạo đất*; bấm một sản phẩm để xem chi tiết (thành phần, hướng dẫn bón).
7. Ở trang chi tiết bấm **Thêm vào giỏ** → số món hiện trên menu **Giỏ hàng**; trong giỏ đổi số lượng lớn hơn tồn kho → tự giảm về mức tối đa; tắt trình duyệt mở lại → giỏ vẫn còn (Cookie).
8. Đăng nhập `khachhang1` → thêm sản phẩm vào giỏ → **Đặt hàng** (chọn tiền mặt hoặc chuyển khoản) → trang chi tiết đơn; menu tài khoản → **Đơn hàng của tôi** (lọc trạng thái, xem hành trình giao hàng của đơn cũ); hủy đơn vừa đặt → tồn kho được hoàn lại.
9. Đăng nhập `admin` → **Đơn hàng** → mở đơn *Chờ xác nhận* → **Xác nhận** → **Tạo phiếu giao** (chọn đơn vị vận chuyển, mã vận đơn) → **Cập nhật hành trình** (Đến trạm trung chuyển…, rồi *Giao thành công*) → đơn chuyển *Đã giao*.
10. **Phiếu nhập kho** → lập phiếu 2 sản phẩm → tồn kho trong danh sách sản phẩm tăng đúng số lượng nhập.
11. **Báo cáo → Doanh thu** → đổi năm 2025 / 2026; rê chuột lên cột biểu đồ để xem số liệu từng tháng; mở "Xem bảng số liệu theo tháng"; bấm **In báo cáo** → chọn "Lưu dưới dạng PDF" (nên bỏ chọn "Đầu trang và chân trang" trong Cài đặt khác).
12. **Báo cáo → Nhập – xuất – tồn** → chọn năm 2026, Quý 4 → tồn cuối kỳ khớp cột Tồn ở danh sách sản phẩm; đổi sang Quý 3 → tồn cuối Quý 3 bằng tồn đầu Quý 4; bấm **In báo cáo**.
13. **Khách hàng** → gõ `nguyen` (không dấu) → mở khách `khachhang1` → **Khóa tài khoản** → đăng nhập `khachhang1` báo *Tài khoản đã bị khóa* → **Mở khóa** lại; ở thẻ Tài khoản nhập mật khẩu mới → **Đặt lại** → đăng nhập `khachhang1` bằng mật khẩu cũ bị từ chối, bằng mật khẩu mới thì vào được.
14. Thu nhỏ cửa sổ trình duyệt (hoặc F12 → chế độ điện thoại): phía người dùng có nút **Bộ lọc** trượt ra; phía quản trị có nút menu (ba gạch) mở menu trái.

## Cấu trúc thư mục

```
├── VatTuNongNghiep.sln
├── Database/                     Script tạo CSDL, dữ liệu mẫu, stored procedure báo cáo
└── VatTuNongNghiep/              Project ASP.NET Core MVC
    ├── Areas/Admin/              Phần quản trị (Controllers, Models, Views, _AdminLayout)
    ├── Controllers/              Phần người dùng (Home, Account, SanPham, GioHang, DatHang, DonHang)
    ├── Helpers/                  Hằng số, sinh mã tự động, tạo tài khoản Admin, xử lý ảnh, giỏ hàng, xử lý đơn hàng, gọi stored procedure báo cáo, định dạng tiền/số/ngày
    ├── Models/                   Class sinh từ database (scaffold) + ViewModels
    ├── ViewComponents/           Menu danh mục trên đầu trang người dùng
    ├── Views/                    Giao diện người dùng (_Layout)
    ├── wwwroot/
    │   ├── css/                  theme.css (dùng chung), site.css (người dùng), admin.css (quản trị)
    │   ├── js/                   o-so-luong.js (ô số lượng −/+), hop-xac-nhan.js (hộp xác nhận), in-bao-cao.js (nút In báo cáo)
    │   ├── images/               logo.svg, ảnh sản phẩm (sanpham/)
    │   └── lib/                  Bootstrap, jQuery, Font Awesome, font Be Vietnam Pro
    └── Program.cs, appsettings.json
```
