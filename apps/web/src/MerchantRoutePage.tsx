import type { MerchantRouteDefinition } from "./MerchantRoutes";
import MerchantCatalogOperationsPage from "./MerchantCatalogOperationsPage";
import MerchantMarketingAnalyticsPage from "./MerchantMarketingAnalyticsPage";
import StoreDesignWorkspace from "./StoreDesignWorkspace";
import TeamAccessWorkspace from "./TeamAccessWorkspace";

type Props = {
  route: MerchantRouteDefinition;
};

type PageBlueprint = {
  summary: string;
  metrics: string[];
  columns: string[];
  emptyTitle: string;
  emptyDescription: string;
};

const BLUEPRINTS: Record<string, PageBlueprint> = {
  returns: {
    summary: "تابع طلبات الإرجاع وراجع أسبابها وحالات معالجتها.",
    metrics: ["كل طلبات الإرجاع", "بانتظار المراجعة", "تمت المعالجة"],
    columns: ["رقم الطلب", "العميل", "سبب الإرجاع", "تاريخ الطلب", "الحالة"],
    emptyTitle: "لا توجد طلبات إرجاع معروضة",
    emptyDescription: "ستظهر طلبات الإرجاع هنا بعد بناء وربط دورة المرتجعات.",
  },
  categories: {
    summary: "نظّم المنتجات ضمن تصنيفات رئيسية واضحة دون مستويات فرعية.",
    metrics: ["كل التصنيفات الرئيسية", "التصنيفات النشطة", "التصنيفات المسودة"],
    columns: ["اسم التصنيف", "الرابط المختصر", "ترتيب الظهور", "الحالة"],
    emptyTitle: "لم تتم إضافة تصنيفات",
    emptyDescription: "ستظهر التصنيفات الرئيسية بعد توفير عقد API للتصنيفات وربطها بالمنتجات؛ لا توجد مستويات فرعية في الهيكل المعتمد.",
  },
  brands: {
    summary: "نظّم العلامات التجارية المرتبطة بكتالوج متجرك.",
    metrics: ["كل العلامات", "علامات نشطة", "منتجات مرتبطة"],
    columns: ["العلامة التجارية", "الوصف", "عدد المنتجات", "الحالة"],
    emptyTitle: "لا توجد علامات تجارية",
    emptyDescription: "ستظهر العلامات التجارية بعد توفير إدارة العلامات وربطها بالمنتجات.",
  },
  inventory: {
    summary: "مساحة مركزية لمتابعة كميات المنتجات وحركات المخزون.",
    metrics: ["إجمالي الأصناف", "أصناف منخفضة المخزون", "نفد المخزون"],
    columns: ["المنتج", "SKU", "الكمية المتاحة", "آخر تحديث", "الحالة"],
    emptyTitle: "بيانات المخزون غير متاحة بعد",
    emptyDescription: "لن نعرض كميات تقديرية. يلزم أولاً اعتماد نموذج المخزون ومصدر بياناته.",
  },
  "inventory-adjustments": {
    summary: "راجع تسويات المخزون وأسباب تعديل الكميات.",
    metrics: ["كل التسويات", "بانتظار الاعتماد", "المعتمدة"],
    columns: ["رقم التسوية", "المنتج", "الكمية", "السبب", "التاريخ"],
    emptyTitle: "لا توجد تسويات مخزون",
    emptyDescription: "سيظهر سجل التسويات بعد توفير عمليات المخزون وسجل التدقيق المرتبط بها.",
  },
  customers: {
    summary: "عرض ملفات العملاء وتاريخ تعاملاتهم مع المتجر.",
    metrics: ["إجمالي العملاء", "عملاء جدد", "عملاء متكررون"],
    columns: ["العميل", "وسيلة التواصل", "عدد الطلبات", "آخر طلب", "تاريخ الانضمام"],
    emptyTitle: "قاعدة بيانات العملاء غير متاحة بعد",
    emptyDescription: "لن تُستنتج ملفات العملاء من الطلبات الحالية؛ يلزم اعتماد كيان العملاء وربطه بالطلبات.",
  },
  coupons: {
    summary: "جهّز أكواد الخصم وقواعد استخدامها.",
    metrics: ["كل الكوبونات", "الكوبونات النشطة", "منتهية الصلاحية"],
    columns: ["الكود", "نوع الخصم", "قيمة الخصم", "تاريخ الانتهاء", "الحالة"],
    emptyTitle: "لم تتم إضافة كوبونات",
    emptyDescription: "ستُفعّل إدارة الكوبونات بعد اعتماد قواعد الخصم والتحقق منها في الخادم.",
  },
  campaigns: {
    summary: "نظّم الحملات التسويقية وقنوات الوصول إلى العملاء.",
    metrics: ["كل الحملات", "الحملات النشطة", "المسودات"],
    columns: ["اسم الحملة", "القناة", "فترة الحملة", "الميزانية", "الحالة"],
    emptyTitle: "لا توجد حملات تسويقية",
    emptyDescription: "هذه واجهة أولية؛ لن تعرض نتائج أو نسب تحويل قبل توفر مصدر قياس فعلي.",
  },
  "store-design": {
    summary: "تحكم في مظهر واجهة المتجر وأقسام الصفحة الرئيسية.",
    metrics: ["القالب الحالي", "الأقسام", "آخر حفظ"],
    columns: ["القسم", "الظهور", "الترتيب", "آخر تعديل"],
    emptyTitle: "محرر التصميم المستقل قيد التجهيز",
    emptyDescription: "إعداد الهوية والقالب الحاليان يظلان داخل إعداد المتجر دون تغيير أو تعطيل.",
  },
  "store-templates": {
    summary: "استعرض القوالب المتاحة واختر ما يناسب نشاط متجرك.",
    metrics: ["القوالب المتاحة", "القالب الحالي", "قوالب النشاط"],
    columns: ["القالب", "النشاط المناسب", "الإصدار", "الحالة"],
    emptyTitle: "مكتبة القوالب المستقلة قيد التجهيز",
    emptyDescription: "سيتم ربط المكتبة بتعريفات القوالب الفعلية قبل إتاحة التبديل.",
  },
  "store-domains": {
    summary: "تابع نطاق متجرك وإعدادات الربط والتحقق.",
    metrics: ["نطاق المتجر", "حالة الربط", "حالة التحقق"],
    columns: ["النطاق", "النوع", "حالة DNS", "حالة SSL"],
    emptyTitle: "إدارة النطاقات غير مفعلة بعد",
    emptyDescription: "يظل رابط المتجر الحالي ضمن المنصة كما هو. لن ندّعي ربط نطاق خاص قبل تنفيذ التحقق الفعلي.",
  },
  shipping: {
    summary: "أدر مناطق التوصيل ورسومها ومدد التسليم.",
    metrics: ["مناطق التوصيل", "مناطق نشطة", "متوسط مدة التوصيل"],
    columns: ["المنطقة", "رسوم التوصيل", "المدة المتوقعة", "الحالة"],
    emptyTitle: "إدارة الشحن المستقلة قيد التجهيز",
    emptyDescription: "إعداد مناطق التوصيل الحالي داخل إعداد المتجر يظل متاحاً دون تغيير.",
  },
  "contact-methods": {
    summary: "نظّم قنوات التواصل التي يستخدمها العملاء للوصول إلى متجرك.",
    metrics: ["كل القنوات", "القنوات النشطة", "القناة الرئيسية"],
    columns: ["القناة", "الاسم الظاهر", "بيانات التواصل", "الحالة"],
    emptyTitle: "إدارة التواصل المستقلة قيد التجهيز",
    emptyDescription: "وسائل التواصل الحالية تبقى محفوظة ومتاحة ضمن إعداد المتجر.",
  },
  team: {
    summary: "أدر أعضاء فريق العمل والوصول إلى مساحة المتجر.",
    metrics: ["أعضاء الفريق", "دعوات معلقة", "أعضاء نشطون"],
    columns: ["العضو", "البريد الإلكتروني", "الدور", "آخر نشاط", "الحالة"],
    emptyTitle: "لا توجد بيانات فريق معروضة",
    emptyDescription: "تتطلب إدارة الفريق ربط الدعوات والعضويات والتحقق من نطاق المتجر.",
  },
  roles: {
    summary: "نظّم الأدوار والصلاحيات الممنوحة لأعضاء الفريق.",
    metrics: ["الأدوار", "الصلاحيات", "أعضاء لديهم أدوار"],
    columns: ["الدور", "الوصف", "عدد الصلاحيات", "الأعضاء"],
    emptyTitle: "إدارة الأدوار التفصيلية قيد التجهيز",
    emptyDescription: "لن تُعرض صلاحيات افتراضية غير متحققة؛ ستُبنى الواجهة على نموذج RBAC الفعلي.",
  },
  analytics: {
    summary: "نظرة عامة على أداء المتجر باستخدام مصادر بيانات موثوقة.",
    metrics: ["إجمالي المبيعات", "عدد الطلبات", "متوسط قيمة الطلب"],
    columns: ["الفترة", "المبيعات", "الطلبات", "متوسط قيمة الطلب"],
    emptyTitle: "لا توجد بيانات تحليلية مكتملة",
    emptyDescription: "لا تتوفر حالياً بيانات عناصر الطلب والإيرادات اللازمة لحساب هذه المؤشرات بدقة.",
  },
  "sales-reports": {
    summary: "حلّل المبيعات والطلبات خلال الفترات الزمنية المختلفة.",
    metrics: ["إجمالي الإيرادات", "صافي المبيعات", "عدد الطلبات"],
    columns: ["الفترة", "الإيرادات", "الخصومات", "صافي المبيعات"],
    emptyTitle: "تقارير المبيعات غير متاحة بعد",
    emptyDescription: "لن يتم احتساب إيرادات من سجلات الطلبات الحالية لأنها لا تحتوي نموذجاً مالياً كاملاً.",
  },
  "product-reports": {
    summary: "تابع أداء المنتجات ومساهمتها في المبيعات.",
    metrics: ["المنتجات المباعة", "الأكثر طلباً", "الأقل أداءً"],
    columns: ["المنتج", "الكمية المباعة", "إجمالي المبيعات", "نسبة المساهمة"],
    emptyTitle: "تقارير أداء المنتجات غير متاحة بعد",
    emptyDescription: "تتطلب هذه التقارير عناصر الطلب والكميات والأسعار المحفوظة وقت الشراء.",
  },
  notifications: {
    summary: "تابع التنبيهات المتعلقة بالطلبات والمتجر والفريق.",
    metrics: ["كل الإشعارات", "غير المقروءة", "التنبيهات المهمة"],
    columns: ["الإشعار", "التصنيف", "تاريخ الإرسال", "الحالة"],
    emptyTitle: "لا توجد إشعارات معروضة",
    emptyDescription: "سيتم عرض الإشعارات بعد ربط مركز الإشعارات بمصادر الأحداث الفعلية.",
  },
  "activity-log": {
    summary: "راجع سجل الأنشطة والتغييرات التي تمت على المتجر.",
    metrics: ["كل العمليات", "عمليات اليوم", "المستخدمون النشطون"],
    columns: ["العملية", "المستخدم", "العنصر المتأثر", "التاريخ"],
    emptyTitle: "سجل العمليات التفصيلي غير متاح",
    emptyDescription: "سيتم ربط هذه الصفحة بسجل التدقيق الموجود دون إنشاء سجلات شكلية.",
  },
  "store-settings": {
    summary: "مركز موحد لإعدادات المتجر والحساب والتفضيلات.",
    metrics: ["بيانات المتجر", "تفضيلات الحساب", "حالة الإعداد"],
    columns: ["مجموعة الإعدادات", "الوصف", "الحالة"],
    emptyTitle: "مركز الإعدادات الموحد قيد التجهيز",
    emptyDescription: "الإعدادات الحالية وإعدادات النشر تبقى في أماكنها الحالية حتى نقلها دون فقدان الوظائف.",
  },
  seo: {
    summary: "جهّز عناوين الصفحات وأوصافها وبيانات ظهور المتجر في البحث.",
    metrics: ["الصفحات", "صفحات مكتملة", "صفحات تحتاج مراجعة"],
    columns: ["الصفحة", "عنوان SEO", "الوصف", "حالة الفهرسة"],
    emptyTitle: "إعدادات SEO غير متاحة بعد",
    emptyDescription: "ستُربط هذه الحقول ببيانات صفحات المتجر قبل حفظ أي تغييرات.",
  },
  "checkout-settings": {
    summary: "اضبط تجربة إتمام الطلب والبيانات التي يحتاجها المتجر من العميل.",
    metrics: ["حقول الطلب", "خيارات التواصل", "خطوات الإتمام"],
    columns: ["الحقل", "إلزامي", "الظهور", "الترتيب"],
    emptyTitle: "إعدادات إتمام الطلب قيد التجهيز",
    emptyDescription: "هذه الصفحة لا تمثل بوابة دفع أو معالجة مدفوعات؛ نطاق الدفع يحتاج عقداً مستقلاً.",
  },
};

