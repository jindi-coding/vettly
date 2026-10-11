import { chapters, type Chapter } from "@/features/marketing/data/chapters";

const LAST = chapters.length - 1;

/**
 * Share of each act's scroll range spent morphing into the next form. The rest
 * is spent holding the current form so it can actually be read.
 */
const TRANSITION_SHARE = 0.42;

function clamp01(value: number): number {
  return Math.min(1, Math.max(0, value));
}

function smoothstep(edge0: number, edge1: number, value: number): number {
  const t = clamp01((value - edge0) / (edge1 - edge0));
  return t * t * (3 - 2 * t);
}

/** Live ranges, replaced by `measureChapters` once the DOM is laid out. */
const ranges = chapters.map(({ start, end }) => ({ start, end }));

/**
 * Derives each act's scroll range from where its sections sit, so the field
 * changes form in step with the copy rather than on a fixed fraction of an
 * arbitrary document height. An act takes over once its first section has
 * climbed to just above mid-viewport.
 */
export function measureChapters(): void {
  if (typeof document === "undefined") return;

  const maxScroll = document.documentElement.scrollHeight - window.innerHeight;
  if (maxScroll <= 0) return;

  const starts: number[] = [];

  for (const chapter of chapters) {
    let top = Number.POSITIVE_INFINITY;

    for (const id of chapter.sections) {
      const element = document.getElementById(id);
      if (element) top = Math.min(top, element.getBoundingClientRect().top + window.scrollY);
    }

    if (!Number.isFinite(top)) {
      starts.push(chapter.start * maxScroll);
      continue;
    }

    starts.push(Math.max(0, top - window.innerHeight * 0.55));
  }

  for (let i = 1; i < starts.length; i += 1) {
    starts[i] = Math.max(starts[i]!, starts[i - 1]! + 1);
  }

  for (let i = 0; i < chapters.length; i += 1) {
    const start = clamp01(starts[i]! / maxScroll);
    const end = i === LAST ? 1 : clamp01(starts[i + 1]! / maxScroll);
    ranges[i] = { start, end: Math.max(end, start + 0.001) };
  }

  ranges[0]!.start = 0;
}

/**
 * Document progress → continuous act coordinate in [0, chapters.length - 1].
 * The value holds near each integer, then eases across to the next.
 */
export function chapterCoordinate(progress: number): number {
  const p = clamp01(progress);

  for (let i = 0; i < ranges.length; i += 1) {
    const range = ranges[i]!;

    if (p >= range.end && i < LAST) continue;
    if (i === LAST) return i;

    const span = range.end - range.start;
    const local = span === 0 ? 0 : (p - range.start) / span;

    return i + smoothstep(1 - TRANSITION_SHARE, 1, local);
  }

  return 0;
}

export function chapterAt(progress: number): Chapter {
  const p = clamp01(progress);
  const index = ranges.findIndex((range) => p < range.end);
  return chapters[index === -1 ? LAST : index]!;
}
