using Microsoft.AspNetCore.Mvc;
using VatTuNongNghiep.Helpers;
using VatTuNongNghiep.Models;
using VatTuNongNghiep.Models.ViewModels;

namespace VatTuNongNghiep.ViewComponents;

// Menu thả xuống "Nhóm phân bón" và "Theo cây trồng" trên thanh menu của _Layout.
// Dùng ViewComponent vì Layout không có Controller riêng để nạp dữ liệu từ database.
// Gọi trong view: @await Component.InvokeAsync("MenuDanhMuc")
public class MenuDanhMucViewComponent : ViewComponent
{
    private readonly QlVatTuNongNghiepContext _db;

    public MenuDanhMucViewComponent(QlVatTuNongNghiepContext db)
    {
        _db = db;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var vm = new MenuDanhMucVM
        {
            NhomPhans = await _db.LayNhomPhanAsync(),
            NhomCays = await _db.LayNhomCayCoSanPhamAsync()
        };
        return View(vm);   // → Views/Shared/Components/MenuDanhMuc/Default.cshtml
    }
}
