// Interactive Wave Function Collapse Studio UI controller.
// Uses pure ES modules + HTML5 Canvas + Web Worker (zero external CDN deps).

import {
  DIR_NAMES,
  DIR_LONG,
  compileTiledModel,
  compileOverlappingModel,
  WFCSolver
} from './wfc-core.js';
import { TILED_PRESETS, OVERLAPPING_PRESETS, getSocketColor } from './wfc-presets.js';
import { randomSeed, normalizeSeed } from './wfc-rng.js';
import {
  loadImageElement,
  readFileAsDataUrl,
  readFileAsText,
  autoDetectSockets,
  sliceSpriteSheet,
  imagesToTileCanvases,
  quantizeImageToSample,
  renderSampleToDataUrl
} from './wfc-image-tools.js';
import {
  triggerDownload,
  canvasToBlob,
  drawTransformedImage,
  renderGridToCanvas,
  buildSvgExport,
  buildSpriteAtlas,
  exportAnimatedGifFromHistory,
  canRecordWebM,
  exportWebMFromHistory,
  buildBatchZip,
  buildAssetKitZip,
  generateCSharpCode,
  serializeRulepack
} from './wfc-export.js';

// Safe DOM helper (avoids innerHTML XSS)
function el(tag, attrs = {}, ...children) {
  const node = document.createElement(tag);
  for (const [k, v] of Object.entries(attrs || {})) {
    if (v === null || v === undefined || v === false) continue;
    if (k === 'class') node.className = v;
    else if (k === 'text') node.textContent = v;
    else if (k === 'style' && typeof v === 'object') Object.assign(node.style, v);
    else if (k.startsWith('on') && typeof v === 'function') node.addEventListener(k.slice(2).toLowerCase(), v);
    else if (v === true) node.setAttribute(k, '');
    else node.setAttribute(k, String(v));
  }
  for (const child of children.flat()) {
    if (child === null || child === undefined || child === false) continue;
    node.appendChild(child instanceof Node ? child : document.createTextNode(String(child)));
  }
  return node;
}

const SYMMETRY_LABELS = [
  ['none', 'None (1×)'],
  ['I', '2-way (I)'],
  ['L', '4-rot (L/T)'],
  ['reflect', 'Mirror (↔)'],
  ['all8', 'All 8 (D4)']
];

const PAINTER_PALETTE = [
  '#0f172a', '#ffffff', '#ef4444', '#f97316', '#facc15', '#22c55e',
  '#15803d', '#0ea5e9', '#1d4ed8', '#a855f7', '#ec4899', '#92400e',
  '#64748b', '#cbd5e1'
];

class WfcStudioApp {
  constructor(root) {
    this.root = root;
    this.wfcBase = root.dataset.wfcBase || '/wfc/';
    this.tilesBase = root.dataset.tilesBase || './tiles-clean/';
    this.zipUrl = root.dataset.zipUrl || './asset.zip';

    this.state = {
      mode: 'tiled', // 'tiled' | 'overlapping'
      presetId: 'roads',
      solverMode: 'wfc', // 'wfc' | 'wfc-backtrack' | 'greedy'
      heuristic: 'entropy', // 'entropy' | 'scanline' | 'random'
      width: 14,
      height: 10,
      seed: 4219,
      periodicOutput: false,
      closedBorders: true,
      groundConstraint: false,
      includeBlankRoad: false,
      closedSocket: '0',
      asymmetricSockets: false,
      preserveTotalWeight: false,
      maxRestarts: 25,
      maxBacktracks: 400,
      // Overlapping options
      overlapN: 3,
      symmetry: 8,
      periodicInput: true,
      sample: {
        grid: OVERLAPPING_PRESETS[0].grid.map((r) => r.slice()),
        palette: OVERLAPPING_PRESETS[0].palette.slice()
      },
      uploadedSampleImg: null,
      uploadedSampleUrl: null,
      quantizeSize: 14,
      quantizeColors: 6,
      quantizeNearest: true,
      // Tiled authoring
      tiles: [],
      autoSocketDepth: 2,
      autoSocketBins: 3,
      autoSocketTolerance: 36,
      lastSocketWarning: '',
      // UI & overlays
      tool: 'inspect', // 'inspect' | 'pin' | 'erase'
      selectedPinState: 0,
      pinnedCells: {}, // cellIdx -> stateIdx
      speed: 6, // steps per animation tick (1..20)
      overlays: {
        superposition: true,
        entropy: true,
        wave: true,
        gridlines: true,
        labels: false,
        seamlessPeek: false
      },
      matrixDir: 1, // E
      selectedCell: -1,
      hoverCell: -1,
      scrubIndex: -1, // -1 means live head
      activeTab: 'controls',
      galleryFilter: 'all', // 'all' | 'pinned'
      exportScale: 2,
      exportBg: '#ffffff',
      exportGridlines: false,
      exportSeamless: false,
      isWide: typeof window !== 'undefined' && window.innerWidth >= 1060
    };

    this.model = null;
    this.solver = null;
    this.imageMap = new Map(); // baseId -> HTMLImageElement
    this.tileSourceMap = new Map(); // baseId -> src string
    this.playing = false;
    this.rafId = 0;
    this.lastFrameTs = 0;
    this.gallery = [];
    this.worker = null;
    this.galleryRunning = false;
    this.reducedMotion = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    this.uid = `wfc-${Math.random().toString(36).slice(2, 7)}`;

    this._readHashState();
    this._mount();
    this._initPreset(this.state.mode, this.state.presetId, { autoRun: true });
  }

