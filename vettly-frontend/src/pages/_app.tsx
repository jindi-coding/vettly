import type { AppProps } from "next/app";
import Head from "next/head";

import "@fontsource-variable/instrument-sans/wght.css";
import "@fontsource-variable/plus-jakarta-sans/wght.css";
import "@fontsource/instrument-serif/latin-400-italic.css";
import "@fontsource/instrument-serif/latin-400.css";

import { AppProviders } from "@/app/providers/AppProviders";
import { ServiceWorkerRegistration } from "@/components/pwa/ServiceWorkerRegistration";
import "@/styles/globals.css";

// The public pages speak in a different voice from the product. A serif at
// display size is the single loudest signal that somebody art-directed the
// page, and it is scoped to `.vt-surface` so the dashboard never sees it.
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
          --font-display: "Instrument Serif";
          --font-sans: "Plus Jakarta Sans Variable";
          --font-vt-sans: "Instrument Sans Variable";
          --font-mono: "Plus Jakarta Sans Variable";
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
