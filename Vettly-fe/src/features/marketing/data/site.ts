export type NavItem = {
  label: string;
  href: string;
  /** Mono index rendered beside the label. */
  code: string;
};

export const marketingNav: NavItem[] = [{ label: "Pricing", href: "/pricing", code: "01" }];

export const legalLinks: NavItem[] = [
  { label: "Terms", href: "/legal/terms", code: "T" },
  { label: "Privacy", href: "/legal/privacy", code: "P" },
  { label: "Verification consent", href: "/legal/verification-consent", code: "C" },
  { label: "Refund policy", href: "/legal/refund-policy", code: "R" },
  { label: "Trust & safety", href: "/legal/trust-and-safety", code: "S" },
  { label: "Community standards", href: "/legal/community-standards", code: "M" }
];

/** The line of small claims that runs under the stage. */
export const proofTicker: string[] = [
  "ID document checked with a verification provider",
  "Selfie matched to the photo on your card",
  "Trade certificates read and dated",
  "Driving licence and PrDP",
  "Vehicle licence disc, insurance and roadworthy",
  "Proof of address",
  "Company registration for every employer",
  "A person reviews anything a computer cannot settle",
  "Ratings from both sides of the job"
];

/**
 * Mirrors the occupation registry the hire workflow uses. It is copied rather
 * than imported because that registry pulls a React component in per
 * occupation, and none of them belong in the public bundle.
 */
export const occupations: string[] = [
  "E-hailing driver",
  "Courier driver",
  "Truck driver",
  "Taxi driver",
  "Electrician",
  "Plumber",
  "Mechanic",
  "Technician",
  "Domestic cleaner",
  "Garden worker",
  "Caretaker",
  "Technical worker",
  "Domestic worker",
  "Warehouse worker",
  "Care worker",
  "Hospitality worker"
];

export type AudienceStep = {
  title: string;
  body: string;
};

export type AudienceTrack = {
  id: "worker" | "employer";
  eyebrow: string;
  headline: string;
  intro: string;
  steps: AudienceStep[];
  cta: { label: string; href: string };
  secondary: { label: string; href: string };
};

/** The two ways in, told as a sequence rather than a feature list. */
export const audienceTracks: AudienceTrack[] = [
  {
    id: "worker",
    eyebrow: "Looking for work",
    headline: "Stop proving yourself from scratch every time.",
    intro:
      "Every new boss wants the same copies. Hand them over once and the answer travels with you.",
    steps: [
      {
        title: "Sign up and say what you do",
        body: "Pick the work you want and we tell you which papers that job asks for."
      },
      {
        title: "Send your documents once",
        body: "Phone photos are fine: daylight, flat surface, all four corners in the frame."
      },
      {
        title: "Wait for the checks, then get found",
        body: "Once you are verified you show up in employer searches with a green tick."
      }
    ],
    cta: { label: "Get verified", href: "/auth/register" },
    secondary: { label: "See what it costs", href: "/pricing" }
  },
  {
    id: "employer",
    eyebrow: "Hiring someone",
    headline: "Meet people whose papers were checked before you called.",
    intro:
      "A CV is a claim. Everyone in here has already handed over the real thing and had it read.",
    steps: [
      {
        title: "Search by the work, not the words",
        body: "Filter by occupation, area and the checks that matter. Every profile shows what was verified and when it runs out."
      },
      {
        title: "Pay to reach the ones you want",
        body: "Contact details cost a view credit, which keeps the scrapers out."
      },
      {
        title: "Send a job offer with the terms in it",
        body: "Rate, hours and site go out in the request. You both rate the job when it ends."
      }
    ],
    cta: { label: "Start hiring", href: "/employer/search" },
    secondary: { label: "Compare plans", href: "/pricing" }
  }
];

export type FaqItem = {
  q: string;
  a: string;
};

export const faqItems: FaqItem[] = [
  {
    q: "What do you actually check?",
    a: "Your ID through a verification provider, a live selfie against the photo on it, and whatever certificates the work you picked requires. Driving roles add the vehicle. Employers get checked too, starting with the company registration."
  },
  {
    q: "How long does it take?",
    a: "The automated part is usually done the same day. Anything a computer cannot settle goes to a reviewer, and the most common delay is a photo we cannot read."
  },
  {
    q: "What happens to my ID after you have checked it?",
    a: "It is stored to prove the check happened. Employers never see the document itself, only that it was verified and when that runs out."
  },
  {
    q: "What happens when my verification runs out?",
    a: "You drop out of search until you renew. Nothing re-verifies itself and nothing charges your card on its own."
  }
];
