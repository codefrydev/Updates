(() => {
  let bootPromise = null;
  const MAX_CONCURRENT = 6;
  let activeCount = 0;
  const queue = [];

  function enqueueFetch(fn) {
    return new Promise((resolve, reject) => {
      const run = () => {
        activeCount++;
        fn()
          .then(resolve, reject)
          .finally(() => {
            activeCount--;
            if (queue.length > 0) queue.shift()();
          });
      };
      if (activeCount < MAX_CONCURRENT) run();
      else queue.push(run);
    });
  }

  async function fetchWithRetry(url, integrity) {
    const delays = [0, 250, 700, 1500];
    let lastErr;
    for (let attempt = 0; attempt < delays.length; attempt++) {
      if (delays[attempt] > 0) {
        await new Promise((r) => setTimeout(r, delays[attempt]));
      }
      try {
        const opts = integrity ? { integrity, cache: 'no-cache' } : { cache: 'no-cache' };
        const res = await fetch(url, opts);
        if (res.ok) return res;
        if (res.status === 503 || res.status === 429 || res.status >= 500) {
          lastErr = new Error(`HTTP ${res.status} fetching ${url}`);
          continue;
        }
        return res;
      } catch (err) {
        lastErr = err;
      }
    }
    throw lastErr || new Error(`Failed to fetch ${url}`);
  }

  function ensureCss(baseUrl) {
    if (document.querySelector('link[data-algosim-css]')) return;
    const link = document.createElement('link');
    link.rel = 'stylesheet';
    link.href = `${baseUrl}algo-sim.css`;
    link.dataset.algosimCss = '1';
    document.head.appendChild(link);
  }

  function bootBlazor(baseUrl) {
    if (bootPromise) return bootPromise;

    bootPromise = new Promise((resolve, reject) => {
      ensureCss(baseUrl);

      if (window.Blazor && window.Blazor._internal) {
        resolve();
        return;
      }

      const bust = Date.now();
      const script = document.createElement('script');
      script.src = `${baseUrl}_framework/blazor.webassembly.js?v=${bust}`;
      script.setAttribute('autostart', 'false');
      script.onload = async () => {
        if ('caches' in window) {
          try {
            const keys = await caches.keys();
            await Promise.all(keys.filter((k) => k.startsWith('blazor-resources-')).map((k) => caches.delete(k)));
          } catch (_) { }
        }
        const existingBase = document.querySelector('base');
        const prevHref = existingBase ? existingBase.getAttribute('href') : null;
        const baseEl = existingBase || document.createElement('base');
        baseEl.setAttribute('href', baseUrl);
        if (!existingBase) document.head.prepend(baseEl);

        try {
          await window.Blazor.start({
            loadBootResource: (type, name, defaultUri, integrity) => {
              let resolved = defaultUri;
              if (!defaultUri.startsWith('http://') && !defaultUri.startsWith('https://')) {
                if (defaultUri.startsWith('_content/') || name.startsWith('_content/')) {
                  resolved = `${baseUrl}${defaultUri.startsWith('_content/') ? defaultUri : name}`;
                } else if (defaultUri.startsWith('_framework/')) {
                  resolved = `${baseUrl}${defaultUri}`;
                } else {
                  resolved = `${baseUrl}_framework/${name}`;
                }
              }

              if (type === 'dotnetjs' || name === 'dotnet.js') {
                return `${resolved}${resolved.includes('?') ? '&' : '?'}v=${bust}`;
              }

              // Throttle and retry .wasm / .dat / assembly fetches so GitHub Pages doesn't 503 under burst load
              if (type === 'assembly' || type === 'pdb' || resolved.endsWith('.wasm') || resolved.endsWith('.dat')) {
                return enqueueFetch(() => fetchWithRetry(resolved, integrity));
              }
              return resolved;
            }
          });
          resolve();
        } catch (err) {
          bootPromise = null;
          reject(err);
        } finally {
          if (existingBase) {
            if (prevHref === null) existingBase.removeAttribute('href');
            else existingBase.setAttribute('href', prevHref);
          } else {
            baseEl.remove();
          }
        }
      };
      script.onerror = () => {
        bootPromise = null;
        reject(new Error('Failed to load interactive runtime.'));
      };
      document.body.appendChild(script);
    });

    return bootPromise;
  }

  document.addEventListener('click', async (ev) => {
    const btn = ev.target.closest('[data-algosim-btn]');
    if (!btn) return;

    const wrap = btn.closest('[data-algosim-wrap]');
    if (!wrap) return;

    const gifBox = wrap.querySelector('[data-algosim-gif]');
    const simBox = wrap.querySelector('[data-algosim-sim]');
    const mode = wrap.dataset.mode || 'gif';

    if (mode === 'sim') {
      simBox.hidden = true;
      gifBox.hidden = false;
      wrap.dataset.mode = 'gif';
      btn.textContent = 'Interactive';
      return;
    }

    if (wrap.dataset.loaded === '1') {
      gifBox.hidden = true;
      simBox.hidden = false;
      wrap.dataset.mode = 'sim';
      btn.textContent = 'Show GIF';
      return;
    }

    const baseUrl = wrap.dataset.base;
    const algo = wrap.dataset.algo;
    const family = wrap.dataset.family || 'numerical';
    const title = wrap.dataset.title || algo;

    btn.disabled = true;
    btn.textContent = 'Loading...';

    try {
      await bootBlazor(baseUrl);
      const el = document.createElement('algo-sim');
      el.setAttribute('algo', algo);
      el.setAttribute('family', family);
      el.setAttribute('title', title);
      simBox.replaceChildren(el);
      gifBox.hidden = true;
      simBox.hidden = false;
      wrap.dataset.loaded = '1';
      wrap.dataset.mode = 'sim';
      btn.textContent = 'Show GIF';
    } catch (err) {
      console.error(err);
      btn.textContent = 'Failed to load interactive mode (retry)';
    } finally {
      btn.disabled = false;
    }
  });
})();
