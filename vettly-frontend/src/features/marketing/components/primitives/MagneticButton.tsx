import gsap from "gsap";
import Link from "next/link";
import { useRef, type ReactNode } from "react";

import { cn } from "@/lib/utils";

import { useFinePointer, useIsomorphicLayoutEffect, usePrefersReducedMotion } from "./hooks";

export type MagneticButtonVariant = "solid" | "ghost" | "outline";
export type MagneticButtonSize = "sm" | "md" | "lg";

export type MagneticButtonProps = {
  children: ReactNode;
  /** Internal `/…` routes render a `next/link`; anything else renders an `<a>`. */
  href?: string;
  onClick?: () => void;
  variant?: MagneticButtonVariant;
  size?: MagneticButtonSize;
  /** Fraction of the cursor offset the pill travels. Defaults to `0.35`. */
  strength?: number;
  /** Trailing arrow that slides on hover. Defaults to `true`. */
  arrow?: boolean;
  /** Only applies to the `<button>` form. */
  type?: "button" | "submit";
  disabled?: boolean;
  ariaLabel?: string;
  className?: string;
};

const VARIANT_CLASSES: Record<MagneticButtonVariant, string> = {
  solid: "bg-vt-signal-deep text-white hover:bg-vt-signal shadow-vt-soft",
  ghost: "bg-transparent text-vt-dim hover:bg-vt-panel",
  outline: "border border-vt-edge bg-vt-ink text-vt-bone shadow-vt-soft hover:border-vt-bone"
};

const SIZE_CLASSES: Record<MagneticButtonSize, string> = {
  sm: "h-10 gap-2 px-5 text-sm",
  md: "h-12 gap-2.5 px-6 text-base",
  lg: "h-14 gap-3 px-8 text-base"
};

const BASE_CLASSES =
  "group relative inline-flex select-none items-center justify-center overflow-hidden rounded-full font-semibold leading-none disabled:pointer-events-none disabled:opacity-45";

function clamp(value: number, limit: number): number {
  return Math.max(-limit, Math.min(limit, value));
}

/**
 * Pill CTA with cursor magnetism. The wrapper drifts toward the pointer, the
 * label lags at half that distance, and everything springs home on leave.
 * Magnetism is off for coarse pointers and under reduced motion — the button
 * still works, it just stops moving.
 */
export function MagneticButton({
  children,
  href,
  onClick,
  variant = "solid",
  size = "md",
  strength = 0.35,
  arrow = true,
  type = "button",
  disabled = false,
  ariaLabel,
  className
}: MagneticButtonProps) {
  const wrapperRef = useRef<HTMLSpanElement | null>(null);
  const labelRef = useRef<HTMLSpanElement | null>(null);
  const reduced = usePrefersReducedMotion();
  const finePointer = useFinePointer();

  useIsomorphicLayoutEffect(() => {
    if (reduced || !finePointer || disabled) return;

    const wrapper = wrapperRef.current;
    const label = labelRef.current;
    if (!wrapper || !label) return;

    type QuickTo = ReturnType<typeof gsap.quickTo>;
    let moveX: QuickTo | null = null;
    let moveY: QuickTo | null = null;
    let labelX: QuickTo | null = null;
    let labelY: QuickTo | null = null;

    const ctx = gsap.context(() => {
      const options = { duration: 0.55, ease: "power3.out" };
      moveX = gsap.quickTo(wrapper, "x", options);
      moveY = gsap.quickTo(wrapper, "y", options);
      labelX = gsap.quickTo(label, "x", options);
      labelY = gsap.quickTo(label, "y", options);
    }, wrapper);

    const onPointerMove = (event: PointerEvent) => {
      const rect = wrapper.getBoundingClientRect();
      const offsetX = event.clientX - (rect.left + rect.width / 2);
      const offsetY = event.clientY - (rect.top + rect.height / 2);
      const x = clamp(offsetX * strength, rect.width * 0.42);
      const y = clamp(offsetY * strength, rect.height * 0.7);

      moveX?.(x);
      moveY?.(y);
      labelX?.(-x * 0.5);
      labelY?.(-y * 0.5);
    };

    const onPointerLeave = () => {
      gsap.to([wrapper, label], {
        x: 0,
        y: 0,
        duration: 1.15,
        ease: "elastic.out(1, 0.45)",
        overwrite: true
      });
    };

    wrapper.addEventListener("pointermove", onPointerMove);
    wrapper.addEventListener("pointerleave", onPointerLeave);

    return () => {
      wrapper.removeEventListener("pointermove", onPointerMove);
      wrapper.removeEventListener("pointerleave", onPointerLeave);
      gsap.killTweensOf([wrapper, label]);
      ctx.revert();
    };
  }, [reduced, finePointer, disabled, strength]);

  const innerClassName = cn(BASE_CLASSES, SIZE_CLASSES[size], VARIANT_CLASSES[variant], className);

  const inner = (
    <>
      <span
        aria-hidden="true"
        className="pointer-events-none absolute inset-y-0 left-0 w-1/2 -translate-x-full bg-gradient-to-r from-transparent via-white/40 to-transparent opacity-0 group-hover:animate-vt-sheen group-hover:opacity-100 motion-reduce:hidden"
      />
      <span ref={labelRef} className="relative flex items-center gap-2.5">
        <span>{children}</span>
        {arrow ? (
          <svg
            aria-hidden="true"
            viewBox="0 0 16 16"
            fill="none"
            stroke="currentColor"
            strokeWidth={1.6}
            strokeLinecap="round"
            strokeLinejoin="round"
            data-vt-transition
            className="h-3 w-3 group-hover:translate-x-1"
          >
            <path d="M2.5 8h10M9 4.5 12.5 8 9 11.5" />
          </svg>
        ) : null}
      </span>
    </>
  );

  const isInternal = typeof href === "string" && href.startsWith("/");
  const isExternal = typeof href === "string" && !isInternal;

  return (
    <span ref={wrapperRef} className="inline-block will-change-transform">
      {isInternal && href ? (
        <Link href={href} className={innerClassName} aria-label={ariaLabel} onClick={onClick}>
          {inner}
        </Link>
      ) : null}

      {isExternal && href ? (
        <a
          href={href}
          className={innerClassName}
          aria-label={ariaLabel}
          onClick={onClick}
          {...(href.startsWith("http") ? { target: "_blank", rel: "noreferrer noopener" } : {})}
        >
          {inner}
        </a>
      ) : null}

      {!href ? (
        <button
          type={type}
          className={innerClassName}
          aria-label={ariaLabel}
          onClick={onClick}
          disabled={disabled}
        >
          {inner}
        </button>
      ) : null}
    </span>
  );
}