export default function MerchantRoutePage({ route }: Props) {
  if (["team", "roles"].includes(route.id)) {
    return <TeamAccessWorkspace route={route} />;
  }
  if (["categories", "brands", "product-create", "product-detail", "inventory", "inventory-adjustments", "returns"].includes(route.id)) {
    return <MerchantCatalogOperationsPage route={route} />;
  }
  if (["store-design", "store-templates"].includes(route.id)) {
    return <StoreDesignWorkspace route={route} />;
  }
  if (["coupons", "campaigns", "analytics", "sales-reports", "product-reports"].includes(route.id)) {
    return <MerchantMarketingAnalyticsPage route={route} />;
  }
  const availabilityLabel = route.status === "existing" ? "متصل بالوظائف الحالية" : "واجهة أولية · الربط قيد التجهيز";
  const blueprint = BLUEPRINTS[route.id] ?? {
    summary: route.description,
    metrics: ["الإجمالي", "النشط", "يحتاج مراجعة"],
    columns: ["العنصر", "التفاصيل", "الحالة", "آخر تحديث"],
    emptyTitle: "لا توجد بيانات معروضة",
    emptyDescription: "ستظهر البيانات هنا بعد ربط الصفحة بمصدرها الفعلي.",
  };

  return (
    <section className="space-y-6" aria-labelledby="merchant-route-title">
      <header className="flex flex-wrap items-start justify-between gap-4">
        <div className="min-w-0">
          <p className="text-sm font-bold text-primary">مساحة التاجر / {route.label}</p>
          <h1 id="merchant-route-title" className="mt-1 text-3xl font-black">{route.label}</h1>
          <p className="mt-2 max-w-3xl text-sm leading-7 text-muted">{blueprint.summary}</p>
        </div>
        <span className="rounded-full border border-amber-200 bg-amber-50 px-3 py-1.5 text-xs font-bold text-amber-800">
          {availabilityLabel}
        </span>
      </header>

      <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-3">
        {blueprint.metrics.map((metric) => (
          <article key={metric} className="rounded-2xl border border-line bg-white p-5">
            <p className="text-sm font-bold text-muted">{metric}</p>
            <p className="mt-3 text-2xl font-black text-muted" aria-label="لا توجد بيانات">—</p>
            <p className="mt-1 text-xs text-muted">سيظهر المؤشر بعد ربط مصدر البيانات.</p>
          </article>
        ))}
      </div>

      <section className="overflow-hidden rounded-2xl border border-line bg-white">
        <div className="border-b border-line p-5">
          <h2 className="font-black">قائمة {route.label}</h2>
          <p className="mt-1 text-xs text-muted">{route.description}</p>
        </div>
        <div className="overflow-x-auto">
          <table className="w-full min-w-[620px] text-right text-sm">
            <thead className="bg-[#f7f7f8] text-xs text-muted">
              <tr>{blueprint.columns.map(column => <th key={column} scope="col" className="whitespace-nowrap px-5 py-4 font-bold">{column}</th>)}</tr>
            </thead>
            <tbody>
              <tr>
                <td colSpan={blueprint.columns.length} className="px-5 py-14 text-center" role="status">
                  <div className="mx-auto max-w-lg">
                    <p className="font-black">{blueprint.emptyTitle}</p>
                    <p className="mt-2 text-sm leading-7 text-muted">{blueprint.emptyDescription}</p>
                  </div>
                </td>
              </tr>
            </tbody>
          </table>
        </div>
      </section>

      <p className="rounded-xl border border-line bg-white px-4 py-3 text-xs leading-6 text-muted">
        {route.status === "existing"
          ? "هذه الصفحة مرتبطة بمسار قائم؛ تُعرض هنا فقط البيانات والعمليات التي يوفرها ذلك المسار فعلياً."
          : "هذه الصفحة تعرض هيكل الواجهة فقط. لم يتم ربط عمليات أو بيانات غير متاحة في API الحالي."}
      </p>
    </section>
  );
}
