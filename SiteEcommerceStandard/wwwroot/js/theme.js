// Interactions du thème. Sans JavaScript, tous les formulaires restent utilisables.
(() => {
  const all = (s, r = document) => [...r.querySelectorAll(s)];
  const calm = matchMedia('(prefers-reduced-motion: reduce)').matches;
  const clamp = (v, m) => Math.max(-m, Math.min(m, v));

  // 2. Maintenir pour supprimer
  all('[data-hold]').forEach(btn => {
    let timer;
    const start = () => { if (timer) return; btn.classList.add('holding');
      timer = setTimeout(() => { btn.dataset.confirmed = '1'; btn.form.requestSubmit(btn); }, 900); };
    const stop = () => { clearTimeout(timer); timer = null; btn.classList.remove('holding'); };
    btn.title = 'Maintenez appuyé pour supprimer';
    btn.addEventListener('pointerdown', e => { if (e.button === 0) start(); });
    ['pointerup', 'pointerleave', 'pointercancel', 'blur', 'keyup'].forEach(n => btn.addEventListener(n, stop));
    btn.addEventListener('keydown', e => { if (e.key === 'Enter' || e.key === ' ') { e.preventDefault(); start(); } });
    btn.addEventListener('click', e => { if (!btn.dataset.confirmed) e.preventDefault(); });
  });

  // 3. Onglets glissants (navigation et tri)
  all('.glide').forEach(box => {
    const pill = box.appendChild(Object.assign(document.createElement(box.tagName === 'UL' ? 'li' : 'span'), { className: 'glide-pill' }));
    pill.setAttribute('aria-hidden', 'true');
    const items = all('a.nav-link, label', box);
    const current = () => box.querySelector('input:checked + label') ||
      items.find(a => a.pathname && a.pathname.split('/')[1] === location.pathname.split('/')[1]);
    const move = el => {
      pill.style.opacity = el ? 1 : 0; if (!el) return;
      const a = el.getBoundingClientRect(), b = box.getBoundingClientRect();
      pill.style.width = a.width + 'px'; pill.style.height = a.height + 'px';
      pill.style.transform = `translate(${a.left - b.left - box.clientLeft}px, ${a.top - b.top - box.clientTop}px)`;
    };
    items.forEach(i => i.addEventListener('pointerenter', () => move(i)));
    box.addEventListener('pointerleave', () => move(current()));
    box.addEventListener('change', () => move(current()));
    addEventListener('resize', () => move(current()));
    move(current()); box.classList.add('ready');
  });

  // 4. Menu depuis le bouton : fermeture animée
  all('details.pop').forEach(d => {
    const close = () => { if (!d.open) return; d.classList.add('closing');
      setTimeout(() => { d.open = false; d.classList.remove('closing'); }, calm ? 0 : 180); };
    d.querySelector('summary').addEventListener('click', e => { if (d.open) { e.preventDefault(); close(); } });
    document.addEventListener('click', e => { if (!d.contains(e.target)) close(); });
    document.addEventListener('keydown', e => { if (e.key === 'Escape') close(); });
  });

  // 5. Squelette puis contenu
  all('.product-card').forEach(card => {
    const img = card.querySelector('img'); if (!img) return;
    card.classList.add('skeleton');
    const loaded = img.complete ? Promise.resolve() : new Promise(r => { img.onload = img.onerror = r; });
    Promise.all([loaded, new Promise(r => setTimeout(r, 450))]).then(() => card.classList.remove('skeleton'));
  });

  // 6. Bouton vers progression
  document.addEventListener('submit', e => {
    const btn = e.target.querySelector('[data-progress]');
    if (!btn || e.defaultPrevented || e.target.dataset.sending) return;
    if (window.jQuery && jQuery.fn.valid && jQuery(e.target).data('validator') && !jQuery(e.target).valid()) return;
    e.preventDefault();
    if (btn.classList.contains('busy')) return;
    btn.classList.add('busy'); btn.setAttribute('aria-busy', 'true');
    setTimeout(() => { btn.classList.add('done'); btn.innerHTML = '<i class="bi bi-check-lg"></i> C\'est parti'; }, 800);
    setTimeout(() => { e.target.dataset.sending = '1'; e.target.submit(); }, 1100);
  });
  addEventListener('pageshow', e => { if (e.persisted && document.querySelector('.busy')) location.reload(); });

  // 7. Recherche qui se déroule
  all('form.unroll').forEach(f => {
    const input = f.querySelector('input');
    f.querySelector('button').addEventListener('click', e => {
      if (!f.classList.contains('open') || !input.value.trim()) {
        e.preventDefault(); if (f.classList.toggle('open')) input.focus();
      }
    });
    input.addEventListener('keydown', e => { if (e.key === 'Escape') f.classList.remove('open'); });
    input.addEventListener('blur', () => setTimeout(() => { if (!input.value && !f.contains(document.activeElement)) f.classList.remove('open'); }, 150));
  });

  if (calm) return;

  // 8. Inclinaison au survol et au glisser
  all('.tilt').forEach(el => {
    const reset = () => { el.classList.remove('tilting'); el.style.removeProperty('--rx'); el.style.removeProperty('--ry'); };
    el.addEventListener('pointermove', e => {
      const r = el.getBoundingClientRect(), max = e.buttons ? 16 : 6;
      el.classList.add('tilting');
      el.style.setProperty('--ry', clamp(((e.clientX - r.left) / r.width - .5) * 2 * max, max) + 'deg');
      el.style.setProperty('--rx', clamp(-((e.clientY - r.top) / r.height - .5) * 2 * max, max) + 'deg');
    });
    ['pointerleave', 'pointerup', 'pointercancel'].forEach(n => el.addEventListener(n, reset));
  });

  // 9. Tirage élastique des autocollants
  const band = v => Math.sign(v) * 90 * (1 - Math.exp(-Math.abs(v) / 120));
  all('.sticker').forEach(s => {
    let from;
    s.addEventListener('pointerdown', e => { e.preventDefault(); from = [e.clientX, e.clientY]; s.setPointerCapture(e.pointerId); s.classList.add('pulling'); });
    s.addEventListener('pointermove', e => { if (from) s.style.translate = `${band(e.clientX - from[0])}px ${band(e.clientY - from[1])}px`; });
    ['pointerup', 'pointercancel'].forEach(n => s.addEventListener(n, () => { from = null; s.classList.remove('pulling'); s.style.translate = ''; }));
  });
})();
