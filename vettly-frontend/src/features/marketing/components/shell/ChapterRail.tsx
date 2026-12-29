import { useEffect, useRef, useState } from "react";

import { useSmoothScroll } from "@/features/marketing/components/shell/SmoothScrollProvider";
import { chapters } from "@/features/marketing/data/chapters";
import { scrollBus } from "@/features/marketing/lib/scrollBus";
import { cn } from "@/lib/utils";

/**
 * Fixed readout of the scroll, on the right edge from `lg` up. One dot per
 * act, the live one filled in green and its label lit; a hairline that fills
 * with document progress; the page position as three digits. Each dot is a
 * real button that scrolls to its act.
 *
 * Progress writes straight to the DOM off the scroll bus. Only the active act
 * is React state, and it changes five times across the whole page.
 */
export function ChapterRail() {
  const { scrollTo } = useSmoothScroll();
  const [active, setActive] = useState(0);
  const fillRef = useRef<HTMLSpanElement | null>(null);
  const readoutRef = useRef<HTMLSpanElement | null>(null);

  useEffect(
    () =>
      scrollBus.subscribe((state) => {
        setActive((current) => (current === state.activeChapter ? current : state.activeChapter));
        const fill = fillRef.current;
        if (fill) fill.style.transform = `scaleY(${state.scroll.toFixed(4)})`;
        const readout = readoutRef.current;
        if (readout) {
          readout.textContent = String(Math.round(state.scroll * 100)).padStart(3, "0");
        }
      }),
    []
  );

  return (
    <nav
      aria-label="Page sections"
      className="pointer-events-none fixed right-6 top-1/2 z-40 hidden -translate-y-1/2 lg:block xl:right-10"
    >
      <div className="flex items-center gap-5">
        <ol className="flex flex-col items-end gap-4">
          {chapters.map((chapter) => {
            const isActive = chapter.index === active;
            const isDone = chapter.index < active;
            const target = `#${chapter.sections[0]}`;

            return (
              <li key={chapter.id}>
                <button
                  aria-current={isActive ? "true" : undefined}
                  className="group pointer-events-auto flex min-h-6 items-center gap-3 py-0.5"
                  data-cursor="link"
                  onClick={() => scrollTo(target, { offset: -12 })}
                  type="button"
                >
                  <span
                    className={cn(
                      "vt-label rounded-full bg-vt-void/85 px-2 py-1 text-[0.75rem] leading-none backdrop-blur-sm",
                      isActive
                        ? "translate-x-0 text-vt-bone opacity-100"
                        : "translate-x-1.5 text-vt-mute opacity-0 group-hover:translate-x-0 group-hover:opacity-70 group-focus-visible:translate-x-0 group-focus-visible:opacity-70"
                    )}
                    data-vt-transition
                  >
                    {chapter.label}
                  </span>
                  <span
                    aria-hidden="true"
                    className={cn(
                      "block rounded-full border",
                      isActive
                        ? "h-[9px] w-[9px] border-vt-signal bg-vt-signal"
                        : isDone
                          ? "h-[7px] w-[7px] border-vt-signal/60 bg-vt-signal/60"
                          : "h-[7px] w-[7px] border-vt-edge bg-transparent group-hover:border-vt-bone"
                    )}
                    data-vt-transition
                  />
                </button>
              </li>
            );
          })}
        </ol>

        <div className="flex flex-col items-center gap-3">
          <span aria-hidden="true" className="relative block h-36 w-px bg-vt-bone/15">
            <span
              className="absolute inset-x-0 top-0 block h-full origin-top bg-vt-signal"
              ref={fillRef}
              style={{ transform: "scaleY(0)" }}
            />
          </span>
          <span
            aria-hidden="true"
            className="vt-label rounded-full bg-vt-void/85 px-1.5 py-1 text-[0.6875rem] tabular-nums leading-none text-vt-mute backdrop-blur-sm"
            ref={readoutRef}
          >
            000
          </span>
        </div>
      </div>
    </nav>
  );
}
