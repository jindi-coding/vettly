#!/usr/bin/env node
/**
 * Vettly marketing asset generator — Daylight art direction.
 *
 * Writes every generated visual under public/marketing:
 *   mark.svg          64x64 brand mark, currentColor
 *   wordmark.svg      320x64 mark + "Vettly" drawn as paths
 *   hero-poster.svg   1920x1080 still that stands in for the WebGL hero
 *   og.svg            1200x630 link preview
 *
 * The props are the same objects the live scene paints at runtime
 * (src/features/marketing/webgl/textures), redrawn here in SVG at the same
 * proportions so the poster reads as a frozen frame of the hero rather than a
 * separate illustration.
 *
 * Zero dependencies. Deterministic: every random value comes from a seeded
 * mulberry32, so re-running produces byte-identical files.
 */

import { mkdirSync, readdirSync, rmSync, writeFileSync } from "node:fs";
import { dirname, join, relative } from "node:path";
import { fileURLToPath } from "node:url";

/* ------------------------------------------------------------------ paths */

const HERE = dirname(fileURLToPath(import.meta.url));
const ROOT = join(HERE, "..");
const OUT_DIR = join(ROOT, "public", "marketing");

/** Everything else under public/marketing is swept away on each run. */
const EXPECTED = ["mark.svg", "wordmark.svg", "hero-poster.svg", "og.svg"];

/* ---------------------------------------------------------------- palette */

/** Mirrors `palette` in webgl/textures/primitives.ts. Nothing else is allowed. */
const C = {
  paper: "#FBF7F1",
  card: "#FFFFFF",
  soft: "#F5EEE5",
  line: "#E7DCCE",
  lineStrong: "#D5C6B3",
  body: "#4A5A72",
  ink: "#16233B",
  green: "#0F9D71",
  greenDeep: "#0B7A58",
  amber: "#E9922B"
};

/** One family everywhere. No display face, no monospace, no tracking. */
const FONT = "system-ui, sans-serif";

/* ------------------------------------------------------------- primitives */

/** Deterministic PRNG. Same seed always yields the same stream. */
function mulberry32(seed) {
  let a = seed >>> 0;
  return function next() {
    a = (a + 0x6d2b79f5) | 0;
    let t = Math.imul(a ^ (a >>> 15), 1 | a);
    t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t;
    return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
  };
}

/** Fixed-precision number formatting so floats never drift between runs. */
function f(value) {
  if (typeof value !== "number") return value;
  if (!Number.isFinite(value)) return 0;
  const rounded = Math.round(value * 1000) / 1000;
  return Object.is(rounded, -0) ? 0 : rounded;
}

