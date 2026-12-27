import { useState } from "react";
import MatjariIcon from "./MatjariIcon";
import type { MerchantRouteDefinition } from "./MerchantRoutes";

type Props = { route: MerchantRouteDefinition };

type StoreSection = {
  id: string;
  title: string;
  description: string;
  visible: boolean;
};

const STARTER_SECTIONS: StoreSection[] = [
  { id: "hero", title: "واجهة الترحيب", description: "عنوان المتجر وصورة الغلاف وزر التسوق.", visible: true },
  { id: "categories", title: "التصنيفات الرئيسية", description: "اختصارات للوصول إلى أقسام المنتجات.", visible: true },
  { id: "featured", title: "منتجات مختارة", description: "مجموعة المنتجات التي تريد إبرازها.", visible: true },
  { id: "benefits", title: "مميزات المتجر", description: "معلومات الشحن والتواصل وخدمة العملاء.", visible: true },
  { id: "newsletter", title: "دعوة للتواصل", description: "منطقة ختامية للتواصل مع المتجر.", visible: false },
];

const COLOR_OPTIONS = ["#D11A32", "#111111", "#FFFFFF"];

export default function StoreDesignWorkspace({ route }: Props) {
  const [activeTab, setActiveTab] = useState<"editor" | "sections" | "branding">("editor");
  const [brandColor, setBrandColor] = useState("#D11A32");
  const [fontFamily, setFontFamily] = useState("IBM Plex Sans Arabic");
  const [storeTitle, setStoreTitle] = useState("متجري");
  const [heroTitle, setHeroTitle] = useState("اكتشف منتجاتك المفضلة");
  const [heroDescription, setHeroDescription] = useState("تسوّق بسهولة واكتشف مجموعة مختارة من المنتجات.");
  const [sections, setSections] = useState(STARTER_SECTIONS);
  const [device, setDevice] = useState<"desktop" | "mobile">("desktop");
  const [notice, setNotice] = useState("");

  const visibleSectionsCount = sections.filter(section => section.visible).length;

  const resetLocalPreview = () => {
    setBrandColor("#D11A32");
    setFontFamily("IBM Plex Sans Arabic");
    setStoreTitle("متجري");
    setHeroTitle("اكتشف منتجاتك المفضلة");
    setHeroDescription("تسوّق بسهولة واكتشف مجموعة مختارة من المنتجات.");
    setSections(STARTER_SECTIONS);
    setDevice("desktop");
    setNotice("تمت إعادة المعاينة المحلية إلى القيم الافتراضية؛ لم يتغير المتجر المنشور.");
  };

  const updateSection = (id: string, visible: boolean) => {
    setSections(current => current.map(section => section.id === id ? { ...section, visible } : section));
  };

  const moveSection = (id: string, direction: -1 | 1) => {
    setSections(current => {
      const index = current.findIndex(section => section.id === id);
      const target = index + direction;
      if (index < 0 || target < 0 || target >= current.length) return current;
      const next = [...current];
      [next[index], next[target]] = [next[target], next[index]];
      return next;
    });
  };

  return (
    <section className="space-y-6" aria-labelledby="store-design-title">
      <header className="flex flex-wrap items-start justify-between gap-4">
        <div>
          <p className="text-sm font-bold text-primary">المتجر الإلكتروني / {route.label}</p>
          <h1 id="store-design-title" className="mt-1 text-3xl font-black">{route.id === "store-templates" ? "مكتبة قوالب المتجر" : "تصميم متجرك"}</h1>
          <p className="mt-2 max-w-3xl text-sm leading-7 text-muted">{route.id === "store-templates" ? "استعرض نماذج القوالب المتاحة مبدئياً، وقارن أساليب عرضها قبل اعتماد مكتبة القوالب الفعلية." : "خصص شكل واجهة المتجر ورتّب أقسام الصفحة الرئيسية، ثم راجع النتيجة في معاينة محلية."}</p>
        </div>
        <div className="flex flex-wrap gap-2">
          <button type="button" onClick={() => { setNotice("تم الانتقال إلى المعاينة المحلية؛ لم يتم حفظ التغييرات على المتجر."); document.getElementById("store-design-preview")?.scrollIntoView({ behavior: "smooth", block: "start" }); }} className="rounded-xl border border-line bg-white px-4 py-2.5 text-sm font-bold">{route.id === "store-templates" ? "معاينة القالب المحدد" : "معاينة التغييرات"}</button>
          <button type="button" disabled className="cursor-not-allowed rounded-xl bg-primary px-5 py-2.5 text-sm font-bold text-white opacity-50" title="يتطلب ربط إعدادات التصميم بعقد API موثوق">حفظ التصميم</button>
        </div>
      </header>

      <div className="flex flex-wrap items-center justify-between gap-3 rounded-2xl border border-amber-200 bg-amber-50 px-4 py-3 text-xs leading-6 text-amber-900">
        <span>وضع التصميم الأولي: التعديلات أدناه مؤقتة في المتصفح ولا تغيّر القالب المنشور أو بيانات الإعداد.</span>
        <span className="rounded-full bg-white/80 px-3 py-1 font-bold">غير محفوظ</span>
      </div>
      {notice && <p role="status" className="rounded-xl border border-line bg-white p-3 text-sm text-muted">{notice}</p>}

      <div className="grid gap-5 xl:grid-cols-[minmax(0,1fr)_minmax(320px,430px)]">
        <div className="min-w-0 space-y-4">
          <div className="flex flex-wrap gap-2 rounded-2xl border border-line bg-white p-2" role="tablist" aria-label="أقسام تصميم المتجر">
            {([
              ["editor", "بنية المتجر"],
              ["sections", "أقسام الصفحة"],
              ["branding", "الهوية البصرية"],
            ] as const).map(([id, label]) => (
              <button key={id} id={`store-design-tab-${id}`} type="button" role="tab" aria-selected={activeTab === id} aria-controls={`store-design-panel-${id}`} tabIndex={activeTab === id ? 0 : -1} onClick={() => setActiveTab(id)} className={"rounded-xl px-4 py-2.5 text-sm font-bold " + (activeTab === id ? "bg-[#fff0f2] text-primary" : "text-muted hover:bg-surface")}>{label}</button>
            ))}
          </div>

          {activeTab === "editor" && (
            <section id="store-design-panel-editor" role="tabpanel" aria-labelledby="store-design-tab-editor" tabIndex={0} className="rounded-2xl border border-line bg-white p-5 sm:p-6">
              <div className="flex flex-wrap items-start justify-between gap-3">
                <div>
                  <h2 className="text-lg font-black">بنية واحدة تتكيّف مع نشاطك</h2>
                  <p className="mt-1 max-w-2xl text-sm leading-7 text-muted">أزلنا بطاقات القوالب الشكلية المتشابهة. تعتمد MATJARI بنية متجر واضحة، وتُهيّأ أقسامها بحسب النشاط التجاري الفعلي بدلاً من الاختيار بين نماذج عامة.</p>
                </div>
                <span className="rounded-lg border border-line bg-surface px-3 py-2 text-xs font-bold text-ink">نظام MATJARI الأساسي</span>
              </div>
              <div className="mt-5 grid gap-3 sm:grid-cols-2">
                <article className="rounded-xl border border-line p-4">
                  <span className="grid size-10 place-items-center rounded-lg bg-[#fff1f3] text-[#d11a32]"><MatjariIcon name="store" size={21} /></span>
                  <h3 className="mt-3 text-sm font-black">واجهة المتجر</h3>
                  <p className="mt-1 text-xs leading-6 text-muted">اسم المتجر وهويته ومحتواه في مساحة مرتبة ومتوافقة مع الهاتف.</p>
                </article>
                <article className="rounded-xl border border-line p-4">
                  <span className="grid size-10 place-items-center rounded-lg bg-[#f7f7f8] text-[#111111]"><MatjariIcon name="grid" size={21} /></span>
                  <h3 className="mt-3 text-sm font-black">أقسام مرتبطة بالنشاط</h3>
                  <p className="mt-1 text-xs leading-6 text-muted">ترتيب مرن للأقسام الأساسية دون عرض قوالب وهمية أو خيارات غير متصلة بالحفظ الفعلي.</p>
                </article>
              </div>
              <p className="mt-4 rounded-lg bg-[#f7f7f8] p-3 text-xs leading-6 text-muted">هذه الشاشة للمعاينة المحلية فقط. لا يتم تغيير القالب المنشور أو حفظ إعدادات جديدة في الخادم.</p>
            </section>
          )}

          {activeTab === "sections" && (
            <section id="store-design-panel-sections" role="tabpanel" aria-labelledby="store-design-tab-sections" tabIndex={0} className="rounded-2xl border border-line bg-white p-5 sm:p-6">
              <div><h2 className="text-lg font-black">ترتيب أقسام الصفحة الرئيسية</h2><p className="mt-1 text-sm text-muted">تحكم في ظهور الأقسام وترتيبها محلياً. لا يتم نشر التغييرات.</p><p className="mt-2 text-xs font-bold text-primary" aria-live="polite">{visibleSectionsCount} من {sections.length} أقسام ظاهرة في المعاينة</p></div>
              <div className="mt-5 space-y-3">
                {sections.map((section, index) => (
                  <article key={section.id} className="flex flex-wrap items-center gap-3 rounded-xl border border-line p-4">
                    <div className="grid size-9 shrink-0 place-items-center rounded-lg bg-surface text-sm font-black text-muted">{index + 1}</div>
                    <div className="min-w-0 flex-1"><h3 className="text-sm font-black">{section.title}</h3><p className="mt-1 text-xs text-muted">{section.description}</p></div>
                    <label className="flex items-center gap-2 text-xs font-bold"><input type="checkbox" checked={section.visible} onChange={event => updateSection(section.id, event.target.checked)} /> ظاهر</label>
                    <div className="flex gap-1"><button type="button" disabled={index === 0} onClick={() => moveSection(section.id, -1)} className="size-8 rounded-lg border border-line disabled:opacity-30" aria-label={"تحريك " + section.title + " للأعلى"}>↑</button><button type="button" disabled={index === sections.length - 1} onClick={() => moveSection(section.id, 1)} className="size-8 rounded-lg border border-line disabled:opacity-30" aria-label={"تحريك " + section.title + " للأسفل"}>↓</button></div>
                  </article>
                ))}
              </div>
            </section>
          )}

          {activeTab === "branding" && (
            <section id="store-design-panel-branding" role="tabpanel" aria-labelledby="store-design-tab-branding" tabIndex={0} className="space-y-5 rounded-2xl border border-line bg-white p-5 sm:p-6">
              <div><h2 className="text-lg font-black">هوية واجهة المتجر</h2><p className="mt-1 text-sm text-muted">هذه الإعدادات تحاكي أدوات الهوية دون الكتابة إلى إعدادات المتجر الحالية.</p></div>
              <label className="block text-sm font-bold">اسم المتجر الظاهر<input value={storeTitle} onChange={event => setStoreTitle(event.target.value)} maxLength={80} className="mt-2 w-full rounded-xl border border-line px-4 py-3 text-sm font-normal" /></label>
              <div><p className="text-sm font-bold">اللون الرئيسي</p><div className="mt-3 flex flex-wrap gap-3">{COLOR_OPTIONS.map(color => <button key={color} type="button" onClick={() => setBrandColor(color)} aria-label={"اختيار اللون " + color} aria-pressed={brandColor === color} className={"size-10 rounded-full border-2 " + (brandColor === color ? "border-black ring-2 ring-offset-2 ring-primary" : "border-white")} style={{ backgroundColor: color }} />)}</div></div>
              <label className="block text-sm font-bold">الخط العربي<select value={fontFamily} onChange={event => setFontFamily(event.target.value)} className="mt-2 w-full rounded-xl border border-line bg-white px-4 py-3 text-sm font-normal"><option value="Cairo">Cairo</option><option value="Tajawal">Tajawal</option><option value="IBM Plex Sans Arabic">IBM Plex Sans Arabic</option></select></label>
              <label className="block text-sm font-bold">عنوان واجهة الترحيب<input value={heroTitle} onChange={event => setHeroTitle(event.target.value)} maxLength={100} className="mt-2 w-full rounded-xl border border-line px-4 py-3 text-sm font-normal" /></label>
              <label className="block text-sm font-bold">وصف الواجهة<textarea value={heroDescription} onChange={event => setHeroDescription(event.target.value)} rows={3} maxLength={240} className="mt-2 w-full rounded-xl border border-line px-4 py-3 text-sm font-normal" /></label>
            </section>
          )}

          <div className="rounded-2xl border border-line bg-white p-4 text-xs leading-6 text-muted">
            <strong className="text-ink">حدود المرحلة:</strong> لا توجد هنا عمليات رفع ملفات أو حفظ أو تفعيل قالب. إعدادات الهوية والقالب المحفوظة في Onboarding تظل المرجع الفعلي حتى بناء عقد تصميم موحد وربطه واختباره.
          </div>
        </div>

        <aside id="store-design-preview" className="space-y-3 scroll-mt-24">
          <div className="flex flex-wrap items-center justify-between gap-3"><div><h2 className="font-black">معاينة مباشرة محلية</h2><p className="mt-1 text-xs text-muted">التغييرات الحالية غير محفوظة على المتجر.</p></div><div className="flex flex-wrap items-center gap-2"><button type="button" onClick={resetLocalPreview} className="rounded-xl border border-line bg-white px-3 py-2 text-xs font-bold text-muted hover:border-primary hover:text-primary">إعادة ضبط المعاينة</button><div className="flex rounded-xl border border-line bg-white p-1"><button type="button" onClick={() => setDevice("desktop")} aria-pressed={device === "desktop"} className={"rounded-lg px-3 py-1.5 text-xs font-bold " + (device === "desktop" ? "bg-surface text-ink" : "text-muted")}>سطح المكتب</button><button type="button" onClick={() => setDevice("mobile")} aria-pressed={device === "mobile"} className={"rounded-lg px-3 py-1.5 text-xs font-bold " + (device === "mobile" ? "bg-surface text-ink" : "text-muted")}>الهاتف</button></div></div></div>
          <div className="overflow-hidden rounded-2xl border border-line bg-[#e9e9eb] p-3">
            <div dir="rtl" className={"mx-auto overflow-hidden rounded-xl bg-white shadow-sm transition-all " + (device === "mobile" ? "max-w-[290px]" : "w-full")} style={{ fontFamily }}>
              <div className="flex items-center justify-between border-b border-black/5 px-4 py-3"><strong className="text-sm">{storeTitle || "اسم المتجر"}</strong><span className="text-xs text-muted">الرئيسية　 المنتجات　 تواصل</span></div>
              {sections.find(section => section.id === "hero")?.visible && <div className="px-5 py-9 text-center" style={{ backgroundColor: "#fff1f3" }}><p className="text-[10px] font-bold" style={{ color: brandColor === "#FFFFFF" ? "#111111" : brandColor }}>مرحباً بك في {storeTitle || "متجرنا"}</p><h3 className="mt-2 text-xl font-black leading-8">{heroTitle}</h3><p className="mx-auto mt-2 max-w-xs text-xs leading-6 text-muted">{heroDescription}</p><span className="mt-4 inline-flex rounded-lg border border-black/10 px-4 py-2 text-xs font-bold" style={{ backgroundColor: brandColor, color: brandColor === "#FFFFFF" ? "#111111" : "#FFFFFF" }}>تسوق الآن</span></div>}
              <div className="space-y-4 p-4">{sections.filter(section => section.visible && section.id !== "hero").map(section => <div key={section.id}><div className="flex items-center justify-between"><h4 className="text-xs font-black">{section.title}</h4><span className="text-[10px]" style={{ color: brandColor }}>عرض الكل</span></div><div className="mt-2 grid grid-cols-3 gap-2">{[0,1,2].slice(0, device === "mobile" ? 2 : 3).map(item => <div key={item} className="rounded-lg border border-black/5 p-2"><div className="h-12 rounded-md" style={{ backgroundColor: brandColor + "12" }} /><div className="mt-2 h-2 w-4/5 rounded bg-black/10" /><div className="mt-1 h-2 w-2/5 rounded bg-black/10" /></div>)}</div></div>)}</div>
              <div className="border-t border-black/5 px-4 py-3 text-center text-[10px] text-muted">© {storeTitle || "اسم المتجر"} · معاينة تصميم فقط</div>
            </div>
          </div>
          <p className="text-[11px] leading-5 text-muted">المعاينة تمثيلية ولا تستدعي بيانات المتجر أو المنتجات ولا تعكس الصفحة المنشورة.</p>
        </aside>
      </div>
    </section>
  );
}
