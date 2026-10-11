import gsap from "gsap";
import { useRef, type ReactNode } from "react";

import { cn } from "@/lib/utils";

import { useFinePointer, useIsomorphicLayoutEffect, usePrefersReducedMotion } from "./hooks";

export type TiltCardProps = {
  children: ReactNode;
  /** Peak rotation in degrees at the corners. Defaults to `8`. */
  max?: number;
  /** Radial highlight that tracks the pointer. Defaults to `true`. */
  glare?: boolean;
  className?: string;
};

/**
 * Pointer-driven 3D tilt. Rotation and glare position ride CSS custom
 * properties written straight to the node from a RAF-throttled pointermove, so
 * React never re-renders during the interaction.
 */
export function TiltCard({ children, max = 8, glare = true, className }: TiltCardProps) {
  const wrapperRef = useRef<HTMLDivElement | null>(null);
  const innerRef = useRef<HTMLDivElement | null>(null);
  const reduced = usePrefersReducedMotion();
  const finePointer = useFinePointer();

  useIsomorphicLayoutEffect(() => {
    if (reduced || !finePointer) return;

    const wrapper = wrapperRef.current;
    const inner = innerRef.current;
    if (!wrapper || !inner) return;

    const state = { tiltX: 0, tiltY: 0, glareX: 50, glareY: 50, glareOpacity: 0 };
    let frame: number | null = null;
    let pending: { x: number; y: number } | null = null;
    let resetTween: gsap.core.Tween | null = null;

    const write = () => {
      inner.style.setProperty("--vt-tilt-x", `${state.tiltX.toFixed(3)}deg`);
      inner.style.setProperty("--vt-tilt-y", `${state.tiltY.toFixed(3)}deg`);
      inner.style.setProperty("--vt-glare-x", `${state.glareX.toFixed(2)}%`);
      inner.style.setProperty("--vt-glare-y", `${state.glareY.toFixed(2)}%`);
      inner.style.setProperty("--vt-glare-o", state.glareOpacity.toFixed(3));
    };

    const flush = () => {
      frame = null;
      if (!pending) return;

      const rect = wrapper.getBoundingClientRect();
      if (rect.width === 0 || rect.height === 0) return;

      const ratioX = (pending.x - rect.left) / rect.width;
      const ratioY = (pending.y - rect.top) / rect.height;

      state.tiltX = (0.5 - ratioY) * max * 2;
      state.tiltY = (ratioX - 0.5) * max * 2;
      state.glareX = ratioX * 100;
      state.glareY = ratioY * 100;
      state.glareOpacity = 1;
      pending = null;
      write();
    };

    const onPointerMove = (event: PointerEvent) => {
      resetTween?.kill();
      resetTween = null;
      pending = { x: event.clientX, y: event.clientY };
      if (frame === null) frame = requestAnimationFrame(flush);
    };

    const onPointerLeave = () => {
      pending = null;
      resetTween?.kill();
      resetTween = gsap.to(state, {
        tiltX: 0,
        tiltY: 0,
        glareOpacity: 0,
        duration: 0.9,
        ease: "elastic.out(1, 0.6)",
        onUpdate: write,
        onComplete: write
      });
    };

    wrapper.addEventListener("pointermove", onPointerMove);
    wrapper.addEventListener("pointerleave", onPointerLeave);

    return () => {
      wrapper.removeEventListener("pointermove", onPointerMove);
      wrapper.removeEventListener("pointerleave", onPointerLeave);
      if (frame !== null) cancelAnimationFrame(frame);
      resetTween?.kill();
      gsap.killTweensOf(state);
      inner.style.removeProperty("--vt-tilt-x");
      inner.style.removeProperty("--vt-tilt-y");
      inner.style.removeProperty("--vt-glare-x");
      inner.style.removeProperty("--vt-glare-y");
      inner.style.removeProperty("--vt-glare-o");
    };
  }, [reduced, finePointer, max]);

  return (
    <div ref={wrapperRef} className={cn("relative [perspective:1200px]", className)}>
      <div
        ref={innerRef}
        className="relative h-full w-full [transform-style:preserve-3d] [transform:rotateX(var(--vt-tilt-x,0deg))_rotateY(var(--vt-tilt-y,0deg))]"
      >
        {children}
        {glare ? (
          <span
            aria-hidden="true"
            className="pointer-events-none absolute inset-0 rounded-[inherit] [background:radial-gradient(38%_38%_at_var(--vt-glare-x,50%)_var(--vt-glare-y,50%),rgba(231,237,244,0.16),rgba(4,6,10,0)_70%)] [opacity:var(--vt-glare-o,0)]"
          />
        ) : null}
      </div>
    </div>
  );
}
