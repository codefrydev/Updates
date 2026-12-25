// Built-in Tiled & Overlapping presets (including the post's clean unnumbered Road tiles!).

export const SOCKET_COLORS = {
  '0': '#94a3b8',
  '1': '#eab308',
  '2': '#0284c7',
  '3': '#16a34a',
  '4': '#a855f7',
  '5': '#f97316',
  '6': '#ec4899',
  '7': '#14b8a6',
  grass: '#22c55e',
  sand: '#eab308',
  water: '#0284c7',
  deep: '#1d4ed8',
  forest: '#15803d',
  wall: '#475569',
  floor: '#d6d3d1',
  door: '#b45309',
  pcb: '#065f46',
  wire: '#f59e0b',
  bus: '#38bdf8',
  knotA: '#0ea5e9',
  knotB: '#f43f5e'
};

export function getSocketColor(token) {
  const key = Array.isArray(token) ? token[0] : String(token);
  if (SOCKET_COLORS[key]) return SOCKET_COLORS[key];
  // Deterministic readable color hash
  let h = 0;
  for (let i = 0; i < key.length; i++) h = (h * 31 + key.charCodeAt(i)) >>> 0;
  const palette = ['#0ea5e9', '#10b981', '#f59e0b', '#ec4899', '#8b5cf6', '#f97316', '#06b6d4', '#84cc16', '#ef4444'];
  return palette[h % palette.length];
}

// Helper to draw procedural 64x64 tile onto a data URL (works in browser; returns SVG data URI everywhere including Node!)
function svgUri(body, bg = '#ffffff') {
  const svg = `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 64 64" width="64" height="64">${bg ? `<rect width="64" height="64" fill="${bg}"/>` : ''}${body}</svg>`;
  return `data:image/svg+xml;charset=utf-8,${encodeURIComponent(svg)}`;
}

// ---------------------------------------------------------------------------
// 1. Post's Clean Road Tiles (uses tiles-clean/*.png from asset.zip!)
// ---------------------------------------------------------------------------
const ROAD_DEFS = [
  { id: 'TL', num: 1, N: '0', E: '1', S: '1', W: '0', w: 2 },
  { id: 'LRB', num: 2, N: '0', E: '1', S: '1', W: '1', w: 1.5 },
  { id: 'LR', num: 3, N: '0', E: '1', S: '0', W: '1', w: 2.5 },
  { id: 'L', num: 4, N: '0', E: '0', S: '0', W: '1', w: 1 },
  { id: 'SL', num: 5, N: '0', E: '1', S: '0', W: '0', w: 1 },
  { id: 'LRTB', num: 6, N: '1', E: '1', S: '1', W: '1', w: 1 },
  { id: 'TR', num: 7, N: '0', E: '0', S: '1', W: '1', w: 2 },
  { id: 'B', num: 8, N: '0', E: '0', S: '1', W: '0', w: 1 },
  { id: 'STR', num: 9, N: '1', E: '1', S: '0', W: '0', w: 2 },
  { id: 'TLR', num: 10, N: '1', E: '1', S: '0', W: '1', w: 1.5 },
  { id: 'TBR', num: 11, N: '1', E: '0', S: '1', W: '1', w: 1.5 },
  { id: 'TB', num: 12, N: '1', E: '0', S: '1', W: '0', w: 2.5 },
  { id: 'TBL', num: 13, N: '1', E: '1', S: '1', W: '0', w: 1.5 },
  { id: 'BTL', num: 14, N: '1', E: '0', S: '0', W: '1', w: 2 },
  { id: 'T', num: 15, N: '1', E: '0', S: '0', W: '0', w: 1 }
];

