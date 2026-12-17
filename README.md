# Website quản lý cửa hàng vật tư nông nghiệp (phân bón)

Đồ án chuyên ngành – Đại học Trà Vinh. Xây dựng bằng **ASP.NET Core MVC (.NET 9)**, **SQL Server**, **Entity Framework Core** (Database First), giao diện **Bootstrap 5** + icon **Font Awesome 6** + font **Be Vietnam Pro** (tất cả tải sẵn trong project, không cần Internet).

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
2. `Database/DuLieuMau.sql` – dữ liệu mẫu: các danh mục + **8 sản phẩm** kèm thành phần, công dụng, hướng dẫn bón (ảnh sản phẩm có sẵn trong `wwwroot/images/sanpham/`) và **5 đơn vị vận chuyển** (GHN, Viettel Post, VNPost, J&T, GHTK). Chạy lại nhiều lần vẫn an toàn, không ghi đè dữ liệu đã sửa.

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
| Khách hàng | bấm **Đăng ký** trên trang web để tạo | |

Trang Đăng nhập có ô **"Tài khoản dùng thử"** với nút *Điền sẵn* (chỉ hiện khi chạy ở chế độ Development).

## Các chức năng nên thử

1. Vào `/Admin` khi chưa đăng nhập → bị chuyển về trang Đăng nhập.
2. Đăng nhập `admin` → trang **Tổng quan** (chỉ số, sắp hết hàng, cần bổ sung thông tin) → menu trái: Nhóm sản phẩm, Thương hiệu, Thành phần, Công dụng.
3. Mỗi danh mục: tìm kiếm (gõ không dấu, vd. `phan dam`), thêm (mã tự sinh), sửa, xóa; thêm tên trùng → báo lỗi.
4. Menu **Sản phẩm phân bón**: thêm sản phẩm có ảnh; bấm nút bình hóa chất để gắn thành phần (vd. Đạm 20, Lân 20, Kali 15) và công dụng; bấm nút hình cây để nhập hướng dẫn bón (vd. Cây lúa – 100 kg/ha).
5. Xóa thành phần / công dụng / nhóm cây / thương hiệu đang được sản phẩm dùng → bị chặn, có thông báo lý do.
6. Phía người dùng, menu **Sản phẩm**: gõ `dam` (không dấu) → ra phân đạm; lọc theo cây trồng *Cây lúa* hoặc công dụng *Cải tạo đất*; bấm một sản phẩm để xem chi tiết (thành phần, hướng dẫn bón).
7. Ở trang chi tiết bấm **Thêm vào giỏ** → số món hiện trên menu **Giỏ hàng**; trong giỏ đổi số lượng lớn hơn tồn kho → tự giảm về mức tối đa; tắt trình duyệt mở lại → giỏ vẫn còn (Cookie).
8. Thu nhỏ cửa sổ trình duyệt (hoặc F12 → chế độ điện thoại): phía người dùng có nút **Bộ lọc** trượt ra; phía quản trị có nút menu (ba gạch) mở menu trái.

## Cấu trúc thư mục

```
├── VatTuNongNghiep.sln
├── Database/                     Script tạo CSDL + dữ liệu mẫu
└── VatTuNongNghiep/              Project ASP.NET Core MVC
    ├── Areas/Admin/              Phần quản trị (Controllers, Models, Views, _AdminLayout)
    ├── Controllers/              Phần người dùng (Home, Account, SanPham, GioHang)
    ├── Helpers/                  Hằng số, sinh mã tự động, tạo tài khoản Admin, xử lý ảnh, giỏ hàng, định dạng tiền/số
    ├── Models/                   Class sinh từ database (scaffold) + ViewModels
    ├── ViewComponents/           Menu danh mục trên đầu trang người dùng
    ├── Views/                    Giao diện người dùng (_Layout)
    ├── wwwroot/
    │   ├── css/                  theme.css (dùng chung), site.css (người dùng), admin.css (quản trị)
    │   ├── js/                   o-so-luong.js (ô số lượng −/+)
    │   ├── images/               logo.svg, ảnh sản phẩm (sanpham/)
    │   └── lib/                  Bootstrap, jQuery, Font Awesome, font Be Vietnam Pro
    └── Program.cs, appsettings.json
```
