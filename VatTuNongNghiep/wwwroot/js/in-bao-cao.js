// In báo cáo (partial _NutInBaoCao): nút [data-in-bao-cao] mở hộp in của trình duyệt.
// Khối thu gọn <details data-mo-khi-in> (vd bảng số liệu 12 tháng) tự mở ra khi in để in đủ số liệu,
// in xong trả lại trạng thái cũ. Bấm Ctrl+P cũng chạy đúng vì dùng sự kiện beforeprint/afterprint.
(function () {
    const cacKhoi = Array.from(document.querySelectorAll('details[data-mo-khi-in]'));
    let trangThaiCu = [];

    window.addEventListener('beforeprint', function () {
        trangThaiCu = cacKhoi.map(function (khoi) { return khoi.open; });
        cacKhoi.forEach(function (khoi) { khoi.open = true; });
    });

    window.addEventListener('afterprint', function () {
        cacKhoi.forEach(function (khoi, i) { khoi.open = trangThaiCu[i]; });
    });

    document.querySelectorAll('[data-in-bao-cao]').forEach(function (nut) {
        nut.addEventListener('click', function () { window.print(); });
    });
})();