export function buildRoadTiles(tilesBaseUrl, includeBlank = false) {
  const base = tilesBaseUrl.endsWith('/') ? tilesBaseUrl : `${tilesBaseUrl}/`;
  const tiles = ROAD_DEFS.map((t) => ({
    id: t.id,
    name: `${t.id} (#${t.num})`,
    shortNum: t.num,
    edges: { N: t.N, E: t.E, S: t.S, W: t.W },
    weight: t.w,
    symmetry: 'none',
    enabled: true,
    colorHint: '#facc15',
    imageSrc: `${base}${t.id}.png`,
    tileType: 'image'
  }));
  if (includeBlank) {
    tiles.unshift({
      id: 'EMPTY',
      name: 'EMPTY (0000)',
      shortNum: 0,
      edges: { N: '0', E: '0', S: '0', W: '0' },
      weight: 3,
      symmetry: 'none',
      enabled: true,
      isEmpty: true,
      colorHint: '#f8fafc',
      imageSrc: svgUri('', '#ffffff'),
      tileType: 'svg'
    });
  }
  return tiles;
}

// ---------------------------------------------------------------------------
// 2. Dungeon Corridors & Rooms (vector SVG tiles, crisp at any resolution)
// ---------------------------------------------------------------------------
const DUNGEON_TILES = [
  {
    id: 'stone', name: 'Solid Rock', edges: { N: 'wall', E: 'wall', S: 'wall', W: 'wall' },
    weight: 4, symmetry: 'none', isEmpty: true, colorHint: '#1e293b',
    imageSrc: svgUri(`<rect x="6" y="6" width="52" height="52" rx="4" fill="#273449"/><path d="M12 22h18M34 38h18M18 46h12" stroke="#334155" stroke-width="2"/>`, '#1e293b')
  },
  {
    id: 'floor', name: 'Chamber Floor', edges: { N: 'floor', E: 'floor', S: 'floor', W: 'floor' },
    weight: 3, symmetry: 'none', colorHint: '#94a3b8',
    imageSrc: svgUri(`<rect x="1" y="1" width="30" height="30" fill="#cbd5e1"/><rect x="33" y="1" width="30" height="30" fill="#c2ccd8"/><rect x="1" y="33" width="30" height="30" fill="#c2ccd8"/><rect x="33" y="33" width="30" height="30" fill="#cbd5e1"/>`, '#94a3b8')
  },
  {
    id: 'corridor', name: 'Hallway', edges: { N: 'wall', E: 'floor', S: 'wall', W: 'floor' },
    weight: 2.5, symmetry: 'I', colorHint: '#a8a29e',
    imageSrc: svgUri(`<rect x="0" y="16" width="64" height="32" fill="#cbd5e1"/><path d="M0 16h64M0 48h64" stroke="#64748b" stroke-width="4"/><path d="M16 16v32M32 16v32M48 16v32" stroke="#b0bac7" stroke-width="1"/>`, '#1e293b')
  },
  {
    id: 'corner', name: 'Corner Turn', edges: { N: 'wall', E: 'floor', S: 'floor', W: 'wall' },
    weight: 2.2, symmetry: 'L', colorHint: '#b6c1cf',
    imageSrc: svgUri(`<path d="M16 16H64V48H48V64H16Z" fill="#cbd5e1"/><path d="M16 64V16H64M48 64V48H64" fill="none" stroke="#64748b" stroke-width="4"/>`, '#1e293b')
  },
  {
    id: 'tjunc', name: 'T-Junction', edges: { N: 'wall', E: 'floor', S: 'floor', W: 'floor' },
    weight: 1.6, symmetry: 'T', colorHint: '#c4cdd9',
    imageSrc: svgUri(`<path d="M0 16H64V48H48V64H16V48H0Z" fill="#cbd5e1"/><path d="M0 16H64M0 48H16V64M48 64V48H64" fill="none" stroke="#64748b" stroke-width="4"/>`, '#1e293b')
  },
  {
    id: 'cross', name: 'Crossroads', edges: { N: 'floor', E: 'floor', S: 'floor', W: 'floor' },
    weight: 0.9, symmetry: 'none', colorHint: '#f59e0b',
    imageSrc: svgUri(`<path d="M16 0H48V16H64V48H48V64H16V48H0V16H16Z" fill="#cbd5e1"/><circle cx="32" cy="32" r="7" fill="#d97706" opacity="0.85"/><path d="M0 16H16V0M48 0V16H64M64 48H48V64M16 64V48H0" fill="none" stroke="#64748b" stroke-width="4"/>`, '#1e293b')
  },
  {
    id: 'end', name: 'Torch Alcove', edges: { N: 'wall', E: 'floor', S: 'wall', W: 'wall' },
    weight: 0.8, symmetry: 'T', colorHint: '#f97316',
    imageSrc: svgUri(`<rect x="16" y="16" width="48" height="32" rx="6" fill="#cbd5e1"/><path d="M64 16H22a6 6 0 0 0-6 6v20a6 6 0 0 0 6 6h42" fill="none" stroke="#64748b" stroke-width="4"/><circle cx="30" cy="32" r="6" fill="#fb923c"/><circle cx="30" cy="32" r="3" fill="#fef08a"/>`, '#1e293b')
  },
  {
    id: 'door', name: 'Wood Doorway', edges: { N: 'wall', E: 'floor', S: 'wall', W: 'floor' },
    weight: 1.0, symmetry: 'I', colorHint: '#92400e',
    imageSrc: svgUri(`<rect x="0" y="16" width="64" height="32" fill="#cbd5e1"/><path d="M0 16h64M0 48h64" stroke="#64748b" stroke-width="4"/><rect x="27" y="18" width="10" height="28" rx="1" fill="#92400e" stroke="#451a03" stroke-width="2"/><circle cx="32" cy="32" r="2" fill="#fbbf24"/>`, '#1e293b')
  },
  {
    id: 'pillar', name: 'Pillar Hall', edges: { N: 'floor', E: 'floor', S: 'floor', W: 'floor' },
    weight: 0.8, symmetry: 'none', colorHint: '#78716c',
    imageSrc: svgUri(`<rect x="12" y="12" width="12" height="12" fill="#475569"/><rect x="40" y="12" width="12" height="12" fill="#475569"/><rect x="12" y="40" width="12" height="12" fill="#475569"/><rect x="40" y="40" width="12" height="12" fill="#475569"/>`, '#cbd5e1')
  }
];

