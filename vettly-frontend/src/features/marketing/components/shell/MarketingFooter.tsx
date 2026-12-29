import Link from "next/link";
import { useRouter } from "next/router";

import { VettlyMark } from "@/features/marketing/components/shell/VettlyMark";
import { legalLinks, marketingNav, occupations } from "@/features/marketing/data/site";

const currentYear = new Date().getFullYear();

const occupationLine = occupations.join(" · ");

const startLinks = [
  { label: "Get verified", href: "/worker/onboarding" },
  { label: "Hire someone", href: "/employer/search" }
];

export function MarketingFooter() {
  const router = useRouter();
  // Section links are home-page anchors; off the home page they need the route.
  const resolveHref = (href: string) =>
    href.startsWith("#") && router.pathname !== "/" ? `/${href}` : href;

  return (
    <footer className="vt-grain vt-grain-deep vt-seam-top-deep relative z-10 overflow-hidden bg-vt-deep">
      <div className="relative mx-auto max-w-[92rem] px-5 py-16 sm:px-8 sm:py-20">
        <div className="grid gap-12 lg:grid-cols-[1.4fr_1fr_1fr_1.1fr]">
          <div>
            <VettlyMark className="h-9 w-9 text-vt-signal" />
            <p className="vt-display mt-6 max-w-xs text-3xl leading-[1.05] text-vt-deep-bone">
              Checked once, so you can stop proving it.
            </p>
            <p className="mt-4 max-w-sm text-sm leading-relaxed text-vt-deep-dim">
              Vettly verifies identity, papers, vehicles and companies for driving, cleaning,
              security and trade work across South Africa. Workers pay once to be checked. Employers
              pay to reach the people who passed.
            </p>
            <p className="mt-5 text-sm text-vt-deep-dim">
              <a
                className="inline-flex min-h-10 items-center font-semibold text-vt-deep-bone hover:text-vt-signal"
                data-vt-transition
                href="mailto:support@vettly.com"
              >
                support@vettly.com
              </a>
            </p>
          </div>

          <nav aria-label="Site sections">
            <p className="vt-label text-vt-deep-bone">Site</p>
            <ul className="mt-3">
              {marketingNav.map((item) => (
                <li key={item.href}>
                  <Link
                    className="inline-flex min-h-10 items-center text-sm text-vt-deep-dim hover:text-vt-signal"
                    data-cursor="link"
                    data-vt-transition
                    href={resolveHref(item.href)}
                  >
                    {item.label}
                  </Link>
                </li>
              ))}
            </ul>
          </nav>

          <nav aria-label="Get started">
            <p className="vt-label text-vt-deep-bone">Start</p>
            <ul className="mt-3">
              {startLinks.map((link) => (
                <li key={link.href}>
                  <Link
                    className="inline-flex min-h-10 items-center text-sm text-vt-deep-dim hover:text-vt-signal"
                    data-cursor="link"
                    data-vt-transition
                    href={link.href}
                  >
                    {link.label}
                  </Link>
                </li>
              ))}
              <li>
                <Link
                  className="inline-flex min-h-10 items-center text-sm text-vt-deep-dim hover:text-vt-signal"
                  data-cursor="link"
                  data-vt-transition
                  href="/pricing"
                >
                  Pricing
                </Link>
              </li>
              <li>
                <Link
                  className="inline-flex min-h-10 items-center text-sm text-vt-deep-dim hover:text-vt-signal"
                  data-cursor="link"
                  data-vt-transition
                  href="/auth/login"
                >
                  Log in
                </Link>
              </li>
            </ul>
          </nav>

          <nav aria-label="Legal">
            <p className="vt-label text-vt-deep-bone">Legal</p>
            <ul className="mt-3">
              {legalLinks.map((item) => (
                <li key={item.href}>
                  <Link
                    className="inline-flex min-h-10 items-center text-sm text-vt-deep-dim hover:text-vt-signal"
                    data-cursor="link"
                    data-vt-transition
                    href={item.href}
                  >
                    {item.label}
                  </Link>
                </li>
              ))}
            </ul>
          </nav>
        </div>

        <div className="mt-14 border-t border-vt-deep-line pt-10">
          <p className="vt-label text-vt-deep-bone">Work we verify for</p>
          <p className="mt-4 max-w-xl text-sm leading-relaxed text-vt-deep-dim">{occupationLine}</p>
        </div>

        <div className="mt-10 flex flex-col gap-4 border-t border-vt-deep-line pt-8 text-xs text-vt-deep-dim sm:flex-row sm:items-center sm:justify-between">
          <p>© {currentYear} Vettly</p>
          <p>Built for workers and employers who need the checks to hold up</p>
        </div>
      </div>
    </footer>
  );
}
