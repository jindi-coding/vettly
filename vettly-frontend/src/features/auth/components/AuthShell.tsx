import Link from "next/link";
import type { PropsWithChildren } from "react";

import { VettlyWordmark } from "@/features/marketing/components/shell/VettlyMark";

type AuthShellProps = PropsWithChildren<{
  title: string;
  description: string;
}>;

type ProofPoint = {
  heading: string;
  body: string;
};

const proofPoints: ProofPoint[] = [
  {
    heading: "You show us your ID once",
    body: "One photo of your card and a selfie. That is the whole start."
  },
  {
    heading: "A real person checks it",
    body: "Anything a computer cannot answer goes to someone here, and they decide."
  },
  {
    heading: "You rate each other",
    body: "Workers rate employers too, so good work follows you to the next job."
  }
];

/**
 * The split page behind every sign-in and sign-up screen. The forms handed in as
 * `children` are the shipped light shadcn controls, and they are left alone: the
 * page around them is warm paper, so the controls already read the way they were
 * designed to.
 */
export function AuthShell({ title, description, children }: AuthShellProps) {
  return (
    <main className="min-h-screen bg-white text-vt-bone lg:grid lg:grid-cols-[42%_minmax(0,1fr)]">
      <header className="border-b border-vt-line bg-vt-panel px-5 py-4 sm:px-8 lg:hidden">
        <div className="flex items-center justify-between gap-4">
          <Link href="/">
            <VettlyWordmark />
          </Link>
          <p className="text-sm text-vt-dim">Get hired</p>
        </div>
      </header>

      <aside className="hidden border-r border-vt-line bg-vt-panel lg:block">
        <div className="sticky top-0 flex h-screen flex-col justify-between p-12 xl:p-16">
          <Link href="/">
            <VettlyWordmark />
          </Link>

          <div className="max-w-md py-12">
            <p className="vt-label text-vt-signal-deep">For drivers, cleaners and trades</p>
            <h2 className="vt-display mt-5 max-w-[16ch] text-[2.6rem] leading-[1.04] tracking-[-0.03em] text-vt-bone">
              Prove who you are once, then get hired.
            </h2>
            <p className="mt-6 max-w-[46ch] text-base leading-relaxed text-vt-dim">
              Show us your ID and your papers. We check them. After that, employers can see you are
              the real thing, and they come to you.
            </p>
          </div>

          <div>
            <ul className="space-y-6 border-t border-vt-line pt-8">
              {proofPoints.map((point) => (
                <li key={point.heading}>
                  <p className="text-base font-semibold text-vt-bone">{point.heading}</p>
                  <p className="mt-1 max-w-[44ch] text-sm leading-relaxed text-vt-dim">
                    {point.body}
                  </p>
                </li>
              ))}
            </ul>

            <p className="mt-10 text-sm text-vt-dim">
              We look after your details under South Africa&apos;s privacy law.
            </p>
          </div>
        </div>
      </aside>

      <div className="flex flex-1 items-center justify-center px-5 py-14 sm:px-10 lg:px-14 lg:py-20">
        <section className="w-full max-w-[26rem]">
          <h1 className="vt-display text-[2rem] leading-[1.05] tracking-[-0.03em] text-vt-bone">
            {title}
          </h1>
          <p className="mt-4 text-sm leading-relaxed text-vt-dim">{description}</p>

          <div className="mt-9">{children}</div>

          <p className="mt-8 text-xs leading-6 text-vt-dim">
            By carrying on, you agree to Vettly&apos;s{" "}
            <Link
              className="font-medium text-vt-signal-deep underline-offset-4 hover:underline"
              href="/legal/terms"
            >
              Terms &amp; Conditions
            </Link>{" "}
            and{" "}
            <Link
              className="font-medium text-vt-signal-deep underline-offset-4 hover:underline"
              href="/legal/privacy"
            >
              Privacy Policy
            </Link>
            .
          </p>
        </section>
      </div>
    </main>
  );
}