// ---------------------------------------------------------------------------
// 3. Circuit Board (PCB)
// ---------------------------------------------------------------------------
const CIRCUIT_TILES = [
  {
    id: 'pcb_blank', name: 'Substrate', edges: { N: 'pcb', E: 'pcb', S: 'pcb', W: 'pcb' },
    weight: 4, symmetry: 'none', isEmpty: true, colorHint: '#065f46',
    imageSrc: svgUri(`<circle cx="16" cy="16" r="1.5" fill="#047857"/><circle cx="48" cy="48" r="1.5" fill="#047857"/>`, '#064e3b')
  },
  {
    id: 'trace_line', name: 'Trace', edges: { N: 'pcb', E: 'wire', S: 'pcb', W: 'wire' },
    weight: 3, symmetry: 'I', colorHint: '#d97706',
    imageSrc: svgUri(`<line x1="0" y1="32" x2="64" y2="32" stroke="#f59e0b" stroke-width="6"/>`, '#064e3b')
  },
  {
    id: 'trace_turn', name: 'Bend', edges: { N: 'pcb', E: 'wire', S: 'wire', W: 'pcb' },
    weight: 2.5, symmetry: 'L', colorHint: '#f59e0b',
    imageSrc: svgUri(`<path d="M64 32H40L32 40V64" fill="none" stroke="#f59e0b" stroke-width="6" stroke-linejoin="round"/>`, '#064e3b')
  },
  {
    id: 'trace_t', name: 'Tee', edges: { N: 'pcb', E: 'wire', S: 'wire', W: 'wire' },
    weight: 1.5, symmetry: 'T', colorHint: '#fbbf24',
    imageSrc: svgUri(`<path d="M0 32H64M32 32V64" fill="none" stroke="#f59e0b" stroke-width="6"/><circle cx="32" cy="32" r="5" fill="#fcd34d"/>`, '#064e3b')
  },
  {
    id: 'via_end', name: 'Via Pad', edges: { N: 'pcb', E: 'wire', S: 'pcb', W: 'pcb' },
    weight: 1.4, symmetry: 'T', colorHint: '#eab308',
    imageSrc: svgUri(`<line x1="32" y1="32" x2="64" y2="32" stroke="#f59e0b" stroke-width="6"/><circle cx="32" cy="32" r="10" fill="#f59e0b"/><circle cx="32" cy="32" r="5" fill="#064e3b"/>`, '#064e3b')
  },
  {
    id: 'bus_line', name: 'Data Bus', edges: { N: 'pcb', E: 'bus', S: 'pcb', W: 'bus' },
    weight: 2.0, symmetry: 'I', colorHint: '#38bdf8',
    imageSrc: svgUri(`<line x1="0" y1="26" x2="64" y2="26" stroke="#38bdf8" stroke-width="3"/><line x1="0" y1="38" x2="64" y2="38" stroke="#38bdf8" stroke-width="3"/>`, '#064e3b')
  },
  {
    id: 'bridge', name: 'Overpass', edges: { N: 'bus', E: 'wire', S: 'bus', W: 'wire' },
    weight: 1.2, symmetry: 'I', colorHint: '#0ea5e9',
    imageSrc: svgUri(`<line x1="26" y1="0" x2="26" y2="64" stroke="#38bdf8" stroke-width="3"/><line x1="38" y1="0" x2="38" y2="64" stroke="#38bdf8" stroke-width="3"/><rect x="18" y="24" width="28" height="16" fill="#064e3b"/><line x1="0" y1="32" x2="64" y2="32" stroke="#f59e0b" stroke-width="6"/>`, '#064e3b')
  },
  {
    id: 'chip_pin', name: 'IC Bridge', edges: { N: 'bus', E: 'wire', S: 'pcb', W: 'wire' },
    weight: 1.1, symmetry: 'T', colorHint: '#334155',
    imageSrc: svgUri(`<line x1="26" y1="0" x2="26" y2="20" stroke="#38bdf8" stroke-width="3"/><line x1="38" y1="0" x2="38" y2="20" stroke="#38bdf8" stroke-width="3"/><line x1="0" y1="32" x2="64" y2="32" stroke="#f59e0b" stroke-width="6"/><rect x="16" y="18" width="32" height="28" rx="4" fill="#1e293b" stroke="#94a3b8" stroke-width="2"/><circle cx="23" cy="25" r="2" fill="#94a3b8"/>`, '#064e3b')
  }
];

