// 1. ADMIN SIDEBAR TOGGLE
document.addEventListener('DOMContentLoaded', () => {
    const toggleBtn = document.getElementById('toggleBtn');
    const sidebar = document.getElementById('sidebar');
    const mainWrapper = document.getElementById('mainWrapper');
    const overlay = document.getElementById('sidebarOverlay');
    const toggleIcon = document.getElementById('toggleIcon');

    // Enable transitions only after the initial sidebar state is already painted
    if (sidebar) {
        sidebar.classList.add('initialized');
        mainWrapper?.classList.add('initialized');
    }

    const successMessage = document.getElementById('adminSuccessMessage')?.dataset.message;
    if (successMessage) showSuccessToast(successMessage);

    document.addEventListener('click', event => {
        const deleteButton = event.target.closest('[data-delete-form]');
        if (deleteButton) {
            confirmDelete(deleteButton.dataset.deleteForm, deleteButton.dataset.deleteName || 'this item');
        }
    });

    document.addEventListener('change', event => {
        const input = event.target.closest('[data-preview-target]');
        if (input) previewImage(input, input.dataset.previewTarget);
    });
    overlay?.addEventListener('click', closeSidebar);

    if (toggleBtn && sidebar) {
        toggleBtn.addEventListener('click', () => {
            if (window.innerWidth <= 768) {
                sidebar.classList.toggle('active');
                if (overlay) overlay.classList.toggle('active');
                if (toggleIcon) {
                    toggleIcon.classList.toggle('fa-bars');
                    toggleIcon.classList.toggle('fa-times');
                }
            } else {
                const isClosed = document.documentElement.classList.toggle('sidebar-is-closed');
                localStorage.setItem('cinemix_sidebar_closed', String(isClosed));
                sidebar.classList.toggle('collapsed', isClosed);
                mainWrapper?.classList.toggle('collapsed', isClosed);
            }
        });
    }
});

function closeSidebar() {
    const sidebar = document.getElementById('sidebar');
    const overlay = document.getElementById('sidebarOverlay');
    const toggleIcon = document.getElementById('toggleIcon');

    if (sidebar && sidebar.classList.contains('active')) {
        sidebar.classList.remove('active');
        if (overlay) overlay.classList.remove('active');
        if (toggleIcon) {
            toggleIcon.classList.remove('fa-times');
            toggleIcon.classList.add('fa-bars');
        }
    }
}

// 2. SWEETALERT2 DELETE CONFIRMATION
function confirmDelete(formId, itemName) {
    Swal.fire({
        title: 'Are you sure?',
        text: `You are about to delete "${itemName}". This action cannot be undone!`,
        icon: 'warning',
        showCancelButton: true,
        confirmButtonColor: '#e50914',
        cancelButtonColor: '#2d2d2d',
        confirmButtonText: 'Yes, delete it!',
        background: '#1c1c1c',
        color: '#ffffff'
    }).then(async confirmation => {
        if (!confirmation.isConfirmed) return;
        const form = document.getElementById(formId);
        if (!form) return;

        // Gallery sub-images are removed via AJAX without leaving the edit page.
        if (form.dataset.removeTarget) {
            try {
                const response = await fetch(form.action, {
                    method: 'POST',
                    body: new FormData(form),
                    headers: { 'X-Requested-With': 'XMLHttpRequest' }
                });
                const payload = await response.json();
                if (!response.ok || !payload.success) throw new Error(payload.message || 'Delete failed.');

                const removeTarget = document.getElementById(form.dataset.removeTarget);
                if (removeTarget) removeTarget.remove();
                Swal.fire({ icon: 'success', title: payload.message, background: '#1c1c1c', color: '#ffffff' });
            } catch (error) {
                Swal.fire({ icon: 'error', title: 'Unable to delete', text: error.message, background: '#1c1c1c', color: '#ffffff' });
            }
            return;
        }

        // Index page deletes post the form normally, then the redirect shows a success toast.
        form.submit();
    });
}

// 3. LIVE IMAGE PREVIEW FOR CREATE / EDIT
function previewImage(input, previewImgId) {
    const preview = document.getElementById(previewImgId);
    if (!preview) return;

    if (input.files && input.files[0]) {
        const reader = new FileReader();
        reader.onload = event => {
            preview.src = event.target.result;
            preview.classList.remove('d-none');
            preview.parentElement.querySelector('.preview-placeholder')?.classList.add('d-none');
        };
        reader.readAsDataURL(input.files[0]);
    }
}

// Configure jQuery Validate for instant feedback on blur, keyup, and click.
(function configureValidator() {
    if (window.jQuery && jQuery.validator) {
        jQuery.validator.setDefaults({
            onfocusout: function (element) { $(element).valid(); },
            onkeyup: function (element, event) {
                if (event && event.which === 9) return;
                this.element(element);
            },
            onclick: function (element) { this.element(element); }
        });
    } else {
        setTimeout(configureValidator, 50);
    }
})();

