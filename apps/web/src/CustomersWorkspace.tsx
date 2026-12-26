import { useState } from "react";

type Props = { storeId: string };

const customerSegments = [
  { id: "all", label: "كل العملاء" },
  { id: "new", label: "عملاء جدد" },
  { id: "repeat", label: "عملاء متكررون" },
  { id: "inactive", label: "غير نشطين" },
] as const;

/**
 * UI-first customer workspace.
 * No customer endpoint or persisted customer model is currently wired in this
 * frontend, so controls remain visibly unavailable and no customer records
 * or metrics are fabricated.
 */
export default function CustomersWorkspace({ storeId }: Props) {
  const [segment, setSegment] = useState<(typeof customerSegments)[number]["id"]>("all");

  return (
    <section className="space-y-6" aria-labelledby="customers-heading" data-store-id={storeId}>
      <header className="flex flex-wrap items-start justify-between gap-4">
        <div>
          <p className="text-sm font-bold text-primary">إدارة علاقات العملاء</p>
          <h1 id="customers-heading" className="mt-1 text-3xl font-black">العملاء</h1>
          <p className="mt-2 max-w-2xl text-sm leading-7 text-muted">مساحة موحدة لملفات العملاء ووسائل التواصل وسجل الطلبات والتعاملات.</p>
        </div>
        <div className="flex flex-wrap gap-2">
          <button type="button" disabled title="يتطلب ربط نموذج العملاء" className="rounded-xl border border-line bg-white px-4 py-2.5 text-sm font-bold text-muted disabled:cursor-not-allowed disabled:opacity-60">تصدير العملاء</button>
          <button type="button" disabled title="يتطلب واجهة API لإنشاء العملاء" className="rounded-xl bg-primary px-4 py-2.5 text-sm font-bold text-white disabled:cursor-not-allowed disabled:opacity-60">إضافة عميل</button>
        </div>
      </header>

      <div className="rounded-2xl border border-amber-200 bg-amber-50 px-4 py-3 text-sm leading-7 text-amber-900">
        إدارة العملاء في مرحلة تجهيز الواجهة. لا يوجد حالياً مصدر بيانات عملاء مستقل موصول بهذه الصفحة؛ لذلك لن نستنتج سجلات العملاء أو مؤشراتهم من الطلبات الحالية.
      </div>

      <div className="grid gap-3 sm:grid-cols-2 xl:grid-cols-4">
        {["إجمالي العملاء", "عملاء جدد", "عملاء متكررون", "متوسط قيمة العميل"].map(label => (
          <article key={label} className="rounded-2xl border border-line bg-white p-5">
            <p className="text-xs font-bold text-muted">{label}</p>
            <p className="mt-3 text-3xl font-black text-muted" aria-label="غير متاح">—</p>
            <p className="mt-2 text-[11px] text-muted">يتطلب ربط بيانات العملاء والطلبات المكتملة.</p>
          </article>
        ))}
      </div>

      <section className="overflow-hidden rounded-2xl border border-line bg-white">
        <div className="border-b border-line p-5">
          <h2 className="font-black">دليل العملاء</h2>
          <p className="mt-1 text-xs text-muted">بحث وتصنيف العملاء ومراجعة ملفاتهم.</p>
          <div className="mt-4 grid gap-3 lg:grid-cols-[minmax(0,1fr)_220px]">
            <label className="text-xs font-bold">البحث عن عميل<input type="search" disabled placeholder="الاسم أو رقم الهاتف أو البريد الإلكتروني…" className="mt-1.5 w-full rounded-xl border border-line bg-surface px-4 py-3 text-sm font-normal text-muted disabled:cursor-not-allowed" /></label>
            <label className="text-xs font-bold">ترتيب النتائج<select disabled className="mt-1.5 w-full rounded-xl border border-line bg-surface px-3 py-3 text-sm font-normal text-muted"><option>الأحدث أولاً</option></select></label>
          </div>
        </div>
        <div className="flex flex-wrap gap-2 border-b border-line p-4" aria-label="شرائح العملاء">
          {customerSegments.map(item => (
            <button key={item.id} type="button" disabled onClick={() => setSegment(item.id)} aria-pressed={segment === item.id} className={"rounded-full border px-4 py-2 text-xs font-bold disabled:cursor-not-allowed disabled:opacity-70 " + (segment === item.id ? "border-primary bg-[#fff5f6] text-primary" : "border-line bg-white text-muted")}>{item.label}</button>
          ))}
        </div>
        <div className="grid grid-cols-[minmax(0,1.2fr)_minmax(120px,.8fr)_minmax(120px,.8fr)_minmax(120px,.8fr)] gap-3 bg-surface px-5 py-3 text-xs font-bold text-muted">
          <span>العميل</span><span>وسيلة التواصل</span><span>عدد الطلبات</span><span>آخر تعامل</span>
        </div>
        <div className="px-5 py-14 text-center">
          <div className="mx-auto grid size-14 place-items-center rounded-2xl bg-surface text-2xl text-primary" aria-hidden="true">♙</div>
          <h3 className="mt-4 font-black">لم يتم ربط قاعدة بيانات العملاء بعد</h3>
          <p className="mx-auto mt-2 max-w-xl text-sm leading-7 text-muted">عند توفير نموذج العملاء وربطه بالطلبات، ستظهر هنا ملفات العملاء وسجل مشترياتهم ووسائل التواصل وشرائح العملاء.</p>
          <p className="mt-4 text-xs font-bold text-muted">الواجهة جاهزة للتكامل — لا توجد بيانات تجريبية معروضة.</p>
        </div>
      </section>

      <section className="grid gap-4 lg:grid-cols-2">
        <article className="rounded-2xl border border-line bg-white p-5">
          <h2 className="font-black">ملف العميل</h2>
          <p className="mt-2 text-sm leading-7 text-muted">سيشمل بيانات الاتصال، عنوان العميل عند توفره، تاريخ أول وآخر طلب، وسجل تعاملاته.</p>
          <ul className="mt-3 space-y-2 text-xs text-muted"><li>• معلومات الاتصال وتفضيلات التواصل</li><li>• الطلبات السابقة وحالاتها</li><li>• ملاحظات داخلية مرتبطة بالعميل</li></ul>
        </article>
        <article className="rounded-2xl border border-line bg-white p-5">
          <h2 className="font-black">شرائح العملاء</h2>
          <p className="mt-2 text-sm leading-7 text-muted">تصنيف العملاء إلى جدد ومتكررين وغير نشطين بعد اعتماد قواعد احتساب واضحة ومصدر بيانات موحد.</p>
          <ul className="mt-3 space-y-2 text-xs text-muted"><li>• شرائح مبنية على عدد الطلبات</li><li>• نشاط العميل خلال فترة محددة</li><li>• قيمة التعاملات بعد توفر بيانات مالية موثوقة</li></ul>
        </article>
      </section>
    </section>
  );
}
