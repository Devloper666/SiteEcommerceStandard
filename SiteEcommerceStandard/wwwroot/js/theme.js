// Interactions du thème. Sans JavaScript, tous les formulaires restent utilisables.
(() => {
  const all = (s, r = document) => [...r.querySelectorAll(s)];
  const calm = matchMedia('(prefers-reduced-motion: reduce)').matches;
  const clamp = (v, m) => Math.max(-m, Math.min(m, v));

  // 2. Maintenir pour supprimer
  all('[data-hold]').forEach(btn => {
    let timer;
    if (!btn.textContent.toLowerCase().includes('maintenir')) {
      const hint = document.createElement('span');
      hint.className = 'hold-hint';
      hint.textContent = ' (maintenir)';
      btn.appendChild(hint);
    }
    const start = () => { if (timer) return; btn.classList.add('holding');
      timer = setTimeout(() => { btn.dataset.confirmed = '1'; btn.form.requestSubmit(btn); }, 900); };
    const stop = () => { clearTimeout(timer); timer = null; btn.classList.remove('holding'); };
    btn.title = 'Maintenez appuyé pour supprimer';
    btn.addEventListener('pointerdown', e => { if (e.button === 0) start(); });
    ['pointerup', 'pointerleave', 'pointercancel', 'blur', 'keyup'].forEach(n => btn.addEventListener(n, stop));
    btn.addEventListener('keydown', e => { if (e.key === 'Enter' || e.key === ' ') { e.preventDefault(); start(); } });
    btn.addEventListener('click', e => {
      if (!btn.dataset.confirmed) {
        e.preventDefault();
        btn.classList.remove('hold-nudge');
        void btn.offsetWidth;
        btn.classList.add('hold-nudge');
      }
    });
  });

  // 3. Onglets glissants (navigation et tri)
  all('.glide').forEach(box => {
    const pill = box.appendChild(Object.assign(document.createElement(box.tagName === 'UL' ? 'li' : 'span'), { className: 'glide-pill' }));
    pill.setAttribute('aria-hidden', 'true');
    const items = all('a.nav-link, label', box);
    const activeSeg = (location.pathname.split('/')[1] || '').toLowerCase();
    const current = () => box.querySelector('input:checked + label') ||
      items.find(a => a.pathname && (a.pathname.split('/')[1] || '').toLowerCase() === activeSeg);
    const move = el => {
      items.forEach(i => i.classList.toggle('under-pill', i === el));
      pill.style.opacity = el ? 1 : 0; if (!el) return;
      const a = el.getBoundingClientRect(), b = box.getBoundingClientRect();
      pill.style.width = a.width + 'px'; pill.style.height = a.height + 'px';
      pill.style.transform = `translate(${a.left - b.left - box.clientLeft}px, ${a.top - b.top - box.clientTop}px)`;
    };
    items.forEach(i => i.addEventListener('pointerenter', () => move(i)));
    box.addEventListener('pointerleave', () => move(current()));
    box.addEventListener('change', () => move(current()));
    addEventListener('resize', () => move(current()));
    // Placement initial sans transition pour éviter le glissement depuis Accueil au chargement
    pill.style.transition = 'none';
    move(current());
    void pill.offsetWidth;
    pill.style.transition = '';
    box.classList.add('ready');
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
    setTimeout(() => { btn.classList.add('done'); btn.innerHTML = '<i class="bi bi-check-lg"></i> C\'est parti'; }, 350);
    setTimeout(() => { e.target.dataset.sending = '1'; e.target.submit(); }, 500);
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
      const r = el.getBoundingClientRect(), max = e.buttons ? 5 : 2;
      el.classList.add('tilting');
      el.style.setProperty('--ry', clamp(((e.clientX - r.left) / r.width - .5) * 2 * max, max) + 'deg');
      el.style.setProperty('--rx', clamp(-((e.clientY - r.top) / r.height - .5) * 2 * max, max) + 'deg');
    });
    ['pointerleave', 'pointerup', 'pointercancel'].forEach(n => el.addEventListener(n, reset));
  });

  // 9. Tirage élastique des autocollants (héros + bordures de la zarbiya)
  const band = v => Math.sign(v) * 90 * (1 - Math.exp(-Math.abs(v) / 120));
  all('.sticker, .edge-sticker').forEach(s => {
    let from;
    s.addEventListener('pointerdown', e => { e.preventDefault(); from = [e.clientX, e.clientY]; s.setPointerCapture(e.pointerId); s.classList.add('pulling'); });
    s.addEventListener('pointermove', e => { if (from) s.style.translate = `${band(e.clientX - from[0])}px ${band(e.clientY - from[1])}px`; });
    ['pointerup', 'pointercancel'].forEach(n => s.addEventListener(n, () => { from = null; s.classList.remove('pulling'); s.style.translate = ''; }));
  });

  // 10. Vibration séquentielle des autocollants (un seul à la fois : 3s immobile, 0.5s de mouvement)
  const edgeStickers = all('.edge-sticker');
  if (edgeStickers.length) {
    // Ordre croisé gauche/droite pour un rythme naturel
    const order = [0, 3, 2, 1].filter(i => i < edgeStickers.length);
    let step = 0;
    const triggerNext = () => {
      const el = edgeStickers[order[step % order.length]];
      step++;
      if (!el.classList.contains('pulling')) {
        el.classList.remove('is-wiggling');
        void el.offsetWidth;
        el.classList.add('is-wiggling');
        setTimeout(() => el.classList.remove('is-wiggling'), 520);
      }
      setTimeout(triggerNext, 3500);
    };
    setTimeout(triggerNext, 3000);
  }

  // 11. Rebond élastique global sur le défilement et les clics interactifs
  const shell = document.querySelector('.bm-zarbiya-shell');
  if (shell) {
    let stretch = 0, snapTimer;
    addEventListener('wheel', e => {
      const atTop = scrollY <= 0 && e.deltaY < 0;
      const atBottom = scrollY + innerHeight >= document.documentElement.scrollHeight - 2 && e.deltaY > 0;
      if (!atTop && !atBottom) return;
      stretch = clamp(stretch - e.deltaY * 0.14, 24);
      shell.style.transition = 'none';
      shell.style.transform = `translateY(${stretch}px) scaleY(${1 + Math.abs(stretch) / 900})`;
      clearTimeout(snapTimer);
      snapTimer = setTimeout(() => {
        stretch = 0;
        shell.style.transition = 'transform .55s cubic-bezier(.34,1.56,.64,1)';
        shell.style.transform = '';
      }, 90);
    }, { passive: true });
  }

  document.addEventListener('pointerdown', e => {
    const target = e.target.closest('.btn, .product-card, .page-link, .badge');
    if (!target) return;
    target.classList.remove('elastic-pop');
  });
  document.addEventListener('pointerup', e => {
    const target = e.target.closest('.btn, .badge');
    if (!target || target.hasAttribute('data-hold')) return;
    void target.offsetWidth;
    target.classList.add('elastic-pop');
  });
})();

