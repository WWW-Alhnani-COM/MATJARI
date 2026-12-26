import type { CSSProperties } from "react";

export type StorefrontPreviewProduct = {
  productId: string;
  slug: string;
  name: string;
  description: string | null;
  price: number;
  currency: string;
  status?: string;
};

export type StorefrontPreviewContact = {
  contactMethodId: string;
  methodType: string;
  label: string;
  value: string;
  isPrimary: boolean;
};

export type StorefrontPreviewDelivery = {
  deliveryRegionId: string;
  name: string;
  fee: number;
  currency: string;
  minDays: number;
  maxDays: number;
};

type TemplateSection = { key: string; labelAr: string; labelEn: string };
type TemplateDesign = {
  templateKey: string;
  nameAr: string;
  nameEn: string;
  activityProfileKey: string;
  version: number;
  templateDefinition: {
    baseSections: string[];
    sections: TemplateSection[];
    activityProfiles: Record<string, { sections: string[] }>;
  };
};

type Props = {
  storeName: string;
  storeDescription: string;
  storeSlug: string;
  template: TemplateDesign | null;
  products: StorefrontPreviewProduct[];
  contacts: StorefrontPreviewContact[];
  deliveryRegions: StorefrontPreviewDelivery[];
  brandColor: string;
  accentColor: string;
  fontFamily: string;
  logoUrl: string;
  coverImageUrl: string;
  expiresAt: string;
};

const sectionTitles: Record<string, string> = {
  announcement: "إعلان المتجر",
  header: "رأس المتجر",
  hero: "الرئيسية",
  "fashion-hero": "واجهة الأزياء",
  "perfume-hero": "واجهة العطور",
  "electronics-hero": "واجهة الإلكترونيات",
  "home-hero": "واجهة المنزل",
  "beauty-hero": "واجهة الجمال",
  "grocery-hero": "واجهة المنتجات الغذائية",
  "gifts-hero": "واجهة الهدايا",
  "sports-hero": "واجهة الرياضة",
  banner: "العرض الرئيسي",
  categories: "التصنيفات",
  featured_categories: "التصنيفات",
  products: "منتجاتنا",
  featured_products: "منتجات مميزة",
  new_arrivals: "وصل حديثاً",
  "new-arrivals": "وصل حديثاً",
  "best-sellers": "الأكثر مبيعاً",
  "featured-products": "منتجات مميزة",
  "fresh-products": "منتجات طازجة",
  "gift-collections": "مجموعات الهدايا",
  "sports-collections": "المجموعات الرياضية",
  "room-inspiration": "إلهام المنزل",
  "skincare-routine": "روتين العناية",
  offers: "العروض",
  about: "عن المتجر",
  features: "لماذا تختارنا؟",
  testimonials: "آراء العملاء",
  contact: "تواصل معنا",
  delivery: "التوصيل",
  footer: "روابط المتجر",
};

function contactHref(contact: StorefrontPreviewContact) {
  const value = contact.value.trim();
  if (contact.methodType === "whatsapp" || contact.methodType === "phone") {
    const number = value.replace(/[^0-9]/g, "");
    return contact.methodType === "whatsapp" ? `https://wa.me/${number}` : `tel:${value}`;
  }
  if (contact.methodType === "email") return `mailto:${value}`;
  return value;
}

function formatPrice(price: number, currency: string) {
  try {
    return new Intl.NumberFormat("ar-YE", {
      style: "currency",
      currency,
      maximumFractionDigits: 2,
    }).format(price);
  } catch {
    return `${price.toLocaleString("ar-YE")} ${currency}`;
  }
}

