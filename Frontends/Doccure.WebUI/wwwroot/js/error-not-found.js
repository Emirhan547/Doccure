/* ── Show current URL path ── */
(function () {
    const el = document.getElementById('url-path');
    if (el) el.textContent = window.location.pathname || '/hastane/bilinmeyen-sayfa';
})();

/* ── Live clock ── */
function tick() {
    const now = new Date();
    const fmt = now.toLocaleString('tr-TR', {
        day: '2-digit', month: '2-digit', year: 'numeric',
        hour: '2-digit', minute: '2-digit', second: '2-digit'
    });
    const bt = document.getElementById('bar-time');
    if (bt) bt.textContent = fmt;
    const dt = document.getElementById('diag-time');
    if (dt) dt.textContent = now.toLocaleTimeString('tr-TR', { hour: '2-digit', minute: '2-digit' });
}
tick(); setInterval(tick, 1000);

/* ── Floating medical emoji items ── */
(function () {
    const icons = ['🩺', '💊', '🩹', '🧬', '💉', '🏥', '🩻', '❤️‍🩹', '🫀', '🧪'];
    const container = document.getElementById('floatItems');
    for (let i = 0; i < 14; i++) {
        const el = document.createElement('div');
        el.className = 'fi';
        el.textContent = icons[Math.floor(Math.random() * icons.length)];
        const size = 14 + Math.random() * 14;
        const dur = 12 + Math.random() * 14;
        const del = Math.random() * 12;
        Object.assign(el.style, {
            left: (Math.random() * 100) + 'vw',
            bottom: '-60px',
            fontSize: size + 'px',
            animationDuration: dur + 's',
            animationDelay: del + 's',
            opacity: '0'
        });
        if (container) container.appendChild(el);
    }
})();

/* ── Mouse parallax on orbs ── */
document.addEventListener('mousemove', function (e) {
    const cx = window.innerWidth / 2, cy = window.innerHeight / 2;
    const dx = (e.clientX - cx) / cx, dy = (e.clientY - cy) / cy;
    const orb1 = document.querySelector('.orb-1');
    if (orb1) orb1.style.transform = `translate(${dx * 20}px,${dy * 14}px)`;
    const orb2 = document.querySelector('.orb-2');
    if (orb2) orb2.style.transform = `translate(${-dx * 16}px,${-dy * 11}px)`;
    const orb3 = document.querySelector('.orb-3');
    if (orb3) orb3.style.transform = `translate(${dx * 10}px,${-dy * 8}px)`;
});

/* ── Button ripple ── */
document.querySelectorAll('.btn-main,.btn-alt').forEach(btn => {
    btn.addEventListener('click', function (e) {
        const r = document.createElement('span');
        const rect = btn.getBoundingClientRect();
        const size = Math.max(rect.width, rect.height);
        Object.assign(r.style, {
            position: 'absolute', borderRadius: '50%',
            width: size + 'px', height: size + 'px',
            left: (e.clientX - rect.left - size / 2) + 'px',
            top: (e.clientY - rect.top - size / 2) + 'px',
            background: 'rgba(255,255,255,0.28)',
            transform: 'scale(0)', animation: 'rpl .55s linear',
            pointerEvents: 'none'
        });
        btn.style.position = 'relative';
        btn.style.overflow = 'hidden';
        btn.appendChild(r);
        setTimeout(() => r.remove(), 570);
    });
});

const s = document.createElement('style');
s.textContent = '@keyframes rpl { to { transform:scale(2.8); opacity:0; } }';
document.head.appendChild(s);
