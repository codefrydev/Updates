// Background Web Worker for non-blocking WFC batch gallery generation.
import { WFCSolver } from './wfc-core.js';

let activeJobId = 0;

self.onmessage = (ev) => {
  const msg = ev.data || {};
  if (msg.type === 'cancel') {
    activeJobId++;
    return;
  }
  if (msg.type !== 'batch') return;

  const jobId = ++activeJobId;
  const { model, width, height, solverOptions, seeds } = msg;

  for (let i = 0; i < seeds.length; i++) {
    if (jobId !== activeJobId) return;
    const seed = seeds[i];
    const solver = new WFCSolver(model, width, height, {
      ...solverOptions,
      seed,
      recordTrace: false
    });
    const status = solver.runToEnd(25000);
    self.postMessage({
      type: 'result',
      jobId,
      index: i,
      total: seeds.length,
      seed: solver.seed,
      status,
      steps: solver.steps,
      restarts: solver.restarts,
      backtracks: solver.backtracks,
      collapsed: solver.collapsed
    });
  }
  if (jobId === activeJobId) {
    self.postMessage({ type: 'done', jobId });
  }
};
