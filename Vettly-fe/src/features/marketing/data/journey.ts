import type { PhotoId } from "./photos";

export type DeviceKind = "id-card" | "selfie" | "certificate" | "review" | "offer";

export type JourneyChapter = {
  id: string;
  step: number;
  /** Three to five plain words. */
  headline: string;
  /** One ordinary sentence. */
  support: string;
  href: string;
  photo: PhotoId;
  caption: string;
  stamp?: { label: string; until: string };
  device: DeviceKind;
};

/**
 * The first thing a visitor reads after the hero: five chapters, one held
 * photograph each, and the paper object that step produces. The words are the
 * ones a driver or a cleaner would use, not product vocabulary.
 */
export const journey: JourneyChapter[] = [
  {
    id: "document",
    step: 1,
    headline: "Show us your ID.",
    support: "One photo of the card in your wallet.",
    href: "/worker/verification-submit",
    photo: "portraitDriver",
    caption: "The face on the card",
    stamp: { label: "ID checked", until: "12 Mar 2027" },
    device: "id-card"
  },
  {
    id: "face",
    step: 2,
    headline: "Take a selfie.",
    support: "So we know the ID is really yours.",
    href: "/worker/verification-submit",
    photo: "driverWheel",
    caption: "Behind the wheel, on shift",
    device: "selfie"
  },
  {
    id: "papers",
    step: 3,
    headline: "Add your papers.",
    support: "Licences, trade certificates, first aid.",
    href: "/worker/certifications",
    photo: "electricianHardhat",
    caption: "Electrical installation",
    stamp: { label: "Certificate read", until: "12 Mar 2027" },
    device: "certificate"
  },
  {
    id: "check",
    step: 4,
    headline: "A person checks it.",
    support: "Computers run first. Anything they cannot settle goes to a reviewer.",
    href: "/verification/status",
    photo: "reviewerLoft",
    caption: "A reviewer opens the file",
    device: "review"
  },
  {
    id: "found",
    step: 5,
    headline: "Employers find you.",
    support: "They search, pay to see your number, and send the job with the terms in it.",
    href: "/employer/search",
    photo: "handshakeDesk",
    caption: "Rate, hours and site agreed",
    stamp: { label: "Identity · Papers", until: "12 Mar 2027" },
    device: "offer"
  }
];
