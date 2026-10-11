import Link from "next/link";

import type { BillingPlanDto } from "@/features/billing/types/billing.types";
import { formatMoney } from "@/features/billing/utils/billing.utils";
import { getDurationLabel, getViewCredits } from "@/features/billing/utils/plan.utils";
import { MagneticButton, Reveal, VerifiedStamp } from "@/features/marketing/components/primitives";
import { workerPlanLines } from "@/features/marketing/data/pricing";

export type WorkerLedgerProps = {
  plan: BillingPlanDto | undefined;
  entryHref: string;
};

/**
 * The worker price, set at display scale on its own: it is the one number
 * most readers came for. Used on the home page's pricing band and again on
 * the pricing page, so the two can never disagree.
 */
export function WorkerLedger({ plan, entryHref }: WorkerLedgerProps) {
  const window = plan ? getDurationLabel(plan) : null;

  return (
    <Reveal className="vt-copy-plate relative">
      <p className="vt-label text-vt-dim">Looking for work</p>

      {plan ? (
        <>
          <p className="vt-display mt-3 text-display-lg text-vt-bone">
            {formatMoney(plan.price, plan.currency)}
          </p>
          <p className="mt-2 text-xl text-vt-dim">once, for {window}</p>
        </>
      ) : (
        <p className="vt-display mt-3 text-display-lg text-vt-mute">—</p>
      )}

      <VerifiedStamp
        className="absolute right-0 top-2 text-[0.6rem] sm:text-[0.75rem] lg:right-4"
        label="Identity · Papers"
        rotate={8}
        tone="green"
        until={window ? `${window} from today` : "renewal"}
      />

      <ul className="mt-8 divide-y divide-vt-bone/15 border-y border-vt-bone/20 text-base text-vt-dim">
        {workerPlanLines.map((line) => (
          <li className="flex items-start gap-3 py-3" key={line}>
            <Tick />
            {line}
          </li>
        ))}
      </ul>

      <div className="mt-8">
        <MagneticButton href={entryHref} size="lg">
          Get verified
        </MagneticButton>
      </div>
    </Reveal>
  );
}

export type EmployerLedgerProps = {
  plans: readonly BillingPlanDto[];
  /** Standalone credit packs. Omitted on the home page, listed on /pricing. */
  viewPacks?: readonly BillingPlanDto[];
  hirePacks?: readonly BillingPlanDto[];
  entryHref: string;
  /** Where the secondary action goes. The home page points at /pricing. */
  more?: { label: string; href: string };
};

/**
 * The employer plans as one hairline table: name, what it carries, price.
 * With `viewPacks` or `hirePacks` it grows two more tables for the extras an
 * employer can buy on top of a plan.
 */
export function EmployerLedger({
  plans,
  viewPacks,
  hirePacks,
  entryHref,
  more
}: EmployerLedgerProps) {
  return (
    <Reveal className="vt-copy-plate" delay={0.08}>
      <p className="vt-label text-vt-dim">Hiring someone</p>
      <p className="vt-prose mt-3 max-w-[50ch] text-lg text-vt-dim">
        Pick a plan, then spend credits as you go. A view shows you someone&rsquo;s contact details.
        A hire sends them a job offer with the terms attached.
      </p>

      <table className="mt-8 w-full border-t border-vt-bone/20 text-left">
        <tbody className="divide-y divide-vt-bone/15">
          {plans.map((plan) => (
            <tr className="vt-row-hover align-baseline" key={plan.id}>
              <th className="py-4 pr-4 text-base font-semibold text-vt-bone" scope="row">
                {plan.name}
                {plan.description ? (
                  <span className="mt-0.5 block text-sm font-normal text-vt-mute">
                    {plan.description}
                  </span>
                ) : null}
              </th>
              <td className="py-4 pr-4 text-sm text-vt-mute">
                {getViewCredits(plan)} views · {plan.hireCreditAmount} hires ·{" "}
                {getDurationLabel(plan)}
              </td>
              <td className="vt-display py-4 text-right text-2xl text-vt-bone">
                {formatMoney(plan.price, plan.currency)}
              </td>
            </tr>
          ))}
        </tbody>
      </table>

      {viewPacks && viewPacks.length > 0 ? (
        <PackTable
          note="On top of a plan you already have. Views do not send job offers."
          packs={viewPacks}
          title="Extra views"
        />
      ) : null}

      {hirePacks && hirePacks.length > 0 ? (
        <PackTable
          note="For the months you hire more than the plan expected."
          packs={hirePacks}
          title="Extra job offers"
        />
      ) : null}

      <div className="mt-8 flex flex-wrap items-center gap-6">
        {more ? (
          <>
            <MagneticButton href={more.href} size="lg" variant="outline">
              {more.label}
            </MagneticButton>
            <Link
              className="inline-flex min-h-10 items-center border-b border-vt-bone/30 pb-1 text-base font-semibold text-vt-bone hover:border-vt-signal-deep hover:text-vt-signal-deep"
              data-vt-transition
              href={entryHref}
            >
              Start hiring
            </Link>
          </>
        ) : (
          <MagneticButton href={entryHref} size="lg">
            Start hiring
          </MagneticButton>
        )}
      </div>
    </Reveal>
  );
}

function PackTable({
  title,
  note,
  packs
}: {
  title: string;
  note: string;
  packs: readonly BillingPlanDto[];
}) {
  return (
    <div className="mt-10">
      <p className="vt-label text-vt-bone">{title}</p>
      <p className="mt-1 text-sm text-vt-mute">{note}</p>
      <table className="mt-4 w-full border-t border-vt-bone/20 text-left">
        <tbody className="divide-y divide-vt-bone/15">
          {packs.map((pack) => (
            <tr className="vt-row-hover align-baseline" key={pack.id}>
              <th className="py-3 pr-4 text-base font-medium text-vt-bone" scope="row">
                {pack.name}
              </th>
              <td className="vt-display py-3 text-right text-xl text-vt-bone">
                {formatMoney(pack.price, pack.currency)}
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

function Tick() {
  return (
    <span
      aria-hidden="true"
      className="mt-1 flex h-5 w-5 shrink-0 items-center justify-center rounded-full bg-vt-signal/15 text-xs font-bold text-vt-signal-deep"
    >
      ✓
    </span>
  );
}
