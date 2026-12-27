# MATJARI — Global Design System

> Source: UI UX Pro Max design intelligence, adapted to the established MATJARI identity and current React/Tailwind stack. This is the global source of truth for every customer-facing and merchant-facing interface.

## Product and visual direction

- Product: Arabic-first commerce SaaS for merchants, with a public marketing site, onboarding, merchant workspace, store preview, and published storefront.
- Style: **Minimalism & Swiss Style** — functional grid, clear hierarchy, deliberate whitespace, restrained surfaces, and low-noise interactions.
- Brand: preserve the existing MATJARI identity. Never substitute the primary brand colors with catalog colors.
- Direction: RTL-first. Latin identifiers, URLs, SKUs, and emails remain explicitly LTR where appropriate.

## Brand tokens

| Token | Value | Use |
|---|---|---|
| Primary | `#D11A32` | Primary action, active navigation, key brand accent |
| Primary deep | `#AD1429` | Hover/pressed emphasis only |
| Primary soft | `#FFF1F3` | Active navigation and subtle emphasis surfaces |
| Ink | `#111111` | Primary text, dark brand surfaces |
| White | `#FFFFFF` | Main surfaces and contrast |
| Canvas | `#FFFFFF` | Page background |
| Surface | `#F7F7F8` | Secondary panels and grouped content |
| Line | `#E9E9EC` | Dividers and card borders |
| Muted | `#73737D` | Secondary text (verify contrast for each use) |

No new brand accent colors. Semantic success, warning, and error states may use conventional status colors only when the state itself requires them, and must include text/icon—not color alone.

## Typography

- Arabic UI: existing **IBM Plex Sans Arabic** family, with system fallback.
- Latin UI: **Inter** fallback for technical identifiers and Latin text.
- Body: 14–16px responsive, line-height 1.65–1.8 for Arabic.
- Page title: `clamp(1.5rem, 2.2vw, 2rem)` in merchant workspace; larger editorial scale only on marketing hero.
- Labels: 13–14px, semibold/bold; never rely on placeholder as a label.
- Numeric values, SKUs, and URLs use tabular numerals or explicit LTR direction as appropriate.

## Layout and spacing

- Use an 8px base rhythm: 4, 8, 12, 16, 24, 32, 40, 48, 64.
- Content max width: 80rem; keep the reading width narrower for long-form text.
- Use CSS Grid with `minmax(0, 1fr)`; avoid fixed-width content columns that cause mobile overflow.
- Desktop merchant layout: persistent RTL sidebar and flexible content canvas.
- Tablet/mobile: off-canvas sidebar with backdrop and Escape dismissal; content takes the full available width.
- Mobile controls: 44×44px minimum target; preserve safe-area padding and 8px spacing between adjacent actions.
- Tables may scroll inside their own labeled container; never make the full page scroll horizontally.

## Surfaces and components

- Cards: white surface, 1px neutral border, 16–20px radius, very subtle shadow only when elevation is meaningful.
- Forms: visible labels, 44–48px controls, consistent focus ring, inline error/help text.
- Primary button: MATJARI red with white text; secondary: white surface with neutral border; destructive: explicit danger state and confirmation where required.
- Tabs: clear selected state, keyboard focus, and correct tab/tabpanel relationships.
- Status: readable text plus icon or label; never color-only.
- Empty states: explain what is absent, why, and what the user can do next. Distinguish genuinely empty data from unavailable integration.
- Loading and save states: show progress and disable duplicate submissions.
- Icons: consistent outline SVG, 20–22px, stroke around 1.8–2px; no emoji or arbitrary Unicode glyphs for navigation/system controls.

## Motion

- Use 160ms for small feedback and 220–260ms for panels/navigation.
- Animate opacity and transform, not layout dimensions.
- No perpetual animation in merchant workspaces.
- Respect `prefers-reduced-motion`.
- Hover is supplemental; all actions must work by tap, click, and keyboard.

## Page-family guidance

### Marketing and informational pages
- Clear navigation with a single dominant primary CTA.
- Hero: concise promise, supporting sentence, primary action, and product context.
- Feature sections: consistent card anatomy, restrained iconography, clear status of available vs planned capabilities.
- Pricing and claims must reflect the actual launch policy; do not imply paid tiers or unsupported features.

