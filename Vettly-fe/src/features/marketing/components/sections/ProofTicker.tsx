import { Marquee } from "@/features/marketing/components/primitives";
import { proofTicker } from "@/features/marketing/data/site";

/**
 * The first hard edge on the page. The stage above it is a pale, airy field of
 * paper and floating objects; this band drops straight to navy and lists the
 * checks in one line, so the scroll has a floor to land on before the reading
 * starts.
 */
export function ProofTicker() {
  return (
    <section
      aria-label="What gets checked"
      className="vt-grain vt-grain-deep relative z-10 overflow-hidden border-y border-vt-deep-line bg-vt-deep py-6"
    >
      <Marquee
        className="text-base font-medium text-vt-deep-dim sm:text-lg"
        items={proofTicker.map((item) => (
          <span className="inline-flex items-center gap-3 whitespace-nowrap" key={item}>
            <span aria-hidden="true" className="h-2 w-2 rounded-full bg-vt-signal" />
            {item}
          </span>
        ))}
        separator={<span className="text-vt-deep-line">/</span>}
        speed="slow"
      />
    </section>
  );
}
