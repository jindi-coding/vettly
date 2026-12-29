import { useRef } from "react";

import {
  Photo,
  Reveal,
  VerifiedStamp,
  useIsomorphicLayoutEffect,
  usePrefersReducedMotion
} from "@/features/marketing/components/primitives";
import { photos } from "@/features/marketing/data/photos";
import { occupations } from "@/features/marketing/data/site";

/** Three widths, three rates. Spread past 15% or the difference reads as a bug. */
const RATES = [-0.05, -0.13, -0.2] as const;

const STRIP = [
  {
    photo: photos.gardenWorker,
    width: "w-[58vw] sm:w-[34vw]",
    offset: "sm:mt-16",
    caption: "Garden worker · Soweto",
    stamp: { label: "Identity · Address", until: "3 Nov 2026" }
  },
  {
    photo: photos.courierParcels,
    width: "w-[36vw] sm:w-[26vw]",
    offset: "mt-10 sm:mt-0",
    caption: "Courier driver · Braamfontein"
  },
  {
    photo: photos.hospitalityWorker,
    width: "w-[46vw] sm:w-[22vw]",
    offset: "ml-auto mt-4 sm:ml-0 sm:mt-28",
    caption: "Hospitality worker · Rosebank",
    stamp: { label: "Identity · First aid", until: "9 Jun 2027" }
  }
] as const;

/**
 * The people, before the pricing. Three photographs at three widths on a
 * broken baseline, bleeding off the left edge, each moving at its own rate as
 * the band scrolls. On the right, the kinds of work the site verifies for.
 */
export function WorkStrip() {
  const groupRef = useRef<HTMLDivElement | null>(null);
  const reduced = usePrefersReducedMotion();

  useIsomorphicLayoutEffect(() => {
    if (reduced) return;
    const group = groupRef.current;
    if (!group) return;

    const items = Array.from(group.children) as HTMLElement[];
    let frame = 0;

    const update = () => {
      frame = 0;
      const rect = group.getBoundingClientRect();
      const progress = 1 - (rect.top + rect.height) / (window.innerHeight + rect.height);
      items.forEach((item, index) => {
        const rate = RATES[index] ?? RATES[0];
        item.style.transform = `translate3d(0, ${(progress * rate * rect.height).toFixed(1)}px, 0)`;
      });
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
      className="vt-grain vt-seam-top relative z-10 bg-vt-panel pb-24 pt-14 [overflow-x:clip] sm:pb-40 sm:pt-16"
      id="work"
    >
      <div className="relative mx-auto max-w-[92rem] px-5 sm:px-10">
        <div className="grid gap-12 lg:grid-cols-[1.5fr_1fr] lg:gap-16">
          <div
            className="-ml-[12vw] flex flex-wrap items-start gap-4 sm:-ml-[14vw] sm:flex-nowrap sm:gap-6 lg:-ml-[16vw]"
            ref={groupRef}
          >
            {STRIP.map((item, index) => (
              <figure
                className={`relative shrink-0 will-change-transform ${item.width} ${item.offset}`}
                key={item.photo.id}
              >
                <Photo
                  className={index === 1 ? "aspect-[3/4]" : "aspect-[4/5]"}
                  photo={item.photo}
                  sizes="(min-width: 640px) 34vw, 62vw"
                />
                <figcaption className="vt-caption mt-3 text-vt-mute">{item.caption}</figcaption>
                {"stamp" in item && item.stamp ? (
                  <VerifiedStamp
                    className="absolute -right-4 top-4 text-[0.5rem] sm:-right-6 sm:text-[0.7rem]"
                    label={item.stamp.label}
                    rotate={index === 0 ? 6 : -8}
                    tone={index === 0 ? "ink" : "green"}
                    until={item.stamp.until}
                  />
                ) : null}
              </figure>
            ))}
          </div>

          <Reveal className="lg:pt-10">
            <p className="vt-label text-vt-signal-deep">Work we verify for</p>
            <h2 className="vt-display mt-4 max-w-[14ch] text-display-sm text-vt-bone">
              Sixteen kinds of work. Each one asks for its own papers.
            </h2>
            <ul className="mt-8 columns-2 gap-x-8 border-t border-vt-bone/20 pt-6 text-base text-vt-dim">
              {occupations.map((occupation) => (
                <li className="border-b border-vt-bone/10 py-2" key={occupation}>
                  {occupation}
                </li>
              ))}
            </ul>
          </Reveal>
        </div>
      </div>
    </section>
  );
}
