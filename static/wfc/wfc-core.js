// Pure DOM-free Wave Function Collapse core engine.
// Supports:
//   - Simple Tiled model (socket/edge matching with D4 rotations & reflections)
//   - Overlapping model (N×N pattern extraction with D4 dihedral symmetry)
//   - Solvers: 'wfc' (AC-4 + Shannon entropy + restart), 'wfc-backtrack' (undo delta stack), 'greedy' (original post scanline)

import { createRng, normalizeSeed } from './wfc-rng.js';

export const DIR_N = 0;
export const DIR_E = 1;
export const DIR_S = 2;
export const DIR_W = 3;

export const DIR_NAMES = ['N', 'E', 'S', 'W'];
export const DIR_LONG = ['North', 'East', 'South', 'West'];
export const DIR_DX = [0, 1, 0, -1];
export const DIR_DY = [-1, 0, 1, 0];
export const DIR_OPP = [DIR_S, DIR_W, DIR_N, DIR_E];

// Reason codes stored in elimSource array
const REASON_NONE = -1;
const REASON_BORDER = -2;
const REASON_GROUND = -3;
const REASON_PIN = -4;
const REASON_COLLAPSE = -5;
const REASON_BACKTRACK = -6;
// Non-negative values encode (sourceCell << 2) | dirFromSourceToTarget

function popcount32(x) {
  x = x - ((x >>> 1) & 0x55555555);
  x = (x & 0x33333333) + ((x >>> 2) & 0x33333333);
  return (((x + (x >>> 4)) & 0x0f0f0f0f) * 0x01010101) >>> 24;
}

function normalizeEdgeTokens(edge) {
  if (Array.isArray(edge)) return edge.map((t) => String(t));
  return [String(edge ?? '0')];
}

function reverseTokens(tokens) {
  if (tokens.length <= 1) return tokens.slice();
  return tokens.slice().reverse();
}

function tokensEqual(a, b) {
  if (a.length !== b.length) return false;
  for (let i = 0; i < a.length; i++) {
    if (a[i] !== b[i]) return false;
  }
  return true;
}

function edgeKey(tokens) {
  return tokens.join('\x1f');
}

// World-axis canonical edge orientation:
//   N, S read Left -> Right
//   E, W read Top  -> Bottom
function transformEdges(edges, rotCW, flipH) {
  let n = normalizeEdgeTokens(edges.N);
  let e = normalizeEdgeTokens(edges.E);
  let s = normalizeEdgeTokens(edges.S);
  let w = normalizeEdgeTokens(edges.W);

  if (flipH) {
    const oldE = e;
    e = w;
    w = oldE;
    n = reverseTokens(n);
    s = reverseTokens(s);
  }
  for (let r = 0; r < (rotCW & 3); r++) {
    const nextN = reverseTokens(w);
    const nextE = n;
    const nextS = reverseTokens(e);
    const nextW = s;
    n = nextN;
    e = nextE;
    s = nextS;
    w = nextW;
  }
  return { N: n, E: e, S: s, W: w };
}

function getTransformList(symmetry) {
  switch (symmetry) {
    case 'X':
    case 'none':
    case 1:
      return [{ rot: 0, flipH: false }];
    case 'I':
    case 2:
      return [
        { rot: 0, flipH: false },
        { rot: 1, flipH: false }
      ];
    case 'reflect':
    case 'flipH':
      return [
        { rot: 0, flipH: false },
        { rot: 0, flipH: true }
      ];
    case 'L':
    case 'T':
    case 'rotations':
    case 4:
      return [
        { rot: 0, flipH: false },
        { rot: 1, flipH: false },
        { rot: 2, flipH: false },
        { rot: 3, flipH: false }
      ];
    case 'all8':
    case 'D4':
    case 8:
      return [
        { rot: 0, flipH: false },
        { rot: 1, flipH: false },
        { rot: 2, flipH: false },
        { rot: 3, flipH: false },
        { rot: 0, flipH: true },
        { rot: 1, flipH: true },
        { rot: 2, flipH: true },
        { rot: 3, flipH: true }
      ];
    default:
      return [{ rot: 0, flipH: false }];
  }
}

