import { useEffect, useState } from "react";
import MatjariIcon from "./MatjariIcon";

type PublicStorefront = {
  slug: string;
  name: string;
  description: string | null;
  currency: string;
  locale: string;
  activityName: string | null;
  templateName: string | null;
  brandColor: string;
  accentColor: string;
  fontFamily: string;
  logoUrl: string | null;
  coverImageUrl: string | null;
  products: { productId: string; slug: string; name: string; description: string | null; price: number; currency: string; compareAtPrice: number | null }[];
  contacts: { methodType: string; label: string; value: string; isPrimary: boolean }[];
  deliveryRegions: { regionKey: string; name: string; fee: number; currency: string; minDays: number; maxDays: number }[];
};

const API = (import.meta.env.VITE_API_BASE_URL ?? "").replace(/\/$/, "");

function contactHref(type: string, value: string) {
  if (type === "whatsapp") {
    const digits = value.replace(/[^0-9]/g, "");
    return digits ? `https://wa.me/${digits}` : null;
  }
  if (type === "phone") return `tel:${value.replace(/[^0-9+]/g, "")}`;
  if (type === "email") return `mailto:${value}`;
  try {
    const url = new URL(value);
    return url.protocol === "https:" || url.protocol === "http:" ? url.toString() : null;
  } catch {
    return null;
  }
}

