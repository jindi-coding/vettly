import { useEffect, useRef, type RefObject } from "react";

import { cn } from "@/lib/utils";

export type ReadingProgressProps = {
  /** The element whose scroll-through is being measured. */
  targetRef: RefObject<HTMLElement | null>;
  className?: string;
};

function clamp(value: number): number {
  return Math.min(Math.max(value, 0), 1);
}

/**
 * How far through the document the reader is, as one green bar. Written straight
 * to the DOM on a scroll frame rather than held in state — a legal page is long,
 * and re-rendering the whole article sixty times a second to move a bar is not
 * worth it.
 */
export function ReadingProgress({ targetRef, className }: ReadingProgressProps) {
  const fillRef = useRef<HTMLDivElement | null>(null);

  useEffect(() => {
    const fill = fillRef.current;
    const target = targetRef.current;
    if (!fill || !target) return;

    let frame = 0;

    const measure = () => {
      frame = 0;

      const top = window.scrollY + target.getBoundingClientRect().top;
      const travel = target.offsetHeight - window.innerHeight;
      const progress =
        travel > 0 ? clamp((window.scrollY - top) / travel) : Number(window.scrollY >= top);

      fill.style.transform = `scaleX(${progress})`;
    };

    const schedule = () => {
      if (frame !== 0) return;
      frame = window.requestAnimationFrame(measure);
    };

    measure();
    window.addEventListener("scroll", schedule, { passive: true });
    window.addEventListener("resize", schedule);

    return () => {
      if (frame !== 0) window.cancelAnimationFrame(frame);
      window.removeEventListener("scroll", schedule);
      window.removeEventListener("resize", schedule);
    };
  }, [targetRef]);

  return (
    <div aria-hidden="true" className={cn("h-1 w-full bg-vt-line", className)}>
      <div className="h-1 origin-left scale-x-0 bg-vt-signal" ref={fillRef} />
    </div>
  );
}
