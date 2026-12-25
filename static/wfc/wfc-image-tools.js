// Client-side image processing helpers:
//   - Load images safely from File / URL into Canvas / ImageData
//   - Auto-detect 4-edge sockets (T/R/B/L) on uploaded tile images
//   - Slice sprite sheets / tile atlases into individual tiles
//   - Downscale & quantize arbitrary images for Overlapping WFC

export function loadImageElement(src) {
  return new Promise((resolve, reject) => {
    const img = new Image();
    img.crossOrigin = 'anonymous';
    img.onload = () => resolve(img);
    img.onerror = () => reject(new Error(`Failed to decode image: ${src.slice(0, 64)}`));
    img.src = src;
  });
}

export function readFileAsDataUrl(file) {
  return new Promise((resolve, reject) => {
    const reader = new FileReader();
    reader.onload = () => resolve(String(reader.result));
    reader.onerror = () => reject(new Error('Failed to read file'));
    reader.readAsDataURL(file);
  });
}

export function readFileAsText(file) {
  return new Promise((resolve, reject) => {
    const reader = new FileReader();
    reader.onload = () => resolve(String(reader.result));
    reader.onerror = () => reject(new Error('Failed to read text file'));
    reader.readAsText(file);
  });
}

function rgbDist(a, b) {
  const dr = a[0] - b[0];
  const dg = a[1] - b[1];
  const db = a[2] - b[2];
  return Math.sqrt(dr * dr + dg * dg + db * db);
}

function rgbToHex(r, g, b) {
  const to = (v) => Math.max(0, Math.min(255, Math.round(v))).toString(16).padStart(2, '0');
  return `#${to(r)}${to(g)}${to(b)}`;
}

function averagePixelBlock(data, w, h, x0, y0, x1, y1) {
  let r = 0, g = 0, b = 0, a = 0, count = 0;
  const xs = Math.max(0, Math.floor(x0));
  const ys = Math.max(0, Math.floor(y0));
  const xe = Math.min(w, Math.max(xs + 1, Math.ceil(x1)));
  const ye = Math.min(h, Math.max(ys + 1, Math.ceil(y1)));
  for (let y = ys; y < ye; y++) {
    for (let x = xs; x < xe; x++) {
      const idx = (y * w + x) * 4;
      const al = data[idx + 3] / 255;
      // Composite transparent over white so PNG alpha edges match cleanly
      r += data[idx] * al + 255 * (1 - al);
      g += data[idx + 1] * al + 255 * (1 - al);
      b += data[idx + 2] * al + 255 * (1 - al);
      a += data[idx + 3];
      count++;
    }
  }
  if (count === 0) return [255, 255, 255, 255];
  return [r / count, g / count, b / count, a / count];
}

// Compute average color hint for superposition blending
export function computeDominantColorHex(canvas) {
  const ctx = canvas.getContext('2d', { willReadFrequently: true });
  const { width, height } = canvas;
  const { data } = ctx.getImageData(0, 0, width, height);
  const avg = averagePixelBlock(data, width, height, 0, 0, width, height);
  return rgbToHex(avg[0], avg[1], avg[2]);
}

// Auto-detect N/E/S/W edge sockets across an array of tile canvases.
// Canonical orientation matches wfc-core.js:
//   N, S sampled Left -> Right
//   E, W sampled Top  -> Bottom
export function autoDetectSockets(tileCanvases, options = {}) {
  const depth = Math.max(1, Math.min(6, Number(options.sampleDepth) || 2));
  const bins = Math.max(1, Math.min(5, Number(options.bins) || 3));
  const tolerance = Math.max(6, Math.min(120, Number(options.tolerance) || 36));

  const clusters = []; // representative RGB arrays
  function colorClusterId(rgb) {
    let bestId = -1;
    let bestDist = Infinity;
    for (let i = 0; i < clusters.length; i++) {
      const d = rgbDist(rgb, clusters[i]);
      if (d < bestDist) {
        bestDist = d;
        bestId = i;
      }
    }
    if (bestId !== -1 && bestDist <= tolerance) {
      return bestId;
    }
    const id = clusters.length;
    clusters.push([rgb[0], rgb[1], rgb[2]]);
    return id;
  }

  const socketMap = new Map();
  let nextSocket = 0;
  function internEdge(sig) {
    if (socketMap.has(sig)) return socketMap.get(sig);
    const id = String(nextSocket++);
    socketMap.set(sig, id);
    return id;
  }

  const results = [];
  let warningCount = 0;

  for (const canvas of tileCanvases) {
    const w = canvas.width;
    const h = canvas.height;
    const ctx = canvas.getContext('2d', { willReadFrequently: true });
    const { data } = ctx.getImageData(0, 0, w, h);

    const sampleHorizontal = (isBottom) => {
      const y0 = isBottom ? Math.max(0, h - depth) : 0;
      const y1 = isBottom ? h : Math.min(h, depth);
      const out = [];
      for (let i = 0; i < bins; i++) {
        const x0 = (i / bins) * w;
        const x1 = ((i + 1) / bins) * w;
        out.push(colorClusterId(averagePixelBlock(data, w, h, x0, y0, x1, y1)));
      }
      return out.join('-');
    };

    const sampleVertical = (isRight) => {
      const x0 = isRight ? Math.max(0, w - depth) : 0;
      const x1 = isRight ? w : Math.min(w, depth);
      const out = [];
      for (let i = 0; i < bins; i++) {
        const y0 = (i / bins) * h;
        const y1 = ((i + 1) / bins) * h;
        out.push(colorClusterId(averagePixelBlock(data, w, h, x0, y0, x1, y1)));
      }
      return out.join('-');
    };

    results.push({
      edges: {
        N: internEdge(sampleHorizontal(false)),
        E: internEdge(sampleVertical(true)),
        S: internEdge(sampleHorizontal(true)),
        W: internEdge(sampleVertical(false))
      },
      colorHint: computeDominantColorHex(canvas)
    });
  }

  if (socketMap.size > tileCanvases.length * 2.5) {
    warningCount = socketMap.size;
  }

  return {
    results,
    socketCount: socketMap.size,
    noisyWarning: warningCount > 0
  };
}

