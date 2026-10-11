# Vettly Responsive Architecture

## Strategy

Vettly uses a mobile-first responsive system. Shared shell, form, card, grid, and table primitives should carry most breakpoint behavior so individual pages do not accumulate one-off responsive fixes.

## Breakpoints.

- Mobile: `0-767px`, single-column layouts, drawer navigation, card lists, full-width actions.
- Tablet: `md` / `768px+`, two-column forms and denser card grids where content supports it.
- Desktop: `lg` / `1024px+`, persistent sidebar navigation and multi-column dashboards.
- Large desktop: constrained content with `max-w-screen-2xl`, improved whitespace, and richer grids.

## Layout Components

- `DashboardLayout`: adaptive app shell with mobile drawer navigation and desktop sidebar.
- `ResponsiveContainer`: centered max-width content wrapper with responsive padding.
- `ResponsiveGrid`: mobile-first card grid scaling from one column to enterprise display density.
- `ResponsiveCard`: consistent card frame for repeated content and task panels.
- `ResponsiveFormLayout`: one-column mobile forms with tablet and desktop column variants.
- `DataTable`: desktop table with mobile labeled-card rendering.

## Navigation

Desktop navigation is persistent in the left sidebar. Mobile navigation opens from the hamburger button into a slide-out drawer with large tap targets, active states, scrollable links, and badge support.

## Forms

All shared inputs, selects, textareas, and buttons meet the 44px minimum tap size. Forms should use `ResponsiveFormLayout` so fields are single-column on mobile, two-column on tablet, and optionally three-column on larger screens.

## Dashboards And Cards

Dashboard widgets should start as stacked blocks, move to two columns on tablet, and use three or four columns only when the card content remains scannable. Cards should stay `rounded-md` and avoid nested card structures.

## Tables

Use `DataTable` for simple tabular data. It renders labeled cards on mobile and a traditional table from `md` upward. For complex admin pages with custom tables, prefer a mobile card/list view over horizontal scrolling.

## Search And Filters

Mobile search should prioritize the query field and keep filters stacked in a compact panel. Tablet and desktop can use persistent sidebar filters when there is enough horizontal space.

## Modals

Desktop modals may be centered. Mobile modals should become full-screen panels or bottom sheets with large actions and scrollable content.

## Performance

Prefer route-based loading through Next.js pages, lazy-load heavy dashboard widgets, use optimized image sizing where worker photos are introduced, and virtualize long lists when result sets exceed ordinary pagination.

## Accessibility

Keep keyboard-visible focus states, sufficient contrast, labeled controls, semantic tables/lists, and zoom-resilient layouts. Avoid fixed-width content that breaks at 320px.

## Testing Checklist

- iPhone SE width: no horizontal scroll, readable headings, full-width actions.
- iPhone 14 / Galaxy: drawer navigation works and filters/forms remain stacked.
- iPad Mini / iPad Pro: two-column form/card layouts remain balanced.
- Laptop `1366px`: sidebar navigation and dashboard content fit without crowding.
- Desktop `1920px`: content is constrained, readable, and uses whitespace intentionally.
- Keyboard: nav drawer, forms, pagination, and table/card actions are reachable.
- Zoom: 200% browser zoom does not hide required content or actions.
