(() => {
    'use strict';

    const params = new URLSearchParams(window.location.search);
    const state = {
        query: params.get('query') || '',
        city: params.get('city') || '',
        speciality: params.get('speciality') || '',
        minRating: params.has('minRating') ? Number(params.get('minRating')) : null,
        isAvailable: params.get('isAvailable') === 'true' ? true : null,
        minExperience: params.has('minExperience') ? Number(params.get('minExperience')) : null,
        sortBy: params.get('sortBy') || 'score',
        sortOrder: params.get('sortOrder') || 'desc',
        page: Math.max(1, Number(params.get('page') || 1)),
        pageSize: 10
    };

    const $ = (id) => document.getElementById(id);
    const searchInput = $('searchInput');
    const autocomplete = $('autocomplete');
    const placeholderImage = '/doccure-doctor-appointment-booking-bootstrap-template-admin-dashboard/assets/img/doctors/doctor-thumb-01.jpg';
    let specialtyItems = [];
    let cityItems = [];
    let autocompleteItems = [];
    let autocompleteTimer = null;

    function escapeHtml(value) {
        return String(value ?? '')
            .replaceAll('&', '&amp;')
            .replaceAll('<', '&lt;')
            .replaceAll('>', '&gt;')
            .replaceAll('"', '&quot;')
            .replaceAll("'", '&#39;');
    }

    function safeImage(value) {
        if (!value) return placeholderImage;
        try {
            const url = new URL(value, window.location.origin);
            return url.protocol === 'https:' || url.protocol === 'http:' ? url.href : placeholderImage;
        } catch {
            return placeholderImage;
        }
    }

    function getDoctor(item) {
        return item?.doctor || item?.Doctor || item || null;
    }

    function getDoctorId(doctor) {
        const id = Number(doctor?.doctorId ?? doctor?.id ?? doctor?.Id ?? 0);
        return Number.isInteger(id) && id > 0 ? id : 0;
    }

    function buildParams() {
        const query = new URLSearchParams();
        if (state.query) query.set('query', state.query);
        if (state.city) query.set('city', state.city);
        if (state.speciality) query.set('speciality', state.speciality);
        if (state.minRating !== null) query.set('minRating', String(state.minRating));
        if (state.isAvailable !== null) query.set('isAvailable', String(state.isAvailable));
        if (state.minExperience !== null) query.set('minExperience', String(state.minExperience));
        query.set('sortBy', state.sortBy);
        query.set('sortOrder', state.sortOrder);
        query.set('page', String(state.page));
        query.set('pageSize', String(state.pageSize));
        return query;
    }

    function renderStars(ratingValue) {
        const rating = Math.max(0, Math.min(5, Number(ratingValue) || 0));
        const full = Math.floor(rating);
        const half = rating - full >= 0.5;
        let html = '';
        for (let i = 0; i < 5; i++) {
            const cls = i < full ? 'fas fa-star filled' : (i === full && half ? 'fas fa-star-half-alt filled' : 'fas fa-star');
            html += `<i class="${cls}" aria-hidden="true"></i>`;
        }
        return html;
    }

    function renderDoctorCard(item) {
        const doctor = getDoctor(item);
        const id = getDoctorId(doctor);
        if (!doctor || !id) return '';

        const name = escapeHtml(doctor.fullName ?? doctor.FullName ?? 'Doktor');
        const speciality = escapeHtml(doctor.speciality ?? doctor.Speciality ?? 'Uzmanlık belirtilmemiş');
        const branch = escapeHtml(doctor.branchName ?? doctor.BranchName ?? 'Kurum belirtilmemiş');
        const city = escapeHtml(doctor.city ?? doctor.City ?? 'Konum belirtilmemiş');
        const rating = Number(doctor.rating ?? doctor.Rating ?? 0);
        const experience = Math.max(0, Number(doctor.experienceYear ?? doctor.ExperienceYear ?? 0));
        const available = Boolean(doctor.isAvailable ?? doctor.IsAvailable);
        const image = escapeHtml(safeImage(doctor.imageUrl ?? doctor.ImageUrl));
        const profileUrl = `/Doctor/Details/${id}`;
        const searchForm = document.getElementById('doctorSearchForm');
        const isPatient = searchForm?.dataset.isPatient === 'true';
        const isAdmin = searchForm?.dataset.isAdmin === 'true';
        const bookingUrl = (isPatient || isAdmin)
            ? '/Appointment/Create'
            : `/Login/SignIn?returnUrl=${encodeURIComponent('/Appointment/Create')}`;

        return `
            <div class="card doccure-result-card mb-3">
                <div class="card-body">
                    <div class="doctor-widget">
                        <div class="doc-info-left">
                            <div class="doctor-img">
                                <a href="${profileUrl}">
                                    <img src="${image}" class="img-fluid" alt="${name}" loading="lazy" onerror="this.onerror=null;this.src='${placeholderImage}'">
                                </a>
                            </div>
                            <div class="doc-info-cont">
                                <h4 class="doc-name"><a href="${profileUrl}">${name}</a></h4>
                                <p class="doc-speciality">${speciality}</p>
                                <h5 class="doc-department"><img src="/doccure-doctor-appointment-booking-bootstrap-template-admin-dashboard/assets/img/specialities/specialities-05.png" class="img-fluid" alt="">${branch}</h5>
                                <div class="rating" aria-label="Puan ${rating.toFixed(1)} / 5">
                                    ${renderStars(rating)}
                                    <span class="d-inline-block average-rating">${rating.toFixed(1)} / 5</span>
                                </div>
                                <div class="clinic-details">
                                    <p class="doc-location"><i class="fas fa-map-marker-alt"></i> ${city}</p>
                                </div>
                                <div class="clinic-services">
                                    <span>${experience} yıl deneyim</span>
                                    <span>${available ? 'Randevuya uygun' : 'Uygunluk bilgisi yok'}</span>
                                </div>
                            </div>
                        </div>
                        <div class="doc-info-right">
                            <div class="clini-infos">
                                <ul>
                                    <li><i class="fas fa-star"></i> ${rating.toFixed(1)} / 5 puan</li>
                                    <li><i class="fas fa-award"></i> ${experience} yıl deneyim</li>
                                    <li><i class="fas fa-map-marker-alt"></i> ${city}</li>
                                    <li><i class="far fa-calendar-check"></i> ${available ? 'Randevuya uygun' : 'Uygunluk teyidi gerekli'}</li>
                                </ul>
                            </div>
                            <div class="clinic-booking">
                                <a class="view-pro-btn" href="${profileUrl}">Profili Gör</a>
                                <a class="apt-btn" href="${bookingUrl}">Randevu Al</a>
                            </div>
                        </div>
                    </div>
                </div>
            </div>`;
    }

    function renderDoctors(items) {
        const area = $('resultsArea');
        if (!area) return;
        const cards = Array.isArray(items) ? items.map(renderDoctorCard).filter(Boolean) : [];
        if (!cards.length) {
            area.innerHTML = `<div class="card"><div class="card-body doccure-result-empty"><i class="fas fa-user-md"></i><h4>Aramanızla eşleşen doktor bulunamadı</h4><p class="text-muted mb-0">Arama kelimenizi veya filtrelerinizi değiştirmeyi deneyin.</p></div></div>`;
            return;
        }
        area.innerHTML = cards.join('');
    }

    function renderToolbar(pagination, query) {
        const target = $('toolbarCount');
        if (!target) return;
        const total = Number(pagination?.total ?? 0);
        if (total === 0) {
            target.textContent = 'Doktor bulunamadı';
            return;
        }
        const page = Number(pagination?.page ?? state.page);
        const size = Number(pagination?.pageSize ?? state.pageSize);
        const start = ((page - 1) * size) + 1;
        const end = Math.min(page * size, total);
        target.innerHTML = `<strong>${start}-${end}</strong> / <strong>${total}</strong> doktor gösteriliyor${query ? ` · “${escapeHtml(query)}” için sonuçlar` : ''}`;
    }

    function pageButton(page, label, disabled = false, active = false) {
        return `<li class="page-item ${disabled ? 'disabled' : ''} ${active ? 'active' : ''}"><button type="button" class="page-link" data-page="${page}" ${disabled ? 'disabled' : ''}>${label}</button></li>`;
    }

    function renderPagination(pagination) {
        const target = $('pager');
        if (!target) return;
        const current = Number(pagination?.page ?? 1);
        const total = Number(pagination?.totalPages ?? 1);
        if (total <= 1) { target.innerHTML = ''; return; }
        const pages = new Set([1, total, current - 1, current, current + 1].filter(x => x >= 1 && x <= total));
        const ordered = [...pages].sort((a, b) => a - b);
        let previous = 0;
        let html = '<ul class="pagination justify-content-center">';
        html += pageButton(current - 1, '<i class="fas fa-angle-left"></i>', current <= 1);
        for (const page of ordered) {
            if (previous && page - previous > 1) html += '<li class="page-item disabled"><span class="page-link">…</span></li>';
            html += pageButton(page, String(page), false, page === current);
            previous = page;
        }
        html += pageButton(current + 1, '<i class="fas fa-angle-right"></i>', current >= total);
        html += '</ul>';
        target.innerHTML = html;
        target.querySelectorAll('[data-page]').forEach(button => button.addEventListener('click', () => {
            const next = Number(button.dataset.page);
            if (next >= 1 && next <= total && next !== current) { state.page = next; loadDoctors(); }
        }));
    }

    function renderSpecialtyFilter() {
        const target = $('specFilterList');
        if (!target) return;
        if (!specialtyItems.length) {
            target.innerHTML = '<span class="text-muted small">Uzmanlık bilgisi bulunmuyor.</span>';
            if ($('specShowMore')) $('specShowMore').hidden = true;
            return;
        }
        target.innerHTML = specialtyItems.map((item, index) => `
            <div class="custom_check ${index >= 5 ? 'spec-hidden' : ''}" data-specialty-row>
                <input type="radio" name="specialityFilter" id="speciality-${index}" value="${escapeHtml(item.name)}" ${state.speciality === item.name ? 'checked' : ''}>
                <label for="speciality-${index}">${escapeHtml(item.name)} <small class="text-muted">(${item.count})</small></label>
            </div>`).join('');
        target.querySelectorAll('input[name="specialityFilter"]').forEach(radio => radio.addEventListener('change', () => {
            state.speciality = radio.value; state.page = 1; loadDoctors();
        }));
        const more = $('specShowMore');
        if (more) more.hidden = specialtyItems.length <= 5;
    }

    function renderActiveFilters() {
        const target = $('activeChips');
        if (!target) return;
        const chips = [];
        if (state.query) chips.push(['query', `Arama: ${state.query}`]);
        if (state.city) chips.push(['city', `Şehir: ${state.city}`]);
        if (state.speciality) chips.push(['speciality', `Uzmanlık: ${state.speciality}`]);
        if (state.minRating !== null) chips.push(['rating', `${state.minRating}+ puan`]);
        if (state.isAvailable) chips.push(['available', 'Randevuya uygun']);
        if (state.minExperience !== null) chips.push(['experience', `${state.minExperience}+ yıl deneyim`]);
        target.innerHTML = chips.map(([key, label]) => `<span class="doccure-filter-chip">${escapeHtml(label)} <button type="button" data-remove-filter="${key}" aria-label="Filtreyi kaldır">&times;</button></span>`).join('');
        target.querySelectorAll('[data-remove-filter]').forEach(button => button.addEventListener('click', () => {
            const key = button.dataset.removeFilter;
            if (key === 'query') { state.query = ''; if (searchInput) searchInput.value = ''; }
            if (key === 'city') { state.city = ''; if ($('fLocation')) $('fLocation').value = ''; }
            if (key === 'speciality') state.speciality = '';
            if (key === 'rating') state.minRating = null;
            if (key === 'available') state.isAvailable = null;
            if (key === 'experience') state.minExperience = null;
            syncFilterInputs(); state.page = 1; loadDoctors();
        }));
    }

    function syncFilterInputs() {
        if ($('fLocation')) $('fLocation').value = state.city;
        if ($('fAvailable')) $('fAvailable').checked = state.isAvailable === true;
        if ($('fExperience')) $('fExperience').value = state.minExperience === null ? '' : String(state.minExperience);
        document.querySelectorAll('input[name="rating"]').forEach(radio => radio.checked = (radio.value ? Number(radio.value) : null) === state.minRating);
        document.querySelectorAll('input[name="specialityFilter"]').forEach(radio => radio.checked = radio.value === state.speciality);
        if ($('sortSelect')) $('sortSelect').value = state.sortBy;
    }

    async function loadDoctors() {
        const area = $('resultsArea');
        if (area) area.innerHTML = '<div class="card"><div class="card-body text-center py-5"><i class="fas fa-spinner fa-spin fa-2x text-primary"></i><p class="mt-3 mb-0">Doktorlar yükleniyor...</p></div></div>';
        renderActiveFilters();
        try {
            const response = await fetch(`/AdvancedSearch/Search?${buildParams().toString()}`, { headers: { 'Accept': 'application/json' } });
            if (!response.ok) throw new Error(`Doktor araması HTTP ${response.status}`);
            const result = await response.json();
            renderDoctors(result.data ?? result.Data ?? []);
            renderToolbar(result.pagination ?? result.Pagination ?? {}, result.query ?? state.query);
            renderPagination(result.pagination ?? result.Pagination ?? {});
        } catch (error) {
            console.error('Doctor search failed:', error);
            if (area) area.innerHTML = '<div class="card"><div class="card-body doccure-result-empty"><i class="fas fa-exclamation-circle"></i><h4>Doktorlar şu anda yüklenemiyor</h4><p class="text-muted mb-3">Lütfen bağlantınızı kontrol edip tekrar deneyin.</p><button type="button" class="btn btn-primary" id="retryDoctorSearch">Tekrar Dene</button></div></div>';
            $('retryDoctorSearch')?.addEventListener('click', loadDoctors);
            if ($('toolbarCount')) $('toolbarCount').textContent = 'Arama servisine ulaşılamıyor';
            if ($('pager')) $('pager').innerHTML = '';
        }
    }

    async function loadAggregations() {
        try {
            const response = await fetch('/AdvancedSearch/Aggregations', { headers: { 'Accept': 'application/json' } });
            if (!response.ok) throw new Error(`Uzmanlık verileri HTTP ${response.status}`);
            const data = await response.json();
            const mapItems = items => Array.isArray(items)
                ? items.filter(x => x && typeof (x.name ?? x.Name) === 'string')
                    .map(x => ({ name: String(x.name ?? x.Name), count: Number(x.count ?? x.Count ?? 0) }))
                : [];
            specialtyItems = mapItems(data.specialities ?? data.specialties ?? data.Specialities);
            cityItems = mapItems(data.cities ?? data.Cities);
            const citySelect = $('fLocation');
            if (citySelect) {
                citySelect.innerHTML = '<option value="">Tüm şehirler</option>' + cityItems.map(item => `<option value="${escapeHtml(item.name)}">${escapeHtml(item.name)} (${item.count})</option>`).join('');
                citySelect.value = state.city;
            }
            const insights = document.querySelectorAll('#insightStrip .hot');
            if (insights.length >= 2) {
                insights[0].textContent = specialtyItems.length ? `${specialtyItems.length} uzmanlık alanı` : 'Bilgi bulunmuyor';
                insights[1].textContent = cityItems.length ? `${cityItems.length} şehir` : 'Bilgi bulunmuyor';
            }
        } catch (error) {
            console.warn('Aggregations could not be loaded:', error);
            const insights = document.querySelectorAll('#insightStrip .hot');
            insights.forEach(item => item.textContent = 'Şu anda yüklenemiyor');
        }
        renderSpecialtyFilter();
        syncFilterInputs();
    }

    async function loadAutocomplete(term) {
        try {
            const response = await fetch(`/AdvancedSearch/Autocomplete?term=${encodeURIComponent(term)}`, { headers: { 'Accept': 'application/json' } });
            if (!response.ok) return hideAutocomplete();
            const items = await response.json();
            autocompleteItems = Array.isArray(items) ? items : [];
            if (!autocompleteItems.length) {
                autocomplete.innerHTML = '<div class="p-3 text-muted small">Eşleşen doktor bulunamadı.</div>';
            } else {
                autocomplete.innerHTML = autocompleteItems.slice(0, 6).map((item, index) => `
                    <button type="button" data-autocomplete-index="${index}">
                        <img src="${escapeHtml(safeImage(item.imageUrl ?? item.ImageUrl))}" alt="">
                        <span><strong class="d-block">${escapeHtml(item.fullName ?? item.FullName ?? '')}</strong><small class="text-muted">${escapeHtml(item.speciality ?? item.Speciality ?? '')} · ${escapeHtml(item.city ?? item.City ?? '')}</small></span>
                    </button>`).join('');
                autocomplete.querySelectorAll('[data-autocomplete-index]').forEach(button => button.addEventListener('click', () => {
                    const item = autocompleteItems[Number(button.dataset.autocompleteIndex)];
                    if (!item) return;
                    searchInput.value = item.fullName ?? item.FullName ?? '';
                    state.query = searchInput.value; state.page = 1; hideAutocomplete(); loadDoctors();
                }));
            }
            autocomplete.hidden = false;
        } catch {
            hideAutocomplete();
        }
    }

    function hideAutocomplete() {
        if (!autocomplete) return;
        autocomplete.hidden = true;
        autocomplete.innerHTML = '';
        autocompleteItems = [];
    }

    function triggerSearch() {
        state.query = searchInput?.value.trim() || '';
        state.city = $('fLocation')?.value || state.city;
        state.page = 1;
        hideAutocomplete();
        loadDoctors();
    }

    function clearFilters() {
        state.query = ''; state.city = ''; state.speciality = ''; state.minRating = null;
        state.isAvailable = null; state.minExperience = null; state.sortBy = 'score'; state.sortOrder = 'desc'; state.page = 1;
        if (searchInput) searchInput.value = '';
        syncFilterInputs(); loadDoctors();
    }

    $('searchBtn')?.addEventListener('click', triggerSearch);
    searchInput?.addEventListener('keydown', event => { if (event.key === 'Enter') { event.preventDefault(); triggerSearch(); } });
    searchInput?.addEventListener('input', () => {
        clearTimeout(autocompleteTimer);
        const term = searchInput.value.trim();
        if (term.length < 2) return hideAutocomplete();
        autocompleteTimer = setTimeout(() => loadAutocomplete(term), 250);
    });
    $('fLocation')?.addEventListener('change', () => { state.city = $('fLocation').value; state.page = 1; loadDoctors(); });
    $('fAvailable')?.addEventListener('change', () => { state.isAvailable = $('fAvailable').checked ? true : null; state.page = 1; loadDoctors(); });
    $('fExperience')?.addEventListener('change', () => { state.minExperience = $('fExperience').value ? Number($('fExperience').value) : null; state.page = 1; loadDoctors(); });
    $('sortSelect')?.addEventListener('change', () => { state.sortBy = $('sortSelect').value; state.sortOrder = state.sortBy === 'name' ? 'asc' : 'desc'; state.page = 1; loadDoctors(); });
    document.querySelectorAll('input[name="rating"]').forEach(radio => radio.addEventListener('change', () => { state.minRating = radio.value ? Number(radio.value) : null; state.page = 1; loadDoctors(); }));
    $('clearBtn')?.addEventListener('click', clearFilters);
    $('specShowMore')?.addEventListener('click', () => {
        const hidden = document.querySelectorAll('[data-specialty-row].spec-hidden');
        const shouldShow = hidden.length > 0;
        document.querySelectorAll('[data-specialty-row]').forEach((row, index) => { if (index >= 5) row.classList.toggle('spec-hidden', !shouldShow); });
        $('specShowMore').textContent = shouldShow ? 'Daha az göster' : 'Daha fazla göster';
    });
    document.addEventListener('click', event => { if (!event.target.closest('#searchInput, #autocomplete')) hideAutocomplete(); });

    async function init() {
        if (searchInput) searchInput.value = state.query;
        await loadAggregations();
        await loadDoctors();
    }

    init();
})();
