// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W5-01 – phiếu xuất nhiều dòng, API tồn khả dụng theo kho (tuần 5, nhánh feature/tuan-xuat)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

// Hiển thị tồn khả dụng ngay khi chọn kho + mặt hàng trong phiếu xuất.
(function () {
    const warehouse = document.getElementById('warehouse');
    const table = document.getElementById('lines');
    if (!warehouse || !table) return;

    async function refresh(row) {
        const item = row.querySelector('.item');
        const cell = row.querySelector('.available');
        if (!item || !cell || !warehouse.value || !item.value) {
            if (cell) cell.textContent = '—';
            return;
        }
        cell.textContent = '…';
        try {
            const res = await fetch('/api/stock/available?warehouseId=' +
                encodeURIComponent(warehouse.value) + '&itemId=' + encodeURIComponent(item.value));
            if (!res.ok) { cell.textContent = '?'; return; }
            const data = await res.json();
            cell.textContent = Number(data.available).toLocaleString('vi-VN');
            cell.classList.toggle('low', Number(data.available) <= 0);
        } catch {
            cell.textContent = '?';
        }
    }

    function bind(row) {
        row.querySelector('.item')?.addEventListener('change', function () { refresh(row); });
    }

    table.querySelectorAll('tr.line').forEach(bind);
    warehouse.addEventListener('change', function () {
        table.querySelectorAll('tr.line').forEach(refresh);
    });
    new MutationObserver(function (records) {
        records.forEach(function (rec) {
            rec.addedNodes.forEach(function (node) {
                if (node.nodeType === 1 && node.classList.contains('line')) bind(node);
            });
        });
    }).observe(table.querySelector('tbody'), { childList: true });

    table.querySelectorAll('tr.line').forEach(refresh);
})();
