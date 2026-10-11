export type ScrollState = {
  /** 0 → 1 over the whole document. */
  scroll: number;
  /** Document progress per second, signed. Zero when the page is still. */
  velocity: number;
  /** Continuous act coordinate, 0 → chapters.length - 1. Holds near integers. */
  chapter: number;
  /** Index of the act whose section holds the viewport. Changes a handful of times. */
  activeChapter: number;
};

type Listener = (state: ScrollState) => void;

const state: ScrollState = { scroll: 0, velocity: 0, chapter: 0, activeChapter: 0 };
const listeners = new Set<Listener>();

/**
 * Deliberately not React state. Scroll updates run at frame rate and must
 * never trigger a re-render; the nav's progress line, the chapter rail and the
 * point field all read this directly. Only `activeChapter` is safe to mirror
 * into `useState`, and only because it changes a handful of times per page.
 */
export const scrollBus = {
  get(): Readonly<ScrollState> {
    return state;
  },
  set(patch: Partial<ScrollState>): void {
    let changed = false;

    for (const key of Object.keys(patch) as (keyof ScrollState)[]) {
      const next = patch[key];
      if (next === undefined || next === state[key]) continue;
      state[key] = next;
      changed = true;
    }

    if (!changed) return;
    for (const listener of listeners) listener(state);
  },
  subscribe(listener: Listener): () => void {
    listeners.add(listener);
    listener(state);
    return () => {
      listeners.delete(listener);
    };
  }
};
