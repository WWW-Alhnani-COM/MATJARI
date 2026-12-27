import { useMemo, useState } from "react";
import type { MerchantRouteDefinition } from "./MerchantRoutes";

type Props = { route: MerchantRouteDefinition };

const EVENT_COVERAGE = [
  { key: "store.created", label: "إنشاء المتجر", source: "إنشاء المتجر وملكية التاجر", coverage: "موثق" },
  { key: "store.activity_selected", label: "تحديث النشاط التجاري", source: "حفظ النشاط المختار", coverage: "موثق" },
  { key: "store.identity_updated", label: "تحديث بيانات المتجر", source: "حفظ الاسم والوصف", coverage: "موثق" },
];

function ActivityLogWorkspace() {
  const [query, setQuery] = useState("");
  const [eventType, setEventType] = useState("all");
  const visibleCoverage = useMemo(() => EVENT_COVERAGE.filter(item =>
    (eventType === "all" || item.key === eventType) &&
    (item.label.includes(query.trim()) || item.key.includes(query.trim()))
  ), [eventType, query]);

  return (
    <section className="space-y-6" aria-labelledby="merchant-activity-title">
      <header className="flex flex-wrap items-start justify-between gap-4">
        <div>
          <p className="text-sm font-bold text-primary">الإعدادات / سجل العمليات</p>
          <h1 id="merchant-activity-title" className="mt-1 text-3xl font-black">سجل العمليات</h1>
          <p className="mt-2 max-w-3xl text-sm leading-7 text-muted">مراجعة التغييرات التي تسجلها المنصة على مساحة المتجر، مع توضيح مصدر كل حدث.</p>
        </div>
        <span className="rounded-full border border-amber-200 bg-amber-50 px-3 py-1.5 text-xs font-bold text-amber-800">قراءة السجل غير متاحة عبر API حالياً</span>
      </header>

      <div className="grid gap-4 sm:grid-cols-3">
        {[["سجلات العمليات", "—"], ["عمليات الفترة", "—"], ["المستخدمون", "—"]].map(([label, value]) => (
          <article key={label} className="rounded-2xl border border-line bg-white p-5">
            <p className="text-sm font-bold text-muted">{label}</p>
            <p className="mt-3 text-2xl font-black text-muted" aria-label="غير متاح">{value}</p>
            <p className="mt-1 text-xs text-muted">لا توجد قراءة فعلية متاحة حالياً.</p>
          </article>
        ))}
      </div>

      <section className="rounded-2xl border border-line bg-white p-5">
        <h2 className="font-black">نطاق التغطية الموثق في الخادم</h2>
        <p className="mt-2 text-sm leading-7 text-muted">قاعدة البيانات تحتوي على سجل تدقيق append-only مع عزل حسب المتجر. توثيق API يذكر كتابة أحداث محددة فقط، ولا يذكر نقطة API لاستعراض السجلات أو تصفيتها.</p>
        <div className="mt-4 overflow-x-auto">
          <table className="w-full min-w-[560px] text-right text-sm">
            <thead className="bg-[#f7f7f8] text-xs text-muted"><tr><th className="px-4 py-3">نوع الحدث</th><th className="px-4 py-3">المصدر</th><th className="px-4 py-3">الحالة</th></tr></thead>
            <tbody>{EVENT_COVERAGE.map(item => <tr key={item.key} className="border-t border-line"><td className="px-4 py-3"><span className="font-bold">{item.label}</span><span className="block text-xs text-muted" dir="ltr">{item.key}</span></td><td className="px-4 py-3">{item.source}</td><td className="px-4 py-3"><span className="rounded-full bg-slate-100 px-2 py-1 text-xs font-bold text-slate-700">{item.coverage}</span></td></tr>)}</tbody>
          </table>
        </div>
      </section>

      <section className="overflow-hidden rounded-2xl border border-line bg-white">
        <div className="border-b border-line p-5">
          <h2 className="font-black">سجلات المتجر</h2>
          <p className="mt-1 text-sm text-muted">عناصر البحث والتصفية جاهزة للتوصيل عند توفير واجهة القراءة.</p>
          <div className="mt-4 grid gap-3 md:grid-cols-3">
            <input value={query} onChange={event => setQuery(event.target.value)} placeholder="بحث في أنواع الأحداث الموثقة" className="rounded-xl border border-line px-3 py-2 text-sm" aria-label="بحث في أنواع الأحداث" />
            <select value={eventType} onChange={event => setEventType(event.target.value)} className="rounded-xl border border-line px-3 py-2 text-sm" aria-label="نوع الحدث">
              <option value="all">كل أنواع الأحداث</option>{EVENT_COVERAGE.map(item => <option key={item.key} value={item.key}>{item.label}</option>)}
            </select>
            <select disabled value="unavailable" className="cursor-not-allowed rounded-xl border border-line bg-slate-50 px-3 py-2 text-sm text-muted" aria-label="الفترة الزمنية — غير متاحة قبل ربط API">
              <option value="unavailable">الفترة الزمنية — تتاح بعد ربط API</option>
            </select>
          </div>
        </div>
        <div className="p-6">
          {visibleCoverage.length === 0 ? <p className="py-8 text-center text-sm text-muted">لا توجد أنواع أحداث مطابقة.</p> : (
            <div className="space-y-2">{visibleCoverage.map(item => <div key={item.key} className="rounded-xl border border-line p-3"><p className="font-bold">{item.label}</p><p className="mt-1 text-xs text-muted">هذا وصف لنوع حدث موثق، وليس سجلاً تاريخياً أو عملية منفذة لمتجرك.</p></div>)}</div>
          )}
          <div className="mt-5 rounded-xl border border-amber-200 bg-amber-50 p-4 text-sm leading-7 text-amber-900">
            لا يتم عرض أحداث فعلية أو أعداد أو تواريخ لأن API الحالي لا يوفر قراءة audit_events. كما أن الأحداث الموثقة لا تغطي كل عمليات المتجر، ولا يمكن اعتبار هذا الجدول سجلاً كاملاً.
          </div>
        </div>
      </section>
    </section>
  );
}

