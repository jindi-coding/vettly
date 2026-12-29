import { MagneticButton, SplitText } from "@/features/marketing/components/primitives";
import { useAuth } from "@/features/auth/hooks/useAuth";
import { getRedirectForRoles } from "@/features/auth/utils/roleRedirects";

/**
 * The first screen, kept to a headline, one line and two doors. On the right
 * the ID card gathers out of the point field behind the page: the first form
 * of five, and the only object on the stage. Everything the old hero said in
 * small print is said again, larger, in the sections that follow.
 */
export function Hero() {
  const { hasHydrated, isAuthenticated, user } = useAuth();
  const isSignedIn = hasHydrated && isAuthenticated;
  const entryHref = isSignedIn ? getRedirectForRoles(user?.roles) : "/auth/register";

  return (
    <section
      className="vt-grain relative z-10 flex flex-col-reverse [overflow-x:clip] lg:grid lg:min-h-[100svh] lg:grid-cols-[minmax(0,1.05fr)_minmax(0,0.95fr)]"
      id="top"
    >
      {/* On a phone the copy sits over the lower half of the field, so it gets a real ground. */}
      <div className="vt-hero-ground relative flex flex-col justify-end px-5 pb-14 pt-6 sm:px-10 lg:pb-20 lg:pt-36">
        <div className="vt-copy-plate vt-copy-plate--wide">
          {/* Not `cn()`: tailwind-merge reads the custom `text-display-*`
            sizes as colours and would drop one side of the pair. The lines
            unmask as the preloader sheet lifts. */}
          <SplitText
            as="h1"
            className="vt-display max-w-[10ch] text-display-xl text-vt-bone"
            delay={0.95}
            mode="lines"
            stagger={0.09}
            text="Prove it once. Get hired."
            trigger="mount"
          />
          <p className="mt-7 max-w-[24ch] text-pretty text-lg text-vt-dim sm:text-xl">
            One ID check. Every employer after that can see you are the real thing.
          </p>
          <div className="mt-9 flex flex-wrap items-center gap-3">
            <MagneticButton href={entryHref} size="lg">
              {isSignedIn ? "Go to my account" : "I’m looking for work"}
            </MagneticButton>
            <MagneticButton href="/employer/search" size="lg" variant="outline">
              I’m hiring
            </MagneticButton>
          </div>
        </div>
      </div>

      {/* The stage is empty on purpose: the card is the canvas behind the page. */}
      <div aria-hidden="true" className="h-[52svh] lg:h-auto lg:min-h-[100svh]" />
    </section>
  );
}
