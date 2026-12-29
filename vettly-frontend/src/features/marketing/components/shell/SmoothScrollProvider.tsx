import Lenis from "lenis";
import gsap from "gsap";
import { ScrollTrigger } from "gsap/ScrollTrigger";
import { createContext, useCallback, useContext, useEffect, useMemo, useRef } from "react";
import type { ReactNode } from "react";

import { chapterAt, chapterCoordinate, measureChapters } from "@/features/marketing/lib/chapters";
import { scrollBus } from "@/features/marketing/lib/scrollBus";

type ScrollTo = (target: string | number | HTMLElement, options?: { offset?: number }) => void;

type SmoothScrollValue = {
  scrollTo: ScrollTo;
  stop: () => void;
  start: () => void;
};

const SmoothScrollContext = createContext<SmoothScrollValue>({
  scrollTo: () => undefined,
  stop: () => undefined,
  start: () => undefined
});

export function useSmoothScroll(): SmoothScrollValue {
  return useContext(SmoothScrollContext);
}

export type SmoothScrollProviderProps = {
  children: ReactNode;
};

/**
 * Owns the page scroll. Lenis drives the wheel, GSAP's ticker drives Lenis, and
 * ScrollTrigger updates off Lenis rather than the native scroll event — which is
 * the only arrangement where pinned sections and inertia agree with each other.
 */
export function SmoothScrollProvider({ children }: SmoothScrollProviderProps) {
  const lenisRef = useRef<Lenis | null>(null);

  useEffect(() => {
    const reduceMotion = window.matchMedia("(prefers-reduced-motion: reduce)").matches;

    gsap.registerPlugin(ScrollTrigger);
    document.documentElement.classList.add("vt-lenis");

    // Velocity is progress per second, measured against the last report, and
    // it decays to zero on its own so a page left still reads as still.
    let lastScroll = 0;
    let lastTime = performance.now();
    let settleTimer = 0;

    const reportScroll = () => {
      const doc = document.documentElement;
      const max = doc.scrollHeight - window.innerHeight;
      const scroll = max > 0 ? Math.min(Math.max(window.scrollY / max, 0), 1) : 0;
      const now = performance.now();
      const elapsed = Math.max(8, now - lastTime);
      const velocity = ((scroll - lastScroll) / elapsed) * 1000;
      lastScroll = scroll;
      lastTime = now;

      scrollBus.set({
        scroll,
        velocity,
        chapter: chapterCoordinate(scroll),
        activeChapter: chapterAt(scroll).index
      });

      window.clearTimeout(settleTimer);
      settleTimer = window.setTimeout(() => scrollBus.set({ velocity: 0 }), 120);
    };

    // The acts are measured off the real section positions, and again whenever
    // the document changes height: fonts, images, the pricing table arriving.
    let measureFrame = 0;
    const remeasure = () => {
      cancelAnimationFrame(measureFrame);
      measureFrame = requestAnimationFrame(() => {
        measureChapters();
        reportScroll();
      });
    };
    remeasure();
    const sizeObserver = new ResizeObserver(remeasure);
    sizeObserver.observe(document.body);
    window.addEventListener("load", remeasure);

    const stopMeasuring = () => {
      cancelAnimationFrame(measureFrame);
      window.clearTimeout(settleTimer);
      sizeObserver.disconnect();
      window.removeEventListener("load", remeasure);
    };

    if (reduceMotion) {
      // No inertia, but ScrollTrigger and the scene still need scroll position.
      window.addEventListener("scroll", reportScroll, { passive: true });
      reportScroll();

      return () => {
        stopMeasuring();
        window.removeEventListener("scroll", reportScroll);
        document.documentElement.classList.remove("vt-lenis");
      };
    }

    const lenis = new Lenis({
      duration: 1.15,
      easing: (t: number) => Math.min(1, 1.001 - Math.pow(2, -10 * t)),
      orientation: "vertical",
      gestureOrientation: "vertical",
      smoothWheel: true,
      touchMultiplier: 1.6,
      wheelMultiplier: 1,
      autoRaf: false
    });

    lenisRef.current = lenis;

    const onLenisScroll = () => {
      ScrollTrigger.update();
      reportScroll();
    };

    lenis.on("scroll", onLenisScroll);

    // Lenis only emits for scrolls it drives. Anything that moves the document
    // behind its back — a scrollbar drag, find-in-page, an anchor jump, a
    // programmatic window.scrollTo — would otherwise leave every ScrollTrigger
    // stale, which shows up as sections stuck at their pre-reveal state.
    window.addEventListener("scroll", onLenisScroll, { passive: true });

    const raf = (time: number) => {
      lenis.raf(time * 1000);
    };

    gsap.ticker.add(raf);
    gsap.ticker.lagSmoothing(0);

    reportScroll();

    // Late-loading fonts and images change layout; refresh so pins stay honest.
    const refresh = () => ScrollTrigger.refresh();
    window.addEventListener("load", refresh);
    const refreshTimer = window.setTimeout(refresh, 600);

    return () => {
      stopMeasuring();
      window.clearTimeout(refreshTimer);
      window.removeEventListener("load", refresh);
      gsap.ticker.remove(raf);
      window.removeEventListener("scroll", onLenisScroll);
      lenis.off("scroll", onLenisScroll);
      lenis.destroy();
      lenisRef.current = null;
      ScrollTrigger.getAll().forEach((trigger) => trigger.kill());
      document.documentElement.classList.remove("vt-lenis");
    };
  }, []);

  const scrollTo = useCallback<ScrollTo>((target, options) => {
    const lenis = lenisRef.current;
    const offset = options?.offset ?? 0;

    if (lenis) {
      lenis.scrollTo(target, { offset, duration: 1.3 });
      return;
    }

    if (typeof target === "number") {
      window.scrollTo({ top: target + offset, behavior: "smooth" });
      return;
    }

    const element =
      typeof target === "string" ? document.querySelector<HTMLElement>(target) : target;
    element?.scrollIntoView({ behavior: "smooth", block: "start" });
  }, []);

  const stop = useCallback(() => {
    lenisRef.current?.stop();
    document.documentElement.classList.add("lenis-stopped");
  }, []);

  const start = useCallback(() => {
    lenisRef.current?.start();
    document.documentElement.classList.remove("lenis-stopped");
  }, []);

  const value = useMemo<SmoothScrollValue>(
    () => ({ scrollTo, stop, start }),
    [scrollTo, stop, start]
  );

  return <SmoothScrollContext.Provider value={value}>{children}</SmoothScrollContext.Provider>;
}