export function compileTiledModel(tiles, options = {}) {
  const closedSocket = options.closedSocket !== undefined ? String(options.closedSocket) : null;
  const asymmetricSuffix = Boolean(options.asymmetricSockets);
  const states = [];

  for (const tile of tiles) {
    if (tile.enabled === false) continue;
    const baseWeight = Math.max(0.0001, Number(tile.weight ?? 1));
    const transforms = getTransformList(tile.symmetry || 'none');
    const seen = new Set();
    const variants = [];

    for (const tf of transforms) {
      const edges = transformEdges(tile.edges, tf.rot, tf.flipH);
      const sig = `${edgeKey(edges.N)}|${edgeKey(edges.E)}|${edgeKey(edges.S)}|${edgeKey(edges.W)}`;
      if (seen.has(sig)) continue;
      seen.add(sig);
      variants.push({ tf, edges });
    }

    const perVariantWeight = baseWeight / (options.preserveTotalWeight ? variants.length : 1);
    for (const v of variants) {
      const label =
        variants.length > 1 && (v.tf.rot !== 0 || v.tf.flipH)
          ? `${tile.name}${v.tf.flipH ? '↔' : ''}${v.tf.rot ? `↻${v.tf.rot * 90}°` : ''}`
          : tile.name;
      states.push({
        baseId: tile.id,
        name: label,
        baseName: tile.name,
        weight: perVariantWeight,
        edges: v.edges,
        rot: v.tf.rot,
        flipH: v.tf.flipH,
        isGround: Boolean(tile.isGround),
        isEmpty: Boolean(tile.isEmpty),
        isBorderSafe: tile.isBorderSafe,
        colorHint: tile.colorHint || '#64748b',
        imageSrc: tile.imageSrc || null,
        tileType: tile.tileType || 'image',
        drawKey: tile.drawKey || tile.id
      });
    }
  }

  const stateCount = states.length;
  const words = Math.max(1, Math.ceil(stateCount / 32));
  const weights = new Float64Array(stateCount);
  const labels = new Array(stateCount);
  const compat = [
    Array.from({ length: stateCount }, () => new Uint32Array(words)),
    Array.from({ length: stateCount }, () => new Uint32Array(words)),
    Array.from({ length: stateCount }, () => new Uint32Array(words)),
    Array.from({ length: stateCount }, () => new Uint32Array(words))
  ];
  const compatLists = [
    Array.from({ length: stateCount }, () => []),
    Array.from({ length: stateCount }, () => []),
    Array.from({ length: stateCount }, () => []),
    Array.from({ length: stateCount }, () => [])
  ];

  function matchesEdge(tokA, tokB) {
    if (!asymmetricSuffix) return tokensEqual(tokA, tokB);
    // Optional flipped-suffix convention: "a" <-> "af" (or symmetrical "s" <-> "s")
    if (tokA.length !== tokB.length) return false;
    for (let i = 0; i < tokA.length; i++) {
      const a = tokA[i];
      const b = tokB[i];
      if (a === b && !a.endsWith('f')) continue;
      if (a + 'f' === b || b + 'f' === a) continue;
      return false;
    }
    return true;
  }

  for (let i = 0; i < stateCount; i++) {
    weights[i] = states[i].weight;
    labels[i] = states[i].name;
  }

  for (let i = 0; i < stateCount; i++) {
    const a = states[i].edges;
    for (let j = 0; j < stateCount; j++) {
      const b = states[j].edges;
      if (matchesEdge(a.N, b.S)) {
        compat[DIR_N][i][j >>> 5] |= 1 << (j & 31);
        compatLists[DIR_N][i].push(j);
      }
      if (matchesEdge(a.E, b.W)) {
        compat[DIR_E][i][j >>> 5] |= 1 << (j & 31);
        compatLists[DIR_E][i].push(j);
      }
      if (matchesEdge(a.S, b.N)) {
        compat[DIR_S][i][j >>> 5] |= 1 << (j & 31);
        compatLists[DIR_S][i].push(j);
      }
      if (matchesEdge(a.W, b.E)) {
        compat[DIR_W][i][j >>> 5] |= 1 << (j & 31);
        compatLists[DIR_W][i].push(j);
      }
    }
  }

  // Determine which states are safe along a closed outer boundary per direction
  const borderMask = [
    new Uint32Array(words),
    new Uint32Array(words),
    new Uint32Array(words),
    new Uint32Array(words)
  ];
  for (let i = 0; i < stateCount; i++) {
    const st = states[i];
    const e = st.edges;
    const dirs = [e.N, e.E, e.S, e.W];
    for (let d = 0; d < 4; d++) {
      const safe =
        st.isBorderSafe !== undefined
          ? Boolean(st.isBorderSafe[d])
          : closedSocket === null
            ? true
            : dirs[d].every((tok) => tok === closedSocket);
      if (safe) borderMask[d][i >>> 5] |= 1 << (i & 31);
    }
  }

  return {
    mode: 'tiled',
    stateCount,
    words,
    weights,
    labels,
    compat,
    compatLists,
    borderMask,
    closedSocket,
    meta: states
  };
}

// Extract N×N pattern matrix from 2D grid of palette indices (Uint8Array / number[][])
function transformPattern(pat, n, rotCW, flipH) {
  let cur = new Uint8Array(n * n);
  for (let y = 0; y < n; y++) {
    for (let x = 0; x < n; x++) {
      const sx = flipH ? n - 1 - x : x;
      cur[y * n + x] = pat[y * n + sx];
    }
  }
  for (let r = 0; r < (rotCW & 3); r++) {
    const next = new Uint8Array(n * n);
    for (let y = 0; y < n; y++) {
      for (let x = 0; x < n; x++) {
        next[x * n + (n - 1 - y)] = cur[y * n + x];
      }
    }
    cur = next;
  }
  return cur;
}

function getSymmetryTransforms(symmetry) {
  const s = Number(symmetry) || 8;
  if (s <= 1) return [{ rot: 0, flipH: false }];
  if (s === 2) {
    return [
      { rot: 0, flipH: false },
      { rot: 0, flipH: true }
    ];
  }
  if (s === 4) {
    return [
      { rot: 0, flipH: false },
      { rot: 1, flipH: false },
      { rot: 2, flipH: false },
      { rot: 3, flipH: false }
    ];
  }
  return getTransformList(8);
}

function patternsAgree(a, b, n, dx, dy) {
  const xmin = dx < 0 ? 0 : dx;
  const xmax = dx < 0 ? dx + n : n;
  const ymin = dy < 0 ? 0 : dy;
  const ymax = dy < 0 ? dy + n : n;
  for (let y = ymin; y < ymax; y++) {
    for (let x = xmin; x < xmax; x++) {
      if (a[y * n + x] !== b[(y - dy) * n + (x - dx)]) return false;
    }
  }
  return true;
}

