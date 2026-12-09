// Ô số lượng có nút − / + (dùng ở trang chi tiết sản phẩm và giỏ hàng)
// HTML: <div data-o-so-luong> <button data-buoc="-1"> <input type="number" min max> <button data-buoc="1"> </div>
// Thêm thuộc tính data-tu-gui: đổi số lượng là tự gửi form (giỏ hàng)
document.querySelectorAll('[data-o-so-luong]').forEach(function (khung) {
    var o = khung.querySelector('input[type="number"]');

    khung.querySelectorAll('[data-buoc]').forEach(function (nut) {
        nut.addEventListener('click', function () {
            var cu = parseInt(o.value, 10) || 0;
            // Giữ trong khoảng min..max của ô
            var moi = Math.min(Math.max(cu + parseInt(nut.dataset.buoc, 10), parseInt(o.min, 10)), parseInt(o.max, 10));
            if (moi !== cu) {
                o.value = moi;
                o.dispatchEvent(new Event('change'));
            }
        });
    });

    if (khung.hasAttribute('data-tu-gui')) {
        o.addEventListener('change', function () { o.form.submit(); });
    }
});
