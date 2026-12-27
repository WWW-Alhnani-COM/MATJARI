import { useCallback, useEffect, useMemo, useState } from "react";

type OrderStatus = 1 | 2 | 3 | 4 | 5;
type Order = { orderId: string; status: OrderStatus; merchantStatusId: string | null; createdAt: string; updatedAt: string };
type OrderHistory = { historyId: string; fromStatus: OrderStatus | null; toStatus: OrderStatus; merchantStatusId: string | null; actorUserId: string | null; occurredAt: string; note: string | null };
type MerchantStatus = { statusId: string; key: string; arabicLabel: string; englishLabel: string; phase: number; sortOrder: number; isActive: boolean; createdAt: string };
type OrderPage = { page: number; pageSize: number; items: Order[] };
const API = (import.meta.env.VITE_API_BASE_URL ?? "").replace(/\/$/, "");
const statusLabels: Record<number, string> = { 1: "قيد الانتظار", 2: "تم التأكيد", 3: "قيد التجهيز", 4: "تم الشحن", 5: "تم التسليم" };
const phaseLabels: Record<number, string> = statusLabels;
const nextStatus: Partial<Record<OrderStatus, OrderStatus>> = { 1: 2, 2: 3, 3: 4, 4: 5 };
const dateTime = (value: string) => {
  const date = new Date(value);
  return Number.isNaN(date.getTime())
    ? "—"
    : new Intl.DateTimeFormat("ar-YE", { dateStyle: "medium", timeStyle: "short" }).format(date);
};
const shortId = (value: string) => value.slice(0, 8).toUpperCase();

