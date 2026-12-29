import Link from "next/link";
import { useEffect, useRef, useState } from "react";

import {
  Photo,
  VerifiedStamp,
  useIsomorphicLayoutEffect,
  usePrefersReducedMotion
} from "@/features/marketing/components/primitives";
import { DocumentDevice } from "@/features/marketing/components/stage/DocumentDevice";
import { journey } from "@/features/marketing/data/journey";
import { photos } from "@/features/marketing/data/photos";
import { cn } from "@/lib/utils";

const TOTAL = journey.length;

/** The photograph and the document cross the stage at different rates. */
const PHOTO_RATE = 0.08;
const DEVICE_RATE = -0.05;

/**
 * Five chapters after the hero. On desktop the right column holds still for
 * the whole run: one photograph at a time in a frame that bleeds off the
 * right edge, and the paper object that step produces crossing the frame's
 * left edge onto the page. The copy scrolls past on the left and takes the
 * stage as it reaches reading height. On a phone the same chapters stack,
 * each with its own photograph, and nothing is pinned.
 */
export function JourneyStage() {
  const sectionRef = useRef<HTMLElement | null>(null);
  const photoStackRef = useRef<HTMLDivElement | null>(null);
  const deviceLayerRef = useRef<HTMLDivElement | null>(null);
  const chapterRefs = useRef<(HTMLElement | null)[]>([]);
  const [active, setActive] = useState(0);
  const reduced = usePrefersReducedMotion();

  useEffect(() => {
    if (!window.matchMedia("(min-width: 1024px)").matches) {
      console.info("[marketing] narrow viewport; the journey stage stacks its chapters unpinned.");
    }
  }, []);

  useEffect(() => {
    const nodes = chapterRefs.current.filter((node): node is HTMLElement => node !== null);
    if (nodes.length === 0) return;

    const observer = new IntersectionObserver(
      (entries) => {
        for (const entry of entries) {
          if (!entry.isIntersecting) continue;
          const index = Number((entry.target as HTMLElement).dataset.chapter);
          if (!Number.isNaN(index)) setActive(index);
        }
      },
      // The trigger line sits at the middle of the viewport: a chapter takes
      // the stage as its copy reaches reading position.
      { rootMargin: "-45% 0px -45% 0px", threshold: 0 }
    );

    nodes.forEach((node) => observer.observe(node));
    return () => observer.disconnect();
  }, []);

  useIsomorphicLayoutEffect(() => {
    if (reduced) return;
    const section = sectionRef.current;
    const stack = photoStackRef.current;
    const device = deviceLayerRef.current;
    if (!section || !stack || !device) return;

    let frame = 0;
    const update = () => {
      frame = 0;
      const rect = section.getBoundingClientRect();
      const progress = 1 - (rect.top + rect.height) / (window.innerHeight + rect.height);
      const centred = progress - 0.5;
      stack.style.transform = `translate3d(0, ${(centred * PHOTO_RATE * window.innerHeight).toFixed(1)}px, 0) scale(1.08)`;
      device.style.transform = `translate3d(0, ${(centred * DEVICE_RATE * window.innerHeight).toFixed(1)}px, 0)`;
    };
    const onScroll = () => {
      if (!frame) frame = requestAnimationFrame(update);
    };

    update();
    window.addEventListener("scroll", onScroll, { passive: true });
    window.addEventListener("resize", onScroll);
    return () => {
      window.removeEventListener("scroll", onScroll);
      window.removeEventListener("resize", onScroll);
      cancelAnimationFrame(frame);
    };
  }, [reduced]);

  return (
    <section
      className="vt-grain vt-seam-top relative z-10 [overflow-x:clip]"
      id="how-it-works"
      ref={sectionRef}
    >
      <div className="lg:grid lg:grid-cols-[minmax(0,0.88fr)_minmax(0,1.12fr)]">
        <div className="relative">
          {/* Chapter rail, pinned for the column's whole run. */}
          <div aria-hidden="true" className="hidden lg:sticky lg:top-0 lg:block lg:h-0">
            <ol className="absolute left-10 top-[44vh] flex flex-col gap-3">
              {journey.map((chapter, index) => (
                <li
                  className={cn(
                    "vt-display text-xl leading-none transition-colors duration-500 ease-swift",
                    index === active ? "text-vt-bone" : "text-vt-mute"
                  )}
                  key={chapter.id}
                >
                  {String(chapter.step).padStart(2, "0")}
                </li>
              ))}
            </ol>
          </div>

          {journey.map((chapter, index) => (
            <article
              className="flex flex-col justify-center px-5 py-20 sm:px-10 lg:min-h-[100svh] lg:py-0 lg:pl-28"
              data-chapter={index}
              key={chapter.id}
              ref={(node) => {
                chapterRefs.current[index] = node;
              }}
            >
              <figure className="relative mb-24 bg-vt-deep lg:hidden">
                <Photo
                  className="aspect-[4/5]"
                  imageClassName="h-full w-full"
                  photo={photos[chapter.photo]}
                  sizes="100vw"
                />
                <figcaption className="vt-caption absolute left-4 top-4 text-white/90">
                  {chapter.caption}
                </figcaption>
                <DocumentDevice
                  className="absolute -bottom-12 left-2 origin-bottom-left rotate-[-3deg] scale-[0.72]"
                  kind={chapter.device}
                />
                {chapter.stamp ? (
                  <VerifiedStamp
                    className="absolute right-3 top-4 text-[0.7rem]"
                    label={chapter.stamp.label}
                    rotate={6}
                    tone="bone"
                    until={chapter.stamp.until}
                  />
                ) : null}
              </figure>

              <div className="vt-copy-plate">
                <p className="vt-caption flex items-center gap-3 text-vt-signal-deep">
                  <span className="vt-display text-2xl leading-none text-vt-bone lg:hidden">
                    {String(chapter.step).padStart(2, "0")}
                  </span>
                  Step {chapter.step} of {TOTAL}
                </p>
                <h2 className="vt-display mt-5 max-w-[11ch] text-display-lg text-vt-bone">
                  {chapter.headline}
                </h2>
                <p className="mt-6 max-w-[30ch] text-lg leading-relaxed text-vt-dim sm:text-xl">
                  {chapter.support}
                </p>
                <Link
                  className="group mt-6 inline-flex min-h-10 w-fit items-center gap-2 py-2 text-base font-semibold text-vt-signal-deep hover:text-vt-bone"
                  data-vt-transition
                  href={chapter.href}
                >
                  Show me
                  <span
                    aria-hidden="true"
                    className="inline-block transition-transform duration-300 ease-swift group-hover:translate-x-1"
                  >
                    →
                  </span>
                </Link>
              </div>
            </article>
          ))}
        </div>

        <div className="hidden lg:block">
          <div className="sticky top-0 h-[100svh]">
            <div className="absolute inset-y-0 left-[7rem] right-0 overflow-hidden bg-vt-deep">
              <div className="absolute inset-0 will-change-transform" ref={photoStackRef}>
                {journey.map((chapter, index) => (
                  <Photo
                    className={cn(
                      "absolute inset-0 transition-[opacity,transform] duration-[900ms] ease-swift",
                      index === active ? "scale-100 opacity-100" : "scale-[1.04] opacity-0"
                    )}
                    imageClassName="h-full w-full"
                    key={chapter.id}
                    photo={photos[chapter.photo]}
                    sizes="56vw"
                  />
                ))}
              </div>

              {journey.map((chapter, index) => (
                <figcaption
                  className={cn(
                    "vt-caption absolute bottom-8 left-10 text-white/90 transition-opacity duration-500 ease-swift",
                    index === active ? "opacity-100" : "opacity-0"
                  )}
                  key={chapter.id}
                >
                  {chapter.caption}
                </figcaption>
              ))}

              {journey.map((chapter, index) =>
                chapter.stamp ? (
                  <VerifiedStamp
                    className={cn(
                      "absolute bottom-10 right-10 text-[0.95rem] transition-[opacity,transform] duration-700 ease-swift",
                      index === active ? "scale-100 opacity-100" : "scale-110 opacity-0"
                    )}
                    key={chapter.id}
                    label={chapter.stamp.label}
                    rotate={index % 2 === 0 ? 6 : -7}
                    tone="bone"
                    until={chapter.stamp.until}
                  />
                ) : null
              )}
            </div>

            <div
              className="absolute left-[1.5rem] top-1/2 -translate-y-1/2 will-change-transform"
              ref={deviceLayerRef}
            >
              <div className="relative h-[24rem] w-[21rem]">
                {journey.map((chapter, index) => (
                  <DocumentDevice
                    className={cn(
                      "absolute left-0 top-1/2 -translate-y-1/2 transition-[opacity,transform,visibility] duration-700 ease-swift",
                      index === active
                        ? "visible rotate-[-3deg] opacity-100"
                        : "invisible translate-y-[calc(-50%+2rem)] rotate-0 opacity-0"
                    )}
                    key={chapter.id}
                    kind={chapter.device}
                  />
                ))}
              </div>
            </div>
          </div>
        </div>
      </div>
    </section>
  );
}
