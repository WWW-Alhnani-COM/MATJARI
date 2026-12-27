import { useCallback, useEffect, useMemo, useState } from "react";

const API = (import.meta.env.VITE_API_BASE_URL ?? "").replace(/\/$/, "");

type Product = {
  productId: string;
  slug: string;
  name: string;
  description: string | null;
  price: number;
  compareAtPrice: number | null;
  currency: string;
  sku: string | null;
  attributes: Record<string, unknown>;
  status: "draft" | "active" | "archived" | string;
};

type Order = {
  orderId: string;
  status: number;
  createdAt: string;
  updatedAt: string;
};

type Props = {
  storeId: string;
  storeName: string;
  storeStatus: string;
  progressPercent: number;
  onNavigate: (view: "orders" | "products" | "product-create" | "setup" | "preview") => void;
};

async function apiError(response: Response) {
  const data = await response.json().catch(() => null);
  if (data?.errors) return Object.values(data.errors).flat().join(" ");
  return data?.error ?? data?.title ?? "تعذر إكمال العملية. حاول مرة أخرى.";
}

async function csrfHeaders() {
  const response = await fetch(API + "/api/v1/auth/csrf", { credentials: "include" });
  if (!response.ok) throw new Error("تعذر الحصول على رمز حماية الطلب.");
  const data = await response.json();
  return { "Content-Type": "application/json", "X-CSRF-TOKEN": data.requestToken as string };
}

const orderLabels: Record<number, string> = {
  1: "قيد الانتظار",
  2: "تم التأكيد",
  3: "قيد التجهيز",
  4: "تم الشحن",
  5: "تم التسليم",
};

const productStatusLabels: Record<string, string> = {
  active: "نشط",
  draft: "مسودة",
  archived: "مؤرشف",
};

const formatDate = (value: string) => {
  const date = new Date(value);
  return Number.isNaN(date.getTime())
    ? "—"
    : new Intl.DateTimeFormat("ar-YE", { dateStyle: "medium", timeStyle: "short" }).format(date);
};

const formatPrice = (value: number, currency: string) =>
  new Intl.NumberFormat("ar-YE", { style: "currency", currency, maximumFractionDigits: 2 }).format(value);