export default function StorefrontPreview(props: Props) {
  const {
    storeName, storeDescription, storeSlug, template, products, contacts,
    deliveryRegions, brandColor, accentColor, fontFamily, logoUrl,
    coverImageUrl, expiresAt,
  } = props;

  const configuredSections =
    template?.templateDefinition.activityProfiles[template.activityProfileKey]?.sections ??
    template?.templateDefinition.baseSections ??
    ["hero", "products", "about", "contact", "delivery", "footer"];
  const sections = configuredSections.length
    ? configuredSections
    : ["hero", "products", "about", "contact", "delivery", "footer"];
  const style = {
    "--store-brand": brandColor,
    "--store-accent": accentColor,
    "--store-font": fontFamily,
    fontFamily,
  } as CSSProperties;

  const renderSection = (key: string) => {
    switch (key) {
      case "announcement":
        return <div key={key} className="rounded-lg px-4 py-2 text-center text-xs font-bold text-white" style={{ backgroundColor: "var(--store-brand)" }}>مرحباً بك في {storeName} · تسوق واكتشف منتجاتنا</div>;
      case "header":
        return null;
      case "hero":
      case "banner":
      case "fashion-hero":
      case "perfume-hero":
      case "electronics-hero":
      case "home-hero":
      case "beauty-hero":
      case "grocery-hero":
      case "gifts-hero":
      case "sports-hero":
        return (
          <section key={key} className="relative isolate overflow-hidden rounded-2xl bg-neutral-950 text-white">
            {coverImageUrl && <img src={coverImageUrl} alt="" className="absolute inset-0 -z-20 h-full w-full object-cover" />}
            <div className="absolute inset-0 -z-10 bg-gradient-to-l from-black/85 via-black/55 to-black/20" />
            <div className="max-w-2xl px-6 py-14 sm:px-10 sm:py-20">
              <span className="inline-flex rounded-full border border-white/30 px-3 py-1 text-xs">مرحباً بك في متجرنا</span>
              <h2 className="mt-5 text-3xl font-black leading-tight sm:text-5xl">{storeName}</h2>
              <p className="mt-4 max-w-xl text-sm leading-7 text-white/80 sm:text-base">
                {storeDescription || "اكتشف منتجاتنا المختارة بعناية وتسوق بسهولة وأمان."}
              </p>
              <a href="#store-products" className="mt-7 inline-flex rounded-xl px-6 py-3 text-sm font-bold text-white" style={{ backgroundColor: "var(--store-accent)" }}>
                اكتشف المنتجات
              </a>
            </div>
          </section>
        );
      case "products":
      case "featured_products":
      case "new_arrivals":
      case "offers":
      case "new-arrivals":
      case "best-sellers":
      case "featured-products":
      case "fresh-products":
      case "gift-collections":
      case "sports-collections":
      case "room-inspiration":
      case "skincare-routine":
        return (
          <section key={key} id="store-products" className="space-y-5">
            <div className="flex items-end justify-between gap-3">
              <div><p className="text-xs font-bold" style={{ color: "var(--store-accent)" }}>تسوق الآن</p><h3 className="mt-1 text-2xl font-black">{["best-sellers", "new-arrivals", "fresh-products", "gift-collections", "sports-collections", "room-inspiration", "skincare-routine"].includes(key) ? "منتجات المتجر" : sectionTitles[key]}</h3></div>
              <span className="text-xs text-neutral-500">{products.length} منتجات نشطة</span>
            </div>
            {products.length === 0 ? <p className="rounded-xl bg-neutral-50 p-6 text-center text-sm text-neutral-500">لا توجد منتجات منشورة حالياً.</p> :
              <div className="grid grid-cols-2 gap-3 sm:grid-cols-3 lg:grid-cols-4">
                {products.map(product => (
                  <article key={product.productId} className="overflow-hidden rounded-xl border border-neutral-200 bg-white">
                    <div className="grid aspect-[4/3] place-items-center bg-neutral-100 text-3xl font-black" style={{ color: "var(--store-brand)" }}>
                      {product.name.slice(0, 1)}
                    </div>
                    <div className="p-3">
                      <h4 className="line-clamp-2 text-sm font-bold">{product.name}</h4>
                      {product.description && <p className="mt-1 line-clamp-2 text-xs leading-5 text-neutral-500">{product.description}</p>}
                      <p className="mt-3 text-sm font-black" style={{ color: "var(--store-accent)" }}>{formatPrice(product.price, product.currency)}</p>
                    </div>
                  </article>
                ))}
              </div>
            }
          </section>
        );
      case "categories":
      case "brands":
        return <section key={key} className="space-y-3"><h3 className="text-xl font-black">{sectionTitles[key]}</h3><p className="rounded-xl bg-neutral-50 p-5 text-sm text-neutral-500">{key === "categories" ? "ستظهر تصنيفات المتجر هنا عند تفعيل وإضافة التصنيفات." : "ستظهر العلامات التجارية هنا عند إضافتها إلى المتجر."}</p></section>;
      case "about":
      case "features":
        return (
          <section key={key} id="store-about" className="rounded-2xl bg-neutral-50 p-6 sm:p-8">
            <p className="text-xs font-bold" style={{ color: "var(--store-accent)" }}>قصتنا</p>
            <h3 className="mt-2 text-2xl font-black">{key === "features" ? "تجربة تسوق تستحقها" : "عن متجرنا"}</h3>
            <p className="mt-3 max-w-3xl text-sm leading-8 text-neutral-600">{storeDescription || `نحرص في ${storeName} على تقديم منتجات مختارة وخدمة موثوقة وتجربة تسوق سهلة.`}</p>
          </section>
        );
      case "contact":
        return (
          <section key={key} id="store-contact" className="space-y-4">
            <div><p className="text-xs font-bold" style={{ color: "var(--store-accent)" }}>نحن هنا لمساعدتك</p><h3 className="mt-1 text-2xl font-black">تواصل معنا</h3></div>
            {contacts.length === 0 ? <p className="text-sm text-neutral-500">لم تتم إضافة وسائل تواصل بعد.</p> :
              <div className="grid gap-3 sm:grid-cols-2">
                {contacts.map(contact => <a key={contact.contactMethodId} href={contactHref(contact)} target={contact.methodType === "email" || contact.methodType === "phone" ? undefined : "_blank"} rel="noreferrer" className="flex items-center justify-between gap-3 rounded-xl border border-neutral-200 p-4 text-sm">
                  <span className="font-bold">{contact.label}</span><span className="max-w-[65%] truncate text-left text-neutral-500" dir="ltr">{contact.value}</span>
                </a>)}
              </div>
            }
          </section>
        );
      case "delivery":
        return (
          <section key={key} id="store-delivery" className="space-y-4">
            <div><p className="text-xs font-bold" style={{ color: "var(--store-accent)" }}>خدمة التوصيل</p><h3 className="mt-1 text-2xl font-black">مناطق ورسوم التوصيل</h3></div>
            <div className="grid gap-3 sm:grid-cols-2">
              {deliveryRegions.map(region => <div key={region.deliveryRegionId} className="rounded-xl border border-neutral-200 p-4">
                <p className="font-bold">{region.name}</p>
                <p className="mt-2 text-sm" style={{ color: "var(--store-accent)" }}>{formatPrice(region.fee, region.currency)}</p>
                <p className="mt-1 text-xs text-neutral-500">المدة المتوقعة: {region.minDays}–{region.maxDays} أيام</p>
              </div>)}
            </div>
          </section>
        );
      case "footer":
        return (
          <footer key={key} className="rounded-2xl px-6 py-7 text-white" style={{ backgroundColor: "var(--store-brand)" }}>
            <div className="flex flex-wrap items-center justify-between gap-4">
              <div className="flex items-center gap-3">{logoUrl ? <img src={logoUrl} alt="" className="h-10 w-10 rounded-lg bg-white object-contain p-1" /> : null}<span className="font-black">{storeName}</span></div>
              <span className="text-xs text-white/70">جميع الحقوق محفوظة © {new Date().getFullYear()}</span>
            </div>
          </footer>
        );
      default: {
        const section = template?.templateDefinition.sections.find(item => item.key === key);
        return <section key={key} className="rounded-xl border border-dashed border-neutral-200 p-5"><h3 className="font-bold">{section?.labelAr ?? sectionTitles[key] ?? key}</h3><p className="mt-2 text-xs text-neutral-500">هذا القسم مضاف في تعريف القالب، وسيظهر محتواه عند تفعيل بياناته.</p></section>;
      }
    }
  };

  return (
    <div dir="rtl" style={style} className="overflow-hidden rounded-2xl border border-neutral-200 bg-white text-neutral-900 shadow-sm" aria-label="معاينة واجهة المتجر">
      <div className="flex flex-wrap items-center justify-between gap-3 border-b border-neutral-100 px-4 py-3 text-xs">
        <span className="font-bold">معاينة المتجر الفعلية · {template?.nameAr ?? "القالب الرئيسي"}</span>
        <span className="text-neutral-500" dir="ltr">/{storeSlug}</span>
      </div>
      <div className="mx-auto flex max-w-6xl items-center justify-between gap-4 px-5 py-4">
        <div className="flex min-w-0 items-center gap-3">
          {logoUrl ? <img src={logoUrl} alt={storeName} className="h-10 w-10 rounded-lg object-contain" /> : <span className="grid h-10 w-10 place-items-center rounded-xl text-lg font-black text-white" style={{ backgroundColor: "var(--store-brand)" }}>{storeName.slice(0, 1)}</span>}
          <span className="truncate text-lg font-black">{storeName}</span>
        </div>
        <nav className="hidden items-center gap-5 text-xs font-semibold text-neutral-600 sm:flex" aria-label="روابط أقسام المتجر">
          {sections.filter(key => ["products", "featured_products", "featured-products", "new-arrivals", "about", "contact", "delivery"].includes(key)).map(key => <a key={key} href={["featured_products", "featured-products", "new-arrivals"].includes(key) ? "#store-products" : `#store-${key}`}>{sectionTitles[key]}</a>)}
        </nav>
        {contacts[0] && <a href={contactHref(contacts[0])} target={contacts[0].methodType === "email" || contacts[0].methodType === "phone" ? undefined : "_blank"} rel="noreferrer" className="rounded-lg px-4 py-2 text-xs font-bold text-white" style={{ backgroundColor: "var(--store-accent)" }}>تواصل معنا</a>}
      </div>
      <main className="mx-auto max-w-6xl space-y-10 px-4 pb-8 sm:px-6">
        {sections.map(renderSection)}
      </main>
      <div className="border-t border-neutral-100 px-4 py-3 text-center text-[11px] text-neutral-400">
        معاينة غير منشورة · تنتهي صلاحيتها {new Date(expiresAt).toLocaleString("ar-YE")}
      </div>
    </div>
  );
}
