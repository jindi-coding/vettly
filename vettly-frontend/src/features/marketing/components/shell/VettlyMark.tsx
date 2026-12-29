import { cn } from "@/lib/utils";
import { MARK, WORDMARK } from "@/lib/vettlyLogo";

export type VettlyMarkProps = {
  className?: string;
  title?: string;
};

/**
 * The Vettly mark: a fingerprint closed around a v. Inlined rather than
 * loaded so it paints on first frame, and drawn with `currentColor` so it
 * inherits whatever surface it sits on.
 */
export function VettlyMark({ className, title }: VettlyMarkProps) {
  return (
    <svg
      aria-hidden={title ? undefined : "true"}
      className={cn("h-6 w-6", className)}
      fill="none"
      role={title ? "img" : "presentation"}
      stroke="currentColor"
      strokeLinecap="round"
      strokeLinejoin="round"
      viewBox={`0 0 ${MARK.width} ${MARK.height}`}
      xmlns="http://www.w3.org/2000/svg"
    >
      {title ? <title>{title}</title> : null}
      <path d={MARK.ridges} strokeWidth={MARK.ridgesWidth} />
      <path d={MARK.letter} strokeWidth={MARK.letterWidth} />
    </svg>
  );
}

export type VettlyWordmarkProps = {
  /** Size and letter colour. Width follows from the height. */
  className?: string;
  /** Colour of the fingerprint "e". */
  printClassName?: string;
};

/** The logo: "vettly" with a fingerprint for its "e". */
export function VettlyWordmark({ className, printClassName }: VettlyWordmarkProps) {
  return (
    <svg
      aria-label="Vettly"
      className={cn("h-9 w-auto text-vt-bone", className)}
      fill="none"
      role="img"
      strokeLinecap="round"
      strokeLinejoin="round"
      viewBox={WORDMARK.viewBox}
      xmlns="http://www.w3.org/2000/svg"
    >
      <path d={WORDMARK.letters} stroke="currentColor" strokeWidth={WORDMARK.lettersWidth} />
      <path
        className={cn("text-vt-signal", printClassName)}
        d={WORDMARK.print}
        stroke="currentColor"
        strokeWidth={WORDMARK.printWidth}
      />
    </svg>
  );
}
