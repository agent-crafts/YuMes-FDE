(() => {
    'use strict';

    const dialog = document.getElementById('ask-yumes-dialog');
    const opener = document.querySelector('[data-ask-yumes-open]');
    if (!dialog || !opener) return;

    const form = dialog.querySelector('form');
    const question = form.querySelector('textarea');
    const submit = form.querySelector('[type="submit"]');
    const messages = dialog.querySelector('[role="log"]');
    const welcome = messages.querySelector('.ask-yumes-welcome');
    const error = form.querySelector('[role="alert"]');
    let history = [];
    let request = null;

    function renderAnswer(message, answer) {
        const block = message.querySelector('.ask-yumes-message-body');
        block.querySelector('p').textContent = answer.intro;
        if (answer.steps.length) {
            const steps = document.createElement('ol');
            answer.steps.forEach(step => {
                const item = document.createElement('li');
                item.textContent = step;
                steps.append(item);
            });
            block.append(steps);
        }
        if (answer.closing) {
            const closing = document.createElement('p');
            closing.textContent = answer.closing;
            block.append(closing);
        }
        if (answer.suggestions.length) {
            const suggestions = document.createElement('div');
            suggestions.className = 'ask-yumes-followups';
            const title = document.createElement('span');
            title.className = 'ask-yumes-followups-title';
            title.textContent = document.documentElement.lang.startsWith('ar') ? 'أسئلة مقترحة' : 'Suggested questions';
            suggestions.append(title);
            answer.suggestions.forEach(suggestion => {
                const button = document.createElement('button');
                button.type = 'button';
                button.textContent = suggestion;
                button.addEventListener('click', () => {
                    question.value = suggestion;
                    form.requestSubmit();
                });
                suggestions.append(button);
            });
            block.append(suggestions);
        }
    }

    function addMessage(author, content) {
        const message = document.createElement('div');
        message.className = 'ask-yumes-message ' + (author === 'You' ? 'ask-yumes-user' : 'ask-yumes-assistant');
        const body = document.createElement('p');
        body.textContent = content;
        const contentBlock = document.createElement('div');
        contentBlock.className = 'ask-yumes-message-body';
        contentBlock.append(body);
        if (author !== 'You') {
            message.append(dialog.querySelector('[data-ask-avatar]').content.cloneNode(true));
        }
        message.append(contentBlock);
        messages.append(message);
        messages.scrollTop = messages.scrollHeight;
        return message;
    }

    opener.addEventListener('click', () => {
        dialog.showModal();
        question.focus();
    });
    dialog.querySelector('[data-ask-close]').addEventListener('click', () => dialog.close());
    const expand = dialog.querySelector('[data-ask-expand]');
    function resetChat() {
        request?.abort();
        request = null;
        history = [];
        messages.replaceChildren(welcome);
        form.reset();
        error.hidden = true;
        submit.disabled = false;
    }
    dialog.querySelector('[data-ask-new]').addEventListener('click', () => {
        resetChat();
        question.focus();
    });
    expand.addEventListener('click', () => {
        const expanded = dialog.classList.toggle('is-expanded');
        expand.setAttribute('aria-pressed', String(expanded));
        expand.title = expanded ? 'Restore chat size' : 'Expand chat';
        expand.setAttribute('aria-label', expand.title);
    });
    dialog.addEventListener('close', () => {
        resetChat();
        dialog.classList.remove('is-expanded');
        expand.setAttribute('aria-pressed', 'false');
        expand.title = 'Expand chat';
        expand.setAttribute('aria-label', 'Expand chat');
        opener.focus();
    });

    dialog.querySelectorAll('[data-ask-suggestion]').forEach(button => {
        button.addEventListener('click', () => {
            question.value = button.textContent.trim();
            form.requestSubmit();
        });
    });

    form.addEventListener('submit', async event => {
        event.preventDefault();
        const text = question.value.trim();
        if (!text || request) return;

        const current = new AbortController();
        request = current;
        submit.disabled = true;
        error.hidden = true;
        welcome.remove();
        const userMessage = addMessage('You', text);
        const pending = addMessage('Ask YuMes', 'Thinking…');
        question.value = '';

        try {
            const response = await fetch(dialog.dataset.endpoint, {
                method: 'POST',
                credentials: 'same-origin',
                signal: current.signal,
                headers: {
                    'Content-Type': 'application/json',
                    'RequestVerificationToken': form.querySelector('[name="__RequestVerificationToken"]').value
                },
                body: JSON.stringify({ question: text, history })
            });
            if (!response.ok || response.redirected) {
                const failure = await response.json().catch(() => null);
                throw new Error(response.status === 429 && failure?.error ? failure.error : 'Request failed');
            }
            const result = await response.json();
            if (typeof result.intro !== 'string' || !result.intro.trim() ||
                !Array.isArray(result.steps) || !Array.isArray(result.suggestions)) throw new Error('Invalid answer');
            if (request !== current) return;

            renderAnswer(pending, result);
            const answerText = [result.intro, ...result.steps, result.closing].filter(Boolean).join('\n');
            history.push({ user: text, assistant: answerText.slice(0, 4000) });
            while (history.length > 8 ||
                history.reduce((total, turn) => total + turn.user.length + turn.assistant.length, 0) > 24000) {
                history.shift();
            }
        } catch (exception) {
            if (request !== current || current.signal.aborted) return;
            pending.remove();
            userMessage.remove();
            if (!messages.querySelector('.ask-yumes-message')) messages.append(welcome);
            question.value = text;
            error.textContent = exception.message === 'Request failed' ? 'Could not get an answer. Please try again.' : exception.message;
            error.hidden = false;
        } finally {
            document.dispatchEvent(new Event('ai-usage-changed'));
            if (request === current) {
                request = null;
                submit.disabled = false;
                question.focus();
                messages.scrollTop = messages.scrollHeight;
            }
        }
    });
})();