// ---------------------------------------------------------------------------
// 4. Island Coastline & Terrain (multi-socket transition tiles)
// ---------------------------------------------------------------------------
const TERRAIN_TILES = [
  {
    id: 'water', name: 'Ocean', edges: { N: 'water', E: 'water', S: 'water', W: 'water' },
    weight: 5, symmetry: 'none', isEmpty: true, colorHint: '#0284c7',
    imageSrc: svgUri(`<path d="M10 22q6-4 12 0t12 0M30 44q6-4 12 0t12 0" fill="none" stroke="#38bdf8" stroke-width="2.5" stroke-linecap="round"/>`, '#0284c7')
  },
  {
    id: 'grass', name: 'Meadow', edges: { N: 'grass', E: 'grass', S: 'grass', W: 'grass' },
    weight: 4, symmetry: 'none', colorHint: '#22c55e',
    imageSrc: svgUri(`<circle cx="16" cy="20" r="2" fill="#16a34a"/><circle cx="44" cy="36" r="2.5" fill="#4ade80"/><circle cx="24" cy="48" r="2" fill="#16a34a"/>`, '#22c55e')
  },
  {
    id: 'forest', name: 'Pine Grove', edges: { N: 'grass', E: 'grass', S: 'grass', W: 'grass' },
    weight: 2.2, symmetry: 'none', colorHint: '#15803d',
    imageSrc: svgUri(`<circle cx="22" cy="22" r="11" fill="#15803d"/><circle cx="42" cy="34" r="13" fill="#166534"/><circle cx="24" cy="46" r="9" fill="#14532d"/><circle cx="40" cy="30" r="4" fill="#22c55e" opacity="0.5"/>`, '#22c55e')
  },
  {
    id: 'sand_w', name: 'Shore Edge', edges: { N: 'grass', E: 'sand', S: 'water', W: 'sand' },
    weight: 2.2, symmetry: 'T', colorHint: '#eab308',
    imageSrc: svgUri(`<rect y="0" width="64" height="22" fill="#22c55e"/><rect y="22" width="64" height="22" fill="#fde047"/><rect y="44" width="64" height="20" fill="#0284c7"/><path d="M0 44q8-3 16 0t16 0 16 0 16 0" fill="none" stroke="#e0f2fe" stroke-width="2.5"/>`, '#fde047')
  },
  {
    id: 'coast_in', name: 'Inner Cove', edges: { N: 'grass', E: 'grass', S: 'sand', W: 'sand' },
    weight: 1.5, symmetry: 'L', colorHint: '#84cc16',
    imageSrc: svgUri(`<rect width="64" height="64" fill="#22c55e"/><path d="M0 64V22H22a20 20 0 0 1 20 20v22Z" fill="#fde047"/><path d="M0 64V44a20 20 0 0 1 20 20Z" fill="#0284c7"/>`, '#22c55e')
  },
  {
    id: 'coast_out', name: 'Cape Peninsula', edges: { N: 'water', E: 'water', S: 'sand', W: 'sand' },
    weight: 1.5, symmetry: 'L', colorHint: '#38bdf8',
    imageSrc: svgUri(`<rect width="64" height="64" fill="#0284c7"/><path d="M0 22h22a20 20 0 0 1 20 20v22H0Z" fill="#fde047"/><path d="M0 44a20 20 0 0 1 20 20H0Z" fill="#22c55e"/>`, '#0284c7')
  },
  {
    id: 'sand_flat', name: 'Sandbar', edges: { N: 'sand', E: 'sand', S: 'sand', W: 'sand' },
    weight: 1.2, symmetry: 'none', colorHint: '#fde047',
    imageSrc: svgUri(`<circle cx="20" cy="24" r="1.5" fill="#ca8a04"/><circle cx="48" cy="18" r="1.5" fill="#ca8a04"/><circle cx="38" cy="46" r="2" fill="#eab308"/>`, '#fde047')
  },
  {
    id: 'sand_g', name: 'Dune Edge', edges: { N: 'grass', E: 'grass', S: 'sand', W: 'grass' },
    weight: 0.7, symmetry: 'T', colorHint: '#facc15',
    imageSrc: svgUri(`<rect width="64" height="64" fill="#22c55e"/><rect y="42" width="64" height="22" fill="#fde047"/>`, '#22c55e')
  }
];

