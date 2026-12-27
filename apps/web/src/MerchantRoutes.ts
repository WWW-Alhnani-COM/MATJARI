/**
 * Canonical merchant dashboard route map.
 *
 * Existing routes retain their current URLs. New destinations are registered here
 * before their UI is implemented so navigation and page work share one contract.
 * "ui-first" routes must not imply backend functionality until an API exists.
 */
export type MerchantRouteStatus = "existing" | "ui-first";

export type MerchantRouteSection =
  | "overview"
  | "sales"
  | "catalog"
  | "customers"
  | "marketing"
  | "store"
  | "operations"
  | "team"
  | "insights"
  | "settings";

export type MerchantRouteDefinition = {
  id: string;
  path: string;
  label: string;
  description: string;
  section: MerchantRouteSection;
  icon: string;
  status: MerchantRouteStatus;
  parentId?: string;
  navigation?: boolean;
};

export const MERCHANT_ROUTE_SECTIONS: ReadonlyArray<{
  id: MerchantRouteSection;
  label: string;
}> = [
  { id: "overview", label: "الرئيسية" },
  { id: "sales", label: "المبيعات" },
  { id: "catalog", label: "الكتالوج" },
  { id: "customers", label: "العملاء" },
  { id: "marketing", label: "التسويق" },
  { id: "store", label: "المتجر الإلكتروني" },
  { id: "operations", label: "التشغيل" },
  { id: "team", label: "الفريق والصلاحيات" },
  { id: "insights", label: "التقارير والتحليلات" },
  { id: "settings", label: "الإعدادات" },
];

