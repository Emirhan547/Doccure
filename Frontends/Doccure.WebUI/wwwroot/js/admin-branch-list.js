/** Branch list page behavior. Kept outside the Razor view to simplify editor analysis. */

(function () {
    'use strict';

    /** @type {string} */
    let _cat = 'all';
    /** @type {string} */
    let _delName = '';
    /** @type {string} */
    let _delId = '';
    /** @type {HTMLElement | null} */
    let _delCard = null;

    /** @param {string} message
     *  @param {string} [type]
     *  @param {string} [icon]
     */
    function toast(message, type, icon) {
        const host = document.getElementById('toast-host');
        if (!(host instanceof HTMLElement)) {
            console.info(message);
            return;
        }

        const toastType = type || 'info';
        const toastIcon = icon || 'bi-info-circle';
        const item = document.createElement('div');
        item.className = `toast-item ${toastType}`;

        const iconElement = document.createElement('i');
        iconElement.className = `bi ${toastIcon} t-icon ${toastType}`;
        iconElement.style.fontSize = '16px';
        iconElement.style.flexShrink = '0';

        const textElement = document.createElement('span');
        textElement.style.flex = '1';
        textElement.style.lineHeight = '1.4';
        textElement.textContent = message;

        const closeButton = document.createElement('button');
        closeButton.type = 'button';
        closeButton.className = 't-close';
        closeButton.setAttribute('aria-label', 'Bildirimi kapat');
        closeButton.innerHTML = '<i class="bi bi-x"></i>';
        closeButton.addEventListener('click', function () {
            item.remove();
        });

        item.append(iconElement, textElement, closeButton);
        host.appendChild(item);

        window.setTimeout(function () {
            item.classList.add('out');
            item.addEventListener('animationend', function () {
                item.remove();
            }, { once: true });
        }, 3800);
    }

    function setPage() {
        const title = document.getElementById('tb-title');
        const path = document.getElementById('tb-path');
        if (title) title.textContent = 'Branşlar';
        if (path) path.textContent = 'Admin Paneli / Klinik / Branşlar';
        document.title = 'Doccure – Branş Yönetimi';
    }

    /** @param {string} view */
    function setView(view) {
        const grid = document.getElementById('bc-grid');
        const gridButton = document.getElementById('bc-vg');
        const listButton = document.getElementById('bc-vl');

        if (grid) grid.classList.toggle('list-mode', view === 'list');
        if (gridButton) gridButton.classList.toggle('active', view === 'grid');
        if (listButton) listButton.classList.toggle('active', view === 'list');
        if (view === 'list') closeAllExpand();
    }

    /** @param {string} category */
    function setTab(category) {
        _cat = category || 'all';
        document.querySelectorAll('.bc-tab').forEach(function (tab) {
            if (tab instanceof HTMLButtonElement) {
                tab.classList.toggle('active', tab.dataset.cat === _cat);
            }
        });
        filter();
    }

    function filter() {
        const search = document.getElementById('bc-search');
        const query = search instanceof HTMLInputElement
            ? search.value.toLocaleLowerCase('tr-TR').trim()
            : '';

        const grid = document.getElementById('bc-grid');
        if (!(grid instanceof HTMLElement)) return;

        let visibleCount = 0;
        grid.querySelectorAll('.bc-card').forEach(function (element) {
            if (!(element instanceof HTMLElement)) return;

            const matchesCategory = _cat === 'all' || element.dataset.cat === _cat;
            const name = (element.dataset.name || '').toLocaleLowerCase('tr-TR');
            const visible = matchesCategory && name.includes(query);

            element.style.display = visible ? '' : 'none';
            if (visible) visibleCount++;
        });

        const count = document.getElementById('bc-count');
        if (count) count.textContent = String(visibleCount);

        let empty = document.getElementById('bc-empty-dyn');
        if (visibleCount === 0 && !empty) {
            empty = document.createElement('div');
            empty.id = 'bc-empty-dyn';
            empty.className = 'bc-empty';

            const icon = document.createElement('i');
            icon.className = 'bi bi-search';
            const heading = document.createElement('div');
            heading.className = 'bc-empty-title';
            heading.textContent = 'Sonuç bulunamadı';
            const description = document.createElement('div');
            description.style.fontSize = '13px';
            description.textContent = 'Farklı arama terimi veya kategori deneyin.';

            empty.append(icon, heading, description);
            grid.appendChild(empty);
        } else if (visibleCount > 0 && empty) {
            empty.remove();
        }
    }

    /** @param {string | number} index
     *  @param {string} branchId
     */
    function toggleDocs(index, branchId) {
        const panel = document.getElementById(`bc-exp-${index}`);
        if (!(panel instanceof HTMLElement)) return;

        const wasOpen = panel.classList.contains('open');
        closeAllExpand();

        if (!wasOpen) {
            panel.classList.add('open');
            const card = panel.closest('.bc-card');
            const button = card?.querySelector('.bc-btn.primary');
            if (button instanceof HTMLButtonElement) {
                button.innerHTML = '<i class="bi bi-chevron-up"></i> Gizle';
            }

            if (panel.dataset.loaded !== 'true') {
                void loadDoctors(panel, branchId);
            }
        }
    }

    /** @param {HTMLElement} panel
     *  @param {string} branchId
     */
    async function loadDoctors(panel, branchId) {
        try {
            const response = await fetch(
                `/Admin/Branch/GetDoctors?branchId=${encodeURIComponent(branchId)}`,
                {
                    headers: {
                        'X-Requested-With': 'XMLHttpRequest',
                        'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]')?.value ?? ''
                    }
                }
            );

            if (!response.ok) throw new Error(`HTTP ${response.status}`);

            /** @type {{ fullName?: string, branchId?: string | number | null }[] | null} */
            const doctors = await response.json();
            panel.dataset.loaded = 'true';

            const heading = document.createElement('div');
            heading.className = 'bc-expand-title';
            heading.textContent = 'Doktorlar';

            if (!Array.isArray(doctors) || doctors.length === 0) {
                const empty = document.createElement('div');
                empty.style.cssText = 'text-align:center;padding:16px 0;color:var(--text-muted);font-size:13px';
                empty.textContent = 'Bu branşa kayıtlı doktor bulunamadı.';
                panel.replaceChildren(heading, empty);
                return;
            }

            const colors = ['#3B82F6', '#10B981', '#F59E0B', '#7C3AED', '#06B6D4', '#6366F1'];
            const rows = document.createDocumentFragment();

            doctors.forEach(function (doctor, index) {
                const fullName = typeof doctor.fullName === 'string' ? doctor.fullName : 'Dr';
                const experienceLabel = Number.isFinite(Number(doctor.experienceYear))
                    ? `${Number(doctor.experienceYear)} yıl deneyim`
                    : 'Deneyim bilgisi yok';
                const hourlyFee = Number(doctor.pricePerHour);
                const details = [experienceLabel];
                if (Number.isFinite(hourlyFee) && hourlyFee > 0) {
                    details.push(`${hourlyFee.toLocaleString('tr-TR', { maximumFractionDigits: 2 })} ₺/saat`);
                }
                const initials = fullName
                    .split(' ')
                    .filter(Boolean)
                    .slice(0, 2)
                    .map(function (word) { return word.charAt(0).toLocaleUpperCase('tr-TR'); })
                    .join('');

                const row = document.createElement('div');
                row.className = 'bc-doc-row';

                const avatar = document.createElement('div');
                avatar.className = 'bc-doc-av';
                avatar.style.background = colors[index % colors.length];
                avatar.textContent = initials;

                const info = document.createElement('div');
                const name = document.createElement('div');
                name.className = 'bc-doc-name';
                name.textContent = fullName;
                const branch = document.createElement('div');
                branch.className = 'bc-doc-spec';
                branch.textContent = details.join(' · ');

                info.append(name, branch);
                row.append(avatar, info);
                rows.appendChild(row);
            });

            panel.replaceChildren(heading, rows);
        } catch (error) {
            const heading = document.createElement('div');
            heading.className = 'bc-expand-title';
            heading.textContent = 'Doktorlar';
            const message = document.createElement('div');
            message.style.cssText = 'text-align:center;padding:16px 0;color:var(--danger);font-size:13px';
            message.textContent = 'Doktorlar yüklenemedi.';
            panel.replaceChildren(heading, message);
            console.error('Branch doctors could not be loaded.', error);
        }
    }

    function closeAllExpand() {
        document.querySelectorAll('.bc-expand.open').forEach(function (element) {
            element.classList.remove('open');
        });

        document.querySelectorAll('.bc-btn.primary').forEach(function (element) {
            if (element instanceof HTMLButtonElement && (element.textContent || '').includes('Gizle')) {
                element.innerHTML = '<i class="bi bi-people"></i> Doktorlar';
            }
        });
    }

    /** @param {string} id */
    function open(id) {
        const modal = document.getElementById(id);
        if (!(modal instanceof HTMLElement)) return;
        modal.classList.add('show');
        document.body.style.overflow = 'hidden';
    }

    /** @param {string} id */
    function close(id) {
        const modal = document.getElementById(id);
        if (!(modal instanceof HTMLElement)) return;
        modal.classList.remove('show');
        document.body.style.overflow = '';
    }

    /** @param {string} name
     *  @param {string} id
     *  @param {HTMLElement | null} card
     */
    function confirmDelete(name, id, card) {
        _delName = name;
        _delId = id;
        _delCard = card;

        const nameElement = document.getElementById('bc-del-name');
        if (nameElement) nameElement.textContent = name;
        open('bc-m-delete');
    }

    async function execDelete() {
        if (!_delId) {
            toast('Silinecek branş seçilemedi.', 'danger', 'bi-exclamation-circle');
            return;
        }

        try {
            const response = await fetch(
                `/Admin/Branch/DeleteBranch?id=${encodeURIComponent(_delId)}`,
                {
                    method: 'POST',
                    headers: {
                        'X-Requested-With': 'XMLHttpRequest',
                        'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]')?.value ?? ''
                    }
                }
            );

            if (!response.ok) {
                let message = `Silme işlemi başarısız oldu (HTTP ${response.status}).`;
                try {
                    const payload = await response.json();
                    if (typeof payload.message === 'string' && payload.message.trim()) {
                        message = payload.message;
                    }
                } catch {
                    // Keep the status-based fallback when the response has no JSON body.
                }
                throw new Error(message);
            }

            close('bc-m-delete');
            removeCard();
            toast(`"${_delName}" branşı silindi.`, 'success', 'bi-trash3');
        } catch (error) {
            console.error('Branch delete failed.', error);
            toast(error instanceof Error ? error.message : 'Silme işlemi başarısız oldu.', 'danger', 'bi-exclamation-circle');
        }
    }

    function removeCard() {
        const card = _delCard;
        _delCard = null;
        if (!card) return;

        card.style.transition = 'opacity .3s ease, transform .3s ease';
        card.style.opacity = '0';
        card.style.transform = 'scale(.94)';
        window.setTimeout(function () {
            card.remove();
            filter();
        }, 320);
    }

    function exportList() {
        const cards = Array.from(document.querySelectorAll('.bc-card'))
            .filter(card => card instanceof HTMLElement && card.style.display !== 'none');

        if (cards.length === 0) {
            toast('Dışa aktarılacak branş bulunamadı.', 'warning', 'bi-exclamation-circle');
            return;
        }

        const columns = ['Branş Adı', 'Branş Kodu', 'Durum', 'Doktor Sayısı', 'Aylık Randevu', 'Yatak Sayısı', 'Puan', 'Doluluk (%)'];
        const rows = cards.map(card => [
            card.querySelector('.bc-card-name')?.textContent?.trim() || '',
            card.dataset.code || '',
            card.dataset.status || '',
            card.dataset.doctorCount || '0',
            card.dataset.monthlyAppointments || '0',
            card.dataset.bedCount || '0',
            card.dataset.rating || '0',
            card.dataset.occupancy || '0'
        ]);
        const escape = value => `"${String(value).replaceAll('"', '""')}"`;
        const csv = '\uFEFF' + [columns, ...rows].map(row => row.map(escape).join(';')).join('\r\n');
        const blob = new Blob([csv], { type: 'text/csv;charset=utf-8;' });
        const url = URL.createObjectURL(blob);
        const link = document.createElement('a');
        link.href = url;
        link.download = `doccure-branslar-${new Date().toISOString().slice(0, 10)}.csv`;
        document.body.appendChild(link);
        link.click();
        link.remove();
        window.setTimeout(() => URL.revokeObjectURL(url), 1000);
        toast(`${rows.length} branş CSV olarak dışa aktarıldı.`, 'success', 'bi-download');
    }

    function attachPageEvents() {
        const search = document.getElementById('bc-search');
        if (search instanceof HTMLInputElement) {
            search.addEventListener('input', filter);
        }

        document.querySelectorAll('[data-action="export-list"]').forEach(function (element) {
            if (element instanceof HTMLButtonElement) {
                element.addEventListener('click', exportList);
            }
        });

        document.querySelectorAll('[data-action="set-view"]').forEach(function (element) {
            if (element instanceof HTMLButtonElement) {
                element.addEventListener('click', function () {
                    setView(element.dataset.view || 'grid');
                });
            }
        });

        document.querySelectorAll('[data-action="exec-delete"]').forEach(function (element) {
            if (element instanceof HTMLButtonElement) {
                element.addEventListener('click', function () {
                    void execDelete();
                });
            }
        });

        document.querySelectorAll('[data-close-modal]').forEach(function (element) {
            if (element instanceof HTMLButtonElement) {
                element.addEventListener('click', function () {
                    close(element.dataset.closeModal || '');
                });
            }
        });

        document.querySelectorAll('.bc-tab').forEach(function (element) {
            if (element instanceof HTMLButtonElement) {
                element.addEventListener('click', function () {
                    setTab(element.dataset.cat || 'all');
                });
            }
        });

        document.querySelectorAll('[data-action="toggle-doctors"]').forEach(function (element) {
            if (element instanceof HTMLButtonElement) {
                element.addEventListener('click', function () {
                    toggleDocs(element.dataset.index || '', element.dataset.branchId || '');
                });
            }
        });

        document.querySelectorAll('[data-action="confirm-delete"]').forEach(function (element) {
            if (element instanceof HTMLButtonElement) {
                element.addEventListener('click', function () {
                    const card = element.closest('.bc-card');
                    confirmDelete(
                        element.dataset.branchName || '',
                        element.dataset.branchId || '',
                        card instanceof HTMLElement ? card : null
                    );
                });
            }
        });

        document.querySelectorAll('.bc-overlay').forEach(function (element) {
            if (element instanceof HTMLElement) {
                element.addEventListener('click', function (event) {
                    if (event.target === element) close(element.id);
                });
            }
        });

        document.addEventListener('keydown', function (event) {
            if (event.key === 'Escape') {
                document.querySelectorAll('.bc-overlay.show').forEach(function (element) {
                    if (element instanceof HTMLElement) close(element.id);
                });
            }
        });
    }

    attachPageEvents();
    setPage();

})();
