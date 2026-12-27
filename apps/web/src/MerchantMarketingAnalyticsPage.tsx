import { useMemo, useState } from "react";
import type { ReactNode } from "react";
import type { MerchantRouteDefinition } from "./MerchantRoutes";

type Props = { route: MerchantRouteDefinition };

const panel = "rounded-2xl border border-line bg-white";
const field = "mt-2 w-full rounded-xl border border-line bg-white px-3 py-3 text-sm font-normal outline-none focus:border-primary";
const muted = "text-sm leading-6 text-muted";

function Heading({ route, description, action }: { route: MerchantRouteDefinition; description: string; action?: ReactNode }) {
  return <header className="flex flex-wrap items-start justify-between gap-4"><div><p className="text-sm font-bold text-primary">مساحة التاجر / {route.label}</p><h1 className="mt-1 text-3xl font-black">{route.label}</h1><p className={`mt-2 max-w-3xl ${muted}`}>{description}</p></div>{action}</header>;
}
function Notice({ children }: { children: ReactNode }) {
  return <p className="rounded-xl border border-amber-200 bg-amber-50 px-4 py-3 text-xs leading-6 text-amber-900">{children}</p>;
}
function Metrics({ labels }: { labels: string[] }) {
  return <div className="grid gap-3 sm:grid-cols-2 xl:grid-cols-3">{labels.map(label => <article key={label} className={`${panel} p-4`}><p className="text-xs font-bold text-muted">{label}</p><p className="mt-3 text-2xl font-black text-muted">—</p><p className="mt-1 text-[11px] text-muted">لا يتوفر مصدر بيانات موثوق بعد</p></article>)}</div>;
}

function CouponWorkspace({ route }: Props) {
  const [open, setOpen] = useState(false);
  const [discountType, setDiscountType] = useState("percentage");
  const [scope, setScope] = useState("all");
  const [code, setCode] = useState("");
  const [limitEnabled, setLimitEnabled] = useState(false);
  return <section className="space-y-5">
    <Heading route={route} description="تصميم وإدارة أكواد الخصم مع قواعد واضحة للقيمة، نطاق التطبيق، مدة الصلاحية وحدود الاستخدام." action={<button type="button" aria-expanded={open} onClick={() => setOpen(v => !v)} className="rounded-xl bg-primary px-4 py-3 text-sm font-bold text-white">{open ? "إغلاق النموذج" : "معاينة إنشاء كوبون"}</button>} />
    <Metrics labels={["كل الكوبونات", "الكوبونات النشطة", "إجمالي الاستخدامات"]} />
    {open && <section className={`${panel} space-y-4 p-5`}><div><h2 className="font-black">إعداد كوبون جديد</h2><p className={muted}>هذه معاينة لقواعد الكوبون؛ لم يتم اعتماد محرك خصومات في API الحالي.</p></div>
      <div className="grid gap-4 sm:grid-cols-2"><label className="text-xs font-bold">رمز الكوبون<input className={field} dir="ltr" value={code} onChange={e => setCode(e.target.value.toUpperCase().replace(/\s/g, ""))} placeholder="SAVE10" /></label><label className="text-xs font-bold">نوع الخصم<select className={field} value={discountType} onChange={e => setDiscountType(e.target.value)}><option value="percentage">نسبة مئوية</option><option value="fixed">مبلغ ثابت</option><option value="shipping">توصيل مجاني</option></select></label>
      <label className="text-xs font-bold">قيمة الخصم<input className={field} type="number" min="0" disabled={discountType === "shipping"} placeholder={discountType === "percentage" ? "مثال: 10" : "0.00"} /></label><label className="text-xs font-bold">الحد الأدنى لقيمة الطلب<input className={field} type="number" min="0" placeholder="اختياري" /></label>
      <label className="text-xs font-bold">يطبق على<select className={field} value={scope} onChange={e => setScope(e.target.value)}><option value="all">كل المنتجات</option><option value="categories">تصنيفات محددة</option><option value="products">منتجات محددة</option></select></label><label className="text-xs font-bold">عدد الاستخدامات الأقصى<input className={field} type="number" min="1" disabled={!limitEnabled} placeholder="غير محدود" /></label>
      <label className="flex items-center gap-2 text-xs font-bold sm:col-span-2"><input type="checkbox" checked={limitEnabled} onChange={e => setLimitEnabled(e.target.checked)} />تحديد عدد مرات الاستخدام</label>
      <label className="text-xs font-bold">بداية الصلاحية<input className={field} type="datetime-local" /></label><label className="text-xs font-bold">نهاية الصلاحية<input className={field} type="datetime-local" /></label><label className="text-xs font-bold sm:col-span-2">وصف داخلي<input className={field} placeholder="ملاحظات لفريق المتجر" /></label></div>
      <Notice>لم يتم حفظ الرمز أو تطبيق خصم على أي طلب. يجب بناء قواعد الخصم والتحقق من تعارض الكوبونات وحدود الاستخدام في الخادم أولاً.</Notice>
      <button type="button" disabled className="rounded-xl bg-primary px-5 py-3 text-sm font-bold text-white opacity-40">حفظ الكوبون — غير متاح</button>
    </section>}
    <section className={`${panel} overflow-hidden`}><div className="flex flex-wrap items-center justify-between gap-3 border-b border-line p-5"><div><h2 className="font-black">قائمة الكوبونات</h2><p className="mt-1 text-xs text-muted">الأكواد والحالة وفترة الصلاحية وقواعد الاستخدام</p></div><input disabled aria-label="البحث عن الكوبونات — غير متاح قبل ربط API" className="w-full max-w-xs cursor-not-allowed rounded-xl border border-line bg-surface px-3 py-2.5 text-sm text-muted" placeholder="البحث يتاح بعد ربط الكوبونات" /></div><div className="p-10 text-center"><h3 className="font-black">{"لا توجد كوبونات محفوظة"}</h3><p className={`mx-auto mt-2 max-w-lg ${muted}`}>ستظهر هنا الكوبونات المحفوظة واستخداماتها الفعلية. لا توجد بيانات تجريبية معروضة.</p></div></section>
  </section>;
}

