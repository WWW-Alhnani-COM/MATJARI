import { useState } from "react";
import type { FormEvent } from "react";
import type { MerchantRouteDefinition } from "./MerchantRoutes";

type ContactMethod = { contactMethodId: string; methodType: string; label: string; value: string; isPrimary: boolean; isActive: boolean };
type DeliveryRegion = { deliveryRegionId: string; regionKey: string; name: string; fee: number; currency: string; minDays: number; maxDays: number; isActive: boolean };
type Props = { route: MerchantRouteDefinition; storeId: string; contactMethods: ContactMethod[]; deliveryRegions: DeliveryRegion[]; onRefresh: () => Promise<void> };

const API = (import.meta.env.VITE_API_BASE_URL ?? "").replace(/\/$/, "");
const methodLabels: Record<string, string> = { whatsapp: "واتساب", phone: "هاتف", email: "البريد الإلكتروني", instagram: "Instagram", facebook: "Facebook", tiktok: "TikTok", snapchat: "Snapchat", telegram: "Telegram", website: "موقع إلكتروني", x: "X" };

async function csrfHeaders() {
  const response = await fetch(`${API}/api/v1/auth/csrf`, { credentials: "include" });
  if (!response.ok) throw new Error("تعذر الحصول على رمز حماية الطلب.");
  const data = await response.json();
  return { "Content-Type": "application/json", "X-CSRF-TOKEN": data.requestToken as string };
}
async function responseError(response: Response) {
  const data = await response.json().catch(() => null);
  if (data?.errors) return Object.values(data.errors).flat().join(" ");
  return data?.error ?? data?.title ?? "تعذر إكمال العملية.";
}

