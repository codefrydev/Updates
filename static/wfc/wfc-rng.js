// Deterministic seeded PRNG (mulberry32) and helpers shared by UI, worker, and tests.

export function normalizeSeed(input) {
  if (typeof input === 'number' && Number.isFinite(input)) {
    return (input >>> 0) || 1;
  }
  const str = String(input ?? '').trim();
  if (!str) return randomSeed();
  if (/^\d+$/.test(str)) {
    return (Number(str) >>> 0) || 1;
  }
  // FNV-1a 32-bit hash for arbitrary string seeds
  let h = 2166136261 >>> 0;
  for (let i = 0; i < str.length; i++) {
    h ^= str.charCodeAt(i);
    h = Math.imul(h, 16777619) >>> 0;
  }
  return h || 1;
}

export function randomSeed() {
  if (typeof crypto !== 'undefined' && crypto.getRandomValues) {
    const arr = new Uint32Array(1);
    crypto.getRandomValues(arr);
    return arr[0] || 1;
  }
  return ((Math.random() * 0xffffffff) >>> 0) || 1;
}

export function createRng(seed) {
  let a = (seed >>> 0) || 1;
  return {
    next() {
      a = (a + 0x6d2b79f5) >>> 0;
      let t = Math.imul(a ^ (a >>> 15), 1 | a);
      t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t;
      return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
    },
    nextInt(max) {
      return Math.floor(this.next() * max);
    },
    shuffle(arr) {
      for (let i = arr.length - 1; i > 0; i--) {
        const j = this.nextInt(i + 1);
        const tmp = arr[i];
        arr[i] = arr[j];
        arr[j] = tmp;
      }
      return arr;
    }
  };
}
