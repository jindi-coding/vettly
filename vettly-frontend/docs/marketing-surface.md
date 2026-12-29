# Marketing surface — "Daylight"

The public pages (`/`, `/pricing`, `/legal/*`, `/auth/*`) run on a pale-green paper
ground with a serif voice (Instrument Serif over Instrument Sans), real photography
of the people the site is for, and one WebGL point field behind the paper. It is
deliberately separate from the authenticated product, which keeps its light shadcn
theme. This document is the map. (The token names still say `vt-deep`, `vt-bone` and
so on from the earlier dark "Obsidian Ledger" build; the values changed, the names
did not, so every component followed along.)

## Photography

Fifteen Unsplash photographs live in `public/marketing/photos/` (1800px) with five
640px face crops in `public/marketing/portraits/`. `src/features/marketing/data/photos.ts`
is the only place they are referenced from: each entry carries `alt`, a `depicts` line
(what is actually in the frame, for the subject gate) and the credit, repeated in
`CREDITS.md`. Place photographs through `components/primitives/Photo.tsx`, which wraps
`next/image` with a real `sizes` and the page's unifying tone.

The face crops are painted into the WebGL ID card, selfie and profile-card textures by
`webgl/textures/portraits.ts`. `SceneCanvas` awaits `preloadPortraits()` (capped at
1.8s) before constructing the director; a portrait that fails to load falls back to the
drawn figure and says so with `console.info`.

## The stamp

The page's repeating device is `VerifiedStamp`: what was checked and when it stops
counting, rotated a few degrees, sized by `font-size`, coloured by `currentColor`.
`StampInkFilter` renders the broken-ink SVG filter once per page. Every stamp carries
information from the copy beside it; a stamp with a made-up date is worse than none.

## Where things live

```
src/features/marketing/
  components/
    MarketingHome.tsx          home page composition
    canvas/PointFieldCanvas.tsx  the single fixed WebGL layer
    hero/Hero.tsx              copy left, the ID card in points right
    stage/JourneyStage.tsx     the pinned photo journey
    shell/                     nav, footer, preloader, chapter rail, smooth scroll
    sections/                  one file per home-page section
    primitives/                motion + interaction building blocks
    pricing/PlanLedger.tsx     the worker price and employer table, shared by
                               the home page band and /pricing
    legal/                     legal-layout sub-components
  data/                        all copy and structure: journey, chapters, photos, site
  lib/scrollBus.ts             per-frame scroll state, outside React
  lib/chapters.ts              act measurement and the act coordinate
  webgl/                       shapes, shaders, per-act framing
scripts/generate-marketing-assets.mjs   regenerates public/marketing/**
```

Run `npm run assets:marketing` to rebuild the generated SVG plates, poster, marks and
OG card. The generator is dependency-free and deterministic: two runs produce identical
bytes.

## The layer stack

Everything on a marketing page paints in this order. Getting an element's `z-index`
wrong here is the single easiest way to make the page look broken.

| z   | Element                  | Notes                                            |
| --- | ------------------------ | ------------------------------------------------ |
| 0   | `PointFieldCanvas`       | fixed, full viewport, ink points on nothing      |
| 10  | `main` / `footer`        | **must** carry an explicit `z-10`                |
| 40  | `ChapterRail`, mobile menu | rail is `lg` and up only                       |
| 50  | `MarketingNav`, toasts   |                                                  |
| 90  | cursor                   |                                                  |
| 100 | `Preloader`              |                                                  |

The paper sections (`Hero`, `JourneyStage`, `PricingBand`, the worker band of
`AudienceSection`) carry **no background**: the point field shows through them.
The panel and navy bands are opaque and hide it, which is what makes each form an
arrival rather than wallpaper. Giving a paper section `bg-vt-void` back hides the field
for that whole act.

## The scroll bus

`lib/scrollBus.ts` is a mutable store with a subscribe callback. Document progress,
signed velocity, the continuous act coordinate and the active act index flow through
it. **It is not React state on purpose** — the first three update every frame, and
routing them through `useState` would re-render the tree at frame rate.

Anything that needs a per-frame value (the nav progress line, the rail's fill and
readout, the point field) subscribes and writes to the DOM or a uniform directly. Only
`activeChapter` changes rarely enough to mirror into React state, and `ChapterRail`
is the one place that does.

`SmoothScrollProvider` feeds the bus. It measures the acts off the real section
positions (`lib/chapters.ts`, `measureChapters`) on mount, on `load`, and whenever the
body resizes, so the pricing table arriving late does not leave the acts misaligned.

## The point field

One fixed WebGL canvas (`components/canvas/PointFieldCanvas.tsx`) draws a field of
ink-coloured points that gathers into a different form for each act of the scroll.
The same feel as the 2:30 Conversations and Side 8 Group sites, on paper instead of
black: normal blending, ink and slate points with a tenth picked out in the brand
green, and fewer, larger points than a dark ground would want.