function CampaignWorkspace({ route }: Props) {
  const [tab, setTab] = useState("overview");
  const [showForm, setShowForm] = useState(false);
  const [channel, setChannel] = useState("whatsapp");
  const [objective, setObjective] = useState("orders");
  const [campaignName, setCampaignName] = useState("");
  const [audience, setAudience] = useState("all");
  const [start, setStart] = useState("");
  const [end, setEnd] = useState("");
  return <section className="space-y-5">
    <Heading route={route} description="تخطيط الحملات الترويجية وتحديد الهدف والقناة والجمهور والمدة، مع فصل إعداد الحملة عن قياس نتائجها." action={<button type="button" aria-expanded={showForm} onClick={() => setShowForm(v => !v)} className="rounded-xl bg-primary px-4 py-3 text-sm font-bold text-white">{showForm ? "إغلاق النموذج" : "معاينة إنشاء حملة"}</button>} />
    <Metrics labels={["كل الحملات", "الحملات النشطة", "المسودات"]} />
    {showForm && <section className={`${panel} space-y-4 p-5`}><div><h2 className="font-black">مخطط الحملة التسويقية</h2><p className={muted}>حدد إعدادات الحملة قبل ربطها بقنوات الإرسال والقياس.</p></div>
      <div className="grid gap-4 sm:grid-cols-2"><label className="text-xs font-bold sm:col-span-2">اسم الحملة<input className={field} value={campaignName} onChange={e => setCampaignName(e.target.value)} placeholder="مثال: عروض نهاية الموسم" /></label><label className="text-xs font-bold">الهدف<select className={field} value={objective} onChange={e => setObjective(e.target.value)}><option value="orders">زيادة الطلبات</option><option value="awareness">التعريف بالمتجر</option><option value="retention">إعادة تنشيط العملاء</option><option value="products">الترويج لمنتجات محددة</option></select></label><label className="text-xs font-bold">القناة<select className={field} value={channel} onChange={e => setChannel(e.target.value)}><option value="whatsapp">WhatsApp</option><option value="social">منصات التواصل الاجتماعي</option><option value="direct">رابط مباشر للمتجر</option><option value="other">قناة أخرى</option></select></label><label className="text-xs font-bold">الجمهور المستهدف<select className={field} value={audience} onChange={e => setAudience(e.target.value)}><option value="all">كل العملاء</option><option value="new">العملاء الجدد</option><option value="returning">العملاء المتكررون</option><option value="custom">شريحة مخصصة</option></select></label><label className="text-xs font-bold">ميزانية الحملة<input className={field} type="number" min="0" placeholder="اختياري — دون تحديد عملة افتراضية" /></label><label className="text-xs font-bold">تاريخ البداية<input className={field} type="date" value={start} onChange={e => setStart(e.target.value)} /></label><label className="text-xs font-bold">تاريخ النهاية<input className={field} type="date" min={start || undefined} value={end} onChange={e => setEnd(e.target.value)} /></label><label className="text-xs font-bold sm:col-span-2">رابط الوجهة أو المحتوى<input className={field} dir="ltr" type="url" placeholder="https://" /></label><label className="text-xs font-bold sm:col-span-2">وصف وملاحظات الحملة<textarea className={field} rows={3} placeholder="رسالة الحملة وعناصرها الرئيسية" /></label></div>
      <Notice>لا يتم إرسال رسائل أو نشر محتوى أو خصم ميزانية. يتطلب التشغيل ربط القناة، الموافقات، قوائم الجمهور، وسياسات الخصوصية وقياس النتائج.</Notice><button type="button" disabled className="rounded-xl bg-primary px-5 py-3 text-sm font-bold text-white opacity-40">حفظ كمسودة — غير متاح</button>
    </section>}
    <div className="flex flex-wrap gap-2">{[{id:"overview",label:"الحملات"},{id:"channels",label:"القنوات"},{id:"audiences",label:"الجمهور"},{id:"measurement",label:"قياس النتائج"}].map(item => <button key={item.id} type="button" onClick={() => setTab(item.id)} aria-pressed={tab === item.id} className={`rounded-xl border px-4 py-2.5 text-xs font-bold ${tab === item.id ? "border-primary bg-[#fff0f2] text-primary" : "border-line bg-white"}`}>{item.label}</button>)}</div>
    <section className={`${panel} p-5`}><h2 className="font-black">{tab === "overview" ? "سجل الحملات" : tab === "channels" ? "قنوات التسويق" : tab === "audiences" ? "شرائح الجمهور" : "قياس أداء الحملات"}</h2><p className={`mt-2 ${muted}`}>{tab === "overview" ? "لا توجد حملات محفوظة حتى الآن." : tab === "channels" ? "إعداد القنوات وربطها يحتاج تكاملات موثقة؛ لا توجد قناة إرسال نشطة معروضة." : tab === "audiences" ? "شرائح الجمهور تحتاج نموذج عملاء وموافقات اتصال وقواعد استهداف." : "مؤشرات الوصول والنقر والتحويل والطلبات المنسوبة للحملة غير متاحة قبل تنفيذ أدوات القياس."}</p></section>
  </section>;
}

