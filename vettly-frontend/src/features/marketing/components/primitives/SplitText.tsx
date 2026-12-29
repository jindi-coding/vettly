import gsap from "gsap";
import { ScrollTrigger } from "gsap/ScrollTrigger";
import { Fragment, useRef, useState, type ElementType } from "react";

import { cn } from "@/lib/utils";

import { useIsomorphicLayoutEffect, usePrefersReducedMotion } from "./hooks";

export type SplitTextMode = "chars" | "words" | "lines";
export type SplitTextTrigger = "mount" | "scroll";

export type SplitTextProps = {
  /** The string to split. Kept intact for screen readers via `aria-label`. */
  text: string;
  /** Element rendered as the wrapper. Defaults to `div`. */
  as?: ElementType;
  /** Split granularity. `lines` measures real rendered line breaks. */
  mode?: SplitTextMode;
  /** `mount` plays immediately, `scroll` waits for a one-shot ScrollTrigger. */
  trigger?: SplitTextTrigger;
  /** Seconds before the first item moves. */
  delay?: number;
  /** Seconds between items. */
  stagger?: number;
  className?: string;
};

/** Splits on spaces but keeps the spaces out of the mask boxes. */
function toWords(text: string): string[] {
  return text.split(/\s+/).filter((word) => word.length > 0);
}

const MASK_CLASS =
  "inline-block overflow-hidden align-bottom whitespace-pre pb-[0.14em] -mb-[0.14em]";

/**
 * Mask-reveal text splitter. The server renders the plain, fully visible
 * string; the client re-splits it and hides the fragments in a layout effect,
 * so nothing can get stuck at `opacity: 0` if the JS never runs.
 */
export function SplitText({
  text,
  as = "div",
  mode = "words",
  trigger = "scroll",
  delay = 0,
  stagger = 0.035,
  className
}: SplitTextProps) {
  const Tag = as;
  const rootRef = useRef<HTMLSpanElement | null>(null);
  const playedRef = useRef(false);
  const widthRef = useRef(0);
  const reduced = usePrefersReducedMotion();

  /** Populated after measuring; `null` means "not measured yet". */
  const [lines, setLines] = useState<string[] | null>(null);

  const words = toWords(text);

  // --- Line measurement -----------------------------------------------------
  useIsomorphicLayoutEffect(() => {
    if (mode !== "lines" || lines !== null) return;

    const root = rootRef.current;
    if (!root) return;

    const wordElements = Array.from(root.querySelectorAll<HTMLElement>("[data-vt-word]"));
    if (wordElements.length === 0) return;

    const grouped: string[] = [];
    let buffer: string[] = [];
    let currentTop: number | null = null;

    for (const element of wordElements) {
      const top = element.offsetTop;
      const word = element.textContent ?? "";

      if (currentTop === null || Math.abs(top - currentTop) < 2) {
        currentTop = currentTop ?? top;
        buffer.push(word);
        continue;
      }

      grouped.push(buffer.join(" "));
      buffer = [word];
      currentTop = top;
    }

    if (buffer.length > 0) grouped.push(buffer.join(" "));

    widthRef.current = root.offsetWidth;
    setLines(grouped);
  }, [mode, lines, text]);

  // --- Re-measure on resize -------------------------------------------------
  useIsomorphicLayoutEffect(() => {
    if (mode !== "lines") return;

    let timeout: number | undefined;

    const onResize = () => {
      window.clearTimeout(timeout);
      timeout = window.setTimeout(() => {
        const root = rootRef.current;
        if (!root) return;
        if (root.offsetWidth === widthRef.current) return;
        setLines(null);
      }, 160);
    };

    window.addEventListener("resize", onResize);
    return () => {
      window.clearTimeout(timeout);
      window.removeEventListener("resize", onResize);
    };
  }, [mode]);

  // --- Animation ------------------------------------------------------------
  useIsomorphicLayoutEffect(() => {
    if (reduced) return;
    if (mode === "lines" && lines === null) return;

    const root = rootRef.current;
    if (!root) return;

    gsap.registerPlugin(ScrollTrigger);

    const ctx = gsap.context(() => {
      const targets = Array.from(root.querySelectorAll<HTMLElement>("[data-vt-split-item]"));
      if (targets.length === 0) return;

      // A re-measure must not replay a reveal the viewer has already seen.
      if (playedRef.current) {
        gsap.set(targets, { yPercent: 0, rotate: 0, opacity: 1 });
        return;
      }

      gsap.set(targets, { yPercent: 112, rotate: 2.5, opacity: 0 });

      const tween = gsap.to(targets, {
        yPercent: 0,
        rotate: 0,
        opacity: 1,
        duration: 1.05,
        ease: "expo.out",
        delay,
        stagger,
        paused: trigger === "scroll",
        onStart: () => {
          playedRef.current = true;
        }
      });

      if (trigger !== "scroll") return;

      const reveal = () => {
        if (playedRef.current) return;
        tween.play();
      };

      // Every edge is wired on purpose. A scroll that lands past the element in
      // a single frame — an anchor jump, find-in-page, a restored position —
      // registers as a leave with no enter, and `onRefresh` covers a trigger
      // that was already behind the viewport by the time it was created.
      ScrollTrigger.create({
        trigger: root,
        start: "top 88%",
        onEnter: reveal,
        onEnterBack: reveal,
        onLeave: reveal,
        onRefresh: (self) => {
          if (self.progress > 0) reveal();
        }
      });
    }, root);

    return () => ctx.revert();
  }, [reduced, mode, lines, delay, stagger, trigger, text]);

  const showLines = mode === "lines" && lines !== null;

  return (
    <Tag className={className} aria-label={text}>
      <span ref={rootRef} aria-hidden="true" className="block">
        {showLines
          ? lines.map((line, index) => (
              <span key={`${index}-${line}`} className="vt-line-mask -mb-[0.14em] pb-[0.14em]">
                <span data-vt-split-item>{line}</span>
              </span>
            ))
          : words.map((word, wordIndex) => (
              <Fragment key={`${wordIndex}-${word}`}>
                <span data-vt-word className={cn(MASK_CLASS)}>
                  {mode === "chars" ? (
                    Array.from(word).map((char, charIndex) => (
                      <span key={`${charIndex}-${char}`} data-vt-split-item className="vt-char">
                        {char}
                      </span>
                    ))
                  ) : (
                    <span data-vt-split-item className="vt-word">
                      {word}
                    </span>
                  )}
                </span>
                {wordIndex < words.length - 1 ? " " : null}
              </Fragment>
            ))}
      </span>
    </Tag>
  );
}