// ---------------------------------------------------------------------------
// 5. Truchet / Woven Knots
// ---------------------------------------------------------------------------
const KNOT_TILES = [
  {
    id: 'empty', name: 'Canvas', edges: { N: '0', E: '0', S: '0', W: '0' },
    weight: 1.2, symmetry: 'none', isEmpty: true, colorHint: '#0f172a',
    imageSrc: svgUri('', '#0f172a')
  },
  {
    id: 'arc', name: 'Double Arc', edges: { N: '1', E: '1', S: '1', W: '1' },
    weight: 3, symmetry: 'I', colorHint: '#38bdf8',
    imageSrc: svgUri(`<path d="M32 0A32 32 0 0 1 64 32M0 32A32 32 0 0 1 32 64" fill="none" stroke="#38bdf8" stroke-width="10" stroke-linecap="butt"/><path d="M32 0A32 32 0 0 1 64 32M0 32A32 32 0 0 1 32 64" fill="none" stroke="#bae6fd" stroke-width="3"/>`, '#0f172a')
  },
  {
    id: 'weave', name: 'Over/Under', edges: { N: '1', E: '1', S: '1', W: '1' },
    weight: 1.8, symmetry: 'I', colorHint: '#f43f5e',
    imageSrc: svgUri(`<line x1="0" y1="32" x2="64" y2="32" stroke="#f43f5e" stroke-width="10"/><rect x="23" y="23" width="18" height="18" fill="#0f172a"/><line x1="32" y1="0" x2="32" y2="64" stroke="#38bdf8" stroke-width="10"/><line x1="32" y1="0" x2="32" y2="64" stroke="#bae6fd" stroke-width="3"/>`, '#0f172a')
  },
  {
    id: 'corner_single', name: 'Loop Corner', edges: { N: '0', E: '1', S: '1', W: '0' },
    weight: 1.6, symmetry: 'L', colorHint: '#a855f7',
    imageSrc: svgUri(`<path d="M64 32A32 32 0 0 0 32 64" fill="none" stroke="#a855f7" stroke-width="10"/><path d="M64 32A32 32 0 0 0 32 64" fill="none" stroke="#e9d5ff" stroke-width="3"/>`, '#0f172a')
  },
  {
    id: 'straight_single', name: 'Ribbon Line', edges: { N: '0', E: '1', S: '0', W: '1' },
    weight: 1.4, symmetry: 'I', colorHint: '#0ea5e9',
    imageSrc: svgUri(`<line x1="0" y1="32" x2="64" y2="32" stroke="#38bdf8" stroke-width="10"/><line x1="0" y1="32" x2="64" y2="32" stroke="#bae6fd" stroke-width="3"/>`, '#0f172a')
  }
];