| # | Act | Sections | Form |
|---|-----|----------|------|
| 0 | Your ID | `#top` | the ID card, right of the hero copy |
| 1 | Your face | `#how-it-works` | a fingerprint, under the journey copy |
| 2 | Your papers | `#how` | three fanned sheets, under the worker steps |
| 3 | Verified | `#pricing` | the Vettly mark (a print closed around a v), top-right, cropped by the edge |

The acts live in `data/chapters.ts`; adding, removing or reordering a home-page section
means updating a `sections` list there. Forms live in `webgl/shapes.ts`: each is drawn
into an offscreen 2D canvas and sampled for opaque pixels. Per-act framing (where the form sits, how big, how loud) lives in
`webgl/palette.ts`. `density` is what keeps copy readable over a live background:
text-dense acts run at 0.3–0.45, the hero at 1. If you move a section's copy, move the
form's `offset` with it.

Copy over the field sits on a `.vt-copy-plate`: a radial wash of paper behind the
block that is solid under the words and gone a hand's width past them. Every copy
column on a transparent section carries one; without it body text over the dots is
hard to read at any density. The field also answers the reader: the pointer parts the
cloud and warms the nearest points green, a click sends a ring out from where it
landed, the whole cloud leans towards the cursor, and the green points twinkle. All of
that is off on coarse pointers and under reduced motion.

`three` loads through `next/dynamic` with `ssr: false` after first paint; the headline
is the LCP element and does not wait for it. Under `prefers-reduced-motion` the field is
still built but holds still: no breathing, no scroll energy, a redraw only when the act
coordinate moves. Without WebGL the canvas is simply empty paper.

## Scrolling

`SmoothScrollProvider` owns the page scroll: Lenis drives the wheel, the GSAP ticker
drives Lenis, and `ScrollTrigger.update` runs off both the Lenis scroll event **and** the
native one. The native listener matters — Lenis does not emit for scrolls it did not
drive (scrollbar drags, find-in-page, anchor jumps), and without it those leave every
ScrollTrigger stale, which shows up as sections frozen at their pre-reveal state.

The journey section is pinned with CSS `position: sticky`, not `ScrollTrigger.pin`. A
single non-scrubbed `ScrollTrigger` reads progress and derives the active stage. Below
`lg` the pin is dropped entirely and the nine stages render as a plain vertical list.

## Styling rules

- The dark palette is namespaced `vt-*` in `tailwind.config.ts` so the product theme is
  untouched.
- `.vt-surface *` sets `transition-property: none`, deliberately: the product's global
  150ms transition-all fights choreographed motion. **Any element relying on a CSS
  transition inside a marketing page needs the `data-vt-transition` attribute.**
- `.vt-display` / `.vt-label` carry the display and mono treatments.
- Fonts are Instrument Serif (display, `--font-display`) and Instrument Sans (body,
  `--font-vt-sans`), loaded from self-hosted Fontsource packages in `_app.tsx`. `.vt-surface`
  re-points `--font-sans` at the Instrument Sans variable so the product keeps Plus
  Jakarta Sans.
- `.vt-caption` is the one uppercase, tracked style, reserved for photo captions and
  dates. `.vt-label` stays sentence case.
- Bands are asymmetric: a band continuing the thought above it opens tight and closes
  wide. Do not put one `py-*` on every section.
- `Silence` is half a screen of navy with nothing in it. It only works because the bands
  either side of it are dense; do not add copy to it.

## Adding a section to the home page

1. Put the copy in `src/features/marketing/data/`. Sections read data; they do not
   hardcode strings.
2. Build the component in `components/sections/`, wrap the section element in
   `relative z-10`, and give it a stable `id` if the nav should reach it.
3. Use the primitives for motion rather than hand-rolling GSAP.
4. Register it in `MarketingHome.tsx`, and in `data/site.ts` if it needs a nav entry.
5. If the section should change the scene's framing, call `useChapter` and add the act to
   `SceneChapter`, `scrimByChapter` and `sealPresenceByChapter`.

## Things that will bite you

- Never put `overflow: hidden` or `overflow: clip` on an ancestor of the journey section;
  it kills the sticky pin.
- `next/font` variables live on `:root`, not on a wrapper element. Do not move them.
- The pricing section reads live plan data. Never hardcode a number that looks like a
  price; render `—` while loading and show the error state when the query fails.
- Structural stats on the home page are counts of what the product contains. They are not
  marketplace volume claims, and they should not become any.

## The home page, in order

Hero, journey (five pinned steps), proof ticker, work strip, the two audience doors,
pricing band, four questions, closing photograph, footer. Eight blocks. The checks index
and the structural-stats band were removed in September 2026 because they repeated the
journey, the ticker and the questions; if a new section says something the page already
says, cut one of them.

## /pricing

The pricing page is the home page's pricing band with the credit packs added: the same
`WorkerLedger` and `EmployerLedger` from `components/pricing/PlanLedger.tsx`, three money
questions from `data/pricing.ts`, and the shared `ClosingCta`. Prices come from
`usePlanCatalogue`, which falls back to the seeded catalogue when the API is down, so the
page never shows an error where a number belongs. The old audience switch, calculator,
comparison table and credit explainer are gone; the ledger says it in one table.
