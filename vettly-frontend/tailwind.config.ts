import type { Config } from "tailwindcss";

const config: Config = {
  darkMode: ["class"],
  content: ["./src/**/*.{ts,tsx}"],
  theme: {
    container: {
      center: true,
      padding: "1rem",
      screens: {
        "2xl": "1440px"
      }
    },
    extend: {
      colors: {
        border: "hsl(var(--border))",
        input: "hsl(var(--input))",
        ring: "hsl(var(--ring))",
        background: "hsl(var(--background))",
        foreground: "hsl(var(--foreground))",
        primary: {
          DEFAULT: "hsl(var(--primary))",
          foreground: "hsl(var(--primary-foreground))"
        },
        secondary: {
          DEFAULT: "hsl(var(--secondary))",
          foreground: "hsl(var(--secondary-foreground))"
        },
        destructive: {
          DEFAULT: "hsl(var(--destructive))",
          foreground: "hsl(var(--destructive-foreground))"
        },
        muted: {
          DEFAULT: "hsl(var(--muted))",
          foreground: "hsl(var(--muted-foreground))"
        },
        accent: {
          DEFAULT: "hsl(var(--accent))",
          foreground: "hsl(var(--accent-foreground))"
        },
        card: {
          DEFAULT: "hsl(var(--card))",
          foreground: "hsl(var(--card-foreground))"
        },
        // Marketing ("Obsidian Ledger") palette. Namespaced so the authenticated
        // product surface keeps its own light shadcn tokens untouched.
        vt: {
          // "Daylight" — a warm, printed-paper palette. The token names are
          // unchanged from the old dark set so every component follows along.
          //
          // The ground is a real tone, not white. A white card only reads as a
          // card if the surface behind it is darker than the card, and the
          // first draft put #FFFFFF panels on a #FBF7F1 page — a 2% step that
          // vanished on most screens and left the page looking unfinished.
          //
          // The tone is a pale green pulled from the signal colour rather than
          // the warm paper it started as: it keeps the same value steps while
          // tying the surface to the one accent the brand actually uses.
          void: "#E9F1EA",
          ink: "#FFFFFF",
          panel: "#D6E3D8",
          raise: "#C8D9CB",
          line: "#C9DACC",
          edge: "#A6BFAA",
          mute: "#4F5E70",
          dim: "#3D4C63",
          bone: "#16233B",
          signal: "#0F9D71",
          "signal-deep": "#096B4E",
          // The giant tint numerals: 1.2–1.4:1 against their own ground, on
          // purpose. Always aria-hidden, and the number is repeated as text.
          tint: "#C4D4C7",
          "tint-deep": "#1E3050",
          beam: "#3B76F6",
          ember: "#E9922B",
          rose: "#D94A4F",
          // The dark chapters. Two bands of this across a long page stop the
          // paper reading as one endless field.
          deep: "#111E35",
          "deep-soft": "#1B2B47",
          "deep-line": "#2E3E5A",
          "deep-dim": "#A3B2C9",
          "deep-bone": "#F4F1EB"
        }
      },
      fontFamily: {
        display: ["var(--font-display)", "Georgia", "serif"],
        sans: ["var(--font-sans)", "system-ui", "-apple-system", "Segoe UI", "sans-serif"],
        mono: ["var(--font-mono)", "ui-monospace", "SFMono-Regular", "monospace"]
      },
      fontSize: {
        // The serif is set tight: display line-height under 1.0 is the
        // loudest signal that a typographer touched the page.
        "display-sm": [
          "clamp(2.25rem, 4.8vw, 3.6rem)",
          { lineHeight: "1.02", letterSpacing: "-0.015em" }
        ],
        "display-md": [
          "clamp(2.8rem, 6.5vw, 5rem)",
          { lineHeight: "0.98", letterSpacing: "-0.02em" }
        ],
        "display-lg": [
          "clamp(3.2rem, 8.5vw, 6.8rem)",
          { lineHeight: "0.95", letterSpacing: "-0.02em" }
        ],
        "display-xl": [
          "clamp(3.6rem, 10.5vw, 8.5rem)",
          { lineHeight: "0.94", letterSpacing: "-0.022em" }
        ],
        // The second type event. Bigger than the hero, and never in it.
        "display-giant": [
          "clamp(14rem, 36vw, 42rem)",
          { lineHeight: "0.8", letterSpacing: "-0.04em" }
        ]
      },
      letterSpacing: {
        micro: "0.02em"
      },
      borderRadius: {
        lg: "var(--radius)",
        md: "calc(var(--radius) - 2px)",
        sm: "calc(var(--radius) - 4px)"
      },
      transitionTimingFunction: {
        swift: "cubic-bezier(0.19, 1, 0.22, 1)",
        glide: "cubic-bezier(0.22, 1, 0.36, 1)",
        snap: "cubic-bezier(0.65, 0, 0.35, 1)",
        leave: "cubic-bezier(0.6, 0, 0.9, 0.5)"
      },
      boxShadow: {
        // Cards carry a real cast shadow now. On a warm ground a 5%-alpha
        // shadow is invisible, which is half of why the panels looked flat.
        "vt-soft": "0 1px 2px rgba(22,35,59,0.06), 0 12px 28px -14px rgba(22,35,59,0.24)",
        "vt-lift": "0 2px 6px rgba(22,35,59,0.08), 0 28px 60px -24px rgba(22,35,59,0.34)",
        "vt-deep": "0 2px 8px rgba(4,10,22,0.30), 0 32px 64px -28px rgba(4,10,22,0.60)"
      },
      backgroundImage: {
        "vt-grid":
          "linear-gradient(to right, rgba(22,35,59,0.055) 1px, transparent 1px), linear-gradient(to bottom, rgba(22,35,59,0.055) 1px, transparent 1px)",
        "vt-grid-deep":
          "linear-gradient(to right, rgba(255,255,255,0.05) 1px, transparent 1px), linear-gradient(to bottom, rgba(255,255,255,0.05) 1px, transparent 1px)",
        "vt-halo":
          "radial-gradient(60% 60% at 50% 40%, rgba(15,157,113,0.14) 0%, rgba(233,241,234,0) 70%)",
        "vt-sheen":
          "linear-gradient(115deg, transparent 20%, rgba(255,255,255,0.55) 45%, transparent 62%)",
        "vt-paper": "linear-gradient(180deg, #EFF5EF 0%, #E9F1EA 42%, #E1EBE2 100%)"
      },
      backgroundSize: {
        "vt-grid": "64px 64px",
        "vt-grid-deep": "64px 64px"
      },
      keyframes: {
        "vt-marquee": {
          from: { transform: "translate3d(0,0,0)" },
          to: { transform: "translate3d(-50%,0,0)" }
        },
        "vt-marquee-reverse": {
          from: { transform: "translate3d(-50%,0,0)" },
          to: { transform: "translate3d(0,0,0)" }
        },
        "vt-sheen": {
          from: { transform: "translateX(-120%)" },
          to: { transform: "translateX(220%)" }
        },
        "vt-pulse-ring": {
          "0%": { transform: "scale(0.85)", opacity: "0.9" },
          "100%": { transform: "scale(2.1)", opacity: "0" }
        },
        "vt-float": {
          "0%, 100%": { transform: "translateY(0)" },
          "50%": { transform: "translateY(-8px)" }
        },
        "vt-scan": {
          from: { transform: "translateY(-100%)" },
          to: { transform: "translateY(1200%)" }
        },
        "vt-blink": {
          "0%, 45%": { opacity: "1" },
          "50%, 95%": { opacity: "0.15" }
        },
        "vt-stream": {
          from: { transform: "translate3d(0,0,0)" },
          to: { transform: "translate3d(0,-50%,0)" }
        },
        "vt-fill": {
          from: { transform: "scaleX(0)" },
          to: { transform: "scaleX(1)" }
        }
      },
      animation: {
        "vt-marquee": "vt-marquee 38s linear infinite",
        "vt-marquee-slow": "vt-marquee 46s linear infinite",
        "vt-marquee-reverse": "vt-marquee-reverse 48s linear infinite",
        "vt-sheen": "vt-sheen 2.6s cubic-bezier(0.16, 1, 0.3, 1) infinite",
        "vt-pulse-ring": "vt-pulse-ring 2.6s cubic-bezier(0.16, 1, 0.3, 1) infinite",
        "vt-float": "vt-float 7s ease-in-out infinite",
        "vt-scan": "vt-scan 5.5s linear infinite",
        "vt-blink": "vt-blink 2.4s steps(1, end) infinite",
        "vt-stream": "vt-stream 34s linear infinite",
        "vt-fill": "vt-fill 1300ms cubic-bezier(0.19, 1, 0.22, 1) forwards"
      }
    }
  },
  plugins: []
};

export default config;
