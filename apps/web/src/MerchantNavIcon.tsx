type Props = { name: string };

const paths: Record<string, string> = {
  "layout-dashboard": "M3 3h8v8H3z M13 3h8v5h-8z M13 10h8v11h-8z M3 13h8v8H3z",
  "shopping-bag": "M5 8h14l1 13H4L5 8Z M9 9V6a3 3 0 0 1 6 0v3",
  "package-x": "m12 3 8 4.5v9L12 21l-8-4.5v-9L12 3Z M4.3 7.7 12 12l7.7-4.3 M12 12v9 M9 9l6 6m0-6-6 6",
  package: "m12 3 8 4.5v9L12 21l-8-4.5v-9L12 3Z M4.3 7.7 12 12l7.7-4.3 M12 12v9",
  "package-plus": "m12 3 8 4.5v9L12 21l-8-4.5v-9L12 3Z M4.3 7.7 12 12l7.7-4.3 M12 12v9 M16 4v6m-3-3h6",
  folders: "M3 7h7l2 2h9v11H3z M3 7V5h7l2 2",
  "badge-check": "m12 3 2.2 1.3 2.6-.1 1.2 2.3 2.3 1.2-.1 2.6L21 12l-1.3 2.2.1 2.6-2.3 1.2-1.2 2.3-2.6-.1L12 21l-2.2-1.3-2.6.1L6 17.5l-2.3-1.2.1-2.6L3 12l1.3-2.2-.1-2.6 2.3-1.2 1.2-2.3 2.6.1L12 3Z M8.5 12.2l2.2 2.2 4.8-4.8",
  warehouse: "M3 10 12 3l9 7v11H3V10Z M9 21v-7h6v7 M7 11h.01M12 11h.01M17 11h.01",
  "clipboard-list": "M9 4h6l1 2h3v15H5V6h3l1-2Z M9 11h6m-6 4h6m-6 4h3",
  users: "M16 21v-2a4 4 0 0 0-4-4H8a4 4 0 0 0-4 4v2 M10 11a4 4 0 1 0 0-8 4 4 0 0 0 0 8Z M20 21v-2a4 4 0 0 0-3-3.87 M16 3.13a4 4 0 0 1 0 7.75",
  "ticket-percent": "M3 8V5h18v3a3 3 0 0 0 0 6v5H3v-5a3 3 0 0 0 0-6Z M9 9l6 6m0-6-6 6",
  megaphone: "m3 11 18-6v14L3 13v-2Z M6 14l2 6h4l-2-5 M21 10h1v4h-1",
  store: "M3 10h18l-1.5-6h-15L3 10Z M5 10v11h14V10 M9 21v-7h6v7 M3 10a3 3 0 0 0 6 0 3 3 0 0 0 6 0 3 3 0 0 0 6 0",
  palette: "M12 3a9 9 0 1 0 0 18h1.2a2 2 0 0 0 1.5-3.3 1.7 1.7 0 0 1 1.3-2.8H18a3 3 0 0 0 3-3c0-5-4-8.9-9-8.9Z M7.5 10h.01M10 7h.01M15 7.5h.01",
  "panels-top-left": "M3 3h18v18H3z M3 9h18 M9 9v12",
  eye: "M2 12s3.5-7 10-7 10 7 10 7-3.5 7-10 7S2 12 2 12Z M12 15a3 3 0 1 0 0-6 3 3 0 0 0 0 6Z",
  globe: "M12 22a10 10 0 1 0 0-20 10 10 0 0 0 0 20Z M2 12h20 M12 2a15 15 0 0 1 0 20 M12 2a15 15 0 0 0 0 20",
  truck: "M3 6h11v12H3z M14 10h4l3 4v4h-7z M7 21a2 2 0 1 0 0-4 2 2 0 0 0 0 4Z M18 21a2 2 0 1 0 0-4 2 2 0 0 0 0 4Z",
  "messages-square": "M21 11.5a7.5 7.5 0 0 1-7.5 7.5H7l-4 2v-6.5A7.5 7.5 0 1 1 21 11.5Z M8 10h8m-8 4h5",
  "user-round-plus": "M15 21v-2a4 4 0 0 0-4-4H7a4 4 0 0 0-4 4v2 M9 11a4 4 0 1 0 0-8 4 4 0 0 0 0 8Z M19 8v6m-3-3h6",
  "shield-check": "M12 22s8-4 8-11V5l-8-3-8 3v6c0 7 8 11 8 11Z M9 12l2 2 4-4",
  "chart-no-axes-combined": "M3 3v18h18 M7 14l4-4 4 3 6-7 M17 6h4v4",
  "chart-column": "M4 20V10h4v10z M10 20V4h4v16z M16 20v-7h4v7z",
  "chart-bar": "M4 20V4 M4 20h17 M8 16h3v-5H8z M14 16h3V7h-3z",
  bell: "M18 8a6 6 0 0 0-12 0c0 7-3 7-3 9h18c0-2-3-2-3-9 M10 21h4",
  history: "M3 12a9 9 0 1 0 2.6-6.4L3 8 M3 3v5h5 M12 7v5l3 2",
  settings: "M12 8a4 4 0 1 0 0 8 4 4 0 0 0 0-8Z M19.4 15a1.7 1.7 0 0 0 .3 1.9l.1.1-1.7 2.9-.2-.1a1.7 1.7 0 0 0-1.8.1l-.2.1h-3.4l-.1-.2a1.7 1.7 0 0 0-1.5-1l-.2.1-2.9-1.7.1-.2a1.7 1.7 0 0 0-.1-1.8l-.1-.2v-3.4l.2-.1a1.7 1.7 0 0 0 1-1.5l-.1-.2 1.7-2.9.2.1a1.7 1.7 0 0 0 1.8-.1l.2-.1h3.4l.1.2a1.7 1.7 0 0 0 1.5 1l.2-.1 2.9 1.7-.1.2a1.7 1.7 0 0 0 .1 1.8l.1.2v3.4Z",
  search: "m20 20-4.5-4.5 M18 10.5a7.5 7.5 0 1 1-15 0 7.5 7.5 0 0 1 15 0Z",
  "shopping-cart": "M3 3h2l2.5 12.5h10L21 7H6 M9 20a1 1 0 1 0 0-2 1 1 0 0 0 0 2Z M17 20a1 1 0 1 0 0-2 1 1 0 0 0 0 2Z",
};

export default function MerchantNavIcon({ name }: Props) {
  return (
    <svg
      aria-hidden="true"
      viewBox="0 0 24 24"
      fill="none"
      stroke="currentColor"
      strokeWidth="1.75"
      strokeLinecap="round"
      strokeLinejoin="round"
      className="size-5 shrink-0"
    >
      <path d={paths[name] ?? "M12 5v14M5 12h14"} />
    </svg>
  );
}