export function compileOverlappingModel(sampleGrid, palette, options = {}) {
  const n = Math.max(2, Math.min(4, Number(options.N) || 3));
  const symmetry = Number(options.symmetry) || 8;
  const periodicInput = options.periodicInput !== false;
  const maxPatterns = Number(options.maxPatterns) || 600;

  const sh = sampleGrid.length;
  const sw = sh > 0 ? sampleGrid[0].length : 0;
  const limitY = periodicInput ? sh : Math.max(0, sh - n + 1);
  const limitX = periodicInput ? sw : Math.max(0, sw - n + 1);

  const map = new Map();
  const patterns = [];
  const counts = [];
  const transforms = getSymmetryTransforms(symmetry);

  for (let y = 0; y < limitY; y++) {
    for (let x = 0; x < limitX; x++) {
      const base = new Uint8Array(n * n);
      for (let dy = 0; dy < n; dy++) {
        for (let dx = 0; dx < n; dx++) {
          const sy = (y + dy) % sh;
          const sx = (x + dx) % sw;
          base[dy * n + dx] = sampleGrid[sy][sx];
        }
      }
      for (const tf of transforms) {
        const tp = transformPattern(base, n, tf.rot, tf.flipH);
        const key = Array.from(tp).join(',');
        let idx = map.get(key);
        if (idx === undefined) {
          if (patterns.length >= maxPatterns) continue;
          idx = patterns.length;
          map.set(key, idx);
          patterns.push(tp);
          counts.push(1);
        } else {
          counts[idx]++;
        }
      }
    }
  }

  const stateCount = patterns.length;
  const words = Math.max(1, Math.ceil(stateCount / 32));
  const weights = new Float64Array(stateCount);
  const labels = new Array(stateCount);
  const meta = new Array(stateCount);

  // Detect bottom row color indices from sample for optional Ground constraint
  const bottomColors = new Set();
  if (sh > 0) {
    for (let x = 0; x < sw; x++) bottomColors.add(sampleGrid[sh - 1][x]);
  }

  for (let i = 0; i < stateCount; i++) {
    weights[i] = counts[i];
    labels[i] = `P${i}`;
    const cIdx = patterns[i][0];
    const isGround = patterns[i].slice((n - 1) * n).every((v) => bottomColors.has(v));
    meta[i] = {
      id: i,
      name: `P${i}`,
      pattern: patterns[i],
      n,
      count: counts[i],
      weight: counts[i],
      colorIdx: cIdx,
      colorHint: palette[cIdx] || '#64748b',
      isGround
    };
  }

  const compat = [
    Array.from({ length: stateCount }, () => new Uint32Array(words)),
    Array.from({ length: stateCount }, () => new Uint32Array(words)),
    Array.from({ length: stateCount }, () => new Uint32Array(words)),
    Array.from({ length: stateCount }, () => new Uint32Array(words))
  ];
  const compatLists = [
    Array.from({ length: stateCount }, () => []),
    Array.from({ length: stateCount }, () => []),
    Array.from({ length: stateCount }, () => []),
    Array.from({ length: stateCount }, () => [])
  ];

  for (let i = 0; i < stateCount; i++) {
    for (let j = 0; j < stateCount; j++) {
      // N (dx=0, dy=-1)
      if (patternsAgree(patterns[i], patterns[j], n, 0, -1)) {
        compat[DIR_N][i][j >>> 5] |= 1 << (j & 31);
        compatLists[DIR_N][i].push(j);
      }
      // E (dx=1, dy=0)
      if (patternsAgree(patterns[i], patterns[j], n, 1, 0)) {
        compat[DIR_E][i][j >>> 5] |= 1 << (j & 31);
        compatLists[DIR_E][i].push(j);
      }
      // S (dx=0, dy=1)
      if (patternsAgree(patterns[i], patterns[j], n, 0, 1)) {
        compat[DIR_S][i][j >>> 5] |= 1 << (j & 31);
        compatLists[DIR_S][i].push(j);
      }
      // W (dx=-1, dy=0)
      if (patternsAgree(patterns[i], patterns[j], n, -1, 0)) {
        compat[DIR_W][i][j >>> 5] |= 1 << (j & 31);
        compatLists[DIR_W][i].push(j);
      }
    }
  }

  return {
    mode: 'overlapping',
    N: n,
    symmetry,
    periodicInput,
    palette,
    sampleWidth: sw,
    sampleHeight: sh,
    truncated: limitY * limitX * transforms.length > 0 && patterns.length >= maxPatterns,
    stateCount,
    words,
    weights,
    labels,
    compat,
    compatLists,
    borderMask: null,
    meta
  };
}

export class WFCSolver {
  constructor(model, width, height, options = {}) {
    this.model = model;
    this.width = width;
    this.height = height;
    this.cellCount = width * height;
    this.stateCount = model.stateCount;
    this.words = model.words;

    this.solverMode = options.solverMode || 'wfc'; // 'wfc' | 'wfc-backtrack' | 'greedy'
    this.heuristic = options.heuristic || 'entropy'; // 'entropy' | 'scanline' | 'random'
    this.periodicOutput = Boolean(options.periodicOutput);
    this.closedBorders = Boolean(options.closedBorders);
    this.groundConstraint = Boolean(options.groundConstraint);
    this.recordTrace = options.recordTrace !== false;
    this.maxRestarts = options.maxRestarts ?? 25;
    this.maxBacktracks = options.maxBacktracks ?? 400;
    this.maxHistoryFrames = options.maxHistoryFrames ?? 2500;
    this.seed = normalizeSeed(options.seed);
    this.pinnedCells = new Map();
    if (options.pinnedCells) {
      for (const [k, v] of Object.entries(options.pinnedCells)) {
        const ci = Number(k);
        const si = Number(v);
        if (ci >= 0 && ci < this.cellCount && si >= 0 && si < this.stateCount) {
          this.pinnedCells.set(ci, si);
        }
      }
    }

    // Use AC-4 support counters when stateCount fits comfortably in RAM
    this.useAC4 = this.stateCount <= 512 && this.cellCount * this.stateCount * 4 <= 8_000_000;

    this.wLogW = new Float64Array(this.stateCount);
    this.totalWeight = 0;
    this.totalWLogW = 0;
    for (let s = 0; s < this.stateCount; s++) {
      const w = model.weights[s];
      this.wLogW[s] = w > 0 ? w * Math.log(w) : 0;
      this.totalWeight += w;
      this.totalWLogW += this.wLogW[s];
    }

    this.fullMask = new Uint32Array(this.words);
    for (let s = 0; s < this.stateCount; s++) {
      this.fullMask[s >>> 5] |= 1 << (s & 31);
    }

    this._initRun(this.seed, 0);
  }

