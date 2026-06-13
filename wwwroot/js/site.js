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
        // ภาษาไทย (inline — ไม่ต้องโหลดจาก CDN)
        language: {
            decimal:        '',
            emptyTable:     'ไม่มีข้อมูลในตาราง',
            info:           'แสดง _START_ ถึง _END_ จาก _TOTAL_ รายการ',
            infoEmpty:      'แสดง 0 ถึง 0 จาก 0 รายการ',
            infoFiltered:   '(กรองจากทั้งหมด _MAX_ รายการ)',
            infoPostFix:    '',
            thousands:      ',',
            lengthMenu:     'แสดง _MENU_ รายการ',
            loadingRecords: 'กำลังโหลด...',
            processing:     'กำลังประมวลผล...',
            search:         'ค้นหา:',
            zeroRecords:    'ไม่พบข้อมูลที่ตรงกัน',
            paginate: {
                first:    'หน้าแรก',
                last:     'หน้าสุดท้าย',
                next:     'ถัดไป',
                previous: 'ก่อนหน้า'
            },
            aria: {
                sortAscending:  ': เรียงจากน้อยไปมาก',
                sortDescending: ': เรียงจากมากไปน้อย'
            }
        },
        // DataTables 2.x: ใช้ layout แทน dom (deprecated)
        layout: {
            topStart:    'pageLength',
            topEnd:      'search',
            bottomStart: 'info',
            bottomEnd:   'paging'
        },
        responsive:  true,
        pageLength:  10,
        lengthMenu:  [[10, 25, 50, 100, -1], [10, 25, 50, 100, 'ทั้งหมด']],
        autoWidth:   false,
        // เปิด stateSave ให้จำ search/sort/page ไว้ใน sessionStorage
        stateSave:   true,
        stateDuration: 0   // 0 = session only (ล้างเมื่อปิด tab)
    },

    /**
     * init DataTable พร้อม option เพิ่มเติม
     * deep-merges columnDefs arrays แทนการ override
     * @param {string|jQuery|HTMLElement} selector
     * @param {object} opts
     */
    init(selector, opts = {}) {
        const base  = { ...this.defaults };
        const extra = { ...opts };
        // deep-merge columnDefs
        if (base.columnDefs && extra.columnDefs) {
            extra.columnDefs = [...base.columnDefs, ...extra.columnDefs];
        }
        // ถ้า opts มี layout ให้ merge ระดับ key แทน override ทั้งก้อน
        if (base.layout && extra.layout) {
            extra.layout = { ...base.layout, ...extra.layout };
        }
        return $(selector).DataTable({ ...base, ...extra });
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

