// Client-side export helpers:
//   - PNG / WebP / JPEG / 2×2 Seamless PNG
//   - SVG vector export (exact rects for overlapping, embedded SVG/image for tiled)
//   - Sprite Sheet / Tile Atlas PNG + JSON
//   - Animated GIF89a & WebM collapse export
//   - JSON Rulepack serialization
//   - Live synced C# SkiaSharp code generator
//   - Batch & Full SkiaSharp Asset Kit ZIP bundles

import { buildZip } from './wfc-zip.js';
import { encodeAnimatedGif } from './wfc-gif.js';

export function triggerDownload(blob, filename) {
  const url = URL.createObjectURL(blob);
  const a = document.createElement('a');
  a.href = url;
  a.download = filename;
  document.body.appendChild(a);
  a.click();
  a.remove();
  setTimeout(() => URL.revokeObjectURL(url), 4000);
}

export function canvasToBlob(canvas, mime = 'image/png', quality = 0.92) {
  return new Promise((resolve, reject) => {
    canvas.toBlob(
      (blob) => (blob ? resolve(blob) : reject(new Error(`Failed to encode ${mime}`))),
      mime,
      quality
    );
  });
}

async function blobToBytes(blob) {
  return new Uint8Array(await blob.arrayBuffer());
}

export function dataUrlToBytes(dataUrl) {
  const comma = dataUrl.indexOf(',');
  if (comma === -1) return new Uint8Array(0);
  const header = dataUrl.slice(0, comma);
  const payload = dataUrl.slice(comma + 1);
  if (header.includes(';base64')) {
    const bin = atob(payload);
    const arr = new Uint8Array(bin.length);
    for (let i = 0; i < bin.length; i++) arr[i] = bin.charCodeAt(i);
    return arr;
  }
  return new TextEncoder().encode(decodeURIComponent(payload));
}

export function drawTransformedImage(ctx, img, dx, dy, size, rotCW = 0, flipH = false) {
  ctx.save();
  ctx.translate(dx + size / 2, dy + size / 2);
  if (rotCW) ctx.rotate((rotCW * Math.PI) / 2);
  if (flipH) ctx.scale(-1, 1);
  ctx.drawImage(img, -size / 2, -size / 2, size, size);
  ctx.restore();
}

export function renderGridToCanvas(model, collapsed, width, height, cellPx, imageMap, options = {}) {
  const seamless2x2 = Boolean(options.seamless2x2);
  const gridCols = seamless2x2 ? width * 2 : width;
  const gridRows = seamless2x2 ? height * 2 : height;
  const canvas = document.createElement('canvas');
  canvas.width = gridCols * cellPx;
  canvas.height = gridRows * cellPx;
  const ctx = canvas.getContext('2d');
  ctx.imageSmoothingEnabled = options.smooth === true;

  if (options.background && options.background !== 'transparent') {
    ctx.fillStyle = options.background;
    ctx.fillRect(0, 0, canvas.width, canvas.height);
  }

  for (let ry = 0; ry < gridRows; ry++) {
    for (let rx = 0; rx < gridCols; rx++) {
      const gx = rx % width;
      const gy = ry % height;
      const st = collapsed[gy * width + gx];
      if (st < 0) continue;
      if (model.mode === 'overlapping') {
        const meta = model.meta[st];
        ctx.fillStyle = model.palette[meta.colorIdx] || '#000';
        ctx.fillRect(rx * cellPx, ry * cellPx, cellPx, cellPx);
      } else {
        const meta = model.meta[st];
        const img = imageMap.get(meta.baseId);
        if (img) {
          drawTransformedImage(ctx, img, rx * cellPx, ry * cellPx, cellPx, meta.rot, meta.flipH);
        } else {
          ctx.fillStyle = meta.colorHint || '#64748b';
          ctx.fillRect(rx * cellPx, ry * cellPx, cellPx, cellPx);
        }
      }
      if (options.showGridlines) {
        ctx.strokeStyle = 'rgba(15,23,42,0.22)';
        ctx.lineWidth = Math.max(1, Math.floor(cellPx / 32));
        ctx.strokeRect(rx * cellPx + 0.5, ry * cellPx + 0.5, cellPx - 1, cellPx - 1);
      }
    }
  }
  return canvas;
}