function escAttr(value) {
  return String(value)
    .replace(/&/g, "&amp;")
    .replace(/</g, "&lt;")
    .replace(/>/g, "&gt;")
    .replace(/"/g, "&quot;");
}

function escText(value) {
  return String(value).replace(/&/g, "&amp;").replace(/</g, "&lt;").replace(/>/g, "&gt;");
}

function attrString(attributes) {
  let out = "";
  for (const [key, raw] of Object.entries(attributes)) {
    if (raw === undefined || raw === null || raw === false || raw === "") continue;
    out += ` ${key}="${escAttr(f(raw))}"`;
  }
  return out;
}

function flatten(children) {
  if (children === undefined || children === null) return null;
  if (Array.isArray(children)) {
    const parts = children
      .flat(8)
      .filter((part) => part !== null && part !== undefined && part !== false && part !== "");
    return parts.join("");
  }
  return String(children);
}

/** Build an element. Omit children for a self-closing tag. */
function el(name, attributes = {}, children) {
  const body = flatten(children);
  if (body === null) return `<${name}${attrString(attributes)}/>`;
  return `<${name}${attrString(attributes)}>${body}</${name}>`;
}

function points(list) {
  return list.map(([x, y]) => `${f(x)},${f(y)}`).join(" ");
}

function polar(cx, cy, r, deg) {
  const a = (deg * Math.PI) / 180;
  return [cx + r * Math.cos(a), cy + r * Math.sin(a)];
}

/** Arc between two angles on a circle, as a path fragment. */
function arcTo(cx, cy, r, fromDeg, toDeg) {
  const [x0, y0] = polar(cx, cy, r, fromDeg);
  const [x1, y1] = polar(cx, cy, r, toDeg);
  const large = Math.abs(toDeg - fromDeg) > 180 ? 1 : 0;
  const sweep = toDeg > fromDeg ? 1 : 0;
  return `M ${f(x0)} ${f(y0)} A ${f(r)} ${f(r)} 0 ${large} ${sweep} ${f(x1)} ${f(y1)}`;
}

/* ------------------------------------------------------------ doc builder */

function createDoc({ w, h, ns }) {
  const defs = [];
  const body = [];
  const filters = new Map();
  let counter = 0;

  return {
    w,
    h,
    /** Unique id inside this document. */
    uid(prefix) {
      counter += 1;
      return `${ns}-${prefix}-${counter}`;
    },
    def(chunk) {
      defs.push(chunk);
      return chunk;
    },
    add(chunk) {
      body.push(chunk);
    },
    /** One blur filter per radius, shared by every shadow that asks for it. */
    blur(deviation) {
      const key = f(deviation);
      const existing = filters.get(key);
      if (existing) return existing;
      const id = `${ns}-blur-${String(key).replace(".", "_")}`;
      defs.push(
        el(
          "filter",
          {
            id,
            x: "-45%",
            y: "-45%",
            width: "190%",
            height: "200%",
            "color-interpolation-filters": "sRGB"
          },
          el("feGaussianBlur", { stdDeviation: key })
        )
      );
      filters.set(key, id);
      return id;
    },
    toSvg() {
      const open =
        `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 ${f(w)} ${f(h)}"` +
        ` width="${f(w)}" height="${f(h)}" role="img">`;
      const defsBlock = defs.length ? `\n${el("defs", {}, defs.join("\n"))}` : "";
      return `${open}${defsBlock}\n${body.join("\n")}\n</svg>\n`;
    }
  };
}

function linGrad(id, stops, { x1 = 0, y1 = 0, x2 = 0, y2 = 1 } = {}) {
  return el(
    "linearGradient",
    { id, x1, y1, x2, y2 },
    stops.map(([offset, color, alpha]) =>
      el("stop", { offset, "stop-color": color, "stop-opacity": alpha === undefined ? 1 : alpha })
    )
  );
}

function radGrad(id, stops, { cx = 0.5, cy = 0.5, r = 0.5 } = {}) {
  return el(
    "radialGradient",
    { id, cx, cy, r },
    stops.map(([offset, color, alpha]) =>
      el("stop", { offset, "stop-color": color, "stop-opacity": alpha === undefined ? 1 : alpha })
    )
  );
}

/* ------------------------------------------------------------ shared bits */

/** Sentence-case text in the one permitted family. */
function text(content, x, y, opts = {}) {
  const { size = 24, weight = 500, fill = C.body, anchor, opacity } = opts;
  return el(
    "text",
    {
      x,
      y,
      "font-family": FONT,
      "font-size": size,
      "font-weight": weight,
      "text-anchor": anchor,
      fill,
      opacity
    },
    escText(content)
  );
}

function hairline(x1, y1, x2, y2, stroke = C.line, width = 1.4, opacity) {
  return el("line", {
    x1,
    y1,
    x2,
    y2,
    stroke,
    "stroke-width": width,
    "stroke-linecap": "round",
    opacity
  });
}

function roundRect(x, y, w, h, r, fill, opacity) {
  return el("rect", { x, y, width: w, height: h, rx: r, fill, opacity });
}

function strokeRect(x, y, w, h, r, stroke, width = 1.4, opacity) {
  return el("rect", {
    x,
    y,
    width: w,
    height: h,
    rx: r,
    fill: "none",
    stroke,
    "stroke-width": width,
    opacity
  });
}

/**
 * The base every card-shaped prop sits on: a light rounded face with a warm
 * hairline border. The shadow is cast by the placement helper, not here.
 */
function cardFace(x, y, w, h, r, opts = {}) {
  const { fill = C.card, border = C.line, borderWidth = 1.5 } = opts;
  return [
    roundRect(x, y, w, h, r, fill),
    strokeRect(x + 0.5, y + 0.5, w - 1, h - 1, r, border, borderWidth)
  ];
}

/** A blurred ink shape under a card. Soft, warm-grey, never a halo. */
function softShadow(doc, { w, h, r, blur = 22, dy = 14, opacity = 0.15 }) {
  return el(
    "g",
    { filter: `url(#${doc.blur(blur)})`, opacity },
    roundRect(-w / 2, -h / 2 + dy, w, h, r, C.ink)
  );
}

/**
 * Places a prop drawn in its own design space (the same pixel dimensions the
 * runtime canvas textures use) at a point on the page, scaled and rotated,
 * with a shadow beneath it.
 */
function placeProp(doc, opts) {
  const { cx, cy, rotate = 0, designW, designH, designRadius, width, shadow = {}, draw } = opts;
  const k = width / designW;
  const height = designH * k;
  return el("g", { transform: `translate(${f(cx)} ${f(cy)}) rotate(${f(rotate)})` }, [
    softShadow(doc, {
      w: width * 0.965,
      h: height * 0.955,
      r: designRadius * k,
      blur: shadow.blur ?? Math.max(8, width * 0.035),
      dy: shadow.dy ?? Math.max(6, height * 0.035),
      opacity: shadow.opacity ?? 0.15
    }),
    el("g", { transform: `scale(${f(k)}) translate(${f(-designW / 2)} ${f(-designH / 2)})` }, draw)
  ]);
}

/* ---------------------------------------------------------------- person */

/**
 * A friendly illustrated person: warm head, shoulders, a plain smile. Soft
 * shapes only, and never a likeness of anybody.
 */
function person(doc, opts) {
  const {
    cx,
    cy,
    radius,
    skin = C.lineStrong,
    shirt = C.greenDeep,
    hair = C.ink,
    background = null
  } = opts;

  const r = radius;
  const headR = r * 0.38;
  const headCy = cy - r * 0.26;
  const bodyClip = doc.uid("figure");
  const hairClip = doc.uid("hair");
  const smileR = headR * 0.38;
  const smileCy = headCy + headR * 0.3;

  doc.def(el("clipPath", { id: bodyClip }, el("circle", { cx, cy, r })));
  doc.def(el("clipPath", { id: hairClip }, el("circle", { cx, cy: headCy, r: headR })));

  return el("g", {}, [
    background ? el("circle", { cx, cy, r, fill: background }) : null,
    el("g", { "clip-path": `url(#${bodyClip})` }, [
      el("rect", { x: cx - headR * 0.5, y: headCy, width: headR, height: r * 0.9, fill: skin }),
      roundRect(cx - r * 0.72, cy + r * 0.2, r * 1.44, r * 1.1, r * 0.44, shirt),
      el("circle", { cx, cy: headCy, r: headR, fill: skin }),
      el(
        "g",
        { "clip-path": `url(#${hairClip})` },
        el("ellipse", {
          cx,
          cy: headCy - headR * 0.6,
          rx: headR * 1.04,
          ry: headR * 0.66,
          fill: hair
        })
      ),
      el("circle", {
        cx: cx - headR * 0.32,
        cy: headCy + headR * 0.16,
        r: headR * 0.095,
        fill: C.ink
      }),
      el("circle", {
        cx: cx + headR * 0.32,
        cy: headCy + headR * 0.16,
        r: headR * 0.095,
        fill: C.ink
      }),
      el("path", {
        d: arcTo(cx, smileCy, smileR, 36, 144),
        fill: "none",
        stroke: C.ink,
        "stroke-width": Math.max(1.4, headR * 0.09),
        "stroke-linecap": "round"
      })
    ])
  ]);
}

/* ------------------------------------------------------------------ rows */

/** A muted label with a large readable value under it, over a hairline rule. */
function fieldRow(opts) {
  const {
    x,
    y,
    width,
    label,
    value,
    labelSize = 22,
    valueSize = 38,
    labelColor = C.body,
    valueColor = C.ink,
    rule = true
  } = opts;
  return el("g", {}, [
    text(label, x, y, { size: labelSize, weight: 500, fill: labelColor }),
    text(value, x, y + valueSize + 14, { size: valueSize, weight: 650, fill: valueColor }),
    rule ? hairline(x, y + valueSize + 40, x + width, y + valueSize + 40, C.line, 1.4) : null
  ]);
}

/* ----------------------------------------------------------------- marks */

/** A bare tick stroke, centred on `cx, cy`. */
function tick(cx, cy, size, color = C.green, width = 3) {
  return el("path", {
    d:
      `M ${f(cx - size * 0.4)} ${f(cy + size * 0.02)}` +
      ` L ${f(cx - size * 0.08)} ${f(cy + size * 0.32)}` +
      ` L ${f(cx + size * 0.44)} ${f(cy - size * 0.34)}`,
    fill: "none",
    stroke: color,
    "stroke-width": width,
    "stroke-linecap": "round",
    "stroke-linejoin": "round"
  });
}

/** A filled green disc with a white tick — the "all good" badge. */
function tickBadge(cx, cy, radius, color = C.green) {
  return el("g", {}, [
    el("circle", { cx, cy, r: radius, fill: color }),
    tick(cx, cy, radius * 1.05, C.card, Math.max(2.4, radius * 0.18))
  ]);
}

/** A simple award rosette: scalloped edge, soft centre, one tick. */
function rosette(opts) {
  const { cx, cy, radius, color = C.green, soft = C.paper, petals = 12 } = opts;
  const ribbons = [-1, 1].map((side) =>
    el("polygon", {
      points: points([
        [cx + side * radius * 0.34, cy + radius * 0.5],
        [cx + side * radius * 0.78, cy + radius * 1.62],
        [cx + side * radius * 0.34, cy + radius * 1.42],
        [cx + side * radius * 0.06, cy + radius * 1.66]
      ]),
      fill: color
    })
  );
  const scallops = [];
  for (let i = 0; i < petals; i += 1) {
    const [px, py] = polar(cx, cy, radius * 0.82, (i / petals) * 360);
    scallops.push(el("circle", { cx: px, cy: py, r: radius * 0.26, fill: color }));
  }
  return el("g", {}, [
    ...ribbons,
    ...scallops,
    el("circle", { cx, cy, r: radius * 0.86, fill: color }),
    el("circle", { cx, cy, r: radius * 0.6, fill: soft }),
    tick(cx, cy, radius * 0.72, color, radius * 0.14)
  ]);
}

/** The small "this is an illustration" line every document prop carries. */
function exampleNote(x, y, size = 20, anchor) {
  return text("Example", x, y, { size, weight: 500, fill: C.body, anchor, opacity: 0.72 });
}

/* ---------------------------------------------------- brand mark geometry */

/** Pointy-top hexagon with a chevron check knocked out via evenodd. */
function regularPoly(cx, cy, r, sides, startDeg = -90) {
  const out = [];
  for (let i = 0; i < sides; i += 1) out.push(polar(cx, cy, r, startDeg + (360 / sides) * i));
  return out;
}

const MARK_HEX = regularPoly(32, 32, 26, 6, -90);
const MARK_CHECK = [
  [15.025, 34.975],
  [27.5, 47.45],
  [48.975, 25.975],
  [44.025, 21.025],
  [27.5, 37.55],
  [19.975, 30.025]
];

/** Ink bounds of the mark inside its 64-unit box. */
const MARK_INK = { x: 9.483, y: 6, w: 45.034, h: 52 };

function polyD(pts) {
  return `M ${pts.map(([x, y]) => `${f(x)} ${f(y)}`).join(" L ")} Z`;
}

function markPathD() {
  return `${polyD(MARK_HEX)} ${polyD(MARK_CHECK)}`;
}

function markPath(opts = {}) {
  const { transform, fill = "currentColor" } = opts;
  return el("path", {
    d: markPathD(),
    transform,
    "fill-rule": "evenodd",
    "clip-rule": "evenodd",
    fill
  });
}

/* ------------------------------------------------------------ Vettly type */

/**
 * "Vettly" as a monoline rounded geometric sans, drawn stroke by stroke.
 * Cap height 48, x-height 34, baseline 48, descender 61. Round caps and joins
 * do the rounding, so there is no outline data to keep consistent.
 */
const WORD_CAP = 48;
const WORD_STROKE = 7.8;
/** Rightmost and lowest centreline point in the word, before the cap is added. */
const WORD_EDGE_RIGHT = 199;
const WORD_EDGE_BOTTOM = 61;
const WORD_INK_LEFT = -WORD_STROKE / 2;
const WORD_INK_RIGHT = WORD_EDGE_RIGHT + WORD_STROKE / 2;
const WORD_INK_TOP = -WORD_STROKE / 2;
const WORD_INK_BOTTOM = WORD_EDGE_BOTTOM + WORD_STROKE / 2;

const WORD_GLYPHS = [
  { advance: 38, d: "M 0 0 L 17 48 L 34 0" },
  { advance: 46, d: "M 34 31 A 17 17 0 1 0 26.26 45.26 M 2 31 L 32 31" },
  { advance: 32, d: "M 10 4 L 10 40 Q 10 48 19 48 M 1 16 L 20 16" },
  { advance: 30, d: "M 10 4 L 10 40 Q 10 48 19 48 M 1 16 L 20 16" },
  { advance: 20, d: "M 4 0 L 4 48" },
  { advance: 40, d: "M 0 14 L 18.25 47 M 33 14 L 12 61" }
];

/** The word drawn at cap height 48 with its cap-top-left centreline at 0,0. */
function wordPaths() {
  let cursor = 0;
  const out = [];
  for (const glyph of WORD_GLYPHS) {
    out.push(
      el("path", { d: glyph.d, transform: cursor ? `translate(${f(cursor)} 0)` : undefined })
    );
    cursor += glyph.advance;
  }
  return out;
}

/**
 * Mark and word locked up together. `x, y` is the ink top-left of the mark and
 * the cap top of the word; the mark is centred on the word's cap band.
 */
function lockup(opts) {
  const { x, y, cap, gap = cap * 0.5, color = "currentColor" } = opts;
  const scale = cap / WORD_CAP;
  const markInkH = cap * 1.1;
  const markSize = (markInkH / MARK_INK.h) * 64;
  const markInkW = (MARK_INK.w / 64) * markSize;
  const capCentre = y + cap / 2;
  const markX = x - (MARK_INK.x / 64) * markSize;
  const markY = capCentre - markInkH / 2 - (MARK_INK.y / 64) * markSize;
  const wordX = x + markInkW + gap - WORD_INK_LEFT * scale;

  return {
    width: markInkW + gap + (WORD_INK_RIGHT - WORD_INK_LEFT) * scale,
    height: Math.max(markInkH, (WORD_INK_BOTTOM - WORD_INK_TOP) * scale),
    svg: el("g", {}, [
      markPath({
        fill: color,
        transform: `translate(${f(markX)} ${f(markY)}) scale(${f(markSize / 64)})`
      }),
      el(
        "g",
        {
          transform: `translate(${f(wordX)} ${f(y)}) scale(${f(scale)})`,
          fill: "none",
          stroke: color,
          "stroke-width": WORD_STROKE,
          "stroke-linecap": "round",
          "stroke-linejoin": "round"
        },
        wordPaths()
      )
    ])
  };
}

/* -------------------------------------------------------------- the props */

/**
 * The illustrated ID card, at the proportions the runtime texture uses. The
 * issuer is invented, every value is a placeholder and the face carries a plain
 * "Example" line — nothing here is a facsimile of a real document.
 */
const ID_CARD = { w: 1012, h: 638, radius: 34 };

function drawIdentityCard(doc) {
  const { w, h } = ID_CARD;
  const margin = 14;

  return [
    cardFace(margin, margin, w - margin * 2, h - margin * 2, ID_CARD.radius),

    text("Vettly", 56, 90, { size: 38, weight: 700, fill: C.ink }),
    text("Identity card", 56, 124, { size: 23, weight: 500, fill: C.body }),
    hairline(56, 154, w - 56, 154, C.line, 1.4),

    roundRect(56, 184, 244, 296, 22, C.soft),
    strokeRect(56.5, 184.5, 243, 295, 22, C.line, 1.4),
    person(doc, { cx: 178, cy: 344, radius: 112 }),

    fieldRow({
      x: 348,
      y: 216,
      width: 560,
      label: "Name",
      value: "Amahle Mokoena",
      labelSize: 23,
      valueSize: 40
    }),
    fieldRow({
      x: 348,
      y: 372,
      width: 560,
      label: "ID number",
      value: "••• ••• 084",
      labelSize: 23,
      valueSize: 40,
      rule: false
    }),

    tickBadge(w - 88, h - 86, 34),
    exampleNote(56, h - 54)
  ];
}

/** The phone screen you see when the app asks for a photo of your face. */
const SELFIE = { w: 810, h: 1080, radius: 40 };

function drawSelfie(doc) {
  const { w, h } = SELFIE;
  const margin = 12;
  const frameX = 60;
  const frameY = 108;
  const frameW = w - frameX * 2;
  const frameH = 782;
  const cx = w / 2;
  const cy = frameY + frameH * 0.55;
  const radius = 212;
  const faceCy = cy - radius * 0.24;
  const guide = (fill) =>
    el("ellipse", {
      cx,
      cy: faceCy,
      rx: 122,
      ry: 152,
      fill: fill ? C.green : "none",
      opacity: fill ? 0.12 : undefined,
      stroke: fill ? undefined : C.green,
      "stroke-width": fill ? undefined : 7
    });

  return [
    cardFace(margin, margin, w - margin * 2, h - margin * 2, SELFIE.radius),
    roundRect(frameX, frameY, frameW, frameH, 44, C.soft),
    strokeRect(frameX + 0.5, frameY + 0.5, frameW - 1, frameH - 1, 44, C.line, 2),
    guide(true),
    person(doc, { cx, cy, radius }),
    guide(false),
    text("Selfie", cx, 988, { size: 44, weight: 700, fill: C.ink, anchor: "middle" })
  ];
}

/**
 * The illustrated trade certificate on a cream sheet. The issuer is invented,
 * the holder and dates are placeholders, and the sheet says "Example" at the
 * foot — it is not a facsimile of any real certificate.
 */
const CERTIFICATE = { w: 900, h: 1200, radius: 26 };

function drawCertificate() {
  const { w, h } = CERTIFICATE;
  const margin = 14;
  const centre = w / 2;

  return [
    cardFace(margin, margin, w - margin * 2, h - margin * 2, CERTIFICATE.radius, {
      fill: C.paper
    }),
    text("Vettly", centre, 118, { size: 30, weight: 700, fill: C.green, anchor: "middle" }),
    text("Certificate of competence", centre, 208, {
      size: 52,
      weight: 700,
      fill: C.ink,
      anchor: "middle"
    }),
    roundRect(centre - 64, 240, 128, 6, 3, C.green),

    text("Issued to", centre, 330, { size: 26, weight: 500, fill: C.body, anchor: "middle" }),
    text("Amahle Mokoena", centre, 398, {
      size: 54,
      weight: 650,
      fill: C.ink,
      anchor: "middle"
    }),
    text("Trade", centre, 486, { size: 26, weight: 500, fill: C.body, anchor: "middle" }),
    text("Electrical installation", centre, 538, {
      size: 38,
      weight: 600,
      fill: C.body,
      anchor: "middle"
    }),
    text("Valid until 12 March 2027", centre, 616, {
      size: 30,
      weight: 500,
      fill: C.body,
      anchor: "middle"
    }),

    rosette({ cx: centre, cy: 782, radius: 96 }),
    signature(centre, 1010),
    exampleNote(centre, 1128, 22, "middle")
  ];
}

/** A settled ink squiggle over a rule. Sampled, so it never drifts. */
function signature(centre, y) {
  const half = 190;
  const steps = 48;
  let d = `M ${f(centre - half * 0.7)} ${f(y - 12)}`;
  for (let step = 1; step <= steps; step += 1) {
    const t = step / steps;
    const px = centre - half * 0.7 + t * half * 1.36;
    const py = y - 12 - Math.sin(t * Math.PI * 2.6) * 20 * (1 - t * 0.5);
    d += ` L ${f(px)} ${f(py)}`;
  }
  return el("g", {}, [
    el("path", {
      d,
      fill: "none",
      stroke: C.body,
      "stroke-width": 3.4,
      "stroke-linecap": "round",
      "stroke-linejoin": "round"
    }),
    hairline(centre - half, y + 16, centre + half, y + 16, C.lineStrong, 1.6),
    text("Signature", centre, y + 52, { size: 24, weight: 500, fill: C.body, anchor: "middle" })
  ]);
}

/* ------------------------------------------------------------- the ground */

/** Warm paper with daylight falling across it from one corner. */
function daylightGround(doc, { lightX, lightY, lightR = 0.9 }) {
  const light = doc.uid("light");
  const floor = doc.uid("floor");

  doc.def(
    radGrad(
      light,
      [
        [0, C.card, 0.82],
        [0.5, C.card, 0.42],
        [1, C.card, 0]
      ],
      { cx: lightX, cy: lightY, r: lightR }
    )
  );
  doc.def(
    linGrad(floor, [
      [0.45, C.soft, 0],
      [1, C.soft, 0.7]
    ])
  );

  doc.add(el("rect", { width: doc.w, height: doc.h, fill: C.paper }));
  doc.add(el("rect", { width: doc.w, height: doc.h, fill: `url(#${light})` }));
  doc.add(el("rect", { width: doc.w, height: doc.h, fill: `url(#${floor})` }));
}

/** Sparse paper flecks. The only place the seeded stream is used. */
function flecks(doc, { seed, count }) {
  const rand = mulberry32(seed);
  const dots = [];
  for (let i = 0; i < count; i += 1) {
    dots.push(
      el("circle", {
        cx: rand() * doc.w,
        cy: rand() * doc.h,
        r: 1.4 + rand() * 3.2,
        fill: C.line,
        opacity: 0.24 + rand() * 0.3
      })
    );
  }
  doc.add(el("g", {}, dots));
}

/* ------------------------------------------------------------ hero poster */

/**
 * The still a visitor sees instead of the whole animation. It holds the
 * opening frame: the three pieces of evidence sitting on warm paper, placed
 * where the 3D scene puts them and turned by the same small angles, with the
 * middle of the frame left open for the headline.
 */
function buildHeroPoster() {
  const doc = createDoc({ w: 1920, h: 1080, ns: "poster" });

  daylightGround(doc, { lightX: 0.66, lightY: 0.16, lightR: 0.92 });
  flecks(doc, { seed: 0x5e11, count: 110 });

  doc.add(
    placeProp(doc, {
      cx: 520,
      cy: 850,
      rotate: -6.9,
      width: 255,
      designW: CERTIFICATE.w,
      designH: CERTIFICATE.h,
      designRadius: CERTIFICATE.radius,
      shadow: { blur: 16, dy: 14, opacity: 0.12 },
      draw: drawCertificate()
    })
  );

  doc.add(
    placeProp(doc, {
      cx: 400,
      cy: 420,
      rotate: 3.4,
      width: 334,
      designW: SELFIE.w,
      designH: SELFIE.h,
      designRadius: SELFIE.radius,
      shadow: { blur: 20, dy: 16, opacity: 0.13 },
      draw: drawSelfie(doc)
    })
  );

  doc.add(
    placeProp(doc, {
      cx: 1520,
      cy: 800,
      rotate: -4,
      width: 660,
      designW: ID_CARD.w,
      designH: ID_CARD.h,
      designRadius: ID_CARD.radius,
      shadow: { blur: 30, dy: 24, opacity: 0.16 },
      draw: drawIdentityCard(doc)
    })
  );

  return doc.toSvg();
}

/* ---------------------------------------------------------------- og card */

/** The link preview: the promise, who it is for, and the card at an angle. */
function buildOg() {
  const doc = createDoc({ w: 1200, h: 630, ns: "og" });

  daylightGround(doc, { lightX: 0.24, lightY: 0.12, lightR: 0.95 });
  doc.add(el("circle", { cx: 930, cy: 330, r: 292, fill: C.soft, opacity: 0.85 }));
  flecks(doc, { seed: 0x0617, count: 48 });

  const brand = lockup({ x: 72, y: 56, cap: 30, color: C.ink });
  doc.add(brand.svg);

  doc.add(
    el("g", {}, [
      text("Prove it once.", 72, 292, { size: 68, weight: 700, fill: C.ink }),
      text("Get hired.", 72, 372, { size: 68, weight: 700, fill: C.green }),
      text("For drivers, cleaners and trades", 72, 442, { size: 27, weight: 500, fill: C.body }),
      text("across South Africa.", 72, 480, { size: 27, weight: 500, fill: C.body })
    ])
  );

  doc.add(
    placeProp(doc, {
      cx: 878,
      cy: 340,
      rotate: -7,
      width: 512,
      designW: ID_CARD.w,
      designH: ID_CARD.h,
      designRadius: ID_CARD.radius,
      shadow: { blur: 24, dy: 20, opacity: 0.16 },
      draw: drawIdentityCard(doc)
    })
  );

  doc.add(text("vettly.co.za", 72, 556, { size: 24, weight: 600, fill: C.body, opacity: 0.8 }));

  return doc.toSvg();
}

/* -------------------------------------------------------------- brandmark */

function buildMark() {
  return [
    '<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 64 64" width="64" height="64" role="img">',
    markPath(),
    "</svg>",
    ""
  ].join("\n");
}

function buildWordmark() {
  const cap = 40;
  const gap = 20;
  const probe = lockup({ x: 0, y: 0, cap, gap });
  const x = (320 - probe.width) / 2;

  return [
    '<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 320 64" width="320" height="64" role="img">',
    lockup({ x, y: 9, cap, gap }).svg,
    "</svg>",
    ""
  ].join("\n");
}

/* -------------------------------------------------------------- validator */

const ALLOWED = new Set([
  "svg",
  "g",
  "defs",
  "rect",
  "circle",
  "ellipse",
  "path",
  "polygon",
  "line",
  "text",
  "linearGradient",
  "radialGradient",
  "stop",
  "filter",
  "feGaussianBlur",
  "clipPath"
]);

/** Treatments this art direction has retired. */
const BANNED_PATTERNS = [
  [/monospace/i, "uses a monospace family"],
  [/letter-spacing/i, "uses letter-spacing"],
  [/text-transform/i, "uses text-transform"],
  [
    /font-family="(?!system-ui, sans-serif")/,
    "uses a font family other than system-ui, sans-serif"
  ],
  [/xlink:href|<image|@import|url\(\s*['"]?https?:/i, "contains an external reference"]
];

function validateSvg(name, svg) {
  const problems = [];
  const trimmed = svg.trim();
  if (!trimmed.startsWith("<svg")) problems.push("does not start with <svg");
  if (!trimmed.endsWith("</svg>")) problems.push("does not end with </svg>");

  for (const [pattern, message] of BANNED_PATTERNS) {
    if (pattern.test(svg)) problems.push(message);
  }

  const stack = [];
  const tagRe = /<(\/?)([a-zA-Z][\w:.-]*)((?:"[^"]*"|[^>"])*?)(\/?)>/g;
  let match;
  let count = 0;
  while ((match = tagRe.exec(svg)) !== null) {
    const [, closing, tag, , selfClose] = match;
    count += 1;
    if (!ALLOWED.has(tag)) problems.push(`disallowed element <${tag}>`);
    if (closing) {
      const open = stack.pop();
      if (open !== tag) problems.push(`unbalanced tag: </${tag}> closes <${open ?? "nothing"}>`);
    } else if (!selfClose) {
      stack.push(tag);
    }
  }
  if (stack.length) problems.push(`unclosed tags: ${stack.join(", ")}`);

  const stripped = svg.replace(tagRe, "");
  if (stripped.includes("<") || stripped.includes(">")) {
    problems.push("stray angle bracket outside a tag");
  }

  return { name, ok: problems.length === 0, problems, tags: count };
}

/* ------------------------------------------------------------------- main */

/** Removes anything under public/marketing that this script no longer writes. */
function sweep() {
  const removed = [];
  let entries = [];
  try {
    entries = readdirSync(OUT_DIR, { withFileTypes: true });
  } catch {
    return removed;
  }
  for (const entry of entries) {
    if (!entry.isDirectory() && EXPECTED.includes(entry.name)) continue;
    rmSync(join(OUT_DIR, entry.name), { recursive: true, force: true });
    removed.push(entry.isDirectory() ? `${entry.name}/` : entry.name);
  }
  return removed;
}

function main() {
  mkdirSync(OUT_DIR, { recursive: true });

  console.log("vettly · marketing assets");
  console.log("");

  const removed = sweep();
  for (const name of removed) console.log(`  removed  ${name}`);
  if (removed.length) console.log("");

  const builders = {
    "mark.svg": buildMark,
    "wordmark.svg": buildWordmark,
    "hero-poster.svg": buildHeroPoster,
    "og.svg": buildOg
  };

  const written = [];
  const results = [];

  for (const name of EXPECTED) {
    const svg = builders[name]();
    const path = join(OUT_DIR, name);
    writeFileSync(path, svg, "utf8");
    const bytes = Buffer.byteLength(svg, "utf8");
    written.push({ rel: relative(ROOT, path), bytes });
    results.push(validateSvg(name, svg));
    console.log(`  ${relative(ROOT, path).padEnd(38)} ${String(bytes).padStart(7)} B`);
  }

  const onDisk = readdirSync(OUT_DIR).sort();
  const failed = results.filter((result) => !result.ok);
  const total = written.reduce((sum, item) => sum + item.bytes, 0);

  console.log("");
  console.log(`  ${written.length} files · ${total} B total`);

  if (onDisk.join(",") !== [...EXPECTED].sort().join(",")) {
    console.log(
      `  output directory FAILED: expected exactly ${EXPECTED.length} files, found ${onDisk.join(", ")}`
    );
    process.exitCode = 1;
  }

  if (failed.length === 0) {
    console.log(
      "  validation: all files parse (balanced tags, allowed elements, no external refs)"
    );
  } else {
    console.log("  validation FAILED:");
    for (const item of failed) console.log(`    ${item.name}: ${item.problems.join("; ")}`);
    process.exitCode = 1;
  }
}

main();