  _initRun(seed, attempt) {
    this.attempt = attempt;
    this.rng = createRng((seed + Math.imul(attempt, 0x9e3779b1)) >>> 0 || 1);
    this.domain = new Uint32Array(this.cellCount * this.words);
    this.aliveCount = new Int32Array(this.cellCount);
    this.sumW = new Float64Array(this.cellCount);
    this.sumWLogW = new Float64Array(this.cellCount);
    this.collapsed = new Int32Array(this.cellCount).fill(-1);
    this.greedyCursor = 0;
    this.steps = 0;
    this.backtracks = this.backtracks || 0;
    this.restarts = attempt;
    this.contradictionCell = -1;
    this.status = 'running'; // 'running' | 'solved' | 'contradiction'
    this.lastWave = [];
    this.lastCell = -1;
    this.lastEliminated = 0;

    // Reset undo stacks (used by wfc-backtrack)
    this.banLog = [];
    this.decLog = [];
    this.decisions = [];
    this.propQueue = [];
    this.propInQueue = this.useAC4 ? null : new Uint8Array(this.cellCount);
    this.initialContradiction = false;

    if (this.recordTrace) {
      this.elimSource = new Int32Array(this.cellCount * this.stateCount).fill(REASON_NONE);
      this.trace = [];
      this.history = [];
    } else {
      this.elimSource = null;
      this.trace = null;
      this.history = null;
    }

    for (let c = 0; c < this.cellCount; c++) {
      const base = c * this.words;
      for (let w = 0; w < this.words; w++) this.domain[base + w] = this.fullMask[w];
      this.aliveCount[c] = this.stateCount;
      this.sumW[c] = this.totalWeight;
      this.sumWLogW[c] = this.totalWLogW;
    }

    if (this.useAC4) {
      const stride = this.stateCount * 4;
      this.compatible = new Int32Array(this.cellCount * stride);
      const baseCounts = new Int32Array(stride);
      for (let s = 0; s < this.stateCount; s++) {
        for (let d = 0; d < 4; d++) {
          baseCounts[s * 4 + d] = this.model.compatLists[d][s].length;
        }
      }
      for (let c = 0; c < this.cellCount; c++) {
        this.compatible.set(baseCounts, c * stride);
      }
    } else {
      this.compatible = null;
    }

    if (this.stateCount === 0) {
      this.status = 'contradiction';
      this.initialContradiction = true;
      return;
    }

    // Apply initial constraints (closed borders, ground row, pinned cells)
    if (this.solverMode !== 'greedy') {
      if (this.closedBorders && !this.periodicOutput && this.model.borderMask) {
        for (let y = 0; y < this.height; y++) {
          for (let x = 0; x < this.width; x++) {
            const c = y * this.width + x;
            for (let s = 0; s < this.stateCount; s++) {
              const wi = s >>> 5;
              const bit = 1 << (s & 31);
              let blocked = false;
              if (y === 0 && !(this.model.borderMask[DIR_N][wi] & bit)) blocked = true;
              if (x === this.width - 1 && !(this.model.borderMask[DIR_E][wi] & bit)) blocked = true;
              if (y === this.height - 1 && !(this.model.borderMask[DIR_S][wi] & bit)) blocked = true;
              if (x === 0 && !(this.model.borderMask[DIR_W][wi] & bit)) blocked = true;
              if (blocked) this._ban(c, s, REASON_BORDER);
            }
          }
        }
      }

      if (this.groundConstraint && !this.periodicOutput) {
        const hasGround = this.model.meta.some((m) => m.isGround);
        if (hasGround) {
          const lastRow = this.height - 1;
          for (let x = 0; x < this.width; x++) {
            const c = lastRow * this.width + x;
            for (let s = 0; s < this.stateCount; s++) {
              if (!this.model.meta[s].isGround) this._ban(c, s, REASON_GROUND);
            }
          }
        }
      }

      for (const [c, s] of this.pinnedCells.entries()) {
        for (let t = 0; t < this.stateCount; t++) {
          if (t !== s) this._ban(c, t, REASON_PIN);
        }
      }

      const ok = this._propagate();
      if (!ok) {
        this.status = 'contradiction';
        this.initialContradiction = true;
      } else {
        this._syncCollapsed();
      }
    } else {
      for (const [c, s] of this.pinnedCells.entries()) {
        for (let t = 0; t < this.stateCount; t++) {
          if (t !== s) this._ban(c, t, REASON_PIN);
        }
        this.collapsed[c] = s;
      }
    }

    if (this.recordTrace) {
      this._pushHistory('init', -1, -1, []);
    }
  }

  hasState(cell, state) {
    return (this.domain[cell * this.words + (state >>> 5)] & (1 << (state & 31))) !== 0;
  }