// Couleur du rebond : noir en haut, rouge tapis en bas
(() => {
  const root = document.documentElement;
  const update = () => root.classList.toggle('at-bottom', scrollY > 0 && scrollY + innerHeight >= root.scrollHeight - 2);
  addEventListener('scroll', update, { passive: true });
})();

// Retour de saisie sur les mots de passe
(() => {
  const form = document.querySelector('form:has(input[type=password])');
  if (!form) return;
  const fields = [...form.querySelectorAll('input[type=password]')];
  const under = input => input.closest('.input-group') || input;
  const addBox = (input, html) => {
    const box = Object.assign(document.createElement('div'), { className: 'pw-feedback', innerHTML: html });
    box.setAttribute('aria-live', 'polite');
    under(input).after(box);
    return box;
  };

  // Avertissement Verr. Maj sur tous les champs
  fields.forEach(input => {
    const caps = addBox(input, '');
    const check = e => {
      if (!e.getModifierState) return;
      caps.innerHTML = e.getModifierState('CapsLock') ? '<div class="pw-note bad">⇪ Verr. Maj est activé</div>' : '';
    };
    input.addEventListener('keydown', check);
    input.addEventListener('keyup', check);
    input.addEventListener('blur', () => caps.innerHTML = '');
  });

  // Force et règles (mêmes règles qu'ASP.NET Identity)
  const fresh = form.querySelector('#Password:not(#loginPassword), #registerPassword, #NewPassword');
  const confirm = form.querySelector('#registerConfirmPassword, #ConfirmPassword, #ConfirmNewPassword');
  if (!fresh) return;
  const rules = [['6 caractères', v => v.length >= 6], ['Majuscule', v => /[A-Z]/.test(v)], ['Minuscule', v => /[a-z]/.test(v)],
                 ['Chiffre', v => /[0-9]/.test(v)], ['Symbole', v => /[^a-zA-Z0-9]/.test(v)]];
  const box = addBox(fresh, '<div class="pw-meter"><i></i></div><ul class="pw-rules">' + rules.map(r => `<li>${r[0]}</li>`).join('') + '</ul>');
  const bar = box.querySelector('i'), items = box.querySelectorAll('li');
  const match = confirm && addBox(confirm, '<div class="pw-note"></div>').firstChild;

  const update = () => {
    let score = 0;
    rules.forEach(([, test], i) => { const ok = test(fresh.value); items[i].classList.toggle('ok', ok); score += ok; });
    bar.style.width = score * 20 + '%';
    bar.style.backgroundColor = score < 3 ? '#c92a20' : score < 5 ? '#e0a526' : '#3d7a35';
    if (!match) return;
    const same = fresh.value === confirm.value;
    match.textContent = !confirm.value ? '' : same ? '✓ Les mots de passe correspondent' : '✗ Les mots de passe ne correspondent pas';
    match.className = 'pw-note ' + (same ? 'ok' : 'bad');
  };
  fresh.addEventListener('input', update);
  if (confirm) confirm.addEventListener('input', update);
})();