export const MERCHANT_ROUTES: ReadonlyArray<MerchantRouteDefinition> = [
  {
    id: "overview",
    path: "/merchant",
    label: "الرئيسية",
    description: "ملخص حالة المتجر والمهام والبيانات التشغيلية المتاحة.",
    section: "overview",
    icon: "layout-dashboard",
    status: "existing",
  },
  {
    id: "orders",
    path: "/merchant/orders",
    label: "الطلبات",
    description: "قائمة الطلبات وحالاتها وسجل تغييرات الحالة.",
    section: "sales",
    icon: "shopping-bag",
    status: "existing",
  },
  {
    id: "returns",
    path: "/merchant/returns",
    label: "المرتجعات والاستردادات",
    description: "مساحة إدارة طلبات الإرجاع والاسترداد؛ تتطلب عقود API قبل تفعيل العمليات.",
    section: "sales",
    icon: "package-x",
    status: "ui-first",
  },
  {
    id: "products",
    path: "/merchant/products",
    label: "المنتجات",
    description: "إدارة المنتجات الحالية وحالات المسودة والنشر والأرشفة.",
    section: "catalog",
    icon: "package",
    status: "existing",
  },
  {
    id: "product-create",
    path: "/merchant/products/new",
    label: "إضافة منتج",
    description: "نموذج إنشاء منتج موسع، مع تفعيل الحقول وفق قدرات API المتاحة.",
    section: "catalog",
    icon: "package-plus",
    status: "ui-first",
    parentId: "products",
    navigation: false,
  },
  {
    id: "product-detail",
    path: "/merchant/products/:productId",
    label: "تفاصيل المنتج",
    description: "محرر تفصيلي للمعلومات والوسائط والمتغيرات والتنظيم وSEO.",
    section: "catalog",
    icon: "package",
    status: "ui-first",
    parentId: "products",
    navigation: false,
  },
  {
    id: "categories",
    path: "/merchant/categories",
    label: "التصنيفات",
    description: "تنظيم المنتجات في تصنيفات رئيسية فقط دون مستويات فرعية.",
    section: "catalog",
    icon: "folders",
    status: "ui-first",
  },
  {
    id: "brands",
    path: "/merchant/brands",
    label: "العلامات التجارية",
    description: "إدارة العلامات التجارية وربطها بالمنتجات.",
    section: "catalog",
    icon: "badge-check",
    status: "ui-first",
  },
  {
    id: "inventory",
    path: "/merchant/inventory",
    label: "المخزون",
    description: "عرض أرصدة المخزون وحركاته؛ لن تُعرض أرصدة وهمية قبل توفر مصدر بيانات.",
    section: "operations",
    icon: "warehouse",
    status: "ui-first",
  },
  {
    id: "inventory-adjustments",
    path: "/merchant/inventory/adjustments",
    label: "تسويات المخزون",
    description: "تسجيل ومراجعة تسويات الكميات بعد توفير عمليات المخزون في API.",
    section: "operations",
    icon: "clipboard-list",
    status: "ui-first",
    parentId: "inventory",
  },
  {
    id: "customers",
    path: "/merchant/customers",
    label: "العملاء",
    description: "ملفات العملاء وسجل التعاملات عند توفر نموذج العملاء.",
    section: "customers",
    icon: "users",
    status: "ui-first",
  },
  {
    id: "coupons",
    path: "/merchant/marketing/coupons",
    label: "الكوبونات",
    description: "إنشاء وإدارة أكواد الخصم بعد تحديد قواعد الخصومات في API.",
    section: "marketing",
    icon: "ticket-percent",
    status: "ui-first",
  },
  {
    id: "campaigns",
    path: "/merchant/marketing/campaigns",
    label: "الحملات التسويقية",
    description: "مساحة تخطيط الحملات وقياس نتائجها عند توفر مصادر القياس.",
    section: "marketing",
    icon: "megaphone",
    status: "ui-first",
  },
  {
    id: "setup",
    path: "/merchant/setup",
    label: "إعداد المتجر",
    description: "إكمال بيانات المتجر ونشاطه وهويته وقالب العرض ووسائل التواصل والتوصيل والنشر.",
    section: "store",
    icon: "store",
    status: "existing",
  },
  {
    id: "store-design",
    path: "/merchant/store/design",
    label: "تصميم المتجر",
    description: "واجهة مستقلة لتخصيص مظهر المتجر بعد فصلها عن خطوات الإعداد الحالية.",
    section: "store",
    icon: "palette",
    status: "ui-first",
  },
  {
    id: "store-templates",
    path: "/merchant/store/templates",
    label: "القوالب",
    description: "استعراض وإدارة القوالب المتاحة بحسب النشاط التجاري.",
    section: "store",
    icon: "panels-top-left",
    status: "ui-first",
  },
  {
    id: "preview",
    path: "/merchant/preview",
    label: "معاينة المتجر",
    description: "معاينة المتجر باستخدام آخر إعدادات محفوظة.",
    section: "store",
    icon: "eye",
    status: "existing",
  },
  {
    id: "store-domains",
    path: "/merchant/store/domains",
    label: "النطاقات",
    description: "إدارة نطاق المتجر وربطه والتحقق من إعداداته.",
    section: "store",
    icon: "globe",
    status: "ui-first",
  },
  {
    id: "shipping",
    path: "/merchant/shipping",
    label: "الشحن والتوصيل",
    description: "عرض وإضافة مناطق التوصيل ورسومها ومددها عبر واجهات المتجر الحالية.",
    section: "operations",
    icon: "truck",
    status: "existing",
  },
  {
    id: "contact-methods",
    path: "/merchant/settings/contact",
    label: "وسائل التواصل",
    description: "عرض وإضافة قنوات التواصل عبر واجهات المتجر الحالية.",
    section: "settings",
    icon: "messages-square",
    status: "existing",
  },
  {
    id: "team",
    path: "/merchant/team",
    label: "الموظفون",
    description: "إدارة أعضاء فريق المتجر ودعوات الانضمام.",
    section: "team",
    icon: "user-round-plus",
    status: "ui-first",
  },
  {
    id: "roles",
    path: "/merchant/team/roles",
    label: "الأدوار والصلاحيات",
    description: "تعريف الأدوار ونطاق الصلاحيات على مستوى المتجر.",
    section: "team",
    icon: "shield-check",
    status: "ui-first",
  },
  {
    id: "analytics",
    path: "/merchant/analytics",
    label: "نظرة عامة على الأداء",
    description: "مؤشرات وتقارير مبنية حصراً على بيانات فعلية متاحة.",
    section: "insights",
    icon: "chart-no-axes-combined",
    status: "ui-first",
  },
  {
    id: "sales-reports",
    path: "/merchant/analytics/sales",
    label: "تقارير المبيعات",
    description: "تحليل المبيعات والإيرادات بعد توفر بيانات مالية مكتملة.",
    section: "insights",
    icon: "chart-column",
    status: "ui-first",
    parentId: "analytics",
  },
  {
    id: "product-reports",
    path: "/merchant/analytics/products",
    label: "تقارير المنتجات",
    description: "تحليل أداء المنتجات بعد توفر بيانات الطلبات وعناصرها.",
    section: "insights",
    icon: "chart-bar",
    status: "ui-first",
    parentId: "analytics",
  },
  {
    id: "notifications",
    path: "/merchant/notifications",
    label: "الإشعارات",
    description: "مركز إشعارات المتجر والتنبيهات التشغيلية.",
    section: "settings",
    icon: "bell",
    status: "ui-first",
  },
  {
    id: "activity-log",
    path: "/merchant/activity",
    label: "سجل العمليات",
    description: "سجل تدقيق أنشطة المستخدمين والتغييرات.",
    section: "settings",
    icon: "history",
    status: "ui-first",
  },
  {
    id: "store-settings",
    path: "/merchant/settings",
    label: "إعدادات المتجر",
    description: "مركز إعدادات الحساب والمتجر والتفضيلات العامة.",
    section: "settings",
    icon: "settings",
    status: "ui-first",
  },
  {
    id: "seo",
    path: "/merchant/settings/seo",
    label: "تحسين محركات البحث",
    description: "إعداد بيانات SEO للصفحات والمنتجات.",
    section: "settings",
    icon: "search",
    status: "ui-first",
  },
  {
    id: "checkout-settings",
    path: "/merchant/settings/checkout",
    label: "إعدادات إتمام الطلب",
    description: "تجربة إتمام الطلب وبيانات العميل؛ لا تمثل إدارة مزودي الدفع.",
    section: "settings",
    icon: "shopping-cart",
    status: "ui-first",
  },
];

const normalizePath = (pathname: string) => {
  const withoutQuery = pathname.split("?")[0].split("#")[0];
  if (withoutQuery.length > 1 && withoutQuery.endsWith("/")) {
    return withoutQuery.slice(0, -1);
  }
  return withoutQuery || "/";
};

const toPattern = (path: string) =>
  new RegExp("^" + path.replace(/[.*+?^${}()|[\]\\]/g, "\\$&").replace(/:[^/]+/g, "[^/]+") + "/?$");

export function resolveMerchantRoute(pathname: string): MerchantRouteDefinition | undefined {
  const normalized = normalizePath(pathname);
  return MERCHANT_ROUTES.find(route => toPattern(route.path).test(normalized));
}

export function getMerchantRoute(id: string): MerchantRouteDefinition | undefined {
  return MERCHANT_ROUTES.find(route => route.id === id);
}

export function getMerchantNavigation() {
  return MERCHANT_ROUTE_SECTIONS.map(section => ({
    ...section,
    items: MERCHANT_ROUTES.filter(route =>
      route.section === section.id && route.navigation !== false
    ),
  })).filter(section => section.items.length > 0);
}
