import type { SVGProps } from "react";

type BrandLogoProps = SVGProps<SVGSVGElement> & {
  /** Use the same bag icon on light and dark brand surfaces. */
  tone?: "light" | "dark";
};

/**
 * The brand mark intentionally contains the icon only.
 * The MATJARI | متجري wordmark is rendered as HTML beside this SVG
 * so browsers can shape and align Arabic and Latin typography reliably.
 */
export default function BrandLogo({ tone = "light", className = "", ...props }: BrandLogoProps) {
  const foreground = tone === "dark" ? "#FFFFFF" : "#111111";

  return (
    <svg
      xmlns="http://www.w3.org/2000/svg"
      viewBox="0 0 88 100"
      role="img"
      aria-label="MATJARI icon"
      className={`block h-12 w-auto shrink-0 ${className}`}
      {...props}
    >
      <g transform="translate(8, 6)">
        <path d="M27 32 C27 10, 57 10, 57 32" fill="none" stroke={foreground} strokeWidth="5.5" strokeLinecap="round" />
        <circle cx="27" cy="34" r="3.5" fill="#FFFFFF" />
        <circle cx="57" cy="34" r="3.5" fill="#FFFFFF" />
        <path d="M14 28 L70 28 L80 80 L68 80 L61 48 L42 66 L23 48 L16 80 L4 80 Z" fill="#D11A32" />
        <path d="M16 80 L23 48 L30 55 L24 80 Z" fill="#111111" />
        <path d="M68 80 L61 48 L54 55 L60 80 Z" fill="#111111" />
        <path d="M14 28 L70 28 L42 61 Z" fill="#D11A32" />
        <path d="M30 28 L54 28 L42 42 Z" fill="#B01529" />
        <path d="M11 45 L42 69 L73 45" fill="none" stroke="#FFFFFF" strokeWidth="3" strokeLinejoin="round" />
      </g>
    </svg>
  );
}
