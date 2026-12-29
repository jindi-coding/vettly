import { Photo } from "@/features/marketing/components/primitives";
import type { DeviceKind } from "@/features/marketing/data/journey";
import { photos } from "@/features/marketing/data/photos";
import { cn } from "@/lib/utils";

export type DocumentDeviceProps = {
  kind: DeviceKind;
  className?: string;
};

/**
 * The paper object each step produces, drawn in the DOM so the words on it
 * are real text at a readable size. Five kinds, one white sheet each, no
 * radius: these are documents, not cards.
 */
export function DocumentDevice({ kind, className }: DocumentDeviceProps) {
  return (
    <div
      aria-hidden="true"
      className={cn("w-[19rem] bg-white p-5 text-vt-bone shadow-vt-lift sm:w-[21rem]", className)}
    >
      {DEVICES[kind]}
    </div>
  );
}

function Tick({ className }: { className?: string }) {
  return (
    <span
      className={cn(
        "inline-flex h-6 w-6 shrink-0 items-center justify-center rounded-full bg-vt-signal text-white",
        className
      )}
    >
      <svg fill="none" height="12" viewBox="0 0 12 12" width="12">
        <path
          d="M2.5 6.5 5 9l4.5-6"
          stroke="currentColor"
          strokeLinecap="round"
          strokeWidth="1.8"
        />
      </svg>
    </span>
  );
}

function Row({ label, value, pass }: { label: string; value?: string; pass?: boolean }) {
  return (
    <div className="flex items-center justify-between gap-4 border-t border-vt-line py-2.5 text-sm">
      <span className="text-vt-dim">{label}</span>
      {pass ? (
        <span className="flex items-center gap-2 font-semibold text-vt-signal-deep">
          Pass <Tick className="h-5 w-5" />
        </span>
      ) : (
        <span className="font-semibold">{value}</span>
      )}
    </div>
  );
}

function Header({ title, kicker }: { title: string; kicker: string }) {
  return (
    <div className="flex items-baseline justify-between">
      <span className="vt-display text-2xl leading-none">{title}</span>
      <span className="vt-caption text-vt-mute">{kicker}</span>
    </div>
  );
}

const DEVICES: Record<DeviceKind, React.ReactNode> = {
  "id-card": (
    <>
      <Header kicker="Identity card" title="Vettly" />
      <div className="mt-4 flex gap-4">
        <Photo
          className="aspect-[3/4] w-24 shrink-0"
          imageClassName="h-full w-full"
          photo={photos.portraitDriver}
          sizes="6rem"
        />
        <dl className="min-w-0 flex-1 space-y-2.5">
          <div>
            <dt className="vt-caption text-vt-mute">Name</dt>
            <dd className="text-base font-semibold">Amahle Mokoena</dd>
          </div>
          <div>
            <dt className="vt-caption text-vt-mute">ID number</dt>
            <dd className="text-base font-semibold tracking-wider">••• ••• 084</dd>
          </div>
          <div>
            <dt className="vt-caption text-vt-mute">Date of birth</dt>
            <dd className="text-base font-semibold">12 March 1994</dd>
          </div>
        </dl>
      </div>
      <div className="mt-4 flex items-center justify-between border-t border-vt-line pt-3 text-sm">
        <span className="text-vt-dim">Checked with the provider</span>
        <Tick />
      </div>
    </>
  ),
  selfie: (
    <>
      <Header kicker="Live selfie" title="Selfie" />
      <div className="relative mt-4">
        <Photo
          className="aspect-square w-full"
          imageClassName="h-full w-full"
          photo={photos.driverWheel}
          sizes="20rem"
        />
        <span className="absolute left-[30%] top-[14%] h-[52%] w-[34%] rounded-[50%] border-2 border-vt-signal" />
      </div>
      <div className="mt-4 flex items-center justify-between border-t border-vt-line pt-3 text-sm">
        <span className="text-vt-dim">Matches the photo on the ID</span>
        <Tick />
      </div>
    </>
  ),
  certificate: (
    <>
      <p className="vt-caption text-center text-vt-mute">Certificate of competence</p>
      <p className="vt-display mt-3 text-center text-3xl leading-none">Amahle Mokoena</p>
      <p className="mt-2 text-center text-sm text-vt-dim">Electrical installation · Grade 3</p>
      <div className="mx-auto mt-5 flex h-16 w-16 items-center justify-center rounded-full border-[3px] border-vt-signal text-vt-signal">
        <Tick className="h-8 w-8" />
      </div>
      <div className="mt-5">
        <Row label="Issued by" value="Dept. of Labour" />
        <Row label="Valid until" value="12 Mar 2027" />
      </div>
    </>
  ),
  review: (
    <>
      <Header kicker="Queue 3 of 6" title="Review" />
      <div className="mt-4">
        <Row label="Identity" pass />
        <Row label="Selfie match" pass />
        <Row label="Criminal record" pass />
        <Row label="Driving licence" pass />
        <Row label="Employment history" value="Read by hand" />
      </div>
      <p className="mt-3 border-t border-vt-line pt-3 text-sm text-vt-dim">
        Decision written down · 14:32
      </p>
    </>
  ),
  offer: (
    <>
      <Header kicker="Job offer" title="Driver" />
      <div className="mt-4">
        <Row label="Rate" value="R280 a day" />
        <Row label="Hours" value="07:00 – 16:00" />
        <Row label="Site" value="Parow, Cape Town" />
        <Row label="ID and licence" pass />
      </div>
      <div className="mt-4 flex gap-2">
        <span className="flex-1 bg-vt-signal-deep py-2.5 text-center text-sm font-semibold text-white">
          Accept
        </span>
        <span className="flex-1 border border-vt-line py-2.5 text-center text-sm font-semibold">
          Decline
        </span>
      </div>
    </>
  )
};
