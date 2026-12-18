// ============================================================
// WarehouseManager - Site JavaScript
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// ============================================================

(function () {
    'use strict';

    // Auto-dismiss alerts after 5 seconds
    document.addEventListener('DOMContentLoaded', function () {
        var alerts = document.querySelectorAll('.wm-alert:not(.wm-alert-permanent)');
        alerts.forEach(function (alert) {
            setTimeout(function () {
                var bsAlert = new bootstrap.Alert(alert);
                bsAlert.close();
            }, 5000);
        });
    });

    // Confirm delete actions
    document.addEventListener('click', function (e) {
        var btn = e.target.closest('[data-confirm]');
        if (btn) {
            var msg = btn.getAttribute('data-confirm') || 'Bạn có chắc chắn?';
            if (!confirm(msg)) {
                e.preventDefault();
            }
        }
    });

    // Form validation enhancement
    document.addEventListener('DOMContentLoaded', function () {
        var forms = document.querySelectorAll('.needs-validation');
        forms.forEach(function (form) {
            form.addEventListener('submit', function (event) {
                if (!form.checkValidity()) {
                    event.preventDefault();
                    event.stopPropagation();
                }
                form.classList.add('was-validated');
            });
        });
    });

    // Number formatting for inputs
    document.addEventListener('input', function (e) {
        if (e.target.matches('.format-number')) {
            var val = e.target.value.replace(/[^\d.-]/g, '');
            if (val !== e.target.value) {
                e.target.value = val;
            }
        }
    });

    // Keyboard shortcuts
    document.addEventListener('keydown', function (e) {
        // Ctrl/Cmd + S to save forms
        if ((e.ctrlKey || e.metaKey) && e.key === 's') {
            var form = document.querySelector('form[method="post"]:not([asp-action="Delete"])');
            if (form) {
                e.preventDefault();
                form.requestSubmit();
            }
        }
    });

})();