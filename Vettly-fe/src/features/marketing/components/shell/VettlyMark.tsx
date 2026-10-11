import { cn } from "@/lib/utils";

export type VettlyMarkProps = {
  className?: string;
  title?: string;
};

/**
 * The Vettly seal: a hexagonal shield with the check cut out of it as negative
 * space. Inlined rather than loaded so it paints on first frame, and drawn with
 * `currentColor` so it inherits whatever surface it sits on.
 */
export function VettlyMark({ className, title }: VettlyMarkProps) {
  return (
    <svg
      aria-hidden={title ? undefined : "true"}
      className={cn("h-6 w-6", className)}
      fill="none"
      role={title ? "img" : "presentation"}
      viewBox="0 0 64 64"
      xmlns="http://www.w3.org/2000/svg"
    >
      {title ? <title>{title}</title> : null}
      <path
        d="M32 3 57 17v30L32 61 7 47V17L32 3Z"
        stroke="currentColor"
        strokeWidth="2.4"
        strokeLinejoin="round"
      />
      <path
        d="M32 11.5 49.5 21.3v21.4L32 52.5 14.5 42.7V21.3L32 11.5Z"
        stroke="currentColor"
        strokeOpacity="0.34"
        strokeWidth="1.2"
        strokeLinejoin="round"
      />
      <path
        d="M21.5 32.4 28.9 39.8 43 24.5"
        stroke="currentColor"
        strokeWidth="3.4"
        strokeLinecap="square"
        strokeLinejoin="miter"
      />
    </svg>
  );
}

export type VettlyWordmarkProps = {
  className?: string;
};

export function VettlyWordmark({ className }: VettlyWordmarkProps) {
  return (
    <span className={cn("flex items-center gap-3", className)}>
      <VettlyMark className="h-6 w-6 text-vt-signal" />
      <span className="vt-display text-[1.25rem] text-vt-bone">Vettly</span>
    </span>
  );
}
