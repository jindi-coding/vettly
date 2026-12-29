import { Color } from "three";

export type ActFraming = {
  /** Where the form sits, in shape units. Positive x is right of centre. */
  offset: [number, number];
  /** Same, on a viewport under 1024px wide. */
  offsetNarrow: [number, number];
  /** Fit of the form against the shorter viewport side. 1 fills it. */
  scale: number;
  scaleNarrow: number;
  /**
   * How loud the field is allowed to be during this act. Text-dense acts pull
   * it back so copy stays readable; the opening and the seal let it run.
   */
  density: number;
  densityNarrow: number;
};

/** Ink, slate and the brand green, all from the Daylight token set. */
export const FIELD_INK = new Color("#16233B");
export const FIELD_SLATE = new Color("#4F5E70");
export const FIELD_ACCENT = new Color("#0F9D71");

/**
 * One entry per act, in act order. The renderer piecewise-lerps between
 * neighbouring entries with the same continuous act coordinate that drives
 * the morph, so framing and form never drift apart.
 */
export const ACT_FRAMING: readonly ActFraming[] = [
  // The hero: copy left, card right, the way the photograph used to sit.
  {
    offset: [0.42, 0.04],
    offsetNarrow: [0, 0.42],
    scale: 0.86,
    scaleNarrow: 0.72,
    density: 1,
    densityNarrow: 0.9
  },
  // The journey: copy left, photographs pinned right. The print sits under the copy, quiet.
  {
    offset: [-0.55, 0.05],
    offsetNarrow: [0.1, 0],
    scale: 0.62,
    scaleNarrow: 0.7,
    density: 0.34,
    densityNarrow: 0.28
  },
  // The worker door: photo left, steps right. The papers sit under the steps.
  {
    offset: [0.45, -0.2],
    offsetNarrow: [0.3, 0.1],
    scale: 0.56,
    scaleNarrow: 0.7,
    density: 0.3,
    densityNarrow: 0.26
  },
  // Pricing: the seal, top-right, its lower edge crossing the plans table.
  {
    offset: [0.82, 0.36],
    offsetNarrow: [0.2, 0.2],
    scale: 0.62,
    scaleNarrow: 0.66,
    density: 0.36,
    densityNarrow: 0.3
  }
];
