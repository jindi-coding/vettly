import Link from "next/link";

import { legalDocs } from "@/features/marketing/components/legal/legalDocs";
import { cn } from "@/lib/utils";

export type LegalDocNavProps = {
  /** `router.pathname` of the document being read. */
  activePath: string;
};

/** Sidebar index for `lg+`. The document you are reading sits on white. */
export function LegalDocRail({ activePath }: LegalDocNavProps) {
  return (
    <nav
      aria-label="Legal documents"
      className="flex flex-col overflow-hidden rounded-2xl border border-vt-line bg-vt-ink shadow-vt-soft"
    >
      {legalDocs.map((doc, index) => {
        const isActive = doc.href === activePath;

        return (
          <Link
            aria-current={isActive ? "page" : undefined}
            className={cn(
              "px-4 py-3 text-sm leading-snug",
              index > 0 && "border-t border-vt-line",
              isActive
                ? "bg-vt-panel font-semibold text-vt-bone"
                : "text-vt-dim hover:bg-vt-panel hover:text-vt-bone"
            )}
            data-cursor="link"
            data-vt-transition
            href={doc.href}
            key={doc.href}
          >
            {doc.label}
          </Link>
        );
      })}
    </nav>
  );
}

/** The same index below `lg`, as a horizontally scrollable chip row. */
export function LegalDocChips({ activePath }: LegalDocNavProps) {
  return (
    <nav
      aria-label="Legal documents"
      className="-mx-5 flex gap-2 overflow-x-auto px-5 pb-2 sm:-mx-8 sm:px-8"
    >
      {legalDocs.map((doc) => {
        const isActive = doc.href === activePath;

        return (
          <Link
            aria-current={isActive ? "page" : undefined}
            className={cn(
              "shrink-0 rounded-full border bg-vt-ink px-4 py-2 text-sm shadow-vt-soft",
              isActive
                ? "border-vt-signal font-semibold text-vt-bone"
                : "border-vt-line text-vt-dim hover:bg-vt-panel"
            )}
            data-vt-transition
            href={doc.href}
            key={doc.href}
          >
            {doc.label}
          </Link>
        );
      })}
    </nav>
  );
}
