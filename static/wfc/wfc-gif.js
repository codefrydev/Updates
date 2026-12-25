// Zero-dependency pure-JS GIF89a animated encoder with LZW compression.
// Uses a shared <=256-color palette (exact for pixel/tile art, uniform 6×6×6 fallback if >256 colors).

function lzwEncode(indices, minCodeSize) {
  const clearCode = 1 << minCodeSize;
  const eoiCode = clearCode + 1;
  const output = [];
  let bitBuf = 0;
  let bitCount = 0;

  function emit(code, size) {
    bitBuf |= code << bitCount;
    bitCount += size;
    while (bitCount >= 8) {
      output.push(bitBuf & 0xff);
      bitBuf >>>= 8;
      bitCount -= 8;
    }
  }

  let codeSize = minCodeSize + 1;
  let nextCode = eoiCode + 1;
  let dict = new Map();

  const reset = () => {
    dict = new Map();
    codeSize = minCodeSize + 1;
    nextCode = eoiCode + 1;
  };

  emit(clearCode, codeSize);
  let prefix = indices[0];
  for (let i = 1; i < indices.length; i++) {
    const k = indices[i];
    const key = (prefix << 9) | k;
    const found = dict.get(key);
    if (found !== undefined) {
      prefix = found;
    } else {
      emit(prefix, codeSize);
      if (nextCode < 4096) {
        dict.set(key, nextCode++);
        if (nextCode > 1 << codeSize && codeSize < 12) {
          codeSize++;
        }
      } else {
        emit(clearCode, codeSize);
        reset();
      }
      prefix = k;
    }
  }
  emit(prefix, codeSize);
  emit(eoiCode, codeSize);
  if (bitCount > 0) output.push(bitBuf & 0xff);
  return new Uint8Array(output);
}

function buildGlobalPalette(framesRgba) {
  const counts = new Map();
  for (const rgba of framesRgba) {
    for (let i = 0; i < rgba.length; i += 4) {
      const r = rgba[i];
      const g = rgba[i + 1];
      const b = rgba[i + 2];
      // Quantize mildly (step 4) to merge negligible antialiasing noise
      const key = ((r & 0xfc) << 16) | ((g & 0xfc) << 8) | (b & 0xfc);
      counts.set(key, (counts.get(key) || 0) + 1);
    }
  }

  if (counts.size <= 256) {
    const palette = Array.from(counts.keys()).map((k) => [(k >> 16) & 255, (k >> 8) & 255, k & 255]);
    return palette;
  }

  // Fallback: top 40 most frequent + 6×6×6 web cube (216 colors) = <=256 colors
  const palette = [];
  const levels = [0, 51, 102, 153, 204, 255];
  for (const r of levels) {
    for (const g of levels) {
      for (const b of levels) {
        palette.push([r, g, b]);
      }
    }
  }
  const top = Array.from(counts.entries())
    .sort((a, b) => b[1] - a[1])
    .slice(0, 40)
    .map(([k]) => [(k >> 16) & 255, (k >> 8) & 255, k & 255]);
  for (const c of top) {
    if (palette.length < 256) palette.push(c);
  }
  return palette;
}

function mapFrameToIndices(rgba, palette, cache) {
  const out = new Uint8Array(rgba.length / 4);
  for (let i = 0, p = 0; i < rgba.length; i += 4, p++) {
    const r = rgba[i];
    const g = rgba[i + 1];
    const b = rgba[i + 2];
    const key = (r << 16) | (g << 8) | b;
    let idx = cache.get(key);
    if (idx === undefined) {
      let best = 0;
      let bestD = Infinity;
      for (let k = 0; k < palette.length; k++) {
        const dr = r - palette[k][0];
        const dg = g - palette[k][1];
        const db = b - palette[k][2];
        const d = dr * dr + dg * dg + db * db;
        if (d < bestD) {
          bestD = d;
          best = k;
          if (d === 0) break;
        }
      }
      idx = best;
      if (cache.size < 65536) cache.set(key, idx);
    }
    out[p] = idx;
  }
  return out;
}

// frames: [{ data: Uint8ClampedArray (RGBA), delayCs: number (centiseconds) }]
export function encodeAnimatedGif(width, height, frames, loopCount = 0) {
  const palette = buildGlobalPalette(frames.map((f) => f.data));
  const colorTableBits = Math.max(1, Math.min(7, Math.ceil(Math.log2(Math.max(2, palette.length))) - 1));
  const colorTableSize = 1 << (colorTableBits + 1);
  const minCodeSize = Math.max(2, colorTableBits + 1);

  const chunks = [];
  const pushBytes = (arr) => chunks.push(arr instanceof Uint8Array ? arr : new Uint8Array(arr));
  const pushStr = (s) => pushBytes(Array.from(s, (c) => c.charCodeAt(0)));
  const u16 = (v) => [v & 0xff, (v >> 8) & 0xff];

  // Header
  pushStr('GIF89a');
  // Logical Screen Descriptor
  pushBytes([...u16(width), ...u16(height), 0x80 | (colorTableBits << 4) | colorTableBits, 0, 0]);
  // Global Color Table
  const gct = new Uint8Array(colorTableSize * 3);
  for (let i = 0; i < palette.length; i++) {
    gct[i * 3] = palette[i][0];
    gct[i * 3 + 1] = palette[i][1];
    gct[i * 3 + 2] = palette[i][2];
  }
  pushBytes(gct);

  // NETSCAPE2.0 looping extension
  pushBytes([0x21, 0xff, 0x0b]);
  pushStr('NETSCAPE2.0');
  pushBytes([0x03, 0x01, ...u16(loopCount), 0x00]);

  const colorCache = new Map();
  for (const frame of frames) {
    const delay = Math.max(2, Math.round(frame.delayCs || 6));
    // Graphic Control Extension
    pushBytes([0x21, 0xf9, 0x04, 0x00, ...u16(delay), 0x00, 0x00]);
    // Image Descriptor
    pushBytes([0x2c, 0x00, 0x00, 0x00, 0x00, ...u16(width), ...u16(height), 0x00]);
    // LZW Image Data
    const indices = mapFrameToIndices(frame.data, palette, colorCache);
    const compressed = lzwEncode(indices, minCodeSize);
    pushBytes([minCodeSize]);
    for (let i = 0; i < compressed.length; i += 255) {
      const sub = compressed.subarray(i, Math.min(i + 255, compressed.length));
      pushBytes([sub.length]);
      pushBytes(sub);
    }
    pushBytes([0x00]);
  }

  // Trailer
  pushBytes([0x3b]);

  let total = 0;
  for (const c of chunks) total += c.length;
  const result = new Uint8Array(total);
  let offset = 0;
  for (const c of chunks) {
    result.set(c, offset);
    offset += c.length;
  }
  return result;
}
