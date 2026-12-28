(() => {
    'use strict';

    const root = document.getElementById('doccureRealtimeRoot');
    if (!(root instanceof HTMLElement)) return;

    const hubUrl = root.dataset.hubUrl;
    const tokenUrl = root.dataset.tokenUrl;
    const toastElement = document.getElementById('doccureRealtimeToast');
    const toastText = document.getElementById('doccureRealtimeToastText');
    const seenEventIds = new Set();
    let lastCalledQueueId = null;

    const notify = (message) => {
        if (!(toastElement instanceof HTMLElement) || !(toastText instanceof HTMLElement)) return;
        toastText.textContent = message;
        if (window.bootstrap?.Toast) {
            window.bootstrap.Toast.getOrCreateInstance(toastElement).show();
        }
    };

    if (!hubUrl || !tokenUrl || !window.signalR) {
        console.warn('Doccure gerçek zamanlı bildirimleri başlatılamadı: SignalR veya bağlantı ayarı eksik.');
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

    connection.on('PatientCalled', notification => {
        const queueId = notification?.patientQueueId ?? notification?.PatientQueueId;
        if (queueId !== undefined && String(queueId) === lastCalledQueueId) return;
        if (queueId !== undefined) lastCalledQueueId = String(queueId);

        const queueNumber = notification?.queueNumber ?? notification?.QueueNumber;
        const patientName = notification?.patientName ?? notification?.PatientName ?? 'Hasta';
        notify(`Sıra çağrısı: ${patientName}${queueNumber !== undefined ? ` · ${String(queueNumber).padStart(3, '0')}` : ''}`);
    });

    const appointmentLabels = {
        AppointmentCreated: 'Randevunuz oluşturuldu.',
        AppointmentUpdated: 'Randevunuz güncellendi.',
        AppointmentCancelled: 'Randevunuz iptal edildi.',
        BranchAppointmentCreated: 'Şubeye yeni bir randevu eklendi.',
        BranchAppointmentUpdated: 'Şube randevusu güncellendi.',
        BranchAppointmentCancelled: 'Şube randevusu iptal edildi.'
    };

    Object.entries(appointmentLabels).forEach(([eventName, label]) => {
        connection.on(eventName, payload => {
            const eventId = payload?.eventId ?? payload?.EventId;
            if (eventId && seenEventIds.has(eventId)) return;
            if (eventId) {
                seenEventIds.add(eventId);
                if (seenEventIds.size > 250) {
                    seenEventIds.delete(seenEventIds.values().next().value);
                }
            }

            const appointmentId = payload?.appointmentId ?? payload?.AppointmentId;
            notify(`${label}${appointmentId ? ` (#${appointmentId})` : ''}`);
        });
    });

    connection.onreconnecting(() => console.info('Doccure bildirim bağlantısı yeniden kuruluyor.'));
    connection.onreconnected(() => console.info('Doccure bildirim bağlantısı yeniden kuruldu.'));
    connection.onclose(() => console.warn('Doccure bildirim bağlantısı kapandı.'));

    let retryDelay = 2000;
    const startConnection = async () => {
        if (connection.state !== signalR.HubConnectionState.Disconnected) return;
        try {
            await connection.start();
            retryDelay = 2000;
        } catch (error) {
            console.warn('Doccure SignalR bağlantısı kurulamadı.', error);
            window.setTimeout(startConnection, retryDelay);
            retryDelay = Math.min(retryDelay * 2, 30000);
        }
    };

    void startConnection();
})();