export function MerchantOverview({ storeId, storeName, storeStatus, progressPercent, onNavigate }: Props) {
  const [products, setProducts] = useState<Product[]>([]);
  const [orders, setOrders] = useState<Order[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  const refresh = useCallback(async () => {
    setLoading(true);
    setError("");
    try {
      const [productsResponse, ordersResponse] = await Promise.all([
        fetch(API + "/api/v1/merchant/stores/" + storeId + "/products", { credentials: "include" }),
        fetch(API + "/api/v1/merchant/stores/" + storeId + "/orders/?page=1&pageSize=5", { credentials: "include" }),
      ]);
      if (!productsResponse.ok) throw new Error(await apiError(productsResponse));
      if (!ordersResponse.ok) throw new Error(await apiError(ordersResponse));
      const productItems: Product[] = await productsResponse.json();
      const orderPage: { items?: Order[] } = await ordersResponse.json();
      setProducts(productItems);
      setOrders(orderPage.items ?? []);
    } catch (cause) {
      setError(cause instanceof Error ? cause.message : "تعذر تحميل ملخص المتجر.");
    } finally {
      setLoading(false);
    }
  }, [storeId]);

  useEffect(() => { void refresh(); }, [refresh]);

  const activeProducts = products.filter(item => item.status === "active").length;
  const pendingOrdersInLatestFive = orders.filter(item => item.status === 1).length;
  const safeProgressPercent = Number.isFinite(progressPercent) ? Math.max(0, Math.min(100, progressPercent)) : 0;

  return (
    <section className="space-y-6" aria-labelledby="merchant-overview-title">
      <div className="flex flex-wrap items-start justify-between gap-4">
        <div>
          <p className="text-sm font-bold text-primary">نظرة عامة</p>
          <h2 id="merchant-overview-title" className="mt-1 text-3xl font-black">مرحباً بك في {storeName}</h2>
          <p className="mt-2 text-sm text-muted">ملخص تشغيلي مبني على البيانات المحفوظة في متجرك.</p>
        </div>
        <button type="button" onClick={() => void refresh()} disabled={loading} className="rounded-xl border border-line bg-white px-4 py-2.5 text-sm font-bold disabled:opacity-50">
          {loading ? "جارٍ التحديث…" : "تحديث البيانات"}
        </button>
      </div>

      {error && <div role="alert" className="rounded-xl border border-red-200 bg-red-50 p-4 text-sm text-red-800">{error}</div>}

      <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-5">
        <article className="rounded-2xl border border-line bg-white p-5">
          <p className="text-xs font-bold text-muted">إجمالي المنتجات</p>
          <p className="mt-3 text-3xl font-black tabular-nums">{loading ? "—" : products.length}</p>
          <button type="button" onClick={() => onNavigate("products")} className="mt-3 text-xs font-bold text-primary">إدارة المنتجات ←</button>
        </article>
        <article className="rounded-2xl border border-line bg-white p-5">
          <p className="text-xs font-bold text-muted">المنتجات النشطة</p>
          <p className="mt-3 text-3xl font-black tabular-nums">{loading ? "—" : activeProducts}</p>
          <p className="mt-3 text-xs text-muted">من قائمة المنتجات المحفوظة</p>
        </article>
        <article className="rounded-2xl border border-line bg-white p-5">
          <p className="text-xs font-bold text-muted">جاهزية الإعداد</p>
          <p className="mt-3 text-3xl font-black tabular-nums">{safeProgressPercent}%</p>
          <div className="mt-3 h-2 overflow-hidden rounded-full bg-surface"><div className="h-full rounded-full bg-primary" style={{ width: safeProgressPercent + "%" }} /></div>
          <button type="button" onClick={() => onNavigate("setup")} className="mt-3 text-xs font-bold text-primary">متابعة الإعداد ←</button>
        </article>
        <article className="rounded-2xl border border-line bg-white p-5">
          <p className="text-xs font-bold text-muted">طلبات بانتظار التأكيد</p>
          <p className="mt-3 text-3xl font-black tabular-nums">{loading ? "—" : pendingOrdersInLatestFive}</p>
          <p className="mt-3 text-xs text-muted">ضمن آخر خمسة طلبات محمّلة فقط</p>
        </article>
        <article className="rounded-2xl border border-line bg-white p-5">
          <p className="text-xs font-bold text-muted">حالة المتجر</p>
          <p className="mt-3 text-xl font-black">{storeStatus === "active" ? "منشور" : "مسودة"}</p>
          <button type="button" onClick={() => onNavigate("preview")} className="mt-3 text-xs font-bold text-primary">معاينة المتجر ←</button>
        </article>
      </div>

      <div className="grid gap-5 xl:grid-cols-[minmax(0,1.35fr)_minmax(280px,.65fr)]">
        <section className="overflow-hidden rounded-2xl border border-line bg-white">
          <div className="flex items-center justify-between gap-3 border-b border-line p-5">
            <div><h3 className="font-black">أحدث الطلبات</h3><p className="mt-1 text-xs text-muted">آخر خمسة طلبات أعادتها واجهة الطلبات.</p></div>
            <button type="button" onClick={() => onNavigate("orders")} className="text-xs font-bold text-primary">عرض كل الطلبات</button>
          </div>
          {loading ? <p role="status" className="p-8 text-center text-sm text-muted">جارٍ تحميل الطلبات…</p> :
            orders.length === 0 ? <div className="p-10 text-center"><p className="font-bold">لا توجد طلبات حتى الآن</p><p className="mt-2 text-sm text-muted">ستظهر الطلبات الجديدة هنا عند استقبالها.</p></div> :
            <div className="divide-y divide-line">{orders.map(order => <div key={order.orderId} className="flex flex-wrap items-center justify-between gap-3 px-5 py-4">
              <div><p dir="ltr" className="text-sm font-black">#{order.orderId.slice(0, 8).toUpperCase()}</p><p className="mt-1 text-xs text-muted">{formatDate(order.createdAt)}</p></div>
              <span className="rounded-full bg-surface px-3 py-1.5 text-xs font-bold">{orderLabels[order.status] ?? "حالة غير معروفة"}</span>
            </div>)}</div>}
        </section>

        <section className="rounded-2xl border border-line bg-white p-5">
          <h3 className="font-black">إجراءات سريعة</h3>
          <p className="mt-1 text-xs text-muted">انتقل مباشرة إلى المهام اليومية.</p>
          <div className="mt-4 grid gap-2">
            <button type="button" onClick={() => onNavigate("product-create")} className="flex items-center justify-between rounded-xl border border-line p-4 text-sm font-bold hover:border-primary"><span>إضافة منتج جديد</span><span className="text-primary">＋</span></button>
            <button type="button" onClick={() => onNavigate("orders")} className="flex items-center justify-between rounded-xl border border-line p-4 text-sm font-bold hover:border-primary"><span>متابعة الطلبات</span><span className="text-primary">←</span></button>
            <button type="button" onClick={() => onNavigate("setup")} className="flex items-center justify-between rounded-xl border border-line p-4 text-sm font-bold hover:border-primary"><span>إعداد بيانات المتجر</span><span className="text-primary">←</span></button>
          </div>
        </section>
      </div>
    </section>
  );
}

export function MerchantProductsWorkspace({ storeId, onNavigate, onOpenProduct }: { storeId: string; onNavigate?: (view: string) => void; onOpenProduct?: (productId: string) => void }) {
  const [products, setProducts] = useState<Product[]>([]);
  const [filter, setFilter] = useState("all");
  const [search, setSearch] = useState("");
  const [attributesText, setAttributesText] = useState("{}");
  const [attributesError, setAttributesError] = useState("");
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState("");
  const [notice, setNotice] = useState("");
  const [editingId, setEditingId] = useState("");
  const [name, setName] = useState("");
  const [slug, setSlug] = useState("");
  const [description, setDescription] = useState("");
  const [price, setPrice] = useState("");
  const [compareAtPrice, setCompareAtPrice] = useState("");
  const [sku, setSku] = useState("");
  const [status, setStatus] = useState<"draft" | "active">("draft");
  const [showForm, setShowForm] = useState(false);

  const base = API + "/api/v1/merchant/stores/" + storeId + "/products";

  const refresh = useCallback(async () => {
    setLoading(true);
    setError("");
    try {
      const response = await fetch(base, { credentials: "include" });
      if (!response.ok) throw new Error(await apiError(response));
      setProducts(await response.json());
    } catch (cause) {
      setError(cause instanceof Error ? cause.message : "تعذر تحميل المنتجات.");
    } finally {
      setLoading(false);
    }
  }, [base]);

  useEffect(() => { void refresh(); }, [refresh]);

  const filtered = useMemo(
    () => {
      const byStatus = filter === "all" ? products : products.filter(item => item.status === filter);
      const term = search.trim().toLocaleLowerCase("ar");
      if (!term) return byStatus;
      return byStatus.filter(item =>
        item.name.toLocaleLowerCase("ar").includes(term) ||
        item.slug.toLocaleLowerCase("en").includes(term) ||
        (item.sku ?? "").toLocaleLowerCase("en").includes(term)
      );
    },
    [filter, products, search]
  );

  const resetForm = () => {
    setEditingId("");
    setName("");
    setSlug("");
    setDescription("");
    setPrice("");
    setCompareAtPrice("");
    setSku("");
    setStatus("draft");
    setAttributesText("{}");
    setAttributesError("");
    setShowForm(false);
  };

  const editProduct = (product: Product) => {
    setEditingId(product.productId);
    setName(product.name);
    setSlug(product.slug);
    setDescription(product.description ?? "");
    setPrice(String(product.price));
    setCompareAtPrice(product.compareAtPrice == null ? "" : String(product.compareAtPrice));
    setSku(product.sku ?? "");
    setStatus(product.status === "active" ? "active" : "draft");
    setAttributesText(JSON.stringify(product.attributes ?? {}, null, 2));
    setAttributesError("");
    setShowForm(true);
    setError("");
    setNotice("");
  };

  const saveProduct = async (event: React.FormEvent) => {
    event.preventDefault();
    let parsedAttributes: Record<string, unknown>;
    try {
      const parsed: unknown = JSON.parse(attributesText);
      if (!parsed || Array.isArray(parsed) || typeof parsed !== "object") throw new Error("invalid attributes");
      parsedAttributes = parsed as Record<string, unknown>;
    } catch {
      setAttributesError('صيغة الخصائص غير صحيحة. أدخل كائن JSON صالحاً مثل { "color": "black" }.');
      return;
    }
    setAttributesError("");
    setSaving(true);
    setError("");
    setNotice("");
    try {
      const payload = {
        slug: slug.trim(),
        name: name.trim(),
        description: description.trim() || null,
        price: Number(price),
        compareAtPrice: compareAtPrice === "" ? null : Number(compareAtPrice),
        currency: "YER",
        sku: sku.trim() || null,
        attributes: parsedAttributes,
      };
      const response = await fetch(editingId ? base + "/" + editingId : base, {
        method: editingId ? "PUT" : "POST",
        credentials: "include",
        headers: await csrfHeaders(),
        body: JSON.stringify(editingId ? payload : { ...payload, status }),
      });
      if (!response.ok) throw new Error(await apiError(response));
      await refresh();
      setNotice(editingId ? "تم تحديث بيانات المنتج." : "تم إضافة المنتج.");
      resetForm();
    } catch (cause) {
      setError(cause instanceof Error ? cause.message : "تعذر حفظ المنتج.");
    } finally {
      setSaving(false);
    }
  };

  const changeStatus = async (product: Product, action: "activate" | "archive") => {
    if (action === "archive" && !window.confirm("هل تريد أرشفة هذا المنتج؟")) return;
    setSaving(true);
    setError("");
    setNotice("");
    try {
      const response = await fetch(base + "/" + product.productId + "/" + action, {
        method: "POST",
        credentials: "include",
        headers: await csrfHeaders(),
      });
      if (!response.ok) throw new Error(await apiError(response));
      await refresh();
      setNotice(action === "activate" ? "تم تفعيل المنتج." : "تمت أرشفة المنتج.");
    } catch (cause) {
      setError(cause instanceof Error ? cause.message : "تعذر تحديث حالة المنتج.");
    } finally {
      setSaving(false);
    }
  };

  const counts = {
    all: products.length,
    active: products.filter(item => item.status === "active").length,
    draft: products.filter(item => item.status === "draft").length,
    archived: products.filter(item => item.status === "archived").length,
  };

  return (
    <section className="space-y-5" aria-labelledby="merchant-products-title">
      <div className="flex flex-wrap items-start justify-between gap-4">
        <div><p className="text-sm font-bold text-primary">كتالوج المتجر</p><h2 id="merchant-products-title" className="mt-1 text-3xl font-black">المنتجات</h2><p className="mt-2 text-sm text-muted">إضافة المنتجات وتحديثها وإدارة حالتها.</p></div>
        <div className="flex gap-2">
          <button type="button" onClick={() => void refresh()} disabled={loading || saving} className="rounded-xl border border-line bg-white px-4 py-2.5 text-sm font-bold disabled:opacity-50">تحديث</button>
          <button type="button" onClick={() => onNavigate?.("product-create")} className="rounded-xl border border-line bg-white px-4 py-2.5 text-sm font-bold">المحرر التفصيلي</button><button type="button" onClick={() => { resetForm(); setShowForm(true); }} className="rounded-xl bg-primary px-4 py-2.5 text-sm font-bold text-white">إضافة سريعة</button>
        </div>
      </div>

      {error && <div role="alert" className="rounded-xl border border-red-200 bg-red-50 p-4 text-sm text-red-800">{error}</div>}
      {notice && <div role="status" className="rounded-xl border border-green-200 bg-green-50 p-4 text-sm text-green-800">{notice}</div>}

      <div className="grid grid-cols-2 gap-3 lg:grid-cols-4">
        {(["all", "active", "draft", "archived"] as const).map(key => <button key={key} type="button" onClick={() => setFilter(key)} className={"rounded-xl border p-4 text-right " + (filter === key ? "border-primary bg-[#fff5f6]" : "border-line bg-white")}>
          <span className="block text-xs font-bold text-muted">{key === "all" ? "كل المنتجات" : productStatusLabels[key]}</span>
          <strong className="mt-2 block text-2xl tabular-nums">{counts[key]}</strong>
        </button>)}
      </div>

      {showForm && <form onSubmit={saveProduct} className="space-y-4 rounded-2xl border border-line bg-white p-5 sm:p-6">
        <div className="flex items-center justify-between gap-3"><h3 className="text-lg font-black">{editingId ? "تعديل المنتج" : "إضافة منتج جديد"}</h3><button type="button" onClick={resetForm} className="rounded-lg border border-line px-3 py-2 text-xs font-bold">إغلاق</button></div>
        <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-3">
          <label className="text-xs font-bold">اسم المنتج<input required minLength={2} maxLength={160} value={name} onChange={event => setName(event.target.value)} className="mt-2 w-full rounded-xl border border-line px-3 py-3 text-sm font-normal" /></label>
          <label className="text-xs font-bold">الرابط المختصر<input required minLength={2} maxLength={120} dir="ltr" value={slug} onChange={event => setSlug(event.target.value.toLowerCase().replace(/[^a-z0-9-]/g, "-").replace(/--+/g, "-").replace(/^-+|-+$/g, ""))} className="mt-2 w-full rounded-xl border border-line px-3 py-3 text-sm font-normal" placeholder="product-name" /></label>
          <label className="text-xs font-bold">السعر (YER)<input required type="number" min="0" step="0.01" value={price} onChange={event => setPrice(event.target.value)} className="mt-2 w-full rounded-xl border border-line px-3 py-3 text-sm font-normal" /></label>
          <label className="text-xs font-bold">السعر قبل الخصم (اختياري)<input type="number" min="0" step="0.01" value={compareAtPrice} onChange={event => setCompareAtPrice(event.target.value)} className="mt-2 w-full rounded-xl border border-line px-3 py-3 text-sm font-normal" /></label>
          <label className="text-xs font-bold">رمز SKU (اختياري)<input maxLength={80} dir="ltr" value={sku} onChange={event => setSku(event.target.value)} className="mt-2 w-full rounded-xl border border-line px-3 py-3 text-sm font-normal" /></label>
          {!editingId && <label className="text-xs font-bold">حالة المنتج<select value={status} onChange={event => setStatus(event.target.value as "draft" | "active")} className="mt-2 w-full rounded-xl border border-line bg-white px-3 py-3 text-sm font-normal"><option value="draft">مسودة</option><option value="active">نشط</option></select></label>}
          <label className="text-xs font-bold sm:col-span-2 xl:col-span-3">وصف المنتج<textarea rows={3} maxLength={2000} value={description} onChange={event => setDescription(event.target.value)} className="mt-2 w-full rounded-xl border border-line px-3 py-3 text-sm font-normal" /></label>
          <label className="text-xs font-bold sm:col-span-2 xl:col-span-3">خصائص المنتج (JSON)<textarea dir="ltr" rows={5} spellCheck={false} value={attributesText} onChange={event => { setAttributesText(event.target.value); setAttributesError(""); }} className="mt-2 w-full rounded-xl border border-line px-3 py-3 font-mono text-xs font-normal" placeholder={'{\n  "color": "black",\n  "size": "large"\n}'} /><span className="mt-1 block text-[11px] font-normal text-muted">تُحفظ ضمن حقل الخصائص الحالي. لا تتوفر بعد واجهة مرئية للمتغيرات أو المخزون.</span>{attributesError && <span role="alert" className="mt-1 block text-xs text-red-700">{attributesError}</span>}</label>
        </div>
        <div className="flex flex-wrap gap-2"><button type="submit" disabled={saving || name.trim().length < 2 || slug.trim().length < 2 || price === "" || !Number.isFinite(Number(price)) || Number(price) < 0} className="rounded-xl bg-primary px-5 py-3 text-sm font-bold text-white disabled:opacity-50">{saving ? "جارٍ الحفظ…" : editingId ? "حفظ التعديلات" : "حفظ المنتج"}</button><button type="button" onClick={resetForm} className="rounded-xl border border-line px-5 py-3 text-sm font-bold">إلغاء</button></div>
      </form>}

      <div className="overflow-hidden rounded-2xl border border-line bg-white">
        <div className="flex flex-wrap items-center justify-between gap-3 border-b border-line p-5"><div><h3 className="font-black">قائمة المنتجات</h3><p className="mt-1 text-xs text-muted">{filtered.length} نتيجة في العرض الحالي</p></div><span className="text-xs text-muted">العملة المعروضة من سجل كل منتج</span></div>
        <div className="border-b border-line p-4"><label className="block max-w-xl text-xs font-bold">البحث في المنتجات<input type="search" value={search} onChange={event => setSearch(event.target.value)} placeholder="ابحث بالاسم أو الرابط أو SKU…" className="mt-2 w-full rounded-xl border border-line bg-white px-4 py-3 text-sm font-normal" /></label></div>
        {loading ? <p role="status" className="p-10 text-center text-sm text-muted">جارٍ تحميل المنتجات…</p> :
          filtered.length === 0 ? <div className="p-12 text-center"><p className="font-black">لا توجد منتجات في هذا التصنيف</p><p className="mt-2 text-sm text-muted">يمكنك إضافة منتج جديد ليظهر هنا.</p></div> :
          <div className="divide-y divide-line">{filtered.map(product => <article key={product.productId} className="flex flex-wrap items-center justify-between gap-4 p-5">
            <div className="min-w-0 flex-1"><div className="flex flex-wrap items-center gap-2"><h4 className="font-black">{product.name}</h4><span className="rounded-full bg-surface px-2.5 py-1 text-[11px] font-bold">{productStatusLabels[product.status] ?? product.status}</span></div><p dir="ltr" className="mt-1 text-right text-xs text-muted">{product.slug}{product.sku ? " · SKU: " + product.sku : ""}</p><p className="mt-2 text-sm font-black text-primary">{formatPrice(product.price, product.currency)}</p></div>
            <div className="flex flex-wrap gap-2"><button type="button" onClick={() => onOpenProduct?.(product.productId)} className="rounded-lg border border-primary px-3 py-2 text-xs font-bold text-primary">التفاصيل</button><button type="button" onClick={() => editProduct(product)} disabled={saving || product.status === "archived"} className="rounded-lg border border-line px-3 py-2 text-xs font-bold disabled:opacity-40">تعديل سريع</button>{product.status === "draft" && <button type="button" onClick={() => void changeStatus(product, "activate")} disabled={saving} className="rounded-lg border border-green-200 px-3 py-2 text-xs font-bold text-green-700 disabled:opacity-40">تفعيل</button>}{product.status === "active" && <button type="button" onClick={() => void changeStatus(product, "archive")} disabled={saving} className="rounded-lg border border-red-200 px-3 py-2 text-xs font-bold text-red-700 disabled:opacity-40">أرشفة</button>}</div>
          </article>)}</div>}
      </div>
    </section>
  );
}