function SeoWorkspace() {
  const [page, setPage] = useState("home");
  const [title, setTitle] = useState("");
  const [description, setDescription] = useState("");
  const [slug, setSlug] = useState("");
  const [robots, setRobots] = useState("index,follow");
  const titleLength = title.trim().length;
  const descriptionLength = description.trim().length;
  const pageLabels: Record<string, string> = { home: "الصفحة الرئيسية", catalog: "صفحة المنتجات", product: "تفاصيل المنتج", category: "صفحة التصنيف" };
  const pageLabel = pageLabels[page] ?? "الصفحة";
  const resetDraft = () => {
    setPage("home");
    setTitle("");
    setDescription("");
    setSlug("");
    setRobots("index,follow");
  };

  return (
    <section className="space-y-6" aria-labelledby="merchant-seo-title">
      <header>
        <p className="text-sm font-bold text-primary">الإعدادات / تحسين محركات البحث</p>
        <h1 id="merchant-seo-title" className="mt-1 text-3xl font-black">تحسين محركات البحث (SEO)</h1>
        <p className="mt-2 max-w-3xl text-sm leading-7 text-muted">معاينة محلية لبيانات نتائج البحث المقترحة. لا تُحفظ التعديلات ولا تُطبّق على صفحات المتجر حالياً.</p>
      </header>

      <div className="rounded-2xl border border-amber-200 bg-amber-50 p-4 text-sm leading-7 text-amber-900">
        <strong>الحفظ غير متاح:</strong> لم يتم توثيق API لإعدادات SEO أو توليد metadata وsitemap وrobots.txt في النطاق الحالي. جميع الحقول أدناه محلية للمعاينة فقط.
      </div>

      <div className="grid gap-5 xl:grid-cols-[minmax(0,1fr)_minmax(300px,0.8fr)]">
        <section className="space-y-4 rounded-2xl border border-line bg-white p-5">
          <div className="flex flex-wrap items-center justify-between gap-3"><h2 className="font-black">بيانات الصفحة</h2><button type="button" onClick={resetDraft} className="rounded-xl border border-line px-3 py-2 text-xs font-bold text-muted hover:border-primary hover:text-primary">مسح المعاينة</button></div>
          <label className="block space-y-2 text-sm font-bold">الصفحة
            <select value={page} onChange={event => setPage(event.target.value)} className="w-full rounded-xl border border-line px-3 py-3 font-normal">
              <option value="home">الصفحة الرئيسية</option><option value="catalog">صفحة المنتجات</option><option value="product">تفاصيل المنتج</option><option value="category">صفحة التصنيف</option>
            </select>
          </label>
          <label className="block space-y-2 text-sm font-bold">عنوان SEO
            <input value={title} onChange={event => setTitle(event.target.value)} maxLength={70} placeholder="عنوان واضح يصف الصفحة" className="w-full rounded-xl border border-line px-3 py-3 font-normal" />
            <span className="text-xs font-normal text-muted">{titleLength}/70 حرفاً — إرشاد تحريري فقط</span>
          </label>
          <label className="block space-y-2 text-sm font-bold">الوصف التعريفي
            <textarea value={description} onChange={event => setDescription(event.target.value)} maxLength={180} rows={4} placeholder="ملخص مختصر ودقيق لمحتوى الصفحة" className="w-full rounded-xl border border-line px-3 py-3 font-normal" />
            <span className="text-xs font-normal text-muted">{descriptionLength}/180 حرفاً — إرشاد تحريري فقط</span>
          </label>
          <label className="block space-y-2 text-sm font-bold">المسار المقترح
            <input value={slug} onChange={event => setSlug(event.target.value)} placeholder="/products/example" dir="ltr" className="w-full rounded-xl border border-line px-3 py-3 text-left font-normal" />
          </label>
          <label className="block space-y-2 text-sm font-bold">توجيه الفهرسة المقترح
            <select value={robots} onChange={event => setRobots(event.target.value)} className="w-full rounded-xl border border-line px-3 py-3 font-normal"><option value="index,follow">index, follow</option><option value="noindex,follow">noindex, follow</option></select>
          </label>
          <button type="button" disabled className="w-full cursor-not-allowed rounded-xl bg-slate-200 px-4 py-3 text-sm font-black text-slate-500">حفظ إعدادات SEO — غير متاح</button>
        </section>

        <section className="space-y-4">
          <div className="rounded-2xl border border-line bg-white p-5">
            <h2 className="font-black">معاينة نتيجة البحث</h2>
            <div className="mt-4 rounded-xl border border-line p-4" aria-live="polite">
              <p className="truncate text-sm text-emerald-800" dir="ltr">{slug || "مسار الصفحة غير محدد"}</p>
              <p className="mt-1 text-xs text-muted">{pageLabel} · توجيه الفهرسة المقترح: <span dir="ltr">{robots}</span></p>
              <p className="mt-1 text-lg font-medium text-blue-800">{title || "عنوان الصفحة سيظهر هنا"}</p>
              <p className="mt-1 text-sm leading-6 text-muted">{description || "سيظهر الوصف التعريفي المقترح هنا عند إدخاله."}</p>
            </div>
            <p className="mt-3 text-xs leading-6 text-muted">المعاينة تقريبية وليست ضماناً لطريقة عرض محرك البحث للنتيجة.</p>
          </div>
          <div className="rounded-2xl border border-line bg-white p-5">
            <h2 className="font-black">حالة التكامل</h2>
            <ul className="mt-3 space-y-3 text-sm leading-6 text-muted">
              <li>• حفظ عنوان ووصف مستقل لكل صفحة: غير موثق.</li>
              <li>• ربط SEO بالمنتجات والتصنيفات: غير موثق.</li>
              <li>• توليد sitemap.xml وrobots.txt: غير موثق.</li>
              <li>• canonical وOpen Graph وبيانات Schema: غير موثق.</li>
              <li>• حالة الفهرسة الفعلية: لا يمكن التحقق منها من لوحة التاجر الحالية.</li>
            </ul>
          </div>
        </section>
      </div>
    </section>
  );
}

export default function MerchantActivitySeoWorkspace({ route }: Props) {
  return route.id === "activity-log" ? <ActivityLogWorkspace /> : <SeoWorkspace />;
}