export const TILED_PRESETS = [
  {
    id: 'roads',
    label: "Post's Road Network",
    closedSocket: '0',
    defaultGrid: { width: 14, height: 10 },
    defaultClosedBorders: true,
    defaultPeriodic: false,
    description: 'The exact 15 clean unnumbered tiles from this post (toggle the missing 0000 blank tile to compare!).',
    build: (ctx) => buildRoadTiles(ctx.tilesBase, Boolean(ctx.includeBlankRoad))
  },
  {
    id: 'dungeon',
    label: 'Dungeon Corridors',
    closedSocket: 'wall',
    defaultGrid: { width: 16, height: 12 },
    defaultClosedBorders: true,
    defaultPeriodic: false,
    description: 'Stone walls, chambers, corridors, torches, and doors with weighted probabilities.',
    build: () => DUNGEON_TILES.map((t) => ({ ...t, enabled: true, tileType: 'svg' }))
  },
  {
    id: 'circuit',
    label: 'Circuit Board (PCB)',
    closedSocket: 'pcb',
    defaultGrid: { width: 16, height: 12 },
    defaultClosedBorders: false,
    defaultPeriodic: true,
    description: 'Seamless copper traces, dual data buses, vias, and IC bridges.',
    build: () => CIRCUIT_TILES.map((t) => ({ ...t, enabled: true, tileType: 'svg' }))
  },
  {
    id: 'terrain',
    label: 'Island Coastline',
    closedSocket: 'water',
    defaultGrid: { width: 16, height: 12 },
    defaultClosedBorders: true,
    defaultPeriodic: false,
    description: 'Multi-socket biomes: ocean, sand beaches, meadows, and pine groves.',
    build: () => TERRAIN_TILES.map((t) => ({ ...t, enabled: true, tileType: 'svg' }))
  },
  {
    id: 'knots',
    label: 'Truchet Knots',
    closedSocket: '0',
    defaultGrid: { width: 14, height: 10 },
    defaultClosedBorders: false,
    defaultPeriodic: true,
    description: 'Symmetric woven ribbons that tile infinitely in every direction.',
    build: () => KNOT_TILES.map((t) => ({ ...t, enabled: true, tileType: 'svg' }))
  }
];

// ---------------------------------------------------------------------------
// Overlapping Model Built-in Pixel Art Samples
// ---------------------------------------------------------------------------
function parseAscii(rows, charMap) {
  const palette = [];
  const colorToIdx = new Map();
  const grid = rows.map((row) =>
    Array.from(row).map((ch) => {
      const hex = charMap[ch] || '#000000';
      if (!colorToIdx.has(hex)) {
        colorToIdx.set(hex, palette.length);
        palette.push(hex);
      }
      return colorToIdx.get(hex);
    })
  );
  return { grid, palette };
}