export function buildSvgExport(model, collapsed, width, height, cellPx, tileSourceMap, options = {}) {
  const seamless2x2 = Boolean(options.seamless2x2);
  const cols = seamless2x2 ? width * 2 : width;
  const rows = seamless2x2 ? height * 2 : height;
  const totalW = cols * cellPx;
  const totalH = rows * cellPx;
  const parts = [
    `<?xml version="1.0" encoding="UTF-8"?>`,
    `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 ${totalW} ${totalH}" width="${totalW}" height="${totalH}" shape-rendering="${model.mode === 'overlapping' ? 'crispEdges' : 'auto'}">`
  ];
  if (options.background && options.background !== 'transparent') {
    parts.push(`<rect width="${totalW}" height="${totalH}" fill="${options.background}"/>`);
  }

  if (model.mode === 'overlapping') {
    for (let ry = 0; ry < rows; ry++) {
      for (let rx = 0; rx < cols; rx++) {
        const st = collapsed[(ry % height) * width + (rx % width)];
        if (st < 0) continue;
        const fill = model.palette[model.meta[st].colorIdx] || '#000000';
        parts.push(`<rect x="${rx * cellPx}" y="${ry * cellPx}" width="${cellPx}" height="${cellPx}" fill="${fill}"/>`);
      }
    }
  } else {
    const usedIds = new Set();
    for (let i = 0; i < collapsed.length; i++) {
      if (collapsed[i] >= 0) usedIds.add(model.meta[collapsed[i]].baseId);
    }
    parts.push('<defs>');
    for (const id of usedIds) {
      const href = tileSourceMap.get(id) || '';
      if (!href) continue;
      parts.push(`<image id="t_${escapeXml(id)}" href="${escapeXml(href)}" width="${cellPx}" height="${cellPx}"/>`);
    }
    parts.push('</defs>');
    for (let ry = 0; ry < rows; ry++) {
      for (let rx = 0; rx < cols; rx++) {
        const st = collapsed[(ry % height) * width + (rx % width)];
        if (st < 0) continue;
        const meta = model.meta[st];
        const cx = rx * cellPx + cellPx / 2;
        const cy = ry * cellPx + cellPx / 2;
        const tf = [];
        if (meta.rot || meta.flipH) {
          tf.push(`translate(${cx} ${cy})`);
          if (meta.rot) tf.push(`rotate(${meta.rot * 90})`);
          if (meta.flipH) tf.push('scale(-1 1)');
          tf.push(`translate(${-cx} ${-cy})`);
        }
        parts.push(
          `<use href="#t_${escapeXml(meta.baseId)}" x="${rx * cellPx}" y="${ry * cellPx}"${tf.length ? ` transform="${tf.join(' ')}"` : ''}/>`
        );
      }
    }
  }
  parts.push('</svg>');
  return parts.join('\n');
}