// Slice a sprite sheet / tile atlas into individual tile objects
export function sliceSpriteSheet(img, options = {}) {
  const tileW = Math.max(4, Number(options.tileW) || 32);
  const tileH = Math.max(4, Number(options.tileH) || 32);
  const margin = Math.max(0, Number(options.margin) || 0);
  const spacing = Math.max(0, Number(options.spacing) || 0);
  const skipEmpty = options.skipEmpty !== false;
  const dedupe = options.dedupe !== false;
  const maxTiles = Number(options.maxTiles) || 64;

  const sheet = document.createElement('canvas');
  sheet.width = img.naturalWidth || img.width;
  sheet.height = img.naturalHeight || img.height;
  const sCtx = sheet.getContext('2d', { willReadFrequently: true });
  sCtx.drawImage(img, 0, 0);

  const cols = Math.floor((sheet.width - margin * 2 + spacing) / (tileW + spacing));
  const rows = Math.floor((sheet.height - margin * 2 + spacing) / (tileH + spacing));
  const seen = new Set();
  const canvases = [];
  const names = [];

  for (let r = 0; r < rows && canvases.length < maxTiles; r++) {
    for (let c = 0; c < cols && canvases.length < maxTiles; c++) {
      const sx = margin + c * (tileW + spacing);
      const sy = margin + r * (tileH + spacing);
      const tileCanvas = document.createElement('canvas');
      tileCanvas.width = tileW;
      tileCanvas.height = tileH;
      const tCtx = tileCanvas.getContext('2d', { willReadFrequently: true });
      tCtx.imageSmoothingEnabled = false;
      tCtx.drawImage(sheet, sx, sy, tileW, tileH, 0, 0, tileW, tileH);

      const { data } = tCtx.getImageData(0, 0, tileW, tileH);
      let hasVisible = false;
      for (let i = 3; i < data.length; i += 4) {
        if (data[i] > 16) {
          hasVisible = true;
          break;
        }
      }
      if (skipEmpty && !hasVisible) continue;

      const url = tileCanvas.toDataURL('image/png');
      if (dedupe && seen.has(url)) continue;
      seen.add(url);
      canvases.push(tileCanvas);
      names.push(`T_${r}_${c}`);
    }
  }

  return { cols, rows, canvases, names };
}

// Convert uploaded images directly to canvases normalized to a square working tile size
export async function imagesToTileCanvases(items, maxDim = 64) {
  const out = [];
  for (const item of items) {
    const img = await loadImageElement(item.src);
    const size = Math.min(maxDim, Math.max(img.naturalWidth || maxDim, img.naturalHeight || maxDim));
    const c = document.createElement('canvas');
    c.width = size;
    c.height = size;
    const ctx = c.getContext('2d', { willReadFrequently: true });
    ctx.imageSmoothingEnabled = size >= 32;
    ctx.drawImage(img, 0, 0, size, size);
    out.push({ canvas: c, name: item.name, src: c.toDataURL('image/png') });
  }
  return out;
}

