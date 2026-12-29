import { EmployerLedger, WorkerLedger } from "@/features/marketing/components/pricing";
import { Reveal } from "@/features/marketing/components/primitives";
import { usePlanCatalogue } from "@/features/marketing/hooks/usePlanCatalogue";

/**
 * What it costs, on the home page. The same two ledgers as /pricing, without
 * the credit packs, closed by a single button to the full list.
 */
export function PricingBand() {
  const { workerPlan, employerPlans } = usePlanCatalogue();

  return (
    <section
      className="vt-grain vt-seam-top relative z-10 px-5 pb-24 pt-16 sm:px-10 sm:pb-36 sm:pt-20"
      id="pricing"
    >
      <div className="relative mx-auto max-w-[92rem]">
        <Reveal className="vt-copy-plate max-w-2xl">
          <p className="vt-label text-vt-signal-deep">What it costs</p>
          <h2 className="vt-display mt-4 max-w-[16ch] text-display-md text-vt-bone">
            You pay once. Nothing renews on its own.
          </h2>
        </Reveal>

        <div className="mt-16 grid gap-16 lg:grid-cols-[1fr_1.1fr] lg:gap-24">
          <WorkerLedger entryHref="/auth/register" plan={workerPlan} />
          <EmployerLedger
            entryHref="/employer/search"
            more={{ label: "See all prices", href: "/pricing" }}
            plans={employerPlans}
          />
        </div>
      </div>
    </section>
  );
}
