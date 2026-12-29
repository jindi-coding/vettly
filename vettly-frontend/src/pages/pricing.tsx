import { useAuth } from "@/features/auth/hooks/useAuth";
import { getRedirectForRoles } from "@/features/auth/utils/roleRedirects";
import { EmployerLedger, WorkerLedger } from "@/features/marketing/components/pricing";
import { Reveal, SplitText } from "@/features/marketing/components/primitives";
import { ClosingCta } from "@/features/marketing/components/sections";
import { MarketingPageShell } from "@/features/marketing/components/shell/MarketingPageShell";
import { pricingFaq } from "@/features/marketing/data/pricing";
import { usePlanCatalogue } from "@/features/marketing/hooks/usePlanCatalogue";

const PAGE_DESCRIPTION =
  "What Vettly costs. Workers pay once to be seen by employers. Employers buy a plan and spend credits to reach workers and offer them work.";

/**
 * The full price list: the same two ledgers as the home page's pricing band,
 * plus the credit packs an employer can buy on top of a plan, three money
 * questions, and the two doors. Prices come from the live catalogue and fall
 * back to the seeded values, never to an error where a number belongs.
 */
export default function PricingPage() {
  const { workerPlan, employerPlans, viewPacks, hirePacks } = usePlanCatalogue();
  const { hasHydrated, isAuthenticated, user } = useAuth();

  const isSignedIn = hasHydrated && isAuthenticated;
  const dashboardHref = getRedirectForRoles(user?.roles);
  const employerHref = isSignedIn
    ? dashboardHref
    : "/auth/choose-account-type?mode=register&role=employer";
  const workerHref = isSignedIn
    ? dashboardHref
    : "/auth/choose-account-type?mode=register&role=worker";

  return (
    <MarketingPageShell description={PAGE_DESCRIPTION} title="Pricing">
      <section className="relative z-10 px-5 pb-16 pt-36 sm:px-10 sm:pb-20 sm:pt-44" id="top">
        <div className="mx-auto max-w-[92rem]">
          <p className="vt-label text-vt-signal-deep">Prices</p>
          {/* Not `cn()`: tailwind-merge reads `text-display-*` as a colour. */}
          <SplitText
            as="h1"
            className="vt-display mt-4 max-w-[12ch] text-display-xl text-vt-bone"
            delay={0.2}
            mode="lines"
            stagger={0.09}
            text="You pay once."
            trigger="mount"
          />
          <p className="mt-6 max-w-[40ch] text-lg text-vt-dim sm:text-xl">
            No monthly bill. We never keep your card.
          </p>
        </div>
      </section>

      <section className="relative z-10 px-5 pb-24 sm:px-10 sm:pb-36" id="plans">
        <div className="mx-auto grid max-w-[92rem] gap-16 lg:grid-cols-[1fr_1.1fr] lg:gap-24">
          <WorkerLedger entryHref={workerHref} plan={workerPlan} />
          <EmployerLedger
            entryHref={employerHref}
            hirePacks={hirePacks}
            plans={employerPlans}
            viewPacks={viewPacks}
          />
        </div>
      </section>

      <section
        className="vt-grain vt-seam-top relative z-10 bg-vt-panel px-5 pb-20 pt-16 sm:px-10 sm:pb-28 sm:pt-24"
        id="questions"
      >
        <div className="mx-auto grid max-w-[92rem] gap-10 lg:grid-cols-[0.85fr_1.15fr] lg:gap-24">
          <Reveal>
            <p className="vt-label text-vt-signal-deep">Before you pay</p>
            <h2 className="vt-display mt-4 max-w-[14ch] text-display-md text-vt-bone">
              The money questions.
            </h2>
          </Reveal>

          <Reveal className="divide-y divide-vt-bone/15 border-y border-vt-bone/20" stagger={0.05}>
            {pricingFaq.map((item) => (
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

      <ClosingCta />
    </MarketingPageShell>
  );
}