  _readHashState() {
    try {
      const m = location.hash.match(/#wfc=([^&]+)/);
      if (!m) return;
      const data = JSON.parse(decodeURIComponent(m[1]));
      if (data.mode === 'tiled' || data.mode === 'overlapping') this.state.mode = data.mode;
      if (typeof data.presetId === 'string') this.state.presetId = data.presetId;
      if (['wfc', 'wfc-backtrack', 'greedy'].includes(data.solverMode)) this.state.solverMode = data.solverMode;
      if (Number.isInteger(data.width)) this.state.width = Math.max(4, Math.min(48, data.width));
      if (Number.isInteger(data.height)) this.state.height = Math.max(4, Math.min(36, data.height));
      if (data.seed !== undefined) this.state.seed = normalizeSeed(data.seed);
      if (typeof data.periodicOutput === 'boolean') this.state.periodicOutput = data.periodicOutput;
      if (typeof data.closedBorders === 'boolean') this.state.closedBorders = data.closedBorders;
      if (typeof data.includeBlankRoad === 'boolean') this.state.includeBlankRoad = data.includeBlankRoad;
      if (Number.isInteger(data.overlapN)) this.state.overlapN = Math.max(2, Math.min(4, data.overlapN));
      if (Number.isInteger(data.symmetry)) this.state.symmetry = data.symmetry;
    } catch (_) {
      // Ignore malformed hash
    }
  }

  _writeHashShare() {
    const payload = {
      mode: this.state.mode,
      presetId: this.state.presetId,
      solverMode: this.state.solverMode,
      width: this.state.width,
      height: this.state.height,
      seed: this.state.seed,
      periodicOutput: this.state.periodicOutput,
      closedBorders: this.state.closedBorders,
      includeBlankRoad: this.state.includeBlankRoad,
      overlapN: this.state.overlapN,
      symmetry: this.state.symmetry
    };
    const url = `${location.pathname}${location.search}#wfc=${encodeURIComponent(JSON.stringify(payload))}`;
    history.replaceState(null, '', url);
    if (navigator.clipboard && navigator.clipboard.writeText) {
      navigator.clipboard.writeText(location.href).then(
        () => this._toast('Shareable link copied to clipboard.'),
        () => this._toast('URL hash updated — copy it from the address bar.')
      );
    } else {
      this._toast('URL hash updated — copy it from the address bar.');
    }
  }

  _mount() {
    this.root.replaceChildren();
    if (this.state.isWide) this.root.classList.add('is-wide');

    // Top bar
    this.presetSelect = el('select', {
      class: 'wfc-select',
      'aria-label': 'Preset tileset or sample',
      onChange: (e) => this._initPreset(this.state.mode, e.target.value, { autoRun: true })
    });

    this.modeTiledBtn = el('button', {
      type: 'button',
      'aria-pressed': String(this.state.mode === 'tiled'),
      text: 'Tiled',
      onClick: () => {
        if (this.state.mode === 'tiled') return;
        this._initPreset('tiled', TILED_PRESETS[0].id, { autoRun: true });
      }
    });
    this.modeOverlapBtn = el('button', {
      type: 'button',
      'aria-pressed': String(this.state.mode === 'overlapping'),
      text: 'Overlapping',
      onClick: () => {
        if (this.state.mode === 'overlapping') return;
        this._initPreset('overlapping', OVERLAPPING_PRESETS[0].id, { autoRun: true });
      }
    });

    this.solverSelect = el(
      'select',
      {
        class: 'wfc-select',
        'aria-label': 'Solver algorithm',
        onChange: (e) => {
          this.state.solverMode = e.target.value;
          this._restartSolver({ autoRun: true });
          this._syncCodeView();
        }
      },
      el('option', { value: 'wfc', text: 'True WFC (Entropy + AC-4)' }),
      el('option', { value: 'wfc-backtrack', text: 'True WFC + Backtrack' }),
      el('option', { value: 'greedy', text: 'Greedy Scanline (Post)' })
    );
    this.solverSelect.value = this.state.solverMode;

    this.wideBtn = el('button', {
      type: 'button',
      class: 'wfc-btn wfc-btn-sm',
      text: this.state.isWide ? 'Compact' : 'Wide',
      onClick: () => {
        this.state.isWide = !this.state.isWide;
        this.root.classList.toggle('is-wide', this.state.isWide);
        this.wideBtn.textContent = this.state.isWide ? 'Compact' : 'Wide';
        this._renderCanvas();
      }
    });

    this.fullscreenBtn = el('button', {
      type: 'button',
      class: 'wfc-btn wfc-btn-sm',
      text: 'Fullscreen',
      onClick: () => {
        if (document.fullscreenElement === this.root) document.exitFullscreen?.();
        else this.root.requestFullscreen?.();
      }
    });

    const topbar = el(
      'div',
      { class: 'wfc-topbar' },
      el(
        'div',
        { class: 'wfc-topbar-group' },
        el('span', { class: 'wfc-brand' }, el('span', { class: 'wfc-brand-dot' }), 'WFC Studio'),
        el('div', { class: 'wfc-segmented', role: 'group', 'aria-label': 'WFC Model' }, this.modeTiledBtn, this.modeOverlapBtn),
        this.presetSelect
      ),
      el('div', { class: 'wfc-topbar-group' }, this.solverSelect, this.wideBtn, this.fullscreenBtn)
    );

    // Stage Canvas
    this.canvas = el('canvas', {
      class: 'wfc-canvas',
      width: 560,
      height: 400,
      role: 'img',
      'aria-label': 'Wave Function Collapse interactive output grid'
    });
    this.canvasBadge = el('div', { class: 'wfc-canvas-badge', text: '—' });
    this.canvasHint = el('div', { class: 'wfc-canvas-hint', text: 'Click a cell to inspect logic' });

    const canvasFrame = el('div', { class: 'wfc-canvas-frame' }, this.canvas, this.canvasBadge, this.canvasHint);

    // Playback Controls
    this.playBtn = el('button', {
      type: 'button',
      class: 'wfc-btn wfc-btn-primary',
      text: 'Pause',
      onClick: () => this._togglePlay()
    });
    this.stepBackBtn = el('button', {
      type: 'button',
      class: 'wfc-btn',
      text: '← Step',
      title: 'Step backward (Left arrow)',
      onClick: () => this._stepHistory(-1)
    });
    this.stepFwdBtn = el('button', {
      type: 'button',
      class: 'wfc-btn',
      text: 'Step →',
      title: 'Step forward (Right arrow)',
      onClick: () => this._stepForward()
    });
    this.solveBtn = el('button', {
      type: 'button',
      class: 'wfc-btn',
      text: 'Solve All',
      onClick: () => this._solveInstant()
    });
    this.resetBtn = el('button', {
      type: 'button',
      class: 'wfc-btn',
      text: 'Reset',
      onClick: () => this._restartSolver({ autoRun: false })
    });
    this.newSeedBtn = el('button', {
      type: 'button',
      class: 'wfc-btn',
      text: 'New Seed',
      title: 'Randomize seed (R)',
      onClick: () => {
        this.state.seed = randomSeed();
        this.seedInput.value = String(this.state.seed);
        this._restartSolver({ autoRun: true });
      }
    });
    this.quickPngBtn = el('button', {
      type: 'button',
      class: 'wfc-btn',
      text: 'PNG ↓',
      onClick: () => this._exportPng({ seamless2x2: false })
    });

    this.speedSlider = el('input', {
      type: 'range',
      min: '1',
      max: '20',
      value: String(this.state.speed),
      'aria-label': 'Simulation speed',
      onInput: (e) => { this.state.speed = Number(e.target.value); }
    });

    const playback = el(
      'div',
      { class: 'wfc-playback' },
      this.playBtn,
      this.stepBackBtn,
      this.stepFwdBtn,
      this.solveBtn,
      this.resetBtn,
      this.newSeedBtn,
      this.quickPngBtn,
      el('label', { class: 'wfc-speed' }, 'Speed', this.speedSlider)
    );

    // Canvas interaction tool + Pin palette
    this.toolButtons = {};
    const makeToolBtn = (id, label) => {
      const b = el('button', {
        type: 'button',
        'aria-pressed': String(this.state.tool === id),
        text: label,
        onClick: () => {
          this.state.tool = id;
          Object.entries(this.toolButtons).forEach(([k, btn]) => btn.setAttribute('aria-pressed', String(k === id)));
          this.pinBar.hidden = id !== 'pin';
          this.canvasHint.textContent =
            id === 'inspect' ? 'Click a cell to inspect logic' : id === 'pin' ? 'Click or drag to pin tile constraints' : 'Click or drag to remove pins';
        }
      });
      this.toolButtons[id] = b;
      return b;
    };

    this.clearPinsBtn = el('button', {
      type: 'button',
      class: 'wfc-btn wfc-btn-sm',
      text: 'Clear Pins',
      onClick: () => {
        this.state.pinnedCells = {};
        this._restartSolver({ autoRun: true });
      }
    });

    const toolBar = el(
      'div',
      { class: 'wfc-row' },
      el('span', { class: 'wfc-mono', style: { fontSize: '0.74rem', color: 'var(--wfc-muted)' }, text: 'Canvas Tool:' }),
      el(
        'div',
        { class: 'wfc-segmented', role: 'group', 'aria-label': 'Canvas pointer tool' },
        makeToolBtn('inspect', 'Inspect'),
        makeToolBtn('pin', 'Pin / Paint'),
        makeToolBtn('erase', 'Erase Pin')
      ),
      this.clearPinsBtn
    );

    this.pinPalette = el('div', { class: 'wfc-pin-palette' });
    this.pinBar = el('div', { class: 'wfc-pin-bar', hidden: true }, el('strong', { style: { fontSize: '0.74rem' }, text: 'Brush:' }), this.pinPalette);

    // Timeline Scrubber
    this.scrubber = el('input', {
      type: 'range',
      min: '0',
      max: '0',
      value: '0',
      'aria-label': 'Collapse timeline scrubber',
      onInput: (e) => {
        this._pause();
        const idx = Number(e.target.value);
        this.state.scrubIndex = idx >= this._historyLen() - 1 ? -1 : idx;
        this._renderCanvas();
        this._renderStats();
        this._renderLogicPanel();
      }
    });
    this.scrubLabel = el('span', { class: 'wfc-mono', text: '0 / 0' });
    const timeline = el('div', { class: 'wfc-timeline' }, el('span', { text: 'Timeline' }), this.scrubber, this.scrubLabel);

    // Telemetry strip
    this.statProgress = el('span', { class: 'wfc-stat-val', text: '0%' });
    this.statSteps = el('span', { class: 'wfc-stat-val', text: '0' });
    this.statRecover = el('span', { class: 'wfc-stat-val', text: '0' });
    this.statEntropy = el('span', { class: 'wfc-stat-val', text: '—' });
    this.statStates = el('span', { class: 'wfc-stat-val', text: '0' });
    this.statStatus = el('span', { class: 'wfc-stat-val', text: 'Ready' });

    this.seedInput = el('input', {
      type: 'text',
      class: 'wfc-input wfc-input-seed',
      value: String(this.state.seed),
      'aria-label': 'Deterministic random seed',
      onChange: (e) => {
        this.state.seed = normalizeSeed(e.target.value);
        e.target.value = String(this.state.seed);
        this._restartSolver({ autoRun: true });
      }
    });

    const stats = el(
      'div',
      { class: 'wfc-stats' },
      el('div', { class: 'wfc-stat' }, el('span', { class: 'wfc-stat-label', text: 'Collapsed' }), this.statProgress),
      el('div', { class: 'wfc-stat' }, el('span', { class: 'wfc-stat-label', text: 'Steps' }), this.statSteps),
      el('div', { class: 'wfc-stat' }, el('span', { class: 'wfc-stat-label', text: 'Retry / BT' }), this.statRecover),
      el('div', { class: 'wfc-stat' }, el('span', { class: 'wfc-stat-label', text: 'Min H' }), this.statEntropy),
      el('div', { class: 'wfc-stat' }, el('span', { class: 'wfc-stat-label', text: 'States' }), this.statStates),
      el('div', { class: 'wfc-stat' }, el('span', { class: 'wfc-stat-label', text: 'Status' }), this.statStatus)
    );

    const seedRow = el(
      'div',
      { class: 'wfc-row' },
      el('label', { style: { fontSize: '0.76rem', color: 'var(--wfc-muted)', display: 'inline-flex', alignItems: 'center', gap: '0.4rem' } }, 'Seed', this.seedInput),
      el('button', { type: 'button', class: 'wfc-btn wfc-btn-sm', text: 'Copy Share Link', onClick: () => this._writeHashShare() })
    );

    this.toastEl = el('div', { class: 'wfc-toast', role: 'status', 'aria-live': 'polite', hidden: true });

    const stage = el('div', { class: 'wfc-stage' }, canvasFrame, playback, toolBar, this.pinBar, timeline, stats, seedRow, this.toastEl);

    // Accessible 5-tab Inspector (Modern Web Guidance `tabs` pattern)
    const tabsDef = [
      { id: 'controls', label: 'Controls' },
      { id: 'tiles', label: 'Tiles / Upload' },
      { id: 'logic', label: 'Logic' },
      { id: 'gallery', label: 'Gallery' },
      { id: 'export', label: 'Export & Code' }
    ];

    this.tabButtons = {};
    this.tabPanels = {};
    this.panelInners = {};

    const tablist = el('div', { class: 'wfc-tablist', role: 'tablist', 'aria-label': 'Studio inspector panels' });
    const panelContainer = el('div', { class: 'wfc-panels' });

    tabsDef.forEach((t, idx) => {
      const tabId = `${this.uid}-tab-${t.id}`;
      const selected = t.id === this.state.activeTab;
      const btn = el('button', {
        type: 'button',
        class: 'wfc-tab',
        id: tabId,
        role: 'tab',
        'aria-selected': String(selected),
        tabindex: selected ? '0' : '-1',
        text: t.label,
        onClick: () => this._selectTab(t.id, false),
        onKeydown: (e) => this._onTabKeydown(e, idx, tabsDef)
      });
      const inner = el('div', { class: 'wfc-panel-inner' });
      const panel = el('div', {
        role: 'tabpanel',
        'aria-labelledby': tabId,
        hidden: selected ? false : 'until-found'
      }, inner);
      panel.addEventListener('beforematch', () => this._selectTab(t.id, false));

      this.tabButtons[t.id] = btn;
      this.tabPanels[t.id] = panel;
      this.panelInners[t.id] = inner;
      tablist.appendChild(btn);
      panelContainer.appendChild(panel);
    });

    const inspector = el('div', { class: 'wfc-inspector' }, tablist, panelContainer);
    const workspace = el('div', { class: 'wfc-workspace' }, stage, inspector);

    this.root.append(topbar, workspace);

    this._buildControlsPanel();
    this._buildTilesPanel();
    this._buildLogicPanel();
    this._buildGalleryPanel();
    this._buildExportPanel();
    this._bindCanvasEvents();
    this._bindKeyboard();
    this._createDialogs();
    this._refreshPresetDropdown();
  }

  _onTabKeydown(e, idx, tabsDef) {
    let nextIdx = -1;
    if (e.key === 'ArrowRight') nextIdx = (idx + 1) % tabsDef.length;
    else if (e.key === 'ArrowLeft') nextIdx = (idx - 1 + tabsDef.length) % tabsDef.length;
    else if (e.key === 'Home') nextIdx = 0;
    else if (e.key === 'End') nextIdx = tabsDef.length - 1;
    if (nextIdx >= 0) {
      e.preventDefault();
      this._selectTab(tabsDef[nextIdx].id, true);
    }
  }

  _selectTab(id, moveFocus) {
    this.state.activeTab = id;
    for (const [k, btn] of Object.entries(this.tabButtons)) {
      const active = k === id;
      btn.setAttribute('aria-selected', String(active));
      btn.tabIndex = active ? 0 : -1;
      const panel = this.tabPanels[k];
      if (active) {
        panel.hidden = false;
        btn.scrollIntoView({ block: 'nearest', inline: 'nearest' });
        if (moveFocus) btn.focus();
      } else {
        panel.hidden = 'until-found';
      }
    }
    if (id === 'logic') {
      this._renderLogicPanel();
      this._renderMatrix();
    } else if (id === 'export') {
      this._syncCodeView();
    }
  }

  _bindKeyboard() {
    this.root.tabIndex = -1;
    window.addEventListener('keydown', (e) => {
      if (!this.root.isConnected) return;
      const active = document.activeElement;
      if (active && /^(INPUT|SELECT|TEXTAREA|BUTTON)$/.test(active.tagName) && !this.canvas.contains(active)) return;
      if (this.painterDialog?.open || this.atlasDialog?.open) return;
      if (!this.root.matches(':hover') && !this.root.contains(active) && document.fullscreenElement !== this.root) return;

      if (e.key === ' ') {
        e.preventDefault();
        this._togglePlay();
      } else if (e.key === 'ArrowRight') {
        e.preventDefault();
        this._stepForward();
      } else if (e.key === 'ArrowLeft') {
        e.preventDefault();
        this._stepHistory(-1);
      } else if (e.key === 'r' || e.key === 'R') {
        this.state.seed = randomSeed();
        this.seedInput.value = String(this.state.seed);
        this._restartSolver({ autoRun: true });
      }
    });
  }

  _bindCanvasEvents() {
    let painting = false;

    const getCell = (ev) => {
      const rect = this.canvas.getBoundingClientRect();
      const x = Math.floor(((ev.clientX - rect.left) / rect.width) * this.state.width);
      const y = Math.floor(((ev.clientY - rect.top) / rect.height) * this.state.height);
      if (x < 0 || y < 0 || x >= this.state.width || y >= this.state.height) return -1;
      return y * this.state.width + x;
    };

    const applyTool = (cell, forcePin = false) => {
      if (cell < 0 || !this.solver) return;
      if (this.state.tool === 'inspect' && !forcePin) {
        this.state.selectedCell = cell;
        this._renderCanvas();
        if (this.state.activeTab !== 'logic') this._selectTab('logic', false);
        else this._renderLogicPanel();
        return;
      }
      if (this.state.tool === 'pin') {
        const st = Math.max(0, Math.min(this.model.stateCount - 1, this.state.selectedPinState));
        if (this.state.pinnedCells[cell] === st) return;
        this.state.pinnedCells[cell] = st;
        this._restartSolver({ autoRun: true });
      } else if (this.state.tool === 'erase') {
        if (this.state.pinnedCells[cell] === undefined) return;
        delete this.state.pinnedCells[cell];
        this._restartSolver({ autoRun: true });
      }
    };

    this.canvas.addEventListener('pointerdown', (ev) => {
      painting = true;
      this.canvas.setPointerCapture?.(ev.pointerId);
      applyTool(getCell(ev));
    });

    this.canvas.addEventListener('pointermove', (ev) => {
      const cell = getCell(ev);
      if (cell !== this.state.hoverCell) {
        this.state.hoverCell = cell;
        this._updateCanvasBadge();
        this._renderCanvas();
      }
      if (painting && (this.state.tool === 'pin' || this.state.tool === 'erase')) {
        applyTool(cell);
      }
    });

    const endDrag = () => { painting = false; };
    this.canvas.addEventListener('pointerup', endDrag);
    this.canvas.addEventListener('pointercancel', endDrag);
    this.canvas.addEventListener('pointerleave', () => {
      painting = false;
      this.state.hoverCell = -1;
      this._updateCanvasBadge();
      this._renderCanvas();
    });
  }

  _refreshPresetDropdown() {
    this.presetSelect.replaceChildren();
    const list = this.state.mode === 'tiled' ? TILED_PRESETS : OVERLAPPING_PRESETS;
    for (const p of list) {
      this.presetSelect.appendChild(el('option', { value: p.id, text: p.label }));
    }
    if (list.some((p) => p.id === this.state.presetId)) {
      this.presetSelect.value = this.state.presetId;
    }
    this.modeTiledBtn.setAttribute('aria-pressed', String(this.state.mode === 'tiled'));
    this.modeOverlapBtn.setAttribute('aria-pressed', String(this.state.mode === 'overlapping'));
  }

  async _initPreset(mode, presetId, { autoRun = true } = {}) {
    this._pause();
    this.state.mode = mode;
    this.state.pinnedCells = {};
    this.state.selectedPinState = 0;
    this.state.selectedCell = -1;
    this.state.lastSocketWarning = '';

    if (mode === 'tiled') {
      const preset = TILED_PRESETS.find((p) => p.id === presetId) || TILED_PRESETS[0];
      this.state.presetId = preset.id;
      this.state.closedSocket = preset.closedSocket;
      this.state.width = preset.defaultGrid.width;
      this.state.height = preset.defaultGrid.height;
      this.state.closedBorders = preset.defaultClosedBorders;
      this.state.periodicOutput = preset.defaultPeriodic;
      this.state.groundConstraint = false;
      this.state.tiles = preset.build({
        tilesBase: this.tilesBase,
        includeBlankRoad: this.state.includeBlankRoad
      });
      await this._preloadTileImages(this.state.tiles);
    } else {
      const preset = OVERLAPPING_PRESETS.find((p) => p.id === presetId) || OVERLAPPING_PRESETS[0];
      this.state.presetId = preset.id;
      this.state.overlapN = preset.N;
      this.state.symmetry = preset.symmetry;
      this.state.periodicInput = preset.periodicInput;
      this.state.periodicOutput = preset.periodicOutput;
      this.state.groundConstraint = preset.groundConstraint;
      this.state.closedBorders = false;
      this.state.width = preset.defaultGrid.width;
      this.state.height = preset.defaultGrid.height;
      this.state.uploadedSampleImg = null;
      this.state.uploadedSampleUrl = null;
      this.state.sample = {
        grid: preset.grid.map((r) => r.slice()),
        palette: preset.palette.slice()
      };
    }

    this._refreshPresetDropdown();
    this._recompileAndRestart({ autoRun });
    this._buildControlsPanel();
    this._buildTilesPanel();
    this._renderPinPalette();
    this._renderMatrix();
    this._syncCodeView();
  }

  async _preloadTileImages(tiles) {
    await Promise.all(
      tiles.map(async (t) => {
        if (!t.imageSrc) return;
        if (this.tileSourceMap.get(t.id) === t.imageSrc && this.imageMap.has(t.id)) return;
        try {
          const img = await loadImageElement(t.imageSrc);
          this.imageMap.set(t.id, img);
          this.tileSourceMap.set(t.id, t.imageSrc);
        } catch (err) {
          console.warn('Tile image failed:', t.id, err);
        }
      })
    );
  }

  _recompileModel() {
    if (this.state.mode === 'tiled') {
      this.model = compileTiledModel(this.state.tiles, {
        closedSocket: this.state.closedSocket,
        asymmetricSockets: this.state.asymmetricSockets,
        preserveTotalWeight: this.state.preserveTotalWeight
      });
    } else {
      this.model = compileOverlappingModel(this.state.sample.grid, this.state.sample.palette, {
        N: this.state.overlapN,
        symmetry: this.state.symmetry,
        periodicInput: this.state.periodicInput,
        maxPatterns: 480
      });
      if (this.model.truncated) {
        this._toast('Pattern limit (480) reached — reduce sample size or palette colors for cleaner rules.', 'warn');
      }
    }
    if (this.state.selectedPinState >= this.model.stateCount) this.state.selectedPinState = 0;
  }

  _recompileAndRestart({ autoRun = true } = {}) {
    this._recompileModel();
    this._restartSolver({ autoRun });
    this._renderPinPalette();
    this._renderMatrix();
    this._syncCodeView();
  }

  _restartSolver({ autoRun = false } = {}) {
    this._pause();
    if (!this.model) this._recompileModel();
    this.state.scrubIndex = -1;
    this.solver = new WFCSolver(this.model, this.state.width, this.state.height, {
      solverMode: this.state.solverMode,
      heuristic: this.state.heuristic,
      periodicOutput: this.state.periodicOutput,
      closedBorders: this.state.closedBorders,
      groundConstraint: this.state.groundConstraint,
      maxRestarts: this.state.maxRestarts,
      maxBacktracks: this.state.maxBacktracks,
      pinnedCells: this.state.pinnedCells,
      seed: this.state.seed,
      recordTrace: true
    });
    if (this.state.selectedCell >= this.state.width * this.state.height) {
      this.state.selectedCell = -1;
    }

    if (autoRun && this.reducedMotion) {
      this.solver.runToEnd(15000);
      this._afterSolverTick();
    } else if (autoRun) {
      this._play();
    } else {
      this._afterSolverTick();
    }
  }

  _play() {
    if (!this.solver) return;
    if (this.solver.status !== 'running') return;
    this.state.scrubIndex = -1;
    this.playing = true;
    this.playBtn.textContent = 'Pause';
    this.lastFrameTs = 0;
    const loop = (ts) => {
      if (!this.playing) return;
      if (!this.lastFrameTs || ts - this.lastFrameTs >= 24) {
        this.lastFrameTs = ts;
        const steps = this.state.speed >= 16 ? 40 : this.state.speed >= 10 ? 8 : this.state.speed >= 5 ? 3 : 1;
        for (let i = 0; i < steps; i++) {
          if (this.solver.status !== 'running') break;
          this.solver.step(true);
        }
        this._afterSolverTick();
        if (this.solver.status !== 'running') {
          this._pause();
          return;
        }
      }
      this.rafId = requestAnimationFrame(loop);
    };
    this.rafId = requestAnimationFrame(loop);
  }

  _pause() {
    this.playing = false;
    if (this.rafId) cancelAnimationFrame(this.rafId);
    this.rafId = 0;
    if (this.playBtn) this.playBtn.textContent = 'Run';
  }

  _togglePlay() {
    if (this.playing) {
      this._pause();
    } else if (this.solver && this.solver.status !== 'running') {
      this._restartSolver({ autoRun: true });
    } else {
      this._play();
    }
  }

  _stepForward() {
    this._pause();
    const hLen = this._historyLen();
    if (this.state.scrubIndex >= 0 && this.state.scrubIndex < hLen - 1) {
      this.state.scrubIndex++;
      if (this.state.scrubIndex >= hLen - 1) this.state.scrubIndex = -1;
      this._afterSolverTick();
      return;
    }
    this.state.scrubIndex = -1;
    if (this.solver && this.solver.status === 'running') {
      this.solver.step(true);
      this._afterSolverTick();
    }
  }

  _stepHistory(delta) {
    this._pause();
    const hLen = this._historyLen();
    if (hLen <= 1) return;
    const cur = this.state.scrubIndex === -1 ? hLen - 1 : this.state.scrubIndex;
    const next = Math.max(0, Math.min(hLen - 1, cur + delta));
    this.state.scrubIndex = next === hLen - 1 ? -1 : next;
    this._afterSolverTick();
  }

  _solveInstant() {
    this._pause();
    this.state.scrubIndex = -1;
    if (this.solver) {
      if (this.solver.status !== 'running') this._restartSolver({ autoRun: false });
      this.solver.runToEnd(20000);
      this._afterSolverTick();
    }
  }

  _historyLen() {
    return this.solver?.history?.length || 0;
  }

  _activeSnapshot() {
    if (!this.solver) return null;
    if (this.state.scrubIndex >= 0 && this.solver.history && this.solver.history[this.state.scrubIndex]) {
      return this.solver.history[this.state.scrubIndex];
    }
    return null;
  }

  _afterSolverTick() {
    const hLen = this._historyLen();
    this.scrubber.max = String(Math.max(0, hLen - 1));
    const idx = this.state.scrubIndex === -1 ? Math.max(0, hLen - 1) : this.state.scrubIndex;
    this.scrubber.value = String(idx);
    this.scrubLabel.textContent = `${idx} / ${Math.max(0, hLen - 1)}`;

    this._renderCanvas();
    this._renderStats();
    this._updateCanvasBadge();
    if (this.state.activeTab === 'logic') this._renderLogicPanel();
  }

  _renderStats() {
    if (!this.solver) return;
    const snap = this._activeSnapshot();
    const total = this.state.width * this.state.height;
    let collapsed = 0;
    const arr = snap ? snap.collapsed : this.solver.collapsed;
    for (let i = 0; i < total; i++) if (arr[i] >= 0) collapsed++;
    this.statProgress.textContent = `${Math.round((collapsed / total) * 100)}%`;
    this.statSteps.textContent = String(snap ? snap.step : this.solver.steps);
    this.statRecover.textContent = `${snap ? snap.attempt : this.solver.restarts} / ${snap ? snap.backtracks : this.solver.backtracks}`;
    const minH = this.solver.getMinEntropyCell();
    this.statEntropy.textContent = minH.cell >= 0 ? minH.entropy.toFixed(2) : '0.00';
    this.statStates.textContent = String(this.model.stateCount);

    this.statStatus.className = 'wfc-stat-val';
    if (snap) {
      this.statStatus.textContent = `Replay (${snap.kind})`;
    } else if (this.solver.status === 'solved') {
      this.statStatus.textContent = 'Solved';
      this.statStatus.classList.add('is-ok');
    } else if (this.solver.status === 'contradiction') {
      this.statStatus.textContent = 'Dead End';
      this.statStatus.classList.add('is-bad');
    } else {
      this.statStatus.textContent = this.playing ? 'Collapsing' : 'Paused';
      this.statStatus.classList.add('is-warn');
    }
  }

  _updateCanvasBadge() {
    if (!this.solver) return;
    const c = this.state.hoverCell >= 0 ? this.state.hoverCell : this.state.selectedCell;
    if (c < 0) {
      this.canvasBadge.textContent = `${this.state.width}×${this.state.height} · ${this.state.solverMode}`;
      return;
    }
    const x = c % this.state.width;
    const y = Math.floor(c / this.state.width);
    const snap = this._activeSnapshot();
    const alive = snap ? snap.aliveCount[c] : this.solver.aliveCount[c];
    const st = snap ? snap.collapsed[c] : this.solver.collapsed[c];
    const name = st >= 0 ? this.model.labels[st] : `${alive} options`;
    this.canvasBadge.textContent = `(${x},${y}) · ${name}`;
  }

  _renderCanvas() {
    if (!this.solver || !this.model) return;
    const w = this.state.width;
    const h = this.state.height;
    const seamless = this.state.overlays.seamlessPeek;
    const cols = seamless ? w * 2 : w;
    const rows = seamless ? h * 2 : h;
    const maxW = 540;
    const maxH = 480;
    const cellPx = Math.max(8, Math.min(48, Math.floor(Math.min(maxW / cols, maxH / rows))));

    const cw = cols * cellPx;
    const ch = rows * cellPx;
    if (this.canvas.width !== cw || this.canvas.height !== ch) {
      this.canvas.width = cw;
      this.canvas.height = ch;
    }
    const ctx = this.canvas.getContext('2d');
    ctx.imageSmoothingEnabled = false;
    ctx.fillStyle = '#0f172a';
    ctx.fillRect(0, 0, cw, ch);

    const snap = this._activeSnapshot();
    const collapsedArr = snap ? snap.collapsed : this.solver.collapsed;
    const aliveArr = snap ? snap.aliveCount : this.solver.aliveCount;
    const waveSet = new Set(snap ? snap.wave : this.solver.lastWave);
    const contraCell = snap ? snap.contradictionCell : this.solver.contradictionCell;
    const maxStates = Math.max(1, this.model.stateCount);

    for (let ry = 0; ry < rows; ry++) {
      for (let rx = 0; rx < cols; rx++) {
        const gx = rx % w;
        const gy = ry % h;
        const c = gy * w + gx;
        const x = rx * cellPx;
        const y = ry * cellPx;
        const st = collapsedArr[c];
        const isPrimary = !seamless || (rx < w && ry < h);

        if (st >= 0) {
          if (this.model.mode === 'overlapping') {
            ctx.fillStyle = this.model.palette[this.model.meta[st].colorIdx] || '#000';
            ctx.fillRect(x, y, cellPx, cellPx);
          } else {
            const meta = this.model.meta[st];
            const img = this.imageMap.get(meta.baseId);
            if (img) {
              drawTransformedImage(ctx, img, x, y, cellPx, meta.rot, meta.flipH);
            } else {
              ctx.fillStyle = meta.colorHint || '#64748b';
              ctx.fillRect(x, y, cellPx, cellPx);
            }
            if (this.state.overlays.labels && cellPx >= 18) {
              ctx.fillStyle = 'rgba(15,23,42,0.72)';
              ctx.fillRect(x + 1, y + 1, Math.min(cellPx - 2, 18), 11);
              ctx.fillStyle = '#fff';
              ctx.font = 'bold 9px ui-monospace, monospace';
              ctx.fillText(String(st), x + 3, y + 9);
            }
          }
        } else if (aliveArr[c] === 0 || c === contraCell) {
          ctx.fillStyle = '#dc2626';
          ctx.fillRect(x, y, cellPx, cellPx);
          ctx.strokeStyle = '#fef2f2';
          ctx.lineWidth = Math.max(1.5, cellPx * 0.1);
          ctx.beginPath();
          ctx.moveTo(x + cellPx * 0.2, y + cellPx * 0.2);
          ctx.lineTo(x + cellPx * 0.8, y + cellPx * 0.8);
          ctx.moveTo(x + cellPx * 0.8, y + cellPx * 0.2);
          ctx.lineTo(x + cellPx * 0.2, y + cellPx * 0.8);
          ctx.stroke();
        } else {
          // Uncollapsed superposition cell
          if (this.state.overlays.entropy) {
            const ratio = aliveArr[c] / maxStates;
            // Cool blue (low entropy, almost forced) -> amber (high entropy)
            const hue = Math.round(210 - ratio * 170);
            ctx.fillStyle = `hsl(${hue}, 55%, ${22 + ratio * 18}%)`;
            ctx.fillRect(x, y, cellPx, cellPx);
          } else {
            ctx.fillStyle = !snap ? this.solver.getAverageColor(c, '#334155') : '#1e293b';
            ctx.fillRect(x, y, cellPx, cellPx);
          }

          // Superposition mini-mosaic when not scrubbing and domain small enough
          if (!snap && this.state.overlays.superposition && cellPx >= 24 && aliveArr[c] <= 16 && this.model.mode === 'tiled') {
            const alive = this.solver.getAliveStates(c, 16);
            const gridN = Math.ceil(Math.sqrt(alive.length));
            const sub = cellPx / gridN;
            ctx.globalAlpha = 0.42;
            for (let k = 0; k < alive.length; k++) {
              const meta = this.model.meta[alive[k]];
              const img = this.imageMap.get(meta.baseId);
              const sx = x + (k % gridN) * sub;
              const sy = y + Math.floor(k / gridN) * sub;
              if (img) drawTransformedImage(ctx, img, sx, sy, sub, meta.rot, meta.flipH);
            }
            ctx.globalAlpha = 1;
          }

          if (cellPx >= 16) {
            ctx.fillStyle = 'rgba(248,250,252,0.88)';
            ctx.font = `bold ${Math.max(8, Math.min(11, Math.floor(cellPx * 0.34)))}px ui-monospace, monospace`;
            ctx.textAlign = 'center';
            ctx.textBaseline = 'middle';
            ctx.fillText(String(aliveArr[c]), x + cellPx / 2, y + cellPx / 2);
            ctx.textAlign = 'start';
            ctx.textBaseline = 'alphabetic';
          }
        }

        if (!isPrimary) {
          ctx.fillStyle = 'rgba(15, 23, 42, 0.28)';
          ctx.fillRect(x, y, cellPx, cellPx);
        }

        if (this.state.overlays.wave && waveSet.has(c) && isPrimary) {
          ctx.strokeStyle = 'rgba(56, 189, 248, 0.9)';
          ctx.lineWidth = 2;
          ctx.strokeRect(x + 1, y + 1, cellPx - 2, cellPx - 2);
        }

        if (this.state.pinnedCells[c] !== undefined && isPrimary) {
          ctx.fillStyle = '#38bdf8';
          ctx.beginPath();
          ctx.moveTo(x + cellPx, y);
          ctx.lineTo(x + cellPx - Math.max(6, cellPx * 0.28), y);
          ctx.lineTo(x + cellPx, y + Math.max(6, cellPx * 0.28));
          ctx.closePath();
          ctx.fill();
        }

        if (this.state.overlays.gridlines) {
          ctx.strokeStyle = 'rgba(15, 23, 42, 0.2)';
          ctx.lineWidth = 1;
          ctx.strokeRect(x + 0.5, y + 0.5, cellPx - 1, cellPx - 1);
        }
      }
    }

    if (seamless) {
      ctx.strokeStyle = '#38bdf8';
      ctx.lineWidth = 2;
      ctx.setLineDash([5, 4]);
      ctx.strokeRect(1, 1, w * cellPx - 2, h * cellPx - 2);
      ctx.setLineDash([]);
    }

    const highlight = (cell, color) => {
      if (cell < 0 || cell >= w * h) return;
      const hx = (cell % w) * cellPx;
      const hy = Math.floor(cell / w) * cellPx;
      ctx.strokeStyle = color;
      ctx.lineWidth = 2.5;
      ctx.strokeRect(hx + 1.25, hy + 1.25, cellPx - 2.5, cellPx - 2.5);
    };
    highlight(this.state.selectedCell, '#38bdf8');
    highlight(this.state.hoverCell, '#facc15');
  }

  _renderPinPalette() {
    this.pinPalette.replaceChildren();
    if (!this.model) return;
    const cap = Math.min(this.model.stateCount, 48);
    for (let s = 0; s < cap; s++) {
      const meta = this.model.meta[s];
      let swatchInner;
      if (this.model.mode === 'overlapping') {
        swatchInner = el('span', { style: { background: this.model.palette[meta.colorIdx] } });
      } else {
        swatchInner = el('img', {
          src: meta.imageSrc || '',
          alt: meta.name,
          style: { transform: `${meta.flipH ? 'scaleX(-1) ' : ''}rotate(${(meta.rot || 0) * 90}deg)` }
        });
      }
      const btn = el(
        'button',
        {
          type: 'button',
          class: 'wfc-pin-swatch',
          title: meta.name,
          'aria-label': `Brush ${meta.name}`,
          'aria-pressed': String(this.state.selectedPinState === s),
          onClick: () => {
            this.state.selectedPinState = s;
            this.pinPalette.querySelectorAll('.wfc-pin-swatch').forEach((n, idx) => n.setAttribute('aria-pressed', String(idx === s)));
          }
        },
        swatchInner
      );
      this.pinPalette.appendChild(btn);
    }
  }

  // ---------------------------------------------------------------------------
  // Tab 1: Controls
  // ---------------------------------------------------------------------------
  _buildControlsPanel() {
    const inner = this.panelInners.controls;
    inner.replaceChildren();

    const makeNum = (label, val, min, max, onChange) => {
      const input = el('input', {
        type: 'number',
        class: 'wfc-input',
        min: String(min),
        max: String(max),
        value: String(val),
        onChange: (e) => {
          const n = Math.max(min, Math.min(max, Math.round(Number(e.target.value) || min)));
          e.target.value = String(n);
          onChange(n);
        }
      });
      return el('div', { class: 'wfc-field' }, el('label', { text: label }), input);
    };

    const gridCard = el(
      'div',
      { class: 'wfc-card' },
      el('h3', { class: 'wfc-card-title', text: 'Grid & Solver' }),
      el(
        'div',
        { class: 'wfc-row' },
        makeNum('Width', this.state.width, 4, 48, (v) => { this.state.width = v; this.state.pinnedCells = {}; this._restartSolver({ autoRun: true }); }),
        makeNum('Height', this.state.height, 4, 36, (v) => { this.state.height = v; this.state.pinnedCells = {}; this._restartSolver({ autoRun: true }); })
      ),
      el(
        'div',
        { class: 'wfc-row' },
        el(
          'div',
          { class: 'wfc-field' },
          el('label', { text: 'Selection Heuristic' }),
          (() => {
            const s = el(
              'select',
              {
                class: 'wfc-select',
                onChange: (e) => { this.state.heuristic = e.target.value; this._restartSolver({ autoRun: true }); }
              },
              el('option', { value: 'entropy', text: 'Min Shannon Entropy (WFC)' }),
              el('option', { value: 'scanline', text: 'Scanline Order (Top→Bottom)' }),
              el('option', { value: 'random', text: 'Random Cell Order' })
            );
            s.value = this.state.heuristic;
            return s;
          })()
        ),
        makeNum('Max Retries', this.state.maxRestarts, 0, 100, (v) => { this.state.maxRestarts = v; })
      )
    );

    const makeCheck = (label, checked, onChange) => {
      const cb = el('input', { type: 'checkbox', checked, onChange: (e) => onChange(e.target.checked) });
      return el('label', { class: 'wfc-check' }, cb, el('span', { text: label }));
    };

    const rulesCard = el(
      'div',
      { class: 'wfc-card' },
      el('h3', { class: 'wfc-card-title', text: 'Boundary & Model Rules' }),
      el(
        'div',
        { class: 'wfc-toggles' },
        makeCheck('Periodic Output (Seamless)', this.state.periodicOutput, (v) => { this.state.periodicOutput = v; this._restartSolver({ autoRun: true }); }),
        makeCheck('Closed Outer Borders', this.state.closedBorders, (v) => { this.state.closedBorders = v; this._restartSolver({ autoRun: true }); }),
        makeCheck('Ground Bottom Row', this.state.groundConstraint, (v) => { this.state.groundConstraint = v; this._restartSolver({ autoRun: true }); }),
        this.state.mode === 'tiled' && this.state.presetId === 'roads'
          ? makeCheck('Add Missing 0000 Blank Tile', this.state.includeBlankRoad, (v) => {
              this.state.includeBlankRoad = v;
              this._initPreset('tiled', 'roads', { autoRun: true });
            })
          : null,
        this.state.mode === 'tiled'
          ? makeCheck('Asymmetric Sockets (a↔af)', this.state.asymmetricSockets, (v) => { this.state.asymmetricSockets = v; this._recompileAndRestart({ autoRun: true }); })
          : makeCheck('Periodic Sample Input', this.state.periodicInput, (v) => { this.state.periodicInput = v; this._recompileAndRestart({ autoRun: true }); })
      )
    );

    if (this.state.mode === 'overlapping') {
      const nSel = el(
        'select',
        {
          class: 'wfc-select',
          onChange: (e) => { this.state.overlapN = Number(e.target.value); this._recompileAndRestart({ autoRun: true }); }
        },
        el('option', { value: '2', text: '2×2 patterns (fast, loose)' }),
        el('option', { value: '3', text: '3×3 patterns (classic WFC)' })
      );
      nSel.value = String(this.state.overlapN);

      const symSel = el(
        'select',
        {
          class: 'wfc-select',
          onChange: (e) => { this.state.symmetry = Number(e.target.value); this._recompileAndRestart({ autoRun: true }); }
        },
        el('option', { value: '1', text: '1 — None' }),
        el('option', { value: '2', text: '2 — Horizontal mirror' }),
        el('option', { value: '4', text: '4 — Rotations only' }),
        el('option', { value: '8', text: '8 — Full D4 dihedral' })
      );
      symSel.value = String(this.state.symmetry);

      rulesCard.appendChild(
        el(
          'div',
          { class: 'wfc-row' },
          el('div', { class: 'wfc-field' }, el('label', { text: 'Pattern Size (N)' }), nSel),
          el('div', { class: 'wfc-field' }, el('label', { text: 'Symmetry' }), symSel)
        )
      );
    }

    const overlayCard = el(
      'div',
      { class: 'wfc-card' },
      el('h3', { class: 'wfc-card-title', text: 'Visual Overlays' }),
      el(
        'div',
        { class: 'wfc-toggles' },
        makeCheck('Superposition Mini-Tiles', this.state.overlays.superposition, (v) => { this.state.overlays.superposition = v; this._renderCanvas(); }),
        makeCheck('Entropy Heatmap', this.state.overlays.entropy, (v) => { this.state.overlays.entropy = v; this._renderCanvas(); }),
        makeCheck('Wave Propagation Ring', this.state.overlays.wave, (v) => { this.state.overlays.wave = v; this._renderCanvas(); }),
        makeCheck('Gridlines', this.state.overlays.gridlines, (v) => { this.state.overlays.gridlines = v; this._renderCanvas(); }),
        makeCheck('State IDs', this.state.overlays.labels, (v) => { this.state.overlays.labels = v; this._renderCanvas(); }),
        makeCheck('2×2 Seamless Peek', this.state.overlays.seamlessPeek, (v) => { this.state.overlays.seamlessPeek = v; this._renderCanvas(); })
      )
    );

    const raceCard = el(
      'div',
      { class: 'wfc-card' },
      el('h3', { class: 'wfc-card-title', text: 'Quick Comparison' }),
      el('p', {
        style: { margin: 0, fontSize: '0.76rem', color: 'var(--wfc-muted)' },
        text: 'Try the exact same seed in Greedy Scanline (this post’s original loop) vs True WFC to see dead-ends vs ripple propagation.'
      }),
      el(
        'div',
        { class: 'wfc-row' },
        el('button', {
          type: 'button',
          class: 'wfc-btn wfc-btn-sm',
          text: 'Run Greedy Scanline',
          onClick: () => {
            this.state.solverMode = 'greedy';
            this.solverSelect.value = 'greedy';
            this._restartSolver({ autoRun: true });
            this._syncCodeView();
          }
        }),
        el('button', {
          type: 'button',
          class: 'wfc-btn wfc-btn-sm wfc-btn-primary',
          text: 'Run True WFC',
          onClick: () => {
            this.state.solverMode = 'wfc';
            this.solverSelect.value = 'wfc';
            this._restartSolver({ autoRun: true });
            this._syncCodeView();
          }
        }),
        el('button', {
          type: 'button',
          class: 'wfc-btn wfc-btn-sm',
          text: 'Run WFC + Backtrack',
          onClick: () => {
            this.state.solverMode = 'wfc-backtrack';
            this.solverSelect.value = 'wfc-backtrack';
            this._restartSolver({ autoRun: true });
            this._syncCodeView();
          }
        })
      )
    );

    inner.append(gridCard, rulesCard, overlayCard, raceCard);
  }

  // ---------------------------------------------------------------------------
  // Tab 2: Tiles / Upload / Presets / Pixel Painter
  // ---------------------------------------------------------------------------
  _buildTilesPanel() {
    const inner = this.panelInners.tiles;
    inner.replaceChildren();

    // Presets
    const presetList = this.state.mode === 'tiled' ? TILED_PRESETS : OVERLAPPING_PRESETS;
    const presetGrid = el('div', { class: 'wfc-preset-grid' });
    for (const p of presetList) {
      presetGrid.appendChild(
        el(
          'button',
          {
            type: 'button',
            class: 'wfc-preset-btn',
            'aria-pressed': String(this.state.presetId === p.id),
            onClick: () => this._initPreset(this.state.mode, p.id, { autoRun: true })
          },
          el('strong', { text: p.label }),
          el('span', { text: p.description })
        )
      );
    }
    inner.appendChild(el('div', { class: 'wfc-card' }, el('h3', { class: 'wfc-card-title', text: 'Built-in Presets' }), presetGrid));

    // Upload Dropzone
    const fileInput = el('input', {
      type: 'file',
      class: 'wfc-sr-only',
      multiple: true,
      accept: 'image/*,.json,application/json',
      onChange: (e) => {
        if (e.target.files?.length) this._handleFiles(Array.from(e.target.files));
        e.target.value = '';
      }
    });

    const atlasInput = el('input', {
      type: 'file',
      class: 'wfc-sr-only',
      accept: 'image/*',
      onChange: async (e) => {
        const f = e.target.files?.[0];
        if (f) {
          const url = await readFileAsDataUrl(f);
          this._openAtlasDialog(url);
        }
        e.target.value = '';
      }
    });

    const dropzone = el(
      'div',
      { class: 'wfc-dropzone' },
      el('strong', {
        text: this.state.mode === 'tiled'
          ? 'Drop tile PNG/SVG/JPG files or a .json rulepack'
          : 'Drop any image / pixel art sample (or .json rulepack)'
      }),
      el('p', {
        text: this.state.mode === 'tiled'
          ? 'Edges are auto-detected from boundary pixels — click any socket chip below to override.'
          : 'Automatically downscaled and color-quantized so extracted N×N patterns stay fast.'
      }),
      el(
        'div',
        { class: 'wfc-row', style: { justifyContent: 'center' } },
        el('button', { type: 'button', class: 'wfc-btn wfc-btn-primary wfc-btn-sm', text: 'Choose Files', onClick: () => fileInput.click() }),
        this.state.mode === 'tiled'
          ? el('button', { type: 'button', class: 'wfc-btn wfc-btn-sm', text: 'Slice Sprite Sheet', onClick: () => atlasInput.click() })
          : null,
        el('button', {
          type: 'button',
          class: 'wfc-btn wfc-btn-sm',
          text: this.state.mode === 'tiled' ? 'Draw Tile' : 'Edit Sample Pixels',
          onClick: () => this._openPainterDialog(this.state.mode === 'tiled' ? 'tile' : 'sample')
        })
      ),
      fileInput,
      atlasInput
    );

    dropzone.addEventListener('dragover', (e) => { e.preventDefault(); dropzone.classList.add('is-dragover'); });
    dropzone.addEventListener('dragleave', () => dropzone.classList.remove('is-dragover'));
    dropzone.addEventListener('drop', (e) => {
      e.preventDefault();
      dropzone.classList.remove('is-dragover');
      if (e.dataTransfer?.files?.length) this._handleFiles(Array.from(e.dataTransfer.files));
    });

    inner.appendChild(dropzone);

    if (this.state.mode === 'tiled') {
      // Auto-socket tuning bar
      const tolRange = el('input', {
        type: 'range', min: '8', max: '100', value: String(this.state.autoSocketTolerance),
        onInput: (e) => { this.state.autoSocketTolerance = Number(e.target.value); }
      });
      const redetectBtn = el('button', {
        type: 'button', class: 'wfc-btn wfc-btn-sm', text: 'Auto-Detect Sockets',
        onClick: () => this._autoDetectCurrentTiles()
      });

      const tileGrid = el('div', { class: 'wfc-tile-grid' });
      for (const tile of this.state.tiles) {
        tileGrid.appendChild(this._makeTileCard(tile));
      }

      inner.appendChild(
        el(
          'div',
          { class: 'wfc-card' },
          el('h3', { class: 'wfc-card-title' }, `Active Tiles (${this.state.tiles.filter((t) => t.enabled !== false).length}/${this.state.tiles.length})`, redetectBtn),
          el('label', { class: 'wfc-row', style: { fontSize: '0.74rem', color: 'var(--wfc-muted)' } }, 'Edge color tolerance', tolRange),
          this.state.lastSocketWarning ? el('div', { class: 'wfc-toast is-warn', text: this.state.lastSocketWarning }) : null,
          tileGrid
        )
      );
    } else {
      // Overlapping Sample Quantizer + Extracted Patterns
      const sampleImgUrl = renderSampleToDataUrl(this.state.sample.grid, this.state.sample.palette, 8);
      const qSizeRange = el('input', {
        type: 'range', min: '6', max: '26', value: String(this.state.quantizeSize),
        onInput: (e) => { this.state.quantizeSize = Number(e.target.value); this._requantizeUploaded(); }
      });
      const qColRange = el('input', {
        type: 'range', min: '2', max: '14', value: String(this.state.quantizeColors),
        onInput: (e) => { this.state.quantizeColors = Number(e.target.value); this._requantizeUploaded(); }
      });
      const qNearCheck = el('input', {
        type: 'checkbox', checked: this.state.quantizeNearest,
        onChange: (e) => { this.state.quantizeNearest = e.target.checked; this._requantizeUploaded(); }
      });

      const compare = el(
        'div',
        { class: 'wfc-sample-compare' },
        this.state.uploadedSampleUrl
          ? el('div', { class: 'wfc-sample-box' }, el('span', { text: 'Original Upload' }), el('img', { src: this.state.uploadedSampleUrl, alt: 'Uploaded source sample' }))
          : null,
        el('div', { class: 'wfc-sample-box' }, el('span', { text: `Sample (${this.state.sample.grid[0].length}×${this.state.sample.grid.length}, ${this.state.sample.palette.length} colors)` }), el('img', { src: sampleImgUrl, alt: 'Quantized sample image' })),
        this.state.uploadedSampleImg
          ? el(
              'div',
              { class: 'wfc-field' },
              el('label', { text: `Sample max edge: ${this.state.quantizeSize}px` }),
              qSizeRange,
              el('label', { text: `Palette colors: ${this.state.quantizeColors}` }),
              qColRange,
              el('label', { class: 'wfc-check' }, qNearCheck, el('span', { text: 'Nearest-neighbor (pixel art)' }))
            )
          : null
      );

      const patGrid = el('div', { class: 'wfc-pattern-grid' });
      const showCount = Math.min(this.model?.stateCount || 0, 64);
      for (let i = 0; i < showCount; i++) {
        const meta = this.model.meta[i];
        const pc = el('canvas', { width: 36, height: 36 });
        const pCtx = pc.getContext('2d');
        const ps = 36 / meta.n;
        for (let py = 0; py < meta.n; py++) {
          for (let px = 0; px < meta.n; px++) {
            pCtx.fillStyle = this.model.palette[meta.pattern[py * meta.n + px]] || '#000';
            pCtx.fillRect(px * ps, py * ps, Math.ceil(ps), Math.ceil(ps));
          }
        }
        patGrid.appendChild(el('div', { class: 'wfc-pattern-chip' }, pc, el('span', { text: `P${i} ×${meta.count}` })));
      }

      inner.appendChild(
        el('div', { class: 'wfc-card' }, el('h3', { class: 'wfc-card-title', text: 'Source Sample' }), compare),
        el(
          'div',
          { class: 'wfc-card' },
          el('h3', { class: 'wfc-card-title', text: `Extracted ${this.state.overlapN}×${this.state.overlapN} Patterns (${this.model?.stateCount || 0} total)` }),
          patGrid
        )
      );
    }
  }

  _makeTileCard(tile) {
    const cycleSocket = (dirKey) => {
      const pool = Array.from(new Set(this.state.tiles.flatMap((t) => [t.edges.N, t.edges.E, t.edges.S, t.edges.W])));
      if (!pool.includes('0')) pool.unshift('0');
      if (!pool.includes('1')) pool.push('1');
      const cur = String(tile.edges[dirKey]);
      const next = pool[(pool.indexOf(cur) + 1) % pool.length];
      tile.edges[dirKey] = next;
      this._recompileAndRestart({ autoRun: true });
      this._buildTilesPanel();
    };

    const mkSock = (dirKey) => {
      const val = String(tile.edges[dirKey]);
      return el('button', {
        type: 'button',
        class: 'wfc-sock-btn',
        title: `${dirKey} socket = ${val} (click to cycle, right-click to type custom label)`,
        style: { background: getSocketColor(val) },
        text: val.slice(0, 3),
        onClick: () => cycleSocket(dirKey),
        onContextmenu: (e) => {
          e.preventDefault();
          const custom = prompt(`Set ${dirKey} socket label for ${tile.name}:`, val);
          if (custom !== null && custom.trim()) {
            tile.edges[dirKey] = custom.trim();
            this._recompileAndRestart({ autoRun: true });
            this._buildTilesPanel();
          }
        }
      });
    };

    const enabledCb = el('input', {
      type: 'checkbox',
      checked: tile.enabled !== false,
      title: 'Enable / disable tile',
      onChange: (e) => {
        tile.enabled = e.target.checked;
        this._recompileAndRestart({ autoRun: true });
        this._buildTilesPanel();
      }
    });

    const delBtn = this.state.tiles.length > 1
      ? el('button', {
          type: 'button',
          class: 'wfc-btn wfc-btn-sm wfc-btn-danger',
          title: 'Remove tile',
          text: '×',
          onClick: () => {
            this.state.tiles = this.state.tiles.filter((t) => t.id !== tile.id);
            this._recompileAndRestart({ autoRun: true });
            this._buildTilesPanel();
          }
        })
      : null;

    const wInput = el('input', {
      type: 'number',
      class: 'wfc-input',
      min: '0.1',
      max: '20',
      step: '0.5',
      value: String(tile.weight ?? 1),
      style: { width: '58px', padding: '0.15rem 0.3rem', fontSize: '0.72rem' },
      'aria-label': `Weight for ${tile.name}`,
      onChange: (e) => {
        tile.weight = Math.max(0.1, Number(e.target.value) || 1);
        this._recompileAndRestart({ autoRun: true });
      }
    });

    const symSel = el(
      'select',
      {
        class: 'wfc-select',
        style: { padding: '0.15rem 0.3rem', fontSize: '0.7rem' },
        'aria-label': `Symmetry for ${tile.name}`,
        onChange: (e) => {
          tile.symmetry = e.target.value;
          this._recompileAndRestart({ autoRun: true });
          this._buildTilesPanel();
        }
      },
      ...SYMMETRY_LABELS.map(([v, label]) => el('option', { value: v, text: label }))
    );
    symSel.value = tile.symmetry || 'none';

    return el(
      'div',
      { class: `wfc-tile-card${tile.enabled === false ? ' is-disabled' : ''}` },
      el('div', { class: 'wfc-tile-head' }, el('label', { style: { display: 'inline-flex', alignItems: 'center', gap: '4px', minWidth: 0 } }, enabledCb, el('span', { text: tile.name, title: tile.name })), delBtn),
      el(
        'div',
        { class: 'wfc-tile-socket-box' },
        el('span'), mkSock('N'), el('span'),
        mkSock('W'), el('img', { src: tile.imageSrc, alt: tile.name }), mkSock('E'),
        el('span'), mkSock('S'), el('span')
      ),
      el('div', { class: 'wfc-row', style: { gap: '0.25rem', justifyContent: 'space-between' } }, el('span', { style: { fontSize: '0.7rem', color: 'var(--wfc-muted)' }, text: 'Wt' }), wInput, symSel)
    );
  }

  async _handleFiles(files) {
    try {
      const jsonFile = files.find((f) => f.name.toLowerCase().endsWith('.json'));
      if (jsonFile) {
        const text = await readFileAsText(jsonFile);
        const pack = JSON.parse(text);
        await this._importRulepack(pack);
        return;
      }
      const images = files.filter((f) => f.type.startsWith('image/'));
      if (images.length === 0) {
        this._toast('Please drop PNG/JPG/WebP/SVG images or a WFC .json rulepack.', 'warn');
        return;
      }

      if (this.state.mode === 'overlapping') {
        const url = await readFileAsDataUrl(images[0]);
        const img = await loadImageElement(url);
        this.state.uploadedSampleImg = img;
        this.state.uploadedSampleUrl = url;
        this._requantizeUploaded();
        this._toast(`Loaded "${images[0].name}" as Overlapping sample.`);
      } else {
        const loaded = [];
        for (const f of images.slice(0, 48)) {
          loaded.push({ name: f.name.replace(/\.[^.]+$/, ''), src: await readFileAsDataUrl(f) });
        }
        const processed = await imagesToTileCanvases(loaded, 64);
        const { results, socketCount, noisyWarning } = autoDetectSockets(
          processed.map((p) => p.canvas),
          {
            sampleDepth: this.state.autoSocketDepth,
            bins: this.state.autoSocketBins,
            tolerance: this.state.autoSocketTolerance
          }
        );
        this.state.presetId = 'custom';
        this.state.closedSocket = null;
        this.state.pinnedCells = {};
        this.state.tiles = processed.map((p, i) => ({
          id: `u_${i}_${p.name.replace(/[^a-zA-Z0-9_-]/g, '_').slice(0, 16)}`,
          name: p.name.slice(0, 18),
          edges: results[i].edges,
          weight: 1,
          symmetry: 'none',
          enabled: true,
          colorHint: results[i].colorHint,
          imageSrc: p.src,
          tileType: 'image'
        }));
        this.state.lastSocketWarning = noisyWarning
          ? `Detected ${socketCount} unique sockets — raise color tolerance or click chips to simplify.`
          : '';
        await this._preloadTileImages(this.state.tiles);
        this._recompileAndRestart({ autoRun: true });
        this._buildTilesPanel();
        this._toast(`Imported ${this.state.tiles.length} tile(s) with ${socketCount} auto-detected socket(s).`);
      }
    } catch (err) {
      this._toast(`Upload error: ${err.message}`, 'error');
    }
  }

  async _autoDetectCurrentTiles() {
    if (this.state.mode !== 'tiled' || this.state.tiles.length === 0) return;
    const processed = await imagesToTileCanvases(
      this.state.tiles.map((t) => ({ name: t.name, src: t.imageSrc })),
      64
    );
    const { results, socketCount, noisyWarning } = autoDetectSockets(
      processed.map((p) => p.canvas),
      { sampleDepth: this.state.autoSocketDepth, bins: this.state.autoSocketBins, tolerance: this.state.autoSocketTolerance }
    );
    this.state.tiles.forEach((t, i) => {
      t.edges = results[i].edges;
      t.colorHint = results[i].colorHint;
    });
    this.state.closedSocket = null;
    this.state.lastSocketWarning = noisyWarning ? `Detected ${socketCount} sockets — try increasing tolerance or clicking chips.` : '';
    this._recompileAndRestart({ autoRun: true });
    this._buildTilesPanel();
    this._toast(`Re-detected ${socketCount} sockets (tolerance ${this.state.autoSocketTolerance}).`);
  }

  _requantizeUploaded() {
    if (!this.state.uploadedSampleImg) return;
    const q = quantizeImageToSample(this.state.uploadedSampleImg, {
      sampleSize: this.state.quantizeSize,
      maxColors: this.state.quantizeColors,
      nearest: this.state.quantizeNearest
    });
    this.state.sample = { grid: q.grid, palette: q.palette };
    this._recompileAndRestart({ autoRun: true });
    this._buildTilesPanel();
  }

  async _importRulepack(pack) {
    if (!pack || (pack.mode !== 'tiled' && pack.mode !== 'overlapping')) {
      throw new Error('Invalid rulepack JSON schema.');
    }
    this.state.mode = pack.mode;
    this.state.width = Math.max(4, Math.min(48, Number(pack.grid?.width) || 14));
    this.state.height = Math.max(4, Math.min(36, Number(pack.grid?.height) || 10));
    this.state.seed = normalizeSeed(pack.seed ?? this.state.seed);
    this.seedInput.value = String(this.state.seed);
    this.state.periodicOutput = Boolean(pack.periodicOutput);
    this.state.pinnedCells = {};

    if (pack.mode === 'tiled') {
      if (!Array.isArray(pack.tiles) || pack.tiles.length === 0) throw new Error('Rulepack has no tiles.');
      this.state.closedBorders = Boolean(pack.closedBorders);
      this.state.closedSocket = pack.closedSocket ?? null;
      this.state.tiles = pack.tiles.slice(0, 80).map((t, i) => ({
        id: String(t.id || `imp_${i}`),
        name: String(t.name || `Tile ${i}`),
        edges: { N: String(t.edges?.N ?? '0'), E: String(t.edges?.E ?? '0'), S: String(t.edges?.S ?? '0'), W: String(t.edges?.W ?? '0') },
        weight: Math.max(0.05, Number(t.weight) || 1),
        symmetry: t.symmetry || 'none',
        enabled: t.enabled !== false,
        colorHint: typeof t.colorHint === 'string' ? t.colorHint : '#64748b',
        imageSrc: typeof t.imageSrc === 'string' && (t.imageSrc.startsWith('data:image/') || t.imageSrc.startsWith('./') || t.imageSrc.startsWith('/')) ? t.imageSrc : '',
        tileType: 'image'
      }));
      await this._preloadTileImages(this.state.tiles);
    } else {
      if (!Array.isArray(pack.sampleGrid) || !Array.isArray(pack.palette)) throw new Error('Missing sampleGrid/palette.');
      this.state.overlapN = Math.max(2, Math.min(4, Number(pack.overlapN) || 3));
      this.state.symmetry = Number(pack.symmetry) || 8;
      this.state.periodicInput = pack.periodicInput !== false;
      this.state.groundConstraint = Boolean(pack.groundConstraint);
      this.state.uploadedSampleImg = null;
      this.state.uploadedSampleUrl = null;
      this.state.sample = { grid: pack.sampleGrid, palette: pack.palette };
    }
    this._refreshPresetDropdown();
    this._recompileAndRestart({ autoRun: true });
    this._buildControlsPanel();
    this._buildTilesPanel();
    this._toast('Imported WFC rulepack JSON.');
  }

  // ---------------------------------------------------------------------------
  // Tab 3: Logic Inspector (Cell Math + Reasons + Trace + Adjacency Matrix)
  // ---------------------------------------------------------------------------
  _buildLogicPanel() {
    const inner = this.panelInners.logic;
    inner.replaceChildren();

    this.cellCard = el('div', { class: 'wfc-card' }, el('h3', { class: 'wfc-card-title', text: 'Cell Inspector' }), el('p', { text: 'Click any cell on the grid to inspect its Shannon entropy, candidate probabilities, and elimination causes.', style: { margin: 0, fontSize: '0.78rem', color: 'var(--wfc-muted)' } }));
    this.traceList = el('div', { class: 'wfc-trace-list' });
    this.traceCard = el('div', { class: 'wfc-card' }, el('h3', { class: 'wfc-card-title', text: 'Propagation Trace (click to jump)' }), this.traceList);

    this.matrixDirSel = el(
      'select',
      {
        class: 'wfc-select',
        style: { padding: '0.18rem 0.35rem', fontSize: '0.72rem' },
        'aria-label': 'Adjacency matrix direction',
        onChange: (e) => { this.state.matrixDir = Number(e.target.value); this._renderMatrix(); }
      },
      el('option', { value: '0', text: 'Dir: North (A above B)' }),
      el('option', { value: '1', text: 'Dir: East (A left of B)' }),
      el('option', { value: '2', text: 'Dir: South (A below B)' }),
      el('option', { value: '3', text: 'Dir: West (A right of B)' })
    );
    this.matrixDirSel.value = String(this.state.matrixDir);

    this.matrixCanvas = el('canvas', { class: 'wfc-matrix-canvas', width: 200, height: 200 });
    this.seamText = el('div', { class: 'wfc-mono', style: { fontSize: '0.72rem', color: 'var(--wfc-muted)' }, text: 'Hover a cell in the matrix' });
    this.seamA = el('canvas', { width: 48, height: 48 });
    this.seamB = el('canvas', { width: 48, height: 48 });
    const seamWrap = el(
      'div',
      { class: 'wfc-seam-preview' },
      this.seamText,
      el('div', { class: 'wfc-seam-pair' }, this.seamA, this.seamB)
    );

    this.matrixCanvas.addEventListener('pointermove', (e) => this._onMatrixHover(e));
    this.matrixCard = el(
      'div',
      { class: 'wfc-card' },
      el('h3', { class: 'wfc-card-title' }, 'Adjacency Matrix', this.matrixDirSel),
      el('div', { class: 'wfc-matrix-wrap' }, this.matrixCanvas, seamWrap)
    );

    inner.append(this.cellCard, this.traceCard, this.matrixCard);
  }

  _renderLogicPanel() {
    if (!this.solver || !this.model) return;
    // Update Cell Inspector
    this.cellCard.replaceChildren(el('h3', { class: 'wfc-card-title', text: 'Cell Inspector' }));
    const c = this.state.selectedCell;
    if (c < 0) {
      this.cellCard.appendChild(el('p', { text: 'Click any cell on the canvas to inspect its entropy math, remaining candidates, and why other states were eliminated.', style: { margin: 0, fontSize: '0.78rem', color: 'var(--wfc-muted)' } }));
    } else {
      const info = this.solver.explainCell(c);
      this.cellCard.appendChild(
        el(
          'div',
          { class: 'wfc-row' },
          el('strong', { class: 'wfc-mono', text: `Cell (${info.x}, ${info.y})` }),
          el('span', { class: 'wfc-mono', style: { fontSize: '0.74rem', color: 'var(--wfc-accent)' }, text: info.state.toUpperCase() }),
          el('span', { class: 'wfc-mono', style: { fontSize: '0.74rem', color: 'var(--wfc-muted)' }, text: `${info.aliveCount} / ${this.model.stateCount} alive` })
        ),
        el('div', {
          class: 'wfc-formula',
          text: `H = ln(${info.sumW.toFixed(2)}) - (${info.sumWLogW.toFixed(2)} / ${Math.max(0.01, info.sumW).toFixed(2)}) = ${info.entropy.toFixed(4)} nats`
        })
      );

      if (info.alive.length > 0) {
        const candList = el('div', { class: 'wfc-cand-list' });
        for (const a of info.alive.slice(0, 18)) {
          candList.appendChild(
            el(
              'div',
              { class: 'wfc-cand-row' },
              el('span', { text: a.label, title: a.label, style: { overflow: 'hidden', textOverflow: 'ellipsis', whiteSpace: 'nowrap' } }),
              el('div', { class: 'wfc-bar-bg' }, el('div', { class: 'wfc-bar-fill', style: { width: `${Math.round(a.prob * 100)}%` } })),
              el('span', { class: 'wfc-mono', text: `${(a.prob * 100).toFixed(0)}%` })
            )
          );
        }
        this.cellCard.appendChild(el('strong', { style: { fontSize: '0.74rem' }, text: 'Remaining Candidates' }), candList);
      }

      if (info.eliminated.length > 0) {
        const rList = el('div', { class: 'wfc-reason-list' });
        for (const e of info.eliminated.slice(0, 24)) {
          rList.appendChild(el('div', { style: { fontSize: '0.72rem', color: 'var(--wfc-muted)' } }, el('strong', { text: `${e.label}: ` }), e.reason));
        }
        if (info.eliminated.length > 24) {
          rList.appendChild(el('div', { style: { fontSize: '0.7rem', color: 'var(--wfc-muted)' }, text: `…and ${info.eliminated.length - 24} more eliminated states.` }));
        }
        this.cellCard.appendChild(el('strong', { style: { fontSize: '0.74rem' }, text: 'Elimination Reasons' }), rList);
      }
    }

    // Update Trace Log
    this.traceList.replaceChildren();
    const trace = this.solver.trace || [];
    for (let i = trace.length - 1; i >= Math.max(0, trace.length - 50); i--) {
      const item = trace[i];
      const cls = `wfc-trace-item${item.kind === 'contradiction' ? ' is-contradiction' : item.kind === 'backtrack' ? ' is-backtrack' : ''}`;
      this.traceList.appendChild(
        el('button', {
          type: 'button',
          class: cls,
          text: `#${item.step} ${item.msg}`,
          onClick: () => {
            this._pause();
            this.state.scrubIndex = item.historyIndex;
            if (item.cell >= 0) this.state.selectedCell = item.cell;
            this._afterSolverTick();
          }
        })
      );
    }
  }

  _renderMatrix() {
    if (!this.model || !this.matrixCanvas) return;
    const n = Math.min(this.model.stateCount, 80);
    const cell = Math.max(2, Math.floor(200 / Math.max(1, n)));
    const size = n * cell;
    this.matrixCanvas.width = size;
    this.matrixCanvas.height = size;
    const ctx = this.matrixCanvas.getContext('2d');
    ctx.fillStyle = '#0f172a';
    ctx.fillRect(0, 0, size, size);

    const compat = this.model.compat[this.state.matrixDir];
    for (let a = 0; a < n; a++) {
      for (let b = 0; b < n; b++) {
        const ok = (compat[a][b >>> 5] & (1 << (b & 31))) !== 0;
        ctx.fillStyle = ok ? '#38bdf8' : '#1e293b';
        ctx.fillRect(b * cell, a * cell, Math.max(1, cell - (cell > 4 ? 1 : 0)), Math.max(1, cell - (cell > 4 ? 1 : 0)));
      }
    }
  }

  _drawStateThumb(ctx, stateIdx, size) {
    ctx.clearRect(0, 0, size, size);
    ctx.imageSmoothingEnabled = false;
    const meta = this.model.meta[stateIdx];
    if (!meta) return;
    if (this.model.mode === 'overlapping') {
      const ps = size / meta.n;
      for (let y = 0; y < meta.n; y++) {
        for (let x = 0; x < meta.n; x++) {
          ctx.fillStyle = this.model.palette[meta.pattern[y * meta.n + x]] || '#000';
          ctx.fillRect(x * ps, y * ps, Math.ceil(ps), Math.ceil(ps));
        }
      }
    } else {
      const img = this.imageMap.get(meta.baseId);
      if (img) drawTransformedImage(ctx, img, 0, 0, size, meta.rot, meta.flipH);
    }
  }

  _onMatrixHover(ev) {
    if (!this.model) return;
    const n = Math.min(this.model.stateCount, 80);
    const rect = this.matrixCanvas.getBoundingClientRect();
    const b = Math.floor(((ev.clientX - rect.left) / rect.width) * n);
    const a = Math.floor(((ev.clientY - rect.top) / rect.height) * n);
    if (a < 0 || b < 0 || a >= n || b >= n) return;
    const ok = (this.model.compat[this.state.matrixDir][a][b >>> 5] & (1 << (b & 31))) !== 0;
    this.seamText.textContent = `${this.model.labels[a]} + ${DIR_LONG[this.state.matrixDir]} ${this.model.labels[b]} → ${ok ? '✓ COMPATIBLE' : '✕ BLOCKED'}`;
    this._drawStateThumb(this.seamA.getContext('2d'), a, 48);
    this._drawStateThumb(this.seamB.getContext('2d'), b, 48);
  }

  // ---------------------------------------------------------------------------
  // Tab 4: Batch Variation Gallery (Web Worker)
  // ---------------------------------------------------------------------------
  _buildGalleryPanel() {
    const inner = this.panelInners.gallery;
    inner.replaceChildren();

    this.galProgress = el('progress', { class: 'wfc-progress', max: '100', value: '0', hidden: true });
    this.galCountLabel = el('span', { class: 'wfc-mono', style: { fontSize: '0.74rem', color: 'var(--wfc-muted)' }, text: '0 variations' });
    this.galGrid = el('div', { class: 'wfc-gallery-grid' });

    const filterSel = el(
      'select',
      {
        class: 'wfc-select',
        style: { padding: '0.2rem 0.4rem', fontSize: '0.74rem' },
        'aria-label': 'Filter gallery variations',
        onChange: (e) => { this.state.galleryFilter = e.target.value; this._renderGallery(); }
      },
      el('option', { value: 'all', text: 'All' }),
      el('option', { value: 'pinned', text: 'Pinned only' })
    );

    inner.append(
      el(
        'div',
        { class: 'wfc-card' },
        el('h3', { class: 'wfc-card-title' }, 'Batch Variation Generator', this.galCountLabel),
        el('p', { style: { margin: 0, fontSize: '0.76rem', color: 'var(--wfc-muted)' }, text: 'Generates multiple independent seeds in a background Web Worker so the UI stays responsive. Click any thumbnail to load it onto the stage.' }),
        el(
          'div',
          { class: 'wfc-row' },
          el('button', { type: 'button', class: 'wfc-btn wfc-btn-primary wfc-btn-sm', text: 'Generate 4', onClick: () => this._runBatch(4) }),
          el('button', { type: 'button', class: 'wfc-btn wfc-btn-sm', text: 'Generate 8', onClick: () => this._runBatch(8) }),
          el('button', { type: 'button', class: 'wfc-btn wfc-btn-sm', text: 'Generate 12', onClick: () => this._runBatch(12) }),
          filterSel,
          el('button', { type: 'button', class: 'wfc-btn wfc-btn-sm', text: 'Download ZIP', onClick: () => this._exportGalleryZip() }),
          el('button', { type: 'button', class: 'wfc-btn wfc-btn-sm wfc-btn-danger', text: 'Clear', onClick: () => { this.gallery = []; this._renderGallery(); } })
        ),
        this.galProgress
      ),
      this.galGrid
    );
  }

  _runBatch(count) {
    if (!this.model) return;
    const seeds = Array.from({ length: count }, () => randomSeed());
    const solverOptions = {
      solverMode: this.state.solverMode,
      heuristic: this.state.heuristic,
      periodicOutput: this.state.periodicOutput,
      closedBorders: this.state.closedBorders,
      groundConstraint: this.state.groundConstraint,
      maxRestarts: this.state.maxRestarts,
      maxBacktracks: this.state.maxBacktracks,
      pinnedCells: this.state.pinnedCells
    };
    const w = this.state.width;
    const h = this.state.height;
    const snapModel = this.model;
    const baseLen = this.gallery.length;
    this.galProgress.hidden = false;
    this.galProgress.value = 0;

    // Strip non-cloneable properties before posting to worker (imageSrc strings are fine)
    const addResult = (res) => {
      const thumbPx = snapModel.mode === 'overlapping' ? 6 : 16;
      const thumbCanvas = renderGridToCanvas(snapModel, res.collapsed, w, h, thumbPx, this.imageMap, { background: '#ffffff' });
      this.gallery.push({
        id: `${Date.now()}_${Math.random()}`,
        seed: res.seed,
        status: res.status,
        steps: res.steps,
        restarts: res.restarts,
        backtracks: res.backtracks,
        collapsed: res.collapsed,
        thumbUrl: thumbCanvas.toDataURL('image/png'),
        pinned: false,
        width: w,
        height: h,
        modelRef: snapModel
      });
      this.galProgress.value = Math.round(((res.index + 1) / count) * 100);
      this._renderGallery();
    };

    try {
      if (!this.worker) {
        this.worker = new Worker(`${this.wfcBase}wfc-worker.js`, { type: 'module' });
      } else {
        this.worker.postMessage({ type: 'cancel' });
      }
      this.worker.onmessage = (ev) => {
        const msg = ev.data;
        if (msg.type === 'result') addResult(msg);
        else if (msg.type === 'done') {
          this.galProgress.hidden = true;
          this._toast(`Generated ${this.gallery.length - baseLen} variation(s) in Web Worker.`);
        }
      };
      this.worker.onerror = () => {
        this._runBatchFallback(snapModel, w, h, solverOptions, seeds, addResult);
      };
      this.worker.postMessage({ type: 'batch', model: snapModel, width: w, height: h, solverOptions, seeds });
    } catch (_) {
      this._runBatchFallback(snapModel, w, h, solverOptions, seeds, addResult);
    }
  }

  _runBatchFallback(model, w, h, solverOptions, seeds, addResult) {
    let i = 0;
    const step = () => {
      if (i >= seeds.length) {
        this.galProgress.hidden = true;
        return;
      }
      const s = new WFCSolver(model, w, h, { ...solverOptions, seed: seeds[i], recordTrace: false });
      const status = s.runToEnd(20000);
      addResult({ index: i, seed: s.seed, status, steps: s.steps, restarts: s.restarts, backtracks: s.backtracks, collapsed: s.collapsed });
      i++;
      setTimeout(step, 10);
    };
    step();
  }

  _renderGallery() {
    const items = this.state.galleryFilter === 'pinned' ? this.gallery.filter((g) => g.pinned) : this.gallery;
    this.galCountLabel.textContent = `${items.length} / ${this.gallery.length} shown`;
    this.galGrid.replaceChildren();
    for (const item of items) {
      this.galGrid.appendChild(
        el(
          'div',
          { class: `wfc-gal-card${item.pinned ? ' is-pinned' : ''}` },
          el('img', {
            class: 'wfc-gal-thumb',
            src: item.thumbUrl,
            alt: `Seed ${item.seed} (${item.status})`,
            title: 'Click to load this seed onto the main stage',
            onClick: () => {
              this.state.seed = item.seed;
              this.seedInput.value = String(item.seed);
              this._restartSolver({ autoRun: false });
              this.solver.runToEnd(20000);
              this._afterSolverTick();
              this._toast(`Loaded variation seed ${item.seed}.`);
            }
          }),
          el(
            'div',
            { class: 'wfc-gal-meta' },
            el('div', { class: 'wfc-mono', text: `#${item.seed} · ${item.status === 'solved' ? '✓' : '!'}` }),
            el(
              'div',
              { class: 'wfc-gal-actions' },
              el('button', {
                type: 'button',
                class: `wfc-btn wfc-btn-sm${item.pinned ? ' wfc-btn-active' : ''}`,
                text: item.pinned ? '★' : '☆',
                title: 'Pin favorite',
                onClick: () => { item.pinned = !item.pinned; this._renderGallery(); }
              }),
              el('button', {
                type: 'button',
                class: 'wfc-btn wfc-btn-sm',
                text: 'PNG',
                onClick: async () => {
                  const c = renderGridToCanvas(item.modelRef, item.collapsed, item.width, item.height, item.modelRef.mode === 'overlapping' ? 16 : 64, this.imageMap, { background: '#ffffff' });
                  triggerDownload(await canvasToBlob(c, 'image/png'), `wfc-seed-${item.seed}.png`);
                }
              }),
              el('button', {
                type: 'button',
                class: 'wfc-btn wfc-btn-sm wfc-btn-danger',
                text: '×',
                onClick: () => { this.gallery = this.gallery.filter((g) => g.id !== item.id); this._renderGallery(); }
              })
            )
          )
        )
      );
    }
  }

  async _exportGalleryZip() {
    const items = this.state.galleryFilter === 'pinned' ? this.gallery.filter((g) => g.pinned) : this.gallery;
    if (items.length === 0) {
      this._toast('Generate variations first (or clear the Pinned filter).', 'warn');
      return;
    }
    const cellPx = this.model.mode === 'overlapping' ? 16 : 64;
    const blob = await buildBatchZip(this.model, items, this.state.width, this.state.height, cellPx, this.imageMap, {
      solverMode: this.state.solverMode,
      periodicOutput: this.state.periodicOutput,
      closedBorders: this.state.closedBorders
    });
    triggerDownload(blob, `wfc-batch-${items.length}-variations.zip`);
    this._toast(`Downloaded ZIP with ${items.length} variations + manifest.json.`);
  }

  // ---------------------------------------------------------------------------
  // Tab 5: Export & Synced C# SkiaSharp Code
  // ---------------------------------------------------------------------------
  _buildExportPanel() {
    const inner = this.panelInners.export;
    inner.replaceChildren();

    const scaleSel = el(
      'select',
      { class: 'wfc-select', onChange: (e) => { this.state.exportScale = Number(e.target.value); } },
      el('option', { value: '1', text: '1×' }),
      el('option', { value: '2', text: '2×' }),
      el('option', { value: '4', text: '4×' })
    );
    scaleSel.value = String(this.state.exportScale);

    const bgSel = el(
      'select',
      { class: 'wfc-select', onChange: (e) => { this.state.exportBg = e.target.value; } },
      el('option', { value: '#ffffff', text: 'White' }),
      el('option', { value: '#0f172a', text: 'Slate Dark' }),
      el('option', { value: 'transparent', text: 'Transparent' })
    );
    bgSel.value = this.state.exportBg;

    const webmSupported = canRecordWebM();
    this.exportStatus = el('div', { class: 'wfc-toast', hidden: true });

    const btn = (label, fn, extra = {}) => el('button', { type: 'button', class: 'wfc-btn wfc-btn-sm', text: label, onClick: fn, ...extra });

    const exportCard = el(
      'div',
      { class: 'wfc-card' },
      el('h3', { class: 'wfc-card-title', text: 'Download Outputs' }),
      el(
        'div',
        { class: 'wfc-row' },
        el('div', { class: 'wfc-field' }, el('label', { text: 'Export Scale' }), scaleSel),
        el('div', { class: 'wfc-field' }, el('label', { text: 'Background' }), bgSel)
      ),
      el(
        'div',
        { class: 'wfc-export-grid' },
        btn('PNG Image ↓', () => this._exportPng({ seamless2x2: false }), { class: 'wfc-btn wfc-btn-primary wfc-btn-sm' }),
        btn('2×2 Seamless PNG ↓', () => this._exportPng({ seamless2x2: true })),
        btn('WebP Image ↓', () => this._exportRaster('image/webp', 'webp')),
        btn('JPEG Image ↓', () => this._exportRaster('image/jpeg', 'jpg')),
        btn('Vector SVG ↓', () => this._exportSvg()),
        btn('Animated GIF ↓', () => this._exportGif()),
        btn(webmSupported ? 'WebM Video ↓' : 'WebM (Unsupported)', () => this._exportWebM(), { disabled: !webmSupported }),
        btn('Sprite Atlas + JSON ↓', () => this._exportAtlas()),
        btn('Rulepack JSON ↓', () => this._exportRulepack()),
        btn('Full C# Asset Kit ZIP ↓', () => this._exportAssetKit())
      ),
      this.exportStatus
    );

    this.codePre = el('pre', { class: 'wfc-code-box' });
    const codeCard = el(
      'div',
      { class: 'wfc-card' },
      el(
        'h3',
        { class: 'wfc-card-title' },
        'Synced C# / SkiaSharp Code',
        el(
          'div',
          { class: 'wfc-row', style: { gap: '0.3rem' } },
          btn('Copy', () => {
            navigator.clipboard?.writeText(this.codePre.textContent || '');
            this._toast('C# SkiaSharp code copied to clipboard.');
          }),
          btn('Download .cs', () => {
            triggerDownload(new Blob([this.codePre.textContent || ''], { type: 'text/plain;charset=utf-8' }), 'Program.cs');
          })
        )
      ),
      this.codePre
    );

    inner.append(exportCard, codeCard);
    this._syncCodeView();
  }

  _syncCodeView() {
    if (!this.codePre || !this.model) return;
    this.codePre.textContent = generateCSharpCode(this.state, this.model);
  }

  _currentCollapsed() {
    const snap = this._activeSnapshot();
    return snap ? snap.collapsed : this.solver.collapsed;
  }

  async _exportPng({ seamless2x2 = false }) {
    const basePx = this.model.mode === 'overlapping' ? 16 : 64;
    const cellPx = Math.min(128, basePx * (this.state.exportScale || 1));
    const c = renderGridToCanvas(this.model, this._currentCollapsed(), this.state.width, this.state.height, cellPx, this.imageMap, {
      background: this.state.exportBg,
      seamless2x2
    });
    const blob = await canvasToBlob(c, 'image/png');
    triggerDownload(blob, `wfc-${this.state.mode}-${this.state.seed}${seamless2x2 ? '-2x2' : ''}.png`);
  }

  async _exportRaster(mime, ext) {
    const basePx = this.model.mode === 'overlapping' ? 16 : 64;
    const cellPx = Math.min(128, basePx * (this.state.exportScale || 1));
    const bg = mime === 'image/jpeg' && this.state.exportBg === 'transparent' ? '#ffffff' : this.state.exportBg;
    const c = renderGridToCanvas(this.model, this._currentCollapsed(), this.state.width, this.state.height, cellPx, this.imageMap, { background: bg });
    triggerDownload(await canvasToBlob(c, mime, 0.92), `wfc-${this.state.mode}-${this.state.seed}.${ext}`);
  }

  _exportSvg() {
    const basePx = this.model.mode === 'overlapping' ? 16 : 64;
    const svg = buildSvgExport(this.model, this._currentCollapsed(), this.state.width, this.state.height, basePx, this.tileSourceMap, {
      background: this.state.exportBg
    });
    triggerDownload(new Blob([svg], { type: 'image/svg+xml;charset=utf-8' }), `wfc-${this.state.mode}-${this.state.seed}.svg`);
  }

  async _exportGif() {
    if (!this.solver?.history?.length) {
      this._toast('Run at least one step to capture collapse animation.', 'warn');
      return;
    }
    this._toast('Encoding animated GIF89a…');
    try {
      const bytes = await exportAnimatedGifFromHistory(this.model, this.solver.history, this.state.width, this.state.height, this.imageMap, {
        maxFrames: 45,
        maxEdgePx: 360,
        delayCs: 6
      });
      triggerDownload(new Blob([bytes], { type: 'image/gif' }), `wfc-collapse-${this.state.seed}.gif`);
      this._toast('Animated GIF downloaded.');
    } catch (err) {
      this._toast(`GIF export error: ${err.message}`, 'error');
    }
  }

  async _exportWebM() {
    if (!this.solver?.history?.length) {
      this._toast('Run at least one step to record collapse animation.', 'warn');
      return;
    }
    this._toast('Recording collapse WebM video…');
    try {
      const blob = await exportWebMFromHistory(this.model, this.solver.history, this.state.width, this.state.height, this.imageMap);
      triggerDownload(blob, `wfc-collapse-${this.state.seed}.webm`);
      this._toast('WebM video downloaded.');
    } catch (err) {
      this._toast(`WebM export error: ${err.message}`, 'error');
    }
  }

  async _exportAtlas() {
    const { canvas, atlasJson } = buildSpriteAtlas(this.model, this.imageMap, 48);
    triggerDownload(await canvasToBlob(canvas, 'image/png'), `wfc-atlas-${this.state.presetId}.png`);
    triggerDownload(new Blob([atlasJson], { type: 'application/json' }), `wfc-atlas-${this.state.presetId}.json`);
    this._toast('Sprite sheet PNG + atlas JSON downloaded.');
  }

  _exportRulepack() {
    const json = serializeRulepack(this.state);
    triggerDownload(new Blob([json], { type: 'application/json' }), `wfc-rulepack-${this.state.presetId}.json`);
    this._toast('Portable rulepack JSON downloaded (drop it back in to restore!).');
  }

  async _exportAssetKit() {
    this._toast('Building SkiaSharp asset kit ZIP…');
    const code = generateCSharpCode(this.state, this.model);
    const rules = serializeRulepack(this.state);
    const blob = await buildAssetKitZip(this.state, this.model, this._currentCollapsed(), this.imageMap, code, rules);
    triggerDownload(blob, `wfc-skiasharp-kit-${this.state.seed}.zip`);
    this._toast('Full C# SkiaSharp kit ZIP downloaded.');
  }

  // ---------------------------------------------------------------------------
  // Native <dialog> Modals: Pixel Painter & Sprite Sheet Atlas Slicer
  // ---------------------------------------------------------------------------
  _createDialogs() {
    // 1. Pixel Painter Dialog
    this.painterCanvas = el('canvas', { class: 'wfc-painter-canvas', width: 288, height: 288 });
    this.painterColor = '#facc15';
    this.painterTool = 'brush';
    this.painterMirrorX = false;
    this.painterMirrorY = false;
    this.painterTarget = 'tile';
    this.painterUndo = [];
    this.painterGrid = [];

    const swatchRow = el('div', { class: 'wfc-swatches' });
    PAINTER_PALETTE.forEach((hex) => {
      swatchRow.appendChild(
        el('button', {
          type: 'button',
          class: 'wfc-swatch',
          style: { background: hex },
          'aria-label': `Color ${hex}`,
          'aria-pressed': String(hex === this.painterColor),
          onClick: () => {
            this.painterColor = hex;
            this.painterTool = 'brush';
            swatchRow.querySelectorAll('.wfc-swatch').forEach((s, i) => s.setAttribute('aria-pressed', String(PAINTER_PALETTE[i] === hex)));
          }
        })
      );
    });

    const colorPicker = el('input', {
      type: 'color',
      value: this.painterColor,
      'aria-label': 'Custom brush color',
      onInput: (e) => { this.painterColor = e.target.value; this.painterTool = 'brush'; }
    });

    this.painterApplyBtn = el('button', {
      type: 'button',
      class: 'wfc-btn wfc-btn-primary',
      text: 'Apply',
      onClick: () => this._commitPainter()
    });

    this.painterTitle = el('h3', { text: 'Pixel Painter' });
    this.painterDialog = el(
      'dialog',
      { class: 'wfc-dialog' },
      el('div', { class: 'wfc-dialog-head' }, this.painterTitle, el('button', { type: 'button', class: 'wfc-btn wfc-btn-sm', text: 'Close', onClick: () => this.painterDialog.close() })),
      el(
        'div',
        { class: 'wfc-dialog-body' },
        el(
          'div',
          { class: 'wfc-row' },
          el('button', { type: 'button', class: 'wfc-btn wfc-btn-sm', text: 'Brush', onClick: () => { this.painterTool = 'brush'; } }),
          el('button', { type: 'button', class: 'wfc-btn wfc-btn-sm', text: 'Fill', onClick: () => { this.painterTool = 'fill'; } }),
          el('button', { type: 'button', class: 'wfc-btn wfc-btn-sm', text: 'Undo', onClick: () => { if (this.painterUndo.length) { this.painterGrid = this.painterUndo.pop(); this._drawPainter(); } } }),
          el('label', { class: 'wfc-check' }, el('input', { type: 'checkbox', onChange: (e) => { this.painterMirrorX = e.target.checked; } }), el('span', { text: 'Mirror X' })),
          el('label', { class: 'wfc-check' }, el('input', { type: 'checkbox', onChange: (e) => { this.painterMirrorY = e.target.checked; } }), el('span', { text: 'Mirror Y' })),
          colorPicker
        ),
        swatchRow,
        el('div', { style: { display: 'flex', justifyContent: 'center' } }, this.painterCanvas),
        el('div', { class: 'wfc-row', style: { justifyContent: 'flex-end' } }, el('button', { type: 'button', class: 'wfc-btn', text: 'Cancel', onClick: () => this.painterDialog.close() }), this.painterApplyBtn)
      )
    );

    let drawing = false;
    const paintAt = (ev) => {
      const h = this.painterGrid.length;
      const w = h > 0 ? this.painterGrid[0].length : 0;
      const rect = this.painterCanvas.getBoundingClientRect();
      const x = Math.floor(((ev.clientX - rect.left) / rect.width) * w);
      const y = Math.floor(((ev.clientY - rect.top) / rect.height) * h);
      if (x < 0 || y < 0 || x >= w || y >= h) return;

      if (this.painterTool === 'fill') {
        const target = this.painterGrid[y][x];
        if (target === this.painterColor) return;
        const stack = [[x, y]];
        while (stack.length) {
          const [cx, cy] = stack.pop();
          if (cx < 0 || cy < 0 || cx >= w || cy >= h || this.painterGrid[cy][cx] !== target) continue;
          this.painterGrid[cy][cx] = this.painterColor;
          stack.push([cx + 1, cy], [cx - 1, cy], [cx, cy + 1], [cx, cy - 1]);
        }
      } else {
        const pts = [[x, y]];
        if (this.painterMirrorX) pts.push([w - 1 - x, y]);
        if (this.painterMirrorY) pts.push([x, h - 1 - y]);
        if (this.painterMirrorX && this.painterMirrorY) pts.push([w - 1 - x, h - 1 - y]);
        for (const [px, py] of pts) this.painterGrid[py][px] = this.painterColor;
      }
      this._drawPainter();
    };

    this.painterCanvas.addEventListener('pointerdown', (e) => {
      this.painterUndo.push(this.painterGrid.map((r) => r.slice()));
      if (this.painterUndo.length > 20) this.painterUndo.shift();
      drawing = true;
      paintAt(e);
    });
    this.painterCanvas.addEventListener('pointermove', (e) => { if (drawing && this.painterTool !== 'fill') paintAt(e); });
    window.addEventListener('pointerup', () => { drawing = false; });

    // 2. Atlas Slicer Dialog
    this.atlasPreview = el('canvas', { class: 'wfc-painter-canvas', width: 320, height: 240 });
    this.atlasW = el('input', { type: 'number', class: 'wfc-input', value: '32', min: '8', max: '256', onInput: () => this._drawAtlasPreview() });
    this.atlasH = el('input', { type: 'number', class: 'wfc-input', value: '32', min: '8', max: '256', onInput: () => this._drawAtlasPreview() });
    this.atlasMargin = el('input', { type: 'number', class: 'wfc-input', value: '0', min: '0', max: '64', onInput: () => this._drawAtlasPreview() });
    this.atlasSpace = el('input', { type: 'number', class: 'wfc-input', value: '0', min: '0', max: '32', onInput: () => this._drawAtlasPreview() });
    this.atlasInfo = el('div', { class: 'wfc-mono', style: { fontSize: '0.74rem', color: 'var(--wfc-muted)' } });

    this.atlasDialog = el(
      'dialog',
      { class: 'wfc-dialog' },
      el('div', { class: 'wfc-dialog-head' }, el('h3', { text: 'Slice Sprite Sheet / Tile Atlas' }), el('button', { type: 'button', class: 'wfc-btn wfc-btn-sm', text: 'Close', onClick: () => this.atlasDialog.close() })),
      el(
        'div',
        { class: 'wfc-dialog-body' },
        el(
          'div',
          { class: 'wfc-row' },
          el('div', { class: 'wfc-field' }, el('label', { text: 'Tile W' }), this.atlasW),
          el('div', { class: 'wfc-field' }, el('label', { text: 'Tile H' }), this.atlasH),
          el('div', { class: 'wfc-field' }, el('label', { text: 'Margin' }), this.atlasMargin),
          el('div', { class: 'wfc-field' }, el('label', { text: 'Spacing' }), this.atlasSpace)
        ),
        this.atlasInfo,
        el('div', { style: { display: 'flex', justifyContent: 'center' } }, this.atlasPreview),
        el('div', { class: 'wfc-row', style: { justifyContent: 'flex-end' } }, el('button', { type: 'button', class: 'wfc-btn', text: 'Cancel', onClick: () => this.atlasDialog.close() }), el('button', { type: 'button', class: 'wfc-btn wfc-btn-primary', text: 'Extract & Auto-Detect Sockets', onClick: () => this._commitAtlasSlice() }))
      )
    );

    this.root.append(this.painterDialog, this.atlasDialog);
  }

  _openPainterDialog(target) {
    this.painterTarget = target;
    this.painterUndo = [];
    if (target === 'sample') {
      this.painterTitle.textContent = 'Edit Overlapping Sample Pixels';
      this.painterApplyBtn.textContent = 'Apply Sample to WFC';
      this.painterGrid = this.state.sample.grid.map((r) => r.map((idx) => this.state.sample.palette[idx] || '#000000'));
    } else {
      this.painterTitle.textContent = 'Draw Custom Tile (8×8)';
      this.painterApplyBtn.textContent = 'Add Tile to Set';
      this.painterGrid = Array.from({ length: 8 }, () => Array.from({ length: 8 }, () => '#ffffff'));
    }
    this._drawPainter();
    this.painterDialog.showModal();
  }

  _drawPainter() {
    const h = this.painterGrid.length;
    const w = h > 0 ? this.painterGrid[0].length : 0;
    const px = Math.max(12, Math.floor(320 / Math.max(w, h)));
    this.painterCanvas.width = w * px;
    this.painterCanvas.height = h * px;
    const ctx = this.painterCanvas.getContext('2d');
    for (let y = 0; y < h; y++) {
      for (let x = 0; x < w; x++) {
        ctx.fillStyle = this.painterGrid[y][x];
        ctx.fillRect(x * px, y * px, px, px);
        ctx.strokeStyle = 'rgba(100,116,139,0.28)';
        ctx.strokeRect(x * px + 0.5, y * px + 0.5, px - 1, px - 1);
      }
    }
  }

  async _commitPainter() {
    const h = this.painterGrid.length;
    const w = h > 0 ? this.painterGrid[0].length : 0;
    if (this.painterTarget === 'sample') {
      const palette = [];
      const map = new Map();
      const grid = this.painterGrid.map((row) =>
        row.map((hex) => {
          if (!map.has(hex)) { map.set(hex, palette.length); palette.push(hex); }
          return map.get(hex);
        })
      );
      this.state.uploadedSampleImg = null;
      this.state.uploadedSampleUrl = null;
      this.state.sample = { grid, palette };
      this.painterDialog.close();
      this._recompileAndRestart({ autoRun: true });
      this._buildTilesPanel();
      this._toast('Updated sample pixels and re-extracted patterns.');
      return;
    }

    const c = document.createElement('canvas');
    c.width = 64;
    c.height = 64;
    const ctx = c.getContext('2d');
    const sx = 64 / w;
    const sy = 64 / h;
    for (let y = 0; y < h; y++) {
      for (let x = 0; x < w; x++) {
        ctx.fillStyle = this.painterGrid[y][x];
        ctx.fillRect(x * sx, y * sy, Math.ceil(sx), Math.ceil(sy));
      }
    }
    const id = `drawn_${Date.now()}`;
    const src = c.toDataURL('image/png');
    const newTile = {
      id,
      name: `Custom ${this.state.tiles.length + 1}`,
      edges: { N: '0', E: '0', S: '0', W: '0' },
      weight: 2,
      symmetry: 'rotations',
      enabled: true,
      colorHint: '#eab308',
      imageSrc: src,
      tileType: 'image'
    };
    this.state.tiles.push(newTile);
    await this._preloadTileImages([newTile]);
    this.painterDialog.close();
    await this._autoDetectCurrentTiles();
  }

  async _openAtlasDialog(url) {
    this.atlasSourceImg = await loadImageElement(url);
    const w = this.atlasSourceImg.naturalWidth;
    const h = this.atlasSourceImg.naturalHeight;
    const guess = Math.max(8, Math.min(64, Math.floor(Math.min(w, h) / 4)));
    this.atlasW.value = String(guess);
    this.atlasH.value = String(guess);
    this._drawAtlasPreview();
    this.atlasDialog.showModal();
  }

  _drawAtlasPreview() {
    if (!this.atlasSourceImg) return;
    const img = this.atlasSourceImg;
    const tw = Math.max(4, Number(this.atlasW.value) || 32);
    const th = Math.max(4, Number(this.atlasH.value) || 32);
    const m = Math.max(0, Number(this.atlasMargin.value) || 0);
    const s = Math.max(0, Number(this.atlasSpace.value) || 0);
    const scale = Math.min(1, 460 / img.naturalWidth, 320 / img.naturalHeight);
    this.atlasPreview.width = Math.max(100, Math.round(img.naturalWidth * scale));
    this.atlasPreview.height = Math.max(100, Math.round(img.naturalHeight * scale));
    const ctx = this.atlasPreview.getContext('2d');
    ctx.drawImage(img, 0, 0, this.atlasPreview.width, this.atlasPreview.height);

    const cols = Math.floor((img.naturalWidth - m * 2 + s) / (tw + s));
    const rows = Math.floor((img.naturalHeight - m * 2 + s) / (th + s));
    ctx.strokeStyle = '#ef4444';
    ctx.lineWidth = 1.5;
    for (let r = 0; r < rows; r++) {
      for (let c = 0; c < cols; c++) {
        const sx = (m + c * (tw + s)) * scale;
        const sy = (m + r * (th + s)) * scale;
        ctx.strokeRect(sx, sy, tw * scale, th * scale);
      }
    }
    this.atlasInfo.textContent = `Sheet: ${img.naturalWidth}×${img.naturalHeight}px → ${Math.max(0, cols)}×${Math.max(0, rows)} grid (${Math.max(0, cols * rows)} cells, empty/dupes skipped)`;
  }

  async _commitAtlasSlice() {
    if (!this.atlasSourceImg) return;
    const { canvases, names } = sliceSpriteSheet(this.atlasSourceImg, {
      tileW: Number(this.atlasW.value) || 32,
      tileH: Number(this.atlasH.value) || 32,
      margin: Number(this.atlasMargin.value) || 0,
      spacing: Number(this.atlasSpace.value) || 0,
      skipEmpty: true,
      dedupe: true
    });
    if (canvases.length === 0) {
      this._toast('No non-empty tiles found with those slice settings.', 'warn');
      return;
    }
    const { results, socketCount } = autoDetectSockets(canvases, { tolerance: this.state.autoSocketTolerance });
    this.state.tiles = canvases.map((cv, i) => ({
      id: `atlas_${i}_${names[i]}`,
      name: names[i],
      edges: results[i].edges,
      weight: 1,
      symmetry: 'none',
      enabled: true,
      colorHint: results[i].colorHint,
      imageSrc: cv.toDataURL('image/png'),
      tileType: 'image'
    }));
    this.state.presetId = 'atlas';
    this.state.closedSocket = null;
    this.state.pinnedCells = {};
    await this._preloadTileImages(this.state.tiles);
    this.atlasDialog.close();
    this._recompileAndRestart({ autoRun: true });
    this._buildTilesPanel();
    this._toast(`Sliced ${canvases.length} unique tiles with ${socketCount} auto-detected sockets.`);
  }

  _toast(msg, kind = 'info') {
    if (!this.toastEl) return;
    this.toastEl.textContent = msg;
    this.toastEl.className = `wfc-toast${kind === 'error' ? ' is-error' : kind === 'warn' ? ' is-warn' : ''}`;
    this.toastEl.hidden = false;
    clearTimeout(this._toastTimer);
    this._toastTimer = setTimeout(() => { this.toastEl.hidden = true; }, 4800);
  }
}

// Auto-mount all studio containers on page
for (const root of document.querySelectorAll('[data-wfc-studio]')) {
  new WfcStudioApp(root);
}
