// Hộp xác nhận dùng chung (partial _HopXacNhan): form có thuộc tính data-xac-nhan
// không gửi ngay mà mở hộp hỏi lại; bấm nút đồng ý mới gửi form thật.
(function () {
    const hop = document.getElementById('hopXacNhan');
    if (!hop) return;

    const modal = bootstrap.Modal.getOrCreateInstance(hop);
    const nutDongY = document.getElementById('nutDongY');
    const bieuTuong = document.getElementById('bieuTuongXacNhan');
    let formDangHoi = null;

    document.addEventListener('submit', function (e) {
        const form = e.target;
        if (!form.matches('form[data-xac-nhan]')) return;

        e.preventDefault();
        formDangHoi = form;
        // textContent (không dùng innerHTML) → chữ hiển thị đúng như viết, không chạy được mã lạ
        document.getElementById('tieuDeXacNhan').textContent = form.dataset.tieuDe;
        document.getElementById('noiDungXacNhan').textContent = form.dataset.noiDung;
        nutDongY.textContent = form.dataset.nutDongY;

        // Kiểu "thuong" (xác nhận đơn, ghi nhận thanh toán): nút xanh + dấu hỏi; mặc định: nút đỏ + cảnh báo
        const thuong = form.dataset.kieu === 'thuong';
        nutDongY.className = 'btn ' + (thuong ? 'btn-primary' : 'btn-danger');
        bieuTuong.classList.toggle('nguy-hiem', !thuong);
        bieuTuong.firstElementChild.className = 'fa-solid ' + (thuong ? 'fa-circle-question' : 'fa-triangle-exclamation');
        modal.show();
    });

    // Mở xong thì đặt con trỏ vào nút "quay lại" (an toàn hơn nếu lỡ nhấn Enter)
    hop.addEventListener('shown.bs.modal', function () {
        hop.querySelector('[data-bs-dismiss="modal"]').focus();
    });

    nutDongY.addEventListener('click', function () {
        nutDongY.disabled = true;          // chống bấm 2 lần
        formDangHoi.submit();              // submit() gửi thẳng, không mở lại hộp
    });

    // Đóng hộp (bấm "quay lại", phím Esc, bấm ra ngoài) → trả con trỏ về nút đã mở hộp
    // để người dùng bàn phím không bị lạc; đồng thời bật lại nút đồng ý cho lần sau
    hop.addEventListener('hidden.bs.modal', function () {
        nutDongY.disabled = false;
        formDangHoi?.querySelector('[type="submit"]')?.focus();
    });
})();
