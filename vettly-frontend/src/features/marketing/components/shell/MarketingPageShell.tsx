import Head from "next/head";
import type { ReactNode } from "react";

import { MarketingFooter } from "@/features/marketing/components/shell/MarketingFooter";
import { MarketingNav } from "@/features/marketing/components/shell/MarketingNav";
import { SmoothScrollProvider } from "@/features/marketing/components/shell/SmoothScrollProvider";

export type MarketingPageShellProps = {
  title: string;
  description: string;
  children: ReactNode;
};

/**
 * Chrome for secondary public pages — pricing, legal, anything that should feel
 * like the same site as the home page without paying for the WebGL layer.
 */
export function MarketingPageShell({ title, description, children }: MarketingPageShellProps) {
  return (
    <SmoothScrollProvider>
      <Head>
        <title>{`${title} — Vettly`}</title>
        <meta content={description} name="description" />
        <meta content="#e9f1ea" name="theme-color" />
        <meta content={`${title} — Vettly`} property="og:title" />
        <meta content={description} property="og:description" />
      </Head>

      <div className="vt-surface relative min-h-screen">
        <AmbientBackdrop />
        <MarketingNav />

        <main className="relative z-10" id="main">
          {children}
        </main>

        <MarketingFooter />
      </div>
    </SmoothScrollProvider>
  );
}

/** Plain warm ground for the secondary pages. */
function AmbientBackdrop() {
  return (
    <div aria-hidden="true" className="pointer-events-none fixed inset-0 z-0">
      <div className="absolute inset-0 bg-vt-void" />
      <div className="absolute inset-x-0 top-0 h-[60vh] bg-vt-halo opacity-70" />
    </div>
  );
}