async function responseError(response: Response) {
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

export default function OrdersWorkspace({ storeId }: { storeId: string }) {
  const [orders, setOrders] = useState<Order[]>([]);
  const [page, setPage] = useState(1);
  const [hasNext, setHasNext] = useState(false);
  const [filter, setFilter] = useState("");
  const [orderSearch, setOrderSearch] = useState("");
  const [selected, setSelected] = useState<Order | null>(null);
  const [history, setHistory] = useState<OrderHistory[]>([]);
  const [statuses, setStatuses] = useState<MerchantStatus[]>([]);
  const [loading, setLoading] = useState(true);
  const [detailLoading, setDetailLoading] = useState(false);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState("");
  const [notice, setNotice] = useState("");
  const [note, setNote] = useState("");
  const [merchantStatusId, setMerchantStatusId] = useState("");
  const [showStatusManager, setShowStatusManager] = useState(false);
  const [editingStatusId, setEditingStatusId] = useState("");
  const [statusKey, setStatusKey] = useState("");
  const [arabicLabel, setArabicLabel] = useState("");
  const [englishLabel, setEnglishLabel] = useState("");
  const [phase, setPhase] = useState("1");
  const [sortOrder, setSortOrder] = useState("0");

  const base = API + "/api/v1/merchant/stores/" + storeId;
  const loadStatuses = useCallback(async () => {
    const response = await fetch(base + "/order-statuses/", { credentials: "include" });
    if (!response.ok) throw new Error(await responseError(response));
    setStatuses(await response.json());
  }, [base]);

  const loadOrders = useCallback(async (targetPage = 1, targetFilter = "") => {
    setLoading(true);
    setError("");
    try {
      const query = new URLSearchParams({ page: String(targetPage), pageSize: "20" });
      if (targetFilter) query.set("status", targetFilter);
      const response = await fetch(base + "/orders/?" + query.toString(), { credentials: "include" });
      if (!response.ok) throw new Error(await responseError(response));
      const data: OrderPage = await response.json();
      setOrders(data.items ?? []);
      setHasNext((data.items ?? []).length === data.pageSize);
      setPage(data.page);
    } catch (cause) {
      setError(cause instanceof Error ? cause.message : "تعذر تحميل الطلبات.");
    } finally {
      setLoading(false);
    }
  }, [base]);

  useEffect(() => {
    void Promise.all([loadOrders(1, ""), loadStatuses()]).catch(cause => setError(cause instanceof Error ? cause.message : "تعذر تحميل بيانات الطلبات."));
  }, [loadOrders, loadStatuses]);

  const openOrder = async (order: Order) => {
    setSelected(order);
    setHistory([]);
    setNote("");
    setMerchantStatusId("");
    setDetailLoading(true);
    setError("");
    try {
      const [detailResponse, historyResponse] = await Promise.all([
        fetch(base + "/orders/" + order.orderId, { credentials: "include" }),
        fetch(base + "/orders/" + order.orderId + "/history", { credentials: "include" })
      ]);
      if (!detailResponse.ok) throw new Error(await responseError(detailResponse));
      if (!historyResponse.ok) throw new Error(await responseError(historyResponse));
      const detail: Order = await detailResponse.json();
      setSelected(detail);
      setHistory(await historyResponse.json());
    } catch (cause) {
      setError(cause instanceof Error ? cause.message : "تعذر تحميل تفاصيل الطلب.");
    } finally {
      setDetailLoading(false);
    }
  };

  const transition = async () => {
    if (!selected) return;
    const target = nextStatus[selected.status];
    if (!target) return;
    setSaving(true);
    setError("");
    setNotice("");
    try {
      const response = await fetch(base + "/orders/" + selected.orderId + "/transitions", {
        method: "POST",
        credentials: "include",
        headers: await csrfHeaders(),
        body: JSON.stringify({
          status: target,
          merchantStatusId: merchantStatusId || null,
          requestKey: crypto.randomUUID(),
          note: note.trim() || null
        })
      });
      if (!response.ok) throw new Error(await responseError(response));
      setNotice("تم تحديث حالة الطلب بنجاح.");
      await Promise.all([openOrder({ ...selected, status: target }), loadOrders(page, filter)]);
    } catch (cause) {
      setError(cause instanceof Error ? cause.message : "تعذر تحديث حالة الطلب.");
    } finally {
      setSaving(false);
    }
  };

  const resetStatusForm = () => {
    setEditingStatusId("");
    setStatusKey("");
    setArabicLabel("");
    setEnglishLabel("");
    setPhase("1");
    setSortOrder(String(statuses.length));
  };
  const editStatus = (status: MerchantStatus) => {
    setEditingStatusId(status.statusId);
    setStatusKey(status.key);
    setArabicLabel(status.arabicLabel);
    setEnglishLabel(status.englishLabel);
    setPhase(String(status.phase));
    setSortOrder(String(status.sortOrder));
  };
  const saveStatus = async (event: React.FormEvent) => {
    event.preventDefault();
    setSaving(true);
    setError("");
    setNotice("");
    try {
      const headers = await csrfHeaders();
      const editing = Boolean(editingStatusId);
      const response = await fetch(base + "/order-statuses/" + (editing ? editingStatusId : ""), {
        method: editing ? "PUT" : "POST",
        credentials: "include",
        headers,
        body: JSON.stringify(editing
          ? { arabicLabel, englishLabel, sortOrder: Number(sortOrder) }
          : { key: statusKey, arabicLabel, englishLabel, phase: Number(phase), sortOrder: Number(sortOrder) })
      });
      if (!response.ok) throw new Error(await responseError(response));
      await loadStatuses();
      resetStatusForm();
      setNotice(editing ? "تم تحديث اسم الحالة وترتيبها." : "تمت إضافة الحالة المخصصة.");
    } catch (cause) {
      setError(cause instanceof Error ? cause.message : "تعذر حفظ الحالة المخصصة.");
    } finally {
      setSaving(false);
    }
  };
  const deactivateStatus = async (statusId: string) => {
    if (!window.confirm("هل تريد تعطيل هذه الحالة؟ لن تُحذف السجلات التاريخية.")) return;
    setSaving(true);
    setError("");
    try {
      const response = await fetch(base + "/order-statuses/" + statusId, {
        method: "DELETE", credentials: "include", headers: await csrfHeaders()
      });
      if (!response.ok) throw new Error(await responseError(response));
      await loadStatuses();
      setNotice("تم تعطيل الحالة.");
    } catch (cause) {
      setError(cause instanceof Error ? cause.message : "تعذر تعطيل الحالة.");
    } finally {
      setSaving(false);
    }
  };

  const availableCustomStatuses = useMemo(() => statuses.filter(item => item.isActive && item.phase === (selected ? nextStatus[selected.status] : undefined)), [statuses, selected]);
  const selectedNextStatus = selected ? nextStatus[selected.status] : undefined;
  const visibleOrders = useMemo(() => {
    const term = orderSearch.trim().toLowerCase();
    return term ? orders.filter(order => order.orderId.toLowerCase().includes(term)) : orders;
  }, [orders, orderSearch]);
  const pageStatusCounts = useMemo(() => ({
    pending: orders.filter(order => order.status === 1).length,
    processing: orders.filter(order => order.status === 2 || order.status === 3).length,
    completed: orders.filter(order => order.status === 4 || order.status === 5).length,
  }), [orders]);
  useEffect(() => {
    if (!selected) return;
    const closeOnEscape = (event: KeyboardEvent) => {
      if (event.key === "Escape" && !saving) { setSelected(null); setHistory([]); }
    };
    window.addEventListener("keydown", closeOnEscape);
    return () => window.removeEventListener("keydown", closeOnEscape);
  }, [selected, saving]);

  const closeDetails = () => { setSelected(null); setHistory([]); };
  const refresh = () => void Promise.all([loadOrders(1, filter), loadStatuses()]);

  return (
    <section className="space-y-6" aria-labelledby="orders-heading">
      <div className="flex flex-col justify-between gap-4 sm:flex-row sm:items-end">
        <div><span className="text-sm font-bold text-primary">إدارة التجارة</span><h2 id="orders-heading" className="mt-2 text-3xl font-black">طلبات المتجر</h2><p className="mt-2 text-sm leading-6 text-muted">تابع الطلبات وحدّث مراحلها وسجّل ملاحظاتك التشغيلية.</p></div>
        <div className="flex flex-wrap gap-2"><button type="button" onClick={refresh} disabled={loading || saving} className="rounded-xl border border-line bg-white px-4 py-2.5 text-sm font-bold hover:border-primary disabled:opacity-50">تحديث القائمة</button><button type="button" onClick={() => setShowStatusManager(value => !value)} className="rounded-xl bg-[#111111] px-4 py-2.5 text-sm font-bold text-white hover:bg-[#292929]">{showStatusManager ? "إخفاء إعداد الحالات" : "إعداد الحالات المخصصة"}</button></div>
      </div>

      {error && <div role="alert" className="rounded-xl border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-800">{error}</div>}
      {notice && <div role="status" className="rounded-xl border border-green-200 bg-green-50 px-4 py-3 text-sm text-green-800">{notice}</div>}

      <div className="grid gap-3 sm:grid-cols-3">
        {[{label:"قيد الانتظار",value:pageStatusCounts.pending,hint:"ضمن الصفحة المحملة"},{label:"قيد المعالجة",value:pageStatusCounts.processing,hint:"ضمن الصفحة المحملة"},{label:"تم الشحن أو التسليم",value:pageStatusCounts.completed,hint:"ضمن الصفحة المحملة"}].map(item=><article key={item.label} className="rounded-2xl border border-line bg-white p-4"><p className="text-xs font-bold text-muted">{item.label}</p><p className="mt-2 text-2xl font-black tabular-nums">{loading?"—":item.value}</p><p className="mt-1 text-[11px] text-muted">{item.hint} · ليست إجماليات المتجر</p></article>)}
      </div>

      {showStatusManager && <section className="grid gap-5 rounded-2xl border border-line bg-white p-5 lg:grid-cols-[minmax(0,1fr)_minmax(280px,.9fr)]" aria-label="إدارة الحالات المخصصة">
        <div><h3 className="text-lg font-black">الحالات المخصصة</h3><p className="mt-1 text-sm text-muted">تُربط كل حالة بمرحلة أساسية، ولا تغيّر قواعد الانتقال المعتمدة.</p>
          <div className="mt-4 space-y-2">{statuses.map(item => <article key={item.statusId} className="flex flex-wrap items-center justify-between gap-3 rounded-xl border border-line p-3">
            <div><p className="font-bold">{item.arabicLabel} <span className="text-xs font-normal text-muted">/ {item.englishLabel}</span></p><p className="mt-1 text-xs text-muted">{item.key} · {phaseLabels[item.phase] ?? "مرحلة غير معروفة"} · {item.isActive ? "نشطة" : "معطلة"}</p></div>
            {item.isActive && <div className="flex gap-2"><button type="button" onClick={() => editStatus(item)} className="rounded-lg border border-line px-3 py-2 text-xs font-bold">تعديل</button><button type="button" disabled={saving} onClick={() => void deactivateStatus(item.statusId)} className="rounded-lg border border-red-200 px-3 py-2 text-xs font-bold text-red-700 disabled:opacity-50">تعطيل</button></div>}
          </article>)}
          {statuses.length === 0 && <p className="rounded-xl bg-surface p-4 text-sm text-muted">لم تُضف حالات مخصصة بعد.</p>}</div>
        </div>
        <form onSubmit={saveStatus} className="space-y-3 rounded-xl bg-surface p-4">
          <h4 className="font-extrabold">{editingStatusId ? "تعديل الحالة" : "إضافة حالة جديدة"}</h4>
          {!editingStatusId && <label className="block text-xs font-bold">المعرّف البرمجي<input required pattern="[a-z][a-z0-9_]{1,47}" minLength={2} maxLength={48} value={statusKey} onChange={event => setStatusKey(event.target.value)} placeholder="ready_for_pickup" className="mt-1.5 w-full rounded-lg border border-line bg-white px-3 py-2.5 text-sm font-normal" /></label>}
          <label className="block text-xs font-bold">الاسم بالعربية<input required minLength={2} maxLength={80} value={arabicLabel} onChange={event => setArabicLabel(event.target.value)} className="mt-1.5 w-full rounded-lg border border-line bg-white px-3 py-2.5 text-sm font-normal" /></label>
          <label className="block text-xs font-bold">الاسم بالإنجليزية<input required minLength={2} maxLength={80} value={englishLabel} onChange={event => setEnglishLabel(event.target.value)} className="mt-1.5 w-full rounded-lg border border-line bg-white px-3 py-2.5 text-sm font-normal" /></label>
          {!editingStatusId && <label className="block text-xs font-bold">المرحلة الأساسية<select value={phase} onChange={event => setPhase(event.target.value)} className="mt-1.5 w-full rounded-lg border border-line bg-white px-3 py-2.5 text-sm font-normal">{[1,2,3,4,5].map(value => <option key={value} value={value}>{phaseLabels[value]}</option>)}</select></label>}
          <label className="block text-xs font-bold">ترتيب العرض<input type="number" min="0" value={sortOrder} onChange={event => setSortOrder(event.target.value)} className="mt-1.5 w-full rounded-lg border border-line bg-white px-3 py-2.5 text-sm font-normal" /></label>
          <div className="flex flex-wrap gap-2"><button type="submit" disabled={saving} className="rounded-lg bg-primary px-4 py-2.5 text-xs font-bold text-white disabled:opacity-50">{saving ? "جارٍ الحفظ…" : editingStatusId ? "حفظ التعديلات" : "إضافة الحالة"}</button>{editingStatusId && <button type="button" onClick={resetStatusForm} className="rounded-lg border border-line bg-white px-4 py-2.5 text-xs font-bold">إلغاء التعديل</button>}</div>
        </form>
      </section>}

      <div className="flex flex-col gap-4 rounded-2xl border border-line bg-white p-4 lg:flex-row lg:items-end lg:justify-between">
        <div><h3 className="font-black">كل الطلبات</h3><p className="mt-1 text-xs text-muted">تُعرض أحدث الطلبات أولاً. البحث يقتصر على الصفحة المحملة حالياً.</p></div>
        <div className="grid gap-3 sm:grid-cols-2">
          <label className="text-xs font-bold">البحث برقم الطلب<input type="search" value={orderSearch} onChange={event=>setOrderSearch(event.target.value)} placeholder="أدخل معرّف الطلب…" className="mt-1.5 w-full min-w-52 rounded-lg border border-line bg-white px-3 py-2.5 text-sm font-normal" /></label>
          <label className="text-xs font-bold">تصفية الحالة<select value={filter} onChange={event => { setFilter(event.target.value); void loadOrders(1, event.target.value); }} className="mt-1.5 w-full min-w-40 rounded-lg border border-line bg-white px-3 py-2.5 text-sm"><option value="">جميع الحالات</option>{Object.entries(statusLabels).map(([value,label]) => <option key={value} value={value}>{label}</option>)}</select></label>
        </div>
      </div>

      {loading ? <div role="status" className="rounded-2xl border border-line bg-white p-10 text-center text-sm text-muted">جارٍ تحميل الطلبات…</div> :
        visibleOrders.length === 0 ? <div className="rounded-2xl border border-dashed border-line bg-white p-12 text-center"><p className="text-lg font-black">{orders.length===0?"لا توجد طلبات في هذه الصفحة":"لا توجد نتائج مطابقة"}</p><p className="mt-2 text-sm text-muted">{orders.length===0?"ستظهر الطلبات الجديدة هنا عند استقبالها من متجرك.":"غيّر عبارة البحث أو أزل التصفية الحالية."}</p></div> :
        <div className="overflow-hidden rounded-2xl border border-line bg-white">
          <div className="hidden grid-cols-[1.1fr_1fr_1fr_1fr_auto] gap-4 border-b border-line bg-surface px-5 py-3 text-xs font-bold text-muted md:grid"><span>رقم الطلب</span><span>الحالة</span><span>تاريخ الإنشاء</span><span>آخر تحديث</span><span>التفاصيل</span></div>
          <div className="divide-y divide-line">{visibleOrders.map(order => <article key={order.orderId} className="grid gap-3 px-5 py-4 md:grid-cols-[1.1fr_1fr_1fr_1fr_auto] md:items-center md:gap-4">
            <div><span className="text-xs text-muted md:hidden">رقم الطلب</span><p dir="ltr" className="text-sm font-black">#{shortId(order.orderId)}</p></div>
            <div><span className="text-xs text-muted md:hidden">الحالة</span><p className="text-sm font-bold">{statusLabels[order.status] ?? "حالة غير معروفة"}</p></div>
            <div><span className="text-xs text-muted md:hidden">تاريخ الإنشاء</span><p className="text-sm text-muted">{dateTime(order.createdAt)}</p></div>
            <div><span className="text-xs text-muted md:hidden">آخر تحديث</span><p className="text-sm text-muted">{dateTime(order.updatedAt)}</p></div>
            <button type="button" onClick={() => void openOrder(order)} className="min-h-10 rounded-lg border border-line px-3 py-2 text-xs font-bold hover:border-primary hover:text-primary">عرض الطلب</button>
          </article>)}</div>
        </div>}

      <div className="flex items-center justify-between"><button type="button" disabled={page <= 1 || loading} onClick={() => void loadOrders(page - 1, filter)} className="rounded-lg border border-line bg-white px-4 py-2.5 text-sm font-bold disabled:opacity-40">السابق</button><span className="text-xs font-bold text-muted">صفحة {page}</span><button type="button" disabled={!hasNext || loading} onClick={() => void loadOrders(page + 1, filter)} className="rounded-lg border border-line bg-white px-4 py-2.5 text-sm font-bold disabled:opacity-40">التالي</button></div>

      {selected && <div className="fixed inset-0 z-[70] flex items-start justify-center overflow-y-auto bg-black/45 p-3 pt-8 sm:p-8" role="presentation" onMouseDown={event => { if (event.target === event.currentTarget) closeDetails(); }}>
        <section role="dialog" aria-modal="true" aria-labelledby="order-detail-heading" className="my-auto w-full max-w-2xl rounded-2xl bg-white p-5 shadow-2xl sm:p-7">
          <div className="flex items-start justify-between gap-3"><div><span className="text-xs font-bold text-primary">تفاصيل الطلب</span><h3 id="order-detail-heading" className="mt-1 text-2xl font-black">#{shortId(selected.orderId)}</h3></div><button type="button" onClick={closeDetails} aria-label="إغلاق التفاصيل" className="grid size-9 place-items-center rounded-lg border border-line text-lg">×</button></div>
          {detailLoading ? <p role="status" className="py-10 text-center text-sm text-muted">جارٍ تحميل التفاصيل وسجل الحالة…</p> : <>
            <div className="mt-4 rounded-xl border border-amber-200 bg-amber-50 px-4 py-3 text-xs leading-6 text-amber-900">عقد الطلب الحالي يعرض المعرّف والحالة والتواريخ وسجل انتقال الحالة فقط. بيانات العميل والعناصر والكميات والإجمالي والعنوان والشحن والدفع غير متاحة في هذا الربط بعد.</div>
            <div className="mt-5 grid gap-3 rounded-xl bg-surface p-4 sm:grid-cols-2"><div><p className="text-xs text-muted">الحالة الحالية</p><p className="mt-1 font-black">{statusLabels[selected.status] ?? "غير معروفة"}</p></div><div><p className="text-xs text-muted">تاريخ الإنشاء</p><p className="mt-1 text-sm font-bold">{dateTime(selected.createdAt)}</p></div><div><p className="text-xs text-muted">آخر تحديث</p><p className="mt-1 text-sm font-bold">{dateTime(selected.updatedAt)}</p></div><div><p className="text-xs text-muted">معرّف الطلب</p><p dir="ltr" className="mt-1 break-all text-xs font-semibold">{selected.orderId}</p></div></div>
            {selectedNextStatus && <div className="mt-5 rounded-xl border border-line p-4"><h4 className="font-black">تحديث حالة الطلب</h4><p className="mt-1 text-xs text-muted">الانتقال التالي المسموح: {statusLabels[selectedNextStatus]}</p>
              <label className="mt-3 block text-xs font-bold">الحالة التشغيلية المخصصة (اختياري)<select value={merchantStatusId} onChange={event => setMerchantStatusId(event.target.value)} className="mt-1.5 w-full rounded-lg border border-line bg-white px-3 py-2.5 text-sm"><option value="">استخدام المرحلة الأساسية فقط</option>{availableCustomStatuses.map(item => <option key={item.statusId} value={item.statusId}>{item.arabicLabel}</option>)}</select></label>
              <label className="mt-3 block text-xs font-bold">ملاحظة (اختيارية)<textarea value={note} onChange={event => setNote(event.target.value)} maxLength={500} rows={2} className="mt-1.5 w-full rounded-lg border border-line px-3 py-2.5 text-sm" placeholder="أضف سبباً أو ملاحظة للتحديث…" /></label>
              <button type="button" disabled={saving} onClick={() => void transition()} className="mt-3 rounded-lg bg-primary px-4 py-2.5 text-sm font-bold text-white disabled:opacity-50">{saving ? "جارٍ تحديث الحالة…" : "تأكيد الانتقال إلى " + statusLabels[selectedNextStatus]}</button>
            </div>}
            <div className="mt-6"><h4 className="font-black">السجل الزمني للحالة</h4><ol className="mt-4 space-y-3">{history.map(item => <li key={item.historyId} className="relative border-r-2 border-[#d11a32]/25 pb-3 pr-4 last:border-transparent"><span className="absolute -right-[5px] top-1 size-2 rounded-full bg-primary" /><p className="font-bold">{item.fromStatus ? statusLabels[item.fromStatus] + " ← " : ""}{statusLabels[item.toStatus] ?? "حالة غير معروفة"}</p><p className="mt-1 text-xs text-muted">{dateTime(item.occurredAt)}</p>{item.note && <p className="mt-2 rounded-lg bg-surface p-3 text-sm leading-6">{item.note}</p>}</li>)}
              {history.length === 0 && <li className="rounded-lg bg-surface p-3 text-sm text-muted">لا توجد أحداث مسجلة لهذا الطلب بعد.</li>}</ol></div>
          </>}
        </section>
      </div>}
    </section>
  );
}
