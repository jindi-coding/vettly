import Link from "next/link";

import {
  MagneticButton,
  Photo,
  Reveal,
  VerifiedStamp
} from "@/features/marketing/components/primitives";
import { photos, type Photo as PhotoData } from "@/features/marketing/data/photos";
import { audienceTracks, type AudienceTrack } from "@/features/marketing/data/site";
import { cn } from "@/lib/utils";

const PHOTO_FOR_TRACK: Record<AudienceTrack["id"], PhotoData> = {
  worker: photos.laundryWorker,
  employer: photos.employerTailor
};

/**
 * The two ways into the product, as two bands: one on paper, one on navy,
 * each half photograph and half steps. The photograph swaps sides between
 * them so the page does not run two identical splits in a row.
 */
export function AudienceSection() {
  return (
    <div id="how">
      {audienceTracks.map((track, index) => (
        <TrackBand index={index} key={track.id} track={track} />
      ))}
    </div>
  );
}

function TrackBand({ track, index }: TrackBandProps) {
  const dark = track.id === "employer";
  const photo = PHOTO_FOR_TRACK[track.id];

  return (
    <section
      className={cn(
        "vt-grain relative z-10",
        dark ? "vt-grain-deep vt-seam-top-deep bg-vt-deep" : "vt-seam-top"
      )}
    >
      <div
        className={cn(
          "grid lg:min-h-[100svh] lg:grid-cols-2",
          dark && "lg:[&>*:first-child]:order-2"
        )}
      >
        <figure className="relative min-h-[60vw] bg-vt-deep lg:min-h-0">
          <Photo
            className="absolute inset-0"
            imageClassName="h-full w-full"
            photo={photo}
            sizes="(min-width: 1024px) 50vw, 100vw"
          />
          <div aria-hidden="true" className="vt-scrim absolute inset-x-0 bottom-0 h-1/2" />
          <VerifiedStamp
            className={cn(
              "absolute text-[0.7rem] sm:text-[0.9rem]",
              dark
                ? "left-6 top-8 sm:left-10 sm:top-12"
                : "bottom-8 right-6 sm:bottom-12 sm:right-10"
            )}
            label={dark ? "Company registration" : "Identity · Address"}
            rotate={dark ? 5 : -6}
            tone="bone"
            until={dark ? "31 Jan 2027" : "18 Aug 2026"}
          />
          <figcaption className="vt-caption absolute bottom-5 left-6 text-vt-deep-bone/90 sm:left-10">
            {dark ? "Employer · Cape Town" : "Domestic worker · Durban"}
          </figcaption>
        </figure>

        <div
          className={cn(
            "flex flex-col justify-center px-5 py-16 sm:px-10 sm:py-24 lg:px-16",
            !dark && "vt-copy-plate vt-copy-plate--wide",
            index === 0 ? "lg:pb-28 lg:pt-20" : "lg:pb-20 lg:pt-28"
          )}
        >
          <Reveal>
            <p className={cn("vt-label", dark ? "text-vt-signal" : "text-vt-signal-deep")}>
              {track.eyebrow}
            </p>
            {/* Not `cn()`: tailwind-merge reads the custom `text-display-md`
                as a colour and drops it when a `text-vt-*` colour follows. */}
            <h2
              className={`vt-display mt-4 max-w-[15ch] text-display-md ${
                dark ? "text-vt-deep-bone" : "text-vt-bone"
              }`}
            >
              {track.headline}
            </h2>
            <p
              className={cn(
                "vt-prose mt-6 max-w-[52ch] text-lg",
                dark ? "text-vt-deep-dim" : "text-vt-dim"
              )}
            >
              {track.intro}
            </p>
          </Reveal>

          <Reveal className="mt-10" stagger={0.07}>
            {track.steps.map((step, stepIndex) => (
              <div
                className={cn(
                  "grid grid-cols-[2.5rem_1fr] gap-4 border-t py-5",
                  dark ? "border-white/15" : "border-vt-bone/20"
                )}
                key={step.title}
              >
                <span
                  className={cn(
                    "vt-display text-2xl leading-none",
                    dark ? "text-vt-deep-dim" : "text-vt-mute"
                  )}
                >
                  {String(stepIndex + 1).padStart(2, "0")}
                </span>
                <div>
                  <p
                    className={cn(
                      "text-lg font-semibold",
                      dark ? "text-vt-deep-bone" : "text-vt-bone"
                    )}
                  >
                    {step.title}
                  </p>
                  <p
                    className={cn(
                      "vt-prose mt-2 max-w-[48ch] text-base",
                      dark ? "text-vt-deep-dim" : "text-vt-dim"
                    )}
                  >
                    {step.body}
                  </p>
                </div>
              </div>
            ))}
          </Reveal>

          <Reveal className="mt-8 flex flex-wrap items-center gap-6" delay={0.1}>
            <MagneticButton href={track.cta.href} size="lg">
              {track.cta.label}
            </MagneticButton>
            <Link
              className={cn(
                "inline-flex min-h-10 items-center border-b pb-1 text-base font-semibold",
                dark
                  ? "border-vt-deep-bone/40 text-vt-deep-bone hover:border-vt-signal hover:text-vt-signal"
                  : "border-vt-bone/30 text-vt-bone hover:border-vt-signal-deep hover:text-vt-signal-deep"
              )}
              data-vt-transition
              href={track.secondary.href}
            >
              {track.secondary.label}
            </Link>
          </Reveal>
          <p className={cn("mt-5 text-sm", dark ? "text-vt-deep-dim" : "text-vt-mute")}>
            {dark
              ? "Your company gets checked before you see a single phone number."
              : "Most checks come back the same day. We email you when each one lands."}
          </p>
        </div>
      </div>
    </section>
  );
}

type TrackBandProps = {
  track: AudienceTrack;
  index: number;
};
