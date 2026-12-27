import type { ReactNode, SVGProps } from "react";

export type MatjariIconName = "store" | "package" | "receipt" | "truck" | "chart" | "grid" | "users" | "settings" | "home" | "menu" | "close" | "arrow-left" | "arrow-up" | "arrow-down" | "check" | "shield";

type Props = SVGProps<SVGSVGElement> & { name: MatjariIconName; size?: number };

/** Small, consistent outline icons drawn for the MATJARI interface. */
export default function MatjariIcon({ name, size = 20, className = "", ...props }: Props) {
  const common = { fill: "none", stroke: "currentColor", strokeWidth: 1.8, strokeLinecap: "round" as const, strokeLinejoin: "round" as const };
  const shapes: Record<MatjariIconName, ReactNode> = {
    store: <><path d="M3 10.5 5 4h14l2 6.5" /><path d="M4 10v10h16V10" /><path d="M9 20v-6h6v6" /><path d="M3 10a3 3 0 0 0 6 0 3 3 0 0 0 6 0 3 3 0 0 0 6 0" /></>,
    package: <><path d="m12 3 9 5-9 5-9-5 9-5Z" /><path d="M3 8v9l9 5 9-5V8" /><path d="M12 13v9" /><path d="m7.5 5.5 9 5" /></>,
    receipt: <><path d="M5 3h14v18l-3-2-4 2-4-2-3 2V3Z" /><path d="M8 8h8M8 12h8M8 16h4" /></>,
    truck: <><path d="M3 6h11v11H3z" /><path d="M14 10h4l3 3v4h-7z" /><circle cx="7.5" cy="18" r="1.8" /><circle cx="17.5" cy="18" r="1.8" /></>,
    chart: <><path d="M4 20V4M4 20h17" /><path d="m7 15 4-4 3 2 6-7" /><path d="M16 6h4v4" /></>,
    grid: <><rect x="3" y="3" width="7" height="7" rx="1.5" /><rect x="14" y="3" width="7" height="7" rx="1.5" /><rect x="3" y="14" width="7" height="7" rx="1.5" /><rect x="14" y="14" width="7" height="7" rx="1.5" /></>,
    users: <><circle cx="9" cy="8" r="3" /><path d="M3 20c0-3.3 2.7-5.5 6-5.5s6 2.2 6 5.5" /><path d="M16 5.5a3 3 0 0 1 0 5.8M18 14.5c1.8.7 3 2.3 3 4.5" /></>,
    settings: <><circle cx="12" cy="12" r="3" /><path d="m19.4 15 .1.1 1.1 1.8-1.8 3.1-2.1-.4a8 8 0 0 1-1.7 1l-.9 1.9h-3.6l-.9-1.9a8 8 0 0 1-1.7-1l-2.1.4L4 16.9l1.1-1.8a8 8 0 0 1 0-2l-1.1-1.8 1.8-3.1 2.1.4a8 8 0 0 1 1.7-1l.9-1.9h3.6l.9 1.9a8 8 0 0 1 1.7 1l2.1-.4 1.8 3.1-1.1 1.8a8 8 0 0 1-.1 1.9Z" /></>,
    home: <><path d="m3 10 9-7 9 7" /><path d="M5 9v11h14V9M9 20v-6h6v6" /></>,
    menu: <><path d="M4 6h16M4 12h16M4 18h16" /></>,
    close: <><path d="m6 6 12 12M18 6 6 18" /></>,
    "arrow-left": <><path d="M19 12H5M12 5l-7 7 7 7" /></>,
    "arrow-up": <><path d="M12 19V5M5 12l7-7 7 7" /></>,
    "arrow-down": <><path d="M12 5v14M19 12l-7 7-7-7" /></>,
    check: <path d="m5 12 4 4L19 6" />,
    shield: <><path d="M12 3 20 6v5c0 5-3.5 8.5-8 10-4.5-1.5-8-5-8-10V6l8-3Z" /><path d="m8.5 12 2.2 2.2 4.8-4.8" /></>,
  };
  return <svg viewBox="0 0 24 24" width={size} height={size} aria-hidden="true" focusable="false" className={className} {...common} {...props}>{shapes[name]}</svg>;
}
