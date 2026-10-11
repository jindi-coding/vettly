import {
  useCallback,
  useEffect,
  useLayoutEffect,
  useState,
  useSyncExternalStore,
  type RefCallback
} from "react";

/**
 * `useLayoutEffect` on the client, `useEffect` on the server.
 *
 * The marketing pages are prerendered by the Pages Router, so a bare
 * `useLayoutEffect` would log the "did not match" warning during SSR.
 */
export const useIsomorphicLayoutEffect =
  typeof window !== "undefined" ? useLayoutEffect : useEffect;

const REDUCED_MOTION_QUERY = "(prefers-reduced-motion: reduce)";
const FINE_POINTER_QUERY = "(hover: hover) and (pointer: fine)";

function createMediaSubscriber(query: string) {
  return (onStoreChange: () => void) => {
    const list = window.matchMedia(query);
    list.addEventListener("change", onStoreChange);
    return () => list.removeEventListener("change", onStoreChange);
  };
}

const subscribeReducedMotion = createMediaSubscriber(REDUCED_MOTION_QUERY);
const subscribeFinePointer = createMediaSubscriber(FINE_POINTER_QUERY);

const getReducedMotionSnapshot = () => window.matchMedia(REDUCED_MOTION_QUERY).matches;
const getFinePointerSnapshot = () => window.matchMedia(FINE_POINTER_QUERY).matches;

/** Both media hooks hydrate from `false`, then settle on the real value. */
const getServerSnapshot = () => false;

/**
 * Tracks `(prefers-reduced-motion: reduce)` and keeps following it if the
 * viewer flips the OS setting mid-session.
 */
export function usePrefersReducedMotion(): boolean {
  return useSyncExternalStore(subscribeReducedMotion, getReducedMotionSnapshot, getServerSnapshot);
}

/**
 * True only for pointers that can hover precisely — the gate for magnetism,
 * tilt and every other cursor-driven effect. Coarse pointers get the static
 * treatment.
 */
export function useFinePointer(): boolean {
  return useSyncExternalStore(subscribeFinePointer, getFinePointerSnapshot, getServerSnapshot);
}

export type UseInViewOptions = {
  /** Visible fraction of the element required to count as "in view". 0 → 1. */
  amount?: number;
  /** Stop observing after the first entry. Defaults to `true`. */
  once?: boolean;
};

/**
 * Minimal IntersectionObserver wrapper. Returns a ref callback to attach to the
 * observed element and the current visibility flag.
 */
export function useInView(options?: UseInViewOptions): [RefCallback<HTMLElement>, boolean] {
  const amount = options?.amount ?? 0.2;
  const once = options?.once ?? true;

  const [node, setNode] = useState<HTMLElement | null>(null);
  const [inView, setInView] = useState(false);

  const ref = useCallback<RefCallback<HTMLElement>>((element) => setNode(element), []);

  useEffect(() => {
    if (!node) return;

    // No observer (very old browsers): reveal on the next tick rather than
    // leaving whatever depends on this hook stuck in its pre-entry state.
    if (typeof IntersectionObserver === "undefined") {
      const timer = window.setTimeout(() => setInView(true), 0);
      return () => window.clearTimeout(timer);
    }

    const observer = new IntersectionObserver(
      (entries) => {
        const entry = entries[0];
        if (!entry) return;

        if (entry.isIntersecting) {
          setInView(true);
          if (once) observer.disconnect();
          return;
        }

        if (!once) setInView(false);
      },
      { threshold: Math.min(Math.max(amount, 0), 1) }
    );

    observer.observe(node);
    return () => observer.disconnect();
  }, [node, amount, once]);

  return [ref, inView];
}
