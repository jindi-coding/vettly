import type { AppProps } from "next/app";
import Head from "next/head";
import { Instrument_Sans, Instrument_Serif, Plus_Jakarta_Sans } from "next/font/google";

import { AppProviders } from "@/app/providers/AppProviders";
import { ServiceWorkerRegistration } from "@/components/pwa/ServiceWorkerRegistration";
import "@/styles/globals.css";

const jakarta = Plus_Jakarta_Sans({
  subsets: ["latin"],
  weight: ["400", "500", "600", "700", "800"],
  display: "swap",
  variable: "--font-sans"
});

// The public pages speak in a different voice from the product. A serif at
// display size is the single loudest signal that somebody art-directed the
// page, and it is scoped to `.vt-surface` so the dashboard never sees it.
const instrumentSerif = Instrument_Serif({
  subsets: ["latin"],
  weight: "400",
  style: ["normal", "italic"],
  display: "swap"
});

const instrumentSans = Instrument_Sans({
  subsets: ["latin"],
  weight: ["400", "500", "600"],
  display: "swap"
});

export default function App({ Component, pageProps }: AppProps) {
  return (
    <AppProviders>
      <Head>
        <title>Vettly | Verified Hiring Marketplace</title>
        <meta content="width=device-width, initial-scale=1, viewport-fit=cover" name="viewport" />
      </Head>
      {/* Font variables are declared on :root rather than a wrapper so portalled
          UI (toasts, dialogs) rendered outside the tree still resolves them. */}
      <style global jsx>{`
        :root {
          --font-display: ${instrumentSerif.style.fontFamily};
          --font-sans: ${jakarta.style.fontFamily};
          --font-vt-sans: ${instrumentSans.style.fontFamily};
          --font-mono: ${jakarta.style.fontFamily};
        }

        body {
          font-family: var(--font-sans), system-ui, sans-serif;
        }
      `}</style>
      <ServiceWorkerRegistration />
      <Component {...pageProps} />
    </AppProviders>
  );
}
