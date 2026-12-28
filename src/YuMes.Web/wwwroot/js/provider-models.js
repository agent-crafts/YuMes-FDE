'use strict';

(() => {
    const dialog = document.getElementById('model-dialog');
    if (!dialog || typeof dialog.showModal !== 'function') return;

    let trigger;
    let request;

    document.addEventListener('click', async event => {
        const link = event.target.closest('[data-model-dialog]');
        if (!link || event.defaultPrevented || event.button !== 0 ||
            event.metaKey || event.ctrlKey || event.shiftKey || event.altKey) return;

        event.preventDefault();
        request?.abort();
        const current = new AbortController();
        request = current;
        try {
            const response = await fetch(link.href, {
                headers: { 'X-YuMes-Model-Dialog': '1' },
                signal: current.signal
            });
            if (!response.ok || response.redirected) throw new Error('Model form unavailable');
            const html = await response.text();
            if (current.signal.aborted) return;
            trigger = link;
            dialog.innerHTML = html;
            dialog.showModal();
        } catch {
            if (!current.signal.aborted) location.assign(link.href);
        }
    });

    dialog.addEventListener('click', event => {
        if (!event.target.closest('[data-close-model-dialog]')) return;
        event.preventDefault();
        dialog.close();
    });

    dialog.addEventListener('close', () => {
        dialog.replaceChildren();
        trigger?.focus();
        trigger = null;
    });

    if (document.querySelector('[data-model-dialog-reopen]')) dialog.showModal();

    const availabilityDialog = document.getElementById('model-availability-dialog');
    let availabilityTrigger;

    document.addEventListener('click', event => {
        const openButton = event.target.closest('[data-model-availability-open]');
        if (openButton && availabilityDialog) {
            availabilityTrigger = openButton;
            availabilityDialog.showModal();
            return;
        }

        if (event.target.closest('[data-close-model-availability]')) {
            availabilityDialog?.close();
        }
    });

    availabilityDialog?.addEventListener('close', () => {
        availabilityTrigger?.focus();
        availabilityTrigger = null;
    });

    const deleteDialog = document.getElementById('model-delete-dialog');
    let deleteTrigger;

    document.addEventListener('click', event => {
        const openButton = event.target.closest('[data-model-delete-open]');
        if (openButton && deleteDialog) {
            deleteTrigger = openButton;
            deleteDialog.showModal();
            return;
        }

        const closeButton = event.target.closest('[data-close-model-delete]');
        if (closeButton && deleteDialog) {
            event.preventDefault();
            deleteDialog.close();
        }
    });

    deleteDialog?.addEventListener('close', () => {
        deleteTrigger?.focus();
        deleteTrigger = null;
    });
})();
