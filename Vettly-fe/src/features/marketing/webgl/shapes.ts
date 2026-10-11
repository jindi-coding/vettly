import type { ChapterId } from "@/features/marketing/data/chapters";

/**
 * The forms the point field lands on, one per act.
 *
 * Nothing here is a stock asset. The subject is the product's own paper: the
 * ID card in a wallet, the fingerprint that says the card is yours, the stack
 * of certificates, and the seal that says it all checked out. Each is drawn
 * once into an offscreen 2D canvas and sampled for opaque pixels, so every
 * form comes from the same sampler and the buffers can never drift out of
 * length.
 *
 * Every generator is deterministic: same count in, same buffer out.
 */

const RASTER = 320;

type Random = () => number;

/** Small, fast, deterministic PRNG. */
function mulberry32(seed: number): Random {
  let state = seed >>> 0;

  return () => {
    state = (state + 0x6d2b79f5) >>> 0;
    let t = state;
    t = Math.imul(t ^ (t >>> 15), t | 1);
    t ^= t + Math.imul(t ^ (t >>> 7), t | 61);
    return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
  };
}

function gaussian(random: Random): number {
  const u = Math.max(random(), 1e-6);
  const v = random();
  return Math.sqrt(-2 * Math.log(u)) * Math.cos(Math.PI * 2 * v);
}

type Draw = (ctx: CanvasRenderingContext2D, s: number) => void;

function roundedRect(
  ctx: CanvasRenderingContext2D,
  x: number,
  y: number,
  w: number,
  h: number,
  r: number
): void {
  ctx.beginPath();
  ctx.moveTo(x + r, y);
  ctx.lineTo(x + w - r, y);
  ctx.arc(x + w - r, y + r, r, -Math.PI / 2, 0);
  ctx.lineTo(x + w, y + h - r);
  ctx.arc(x + w - r, y + h - r, r, 0, Math.PI / 2);
  ctx.lineTo(x + r, y + h);
  ctx.arc(x + r, y + h - r, r, Math.PI / 2, Math.PI);
  ctx.lineTo(x, y + r);
  ctx.arc(x + r, y + r, r, Math.PI, Math.PI * 1.5);
  ctx.closePath();
}

/** 00 — the ID card. Frame, photo well, the lines of print, a chip. */
const drawCard: Draw = (ctx, s) => {
  const w = s * 0.78;
  const h = w * 0.63;
  const x = (s - w) / 2;
  const y = (s - h) / 2;
  const r = s * 0.035;

  ctx.strokeStyle = "#fff";
  ctx.fillStyle = "#fff";
  ctx.lineWidth = s * 0.02;
  roundedRect(ctx, x, y, w, h, r);
  ctx.stroke();

  // Photo well, filled: the face is the densest part of the card.
  const pw = w * 0.27;
  const ph = h * 0.5;
  const px = x + w * 0.08;
  const py = y + h * 0.26;
  roundedRect(ctx, px, py, pw, ph, s * 0.012);
  ctx.fill();

  // Head and shoulders knocked out of the well.
  ctx.globalCompositeOperation = "destination-out";
  ctx.beginPath();
  ctx.arc(px + pw / 2, py + ph * 0.38, pw * 0.2, 0, Math.PI * 2);
  ctx.fill();
  ctx.beginPath();
  ctx.ellipse(px + pw / 2, py + ph * 0.95, pw * 0.36, ph * 0.3, 0, Math.PI, 0);
  ctx.fill();
  ctx.globalCompositeOperation = "source-over";

  // Lines of print.
  const lx = px + pw + w * 0.07;
  const widths = [0.42, 0.3, 0.36, 0.22];
  widths.forEach((frac, index) => {
    ctx.fillRect(lx, py + index * (ph * 0.27), w * frac, s * 0.014);
  });

  // Header strip and chip.
  ctx.fillRect(x + w * 0.08, y + h * 0.11, w * 0.5, s * 0.016);
  roundedRect(ctx, x + w * 0.8, y + h * 0.1, w * 0.12, h * 0.15, s * 0.006);
  ctx.stroke();
};

