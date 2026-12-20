'use strict';

(() => {
  const $ = (id) => document.getElementById(id);
  const el = {
    form: $('lookup'), url: $('url'), paste: $('paste'), lookupBtn: $('lookup-btn'), lookupError: $('lookup-error'), lookupDesktop: $('lookup-desktop'),
    video: $('video'), thumb: $('thumb'), title: $('title'), meta: $('meta'),
    options: $('options'), qualityWrap: $('quality-wrap'), quality: $('quality'), start: $('start'),
    progress: $('progress'), statusText: $('status-text'), percent: $('percent'), bar: document.querySelector('.bar'), barFill: $('bar-fill'), cancel: $('cancel'),
    ready: $('ready'), save: $('save'), readyNote: $('ready-note'), iosTip: $('ios-tip'),
    jobError: $('job-error'), jobDesktop: $('job-desktop'), again: $('again'), limits: $('limits'), sites: $('sites'),
    readyTick: $('ready-tick'), stillWorking: $('still-working'), celebrate: $('celebrate'), celebrateArt: $('celebrate-art'),
  };

  let current = null;   // video info
  let jobId = null;
  let pollTimer = null;
  let limits = { maxDurationMinutes: 60, maxFileSizeMb: 500, fileLifetimeMinutes: 30 };

  const isIOS = /iPad|iPhone|iPod/.test(navigator.userAgent) || (navigator.platform === 'MacIntel' && navigator.maxTouchPoints > 1);

  async function api(method, path, body) {
    const res = await fetch(path, {
      method,
      headers: body ? { 'Content-Type': 'application/json' } : undefined,
      body: body ? JSON.stringify(body) : undefined,
    });
    let data = null;
    try { data = await res.json(); } catch { /* empty body */ }
    if (!res.ok) throw new Error((data && data.error) || 'Something went wrong. Please try again.');
    return data;
  }

  function show(node, visible) { node.hidden = !visible; }
  function setError(node, message) {
    node.textContent = message || '';
    show(node, !!message);
    // Errors that recommend the desktop app (sensitive or age-restricted posts, blocked sites…) get a button.
    const cta = node === el.lookupError ? el.lookupDesktop : node === el.jobError ? el.jobDesktop : null;
    if (cta) show(cta, !!message && /desktop app/i.test(message));
  }

  function formatDuration(s) {
    if (!s && s !== 0) return '';
    const h = Math.floor(s / 3600), m = Math.floor((s % 3600) / 60), sec = s % 60;
    const mm = h ? String(m).padStart(2, '0') : String(m);
    return (h ? h + ':' : '') + mm + ':' + String(sec).padStart(2, '0');
  }

  function formatSize(bytes) {
    if (!bytes) return '';
    return bytes > 1024 * 1024 * 1024 ? (bytes / 1024 ** 3).toFixed(2) + ' GB' : (bytes / 1024 ** 2).toFixed(1) + ' MB';
  }

  function selectedFormat() { return document.querySelector('input[name="format"]:checked').value; }

  function resetJobUi() {
    stopPolling();
    jobId = null;
    show(el.options, true);
    show(el.progress, false);
    show(el.ready, false);
    show(el.again, false);
    show(el.stillWorking, false);
    lastChange = { key: '', at: 0 };
    el.readyTick.innerHTML = '';
    setError(el.jobError, '');
    el.start.disabled = false;
  }

  function stopPolling() { if (pollTimer) { clearTimeout(pollTimer); pollTimer = null; } }

  // ---- Look up ----
  el.form.addEventListener('submit', async (e) => {
    e.preventDefault();
    setError(el.lookupError, '');
    const url = el.url.value.trim();
    if (!url) { setError(el.lookupError, 'Paste a video link first.'); el.url.focus(); return; }

    el.lookupBtn.disabled = true;
    el.lookupBtn.textContent = 'Looking it up…';
    try {
      const info = await api('POST', '/api/info', { url });
      current = info;
      renderVideo(info);
    } catch (err) {
      show(el.video, false);
      setError(el.lookupError, err.message);
    } finally {
      el.lookupBtn.disabled = false;
      el.lookupBtn.textContent = 'Get video';
    }
  });

  function renderVideo(info) {
    resetJobUi();
    if (info.thumbnailUrl) { el.thumb.src = info.thumbnailUrl; show(el.thumb, true); }
    else { el.thumb.removeAttribute('src'); show(el.thumb, false); }
    el.title.textContent = info.title;
    el.meta.textContent = [info.platform, info.author, formatDuration(info.durationSeconds)].filter(Boolean).join(' · ');

    // Audio-only sources (e.g. SoundCloud) only offer MP3.
    const mp4 = document.querySelector('input[name="format"][value="mp4"]');
    const mp3 = document.querySelector('input[name="format"][value="mp3"]');
    mp4.disabled = !info.hasVideo;
    mp4.parentElement.hidden = !info.hasVideo;
    if (!info.hasVideo) mp3.checked = true;
    show(el.qualityWrap, selectedFormat() === 'mp4');

    el.quality.innerHTML = '';
    info.qualities.forEach((q, i) => {
      const o = document.createElement('option');
      o.value = q;
      o.textContent = q + 'p' + (q >= 720 ? ' HD' : '') + (i === 0 ? ' (best)' : '');
      el.quality.appendChild(o);
    });
    // 720p is plenty on a phone and much smaller: default to it when offered.
    if (info.qualities.includes(720)) el.quality.value = '720';

    show(el.video, true);
    if (info.tooLong) {
      show(el.options, false);
      setError(el.jobError, `This video is longer than ${limits.maxDurationMinutes} minutes, the web version's limit. Use the desktop app for long videos.`);
    }
    el.video.scrollIntoView({ behavior: 'smooth', block: 'start' });
  }

  document.querySelectorAll('input[name="format"]').forEach((r) =>
    r.addEventListener('change', () => show(el.qualityWrap, selectedFormat() === 'mp4')));

  // ---- Celebration animations (design/animations) ----
  const FIRST_DOWNLOAD_KEY = 'eyd-first-download-celebrated';
  const svgCache = {};
  function loadSvg(name) {
    if (!svgCache[name]) svgCache[name] = fetch('anim/' + name + '.svg').then((r) => (r.ok ? r.text() : '')).catch(() => '');
    return svgCache[name];
  }
  let celebrateTimer = null;
  function closeCelebration() {
    if (el.celebrate.hidden || el.celebrate.classList.contains('closing')) return;
    clearTimeout(celebrateTimer);
    el.celebrate.classList.add('closing');
    setTimeout(() => { el.celebrate.hidden = true; el.celebrate.classList.remove('closing'); el.celebrateArt.innerHTML = ''; }, 260);
  }
  async function celebrateFirstDownload() {
    let seen = false;
    try { seen = localStorage.getItem(FIRST_DOWNLOAD_KEY) === '1'; localStorage.setItem(FIRST_DOWNLOAD_KEY, '1'); } catch { seen = true; /* private mode: skip */ }
    if (seen) return;
    const svg = await loadSvg('first-download');
    if (!svg) return;
    el.celebrateArt.innerHTML = svg; // a fresh copy restarts the animation
    el.celebrate.hidden = false;
    celebrateTimer = setTimeout(closeCelebration, 3600);
  }
  el.celebrate.addEventListener('click', closeCelebration);
  document.addEventListener('keydown', (e) => { if (e.key === 'Escape' || e.key === 'Enter' || e.key === ' ') closeCelebration(); });
  async function playReadyTick() {
    const svg = await loadSvg('download-complete');
    el.readyTick.innerHTML = svg;
  }

  // ---- Download ----
  el.start.addEventListener('click', async () => {
    if (!current) return;
    setError(el.jobError, '');
    el.start.disabled = true;
    loadSvg('first-download'); loadSvg('download-complete'); // preload so they start on time
    try {
      const job = await api('POST', '/api/jobs', {
        url: current.url,
        format: selectedFormat(),
        quality: selectedFormat() === 'mp4' ? Number(el.quality.value) : null,
      });
      jobId = job.id;
      celebrateFirstDownload();
      show(el.options, false);
      show(el.progress, true);
      renderJob(job);
      schedulePoll();
    } catch (err) {
      el.start.disabled = false;
      setError(el.jobError, err.message);
    }
  });

  function schedulePoll() {
    stopPolling();
    pollTimer = setTimeout(poll, 1200);
  }

  async function poll() {
    if (!jobId) return;
    try {
      const job = await api('GET', '/api/jobs/' + jobId);
      renderJob(job);
      if (job.status === 'queued' || job.status === 'downloading' || job.status === 'processing') schedulePoll();
    } catch (err) {
      // A dropped connection on mobile shouldn't end the download: keep trying.
      if (/expired/i.test(err.message)) { finishWithError(err.message); return; }
      pollTimer = setTimeout(poll, 3000);
    }
  }

  // No visible change for a while: reassure that it isn't frozen
  const STILL_WORKING_MS = 12000;
  let lastChange = { key: '', at: 0 };
  function noteActivity(job, pct) {
    const key = job.status + ':' + Math.floor(pct) + ':' + (job.queuePosition || 0);
    const now = Date.now();
    if (key !== lastChange.key) lastChange = { key, at: now };
    const active = job.status === 'queued' || job.status === 'downloading' || job.status === 'processing';
    show(el.stillWorking, active && now - lastChange.at >= STILL_WORKING_MS);
  }

  function renderJob(job) {
    const pct = Math.max(0, Math.min(100, job.progress || 0));
    // Until real progress arrives, a moving bar shows it's working (a still, empty bar looks frozen)
    el.bar.classList.toggle('indeterminate', job.status === 'queued' || job.status === 'processing' || (job.status === 'downloading' && pct < 1));
    noteActivity(job, pct);
    el.barFill.style.width = pct + '%';
    el.bar.setAttribute('aria-valuenow', String(Math.round(pct)));

    switch (job.status) {
      case 'queued':
        el.statusText.textContent = job.queuePosition > 1 ? `Waiting in line (#${job.queuePosition})…` : 'Starting…';
        el.percent.textContent = '';
        break;
      case 'downloading':
        el.statusText.textContent = 'Downloading to our server…';
        el.percent.textContent = pct >= 1 ? Math.round(pct) + '%' : '';
        break;
      case 'processing':
        el.statusText.textContent = selectedFormat() === 'mp3' ? 'Converting to MP3…' : 'Finishing up…';
        el.percent.textContent = '';
        break;
      case 'ready':
        show(el.progress, false);
        show(el.ready, true);
        show(el.again, true);
        show(el.iosTip, isIOS);
        playReadyTick();
        el.save.href = job.downloadUrl;
        el.save.setAttribute('download', job.fileName || '');
        if (window.eydShowBanner) window.eydShowBanner();
        el.readyNote.textContent = `${job.fileName} · ${formatSize(job.fileSize)} · available for ${limits.fileLifetimeMinutes} minutes`;
        break;
      case 'failed':
        finishWithError(job.error);
        break;
    }
  }

  function finishWithError(message) {
    stopPolling();
    show(el.progress, false);
    setError(el.jobError, message || 'The download failed. Please try again.');
    show(el.again, true);
  }

  el.cancel.addEventListener('click', async () => {
    const id = jobId;
    resetJobUi();
    if (id) { try { await api('DELETE', '/api/jobs/' + id); } catch { /* ignore */ } }
  });

  el.again.addEventListener('click', () => {
    resetJobUi();
    current = null;
    show(el.video, false);
    el.url.value = '';
    el.url.focus();
    window.scrollTo({ top: 0, behavior: 'smooth' });
  });

  // ---- Menu ----
  const menu = $('menu'), menuBtn = $('menu-btn'), backdrop = $('menu-backdrop');
  function setMenu(open) {
    show(menu, open);
    show(backdrop, open);
    menuBtn.setAttribute('aria-expanded', String(open));
    document.body.classList.toggle('menu-open', open);
    if (open) $('menu-close').focus(); else menuBtn.focus({ preventScroll: true });
  }
  menuBtn.addEventListener('click', () => setMenu(true));
  $('menu-close').addEventListener('click', () => setMenu(false));
  backdrop.addEventListener('click', () => setMenu(false));
  document.addEventListener('keydown', (e) => { if (e.key === 'Escape' && !menu.hidden) setMenu(false); });
  menu.querySelectorAll('a[data-close]').forEach((a) => a.addEventListener('click', () => {
    setMenu(false);
    const target = document.querySelector(a.getAttribute('href'));
    if (target && a.hasAttribute('data-open') && target.tagName === 'DETAILS') target.open = true;
  }));

  // Opening the page at #howto-… expands that tutorial.
  function openHashTarget() {
    const t = location.hash && document.querySelector(location.hash);
    if (t && t.tagName === 'DETAILS') t.open = true;
  }
  window.addEventListener('hashchange', openHashTarget);
  openHashTarget();

  // ---- Subscribe banner: after a finished download or 20 s, never more than once per 30 days ----
  const banner = $('subscribe-banner');
  const BANNER_KEY = 'eyd-subscribe';
  function bannerAllowed() {
    try {
      const v = localStorage.getItem(BANNER_KEY);
      if (v === 'subscribed') return false;
      return !v || Date.now() > Number(v);
    } catch { return true; }
  }
  function remember(value) { try { localStorage.setItem(BANNER_KEY, value); } catch { /* private mode */ } }
  function showBanner() {
    if (!banner.hidden || !bannerAllowed() || !menu.hidden) return;
    show(banner, true);
    document.body.classList.add('has-banner');
  }
  function hideBanner(value) {
    remember(value);
    show(banner, false);
    document.body.classList.remove('has-banner');
  }
  $('sb-yes').addEventListener('click', () => hideBanner('subscribed'));
  $('sb-no').addEventListener('click', () => hideBanner(String(Date.now() + 30 * 24 * 3600 * 1000)));
  document.querySelectorAll('a[href*="1FAIpQLSdkOHoyhYYekLvWVZDa5oYiTyP32EwcaqBqki8dIvO77KEKew"]').forEach((a) =>
    a.addEventListener('click', () => { if (a.id !== 'sb-yes') hideBanner('subscribed'); }));
  setTimeout(showBanner, 20000);
  window.eydShowBanner = () => setTimeout(showBanner, 1500);

  // ---- Paste helper (only where the browser allows reading the clipboard) ----
  if (navigator.clipboard && navigator.clipboard.readText) {
    show(el.paste, true);
    el.paste.addEventListener('click', async () => {
      try {
        el.url.value = (await navigator.clipboard.readText()).trim();
        if (el.url.value) el.form.requestSubmit();
      } catch { el.url.focus(); }
    });
  }

  // Shared to the page as ?url=… (e.g. from a bookmark or the share sheet)
  const shared = new URLSearchParams(location.search).get('url') || new URLSearchParams(location.search).get('text');
  if (shared) { el.url.value = shared; el.form.requestSubmit(); }

  document.querySelectorAll('a.open-howto').forEach((a) => a.addEventListener('click', () => {
    const target = document.querySelector(a.getAttribute('href'));
    if (target && target.tagName === 'DETAILS') target.open = true;
  }));

  // "Learn more" pop-up: easy guide (Help Center) or technical guide (GitHub)
  const guideDialog = $('guide-dialog');
  if (guideDialog && typeof guideDialog.showModal === 'function') {
    let opener = null;
    document.querySelectorAll('[data-guide-open]').forEach((b) => b.addEventListener('click', () => {
      opener = b; guideDialog.showModal();
    }));
    guideDialog.querySelector('.guide-dialog-close').addEventListener('click', () => guideDialog.close());
    guideDialog.addEventListener('click', (e) => { if (e.target === guideDialog) guideDialog.close(); });
    guideDialog.querySelectorAll('.guide-option').forEach((a) => a.addEventListener('click', () => setTimeout(() => guideDialog.close(), 0)));
    guideDialog.addEventListener('close', () => { if (opener) opener.focus(); });
  } else if (guideDialog) {
    // Very old browsers: open the Help Center guide directly
    document.querySelectorAll('[data-guide-open]').forEach((b) => b.addEventListener('click', () => {
      window.open(guideDialog.querySelector('.guide-option').href, '_blank', 'noopener');
    }));
  }

  api('GET', '/api/config').then((c) => {
    limits = c;
    if (c.sites) {
      el.sites.textContent = 'Works with ' + c.sites.join(', ') + '. Looking up a video can take up to a minute before the download starts.';
    }
    $('howto-limits').textContent = `Limits: videos up to ${c.maxDurationMinutes} minutes and ${c.maxFileSizeMb} MB, ${c.jobsPerHour || 'a few'} downloads per hour per visitor. Files are deleted from our server ${c.fileLifetimeMinutes} minutes after they're ready.`;
    document.querySelectorAll('[data-limit]').forEach((n) => {
      const v = c[n.getAttribute('data-limit')];
      if (v) n.textContent = v;
    });
    el.limits.textContent = `Web version limits: videos up to ${c.maxDurationMinutes} minutes and ${c.maxFileSizeMb} MB. Files are deleted from our server after ${c.fileLifetimeMinutes} minutes.`;
  }).catch(() => {});
})();
