// 3King Fridge — Site JS helpers

/* ─── SweetAlert2 Presets ──────────────────────────────────────── */
const Swal3K = {
    _base: {
        customClass: {
            confirmButton: 'btn btn-primary me-2',
            cancelButton:  'btn btn-secondary'
        },
        buttonsStyling: false,
        reverseButtons: true
    },

    /** ยืนยันการลบ */
    confirmDelete(title = 'ยืนยันการลบ?', text = 'ข้อมูลจะถูกลบและไม่สามารถกู้คืนได้') {
        return Swal.fire({
            ...this._base,
            title, text,
            icon: 'warning',
            showCancelButton: true,
            confirmButtonText: '<i class="fa-solid fa-trash me-1"></i>ลบ',
            cancelButtonText:  '<i class="fa-solid fa-xmark me-1"></i>ยกเลิก',
        });
    },

    /** แจ้งเตือนสำเร็จ */
    success(title = 'สำเร็จ!', text = '') {
        return Swal.fire({
            ...this._base,
            title, text,
            icon: 'success',
            confirmButtonText: '<i class="fa-solid fa-check me-1"></i>ตกลง',
            timer: text ? undefined : 1800,
            timerProgressBar: true
        });
    },

    /** แจ้งเตือน error */
    error(title = 'เกิดข้อผิดพลาด', text = '') {
        return Swal.fire({
            ...this._base,
            title, text,
            icon: 'error',
            confirmButtonText: '<i class="fa-solid fa-check me-1"></i>ตกลง'
        });
    },

    /** แจ้งเตือนทั่วไป */
    info(title, text = '') {
        return Swal.fire({
            ...this._base,
            title, text,
            icon: 'info',
            confirmButtonText: '<i class="fa-solid fa-check me-1"></i>ตกลง'
        });
    },

    /** กำลังโหลด */
    loading(title = 'กำลังดำเนินการ...') {
        Swal.fire({
            title,
            allowOutsideClick: false,
            didOpen: () => Swal.showLoading()
        });
    },

    close() { Swal.close(); }
};

/* ─── DataTables Default Options ──────────────────────────────── */
const DT3K = {
    defaults: {
        language: {
            url: 'https://cdn.datatables.net/plug-ins/2.0.8/i18n/th.json'
        },
        responsive:    true,
        pageLength:    10,
        lengthMenu:    [[10, 25, 50, 100, -1], [10, 25, 50, 100, 'ทั้งหมด']],
        dom: "<'row mb-2'<'col-sm-6'l><'col-sm-6 d-flex justify-content-end'f>>" +
             "<'row'<'col-sm-12'tr>>" +
             "<'row mt-2 align-items-center'<'col-sm-5'i><'col-sm-7 d-flex justify-content-end'p>>",
        drawCallback: function () {
            // ทำให้ pagination ใช้ Bootstrap classes
            $(this.api().table().container())
                .find('.dataTables_paginate .paginate_button')
                .addClass('page-link')
                .parent().addClass('page-item');
        }
    },

    /**
     * init DataTable พร้อม option เพิ่มเติม
     * @param {string|HTMLElement} selector
     * @param {object} opts
     */
    init(selector, opts = {}) {
        return $(selector).DataTable({ ...this.defaults, ...opts });
    }
};

/* ─── Utility ──────────────────────────────────────────────────── */
/** ใส่ fade-in ให้ทุก card เมื่อ DOM ready */
$(function () {
    $('.card').each(function (i) {
        $(this).css({ opacity: 0, transform: 'translateY(20px)' })
               .delay(i * 60)
               .animate({ opacity: 1 }, { duration: 350, step: function (n) {
                   this.style.transform = `translateY(${20 - n * 20}px)`;
               }});
    });
});

