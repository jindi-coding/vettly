import Link from "next/link";
import { useRouter } from "next/router";
import { useCallback, useEffect, useRef, useState } from "react";

import { useSmoothScroll } from "@/features/marketing/components/shell/SmoothScrollProvider";
import { VettlyWordmark } from "@/features/marketing/components/shell/VettlyMark";
import { marketingNav } from "@/features/marketing/data/site";
import { useAuth } from "@/features/auth/hooks/useAuth";
import { getRedirectForRoles } from "@/features/auth/utils/roleRedirects";
import { scrollBus } from "@/features/marketing/lib/scrollBus";
import { cn } from "@/lib/utils";

/** Where "Get started" sends someone, given what we know about their session. */
function useEntryHref(): string {
  const { hasHydrated, isAuthenticated, user } = useAuth();

  if (hasHydrated && isAuthenticated) {
    return getRedirectForRoles(user?.roles);
  }

  return "/auth/register";
}

export function MarketingNav() {
  const router = useRouter();
  const { scrollTo } = useSmoothScroll();
  // The nav lives on every public page, but its targets are home-page sections.
  // Off the home page they become real navigations rather than dead anchors.
  const isHome = router.pathname === "/";
  const resolveHref = (href: string) => (href.startsWith("#") && !isHome ? `/${href}` : href);
  const { hasHydrated, isAuthenticated, user } = useAuth();
  const entryHref = useEntryHref();

  const [hidden, setHidden] = useState(false);
  const [scrolled, setScrolled] = useState(false);
  const [menuOpen, setMenuOpen] = useState(false);
  const lastScrollRef = useRef(0);

  const isSignedIn = hasHydrated && isAuthenticated;
  const displayName = user?.name || user?.email || "your dashboard";

  useEffect(() => {
    const onScroll = () => {
      const current = window.scrollY;
      const previous = lastScrollRef.current;
      lastScrollRef.current = current;

      setScrolled(current > 24);
      // Ignore rubber-band jitter; only react to a decisive direction change.
      if (Math.abs(current - previous) < 6) return;
      setHidden(current > previous && current > 220);
    };

    window.addEventListener("scroll", onScroll, { passive: true });
    return () => window.removeEventListener("scroll", onScroll);
  }, []);

  useEffect(() => {
    if (!menuOpen) return;

    const onKey = (event: KeyboardEvent) => {
      if (event.key === "Escape") setMenuOpen(false);
    };

    window.addEventListener("keydown", onKey);
    return () => window.removeEventListener("keydown", onKey);
  }, [menuOpen]);

  const jump = useCallback(
    (href: string) => (event: React.MouseEvent) => {
      if (!href.startsWith("#") || !isHome) return;
      event.preventDefault();
      setMenuOpen(false);
      scrollTo(href, { offset: -12 });
    },
    [scrollTo, isHome]
  );

  return (
    <>
      <header
        className={cn(
          "fixed inset-x-0 top-0 z-50 transition-transform duration-500 ease-swift",
          hidden && !menuOpen ? "-translate-y-full" : "translate-y-0"
        )}
      >
        <div
          className={cn(
            "border-b transition-colors duration-500",
            scrolled || menuOpen
              ? "border-vt-line/80 bg-vt-void/80 backdrop-blur-xl"
              : "border-transparent bg-transparent"
          )}
        >
          <div className="mx-auto flex h-16 max-w-[92rem] items-center justify-between gap-6 px-5 sm:px-8">
            <Link
              aria-label="Vettly home"
              className="flex h-10 shrink-0 items-center"
              data-cursor="link"
              href="/"
              onClick={() => setMenuOpen(false)}
            >
              <VettlyWordmark />
            </Link>

            <nav className="hidden items-center gap-8 lg:flex">
              {marketingNav.map((item) => (
                <a
                  className="group flex items-baseline gap-2 text-[0.8125rem] text-vt-dim hover:text-vt-bone"
                  data-cursor="link"
                  data-vt-transition
                  href={resolveHref(item.href)}
                  key={item.href}
                  onClick={jump(item.href)}
                >
                  {item.label}
                </a>
              ))}
            </nav>

            <div className="flex items-center gap-3">
              {isSignedIn ? (
                <Link
                  className="group hidden items-center gap-2 rounded-full border border-vt-line bg-vt-panel/70 px-4 py-2 text-xs text-vt-dim hover:border-vt-signal/60 hover:text-vt-bone sm:flex"
                  data-cursor="link"
                  data-vt-transition
                  href={entryHref}
                >
                  <span className="h-2 w-2 rounded-full bg-vt-signal" />
                  <span className="max-w-[12rem] truncate">Continue to {displayName}</span>
                </Link>
              ) : (
                <Link
                  className="hidden h-10 items-center px-1 text-[0.8125rem] text-vt-dim hover:text-vt-bone sm:inline-flex"
                  data-cursor="link"
                  data-vt-transition
                  href="/auth/login"
                >
                  Log in
                </Link>
              )}

              <Link
                className="group relative hidden overflow-hidden rounded-full bg-vt-signal-deep px-5 py-2 text-[0.8125rem] font-semibold text-white sm:inline-flex"
                data-cursor="link"
                data-vt-transition
                href={entryHref}
              >
                <span className="relative z-10">{isSignedIn ? "Dashboard" : "Get started"}</span>
                <span className="absolute inset-0 -translate-x-full bg-vt-bone transition-transform duration-500 ease-swift group-hover:translate-x-0" />
              </Link>

              <button
                aria-expanded={menuOpen}
                aria-label={menuOpen ? "Close menu" : "Open menu"}
                className="flex h-10 w-10 flex-col items-center justify-center gap-2 rounded-full border border-vt-line lg:hidden"
                data-cursor="link"
                onClick={() => setMenuOpen((open) => !open)}
                type="button"
              >
                <span
                  className={cn(
                    "h-px w-4 bg-vt-bone transition-transform duration-300 ease-swift",
                    menuOpen && "translate-y-[3.5px] rotate-45"
                  )}
                />
                <span
                  className={cn(
                    "h-px w-4 bg-vt-bone transition-transform duration-300 ease-swift",
                    menuOpen && "-translate-y-[3.5px] -rotate-45"
                  )}
                />
              </button>
            </div>
          </div>
        </div>

        <ScrollProgressLine />
      </header>

      <div
        className={cn(
          "bg-vt-void/96 fixed inset-0 z-40 flex flex-col justify-end px-6 pb-16 pt-28 backdrop-blur-xl transition-all duration-500 ease-swift lg:hidden",
          menuOpen ? "pointer-events-auto opacity-100" : "pointer-events-none opacity-0"
        )}
      >
        <nav className="flex flex-col gap-1">
          {marketingNav.map((item, index) => (
            <a
              className={cn(
                "flex items-baseline gap-4 border-b border-vt-line/70 py-5 transition-all duration-500 ease-swift",
                menuOpen ? "translate-y-0 opacity-100" : "translate-y-6 opacity-0"
              )}
              href={resolveHref(item.href)}
              key={item.href}
              onClick={jump(item.href)}
              style={{ transitionDelay: menuOpen ? `${120 + index * 60}ms` : "0ms" }}
            >
              <span className="vt-display text-3xl text-vt-bone">{item.label}</span>
            </a>
          ))}
        </nav>

        <div className="mt-10 flex flex-col gap-3">
          <Link
            className="inline-flex items-center justify-center rounded-full bg-vt-signal-deep px-6 py-4 text-base font-semibold text-white"
            href={entryHref}
            onClick={() => setMenuOpen(false)}
          >
            {isSignedIn ? "Go to dashboard" : "Get started"}
          </Link>
          {!isSignedIn ? (
            <Link
              className="inline-flex items-center justify-center rounded-full border border-vt-line px-6 py-4 text-base font-semibold text-vt-dim"
              href="/auth/login"
              onClick={() => setMenuOpen(false)}
            >
              Log in
            </Link>
          ) : null}
        </div>
      </div>
    </>
  );
}

/** Hairline reading of document progress, pinned under the nav bar. */
function ScrollProgressLine() {
  const fillRef = useRef<HTMLDivElement | null>(null);

  useEffect(
    () =>
      // Driven off the scene bus, which is already updated once per scroll
      // frame — a second RAF loop here would just burn battery.
      scrollBus.subscribe((state) => {
        const fill = fillRef.current;
        if (!fill) return;
        fill.style.transform = `scaleX(${state.scroll.toFixed(4)})`;
      }),
    []
  );

  return (
    <div className="h-px w-full bg-vt-line/40">
      <div
        className="h-px origin-left bg-gradient-to-r from-vt-signal via-vt-beam to-vt-signal"
        ref={fillRef}
        style={{ transform: "scaleX(0)" }}
      />
    </div>
  );
}
