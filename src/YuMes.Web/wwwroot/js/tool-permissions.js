(() => {
    const editDialog = document.getElementById('tool-edit-dialog');
    const editOpener = document.querySelector('[data-tool-edit-open]');
    if (editDialog && editOpener) {
        const form = editDialog.querySelector('form');
        editOpener.addEventListener('click', () => { form.reset(); editDialog.showModal(); });
        editDialog.querySelector('[data-tool-edit-close]').addEventListener('click', () => editDialog.close());
        editDialog.addEventListener('close', () => { form.reset(); editOpener.focus(); });
    }
    for (const opener of document.querySelectorAll('[data-tool-manage-open]')) {
        const dialog = document.getElementById(opener.getAttribute('aria-controls'));
        const form = dialog.querySelector('form');
        const input = form.querySelector('[data-expected-name]');
        const reset = () => { form.reset(); input.setCustomValidity(''); };
        opener.addEventListener('click', () => { reset(); dialog.showModal(); });
        input.addEventListener('input', () => input.setCustomValidity(input.value && input.value !== input.dataset.expectedName ? 'The name must match the tool’s current name exactly.' : ''));
        dialog.querySelector('[data-tool-manage-close]').addEventListener('click', () => dialog.close());
        dialog.addEventListener('close', () => { reset(); opener.focus(); });
    }
    for (const form of document.querySelectorAll('[data-user-role-save]')) {
        form.addEventListener('submit', async event => {
            event.preventDefault();
            const button = event.submitter || form.querySelector('button[type="submit"]');
            const error = form.querySelector('[data-user-role-error]');
            if (!button || button.disabled) return;
            if (error) error.hidden = true;
            const started = window.YuMesActionButton?.start(button, 'Saving…');
            if (!started) return;
            try {
                const response = await fetch(form.action, {
                    method: 'POST',
                    body: new FormData(form),
                    credentials: 'same-origin',
                    headers: { 'X-Requested-With': 'XMLHttpRequest' }
                });
                if (!response.ok || !response.redirected || new URL(response.url).origin !== location.origin)
                    throw new Error('The permissions could not be saved. Please retry.');
                location.assign(response.url);
            } catch (exception) {
                if (error) {
                    error.textContent = exception.message || 'The permissions could not be saved. Please retry.';
                    error.hidden = false;
                }
                window.YuMesActionButton.stop(button, 'Save');
            }
        });
    }
})();