/** 01 — a fingerprint. Concentric arcs, broken the way a real print is. */
const drawPrint: Draw = (ctx, s) => {
  const random = mulberry32(0x7e11);
  const cx = s * 0.5;
  const cy = s * 0.52;
  ctx.strokeStyle = "#fff";
  ctx.lineWidth = s * 0.014;
  ctx.lineCap = "round";

  const rings = 11;
  for (let ring = 0; ring < rings; ring += 1) {
    const rx = s * (0.06 + ring * 0.035);
    const ry = rx * 1.28;
    // Two or three gaps per ridge, never in the same place twice.
    const gaps = 2 + Math.floor(random() * 2);
    const gapAt: number[] = [];
    for (let g = 0; g < gaps; g += 1) gapAt.push(random() * Math.PI * 2);

    let start = 0;
    const step = Math.PI / 90;
    let drawing = true;
    ctx.beginPath();
    for (let a = 0; a <= Math.PI * 2 + 1e-6; a += step) {
      const inGap = gapAt.some(
        (g) => Math.abs(((a - g + Math.PI) % (Math.PI * 2)) - Math.PI) < 0.18
      );
      const wobble = 1 + Math.sin(a * 3 + ring) * 0.02;
      const px = cx + Math.cos(a) * rx * wobble;
      const py = cy + Math.sin(a) * ry * wobble;
      if (inGap) {
        if (drawing) {
          ctx.stroke();
          drawing = false;
        }
        start = a;
        continue;
      }
      if (!drawing) {
        ctx.beginPath();
        ctx.moveTo(px, py);
        drawing = true;
        continue;
      }
      ctx.lineTo(px, py);
    }
    if (drawing) ctx.stroke();
    void start;
  }

  // The core: a short vertical whorl.
  ctx.beginPath();
  ctx.moveTo(cx, cy - s * 0.045);
  ctx.lineTo(cx, cy + s * 0.045);
  ctx.stroke();
};

/** 02 — the papers. Three sheets, fanned, each with its own lines of print. */
const drawPapers: Draw = (ctx, s) => {
  const w = s * 0.46;
  const h = w * 1.32;
  ctx.strokeStyle = "#fff";
  ctx.fillStyle = "#fff";
  ctx.lineWidth = s * 0.016;

  const sheets = [
    { dx: -0.1, dy: 0.06, rot: -0.14 },
    { dx: 0.0, dy: 0.0, rot: -0.02 },
    { dx: 0.1, dy: -0.05, rot: 0.11 }
  ];

  sheets.forEach((sheet, index) => {
    ctx.save();
    ctx.translate(s * 0.5 + s * sheet.dx, s * 0.5 + s * sheet.dy);
    ctx.rotate(sheet.rot);
    // The sheet on top hides what is under it.
    ctx.globalCompositeOperation = "destination-out";
    ctx.fillRect(-w / 2, -h / 2, w, h);
    ctx.globalCompositeOperation = "source-over";
    ctx.strokeRect(-w / 2, -h / 2, w, h);

    const lines = index === 2 ? 7 : 5;
    for (let i = 0; i < lines; i += 1) {
      const frac = i === 0 ? 0.55 : 0.36 + ((i * 37) % 30) / 100;
      ctx.fillRect(-w * 0.36, -h * 0.34 + i * (h * 0.11), w * frac, s * 0.011);
    }
    // A stamp in the corner of the top sheet.
    if (index === 2) {
      ctx.beginPath();
      ctx.arc(w * 0.22, h * 0.3, w * 0.14, 0, Math.PI * 2);
      ctx.stroke();
    }
    ctx.restore();
  });
};

