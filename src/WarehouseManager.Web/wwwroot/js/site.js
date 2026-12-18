// WarehouseManager DT12 — kịch bản dùng chung ở mức tối thiểu.
// Các tương tác chuyên biệt (form nhiều dòng, tồn khả dụng) nằm ở lines.js / available.js.
(function () {
    'use strict';
    document.addEventListener('DOMContentLoaded', function () {
        // Tắt trạng thái chờ của nút submit khi người dùng quay lại trang bằng nút Back.
        document.querySelectorAll('[data-busy]').forEach(function (btn) {
            btn.disabled = false;
        });
    });
})();
