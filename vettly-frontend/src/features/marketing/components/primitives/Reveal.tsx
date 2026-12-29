import gsap from "gsap";
import { ScrollTrigger } from "gsap/ScrollTrigger";
import { useRef, type ReactNode } from "react";

import { useIsomorphicLayoutEffect, usePrefersReducedMotion } from "./hooks";

export type RevealProps = {
  children: ReactNode;
  /** Pixels travelled on the way in. Defaults to `28`. */
  y?: number;
  /** Seconds. */
  delay?: number;
  /** Seconds. Defaults to `0.95`. */
  duration?: number;
  /** Play only on the first entry. Defaults to `true`. */
  once?: boolean;
  /**
   * When set, the wrapper's direct children are revealed individually through a
   * single batched ScrollTrigger instead of the wrapper moving as one block.
   */
  stagger?: number;
  className?: string;
};

/**
 * The workhorse scroll-entry fade/slide. Everything ordinary on the page uses
 * this; reach for `SplitText` only where the type deserves it.
 */
export function Reveal({
  children,
  y = 28,
  delay = 0,
  duration = 0.95,
  once = true,
  stagger,
  className
}: RevealProps) {
  const rootRef = useRef<HTMLDivElement | null>(null);
  const reduced = usePrefersReducedMotion();

  useIsomorphicLayoutEffect(() => {
    if (reduced) return;

    const root = rootRef.current;
    if (!root) return;

    gsap.registerPlugin(ScrollTrigger);

    const ctx = gsap.context(() => {
      const childElements = Array.from(root.children).filter(
        (child): child is HTMLElement => child instanceof HTMLElement
      );
      const batched = typeof stagger === "number" && childElements.length > 1;
      const targets = batched ? childElements : [root];

      gsap.set(targets, { y, opacity: 0 });

      const show = (elements: Element[]) =>
        gsap.to(elements, {
          y: 0,
          opacity: 1,
          duration,
          delay,
          ease: "power3.out",
          overwrite: true,
          ...(batched ? { stagger } : {})
        });

      const hide = (elements: Element[]) =>
        gsap.to(elements, { y, opacity: 0, duration: 0.4, ease: "power2.in", overwrite: true });

      ScrollTrigger.batch(targets, {
        start: "top 88%",
        once,
        onEnter: show,
        // A scroll that clears the block in a single frame — an anchor jump, a
        // restored position, find-in-page — fires leave without ever firing
        // enter, which would strand the content at opacity 0.
        onLeave: show,
        ...(once ? {} : { onLeaveBack: hide })
      });

      // And a block that was already behind the viewport when its trigger was
      // created never transitions at all.
      requestAnimationFrame(() => {
        const stranded = targets.filter(
          (target) => target.getBoundingClientRect().top < window.innerHeight * 0.88
        );
        if (stranded.length > 0) show(stranded);
      });
    }, root);

    return () => ctx.revert();
  }, [reduced, y, delay, duration, once, stagger]);

  return (
    <div ref={rootRef} data-vt-reveal className={className}>
      {children}
    </div>
  );
}
