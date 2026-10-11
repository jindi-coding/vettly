import { Fragment, type ReactNode } from "react";

import { cn } from "@/lib/utils";

import { usePrefersReducedMotion } from "./hooks";

export type MarqueeSpeed = "slow" | "normal" | "fast";
export type MarqueeDirection = "left" | "right";

export type MarqueeProps = {
  items: ReactNode[];
  speed?: MarqueeSpeed;
  direction?: MarqueeDirection;
  /** Rendered between items. Defaults to a dim bullet. */
  separator?: ReactNode;
  pauseOnHover?: boolean;
  className?: string;
};

const DURATION_CLASSES: Record<MarqueeSpeed, string> = {
  slow: "[animation-duration:64s]",
  normal: "[animation-duration:38s]",
  fast: "[animation-duration:22s]"
};

const DEFAULT_SEPARATOR = <span className="text-vt-edge">&bull;</span>;

/**
 * Seamless CSS marquee. The list is rendered twice and the track slides exactly
 * -50%, so the seam lands on an identical frame. No RAF, no layout thrash.
 */
export function Marquee({
  items,
  speed = "normal",
  direction = "left",
  separator,
  pauseOnHover = true,
  className
}: MarqueeProps) {
  const reduced = usePrefersReducedMotion();
  const divider = separator ?? DEFAULT_SEPARATOR;

  const row = (ariaHidden: boolean, keyPrefix: string) => (
    <div className="flex shrink-0 items-center gap-8 pr-8" aria-hidden={ariaHidden || undefined}>
      {items.map((item, index) => (
        <Fragment key={`${keyPrefix}-${index}`}>
          <span className="shrink-0">{item}</span>
          <span className="shrink-0" aria-hidden="true">
            {divider}
          </span>
        </Fragment>
      ))}
    </div>
  );

  if (reduced) {
    return (
      <div className={cn("w-full overflow-x-auto", className)}>
        <div className="flex w-max items-center">{row(false, "static")}</div>
      </div>
    );
  }

  return (
    <div className={cn("group relative w-full overflow-hidden", className)}>
      <div
        className={cn(
          "flex w-max will-change-transform motion-reduce:animate-none",
          direction === "right" ? "animate-vt-marquee-reverse" : "animate-vt-marquee",
          DURATION_CLASSES[speed],
          pauseOnHover ? "group-hover:[animation-play-state:paused]" : null
        )}
      >
        {row(false, "a")}
        {row(true, "b")}
      </div>
    </div>
  );
}
