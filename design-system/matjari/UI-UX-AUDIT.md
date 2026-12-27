# MATJARI UI/UX Audit and Remediation

Date: 2026-12-27
Scope: React/Vite frontend — marketing pages, authentication/onboarding, merchant workspace, store design/preview, and published storefront.
Method: Static source review of shared styles, design tokens, and the main page-family components. This is not a browser-based usability study or a Lighthouse run.

## Executive summary

The previous visual layer contained several broad, generic SaaS patterns: decorative gradients, blurred/glass headers, scroll-triggered card entrances, repeated placeholder template cards, and inconsistent one-off surface colors. The refresh removes those patterns and strengthens the Arabic-first MATJARI visual system without changing backend contracts or database behavior.

## Findings and changes

| # | Requested area | Audit finding | Remediation |
|---|---|---|---|
| 1 | Generic templates | The store editor displayed three static template cards with the same placeholder treatment; selecting them did not persist anything. | Removed the mock template gallery. The editor now explains the activity-led base structure and keeps the local preview clearly non-persistent. |
| 2 | Gradients | Shared CSS and store mockups used decorative radial, linear, and repeating gradients. | Removed decorative gradients from the shared UI and replaced cover-image gradients with a solid contrast overlay. |
| 3 | Glassmorphism | Marketing and dashboard headers used backdrop blur and translucent surfaces. | Replaced them with opaque white surfaces and restrained borders. |
| 4 | Typography | Noto Sans and IBM Plex Sans Arabic declarations were mixed; headings and body sizes were broad global overrides. | Standardized the UI on IBM Plex Sans Arabic, Inter for Latin content, a 16px base, and a responsive heading scale. Google Fonts already uses display=swap. |
| 5 | Visual hierarchy | Some cards and headings had similar weight and repeated visual emphasis. | Added a clearer title/body/action scale, quieter cards, and a stronger primary-action treatment. |
| 6 | Design system | Existing tokens covered color and radius but had inconsistent shadow, type, spacing, and motion values. | Expanded semantic tokens for typography, 8px spacing rhythm, component radii, controls, focus, surfaces, elevation, and motion. |
| 7 | Color palette | Several near-duplicate reds and pale pink/gray values appeared across pages. | Consolidated common accents around MATJARI red, black, white, and neutral grays. Merchant-configured storefront colors remain user content. |
| 8 | Whitespace | Some screens relied on nested cards and large shadows to separate content. | Reduced card elevation, normalized dashboard padding, and documented spacing tokens for clearer grouping. |
| 9 | Custom icons | Marketing sections and a few empty states used Unicode glyphs as interface icons. | Added a reusable outline SVG icon family and replaced the main marketing/customer/notification glyphs. Existing merchant navigation icons remain SVG-based. |
| 10 | Brand imagery | Marketing used repeated dashboard mockups; the storefront had no honest product-image fallback. | Added an original flat MATJARI commerce illustration. Storefronts continue to use merchant-provided cover/logo assets and now show a clear branded fallback when a product image is unavailable. |
| 11 | Micro-interactions | Some hover effects moved cards several pixels and used broad transitions. | Limited hover movement and normalized feedback timing to short color/border/focus transitions. |
| 12 | Animation | Cards used scroll-timeline entrance animation and several decorative motion effects. | Removed scroll-triggered entrance animation and retained reduced-motion support. |
| 13 | Responsive design | Existing breakpoints were present, but page-family behavior needed a consistent control and spacing baseline. | Retained mobile drawer/table behavior and standardized mobile type, 44px action targets, and responsive content padding. |
| 14 | Accessibility | Focus styles existed, but a few controls used glyphs and the FAQ lacked explicit answer relationships. | Strengthened visible focus states, added custom icon labels/semantics, FAQ aria-controls relationships, and maintained reduced-motion handling. |
| 15 | Loading speed | Fixed backgrounds, backdrop filters, and scroll animations added avoidable rendering work. | Removed those effects and retained font-display swap. No Lighthouse or real-device performance score is claimed. |
| 16 | User journey | The editor exposed generic local-only template choices that could be mistaken for real saved configuration. | Removed those choices and made the activity-led structure and local-only state explicit. |
| 17 | Conversion | The mobile marketing header hid the primary signup action outside the menu. | Added a direct mobile signup action and preserved the clear launch-free offer. No conversion uplift is claimed without analytics. |
| 18 | Full UI/UX audit | Source review identified shared patterns that affected multiple page families. | Applied a shared design-system layer and recorded remaining runtime validation below. |

## Brand system

- Primary: #D11A32
- Deep primary: #AD1429 (hover/pressed use only)
- Primary soft: #FFF1F3
- Ink: #111111
- White: #FFFFFF
- Neutral surfaces: #F7F7F8 and #E9E9EC
- Arabic UI: IBM Plex Sans Arabic
- Latin/numeric fallback: Inter
- Base text: 16px; Arabic body leading: approximately 1.7
- Controls: minimum 44px target where practical
- Motion: 140–180ms feedback; no decorative scroll entrance animations
- Style: flat, content-led, RTL-first, activity-aware

## Files changed

- Shared design tokens and global CSS
- Marketing site and brand header interactions
- Original MATJARI commerce illustration
- Custom MATJARI SVG icon family
- Store design editor and local preview
- Published storefront image fallback
- Merchant dashboard, customer, catalog, marketing analytics, team, shipping, and notification surfaces
- Global design-system master specification

## Verification boundaries and follow-up

- The changes are frontend-only. No backend, API contract, database, or migration changes are included.
- TypeScript, production build, backend unit tests, PostgreSQL integration tests, and EF model checks must pass in CI before merge.
- A browser visual pass at 320px, 360px, 390px, 768px, 1024px, and 1440px remains required; this environment has not supplied a browser screenshot run.
- Lighthouse/Web Vitals and real-device loading measurements have not been run, so no numerical performance improvement is asserted.
- Keyboard-only and screen-reader checks remain a final manual validation step.
- Conversion-rate improvement requires baseline and post-release analytics; no percentage claim is made.
- Product imagery cannot be generated from missing backend data. The storefront uses real merchant assets when available and a clearly labelled fallback otherwise.
