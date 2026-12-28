(() => {
    'use strict';

    const root = document.getElementById('queueDashboard');
    if (!(root instanceof HTMLElement)) return;

    const hubUrl = root.dataset.hubUrl;
    const tokenUrl = root.dataset.tokenUrl;
    const stateBadge = document.getElementById('queueConnectionState');
    const refreshButton = document.getElementById('queueRefreshButton');
    const toastElement = document.getElementById('queueLiveToast');
    const toastText = document.getElementById('queueLiveToastText');
    const seenEventIds = new Set();

    const setConnectionState = (text, state) => {
        if (!(stateBadge instanceof HTMLElement)) return;
        stateBadge.textContent = text;
        stateBadge.className = `badge rounded-pill ${state === 'connected' ? 'text-bg-success' : state === 'connecting' ? 'text-bg-warning' : 'text-bg-secondary'}`;
    };

    const showToast = (message) => {
        if (!(toastElement instanceof HTMLElement) || !(toastText instanceof HTMLElement)) return;
        toastText.textContent = message;
        if (window.bootstrap?.Toast) {
            window.bootstrap.Toast.getOrCreateInstance(toastElement).show();
        }
    };

    const updateCounter = (id, delta) => {
        const element = document.getElementById(id);
        if (!(element instanceof HTMLElement)) return;
        const current = Number.parseInt(element.textContent ?? '0', 10);
        element.textContent = String(Math.max(0, (Number.isFinite(current) ? current : 0) + delta));
    };

    const updateCurrentPatient = (notification) => {
        const queueNumber = notification.queueNumber ?? notification.QueueNumber;
        const patientName = notification.patientName ?? notification.PatientName;
        const branchName = notification.branchName ?? notification.BranchName ?? '';
        const appointmentTime = notification.appointmentTime ?? notification.AppointmentTime ?? '';
        const queueId = notification.patientQueueId ?? notification.PatientQueueId;

        const numberElement = document.getElementById('currentQueueNumber');
        const nameElement = document.getElementById('currentPatientName');
        const branchElement = document.getElementById('currentBranchName');
        const timeElement = document.getElementById('currentAppointmentTime');

        if (numberElement instanceof HTMLElement && queueNumber !== undefined)
            numberElement.textContent = String(queueNumber).padStart(3, '0');
        if (nameElement instanceof HTMLElement && typeof patientName === 'string')
            nameElement.textContent = patientName;
        if (branchElement instanceof HTMLElement)
            branchElement.textContent = branchName;
        if (timeElement instanceof HTMLElement)
            timeElement.textContent = appointmentTime;

        let wasWaiting = false;
        if (queueId !== undefined) {
            const row = document.querySelector(`[data-queue-id="${CSS.escape(String(queueId))}"]`);
            if (row instanceof HTMLTableRowElement) {
                const status = row.querySelector('.queue-status');
                if (status instanceof HTMLElement) {
                    wasWaiting = status.textContent?.trim().toLowerCase() === 'waiting';
                    status.textContent = 'Called';
                    status.className = 'badge text-bg-primary queue-status';
                }
                const action = row.querySelector('td:last-child');
                if (action instanceof HTMLElement) action.textContent = '—';
            }
        }

        // PatientCalled has no EventId in the current backend contract. Derive counter
        // changes from the rendered row state so a repeated SignalR delivery is harmless.
        if (wasWaiting) {
            updateCounter('waitingCount', -1);
            updateCounter('calledCount', 1);
        }
        showToast(`Sıra ${queueNumber ?? ''}: ${patientName ?? 'Hasta'} çağrıldı.`);
    };

    const handleAppointmentEvent = (eventName, payload) => {
        const eventId = payload?.eventId ?? payload?.EventId;
        if (eventId && seenEventIds.has(eventId)) return;
        if (eventId) {
            seenEventIds.add(eventId);
            if (seenEventIds.size > 250) seenEventIds.delete(seenEventIds.values().next().value);
        }

        const appointmentId = payload?.appointmentId ?? payload?.AppointmentId;
        const labels = {
            AppointmentCreated: 'Yeni randevu oluşturuldu',
            AppointmentUpdated: 'Randevu güncellendi',
            AppointmentCancelled: 'Randevu iptal edildi',
            BranchAppointmentCreated: 'Şubeye yeni randevu eklendi',
            BranchAppointmentUpdated: 'Şube randevusu güncellendi',
            BranchAppointmentCancelled: 'Şube randevusu iptal edildi'
        };
        showToast(`${labels[eventName] ?? 'Randevu bildirimi'}${appointmentId ? ` · #${appointmentId}` : ''}`);
    };

    if (refreshButton instanceof HTMLButtonElement) {
        refreshButton.addEventListener('click', () => window.location.reload());
    }

    const patientSelect = document.getElementById('PatientId');
    const patientNameInput = document.getElementById('PatientName');
    if (patientSelect instanceof HTMLSelectElement && patientNameInput instanceof HTMLInputElement) {
        const syncPatientName = () => {
            const selectedOption = patientSelect.selectedOptions[0];
            const selectedName = selectedOption?.dataset.patientName;
            if (selectedName) patientNameInput.value = selectedName;
        };
        patientSelect.addEventListener('change', syncPatientName);
        syncPatientName();
    }

    const branchSelect = document.getElementById('BranchId');
    const branchNameInput = document.getElementById('BranchName');
    if (branchSelect instanceof HTMLSelectElement && branchNameInput instanceof HTMLInputElement) {
        const syncBranchName = () => {
            const selectedOption = branchSelect.selectedOptions[0];
            branchNameInput.value = selectedOption?.dataset.branchName ?? '';
        };
        branchSelect.addEventListener('change', syncBranchName);
        syncBranchName();
    }

    if (!hubUrl || !tokenUrl || !window.signalR) {
        setConnectionState('SignalR yüklenemedi', 'disconnected');
        return;
    }

    const getAccessToken = async () => {
        const response = await fetch(tokenUrl, {
            method: 'GET',
            credentials: 'same-origin',
            cache: 'no-store',
            headers: { Accept: 'application/json' }
        });

        if (!response.ok) {
            throw new Error(`SignalR token alınamadı (HTTP ${response.status}).`);
        }

        const result = await response.json();
        if (typeof result.accessToken !== 'string' || result.accessToken.length === 0) {
            throw new Error('SignalR token yanıtı geçersiz.');
        }
        return result.accessToken;
    };

    const connection = new signalR.HubConnectionBuilder()
        .withUrl(hubUrl, { accessTokenFactory: getAccessToken })
        .withAutomaticReconnect([0, 2000, 10000, 30000])
        .configureLogging(signalR.LogLevel.Warning)
        .build();

    connection.on('PatientCalled', updateCurrentPatient);
    ['AppointmentCreated', 'AppointmentUpdated', 'AppointmentCancelled',
        'BranchAppointmentCreated', 'BranchAppointmentUpdated', 'BranchAppointmentCancelled']
        .forEach(eventName => connection.on(eventName, payload => handleAppointmentEvent(eventName, payload)));

    connection.onreconnecting(() => setConnectionState('Yeniden bağlanıyor', 'connecting'));
    connection.onreconnected(() => setConnectionState('Canlı bağlantı aktif', 'connected'));
    connection.onclose(() => setConnectionState('Bağlantı kesildi', 'disconnected'));

    let retryDelay = 2000;
    const startConnection = async () => {
        if (connection.state !== signalR.HubConnectionState.Disconnected) return;
        setConnectionState('Bağlanıyor', 'connecting');
        try {
            await connection.start();
            retryDelay = 2000;
            setConnectionState('Canlı bağlantı aktif', 'connected');
        } catch (error) {
            console.warn('Queue SignalR bağlantısı kurulamadı.', error);
            setConnectionState('Canlı bağlantı yok', 'disconnected');
            window.setTimeout(startConnection, retryDelay);
            retryDelay = Math.min(retryDelay * 2, 30000);
        }
    };

    void startConnection();
})();
