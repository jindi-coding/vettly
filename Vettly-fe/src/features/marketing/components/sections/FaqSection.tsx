import { Reveal } from "@/features/marketing/components/primitives";
import { faqItems } from "@/features/marketing/data/site";

/**
 * Native `<details>` rather than a scripted accordion: it opens without
 * JavaScript, it is findable by in-page search, and screen readers already know
 * what it is.
 */
export function FaqSection() {
  return (
    <section
      className="vt-grain vt-seam-top relative z-10 bg-vt-panel px-5 pb-16 pt-20 sm:px-10 sm:pb-24 sm:pt-32"
      id="questions"
    >
      <div className="relative mx-auto grid max-w-[92rem] gap-14 lg:grid-cols-[0.85fr_1.15fr] lg:gap-24">
        <Reveal className="lg:sticky lg:top-28 lg:self-start">
          <p className="vt-label text-vt-signal-deep">Questions</p>
          <h2 className="vt-display mt-4 max-w-[14ch] text-display-md text-vt-bone">
            The things people ask before they sign up.
          </h2>
          <p className="vt-prose mt-6 max-w-md text-lg text-vt-dim">
            Mostly about documents, money and how long it takes. If yours is not here, the support
            address at the bottom of this page reaches a person.
          </p>
        </Reveal>

        <Reveal className="divide-y divide-vt-bone/15 border-y border-vt-bone/20" stagger={0.05}>
          {faqItems.map((item) => (
            <details className="group py-6" key={item.q}>
              <summary className="flex cursor-pointer list-none items-start justify-between gap-6 py-1 text-xl font-semibold text-vt-bone marker:content-none">
                {item.q}
                <span
                  aria-hidden="true"
                  className="mt-1 flex h-7 w-7 shrink-0 items-center justify-center rounded-full border border-vt-edge text-vt-dim group-open:rotate-45"
                  data-vt-transition="tap"
                >
                  +
                </span>
              </summary>
              <p className="vt-prose mt-4 max-w-[62ch] text-base text-vt-dim">{item.a}</p>
            </details>
          ))}
        </Reveal>
      </div>
    </section>
  );
}
