import { cn } from "@/lib/utils";

export type VerifiedStampTone = "ink" | "green" | "bone";

export type VerifiedStampProps = {
  /** What was checked. Two or three words. */
  label: string;
  /** When the check stops counting. */
  until: string;
  tone?: VerifiedStampTone;
  /** Degrees. The stamp is never straight. */
  rotate?: number;
  className?: string;
};

const TONE_CLASSES: Record<VerifiedStampTone, string> = {
  ink: "text-vt-bone",
  green: "text-vt-signal-deep",
  bone: "text-vt-deep-bone"
};

/**
 * The signature device. A dated verification stamp: what was checked and when
 * it stops being valid. It repeats down the page at different sizes, colours
 * and angles, and every one carries real information from the copy beside it.
 * Size it with `font-size` on the wrapper.
 */
export function VerifiedStamp({
  label,
  until,
  tone = "ink",
  rotate = -4,
  className
}: VerifiedStampProps) {
  return (
    <span
      className={cn("vt-stamp select-none", TONE_CLASSES[tone], className)}
      data-vt-transition="panel"
      style={{ "--stamp-rotate": `${rotate}deg` } as React.CSSProperties}
    >
      <span className="vt-stamp__word">Verified</span>
      <span className="vt-stamp__line">{label}</span>
      <span className="vt-stamp__line opacity-80">Valid to {until}</span>
    </span>
  );
}

/**
 * The broken-ink filter the stamps share. Render once per page.
 */
export function StampInkFilter() {
  return (
    <svg aria-hidden="true" className="absolute h-0 w-0" focusable="false">
      <filter id="vt-stamp-ink" x="-5%" y="-5%" width="110%" height="110%">
        <feTurbulence
          baseFrequency="0.9"
          numOctaves="2"
          result="noise"
          seed="7"
          type="fractalNoise"
        />
        <feDisplacementMap
          in="SourceGraphic"
          in2="noise"
          scale="1.4"
          xChannelSelector="R"
          yChannelSelector="G"
        />
      </filter>
    </svg>
  );
}
