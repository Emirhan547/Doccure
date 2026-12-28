(() => {
    const container = document.getElementById('prescription-items');
    const template = document.getElementById('prescription-item-template');
    const addButton = document.getElementById('add-prescription-item');

    if (!(container instanceof HTMLElement) ||
        !(template instanceof HTMLTemplateElement) ||
        !(addButton instanceof HTMLButtonElement)) {
        return;
    }

    /** Rebuilds posted field names after an item is added or removed. */
    const renumberItems = () => {
        const rows = container.querySelectorAll('[data-item-row]');
        rows.forEach((row, index) => {
            if (!(row instanceof HTMLElement)) return;
            const fields = row.querySelectorAll('[data-field]');
            fields.forEach((field) => {
                if (!(field instanceof HTMLInputElement)) return;
                const property = field.dataset.field;
                if (property) field.name = `PrescriptionItems[${index}].${property}`;
            });
            const title = row.querySelector('[data-item-title]');
            if (title instanceof HTMLElement) title.textContent = `İlaç ${index + 1}`;
        });
    };

    addButton.addEventListener('click', () => {
        const fragment = template.content.cloneNode(true);
        if (fragment instanceof DocumentFragment) {
            container.appendChild(fragment);
            renumberItems();
        }
    });

    container.addEventListener('click', (event) => {
        if (!(event.target instanceof Element)) return;
        const removeButton = event.target.closest('[data-remove-item]');
        if (!(removeButton instanceof HTMLButtonElement)) return;
        const row = removeButton.closest('[data-item-row]');
        if (row instanceof HTMLElement) row.remove();
        if (container.querySelectorAll('[data-item-row]').length === 0) {
            const fragment = template.content.cloneNode(true);
            if (fragment instanceof DocumentFragment) container.appendChild(fragment);
        }
        renumberItems();
    });

    renumberItems();
})();
