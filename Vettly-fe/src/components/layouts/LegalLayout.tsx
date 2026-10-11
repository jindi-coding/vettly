import Link from "next/link";
import { useRouter } from "next/router";
import { useRef, type PropsWithChildren } from "react";

import {
  LegalDocChips,
  LegalDocRail,
  ReadingProgress,
  findLegalDocIndex,
  legalDocs
} from "@/features/marketing/components/legal";
import { SplitText } from "@/features/marketing/components/primitives";
import { MarketingPageShell } from "@/features/marketing/components/shell/MarketingPageShell";
import { cn } from "@/lib/utils";

type LegalLayoutProps = PropsWithChildren<{
  title: string;
  lastUpdated?: string;
}>;

/**
 * Every legal page ships the same plain markup — `<section>` wrapping an `<h2>`,
 * paragraphs and unordered lists. All of the typography is applied from out here
 * so a document never carries a class of its own, and so a rewrite of the look
 * touches one file instead of six.
 */
const documentStyles = [
  // A rule opens each section.
  "[&>section+section]:mt-14 [&>section+section]:border-t [&>section+section]:border-vt-line",
  "[&>section+section]:pt-14",

  // Headings.
  "[&>section>h2]:font-display [&>section>h2]:text-[1.55rem] [&>section>h2]:font-semibold",
  "[&>section>h2]:leading-[1.2] [&>section>h2]:tracking-[-0.02em] [&>section>h2]:text-vt-bone",

  // Body: long-form leading, a step back from the headings.
  "[&>section>p]:mt-5 [&>section>p]:text-[1.0625rem] [&>section>p]:leading-[1.8]",
  "[&>section>p]:text-vt-dim",

  // Lists: green markers, leading a touch tighter than paragraphs.
  "[&>section>ul]:mt-5 [&>section>ul]:list-disc [&>section>ul]:space-y-2 [&>section>ul]:pl-5",
  "[&>section>ul>li]:pl-1.5 [&>section>ul>li]:text-[1.0625rem] [&>section>ul>li]:leading-[1.65]",
  "[&>section>ul>li]:text-vt-dim [&>section>ul>li]:marker:text-vt-signal",

  // Emphasis and links.
  "[&_strong]:font-semibold [&_strong]:text-vt-bone",
  "[&_a]:text-vt-signal-deep [&_a]:underline [&_a]:underline-offset-[4px]",
  // `.vt-surface *` clears transition-property, and these links carry no
  // attribute of ours to opt back in with — so restore it by selector.
  "[&_a]:[transition-property:color]",
  "[&_a:hover]:text-vt-bone",

  // Print: let the columns run full width and keep the ink black.
  "print:max-w-none",
  "print:[&_*]:!text-black",
  "print:[&>section+section]:!mt-8 print:[&>section+section]:!border-black/20",
  "print:[&>section+section]:!pt-8",
  "print:[&>section>h2]:break-after-avoid",
  "print:[&>section>ul>li]:marker:!text-black"
].join(" ");

export function LegalLayout({ title, lastUpdated, children }: LegalLayoutProps) {
  const router = useRouter();
  const articleRef = useRef<HTMLElement>(null);

  const activeIndex = findLegalDocIndex(router.pathname);
  const previousDoc = activeIndex > 0 ? legalDocs[activeIndex - 1] : undefined;
  const nextDoc = activeIndex >= 0 ? legalDocs[activeIndex + 1] : undefined;

  const description = lastUpdated
    ? `${title} for Vettly, where South African workers prove who they are once and employers find them. Last updated ${lastUpdated}.`
    : `${title} for Vettly, where South African workers prove who they are once and employers find them.`;

  return (
    <MarketingPageShell description={description} title={title}>
      <div className="print:bg-white">
        {/* Sits one pixel under the fixed nav, which owns the top of the viewport. */}
        <div className="sticky top-[calc(4.5rem+1px)] z-20 lg:hidden print:hidden">
          <ReadingProgress targetRef={articleRef} />
        </div>

        <header className="mx-auto max-w-[92rem] px-5 pb-10 pt-32 sm:px-8 sm:pt-40 print:pt-0">
          <p className="vt-label text-vt-signal-deep print:!text-black">The legal bits</p>

          <SplitText
            as="h1"
            className="vt-display mt-4 max-w-[18ch] text-display-sm text-vt-bone print:!text-black"
            mode="words"
            text={title}
            trigger="mount"
          />

          {lastUpdated ? (
            <p className="mt-6 text-sm text-vt-dim print:!text-black">
              We last changed this on {lastUpdated}.
            </p>
          ) : null}
        </header>

        {/* `grid-cols-1` rather than an implicit auto track: an auto track sizes
            to its content and lets the 33rem article push a phone into a
            horizontal scroll. */}
        <div className="mx-auto grid max-w-[92rem] grid-cols-1 gap-10 px-5 pb-28 sm:px-8 lg:grid-cols-[16rem_minmax(0,1fr)] lg:gap-14 print:block print:pb-0">
          <aside className="lg:sticky lg:top-32 lg:self-start print:hidden">
            <p className="vt-label text-vt-bone">Other documents</p>

            <div className="mt-4 lg:hidden">
              <LegalDocChips activePath={router.pathname} />
            </div>

            <div className="mt-4 hidden lg:block">
              <LegalDocRail activePath={router.pathname} />
            </div>
          </aside>

          <div className="min-w-0">
            {/* The card hugs the 33rem text column rather than the grid track,
                so the page does not read as one huge half-empty sheet. */}
            <div className="max-w-[38.25rem] rounded-2xl border border-vt-line bg-vt-ink px-6 py-10 shadow-vt-soft sm:px-10 sm:py-12 print:max-w-none print:rounded-none print:border-0 print:p-0 print:shadow-none">
              {/* ~72 characters per line at this size — legal text at full width is unreadable. */}
              <article className={cn("max-w-[33rem]", documentStyles)} ref={articleRef}>
                {children}
              </article>
            </div>

            {previousDoc || nextDoc ? (
              <nav
                aria-label="Other legal documents"
                className="mt-8 grid max-w-[38.25rem] gap-4 sm:grid-cols-2 print:hidden"
              >
                {previousDoc ? (
                  <Link
                    aria-label={`Go back to ${previousDoc.label}`}
                    className="rounded-2xl border border-vt-line bg-vt-ink px-5 py-4 shadow-vt-soft hover:bg-vt-panel"
                    data-cursor="link"
                    data-vt-transition
                    href={previousDoc.href}
                  >
                    <span className="block text-sm text-vt-dim">Back to</span>
                    <span className="mt-1 block text-base font-semibold text-vt-bone">
                      {previousDoc.label}
                    </span>
                  </Link>
                ) : (
                  <span />
                )}

                {nextDoc ? (
                  <Link
                    aria-label={`Read ${nextDoc.label} next`}
                    className="rounded-2xl border border-vt-line bg-vt-ink px-5 py-4 shadow-vt-soft hover:bg-vt-panel sm:text-right"
                    data-cursor="link"
                    data-vt-transition
                    href={nextDoc.href}
                  >
                    <span className="block text-sm text-vt-dim">Next</span>
                    <span className="mt-1 block text-base font-semibold text-vt-bone">
                      {nextDoc.label}
                    </span>
                  </Link>
                ) : null}
              </nav>
            ) : null}
          </div>
        </div>
      </div>
    </MarketingPageShell>
  );
}