export const OVERLAPPING_PRESETS = [
  {
    id: 'maze',
    label: 'Maze Corridors',
    N: 3,
    symmetry: 8,
    periodicInput: true,
    periodicOutput: true,
    groundConstraint: false,
    defaultGrid: { width: 22, height: 16 },
    description: 'Classic 3×3 overlapping maze pattern generator.',
    ...parseAscii(
      [
        '.........',
        '.###.###.',
        '.#...#.#.',
        '.#.###.#.',
        '.#.....#.',
        '.###.###.',
        '.....#...',
        '.###.#.#.',
        '.........'
      ],
      { '.': '#f8fafc', '#': '#0f172a' }
    )
  },
  {
    id: 'meadow',
    label: 'Pixel Flowers',
    N: 3,
    symmetry: 2,
    periodicInput: true,
    periodicOutput: true,
    groundConstraint: false,
    defaultGrid: { width: 24, height: 16 },
    description: 'Bright stems and blossoms extracted with horizontal mirror symmetry.',
    ...parseAscii(
      [
        'gggggggggggg',
        'gRgggggYgggg',
        'RWRgggYWYggg',
        'gRgggggYgggg',
        'gsgggggsgggg',
        'gsggPggsgggg',
        'gsgPWPgsggBg',
        'gsggPggsggWg',
        'ggggsgggggBg',
        'ggggsgggggsg',
        'ggggggggggsg',
        'gggggggggggg'
      ],
      { g: '#22c55e', s: '#15803d', R: '#ef4444', Y: '#facc15', P: '#ec4899', B: '#38bdf8', W: '#fef9c3' }
    )
  },
  {
    id: 'platformer',
    label: 'Sky Platformer',
    N: 3,
    symmetry: 2,
    periodicInput: true,
    periodicOutput: false,
    groundConstraint: true,
    defaultGrid: { width: 26, height: 16 },
    description: 'Side-scrolling sky, clouds, floating blocks, and pinned ground row.',
    ...parseAscii(
      [
        'ssssssssssssss',
        'ssCCssssssCCss',
        'sCCCCssssCCCCs',
        'ssssssssssssss',
        'sssssGGGssssss',
        'sssssdddssssss',
        'ssssssssssGGss',
        'ssGGssssssddss',
        'GGGGGGGGGGGGGG',
        'dddddddddddddd'
      ],
      { s: '#38bdf8', C: '#f8fafc', G: '#22c55e', d: '#92400e' }
    )
  },
  {
    id: 'arch',
    label: 'Citadel Rooms',
    N: 3,
    symmetry: 8,
    periodicInput: true,
    periodicOutput: true,
    groundConstraint: false,
    defaultGrid: { width: 24, height: 16 },
    description: 'Architectural walls, doorways, and warm floor courtyards.',
    ...parseAscii(
      [
        'WWWWWWWWWWWW',
        'WfffWffffWfW',
        'WfWfWffffWfW',
        'WfffdffffdfW',
        'WWdWWWdWWWWW',
        'WfffffWffffW',
        'WffPffdfPPfW',
        'WfffffWffffW',
        'WWWWdWWWWWdW',
        'WffffffffWfW',
        'WffWWffffdfW',
        'WWWWWWWWWWWW'
      ],
      { W: '#334155', f: '#e2e8f0', d: '#f59e0b', P: '#0ea5e9' }
    )
  },
  {
    id: 'island',
    label: 'Tropical Atoll',
    N: 3,
    symmetry: 8,
    periodicInput: true,
    periodicOutput: true,
    groundConstraint: false,
    defaultGrid: { width: 24, height: 16 },
    description: 'Layered water, shoreline sand, grass, and dark forest canopy.',
    ...parseAscii(
      [
        'wwwwwwwwwwww',
        'wwSSSSSSwwww',
        'wSSGGGGSSwww',
        'wSGTTTTGSwww',
        'wSGTTTTGSwww',
        'wSSGGGGSSwww',
        'wwSSSSSSwwww',
        'wwwwwwwwwwww',
        'wwwwwwSSSwww',
        'wwwwwSGGGSww',
        'wwwwwwSSSwww',
        'wwwwwwwwwwww'
      ],
      { w: '#0284c7', S: '#fde047', G: '#4ade80', T: '#15803d' }
    )
  }
];