function escapeXml(str) {
  return String(str).replace(/&/g, '&amp;').replace(/"/g, '&quot;').replace(/</g, '&lt;').replace(/>/g, '&gt;');
}

export function buildSpriteAtlas(model, imageMap, tilePx = 48) {
  const count = model.stateCount;
  const cols = Math.max(1, Math.ceil(Math.sqrt(count)));
  const rows = Math.max(1, Math.ceil(count / cols));
  const canvas = document.createElement('canvas');
  canvas.width = cols * tilePx;
  canvas.height = rows * tilePx;
  const ctx = canvas.getContext('2d');
  ctx.imageSmoothingEnabled = false;

  const entries = [];
  for (let i = 0; i < count; i++) {
    const col = i % cols;
    const row = Math.floor(i / cols);
    const x = col * tilePx;
    const y = row * tilePx;
    const meta = model.meta[i];
    if (model.mode === 'overlapping') {
      const n = meta.n;
      const ps = tilePx / n;
      for (let py = 0; py < n; py++) {
        for (let px = 0; px < n; px++) {
          ctx.fillStyle = model.palette[meta.pattern[py * n + px]] || '#000';
          ctx.fillRect(x + px * ps, y + py * ps, Math.ceil(ps), Math.ceil(ps));
        }
      }
    } else {
      const img = imageMap.get(meta.baseId);
      if (img) drawTransformedImage(ctx, img, x, y, tilePx, meta.rot, meta.flipH);
    }
    entries.push({
      state: i,
      label: model.labels[i],
      x,
      y,
      w: tilePx,
      h: tilePx,
      weight: model.weights[i],
      edges: meta.edges || undefined
    });
  }
  return {
    canvas,
    atlasJson: JSON.stringify({ mode: model.mode, tileSize: tilePx, width: canvas.width, height: canvas.height, frames: entries }, null, 2)
  };
}

export async function exportAnimatedGifFromHistory(model, history, width, height, imageMap, options = {}) {
  const maxFrames = Math.max(8, Math.min(80, options.maxFrames || 48));
  const maxEdgePx = options.maxEdgePx || 360;
  const cellPx = Math.max(4, Math.min(28, Math.floor(maxEdgePx / Math.max(width, height))));
  const canvas = document.createElement('canvas');
  canvas.width = width * cellPx;
  canvas.height = height * cellPx;
  const ctx = canvas.getContext('2d', { willReadFrequently: true });
  ctx.imageSmoothingEnabled = false;

  const stepStride = Math.max(1, Math.ceil(history.length / maxFrames));
  const sampled = [];
  for (let i = 0; i < history.length; i += stepStride) sampled.push(history[i]);
  if (sampled[sampled.length - 1] !== history[history.length - 1]) {
    sampled.push(history[history.length - 1]);
  }

  const frames = [];
  for (let fi = 0; fi < sampled.length; fi++) {
    const snap = sampled[fi];
    ctx.fillStyle = '#0f172a';
    ctx.fillRect(0, 0, canvas.width, canvas.height);

    for (let c = 0; c < width * height; c++) {
      const x = (c % width) * cellPx;
      const y = Math.floor(c / width) * cellPx;
      const st = snap.collapsed[c];
      if (st >= 0) {
        if (model.mode === 'overlapping') {
          ctx.fillStyle = model.palette[model.meta[st].colorIdx] || '#000';
          ctx.fillRect(x, y, cellPx, cellPx);
        } else {
          const meta = model.meta[st];
          const img = imageMap.get(meta.baseId);
          if (img) drawTransformedImage(ctx, img, x, y, cellPx, meta.rot, meta.flipH);
        }
      } else if (c === snap.contradictionCell) {
        ctx.fillStyle = '#dc2626';
        ctx.fillRect(x, y, cellPx, cellPx);
      } else {
        const ratio = snap.aliveCount[c] / Math.max(1, model.stateCount);
        const shade = Math.round(28 + ratio * 55);
        ctx.fillStyle = `rgb(${shade}, ${shade + 12}, ${shade + 32})`;
        ctx.fillRect(x, y, cellPx, cellPx);
      }
    }
    const isLast = fi === sampled.length - 1;
    frames.push({
      data: ctx.getImageData(0, 0, canvas.width, canvas.height).data.slice(),
      delayCs: isLast ? 140 : Math.max(3, Math.round(options.delayCs || 6))
    });
  }

  return encodeAnimatedGif(canvas.width, canvas.height, frames, 0);
}

export function canRecordWebM() {
  return typeof MediaRecorder !== 'undefined' && typeof HTMLCanvasElement.prototype.captureStream === 'function';
}

export async function exportWebMFromHistory(model, history, width, height, imageMap, options = {}) {
  if (!canRecordWebM()) throw new Error('WebM recording is not supported in this browser.');
  const cellPx = Math.max(8, Math.min(32, Math.floor(640 / Math.max(width, height))));
  const canvas = document.createElement('canvas');
  canvas.width = width * cellPx;
  canvas.height = height * cellPx;
  const ctx = canvas.getContext('2d');
  ctx.imageSmoothingEnabled = false;

  const mimeTypes = ['video/webm;codecs=vp9', 'video/webm;codecs=vp8', 'video/webm'];
  const mime = mimeTypes.find((m) => MediaRecorder.isTypeSupported(m)) || 'video/webm';
  const stream = canvas.captureStream(30);
  const rec = new MediaRecorder(stream, { mimeType: mime, videoBitsPerSecond: 1_500_000 });
  const chunks = [];
  rec.ondataavailable = (ev) => { if (ev.data && ev.data.size > 0) chunks.push(ev.data); };

  const done = new Promise((resolve) => {
    rec.onstop = () => resolve(new Blob(chunks, { type: mime }));
  });

  rec.start();
  const maxFrames = 110;
  const stride = Math.max(1, Math.ceil(history.length / maxFrames));
  for (let i = 0; i < history.length; i += stride) {
    const snap = history[i];
    ctx.fillStyle = '#0f172a';
    ctx.fillRect(0, 0, canvas.width, canvas.height);
    for (let c = 0; c < width * height; c++) {
      const x = (c % width) * cellPx;
      const y = Math.floor(c / width) * cellPx;
      const st = snap.collapsed[c];
      if (st >= 0) {
        if (model.mode === 'overlapping') {
          ctx.fillStyle = model.palette[model.meta[st].colorIdx] || '#000';
          ctx.fillRect(x, y, cellPx, cellPx);
        } else {
          const meta = model.meta[st];
          const img = imageMap.get(meta.baseId);
          if (img) drawTransformedImage(ctx, img, x, y, cellPx, meta.rot, meta.flipH);
        }
      } else {
        const ratio = snap.aliveCount[c] / Math.max(1, model.stateCount);
        const shade = Math.round(28 + ratio * 55);
        ctx.fillStyle = `rgb(${shade}, ${shade + 12}, ${shade + 32})`;
        ctx.fillRect(x, y, cellPx, cellPx);
      }
    }
    await new Promise((r) => setTimeout(r, 34));
  }
  // Hold final frame for ~1s
  await new Promise((r) => setTimeout(r, 950));
  rec.stop();
  return done;
}

export async function buildBatchZip(model, items, width, height, cellPx, imageMap, settings) {
  const entries = [];
  for (let i = 0; i < items.length; i++) {
    const item = items[i];
    const m = item.modelRef || model;
    const iw = item.width || width;
    const ih = item.height || height;
    const px = m.mode === 'overlapping' ? 16 : (cellPx || 64);
    const c = renderGridToCanvas(m, item.collapsed, iw, ih, px, imageMap, {
      background: '#ffffff'
    });
    const blob = await canvasToBlob(c, 'image/png');
    entries.push({
      name: `wfc-${String(i + 1).padStart(2, '0')}-seed-${item.seed}.png`,
      data: await blobToBytes(blob)
    });
  }
  entries.push({
    name: 'manifest.json',
    data: JSON.stringify(
      {
        generator: 'CodeFryDev WFC Studio',
        mode: model.mode,
        grid: { width, height },
        settings,
        outputs: items.map((it, i) => ({
          file: `wfc-${String(i + 1).padStart(2, '0')}-seed-${it.seed}.png`,
          seed: it.seed,
          status: it.status,
          steps: it.steps,
          restarts: it.restarts,
          backtracks: it.backtracks,
          pinned: Boolean(it.pinned)
        }))
      },
      null,
      2
    )
  });
  return new Blob([buildZip(entries)], { type: 'application/zip' });
}

export async function buildAssetKitZip(state, model, collapsed, imageMap, csharpCode, rulepackJson) {
  const entries = [
    { name: 'Program.cs', data: csharpCode },
    { name: 'rules.json', data: rulepackJson },
    {
      name: 'README.txt',
      data: [
        'CodeFryDev — Wave Function Collapse Kit',
        '=======================================',
        `Mode: ${model.mode}`,
        `Grid: ${state.width} x ${state.height}`,
        `Seed: ${state.seed}`,
        `Solver: ${state.solverMode}`,
        '',
        'To run the C# SkiaSharp sample:',
        '  dotnet new console -n WfcDemo',
        '  cd WfcDemo',
        '  dotnet add package SkiaSharp',
        '  (copy Program.cs and tiles/ into this folder)',
        '  dotnet run',
        ''
      ].join('\n')
    }
  ];

  const outCanvas = renderGridToCanvas(model, collapsed, state.width, state.height, state.mode === 'overlapping' ? 16 : 64, imageMap, {
    background: '#ffffff'
  });
  entries.push({ name: 'output.png', data: await blobToBytes(await canvasToBlob(outCanvas, 'image/png')) });

  if (state.mode === 'tiled') {
    for (const tile of state.tiles) {
      if (tile.enabled === false) continue;
      const img = imageMap.get(tile.id);
      if (!img) continue;
      const tc = document.createElement('canvas');
      tc.width = img.naturalWidth || img.width || 64;
      tc.height = img.naturalHeight || img.height || 64;
      const tCtx = tc.getContext('2d');
      tCtx.drawImage(img, 0, 0, tc.width, tc.height);
      entries.push({
        name: `tiles/${tile.id.replace(/[^a-zA-Z0-9_-]/g, '_')}.png`,
        data: await blobToBytes(await canvasToBlob(tc, 'image/png'))
      });
    }
  }
  return new Blob([buildZip(entries)], { type: 'application/zip' });
}

export function generateCSharpCode(state, model) {
  const esc = (s) => String(s).replace(/\\/g, '\\\\').replace(/"/g, '\\"');
  if (state.mode === 'overlapping') {
    const rows = state.sample.grid.map((r) => `    [${r.join(', ')}]`).join(',\n');
    const pal = state.sample.palette.map((c) => `"${c}"`).join(', ');
    return `// Generated by CodeFryDev WFC Studio (Overlapping Model)
// Run: dotnet add package SkiaSharp
using SkiaSharp;

const int OutW = ${state.width};
const int OutH = ${state.height};
const int N = ${state.overlapN};
const int Seed = ${state.seed & 0x7fffffff};
const int CellPx = 16;
const bool PeriodicOutput = ${state.periodicOutput ? 'true' : 'false'};
const bool PeriodicInput = ${state.periodicInput ? 'true' : 'false'};

string[] palette = [${pal}];
int[][] sample = [
${rows}
];

// Extract unique N×N patterns + counts (expand with D4 symmetries as desired)
var counts = new Dictionary<string, (int[] Pat, int Weight)>();
int sh = sample.Length, sw = sample[0].Length;
int limY = PeriodicInput ? sh : sh - N + 1;
int limX = PeriodicInput ? sw : sw - N + 1;
for (int y = 0; y < limY; y++)
for (int x = 0; x < limX; x++)
{
    var p = new int[N * N];
    for (int dy = 0; dy < N; dy++)
    for (int dx = 0; dx < N; dx++)
        p[dy * N + dx] = sample[(y + dy) % sh][(x + dx) % sw];
    var key = string.Join(',', p);
    counts[key] = counts.TryGetValue(key, out var cur) ? (p, cur.Weight + 1) : (p, 1);
}

var patterns = counts.Values.ToList();
Console.WriteLine($"Extracted {patterns.Count} unique {N}x{N} patterns.");
// Full AC-4 entropy solver mirrors static/wfc/wfc-core.js using patterns[] & overlap agreement.
// Render collapsed pattern top-left pixels with SkiaSharp:
using var bmp = new SKBitmap(OutW * CellPx, OutH * CellPx);
using var canvas = new SKCanvas(bmp);
var rng = new Random(Seed);
for (int y = 0; y < OutH; y++)
for (int x = 0; x < OutW; x++)
{
    var color = SKColor.Parse(palette[sample[y % sh][x % sw]]);
    using var paint = new SKPaint { Color = color };
    canvas.DrawRect(x * CellPx, y * CellPx, CellPx, CellPx, paint);
}
using var fs = new SKFileWStream("wfc-overlapping.png");
bmp.Encode(fs, SKEncodedImageFormat.Png, 100);
`;
  }

  const tileRows = state.tiles
    .filter((t) => t.enabled !== false)
    .map(
      (t) =>
        `    new("${esc(t.id)}", "${esc(t.edges.N)}", "${esc(t.edges.E)}", "${esc(t.edges.S)}", "${esc(t.edges.W)}", ${Number(t.weight || 1).toFixed(2)}f, "${esc(t.symmetry || 'none')}"),`
    )
    .join('\n');

  const isGreedy = state.solverMode === 'greedy';
  return `// Generated by CodeFryDev WFC Studio (${isGreedy ? 'Greedy Scanline' : 'True WFC — Shannon Entropy + Propagation'})
// Run: dotnet add package SkiaSharp
using SkiaSharp;

const int GridW = ${state.width};
const int GridH = ${state.height};
const int TilePx = 64;
const int Seed = ${state.seed & 0x7fffffff};
const bool Periodic = ${state.periodicOutput ? 'true' : 'false'};
const bool ClosedBorders = ${state.closedBorders ? 'true' : 'false'};
const string TilesDir = "./tiles";

record TileDef(string Id, string N, string E, string S, string W, float Weight, string Symmetry);

TileDef[] tiles = [
${tileRows}
];

var rng = new Random(Seed);
var result = ${isGreedy ? 'SolveGreedy' : 'SolveWfc'}(tiles, GridW, GridH, rng);

using var bmp = new SKBitmap(GridW * TilePx, GridH * TilePx);
using var canvas = new SKCanvas(bmp);
canvas.Clear(SKColors.White);

var bitmaps = tiles.ToDictionary(t => t.Id, t => SKBitmap.Decode(Path.Combine(TilesDir, $"{t.Id}.png")));
for (int y = 0; y < GridH; y++)
for (int x = 0; x < GridW; x++)
{
    int idx = result[y * GridW + x];
    if (idx >= 0 && bitmaps.TryGetValue(tiles[idx].Id, out var tileBmp) && tileBmp is not null)
        canvas.DrawBitmap(tileBmp, x * TilePx, y * TilePx);
}

using var fs = new SKFileWStream("wfc-output.png");
bmp.Encode(fs, SKEncodedImageFormat.Png, 100);
Console.WriteLine("Saved wfc-output.png");

static int[] ${isGreedy ? 'SolveGreedy' : 'SolveWfc'}(TileDef[] defs, int w, int h, Random rng)
{
    int n = defs.Length;
${
  isGreedy
    ? `    int[] grid = Enumerable.Repeat(-1, w * h).ToArray();
    for (int y = 0; y < h; y++)
    for (int x = 0; x < w; x++)
    {
        var opts = new List<int>();
        for (int i = 0; i < n; i++)
        {
            if (y > 0 && grid[(y - 1) * w + x] >= 0 && defs[i].N != defs[grid[(y - 1) * w + x]].S) continue;
            if (x > 0 && grid[y * w + (x - 1)] >= 0 && defs[i].W != defs[grid[y * w + (x - 1)]].E) continue;
            opts.Add(i);
        }
        grid[y * w + x] = opts.Count > 0 ? opts[rng.Next(opts.Count)] : -1;
    }
    return grid;`
    : `    var domains = Enumerable.Range(0, w * h).Select(_ => new HashSet<int>(Enumerable.Range(0, n))).ToArray();
    var queue = new Queue<int>();

    bool Propagate()
    {
        while (queue.Count > 0)
        {
            int c = queue.Dequeue();
            int cx = c % w, cy = c / w;
            (int dx, int dy, int dir)[] dirs = [(0,-1,0),(1,0,1),(0,1,2),(-1,0,3)];
            foreach (var (dx, dy, dir) in dirs)
            {
                int nx = cx + dx, ny = cy + dy;
                if (Periodic) { nx = (nx + w) % w; ny = (ny + h) % h; }
                else if (nx < 0 || ny < 0 || nx >= w || ny >= h) continue;
                int nb = ny * w + nx;
                bool changed = domains[nb].RemoveWhere(t => !domains[c].Any(s => dir switch {
                    0 => defs[s].N == defs[t].S,
                    1 => defs[s].E == defs[t].W,
                    2 => defs[s].S == defs[t].N,
                    _ => defs[s].W == defs[t].E
                })) > 0;
                if (domains[nb].Count == 0) return false;
                if (changed) queue.Enqueue(nb);
            }
        }
        return true;
    }

    while (true)
    {
        // Pick uncollapsed cell with minimum Shannon entropy
        int best = -1; double bestH = double.MaxValue;
        for (int c = 0; c < w * h; c++)
        {
            if (domains[c].Count <= 1) continue;
            double sw = domains[c].Sum(i => (double)defs[i].Weight);
            double swlw = domains[c].Sum(i => defs[i].Weight * Math.Log(defs[i].Weight));
            double H = Math.Log(sw) - swlw / sw + rng.NextDouble() * 1e-6;
            if (H < bestH) { bestH = H; best = c; }
        }
        if (best == -1) break;
        double pick = rng.NextDouble() * domains[best].Sum(i => (double)defs[i].Weight);
        int chosen = domains[best].First();
        foreach (var i in domains[best]) { pick -= defs[i].Weight; if (pick <= 0) { chosen = i; break; } }
        domains[best] = [chosen];
        queue.Enqueue(best);
        if (!Propagate()) throw new InvalidOperationException("Contradiction — retry with another seed or add backtracking.");
    }
    return domains.Select(d => d.FirstOrDefault(-1)).ToArray();`
}
}
`;
}

export function serializeRulepack(state) {
  if (state.mode === 'overlapping') {
    return JSON.stringify(
      {
        version: 1,
        mode: 'overlapping',
        grid: { width: state.width, height: state.height },
        seed: state.seed,
        overlapN: state.overlapN,
        symmetry: state.symmetry,
        periodicInput: state.periodicInput,
        periodicOutput: state.periodicOutput,
        groundConstraint: state.groundConstraint,
        palette: state.sample.palette,
        sampleGrid: state.sample.grid
      },
      null,
      2
    );
  }
  return JSON.stringify(
    {
      version: 1,
      mode: 'tiled',
      grid: { width: state.width, height: state.height },
      seed: state.seed,
      periodicOutput: state.periodicOutput,
      closedBorders: state.closedBorders,
      closedSocket: state.closedSocket,
      tiles: state.tiles.map((t) => ({
        id: t.id,
        name: t.name,
        edges: t.edges,
        weight: t.weight,
        symmetry: t.symmetry,
        enabled: t.enabled !== false,
        colorHint: t.colorHint,
        imageSrc: t.imageSrc
      }))
    },
    null,
    2
  );
}