  neighbor(cell, dir) {
    const x = cell % this.width;
    const y = (cell - x) / this.width;
    let nx = x + DIR_DX[dir];
    let ny = y + DIR_DY[dir];
    if (this.periodicOutput) {
      nx = (nx + this.width) % this.width;
      ny = (ny + this.height) % this.height;
      return ny * this.width + nx;
    }
    if (nx < 0 || ny < 0 || nx >= this.width || ny >= this.height) return -1;
    return ny * this.width + nx;
  }

  getEntropy(cell) {
    const count = this.aliveCount[cell];
    if (count <= 0) return -1;
    if (count === 1) return 0;
    const sw = this.sumW[cell];
    if (sw <= 0) return 0;
    return Math.max(0, Math.log(sw) - this.sumWLogW[cell] / sw);
  }

  _ban(cell, state, reasonCode) {
    const wi = cell * this.words + (state >>> 5);
    const bit = 1 << (state & 31);
    if ((this.domain[wi] & bit) === 0) return false;
    this.domain[wi] &= ~bit;
    this.aliveCount[cell]--;
    this.sumW[cell] -= this.model.weights[state];
    this.sumWLogW[cell] -= this.wLogW[state];
    if (this.sumW[cell] < 0) this.sumW[cell] = 0;

    if (this.elimSource && this.elimSource[cell * this.stateCount + state] === REASON_NONE) {
      this.elimSource[cell * this.stateCount + state] = reasonCode;
    }

    if (this.solverMode === 'wfc-backtrack') {
      this.banLog.push(cell, state);
    }

    if (this.useAC4) {
      this.propQueue.push(cell, state);
    } else if (this.propInQueue && !this.propInQueue[cell]) {
      this.propInQueue[cell] = 1;
      this.propQueue.push(cell);
    }

    this.lastEliminated++;
    if (this.aliveCount[cell] === 0) {
      this.contradictionCell = cell;
    }
    return true;
  }

  _propagate() {
    const waveSet = this.recordTrace ? new Set() : null;
    if (this.useAC4) {
      let head = 0;
      const sc = this.stateCount;
      const stride = sc * 4;
      const compLists = this.model.compatLists;
      const trackingBacktrack = this.solverMode === 'wfc-backtrack';

      while (head < this.propQueue.length) {
        const cell = this.propQueue[head++];
        const state = this.propQueue[head++];
        for (let d = 0; d < 4; d++) {
          const nb = this.neighbor(cell, d);
          if (nb === -1) continue;
          const opp = DIR_OPP[d];
          const targets = compLists[d][state];
          const reasonCode = (cell << 2) | d;
          for (let k = 0; k < targets.length; k++) {
            const t = targets[k];
            const cIdx = nb * stride + t * 4 + opp;
            this.compatible[cIdx]--;
            if (trackingBacktrack) this.decLog.push(cIdx);
            if (this.compatible[cIdx] === 0 && this.hasState(nb, t)) {
              const banned = this._ban(nb, t, reasonCode);
              if (banned && waveSet) waveSet.add(nb);
              if (this.aliveCount[nb] === 0) {
                this.contradictionCell = nb;
                this.lastWave = waveSet ? Array.from(waveSet) : [];
                this.propQueue.length = 0;
                return false;
              }
            }
          }
        }
      }
      this.propQueue.length = 0;
      this.lastWave = waveSet ? Array.from(waveSet) : [];
      return this.contradictionCell === -1;
    }

    // Fallback bitwise-OR propagation for large stateCounts (> 512)
    const words = this.words;
    const union = new Uint32Array(words);
    while (this.propQueue.length > 0) {
      const cell = this.propQueue.pop();
      this.propInQueue[cell] = 0;
      const base = cell * words;
      for (let d = 0; d < 4; d++) {
        const nb = this.neighbor(cell, d);
        if (nb === -1) continue;
        union.fill(0);
        for (let w = 0; w < words; w++) {
          let bits = this.domain[base + w];
          while (bits !== 0) {
            const lsb = bits & -bits;
            const s = (w << 5) + 31 - Math.clz32(lsb);
            const mask = this.model.compat[d][s];
            for (let k = 0; k < words; k++) union[k] |= mask[k];
            bits ^= lsb;
          }
        }
        const nbBase = nb * words;
        const reasonCode = (cell << 2) | d;
        for (let w = 0; w < words; w++) {
          const dead = this.domain[nbBase + w] & ~union[w];
          if (dead !== 0) {
            let bits = dead;
            while (bits !== 0) {
              const lsb = bits & -bits;
              const t = (w << 5) + 31 - Math.clz32(lsb);
              const banned = this._ban(nb, t, reasonCode);
              if (banned && waveSet) waveSet.add(nb);
              bits ^= lsb;
            }
            if (this.aliveCount[nb] === 0) {
              this.contradictionCell = nb;
              this.lastWave = waveSet ? Array.from(waveSet) : [];
              this.propQueue.length = 0;
              return false;
            }
          }
        }
      }
    }
    this.lastWave = waveSet ? Array.from(waveSet) : [];
    return this.contradictionCell === -1;
  }

  _syncCollapsed() {
    for (let c = 0; c < this.cellCount; c++) {
      if (this.aliveCount[c] === 1 && this.collapsed[c] === -1) {
        this.collapsed[c] = this._firstAlive(c);
      } else if (this.aliveCount[c] > 1) {
        this.collapsed[c] = -1;
      }
    }
  }

  _firstAlive(cell) {
    const base = cell * this.words;
    for (let w = 0; w < this.words; w++) {
      const bits = this.domain[base + w];
      if (bits !== 0) {
        return (w << 5) + 31 - Math.clz32(bits & -bits);
      }
    }
    return -1;
  }

