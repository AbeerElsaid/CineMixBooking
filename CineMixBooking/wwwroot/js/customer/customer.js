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

    if (toggleBtn && sidebar) {
        toggleBtn.addEventListener('click', () => {
            if (window.innerWidth <= 768) {
                sidebar.classList.toggle('active');
                overlay?.classList.toggle('active');
                toggleIcon?.classList.toggle('fa-bars');
                toggleIcon?.classList.toggle('fa-times');
            } else {
                const isClosed = document.documentElement.classList.toggle('sidebar-is-closed');
                localStorage.setItem('cinemix_sidebar_closed', String(isClosed));
            }
        });
    }

    const videoOverlay = document.getElementById('videoOverlay');
    document.getElementById('sidebarOverlay')?.addEventListener('click', closeSidebar);
    document.querySelectorAll('[data-trailer-url]').forEach(button => {
        button.addEventListener('click', () => openTrailer(button.dataset.trailerUrl));
    });
    document.querySelector('.close-video')?.addEventListener('click', closeTrailer);
    videoOverlay?.addEventListener('click', event => {
        if (event.target === videoOverlay) closeTrailer();
    });

    document.addEventListener('keydown', event => {
        if (event.key === 'Escape') closeTrailer();
    });
});

function closeSidebar() {
    const sidebar = document.getElementById('sidebar');
    const overlay = document.getElementById('sidebarOverlay');
    const toggleIcon = document.getElementById('toggleIcon');

    if (sidebar?.classList.contains('active')) {
        sidebar.classList.remove('active');
        overlay?.classList.remove('active');
        toggleIcon?.classList.remove('fa-times');
        toggleIcon?.classList.add('fa-bars');
    }
}

function openTrailer(url) {
    if (!url) return;

    let embedUrl = url;
    const ytMatch = url.match(/(?:youtu\.be\/|youtube\.com\/(?:watch\?v=|embed\/|shorts\/))([^&?\s]+)/);
    if (ytMatch && ytMatch[1]) {
        embedUrl = `https://www.youtube.com/embed/${ytMatch[1]}?autoplay=1&rel=0`;
    }

    const frame = document.getElementById('videoFrame');
    const overlay = document.getElementById('videoOverlay');
    if (frame && overlay) {
        frame.src = embedUrl;
        overlay.classList.add('active');
        overlay.setAttribute('aria-hidden', 'false');
    }
}

function closeTrailer() {
    const frame = document.getElementById('videoFrame');
    const overlay = document.getElementById('videoOverlay');
    if (frame && overlay) {
        frame.src = '';
        overlay.classList.remove('active');
        overlay.setAttribute('aria-hidden', 'true');
    }
}

// 2. SWEETALERT2 DELETE CONFIRMATION
function confirmDelete(formId, itemName) {
    if (typeof Swal === 'undefined') {
        const form = document.getElementById(formId);
        if (form) form.submit();
        return;
    }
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
    }).then((confirmation) => {
        if (!confirmation.isConfirmed) return;
        const form = document.getElementById(formId);
        if (form) form.submit();
    });
}

// 3. LIVE IMAGE PREVIEW
function previewImage(input, previewImgId) {
    const preview = document.getElementById(previewImgId);
    if (!preview) return;

    if (input.files && input.files[0]) {
        const reader = new FileReader();
        reader.onload = (event) => {
            preview.src = event.target.result;
            preview.classList.remove('d-none');
            preview.parentElement?.querySelector('.preview-placeholder')?.classList.add('d-none');
        };
        reader.readAsDataURL(input.files[0]);
    }
}

// 4. SUCCESS TOAST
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

// Configure jQuery Validate for instant feedback on blur
(function configureValidator() {
    if (window.jQuery && jQuery.validator) {
        jQuery.validator.setDefaults({
            onfocusout: function (element) { this.element(element); },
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