// Downscale and quantize any image into a palette-indexed 2D grid for Overlapping WFC
export function quantizeImageToSample(img, options = {}) {
  const targetMax = Math.max(6, Math.min(32, Number(options.sampleSize) || 14));
  const maxColors = Math.max(2, Math.min(16, Number(options.maxColors) || 6));
  const nearest = options.nearest !== false;

  const srcW = img.naturalWidth || img.width;
  const srcH = img.naturalHeight || img.height;
  const scale = Math.min(1, targetMax / Math.max(srcW, srcH));
  const w = Math.max(4, Math.round(srcW * scale));
  const h = Math.max(4, Math.round(srcH * scale));

  const c = document.createElement('canvas');
  c.width = w;
  c.height = h;
  const ctx = c.getContext('2d', { willReadFrequently: true });
  ctx.imageSmoothingEnabled = !nearest;
  ctx.imageSmoothingQuality = nearest ? 'low' : 'high';
  ctx.fillStyle = '#ffffff';
  ctx.fillRect(0, 0, w, h);
  ctx.drawImage(img, 0, 0, w, h);

  const { data } = ctx.getImageData(0, 0, w, h);
  const pixels = [];
  const exactMap = new Map();
  for (let i = 0; i < w * h; i++) {
    const r = data[i * 4];
    const g = data[i * 4 + 1];
    const b = data[i * 4 + 2];
    pixels.push([r, g, b]);
    const key = (r << 16) | (g << 8) | b;
    exactMap.set(key, (exactMap.get(key) || 0) + 1);
  }

  // If image already fits in maxColors, preserve exact palette!
  let paletteRgb;
  if (exactMap.size <= maxColors) {
    paletteRgb = Array.from(exactMap.entries())
      .sort((a, b) => b[1] - a[1])
      .map(([k]) => [(k >> 16) & 255, (k >> 8) & 255, k & 255]);
  } else {
    // Deterministic k-means++ style initialization (farthest-point spread)
    const sorted = Array.from(exactMap.entries()).sort((a, b) => b[1] - a[1]);
    const first = sorted[0][0];
    paletteRgb = [[(first >> 16) & 255, (first >> 8) & 255, first & 255]];

    while (paletteRgb.length < maxColors) {
      let bestColor = null;
      let bestScore = -1;
      for (const [k, count] of sorted.slice(0, 128)) {
        const rgb = [(k >> 16) & 255, (k >> 8) & 255, k & 255];
        let minD = Infinity;
        for (const p of paletteRgb) {
          const d = rgbDist(rgb, p);
          if (d < minD) minD = d;
        }
        const score = minD * Math.sqrt(count);
        if (score > bestScore) {
          bestScore = score;
          bestColor = rgb;
        }
      }
      if (!bestColor) break;
      paletteRgb.push(bestColor);
    }

    // 10 iterations of k-means refinement
    const assign = new Int32Array(pixels.length);
    for (let iter = 0; iter < 10; iter++) {
      const sumR = new Float64Array(paletteRgb.length);
      const sumG = new Float64Array(paletteRgb.length);
      const sumB = new Float64Array(paletteRgb.length);
      const cnt = new Int32Array(paletteRgb.length);
      for (let i = 0; i < pixels.length; i++) {
        let bestK = 0;
        let bestD = Infinity;
        for (let k = 0; k < paletteRgb.length; k++) {
          const d = rgbDist(pixels[i], paletteRgb[k]);
          if (d < bestD) {
            bestD = d;
            bestK = k;
          }
        }
        assign[i] = bestK;
        sumR[bestK] += pixels[i][0];
        sumG[bestK] += pixels[i][1];
        sumB[bestK] += pixels[i][2];
        cnt[bestK]++;
      }
      for (let k = 0; k < paletteRgb.length; k++) {
        if (cnt[k] > 0) {
          paletteRgb[k][0] = sumR[k] / cnt[k];
          paletteRgb[k][1] = sumG[k] / cnt[k];
          paletteRgb[k][2] = sumB[k] / cnt[k];
        }
      }
    }
  }

  const palette = paletteRgb.map((c) => rgbToHex(c[0], c[1], c[2]));
  const grid = [];
  for (let y = 0; y < h; y++) {
    const row = [];
    for (let x = 0; x < w; x++) {
      const p = pixels[y * w + x];
      let bestK = 0;
      let bestD = Infinity;
      for (let k = 0; k < paletteRgb.length; k++) {
        const d = rgbDist(p, paletteRgb[k]);
        if (d < bestD) {
          bestD = d;
          bestK = k;
        }
      }
      row.push(bestK);
    }
    grid.push(row);
  }

  return { width: w, height: h, palette, grid, previewCanvas: c };
}

export function renderSampleToDataUrl(grid, palette, scale = 8) {
  const h = grid.length;
  const w = h > 0 ? grid[0].length : 0;
  const c = document.createElement('canvas');
  c.width = w * scale;
  c.height = h * scale;
  const ctx = c.getContext('2d');
  for (let y = 0; y < h; y++) {
    for (let x = 0; x < w; x++) {
      ctx.fillStyle = palette[grid[y][x]] || '#000000';
      ctx.fillRect(x * scale, y * scale, scale, scale);
    }
  }
  return c.toDataURL('image/png');
}
