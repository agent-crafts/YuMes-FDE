'use strict';

document.querySelectorAll('[data-discipline-dialog]').forEach(button => {
    button.addEventListener('click', () => {
        document.getElementById(button.dataset.disciplineDialog)?.showModal();
    });
});

document.querySelectorAll('[data-close-discipline-dialog]').forEach(button => {
    button.addEventListener('click', () => button.closest('dialog')?.close());
});

document.querySelectorAll('[data-discipline-reopen]').forEach(marker => {
    document.getElementById(marker.dataset.disciplineReopen)?.showModal();
});

document.querySelectorAll('[data-profile-actions-menu]').forEach(menu => {
    const summary = menu.querySelector('summary');
    document.addEventListener('click', event => {
        if (menu.open && !menu.contains(event.target)) menu.open = false;
    });
    menu.addEventListener('keydown', event => {
        if (event.key === 'Escape' && menu.open) {
            menu.open = false;
            summary.focus();
        }
    });
    const dialog = document.getElementById('discipline-delete');
    dialog?.addEventListener('close', () => {
        if (menu.open) {
            menu.open = false;
            summary.focus();
        }
    });
});