export default function MerchantShippingContactWorkspace({ route, storeId, contactMethods, deliveryRegions, onRefresh }: Props) {
  const isShipping = route.id === "shipping";
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");
  const [notice, setNotice] = useState("");
  const [methodType, setMethodType] = useState("whatsapp");
  const [methodLabel, setMethodLabel] = useState("واتساب");
  const [methodValue, setMethodValue] = useState("");
  const [regionName, setRegionName] = useState("");
  const [regionKey, setRegionKey] = useState("");
  const [fee, setFee] = useState("");
  const [minDays, setMinDays] = useState("1");
  const [maxDays, setMaxDays] = useState("3");

  const saveContact = async (event: FormEvent) => {
    event.preventDefault();
    setBusy(true); setError(""); setNotice("");
    try {
      const response = await fetch(`${API}/api/v1/merchant/stores/${storeId}/contact-methods`, {
        method: "POST", credentials: "include", headers: await csrfHeaders(),
        body: JSON.stringify({ methodType, label: methodLabel.trim(), value: methodValue.trim(), sortOrder: contactMethods.length, isPrimary: contactMethods.filter(item => item.isActive).length === 0 }),
      });
      if (!response.ok) throw new Error(await responseError(response));
      setMethodValue("");
      setNotice("تم حفظ وسيلة التواصل بنجاح.");
      try {
        await onRefresh();
      } catch {
        setError("تم الحفظ، لكن تعذر تحديث القائمة المعروضة. أعد تحميل الصفحة للتحقق من أحدث البيانات.");
      }
    } catch (cause) { setError(cause instanceof Error ? cause.message : "تعذر حفظ وسيلة التواصل."); }
    finally { setBusy(false); }
  };

  const saveRegion = async (event: FormEvent) => {
    event.preventDefault();
    setBusy(true); setError(""); setNotice("");
    try {
      const response = await fetch(`${API}/api/v1/merchant/stores/${storeId}/delivery-regions`, {
        method: "POST", credentials: "include", headers: await csrfHeaders(),
        body: JSON.stringify({ regionKey: regionKey.trim(), name: regionName.trim(), fee: Number(fee), currency: "YER", minDays: Number(minDays), maxDays: Number(maxDays) }),
      });
      if (!response.ok) throw new Error(await responseError(response));
      setRegionName(""); setRegionKey(""); setFee("");
      setNotice("تم حفظ منطقة التوصيل بنجاح.");
      try {
        await onRefresh();
      } catch {
        setError("تم الحفظ، لكن تعذر تحديث القائمة المعروضة. أعد تحميل الصفحة للتحقق من أحدث البيانات.");
      }
    } catch (cause) { setError(cause instanceof Error ? cause.message : "تعذر حفظ منطقة التوصيل."); }
    finally { setBusy(false); }
  };

  return (
    <section className="space-y-6" aria-labelledby="shipping-contact-title">
      <header>
        <p className="text-sm font-bold text-primary">إعدادات المتجر / {route.label}</p>
        <h1 id="shipping-contact-title" className="mt-1 text-3xl font-black">{isShipping ? "الشحن والتوصيل" : "وسائل التواصل"}</h1>
        <p className="mt-2 max-w-3xl text-sm leading-7 text-muted">{isShipping ? "أضف مناطق التوصيل ورسومها ومدد التسليم المتوقعة، وتابع المناطق المسجلة فعلياً." : "أدر قنوات التواصل التي يستطيع العملاء استخدامها للوصول إلى متجرك."}</p>
      </header>
      {error && <div role="alert" className="rounded-xl border border-red-200 bg-red-50 p-4 text-sm text-red-800">{error}</div>}
      {notice && <div role="status" className="rounded-xl border border-green-200 bg-green-50 p-4 text-sm text-green-800">{notice}</div>}
      <div className="grid gap-4 sm:grid-cols-3">
        <article className="rounded-2xl border border-line bg-white p-5"><p className="text-xs font-bold text-muted">{isShipping ? "مناطق التوصيل المسجلة" : "وسائل التواصل المسجلة"}</p><p className="mt-2 text-3xl font-black tabular-nums">{isShipping ? deliveryRegions.length : contactMethods.length}</p></article>
        <article className="rounded-2xl border border-line bg-white p-5"><p className="text-xs font-bold text-muted">النشطة</p><p className="mt-2 text-3xl font-black tabular-nums">{isShipping ? deliveryRegions.filter(item => item.isActive).length : contactMethods.filter(item => item.isActive).length}</p></article>
        <article className="rounded-2xl border border-line bg-white p-5"><p className="text-xs font-bold text-muted">{isShipping ? "العملة المعتمدة في نموذج الإضافة" : "القناة الرئيسية"}</p><p className="mt-2 text-xl font-black">{isShipping ? "YER" : contactMethods.find(item => item.isPrimary && item.isActive)?.label ?? "غير محددة"}</p></article>
      </div>

      {isShipping ? (
        <div className="grid gap-5 xl:grid-cols-[minmax(0,1fr)_minmax(320px,0.85fr)]">
          <form onSubmit={saveRegion} className="space-y-4 rounded-2xl border border-line bg-white p-5">
            <div><h2 className="text-lg font-black">إضافة منطقة توصيل</h2><p className="mt-1 text-xs leading-5 text-muted">يستخدم هذا النموذج نفس عقد الإضافة المستخدم في إعداد المتجر الحالي.</p></div>
            <label className="block text-xs font-bold">اسم المنطقة<input required minLength={2} maxLength={120} value={regionName} onChange={event => setRegionName(event.target.value)} className="mt-2 w-full rounded-xl border border-line px-3 py-3 text-sm font-normal" placeholder="مثال: أمانة العاصمة" /></label>
            <label className="block text-xs font-bold">المعرّف المختصر<input required minLength={2} maxLength={80} dir="ltr" value={regionKey} onChange={event => setRegionKey(event.target.value.toLowerCase().replace(/[^a-z0-9-]/g, "-").replace(/--+/g, "-").replace(/^-+|-+$/g, ""))} className="mt-2 w-full rounded-xl border border-line px-3 py-3 text-sm font-normal" placeholder="sanaa-city" /></label>
            <div className="grid gap-3 sm:grid-cols-3">
              <label className="text-xs font-bold">رسوم التوصيل (YER)<input required type="number" min="0" step="0.01" value={fee} onChange={event => setFee(event.target.value)} className="mt-2 w-full rounded-xl border border-line px-3 py-3 text-sm font-normal" /></label>
              <label className="text-xs font-bold">أقل مدة (أيام)<input required type="number" min="0" max="90" value={minDays} onChange={event => setMinDays(event.target.value)} className="mt-2 w-full rounded-xl border border-line px-3 py-3 text-sm font-normal" /></label>
              <label className="text-xs font-bold">أقصى مدة (أيام)<input required type="number" min="0" max="90" value={maxDays} onChange={event => setMaxDays(event.target.value)} className="mt-2 w-full rounded-xl border border-line px-3 py-3 text-sm font-normal" /></label>
            </div>
            {Number(maxDays) < Number(minDays) && <p role="alert" className="text-xs text-red-700">أقصى مدة يجب ألا تقل عن أقل مدة.</p>}
            <button type="submit" disabled={busy || regionName.trim().length < 2 || regionKey.trim().length < 2 || fee === "" || !Number.isFinite(Number(fee)) || Number(fee) < 0 || Number(maxDays) < Number(minDays)} className="rounded-xl bg-primary px-5 py-3 text-sm font-bold text-white disabled:opacity-50">{busy ? "جارٍ الحفظ…" : "حفظ منطقة التوصيل"}</button>
          </form>
          <section className="overflow-hidden rounded-2xl border border-line bg-white">
            <div className="border-b border-line p-5"><h2 className="font-black">مناطق التوصيل</h2><p className="mt-1 text-xs text-muted">البيانات المعروضة محمّلة من API المتجر.</p></div>
            {deliveryRegions.length === 0 ? <p className="p-8 text-center text-sm text-muted">لم تتم إضافة مناطق توصيل بعد.</p> : <div className="divide-y divide-line">{deliveryRegions.map(item => <article key={item.deliveryRegionId} className="p-4"><div className="flex items-center justify-between gap-3"><h3 className="font-bold">{item.name}</h3><span className={"rounded-full px-2.5 py-1 text-[11px] font-bold " + (item.isActive ? "bg-green-50 text-green-700" : "bg-surface text-muted")}>{item.isActive ? "نشطة" : "غير نشطة"}</span></div><p className="mt-2 text-sm font-black text-primary">{item.fee.toLocaleString("ar-YE")} {item.currency}</p><p className="mt-1 text-xs text-muted">مدة التوصيل: {item.minDays}–{item.maxDays} أيام · <span dir="ltr">{item.regionKey}</span></p></article>)}</div>}
          </section>
        </div>
      ) : (
        <div className="grid gap-5 xl:grid-cols-[minmax(0,1fr)_minmax(320px,0.85fr)]">
          <form onSubmit={saveContact} className="space-y-4 rounded-2xl border border-line bg-white p-5">
            <div><h2 className="text-lg font-black">إضافة وسيلة تواصل</h2><p className="mt-1 text-xs leading-5 text-muted">تُضاف الوسيلة إلى قنوات المتجر وتصبح أول وسيلة رئيسية تلقائياً إذا لم توجد وسيلة نشطة.</p></div>
            <label className="block text-xs font-bold">نوع الوسيلة<select value={methodType} onChange={event => { setMethodType(event.target.value); setMethodLabel(methodLabels[event.target.value] ?? "وسيلة تواصل"); }} className="mt-2 w-full rounded-xl border border-line bg-white px-3 py-3 text-sm font-normal">{Object.entries(methodLabels).map(([value, label]) => <option key={value} value={value}>{label}</option>)}</select></label>
            <label className="block text-xs font-bold">الاسم الظاهر<input required maxLength={80} value={methodLabel} onChange={event => setMethodLabel(event.target.value)} className="mt-2 w-full rounded-xl border border-line px-3 py-3 text-sm font-normal" /></label>
            <label className="block text-xs font-bold">رقم الهاتف أو الرابط<input required dir="ltr" maxLength={500} value={methodValue} onChange={event => setMethodValue(event.target.value)} className="mt-2 w-full rounded-xl border border-line px-3 py-3 text-sm font-normal" placeholder={methodType === "whatsapp" || methodType === "phone" ? "+967…" : "https://…"} /></label>
            <button type="submit" disabled={busy || methodLabel.trim().length < 1 || methodValue.trim().length < 2} className="rounded-xl bg-primary px-5 py-3 text-sm font-bold text-white disabled:opacity-50">{busy ? "جارٍ الحفظ…" : "حفظ وسيلة التواصل"}</button>
          </form>
          <section className="overflow-hidden rounded-2xl border border-line bg-white">
            <div className="border-b border-line p-5"><h2 className="font-black">قنوات التواصل</h2><p className="mt-1 text-xs text-muted">البيانات المعروضة محمّلة من API المتجر.</p></div>
            {contactMethods.length === 0 ? <p className="p-8 text-center text-sm text-muted">لم تتم إضافة وسائل تواصل بعد.</p> : <div className="divide-y divide-line">{contactMethods.map(item => <article key={item.contactMethodId} className="flex flex-wrap items-center justify-between gap-3 p-4"><div className="min-w-0"><div className="flex flex-wrap items-center gap-2"><h3 className="font-bold">{item.label}</h3>{item.isPrimary && <span className="rounded-full bg-[#fff1f3] px-2 py-1 text-[10px] font-bold text-primary">رئيسية</span>}</div><p className="mt-1 text-xs text-muted">{methodLabels[item.methodType] ?? item.methodType}</p><p dir="ltr" className="mt-1 break-all text-left text-sm text-muted">{item.value}</p></div><span className={"rounded-full px-2.5 py-1 text-[11px] font-bold " + (item.isActive ? "bg-green-50 text-green-700" : "bg-surface text-muted")}>{item.isActive ? "نشطة" : "غير نشطة"}</span></article>)}</div>}
          </section>
        </div>
      )}
      <p className="rounded-xl border border-line bg-white px-4 py-3 text-xs leading-6 text-muted">هذه المرحلة تفعّل الإضافة والقراءة فقط وفق المسارات المستخدمة بالفعل في إعداد المتجر. تعديل أو حذف أو تعطيل السجلات وتكامل شركات الشحن الخارجية غير مفعّل لعدم التحقق من عقود API الخاصة بها.</p>
    </section>
  );
}
