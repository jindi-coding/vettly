---
name: vettly-marketing-surface
description: Use when changing any public marketing page in the Vettly frontend — the home page, pricing, legal, or the auth chrome — or when touching the WebGL layer, scroll system, or motion primitives behind them.
---

# Vettly Marketing Surface

The public pages run a pale-paper, photography-led system called **Daylight**: Instrument
Serif over Instrument Sans, real Unsplash photographs of workers and employers, a dated
`VerifiedStamp` as the repeating device, and one fixed WebGL point field behind the
paper that gathers into a different form for each act of the scroll. It is
deliberately separate from the authenticated product, which keeps its light shadcn theme.
Full reference: `vettly-frontend/docs/marketing-surface.md`. Read it before a substantial change.

## Scope

| Route | Owned by |
|---|---|
| `/` | `src/features/marketing/components/MarketingHome.tsx` |
| `/pricing` | `src/pages/pricing.tsx` + `components/pricing/**` |
| `/legal/*` | `src/components/layouts/LegalLayout.tsx` + `components/legal/**` |
| `/auth/*` chrome | `src/features/auth/components/AuthShell.tsx` |

Everything else under `src/pages/` is product surface. Do not apply this system there.

## Non-negotiables

1. **Copy lives in `src/features/marketing/data/`.** Sections read data. A component that
   hardcodes a sentence is a bug.
2. **Never invent a metric.** The home page's stats are counts of what the product
   contains (stages, occupations, admin queues). They are not marketplace volume, and
   they must not turn into it. Pricing figures always come from
   `useGetPublicBillingPlansQuery` — render `—` while loading and show the error state on
   failure rather than a plausible-looking number.
3. **`main` and `footer` carry an explicit `z-10`.** They sit above the fixed point
   field (`z-0`), and a missing index puts the page under it.
   **Paper sections carry no background.** `Hero`, `JourneyStage`, `PricingBand` and
   the worker band of `AudienceSection` are transparent so the field
   shows through; `bg-vt-void` on any of them blanks the field for that whole act.
   Panel and navy bands stay opaque on purpose.
4. **Nothing gets `overflow: hidden`/`clip` above the journey section** — it kills the
   sticky pin. Sections clip themselves.
5. **`data-vt-transition` on anything relying on a CSS transition.** `.vt-surface *` sets
   `transition-property: none` to stop the product's global transition-all from fighting
   choreographed motion.
6. **Font-size and a `ch`-based `max-width` go on the same element.** `max-w-[18ch]` on a
   heading whose size lives on a `SplitText` child resolves against 16px and wraps the
   heading one word per line. This has been fixed repeatedly; do not reintroduce it.
7. **Reduced motion is a first-class path**, not a degradation. No canvas is constructed,
   `StagePoster` renders, Lenis is skipped, and every primitive shows its final state.
8. **Photographs go through `data/photos.ts` and `primitives/Photo.tsx`.** Every entry has a
   `depicts` line; read it against the copy beside the placement before moving a photo.
   Unsplash and Pexels only (commercial-safe). pngimg is CC BY-NC and cannot ship here.
   Credit every new file in `CREDITS.md`.
9. **The stamp carries real information.** `VerifiedStamp` shows what was checked and its
   expiry, taken from the copy next to it. Never a placeholder date.
10. **No word-only card grids.** Six padded boxes holding only words is the template the
    page exists to avoid. Use index rows on hairlines, a photo/list split, or one large
    statement.
11. **Inactive stage layers are `invisible`, not just `opacity-0`.** Scene copy and plates
    for scenes that are not on stage carry `visibility: hidden` so screen readers, find-in-
    page and any probe reading the DOM see only the live scene.

## Logo and generated assets

The logo geometry lives in `brand/build-logo.js`, mirrored in `src/lib/vettlyLogo.ts` and
`scripts/generate-marketing-assets.mjs`; change all three together.

`npm run assets:marketing` overwrites its four SVGs and deletes nothing. Never add a clean-up
step to it: `public/marketing` also holds `photos/` and `portraits/`. Its page
ground (`GROUND`) must match `--vt-paper` in `globals.css`.

## Motion

Use the primitives in `components/primitives/` rather than hand-rolling GSAP:
`SplitText`, `Reveal`, `MagneticButton`, `Marquee`, `TiltCard`, `Photo`, `VerifiedStamp`,
plus `usePrefersReducedMotion`, `useFinePointer`, `useInView`, `useIsomorphicLayoutEffect`.

Two things on the page move at rates the reader did not ask for, on purpose: the journey
photo plates drift through each step while the copy holds still, and the point field
morphs on its own clock behind everything. Keep one such pair on the page; it is what
stops the scroll reading as one speed.

**Say it once.** The home page is eight blocks. A new section that repeats the journey,
the ticker or the questions replaces one of them; it does not join them. Prices and the
credit packs belong on `/pricing`, through the shared `PlanLedger` components, and both
pages read `usePlanCatalogue` so they can never disagree.

Every scroll-triggered reveal must survive a **jump** — an anchor link, find-in-page, a
restored scroll position. A ScrollTrigger that only handles `onEnter` will leave content
frozen mid-animation when the viewport clears the element in one frame. Wire
`onEnter`, `onEnterBack`, `onLeave` and an `onRefresh` progress check, as `SplitText` and
`RevealText` do.

## Per-frame state

`lib/scrollBus.ts` is a mutable store, not React state. Progress, velocity, the continuous
act coordinate and the active act index flow through it. Subscribe and write to the DOM
or a uniform; do not lift these into `useState`. React state is for values that change a
handful of times: the active journey stage, the rail's active act.

## The point field

Acts are declared in `data/chapters.ts` (id, label, section ids); the field morphs when
the first section of an act reaches mid-viewport. Forms are in `webgl/shapes.ts`, per-act
framing (offset, scale, density) in `webgl/palette.ts`. Moving a section's copy means
moving that act's `offset` so the form sits in the empty part of the layout, and any new
section needs adding to an act's `sections` list or the rail and the field will not know
it exists. Keep density under 0.4 behind body copy, and wrap every copy block on a
transparent section in `.vt-copy-plate` (`--wide` for a whole column); the plate is what
keeps the dots off the type. Shader uniforms used in both stages need the same precision
(`uniform highp float` in the fragment); a mismatch fails to link silently and the field
simply disappears. Verify the field with headless
Playwright (`~/.pw`, software GL) rather than the Browser pane: a hidden pane never
paints, and software GL needs a 7s settle before the first form is fully drawn.

## Before you call it done

```
npx tsc --noEmit
npx eslint . --max-warnings=0
npx prettier --check "src/**/*.{ts,tsx}"
npm run build
```

Then look at it: desktop and a 390px viewport, top to bottom. Check that no section is
stuck un-revealed, that `document.documentElement.scrollWidth === window.innerWidth`, and
that the console is clean apart from backend connection errors when the API is not
running.

## Improve This Skill

After using this skill, reflect on the outcome. If a rule is missing, wrong, or failed to
prevent a mistake you just made, update this SKILL.md as part of the same task.
