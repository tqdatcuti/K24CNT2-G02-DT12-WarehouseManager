// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W4-01 – ba màn hình phiếu nhập, form động nhiều dòng, bộ lọc danh sách (tuần 4, nhánh feature/tuan-nhap)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

// Form động cho phiếu nhập / phiếu xuất: thêm, xóa dòng và tính thành tiền.
(function () {
    const table = document.getElementById('lines');
    if (!table) return;

    const tbody = table.querySelector('tbody');
    const addBtn = document.getElementById('add-line');
    const totalEl = document.getElementById('total');
    let index = tbody.querySelectorAll('tr.line').length;

    function recalc() {
        let total = 0;
        tbody.querySelectorAll('tr.line').forEach(function (row) {
            const qty = parseFloat(row.querySelector('.qty')?.value || '0');
            const price = parseFloat(row.querySelector('.price')?.value || '0');
            const amount = qty * price;
            const cell = row.querySelector('.amount');
            if (cell) cell.textContent = amount.toLocaleString('vi-VN');
            total += amount;
        });
        if (totalEl) totalEl.textContent = total.toLocaleString('vi-VN');
    }

    function renumber() {
        tbody.querySelectorAll('tr.line').forEach(function (row, i) {
            row.querySelectorAll('[name]').forEach(function (el) {
                el.name = el.name.replace(/Lines\[\d+\]/, 'Lines[' + i + ']');
            });
        });
        index = tbody.querySelectorAll('tr.line').length;
    }

    function bind(row) {
        row.querySelectorAll('.qty, .price').forEach(function (el) {
            el.addEventListener('input', recalc);
        });
        row.querySelector('.remove-line')?.addEventListener('click', function () {
            if (tbody.querySelectorAll('tr.line').length === 1) return;
            row.remove();
            renumber();
            recalc();
        });
    }

    tbody.querySelectorAll('tr.line').forEach(bind);
    addBtn?.addEventListener('click', function () {
        const first = tbody.querySelector('tr.line');
        if (!first) return;
        const clone = first.cloneNode(true);
        clone.querySelectorAll('input').forEach(function (el) { el.value = el.classList.contains('qty') ? '1' : '0'; });
        tbody.appendChild(clone);
        renumber();
        bind(clone);
        recalc();
    });

    recalc();
})();