  _selectNextCell() {
    if (this.heuristic === 'scanline') {
      for (let c = 0; c < this.cellCount; c++) {
        if (this.aliveCount[c] > 1) return c;
      }
      return -1;
    }

    if (this.heuristic === 'random') {
      const candidates = [];
      for (let c = 0; c < this.cellCount; c++) {
        if (this.aliveCount[c] > 1) candidates.push(c);
      }
      if (candidates.length === 0) return -1;
      return candidates[this.rng.nextInt(candidates.length)];
    }

    // Default: Minimum Shannon Entropy with tiny deterministic noise
    let bestCell = -1;
    let bestScore = Infinity;
    for (let c = 0; c < this.cellCount; c++) {
      const count = this.aliveCount[c];
      if (count <= 1) continue;
      const noise = 1e-6 * this.rng.next();
      const score = this.getEntropy(c) + noise;
      if (score < bestScore) {
        bestScore = score;
        bestCell = c;
      }
    }
    return bestCell;
  }

  _pickWeightedState(cell) {
    const base = cell * this.words;
    const target = this.rng.next() * this.sumW[cell];
    let acc = 0;
    let last = -1;
    for (let w = 0; w < this.words; w++) {
      let bits = this.domain[base + w];
      while (bits !== 0) {
        const lsb = bits & -bits;
        const s = (w << 5) + 31 - Math.clz32(lsb);
        last = s;
        acc += this.model.weights[s];
        if (acc >= target) return s;
        bits ^= lsb;
      }
    }
    return last;
  }

  _undoTo(banMark, decMark) {
    if (this.useAC4) {
      for (let i = this.decLog.length - 1; i >= decMark; i--) {
        this.compatible[this.decLog[i]]++;
      }
      this.decLog.length = decMark;
    }
    for (let i = this.banLog.length - 2; i >= banMark; i -= 2) {
      const cell = this.banLog[i];
      const state = this.banLog[i + 1];
      const wi = cell * this.words + (state >>> 5);
      const bit = 1 << (state & 31);
      if ((this.domain[wi] & bit) === 0) {
        this.domain[wi] |= bit;
        this.aliveCount[cell]++;
        this.sumW[cell] += this.model.weights[state];
        this.sumWLogW[cell] += this.wLogW[state];
        if (this.elimSource) this.elimSource[cell * this.stateCount + state] = REASON_NONE;
      }
    }
    this.banLog.length = banMark;
    this.propQueue.length = 0;
    this.contradictionCell = -1;
    this._syncCollapsed();
  }

  _pushHistory(kind, cell, chosen, wave) {
    if (!this.history || this.history.length >= this.maxHistoryFrames) return;
    const snap = {
      step: this.steps,
      kind,
      cell,
      chosen,
      attempt: this.attempt,
      backtracks: this.backtracks,
      contradictionCell: this.contradictionCell,
      eliminated: this.lastEliminated,
      wave: wave.slice(0, 64),
      collapsed: this.collapsed.slice(),
      aliveCount: this.aliveCount.slice()
    };
    this.history.push(snap);
    const msg = this._formatTrace(kind, cell, chosen, this.lastEliminated, wave.length);
    this.trace.push({ step: this.steps, historyIndex: this.history.length - 1, kind, cell, chosen, msg });
    if (this.trace.length > 400) this.trace.shift();
  }

  _formatTrace(kind, cell, chosen, elim, waveLen) {
    const pos = cell >= 0 ? `(${cell % this.width},${Math.floor(cell / this.width)})` : '';
    const name = chosen >= 0 ? this.model.labels[chosen] : '';
    switch (kind) {
      case 'init':
        return this.pinnedCells.size || this.closedBorders || this.groundConstraint
          ? `Initialized grid with constraints`
          : `Initialized ${this.width}×${this.height} superposition (${this.stateCount} states)`;
      case 'collapse':
        return `Collapsed ${pos} → ${name}; eliminated ${elim} across ${waveLen} cell(s)`;
      case 'greedy':
        return `Scanline placed ${pos} → ${name}`;
      case 'contradiction':
        return `Contradiction at ${pos} (0 valid states remaining)`;
      case 'backtrack':
        return `Backtracked to ${pos}, banned ${name} (total backtracks: ${this.backtracks})`;
      case 'restart':
        return `Restarted run (attempt ${this.attempt + 1})`;
      default:
        return `${kind} ${pos}`;
    }
  }

