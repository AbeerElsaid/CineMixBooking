/* CineMix Admin SweetAlert2 Helpers */
(function () {
    'use strict';

    function showToast(type, message, options) {
        if (typeof Swal === 'undefined' || !message) return;
        var config = Object.assign({
            toast: true,
            position: 'top-end',
            icon: type || 'success',
            title: message,
            showConfirmButton: false,
            timer: 3000,
            timerProgressBar: true,
            background: 'rgba(20, 20, 24, 0.92)',
            color: '#e4e4e7',
            customClass: { popup: 'cine-swal-toast' }
        }, options || {});
        Swal.fire(config);
    }

    function confirmAction(options) {
        if (typeof Swal === 'undefined') return Promise.resolve({ isConfirmed: false });
        var opts = options || {};
        return Swal.fire({
            title: opts.title || 'Are you sure?',
            text: opts.text || '',
            icon: opts.icon || 'warning',
            showCancelButton: true,
            confirmButtonText: opts.confirmText || 'Confirm',
            cancelButtonText: opts.cancelText || 'Cancel',
            reverseButtons: true,
            focusCancel: true,
            customClass: {
                container: 'dark-swal',
                popup: 'cine-swal'
            }
        });
    }

    window.showToast = showToast;
    window.confirmAction = confirmAction;
    window.showSuccessToast = function (message) { showToast('success', message); };
})();