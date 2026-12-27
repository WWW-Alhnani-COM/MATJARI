type Props = { className?: string };

/** Original, flat MATJARI commerce illustration; no stock imagery or decorative gradients. */
export default function CommerceIllustration({ className = "" }: Props) {
  return (
    <svg className={className} viewBox="0 0 640 500" role="img" aria-labelledby="matjari-illustration-title" xmlns="http://www.w3.org/2000/svg">
      <title id="matjari-illustration-title">رسم توضيحي لمتجر ومنتجات MATJARI</title>
      <rect x="28" y="26" width="584" height="448" rx="30" fill="#F7F7F8" />
      <path d="M88 190h300v216H88z" fill="#FFFFFF" stroke="#E9E9EC" strokeWidth="3" />
      <path d="M72 190 112 104h252l40 86H72Z" fill="#111111" />
      <path d="M112 104h252l40 86H72l40-86Z" fill="#D11A32" />
      <path d="M112 104h42l-27 86H72l40-86ZM196 104h42l-5 86h-42l5-86ZM280 104h42l19 86h-42l-19-86Z" fill="#FFFFFF" />
      <path d="M88 190h300v216H88z" fill="none" stroke="#E9E9EC" strokeWidth="3" />
      <rect x="119" y="226" width="238" height="144" rx="10" fill="#F7F7F8" />
      <rect x="137" y="245" width="202" height="92" rx="6" fill="#FFFFFF" stroke="#E9E9EC" strokeWidth="2" />
      <path d="M137 278h202" stroke="#E9E9EC" strokeWidth="2" />
      <rect x="153" y="291" width="54" height="34" rx="5" fill="#FFF1F3" />
      <rect x="218" y="291" width="54" height="34" rx="5" fill="#E9E9EC" />
      <rect x="283" y="291" width="40" height="34" rx="5" fill="#111111" />
      <rect x="440" y="278" width="104" height="128" rx="13" fill="#FFFFFF" stroke="#E9E9EC" strokeWidth="3" />
      <path d="M464 278v-17c0-18 12-30 28-30s28 12 28 30v17" fill="none" stroke="#111111" strokeWidth="7" strokeLinecap="round" />
      <path d="M440 278h104l-13 128h-78l-13-128Z" fill="#D11A32" />
      <path d="M466 315h52" stroke="#FFFFFF" strokeWidth="4" strokeLinecap="round" />
      <path d="M466 330h35" stroke="#FFFFFF" strokeWidth="4" strokeLinecap="round" />
      <rect x="408" y="128" width="102" height="92" rx="10" fill="#FFFFFF" stroke="#E9E9EC" strokeWidth="3" />
      <path d="M408 158h102M459 128v92" stroke="#E9E9EC" strokeWidth="2" />
      <path d="M427 177h18v24h-18zM475 177h18v24h-18z" fill="#FFF1F3" />
      <rect x="474" y="54" width="88" height="52" rx="10" fill="#111111" />
      <path d="M492 72h52M492 86h34" stroke="#FFFFFF" strokeWidth="4" strokeLinecap="round" />
      <circle cx="103" cy="82" r="15" fill="#D11A32" />
      <path d="m97 82 4 4 8-9" stroke="#FFFFFF" strokeWidth="2.5" strokeLinecap="round" strokeLinejoin="round" fill="none" />
      <path d="M76 426h488" stroke="#111111" strokeOpacity=".12" strokeWidth="3" strokeLinecap="round" />
      <rect x="112" y="386" width="64" height="26" rx="5" fill="#111111" />
      <rect x="184" y="376" width="64" height="36" rx="5" fill="#D11A32" />
      <path d="M196 389h40M196 399h28" stroke="#FFFFFF" strokeWidth="2.5" strokeLinecap="round" />
    </svg>
  );
}