### Authentication and onboarding
- Keep the task/form as the visual focus, with concise supporting context.
- Preserve field values and validation state when possible.
- Explain required vs recommended setup items.
- Contact methods and delivery regions are optional for publishing; show as recommended, not blocking.
- Do not imply unsupported fields are saved.

### Merchant dashboard
- Prioritize operational tasks and actual data.
- KPI cards must use real API data or clearly state that data is unavailable.
- Keep page headings, descriptions, actions, filters, and tables consistent.
- Navigation labels and active state remain stable across all merchant routes.

### Catalog, orders, customers, operations, marketing, team, reports, settings
- Reuse a shared page heading and content hierarchy.
- Use responsive filter/action rows and table containers.
- Use consistent empty/loading/error states.
- Do not fabricate records, totals, analytics, or operational capabilities.

### Store design, preview, and published storefront
- Distinguish local preview changes from saved/live store configuration.
- Keep merchant preview controls visually separate from the actual storefront.
- Published storefront content may use the merchant's configured store identity, but the MATJARI platform UI must retain its own brand identity.
- Use responsive product grids and stable image aspect ratios; do not invent product imagery.

## Accessibility and QA checklist

- [ ] Contrast: normal text ≥4.5:1; large text and meaningful non-text UI ≥3:1.
- [ ] All icon-only controls have accessible names and visible focus.
- [ ] Keyboard order follows the visual order; dialogs/drawers have dismissal and focus handling.
- [ ] Touch targets are at least 44×44px where practical.
- [ ] Long Arabic labels, Latin URLs, and mixed-direction strings do not break layout.
- [ ] No page-level horizontal overflow at 320px, 360px, 390px, 768px, 1024px, and 1440px.
- [ ] Tables scroll within their own container.
- [ ] Forms have visible labels and inline validation feedback.
- [ ] Loading, success, error, empty, and unavailable states are distinct.
- [ ] Reduced-motion preference is respected.
- [ ] No unsupported feature is presented as active or saved.
- [ ] Typecheck and production build pass.

## Repository constraints

- Stack: React 19, TypeScript, Vite 8, Tailwind CSS 4, shared `@matjari/design-system`.
- Reuse existing routes, components, API contracts, and design tokens.
- UI-only work must not alter backend, database, migrations, or API contracts.
- One commit per changed file.


## Product-specific visual rules — 2026 refresh

- Do not use generic SaaS hero mockups, stock template galleries, fake KPI dashboards, or interchangeable gradient cards.
- Remove glassmorphism, backdrop blur, decorative glow, and scroll-triggered entrance animations from platform interfaces.
- Use solid brand surfaces, intentional whitespace, clear content grouping, and restrained borders.
- Custom iconography uses the MATJARI outline icon family. Icons are functional, consistent in stroke, and never replace a visible text label where the action may be unclear.
- Platform marketing may use original, flat SVG illustrations in MATJARI red, black, white, and neutral gray. Published store imagery must come from the merchant's actual configured logo, cover, and product content; never fabricate catalog photography.
- Activity-aware structure is preferred over a gallery of generic templates. Do not imply that local-only preview controls save or publish.
- Micro-interactions are limited to short color, border, and focus feedback (roughly 140–180ms). No decorative movement or continuous animation.
- Conversion improvements must clarify the offer, the next step, and product readiness. Do not invent testimonials, customer counts, sales claims, or unsupported capabilities.
- Performance changes must be evidence-led. Avoid expensive filters and fixed background effects; use font-display swap, stable image dimensions, and lazy loading for genuinely below-the-fold media. Do not claim a Lighthouse score unless a real audit was run.

## Refreshed hierarchy

1. One page title that names the task.
2. One short supporting sentence explaining the outcome.
3. Primary action at the point of decision; secondary actions remain visually quiet.
4. Group related fields and actions; separate unrelated tasks with whitespace rather than decorative cards.
5. Show system status with text and icon, not color alone.
6. Keep body copy at 16px where practical, Arabic line-height around 1.7, and controls at least 44px high.

## Implementation notes

- Global CSS owns shared typography, spacing, responsive behavior, focus states, and motion preferences.
- packages/design-system/src/tokens.css is the source of truth for brand, surface, type, spacing, radius, shadow, and motion tokens.
- MatjariIcon.tsx owns reusable platform outline icons.
- CommerceIllustration.tsx is an original platform illustration; it is not a replacement for merchant-provided product photography.