export default function PublicStorefrontPage({ slug }: { slug: string }) {
  const [storefront, setStorefront] = useState<PublicStorefront | null>(null);
  const [loading, setLoading] = useState(true);
  const [notFound, setNotFound] = useState(false);
  const [error, setError] = useState("");

  useEffect(() => {
    let active = true;
    setLoading(true);
    setNotFound(false);
    setError("");
    setStorefront(null);
    const normalizedSlug = slug.trim().toLowerCase();
    if (!/^[a-z0-9]+(?:-[a-z0-9]+)*$/.test(normalizedSlug)) {
      setNotFound(true);
      setLoading(false);
      return () => { active = false; };
    }
    fetch(`${API}/api/v1/storefront/${encodeURIComponent(normalizedSlug)}`, { headers: { Accept: "application/json" } })
      .then(async response => {
        if (response.status === 404) throw new Error("STORE_NOT_FOUND");
        if (!response.ok) throw new Error("تعذر تحميل المتجر حالياً.");
        return response.json() as Promise<PublicStorefront>;
      })
      .then(data => {
        if (!active) return;
        setStorefront(data);
        document.title = `${data.name} | MATJARI`;
      })
      .catch(reason => {
        if (!active) return;
        if (reason instanceof Error && reason.message === "STORE_NOT_FOUND") setNotFound(true);
        else setError(reason instanceof Error ? reason.message : "تعذر تحميل المتجر.");
      })
      .finally(() => { if (active) setLoading(false); });
    return () => { active = false; };
  }, [slug]);

  if (loading) return <main dir="rtl" className="grid min-h-screen place-items-center bg-[#f5f5f6] px-5"><p role="status" className="text-sm font-bold text-[#55555f]">جارٍ تحميل المتجر…</p></main>;
  if (notFound) return <main dir="rtl" className="grid min-h-screen place-items-center bg-[#f5f5f6] px-5"><section className="w-full max-w-lg rounded-3xl border border-[#e7e7ea] bg-white p-8 text-center"><p className="text-xs font-black text-[#d11a32]">MATJARI</p><h1 className="mt-3 text-2xl font-black text-[#111111]">المتجر غير متاح</h1><p className="mt-2 text-sm leading-7 text-[#666670]">قد يكون الرابط غير صحيح أو أن المتجر لم يُنشر بعد.</p><a href="/" className="mt-5 inline-flex rounded-xl bg-[#d11a32] px-5 py-3 text-sm font-bold text-white">العودة إلى متجري</a></section></main>;
  if (error || !storefront) return <main dir="rtl" className="grid min-h-screen place-items-center bg-[#f5f5f6] px-5"><section role="alert" className="rounded-2xl border border-[#e7e7ea] bg-white p-7 text-center"><p className="font-bold text-[#111111]">{error || "تعذر تحميل المتجر."}</p><button type="button" onClick={() => window.location.reload()} className="mt-4 rounded-xl bg-[#111111] px-5 py-3 text-sm font-bold text-white">إعادة المحاولة</button></section></main>;

  const contacts = storefront.contacts.map(contact => ({ ...contact, href: contactHref(contact.methodType, contact.value) })).filter(contact => contact.href);
  return (
    <main dir="rtl" className="min-h-screen bg-[#f7f7f8] text-[#111111]" style={{ fontFamily: storefront.fontFamily }}>
      <header className="border-b border-black/5 bg-white"><div className="mx-auto flex max-w-7xl items-center justify-between gap-4 px-5 py-4 lg:px-8"><a href="/" className="text-sm font-black tracking-wider text-[#111111]">MATJARI <span className="text-[#d11a32]">|</span> متجري</a><span className="text-xs text-[#777780]">متجر إلكتروني</span></div></header>
      <section className="mx-auto max-w-7xl px-5 pt-6 lg:px-8">
        <div className="relative isolate min-h-56 overflow-hidden rounded-[2rem] bg-[#111111] sm:min-h-72" style={{ backgroundColor: storefront.brandColor }}>
          {storefront.coverImageUrl && <img src={storefront.coverImageUrl} alt="" decoding="async" fetchPriority="high" className="absolute inset-0 -z-10 h-full w-full object-cover" />}
          <div className="absolute inset-0 -z-10 bg-black/55" />
          <div className="flex min-h-56 flex-col justify-end p-6 text-white sm:min-h-72 sm:p-10">
            {storefront.logoUrl && <img src={storefront.logoUrl} alt={`شعار ${storefront.name}`} className="mb-5 size-16 rounded-2xl bg-white object-contain p-2" />}
            {storefront.activityName && <p className="text-xs font-bold text-white/75">{storefront.activityName}</p>}
            <h1 className="mt-2 text-3xl font-black sm:text-4xl">{storefront.name}</h1>
            {storefront.description && <p className="mt-3 max-w-2xl text-sm leading-7 text-white/80">{storefront.description}</p>}
          </div>
        </div>
      </section>
      <section className="mx-auto max-w-7xl px-5 py-10 lg:px-8">
        <div className="mb-6 flex flex-wrap items-end justify-between gap-3"><div><p className="text-xs font-black" style={{ color: storefront.accentColor }}>تسوق الآن</p><h2 className="mt-2 text-2xl font-black">منتجات المتجر</h2></div><span className="text-xs text-[#777780]">{storefront.products.length} منتج</span></div>
        {storefront.products.length ? <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4">{storefront.products.map(product => <article key={product.productId} className="overflow-hidden rounded-2xl border border-[#e9e9ec] bg-white"><div className="grid aspect-[4/3] place-items-center border-b border-[#e9e9ec] bg-[#f7f7f8]"><div className="grid justify-items-center gap-2 text-[#73737d]"><span className="grid size-14 place-items-center rounded-xl bg-white text-[#d11a32]"><MatjariIcon name="package" size={28} /></span><span className="text-xs font-semibold">لا توجد صورة للمنتج</span></div></div><div className="p-4"><h3 className="font-extrabold">{product.name}</h3>{product.description && <p className="mt-2 line-clamp-3 text-xs leading-6 text-[#6b6b75]">{product.description}</p>}<div className="mt-4 flex flex-wrap items-center gap-2"><strong className="text-lg" style={{ color: storefront.accentColor }}>{product.price.toLocaleString("ar-YE")} {product.currency}</strong>{product.compareAtPrice !== null && product.compareAtPrice > product.price && <span className="text-xs text-[#9999a1] line-through">{product.compareAtPrice.toLocaleString("ar-YE")} {product.currency}</span>}</div></div></article>)}</div> : <div className="rounded-2xl border border-dashed border-[#d8d8dc] bg-white p-10 text-center"><p className="font-bold">لا توجد منتجات متاحة حالياً</p><p className="mt-2 text-sm text-[#777780]">سيتم عرض المنتجات هنا عند إضافتها ونشرها.</p></div>}
      </section>
      {(contacts.length > 0 || storefront.deliveryRegions.length > 0) && <section className="border-y border-black/5 bg-white"><div className="mx-auto grid max-w-7xl gap-8 px-5 py-9 md:grid-cols-2 lg:px-8">
        {contacts.length > 0 && <div><h2 className="text-lg font-black">تواصل معنا</h2><div className="mt-4 flex flex-wrap gap-2">{contacts.map((contact, index) => <a key={`${contact.methodType}-${index}`} href={contact.href!} target={contact.methodType === "whatsapp" || contact.methodType === "phone" || contact.methodType === "email" ? undefined : "_blank"} rel="noreferrer" className="rounded-xl border border-[#e8e8eb] px-4 py-2.5 text-sm font-bold hover:border-[#d11a32]">{contact.label}</a>)}</div></div>}
        {storefront.deliveryRegions.length > 0 && <div><h2 className="text-lg font-black">مناطق التوصيل</h2><div className="mt-4 grid gap-2">{storefront.deliveryRegions.map(region => <div key={region.regionKey} className="flex flex-wrap items-center justify-between gap-2 rounded-xl bg-[#f7f7f8] px-4 py-3 text-sm"><span className="font-bold">{region.name}</span><span className="text-xs text-[#666670]">{region.fee.toLocaleString("ar-YE")} {region.currency} · {region.minDays}–{region.maxDays} أيام</span></div>)}</div></div>}
      </div></section>}
      <footer className="mx-auto max-w-7xl px-5 py-8 text-center text-xs text-[#888891] lg:px-8">{storefront.name} · مدعوم بمنصة MATJARI</footer>
    </main>
  );
}