// Instant validation: fire on blur, change, and input for any data-val field.
if (window.jQuery) {
    jQuery(function ($) {
        $(document).on('blur change input', '[data-val="true"]', function () {
            $(this).valid();
        });
    });
}

// ---------- Tag-picker dropdown for categories/actors ----------
function escapeHtmlTagPicker(value) {
    return String(value)
        .replace(/&/g, '&amp;')
        .replace(/</g, '&lt;')
        .replace(/>/g, '&gt;')
        .replace(/"/g, '&quot;');
}

function buildTagPickerPills(picker) {
    const pillsContainer = picker.querySelector('.tag-picker-pills');
    const placeholder = picker.querySelector('.tag-picker-placeholder');
    if (!pillsContainer) return;
    pillsContainer.innerHTML = '';
    const checked = picker.querySelectorAll('.tag-picker-option input[type="checkbox"]:checked');
    checked.forEach(function (cb) {
        const pill = document.createElement('span');
        pill.className = 'tag-picker-pill';
        pill.dataset.value = cb.value;
        pill.innerHTML = '<span>' + escapeHtmlTagPicker(cb.dataset.label || cb.value) + '</span>' +
            '<button type="button" class="tag-picker-pill-remove" data-value="' + escapeHtmlTagPicker(cb.value) + '" aria-label="Remove">&times;</button>';
        pillsContainer.appendChild(pill);
    });
    if (placeholder) placeholder.style.display = checked.length ? 'none' : '';
}

document.addEventListener('DOMContentLoaded', function () {
    document.querySelectorAll('.tag-picker').forEach(buildTagPickerPills);
});

document.addEventListener('click', function (event) {
    const box = event.target.closest('.tag-picker-box');
    if (box) {
        const picker = box.closest('.tag-picker');
        const wasOpen = picker.classList.contains('open');
        document.querySelectorAll('.tag-picker.open').forEach(function (p) { p.classList.remove('open'); });
        if (!wasOpen) {
            picker.classList.add('open');
            const search = picker.querySelector('.tag-picker-search');
            if (search) setTimeout(function () { search.focus(); }, 0);
        }
        return;
    }

    const removeBtn = event.target.closest('.tag-picker-pill-remove');
    if (removeBtn) {
        const picker = removeBtn.closest('.tag-picker');
        const val = removeBtn.dataset.value;
        const cb = picker.querySelector('.tag-picker-option input[type="checkbox"][value="' + CSS.escape(val) + '"]');
        if (cb) {
            cb.checked = false;
            cb.dispatchEvent(new Event('change', { bubbles: true }));
        }
        return;
    }

    if (!event.target.closest('.tag-picker')) {
        document.querySelectorAll('.tag-picker.open').forEach(function (p) { p.classList.remove('open'); });
    }
});

document.addEventListener('change', function (event) {
    const cb = event.target.closest('.tag-picker-option input[type="checkbox"]');
    if (cb) buildTagPickerPills(cb.closest('.tag-picker'));
});

document.addEventListener('input', function (event) {
    const search = event.target.closest('.tag-picker-search');
    if (search) {
        const picker = search.closest('.tag-picker');
        const term = search.value.trim().toLowerCase();
        picker.querySelectorAll('.tag-picker-option').forEach(function (opt) {
            const text = (opt.querySelector('.tag-picker-text')?.textContent || '').toLowerCase();
            opt.style.display = text.includes(term) ? '' : 'none';
        });
        return;
    }
});

function showSuccessToast(message) {
    if (!message || typeof window.Swal === 'undefined') return;
    window.Swal.fire({
        toast: true,
        position: 'top-end',
        icon: 'success',
        title: message,
        showConfirmButton: false,
        timer: 3000,
        timerProgressBar: true,
        background: '#1c1c1c',
        color: '#ffffff'
    });
}
// Live filtering for compact category/actor select boxes.
document.addEventListener('input', event => {
    const input = event.target.closest('.searchable-select-input');
    if (!input) return;
    const list = document.getElementById(input.dataset.filterTarget);
    if (!list) return;
    const term = input.value.trim().toLowerCase();
    list.querySelectorAll('.searchable-select-row').forEach(row => {
        row.style.display = row.textContent.toLowerCase().includes(term) ? '' : 'none';
    });
});

// Image error handling - fallback for broken images
document.addEventListener('error', (e) => {
    if (e.target.tagName === 'IMG') {
        e.target.style.display = 'none';
        const placeholder = document.createElement('div');
        placeholder.className = 'image-placeholder';
        placeholder.innerHTML = '<i class="fas fa-image"></i>';
        e.target.parentElement?.appendChild(placeholder);
    }
}, true);
