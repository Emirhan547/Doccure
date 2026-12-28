/* Doccure admin shell interactions. */
const Shell = (() => {
    const sidebar = document.getElementById('sidebar');
    const backdrop = document.getElementById('sb-backdrop');
    const toggle = document.getElementById('sidebar-toggle');
    const isMobile = () => window.innerWidth < 992;

    try {
        if (sidebar && !isMobile() && localStorage.getItem('doccure-admin-sidebar') === 'collapsed') {
            sidebar.classList.add('collapsed');
        }
    } catch {
        // Sidebar still works when browser storage is unavailable.
    }

    function toggleSidebar() {
        if (!sidebar) return;
        if (isMobile()) {
            sidebar.classList.toggle('open');
            backdrop?.classList.toggle('show');
        } else {
            sidebar.classList.toggle('collapsed');
            try {
                localStorage.setItem(
                    'doccure-admin-sidebar',
                    sidebar.classList.contains('collapsed') ? 'collapsed' : 'expanded'
                );
            } catch {
                // Do not interrupt navigation when browser storage is unavailable.
            }
        }
    }

    function closeSidebar() {
        sidebar?.classList.remove('open');
        backdrop?.classList.remove('show');
    }

    toggle?.addEventListener('click', toggleSidebar);
    backdrop?.addEventListener('click', closeSidebar);
    window.addEventListener('resize', () => {
        if (!isMobile()) closeSidebar();
    });

    document.querySelectorAll('.sb-item').forEach(item => {
        item.addEventListener('click', () => {
            document.querySelectorAll('.sb-item').forEach(x => x.classList.remove('active'));
            item.classList.add('active');
            if (isMobile()) closeSidebar();
        });
    });

    function updateDate() {
        const element = document.getElementById('tb-date');
        if (!element) return;
        element.textContent = new Date().toLocaleDateString('tr-TR', {
            weekday: 'short', day: 'numeric', month: 'short', year: 'numeric'
        });
    }
    updateDate();

    function setPage(title, path) {
        const titleElement = document.getElementById('tb-title');
        const pathElement = document.getElementById('tb-path');
        if (titleElement) titleElement.textContent = title;
        if (pathElement) pathElement.textContent = path;
        document.title = `Doccure – ${title}`;
    }

    function toast(message, type = 'info', icon = 'bi-info-circle') {
        const host = document.getElementById('toast-host');
        if (!host) return;

        const item = document.createElement('div');
        item.className = `toast-item ${type}`;

        const iconElement = document.createElement('i');
        iconElement.className = `bi ${icon} t-icon ${type}`;
        iconElement.style.fontSize = '16px';
        iconElement.style.flexShrink = '0';

        const textElement = document.createElement('span');
        textElement.style.flex = '1';
        textElement.style.lineHeight = '1.4';
        textElement.textContent = String(message ?? '');

        const closeButton = document.createElement('button');
        closeButton.type = 'button';
        closeButton.className = 't-close';
        closeButton.setAttribute('aria-label', 'Bildirimi kapat');
        closeButton.innerHTML = '<i class="bi bi-x"></i>';
        closeButton.addEventListener('click', () => item.remove());

        item.append(iconElement, textElement, closeButton);
        host.appendChild(item);

        window.setTimeout(() => {
            item.classList.add('out');
            item.addEventListener('animationend', () => item.remove(), { once: true });
        }, 3800);
    }

    // Lightweight client-side filter used by Admin list pages.
    document.querySelectorAll('[data-admin-table-search]').forEach(input => {
        const tableId = input.getAttribute('data-admin-table-search');
        const table = tableId ? document.getElementById(tableId) : null;
        if (!(input instanceof HTMLInputElement) || !(table instanceof HTMLTableElement)) return;

        input.addEventListener('input', () => {
            const query = input.value.trim().toLocaleLowerCase('tr-TR');
            const rows = Array.from(table.querySelectorAll('tbody tr[data-search]'));
            let visibleCount = 0;

            rows.forEach(row => {
                const text = (row.getAttribute('data-search') || '').toLocaleLowerCase('tr-TR');
                const visible = !query || text.includes(query);
                row.hidden = !visible;
                if (visible) visibleCount++;
            });

            const body = table.tBodies[0];
            if (!body || rows.length === 0) return;

            let emptyRow = body.querySelector('[data-admin-filter-empty]');
            if (query && visibleCount === 0 && !emptyRow) {
                emptyRow = document.createElement('tr');
                emptyRow.setAttribute('data-admin-filter-empty', 'true');
                const cell = document.createElement('td');
                cell.colSpan = Math.max(1, table.tHead?.rows[0]?.cells.length || 1);
                cell.className = 'text-center text-muted py-4';
                cell.textContent = 'Aramanızla eşleşen kayıt bulunamadı.';
                emptyRow.appendChild(cell);
                body.appendChild(emptyRow);
            } else if ((!query || visibleCount > 0) && emptyRow) {
                emptyRow.remove();
            }
        });
    });

    document.addEventListener('keydown', event => {
        if (event.key === 'Escape') closeSidebar();
    });

    return { toggleSidebar, closeSidebar, setPage, toast };
})();
