(() => {
    'use strict';

    const resetButtons = () => {
        document.querySelectorAll('form[data-loading-form] button[data-loading-original]').forEach(button => {
            if (!(button instanceof HTMLButtonElement)) return;
            button.innerHTML = button.dataset.loadingOriginal ?? button.innerHTML;
            button.disabled = false;
            delete button.dataset.loadingOriginal;
        });
    };

    document.querySelectorAll('form[data-loading-form]').forEach(form => {
        if (!(form instanceof HTMLFormElement) || form.dataset.loadingBound === 'true') return;
        form.dataset.loadingBound = 'true';

        form.addEventListener('submit', event => {
            if (event.defaultPrevented) return;
            const submitter = event.submitter instanceof HTMLButtonElement
                ? event.submitter
                : form.querySelector('button[type="submit"], button:not([type])');
            if (!(submitter instanceof HTMLButtonElement) || submitter.disabled) return;

            submitter.dataset.loadingOriginal = submitter.innerHTML;
            const label = submitter.dataset.loadingText || 'İşleniyor…';
            submitter.disabled = true;
            submitter.innerHTML = `<span class="spinner-border spinner-border-sm me-2" role="status" aria-hidden="true"></span>${label}`;
        });
    });

    window.addEventListener('pageshow', resetButtons);
})();