function AnalyticsWorkspace({ route }: Props) {
  const [period, setPeriod] = useState("30");
  const [compare, setCompare] = useState(false);
  const [tab, setTab] = useState<"sales" | "orders" | "products" | "conversion" | "channels">("sales");
  const sections = [{id:"sales",label:"المبيعات"},{id:"orders",label:"الطلبات"},{id:"products",label:"المنتجات"},{id:"conversion",label:"التحويل"},{id:"channels",label:"القنوات"}] as const;
  const details = useMemo(() => ({
    sales: { title: "اتجاه المبيعات", description: "يتطلب احتساب المبيعات بيانات إجمالي الطلب والعملة والخصومات والمرتجعات وحالة التسوية." },
    orders: { title: "تحليل الطلبات", description: "يتطلب قياس الطلبات تعريف حالات الطلب النهائية وربطها بقيم الطلب وبنوده." },
    products: { title: "أداء المنتجات", description: "يتطلب ربط عناصر الطلب بالمنتجات والكميات والأسعار المحفوظة وقت الشراء." },
    conversion: { title: "مسار التحويل", description: "يتطلب أحداث زيارة المتجر ومشاهدة المنتج وبدء إتمام الطلب وإتمامه، مع ضوابط الخصوصية." },
    channels: { title: "مصادر الزيارات", description: "يتطلب وسوم حملات ومصدر إحالة وأحداث تحليلية موثوقة." },
  })[tab], [tab]);
  return <section className="space-y-5"><Heading route={route} description="لوحة تحليلات تقيس أداء المتجر وتفصل بين المبيعات والطلبات وأداء المنتجات والتحويل ومصادر الزيارات." />
    <section className={`${panel} flex flex-wrap items-center justify-between gap-4 p-4`}><div><p className="text-sm font-black">الفترة الزمنية</p><p className="mt-1 text-xs text-muted">تؤثر الفترة على جميع التقارير بعد توفر البيانات.</p></div><div className="flex flex-wrap items-center gap-2"><select className="rounded-xl border border-line bg-white px-3 py-2.5 text-sm" value={period} onChange={e => setPeriod(e.target.value)}><option value="7">آخر 7 أيام</option><option value="30">آخر 30 يوماً</option><option value="90">آخر 90 يوماً</option><option value="365">آخر 12 شهراً</option></select><label className="flex items-center gap-2 text-xs font-bold"><input type="checkbox" checked={compare} onChange={e => setCompare(e.target.checked)} />مقارنة بالفترة السابقة</label></div></section>
    <Metrics labels={route.id === "product-reports" ? ["الوحدات المباعة", "إجمالي مبيعات المنتجات", "عدد المنتجات المباعة"] : route.id === "sales-reports" ? ["إجمالي المبيعات", "صافي المبيعات", "عدد الطلبات"] : ["إجمالي المبيعات", "عدد الطلبات", "متوسط قيمة الطلب"]} />
    <div className="flex flex-wrap gap-2">{sections.map(item => <button type="button" key={item.id} onClick={() => setTab(item.id)} className={`rounded-xl border px-4 py-2.5 text-xs font-bold ${tab === item.id ? "border-primary bg-[#fff0f2] text-primary" : "border-line bg-white"}`}>{item.label}</button>)}</div>
    <section className={`${panel} p-5`}><div className="flex flex-wrap items-start justify-between gap-3"><div><h2 className="font-black">{details.title}</h2><p className="mt-1 text-xs text-muted">{compare ? "مقارنة الفترة المحددة بالفترة السابقة" : "الفترة المحددة: " + period + " يوماً"}</p></div><span className="rounded-full border border-amber-200 bg-amber-50 px-3 py-1.5 text-xs font-bold text-amber-900">بانتظار مصدر البيانات</span></div>
      <div className="mt-5 grid min-h-64 place-items-center rounded-xl border border-dashed border-line bg-surface p-6 text-center"><div className="max-w-xl"><div className="mx-auto grid size-12 place-items-center rounded-xl bg-white text-2xl">▥</div><h3 className="mt-3 font-black">لا يمكن رسم تقرير موثوق حالياً</h3><p className={`mt-2 ${muted}`}>{details.description}</p><p className="mt-3 text-xs text-muted">لن يتم إنشاء رسوم أو اتجاهات بأرقام افتراضية.</p></div></div>
    </section>
    <div className="grid gap-4 lg:grid-cols-2"><section className={`${panel} p-5`}><h2 className="font-black">أفضل المنتجات أداءً</h2><p className={`mt-2 ${muted}`}>تحتاج بيانات بنود الطلب والكميات المباعة.</p></section><section className={`${panel} p-5`}><h2 className="font-black">مصادر الطلبات</h2><p className={`mt-2 ${muted}`}>تحتاج بيانات مصدر الطلب وربط الإحالات بالحملات.</p></section></div>
    <Notice>هذه تقارير تصميمية وليست تقارير تشغيلية. لا يمكن تأكيد الإيرادات أو معدل التحويل أو أداء الحملات قبل استكمال نماذج الطلبات والقياس المالي والتحليلي.</Notice>
  </section>;
}

export default function MerchantMarketingAnalyticsPage({ route }: Props) {
  if (route.id === "coupons") return <CouponWorkspace route={route} />;
  if (route.id === "campaigns") return <CampaignWorkspace route={route} />;
  if (["analytics", "sales-reports", "product-reports"].includes(route.id)) return <AnalyticsWorkspace route={route} />;
  return null;
}