/** 03 — the Vettly seal: the hexagonal shield with the check inside it. */
const drawMark: Draw = (ctx, s) => {
  // Path data is the mark's own, from `VettlyMark.tsx`, scaled from 64 units.
  const k = (s * 0.86) / 64;
  const ox = (s - 64 * k) / 2;
  const oy = (s - 64 * k) / 2;
  const P = (x: number, y: number): [number, number] => [ox + x * k, oy + y * k];

  ctx.strokeStyle = "#fff";
  ctx.lineJoin = "round";
  ctx.lineCap = "square";

  const outer: [number, number][] = [P(32, 3), P(57, 17), P(57, 47), P(32, 61), P(7, 47), P(7, 17)];
  ctx.lineWidth = 3.2 * k;
  ctx.beginPath();
  outer.forEach(([x, y], i) => (i === 0 ? ctx.moveTo(x, y) : ctx.lineTo(x, y)));
  ctx.closePath();
  ctx.stroke();

  const inner: [number, number][] = [
    P(32, 11.5),
    P(49.5, 21.3),
    P(49.5, 42.7),
    P(32, 52.5),
    P(14.5, 42.7),
    P(14.5, 21.3)
  ];
  ctx.lineWidth = 1.5 * k;
  ctx.beginPath();
  inner.forEach(([x, y], i) => (i === 0 ? ctx.moveTo(x, y) : ctx.lineTo(x, y)));
  ctx.closePath();
  ctx.stroke();

  ctx.lineWidth = 4.6 * k;
  ctx.beginPath();
  const [ax, ay] = P(21.5, 32.4);
  const [bx, by] = P(28.9, 39.8);
  const [cx, cy] = P(43, 24.5);
  ctx.moveTo(ax, ay);
  ctx.lineTo(bx, by);
  ctx.lineTo(cx, cy);
  ctx.stroke();
};

const DRAWINGS: Partial<Record<ChapterId, Draw>> = {
  card: drawCard,
  face: drawPrint,
  papers: drawPapers,
  mark: drawMark
};

/**
 * Rasterises one drawing and scatters `count` points over its opaque pixels.
 * Positions come out in a -1..1 box with a little depth, so every sampled form
 * shares one world volume.
 */
function sampleDrawing(id: ChapterId, draw: Draw, count: number, seed: number): Float32Array {
  const positions = new Float32Array(count * 3);
  const random = mulberry32(seed);

  const canvas = document.createElement("canvas");
  canvas.width = RASTER;
  canvas.height = RASTER;
  const ctx = canvas.getContext("2d", { willReadFrequently: true });

  if (!ctx) {
    // A browser with no 2D context. A ring keeps the buffer lengths honest.
    for (let i = 0; i < count; i += 1) {
      const a = (i / count) * Math.PI * 2;
      positions[i * 3] = Math.cos(a) * 0.7;
      positions[i * 3 + 1] = Math.sin(a) * 0.7;
      positions[i * 3 + 2] = 0;
    }
    return positions;
  }

  ctx.clearRect(0, 0, RASTER, RASTER);
  draw(ctx, RASTER);
  const { data } = ctx.getImageData(0, 0, RASTER, RASTER);

  const hits: number[] = [];
  for (let i = 0; i < RASTER * RASTER; i += 1) {
    if (data[i * 4 + 3]! > 110) hits.push(i);
  }

  // A sliver of the cloud hangs loose around the form as dust, so the shape
  // reads as gathered out of a field rather than stamped on the page.
  const dustFrom = Math.floor(count * 0.94);

  for (let i = 0; i < count; i += 1) {
    const o = i * 3;

    if (i >= dustFrom || hits.length === 0) {
      positions[o] = (random() * 2 - 1) * 1.35;
      positions[o + 1] = (random() * 2 - 1) * 1.35;
      positions[o + 2] = (random() - 0.5) * 1.2;
      continue;
    }

    const hit = hits[Math.floor(random() * hits.length)]!;
    const px = hit % RASTER;
    const py = Math.floor(hit / RASTER);
    // Jitter inside the pixel so the raster grid never shows.
    positions[o] = ((px + random()) / RASTER - 0.5) * 2;
    positions[o + 1] = -((py + random()) / RASTER - 0.5) * 2;
    positions[o + 2] = gaussian(random) * 0.05;
  }

  void id;
  return positions;
}

/** One buffer per act, in act order. Index matches `chapters[i].index`. */
export function buildShapes(count: number): Float32Array[] {
  return [
    sampleDrawing("card", DRAWINGS.card!, count, 0x7e10),
    sampleDrawing("face", DRAWINGS.face!, count, 0x7e11),
    sampleDrawing("papers", DRAWINGS.papers!, count, 0x7e12),
    sampleDrawing("mark", DRAWINGS.mark!, count, 0x7e14)
  ];
}

/** One seed per point: drift phase and a 0..1 weight nothing else shares. */
export function buildSeeds(count: number): Float32Array {
  const random = mulberry32(0x5eed);
  const seeds = new Float32Array(count * 2);
  for (let i = 0; i < count; i += 1) {
    seeds[i * 2] = random() * Math.PI * 2;
    seeds[i * 2 + 1] = random();
  }
  return seeds;
}