// Offre du jour : ouverture et compte à rebours
(() => {
  const offer = document.querySelector('.offer');
  if (!offer) return;
  const tab = offer.querySelector('.offer-tab'), clock = offer.querySelector('.offer-clock');
  const show = open => { offer.classList.toggle('open', open); tab.setAttribute('aria-expanded', open); };
  tab.addEventListener('click', () => { sessionStorage.removeItem('offerClosed'); show(true); });
  offer.querySelector('.offer-close').addEventListener('click', () => { sessionStorage.setItem('offerClosed', '1'); show(false); });
  show(innerWidth >= 992 && !sessionStorage.getItem('offerClosed'));

  const ends = new Date(offer.dataset.ends).getTime();
  const tick = () => {
    const s = Math.max(0, Math.floor((ends - Date.now()) / 1000));
    clock.textContent = [s / 3600, s / 60 % 60, s % 60].map(n => String(Math.floor(n)).padStart(2, '0')).join(':');
    if (s === 0) { clearInterval(timer); setTimeout(() => location.reload(), 1500); }
  };
  const timer = setInterval(tick, 1000);
  tick();
})();

// Widget Sliem (Choufli Hal) : ouverture / fermeture
(() => {
  const w = document.querySelector('.sliem-widget');
  if (!w) return;
  const tab = w.querySelector('.sliem-tab');
  const show = open => { w.classList.toggle('open', open); tab.setAttribute('aria-expanded', open); };
  tab.addEventListener('click', () => { sessionStorage.removeItem('sliemClosed'); show(true); });
  w.querySelector('.sliem-close').addEventListener('click', () => { sessionStorage.setItem('sliemClosed', '1'); show(false); });
  show(innerWidth >= 992 && !sessionStorage.getItem('sliemClosed'));
})();
