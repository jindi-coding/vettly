import {
  MagneticButton,
  Photo,
  Reveal,
  VerifiedStamp
} from "@/features/marketing/components/primitives";
import { useAuth } from "@/features/auth/hooks/useAuth";
import { getRedirectForRoles } from "@/features/auth/utils/roleRedirects";
import { photos } from "@/features/marketing/data/photos";

/**
 * Last block before the footer, on the home page and the pricing page. A
 * full-bleed photograph under a scrim and the two doors again, because by this
 * point a reader has decided which one they are and should not have to scroll
 * back up to find it.
 */
export function ClosingCta() {
  const { hasHydrated, isAuthenticated, user } = useAuth();
  const isSignedIn = hasHydrated && isAuthenticated;
  const entryHref = isSignedIn ? getRedirectForRoles(user?.roles) : "/auth/register";

  return (
    <section className="relative z-10 flex min-h-[88svh] items-end bg-vt-deep [overflow-x:clip]">
      <Photo
        className="absolute inset-0"
        imageClassName="h-full w-full"
        photo={photos.electricianHardhat}
        sizes="100vw"
      />
      <div aria-hidden="true" className="vt-scrim absolute inset-0" />
      <div aria-hidden="true" className="vt-scrim-side absolute inset-0 opacity-70" />

      <VerifiedStamp
        className="absolute right-6 top-10 text-[0.8rem] sm:right-12 sm:top-16 sm:text-[1.1rem]"
        label="Electrical · Grade 3"
        rotate={7}
        tone="bone"
        until="12 Mar 2027"
      />

      <div className="relative mx-auto w-full max-w-[92rem] px-5 pb-16 pt-40 sm:px-10 sm:pb-24">
        <Reveal>
          <p className="vt-label text-vt-signal">Ready when you are</p>
          <h2 className="vt-display mt-4 max-w-[12ch] text-display-lg text-vt-deep-bone">
            Prove it once. Carry it everywhere.
          </h2>
        </Reveal>

        <Reveal className="mt-10 flex flex-wrap items-center gap-4" delay={0.08}>
          <MagneticButton href={entryHref} size="lg">
            {isSignedIn ? "Go to my account" : "I’m looking for work"}
          </MagneticButton>
          <MagneticButton href="/employer/search" size="lg" variant="outline">
            I’m hiring
          </MagneticButton>
        </Reveal>
      </div>
    </section>
  );
}