  step(allowAutoRecover = true) {
    if (this.status === 'solved') return 'solved';
    if (this.status === 'contradiction') {
      if (allowAutoRecover && !this.initialContradiction && this.solverMode !== 'greedy' && this.attempt < this.maxRestarts) {
        this._initRun(this.seed, this.attempt + 1);
        this._pushHistory('restart', -1, -1, []);
        return 'restart';
      }
      return 'contradiction';
    }

    this.lastEliminated = 0;
    this.lastWave = [];

    if (this.solverMode === 'greedy') {
      return this._stepGreedy();
    }

    const cell = this._selectNextCell();
    if (cell === -1) {
      this._syncCollapsed();
      this.status = 'solved';
      return 'solved';
    }

    const chosen = this._pickWeightedState(cell);
    this.lastCell = cell;
    this.steps++;

    if (this.solverMode === 'wfc-backtrack' && this.useAC4) {
      const banMark = this.banLog.length;
      const decMark = this.decLog.length;
      for (let s = 0; s < this.stateCount; s++) {
        if (s !== chosen && this.hasState(cell, s)) {
          this._ban(cell, s, REASON_COLLAPSE);
        }
      }
      const ok = this._propagate();
      if (ok) {
        this.decisions.push({ cell, chosen, banMark, decMark });
        this._syncCollapsed();
        if (this.recordTrace) this._pushHistory('collapse', cell, chosen, this.lastWave);
        if (this.getCollapsedCount() === this.cellCount) {
          this.status = 'solved';
          return 'solved';
        }
        return 'collapse';
      }

      // Contradiction! Backtrack cleanly.
      this.contradictionCell = this.contradictionCell >= 0 ? this.contradictionCell : cell;
      if (this.recordTrace) this._pushHistory('contradiction', this.contradictionCell, chosen, this.lastWave);
      this._undoTo(banMark, decMark);
      this.backtracks++;

      if (this.backtracks > this.maxBacktracks) {
        this.status = 'contradiction';
        if (allowAutoRecover && this.attempt < this.maxRestarts) {
          this._initRun(this.seed, this.attempt + 1);
          if (this.recordTrace) this._pushHistory('restart', -1, -1, []);
          return 'restart';
        }
        return 'contradiction';
      }

      // Ban failed branch choice at `cell` and propagate
      this._ban(cell, chosen, REASON_BACKTRACK);
      if (this.aliveCount[cell] > 0 && this._propagate()) {
        this._syncCollapsed();
        if (this.recordTrace) this._pushHistory('backtrack', cell, chosen, this.lastWave);
        return 'backtrack';
      }

      // Unwind deeper stack until a valid branch exists
      while (this.decisions.length > 0 && this.backtracks <= this.maxBacktracks) {
        const prev = this.decisions.pop();
        this._undoTo(prev.banMark, prev.decMark);
        this.backtracks++;
        this._ban(prev.cell, prev.chosen, REASON_BACKTRACK);
        if (this.aliveCount[prev.cell] > 0 && this._propagate()) {
          this._syncCollapsed();
          if (this.recordTrace) this._pushHistory('backtrack', prev.cell, prev.chosen, this.lastWave);
          return 'backtrack';
        }
      }

      this.status = 'contradiction';
      return 'contradiction';
    }

    // Standard True WFC (auto-restart on contradiction)
    for (let s = 0; s < this.stateCount; s++) {
      if (s !== chosen && this.hasState(cell, s)) {
        this._ban(cell, s, REASON_COLLAPSE);
      }
    }
    const ok = this._propagate();
    this._syncCollapsed();

    if (!ok) {
      this.status = 'contradiction';
      if (this.recordTrace) this._pushHistory('contradiction', this.contradictionCell, chosen, this.lastWave);
      if (allowAutoRecover && this.attempt < this.maxRestarts) {
        this._initRun(this.seed, this.attempt + 1);
        if (this.recordTrace) this._pushHistory('restart', -1, -1, []);
        return 'restart';
      }
      return 'contradiction';
    }

    if (this.recordTrace) this._pushHistory('collapse', cell, chosen, this.lastWave);
    if (this.getCollapsedCount() === this.cellCount) {
      this.status = 'solved';
      return 'solved';
    }
    return 'collapse';
  }

  // Faithful row-by-row Greedy Scanline matcher mirroring the original blog post's FindEntity()
  _stepGreedy() {
    while (this.greedyCursor < this.cellCount && this.pinnedCells.has(this.greedyCursor)) {
      this.greedyCursor++;
    }
    if (this.greedyCursor >= this.cellCount) {
      this.status = 'solved';
      return 'solved';
    }

    const c = this.greedyCursor++;
    const x = c % this.width;
    const y = (c - x) / this.width;
    this.lastCell = c;
    this.steps++;

    const northCell = y > 0 ? (y - 1) * this.width + x : this.periodicOutput ? (this.height - 1) * this.width + x : -1;
    const westCell = x > 0 ? y * this.width + (x - 1) : this.periodicOutput ? y * this.width + (this.width - 1) : -1;
    const northState = northCell >= 0 ? this.collapsed[northCell] : -1;
    const westState = westCell >= 0 ? this.collapsed[westCell] : -1;

    const candidates = [];
    for (let s = 0; s < this.stateCount; s++) {
      let ok = true;
      let reason = REASON_NONE;
      if (northState >= 0 && (this.model.compat[DIR_S][northState][s >>> 5] & (1 << (s & 31))) === 0) {
        ok = false;
        reason = (northCell << 2) | DIR_S;
      } else if (westState >= 0 && (this.model.compat[DIR_E][westState][s >>> 5] & (1 << (s & 31))) === 0) {
        ok = false;
        reason = (westCell << 2) | DIR_E;
      } else if (this.closedBorders && !this.periodicOutput && this.model.borderMask) {
        const wi = s >>> 5;
        const bit = 1 << (s & 31);
        if (
          (y === 0 && !(this.model.borderMask[DIR_N][wi] & bit)) ||
          (x === 0 && !(this.model.borderMask[DIR_W][wi] & bit)) ||
          (y === this.height - 1 && !(this.model.borderMask[DIR_S][wi] & bit)) ||
          (x === this.width - 1 && !(this.model.borderMask[DIR_E][wi] & bit))
        ) {
          ok = false;
          reason = REASON_BORDER;
        }
      }
      if (ok) candidates.push(s);
      else if (this.elimSource) this.elimSource[c * this.stateCount + s] = reason;
    }

    if (candidates.length === 0) {
      this.aliveCount[c] = 0;
      this.domain.fill(0, c * this.words, (c + 1) * this.words);
      this.contradictionCell = c;
      this.status = 'contradiction';
      if (this.recordTrace) this._pushHistory('contradiction', c, -1, []);
      return 'contradiction';
    }

    this.rng.shuffle(candidates);
    const chosen = candidates[0];
    this.collapsed[c] = chosen;
    this.lastEliminated = this.stateCount - 1;
    const base = c * this.words;
    for (let w = 0; w < this.words; w++) this.domain[base + w] = 0;
    this.domain[base + (chosen >>> 5)] = 1 << (chosen & 31);
    this.aliveCount[c] = 1;
    this.sumW[c] = this.model.weights[chosen];
    this.sumWLogW[c] = this.wLogW[chosen];

    if (this.recordTrace) this._pushHistory('greedy', c, chosen, []);
    if (this.greedyCursor >= this.cellCount) {
      this.status = 'solved';
      return 'solved';
    }
    return 'greedy';
  }

