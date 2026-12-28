// Inject session info timestamp into system bar
(function () {
    const now = new Date();
    const fmt = now.toLocaleString('tr-TR', {
        day: '2-digit', month: '2-digit', year: 'numeric',
        hour: '2-digit', minute: '2-digit'
    });
    const bar = document.querySelector('.system-bar');
    if (bar) {
        const ts = document.createElement('div');
        ts.className = 'sys-item';
        ts.innerHTML = `<svg width="11" height="11" viewBox="0 0 24 24" fill="none" stroke="#94a3b2" stroke-width="2.2"><circle cx="12" cy="12" r="10"/><polyline points="12 6 12 12 16 14"/></svg> ${fmt}`;
        bar.appendChild(ts);
    }
})();

// Subtle parallax on orbs with mouse
document.addEventListener('mousemove', function (e) {
    const cx = window.innerWidth / 2;
    const cy = window.innerHeight / 2;
    const dx = (e.clientX - cx) / cx;
    const dy = (e.clientY - cy) / cy;
    const orb1 = document.querySelector('.orb-1');
    if (orb1) orb1.style.transform =
        `translate(${dx * 18}px, ${dy * 14}px)`;
    const orb2 = document.querySelector('.orb-2');
    if (orb2) orb2.style.transform =
        `translate(${-dx * 14}px, ${-dy * 10}px)`;
});

// Button ripple
document.querySelectorAll('.btn-primary-custom, .btn-secondary-custom').forEach(btn => {
    btn.addEventListener('click', function (e) {
        e.preventDefault();
        const ripple = document.createElement('span');
        const rect = btn.getBoundingClientRect();
        const size = Math.max(rect.width, rect.height);
        ripple.style.cssText = `
              position:absolute; border-radius:50%;
              width:${size}px; height:${size}px;
              left:${e.clientX - rect.left - size / 2}px;
              top:${e.clientY - rect.top - size / 2}px;
              background:rgba(255,255,255,0.28);
              transform:scale(0); animation:ripple 0.5s linear;
              pointer-events:none;
            `;
        btn.style.position = 'relative';
        btn.style.overflow = 'hidden';
        btn.appendChild(ripple);
        setTimeout(() => ripple.remove(), 520);
    });
});

const style = document.createElement('style');
style.textContent = `@keyframes ripple { to { transform: scale(2.5); opacity: 0; } }`;
document.head.appendChild(style);
