import dynamic from "next/dynamic";
import Head from "next/head";

import { Hero } from "@/features/marketing/components/hero/Hero";
import { StampInkFilter } from "@/features/marketing/components/primitives";
import {
  AudienceSection,
  ClosingCta,
  FaqSection,
  ProofTicker,
  WorkStrip
} from "@/features/marketing/components/sections";
import { ChapterRail } from "@/features/marketing/components/shell/ChapterRail";
import { MarketingFooter } from "@/features/marketing/components/shell/MarketingFooter";
import { MarketingNav } from "@/features/marketing/components/shell/MarketingNav";
import { Preloader } from "@/features/marketing/components/shell/Preloader";
import { SmoothScrollProvider } from "@/features/marketing/components/shell/SmoothScrollProvider";
import { JourneyStage } from "@/features/marketing/components/stage/JourneyStage";
import { PricingBand } from "@/features/marketing/components/stage/PricingBand";
import { env } from "@/config/env";

// three.js is not needed to paint the headline, which is the LCP element, so
// the field arrives after first paint and the page is complete without it.
const PointFieldCanvas = dynamic(
  () =>
    import("@/features/marketing/components/canvas/PointFieldCanvas").then(
      (module) => module.PointFieldCanvas
    ),
  { ssr: false }
);

const description =
  "Show us your ID once. We check it, and employers can see you are the real thing. Verified hiring for drivers, cleaners and trades across South Africa.";

export function MarketingHome() {
  const ogImage = `${env.NEXT_PUBLIC_APP_URL.replace(/\/$/, "")}/marketing/og.svg`;

  return (
    <SmoothScrollProvider>
      <Head>
        <title>Vettly — Prove it once. Get hired.</title>
        <meta content={description} name="description" />
        <meta content="#e9f1ea" name="theme-color" />
        {/* Ambition tier, so the page can be measured against what it claims.
            The phone build stacks the journey unpinned, on purpose. */}
        <meta content="tier=B mobile=A" name="premium-web-design" />
        <meta content="Vettly — Prove it once. Get hired." property="og:title" />
        <meta content={description} property="og:description" />
        <meta content="website" property="og:type" />
        <meta content={ogImage} property="og:image" />
        <meta content="summary_large_image" name="twitter:card" />
        <meta content="Vettly — Prove it once. Get hired." name="twitter:title" />
        <meta content={description} name="twitter:description" />
        <meta content={ogImage} name="twitter:image" />
      </Head>

      <div className="vt-surface relative min-h-screen">
        <StampInkFilter />
        <Preloader />
        <PointFieldCanvas />
        <MarketingNav />
        <ChapterRail />

        {/*
          Eight blocks, and the ground alternates on purpose: paper hero, paper
          journey, navy ticker, panel photo strip, paper door, navy door, paper
          prices, panel questions, a full-bleed photograph, navy footer. The
          paper sections are transparent: the point field behind the page shows
          through them and is hidden by the panel and navy bands, which is what
          makes each of its forms an arrival. Anything the page used to say
          twice is said once; the rest lives on /pricing and in the legal pages.
        */}
        <main className="relative z-10" id="main">
          <Hero />
          <JourneyStage />
          <ProofTicker />
          <WorkStrip />
          <AudienceSection />
          <PricingBand />
          <FaqSection />
          <ClosingCta />
        </main>

        <MarketingFooter />
      </div>
    </SmoothScrollProvider>
  );
}