  runToEnd(maxSteps = 20000) {
    let guard = 0;
    while (this.status === 'running' && guard++ < maxSteps) {
      this.step(true);
    }
    return this.status;
  }

  getCollapsedCount() {
    let n = 0;
    for (let c = 0; c < this.cellCount; c++) {
      if (this.collapsed[c] >= 0) n++;
    }
    return n;
  }

  getMinEntropyCell() {
    let best = Infinity;
    let cell = -1;
    for (let c = 0; c < this.cellCount; c++) {
      if (this.aliveCount[c] <= 1) continue;
      const h = this.getEntropy(c);
      if (h < best) {
        best = h;
        cell = c;
      }
    }
    return { cell, entropy: cell >= 0 ? best : 0 };
  }

  explainCell(cell) {
    if (cell < 0 || cell >= this.cellCount) return null;
    const x = cell % this.width;
    const y = (cell - x) / this.width;
    const alive = [];
    const eliminated = [];
    const sw = this.sumW[cell];
    const swlw = this.sumWLogW[cell];
    const entropy = this.getEntropy(cell);

    for (let s = 0; s < this.stateCount; s++) {
      if (this.hasState(cell, s)) {
        const w = this.model.weights[s];
        alive.push({
          state: s,
          label: this.model.labels[s],
          weight: w,
          prob: sw > 0 ? w / sw : 0
        });
      } else {
        const code = this.elimSource ? this.elimSource[cell * this.stateCount + s] : REASON_NONE;
        eliminated.push({
          state: s,
          label: this.model.labels[s],
          reason: this._describeReason(code)
        });
      }
    }
    alive.sort((a, b) => b.prob - a.prob);

    return {
      cell,
      x,
      y,
      state: this.pinnedCells.has(cell)
        ? 'pinned'
        : this.aliveCount[cell] === 0
          ? 'contradiction'
          : this.aliveCount[cell] === 1
            ? 'collapsed'
            : 'superposed',
      collapsedState: this.collapsed[cell],
      aliveCount: this.aliveCount[cell],
      sumW: sw,
      sumWLogW: swlw,
      entropy,
      alive,
      eliminated
    };
  }

  _describeReason(code) {
    if (code === REASON_BORDER) return 'Blocked by closed border rule';
    if (code === REASON_GROUND) return 'Blocked by ground row rule';
    if (code === REASON_PIN) return 'Overridden by pinned tile';
    if (code === REASON_COLLAPSE) return 'Ruled out when this cell collapsed';
    if (code === REASON_BACKTRACK) return 'Pruned after backtrack contradiction';
    if (code < 0) return 'Eliminated during propagation';
    const srcCell = code >> 2;
    const dirFromSrc = code & 3;
    const sx = srcCell % this.width;
    const sy = (srcCell - sx) / this.width;
    const srcState = this.collapsed[srcCell];
    const srcName = srcState >= 0 ? this.model.labels[srcState] : `cell (${sx},${sy})`;
    return `Incompatible with ${DIR_LONG[DIR_OPP[dirFromSrc]]} neighbor (${sx},${sy}) [${srcName}]`;
  }

  getAverageColor(cell, fallback = '#64748b') {
    const alive = this.aliveCount[cell];
    if (alive <= 0) return '#dc2626';
    if (this.collapsed[cell] >= 0) {
      return this.model.meta[this.collapsed[cell]].colorHint || fallback;
    }
    let r = 0, g = 0, b = 0, total = 0;
    const base = cell * this.words;
    for (let w = 0; w < this.words; w++) {
      let bits = this.domain[base + w];
      while (bits !== 0) {
        const lsb = bits & -bits;
        const s = (w << 5) + 31 - Math.clz32(lsb);
        const weight = this.model.weights[s];
        const hex = this.model.meta[s].colorHint || fallback;
        const rv = parseInt(hex.slice(1, 3), 16) || 100;
        const gv = parseInt(hex.slice(3, 5), 16) || 116;
        const bv = parseInt(hex.slice(5, 7), 16) || 139;
        r += rv * weight;
        g += gv * weight;
        b += bv * weight;
        total += weight;
        bits ^= lsb;
      }
    }
    if (total <= 0) return fallback;
    return `rgb(${Math.round(r / total)}, ${Math.round(g / total)}, ${Math.round(b / total)})`;
  }

  getAliveStates(cell, limit = 16) {
    const out = [];
    const base = cell * this.words;
    for (let w = 0; w < this.words; w++) {
      let bits = this.domain[base + w];
      while (bits !== 0) {
        const lsb = bits & -bits;
        const s = (w << 5) + 31 - Math.clz32(lsb);
        out.push(s);
        if (out.length >= limit) return out;
        bits ^= lsb;
      }
    }
    return out;
  }
}

export { popcount32, transformEdges, edgeKey };
