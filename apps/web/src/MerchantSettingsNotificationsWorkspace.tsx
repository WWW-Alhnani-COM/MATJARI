import type { ChangeEvent } from "react";
import { useState } from "react";
import type { MerchantRouteDefinition } from "./MerchantRoutes";

type Props = {
  route: MerchantRouteDefinition;
  identityName: string;
  setIdentityName: (value: string) => void;
  identityDescription: string;
  setIdentityDescription: (value: string) => void;
  brandColor: string;
  setBrandColor: (value: string) => void;
  accentColor: string;
  setAccentColor: (value: string) => void;
  fontFamily: string;
  setFontFamily: (value: string) => void;
  logoUrl: string;
  setLogoUrl: (value: string) => void;
  coverImageUrl: string;
  setCoverImageUrl: (value: string) => void;
  onSaveIdentity: () => Promise<void>;
  onSaveVisualIdentity: () => Promise<void>;
  busy: boolean;
  error: string;
  notice: string;
};

const panel = "rounded-2xl border border-line bg-white p-5 sm:p-6";
const field = "mt-2 w-full rounded-xl border border-line bg-white px-3 py-3 text-sm font-normal outline-none focus:border-primary";
const muted = "text-sm leading-6 text-muted";

const brandColors = ["#111111", "#D11A32", "#FFFFFF", "#1D3557", "#315C45", "#6B4E71"];

