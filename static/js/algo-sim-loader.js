(() => {
  let bootPromise = null;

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

      const script = document.createElement('script');
      script.src = `${baseUrl}_framework/blazor.webassembly.js`;
      script.setAttribute('autostart', 'false');
      script.onload = async () => {
        const existingBase = document.querySelector('base');
        const prevHref = existingBase ? existingBase.getAttribute('href') : null;
        const baseEl = existingBase || document.createElement('base');
        baseEl.setAttribute('href', baseUrl);
        if (!existingBase) document.head.prepend(baseEl);

        try {
          await window.Blazor.start({
            loadBootResource: (type, name, defaultUri) => {
              if (defaultUri.startsWith('http://') || defaultUri.startsWith('https://')) {
                return defaultUri;
              }
              if (defaultUri.startsWith('_content/') || name.startsWith('_content/')) {
                return `${baseUrl}${defaultUri.startsWith('_content/') ? defaultUri : name}`;
              }
              if (defaultUri.startsWith('_framework/')) {
                return `${baseUrl}${defaultUri}`;
              }
              return `${baseUrl}_framework/${name}`;
            }
          });
          resolve();
        } catch (err) {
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
      script.onerror = () => reject(new Error('Failed to load Blazor WASM runtime.'));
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
