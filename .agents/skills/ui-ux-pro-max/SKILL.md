---
name: ui-ux-pro-max
description: "Project-level UI/UX design and review guidance adapted from nextlevelbuilder/ui-ux-pro-max-skill for MATJARI."
---

# UI/UX Pro Max — MATJARI project skill

Use this skill for all MATJARI interface work: page layouts, components, visual systems, navigation, responsive behavior, typography, accessibility, forms, tables, dashboards, and interaction polish.

## Project constraints — mandatory

- Preserve the MATJARI brand identity: primary red `#D11A32`, white `#FFFFFF`, and near-black `#111111`. Neutral grays may be used for borders, muted text, and surfaces. Do not introduce unrelated accent colors or replace the brand palette.
- Preserve the existing Arabic-first RTL experience. Verify layout, alignment, icon direction, spacing, and responsive behavior with `dir="rtl"`.
- Keep the existing React + TypeScript + Vite + Tailwind CSS v4 architecture and existing component patterns. Inspect installed package versions before proposing dependencies.
- Reuse current components, semantic CSS variables, and design tokens. Do not create a parallel design system or add a UI library unless explicitly required.
- Keep existing application behavior, API contracts, authentication, merchant workflows, and storefront behavior intact. UI improvements must not imply that unsupported backend operations are saved or active.
- Do not replace real data with mock data or change backend/database contracts during UI-only work.
- Prefer small, reviewable changes. In this repository, make one Git commit per changed file; commit messages must identify the file and the modification.

## Design workflow

1. Inspect the target route, component tree, existing styles, package versions, and responsive breakpoints before editing.
2. Identify the page type and dominant user task. For merchant screens, prioritize information hierarchy, scanability, operational speed, and clear action placement.
3. Reuse the existing MATJARI visual language. Use restrained surfaces, clear contrast, consistent spacing, predictable radii, and subtle motion. Avoid decorative effects that reduce readability or compete with product content.
4. Design mobile-first. Prevent horizontal overflow; keep primary actions visible and reachable; use flexible grids and fluid sizing rather than fixed-width content.
5. Make touch targets at least 44×44 CSS pixels where practical. Provide visible focus states, keyboard operation, meaningful accessible names, and correct expanded/selected states.
6. Use semantic HTML and inline SVG or the project's existing icon solution. Do not use emoji or arbitrary text glyphs as interface icons.
7. Keep labels visible on forms. Place validation and feedback near the relevant control; distinguish loading, success, empty, and error states.
8. Respect `prefers-reduced-motion`; animation should communicate state or hierarchy, not be ornamental.
9. For RTL, prefer logical CSS properties (`margin-inline`, `padding-inline`, `inset-inline`, `text-align: start/end`) and verify that directional icons still communicate the intended action.
10. Before delivery, review desktop, tablet, and narrow mobile widths; check contrast, focus visibility, target sizes, overflow, long Arabic labels, and functional interactions.

## MATJARI header and navigation rules

- On mobile, keep the MATJARI wordmark compact and legible; the icon must not dominate the header.
- Place the merchant hamburger control at the RTL leading corner (top-right), with an accessible name and an accurate `aria-expanded` state.
- Use an icon-only logout control only when it has an accessible name, tooltip/title, disabled state, and a touch-friendly hit area.
- Ensure the mobile drawer can be dismissed by its close control, backdrop, Escape key, and navigation selection.
- Keep desktop navigation and mobile drawer behavior distinct and avoid showing duplicate menu controls.

## Validation

- Run `pnpm typecheck` and `pnpm build` for frontend changes.
- Exercise the changed routes and interactions at mobile and desktop widths when a browser preview is available.
- Review the final diff for unintended brand, route, API, or behavior changes.
- Report checks that were actually run; never claim visual/browser testing if it was not performed.

## Upstream project

This project-level skill is adapted from the open-source UI UX Pro Max project:
https://github.com/nextlevelbuilder/ui-ux-pro-max-skill

For the upstream data-backed search engine and generated platform templates, follow the upstream installation instructions:
https://github.com/nextlevelbuilder/ui-ux-pro-max-skill#architecture--contributing

The project-level file here intentionally captures the applicable workflow and MATJARI-specific constraints; it does not vendor the upstream CSV catalog or Python search engine.