export default function MerchantSettingsNotificationsWorkspace(props: Props) {
  const {
    route, identityName, setIdentityName, identityDescription, setIdentityDescription,
    brandColor, setBrandColor, accentColor, setAccentColor, fontFamily, setFontFamily,
    logoUrl, setLogoUrl, coverImageUrl, setCoverImageUrl,
    onSaveIdentity, onSaveVisualIdentity, busy, error, notice,
  } = props;
  const [activeSection, setActiveSection] = useState<"profile" | "visual" | "preferences">("profile");
  const isNotifications = route.id === "notifications";

  const submitIdentity = (event: ChangeEvent<HTMLFormElement> | React.FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    void onSaveIdentity();
  };
  const submitVisual = (event: ChangeEvent<HTMLFormElement> | React.FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    void onSaveVisualIdentity();
  };

  return (
    <section className="space-y-5" aria-labelledby="merchant-settings-title">
      <header>
        <p className="text-sm font-bold text-primary">الإعدادات / {route.label}</p>
        <h1 id="merchant-settings-title" className="mt-1 text-3xl font-black">
          {isNotifications ? "مركز الإشعارات" : "إعدادات المتجر"}
        </h1>
        <p className={`mt-2 max-w-3xl ${muted}`}>
          {isNotifications
            ? "تابع تنبيهات المتجر وإعدادات وصول الإشعارات. سيظهر المحتوى الفعلي بعد توفير خدمة الإشعارات."
            : "أدر بيانات المتجر وهويته البصرية من مكان واحد، مع استخدام عمليات الحفظ المتاحة حالياً في API."}
        </p>
      </header>

      {error && <div role="alert" className="rounded-xl border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-800">{error}</div>}
      {notice && <div role="status" className="rounded-xl border border-line bg-white px-4 py-3 text-sm text-muted">{notice}</div>}

      {isNotifications ? (
        <div className="space-y-4">
          <div className="grid gap-3 sm:grid-cols-3">
            {["طلبات جديدة", "تحديثات الطلبات", "تنبيهات المتجر"].map(label => (
              <article key={label} className={panel}>
                <p className="text-sm font-bold">{label}</p>
                <p className="mt-3 text-2xl font-black text-muted">—</p>
                <p className="mt-1 text-xs text-muted">لا يوجد مصدر إشعارات موصول حالياً.</p>
              </article>
            ))}
          </div>
          <section className={panel}>
            <div className="flex flex-wrap items-center justify-between gap-3">
              <div>
                <h2 className="font-black">آخر الإشعارات</h2>
                <p className={muted}>الإشعارات غير متاحة حتى الآن.</p>
              </div>
              <span className="rounded-full border border-amber-200 bg-amber-50 px-3 py-1.5 text-xs font-bold text-amber-900">بانتظار API</span>
            </div>
            <div className="mt-5 rounded-xl border border-dashed border-line px-5 py-12 text-center">
              <div className="mx-auto grid size-12 place-items-center rounded-2xl bg-[#f5f5f6] text-xl text-muted" aria-hidden="true">◈</div>
              <h3 className="mt-3 font-black">لا توجد إشعارات للعرض</h3>
              <p className="mx-auto mt-2 max-w-lg text-sm leading-6 text-muted">
                لا توجد حالياً واجهات API لتوليد الإشعارات أو جلبها أو تعليمها كمقروءة. لن نعرض إشعارات تجريبية على أنها أحداث حقيقية.
              </p>
            </div>
          </section>
          <section className={panel}>
            <h2 className="font-black">تفضيلات الإشعارات</h2>
            <p className={`mt-1 ${muted}`}>قنوات البريد والرسائل والتنبيهات داخل لوحة التاجر تحتاج إلى إعدادات محفوظة وخدمة إرسال.</p>
            <div className="mt-4 grid gap-3 sm:grid-cols-2">
              {["إشعارات البريد الإلكتروني", "إشعارات داخل لوحة التاجر", "تنبيهات الطلبات", "تنبيهات حالة المتجر"].map(label => (
                <div key={label} className="flex items-center justify-between gap-3 rounded-xl border border-line p-3">
                  <span className="text-sm font-semibold">{label}</span>
                  <span className="rounded-lg bg-[#f5f5f6] px-2.5 py-1 text-[11px] font-bold text-muted">غير متاح</span>
                </div>
              ))}
            </div>
          </section>
        </div>
      ) : (
        <>
          <nav className={`${panel} flex flex-wrap gap-2 p-2`} aria-label="أقسام إعدادات المتجر">
            {([
              ["profile", "بيانات المتجر"],
              ["visual", "الهوية البصرية"],
              ["preferences", "التفضيلات العامة"],
            ] as const).map(([id, label]) => (
              <button key={id} type="button" onClick={() => setActiveSection(id)} aria-current={activeSection === id ? "page" : undefined}
                className={`rounded-xl px-4 py-2.5 text-sm font-bold ${activeSection === id ? "bg-[#fff0f2] text-[#d11a32]" : "text-muted hover:bg-[#f6f6f7]"}`}>
                {label}
              </button>
            ))}
          </nav>

          {activeSection === "profile" && (
            <form onSubmit={submitIdentity} className={`${panel} space-y-4`}>
              <div>
                <h2 className="font-black">الملف الأساسي للمتجر</h2>
                <p className={`mt-1 ${muted}`}>يتم حفظ الاسم والوصف باستخدام عقد هوية المتجر الحالي.</p>
              </div>
              <label className="block text-xs font-bold">اسم المتجر
                <input required minLength={2} maxLength={120} value={identityName} onChange={event => setIdentityName(event.target.value)} className={field} />
              </label>
              <label className="block text-xs font-bold">وصف المتجر
                <textarea rows={4} maxLength={1000} value={identityDescription} onChange={event => setIdentityDescription(event.target.value)} className={field} placeholder="اكتب وصفاً مختصراً لنشاط متجرك وما يقدمه للعملاء." />
              </label>
              <div className="rounded-xl border border-line bg-[#fafafa] p-3 text-xs leading-6 text-muted">
                تحديث الاسم والوصف يكتب إلى بيانات المتجر المحفوظة ويحدّث حالة خطوة بيانات المتجر في Onboarding.
              </div>
              <button type="submit" disabled={busy || identityName.trim().length < 2} className="rounded-xl bg-primary px-5 py-3 text-sm font-bold text-white disabled:opacity-50">
                {busy ? "جارٍ الحفظ…" : "حفظ بيانات المتجر"}
              </button>
            </form>
          )}

          {activeSection === "visual" && (
            <form onSubmit={submitVisual} className={`${panel} space-y-5`}>
              <div>
                <h2 className="font-black">الهوية البصرية</h2>
                <p className={`mt-1 ${muted}`}>هذه الحقول تستخدم عملية حفظ الهوية البصرية الموجودة في التطبيق.</p>
              </div>
              <div className="grid gap-4 sm:grid-cols-2">
                <div>
                  <p className="text-xs font-bold">اللون الأساسي</p>
                  <div className="mt-3 flex flex-wrap gap-2">
                    {brandColors.map(color => <button key={color} type="button" onClick={() => setBrandColor(color)} aria-label={`اختيار اللون ${color}`} aria-pressed={brandColor === color}
                      className={`size-9 rounded-full border-2 ${brandColor === color ? "border-primary ring-2 ring-primary/20" : "border-line"}`} style={{ backgroundColor: color }} />)}
                    <input type="color" aria-label="لون أساسي مخصص" value={brandColor} onChange={event => setBrandColor(event.target.value)} className="size-9 rounded-lg border border-line bg-white p-1" />
                  </div>
                </div>
                <div>
                  <p className="text-xs font-bold">اللون المميز</p>
                  <div className="mt-3 flex flex-wrap gap-2">
                    {brandColors.map(color => <button key={color} type="button" onClick={() => setAccentColor(color)} aria-label={`اختيار اللون المميز ${color}`} aria-pressed={accentColor === color}
                      className={`size-9 rounded-full border-2 ${accentColor === color ? "border-primary ring-2 ring-primary/20" : "border-line"}`} style={{ backgroundColor: color }} />)}
                    <input type="color" aria-label="لون مميز مخصص" value={accentColor} onChange={event => setAccentColor(event.target.value)} className="size-9 rounded-lg border border-line bg-white p-1" />
                  </div>
                </div>
              </div>
              <label className="block text-xs font-bold">الخط العربي
                <select value={fontFamily} onChange={event => setFontFamily(event.target.value)} className={field}>
                  <option value="Cairo">Cairo</option>
                  <option value="Tajawal">Tajawal</option>
                  <option value="IBM Plex Sans Arabic">IBM Plex Sans Arabic</option>
                </select>
              </label>
              <label className="block text-xs font-bold">رابط الشعار (URL)
                <input type="url" dir="ltr" value={logoUrl} onChange={event => setLogoUrl(event.target.value)} className={field} placeholder="https://example.com/logo.png" />
              </label>
              <label className="block text-xs font-bold">رابط صورة الغلاف (URL)
                <input type="url" dir="ltr" value={coverImageUrl} onChange={event => setCoverImageUrl(event.target.value)} className={field} placeholder="https://example.com/cover.jpg" />
              </label>
              <p className="rounded-xl border border-amber-200 bg-amber-50 p-3 text-xs leading-6 text-amber-900">
                الحفظ يدعم روابط الصور فقط؛ رفع الملفات غير متاح لعدم اعتماد مزود تخزين ومسار رفع آمن.
              </p>
              <button type="submit" disabled={busy} className="rounded-xl bg-primary px-5 py-3 text-sm font-bold text-white disabled:opacity-50">
                {busy ? "جارٍ الحفظ…" : "حفظ الهوية البصرية"}
              </button>
            </form>
          )}

          {activeSection === "preferences" && (
            <section className={panel}>
              <h2 className="font-black">التفضيلات العامة</h2>
              <p className={`mt-1 ${muted}`}>لا توجد حالياً عقود API موثقة لتعديل إعدادات اللغة أو العملة أو المنطقة الزمنية.</p>
              <div className="mt-4 grid gap-3 sm:grid-cols-2">
                {[
                  ["لغة لوحة التاجر", "العربية", "تعديل اللغة غير متاح حالياً"],
                  ["العملة الافتراضية", "YER", "تغيير العملة غير متاح حالياً"],
                  ["المنطقة الزمنية", "غير محددة", "لا يوجد إعداد محفوظ موثق"],
                  ["تنسيق التاريخ", "افتراضي", "لا يوجد إعداد محفوظ موثق"],
                ].map(([label, value, note]) => (
                  <article key={label} className="rounded-xl border border-line p-4">
                    <p className="text-xs font-bold text-muted">{label}</p>
                    <p className="mt-2 text-lg font-black">{value}</p>
                    <p className="mt-1 text-xs text-muted">{note}</p>
                  </article>
                ))}
              </div>
            </section>
          )}
        </>
      )}
    </section>
  );
}
