(() => {
    'use strict';

    document.addEventListener('click', async event => {
        const button = event.target.closest('[data-copy-value]');
        if (!button) return;

        const value = button.dataset.copyValue;
        const feedback = button.parentElement.querySelector('.studio-copy-feedback');
        let copied = false;

        try {
            await navigator.clipboard.writeText(value);
            copied = true;
        } catch {
            const field = document.createElement('textarea');
            field.value = value;
            field.style.position = 'fixed';
            field.style.opacity = '0';
            (button.closest('dialog') || document.body).appendChild(field);
            field.select();
            try {
                copied = document.execCommand('copy');
            } catch {
                copied = false;
            } finally {
                field.remove();
                button.focus();
            }
        }

        feedback.textContent = copied ? 'Copied' : 'Could not copy';
        clearTimeout(button.copyFeedbackTimeout);
        button.copyFeedbackTimeout = setTimeout(() => { feedback.textContent = ''; }, 2500);
    });
})();
