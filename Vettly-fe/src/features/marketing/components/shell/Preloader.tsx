import { useEffect, useState } from "react";

import { usePrefersReducedMotion } from "@/features/marketing/components/primitives";
import { VettlyMark } from "@/features/marketing/components/shell/VettlyMark";
import { cn } from "@/lib/utils";

const MIN_HOLD_MS = 520;
const MAX_HOLD_MS = 1000;

/**
 * The first second of the page. A paper sheet with the mark on it, a hairline
 * that fills while the fonts and the first frame of the stage arrive, then the
 * sheet lifts and the hero is already there underneath. Under reduced motion
 * nothing is rendered at all.
 */
export function Preloader() {
  const reduced = usePrefersReducedMotion();
  const [phase, setPhase] = useState<"hold" | "lift" | "done">("hold");

  useEffect(() => {
    if (reduced) return;

    const started = performance.now();
    let lifted = false;
    let liftTimer = 0;
    let doneTimer = 0;

    const lift = () => {
      if (lifted) return;
      lifted = true;
      const elapsed = performance.now() - started;
      liftTimer = window.setTimeout(
        () => {
          setPhase("lift");
          doneTimer = window.setTimeout(() => setPhase("done"), 760);
        },
        Math.max(0, MIN_HOLD_MS - elapsed)
      );
    };

    const fonts = "fonts" in document ? document.fonts.ready : Promise.resolve();
    fonts.then(lift, lift);
    const cap = window.setTimeout(lift, MAX_HOLD_MS);

    return () => {
      window.clearTimeout(cap);
      window.clearTimeout(liftTimer);
      window.clearTimeout(doneTimer);
    };
  }, [reduced]);

  if (reduced || phase === "done") return null;

  return (
    <div
      aria-hidden="true"
      className={cn(
        "vt-grain fixed inset-0 z-[100] flex items-end bg-vt-void px-5 pb-10 transition-transform duration-[760ms] ease-leave sm:px-10 sm:pb-14",
        phase === "lift" ? "-translate-y-full" : "translate-y-0"
      )}
      data-loader
    >
      <div className="relative flex w-full items-end justify-between">
        <div className="flex items-center gap-3">
          <VettlyMark className="h-7 w-7 text-vt-signal" />
          <span className="vt-display text-2xl text-vt-bone">Vettly</span>
        </div>
        <p className="vt-caption text-vt-mute">Checked once</p>
      </div>
      <span className="absolute inset-x-0 bottom-0 h-px bg-vt-line">
        <span className="block h-px origin-left animate-vt-fill bg-vt-bone" />
      </span>
    </div>
  );
}
