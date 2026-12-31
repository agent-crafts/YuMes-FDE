(() => {
    const selector = '[data-ai-usage-url]';
    const initialized = new WeakSet();

    async function refresh(element) {
        try {
            const response = await fetch(element.dataset.aiUsageUrl, { credentials: 'same-origin', cache: 'no-store' });
            if (!response.ok) return;
            const status = await response.json();
            element.textContent = status.enabled
                ? `${status.remaining} / ${status.dailyLimit} messages remaining today (UTC)`
                : 'AI access is disabled.';
        } catch {
            // Usage display is optional; the server still enforces the limit.
        }
    }

    function initialize(root) {
        const elements = root.querySelectorAll ? [...root.querySelectorAll(selector)] : [];
        if (root.matches?.(selector)) elements.push(root);
        elements.forEach(element => {
            if (initialized.has(element)) return;
            initialized.add(element);
            refresh(element);
        });
    }

    initialize(document);
    new MutationObserver(records => records.forEach(record =>
        record.addedNodes.forEach(node => {
            if (node.nodeType === Node.ELEMENT_NODE) initialize(node);
        }))).observe(document.body, { childList: true, subtree: true });
    document.addEventListener('ai-usage-changed', () => document.querySelectorAll(selector).forEach(refresh));
})();
