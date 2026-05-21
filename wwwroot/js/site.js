// TicketDesk - Site JS

document.addEventListener('DOMContentLoaded', function () {

    // Auto-dismiss alerts after 5 seconds
    const alerts = document.querySelectorAll('.alert');
    alerts.forEach(function (alert) {
        setTimeout(function () {
            alert.style.opacity = '0';
            alert.style.transition = 'opacity 0.4s';
            setTimeout(function () { alert.remove(); }, 400);
        }, 5000);
    });

    // Character counter for textareas
    const textareas = document.querySelectorAll('.form-textarea');
    textareas.forEach(function (ta) {
        const hint = ta.closest('.form-group')?.querySelector('.char-hint');
        if (hint) {
            ta.addEventListener('input', function () {
                const len = ta.value.length;
                hint.textContent = len + ' karakter';
            });
        }
    });

    // Confirm dialogs handled via onsubmit in HTML
    // Active nav link highlighting
    const currentPath = window.location.pathname.toLowerCase();
    const navLinks = document.querySelectorAll('.nav-link');
    navLinks.forEach(function (link) {
        const href = link.getAttribute('href')?.toLowerCase() || '';
        if (href && currentPath.startsWith(href) && href !== '/') {
            link.classList.add('active');
        }
    });

});
