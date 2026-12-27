import { useState } from "react";
import type { MerchantRouteDefinition } from "./MerchantRoutes";

type Props = { route: MerchantRouteDefinition };
type TeamTab = "members" | "roles" | "permissions";

const panel = "rounded-2xl border border-line bg-white";
const field = "mt-2 w-full rounded-xl border border-line bg-white px-3 py-3 text-sm font-normal outline-none focus:border-primary";
const muted = "text-sm leading-6 text-muted";

const documentedPermissions = [
  { key: "store.read", label: "عرض بيانات المتجر", detail: "قراءة مساحة المتجر وبياناتها الأساسية." },
  { key: "orders.read", label: "عرض الطلبات", detail: "قراءة الطلبات التابعة للمتجر." },
  { key: "orders.manage", label: "إدارة الطلبات", detail: "تنفيذ انتقالات حالة الطلب وفق قواعد الخادم." },
];

const membershipStates = [
  { key: "invited", label: "دعوة معلقة" },
  { key: "active", label: "نشط" },
  { key: "suspended", label: "موقوف" },
  { key: "removed", label: "تمت إزالته" },
];

export default function TeamAccessWorkspace({ route }: Props) {
  const [tab, setTab] = useState<TeamTab>(route.id === "roles" ? "roles" : "members");
  const [showInviteForm, setShowInviteForm] = useState(false);
  const [showRoleEditor, setShowRoleEditor] = useState(false);
  const [memberSearch, setMemberSearch] = useState("");
  const [memberStatus, setMemberStatus] = useState("all");
  const [inviteEmail, setInviteEmail] = useState("");
  const [inviteName, setInviteName] = useState("");
  const [roleName, setRoleName] = useState("");
  const [roleDescription, setRoleDescription] = useState("");
  const [selectedPermissions, setSelectedPermissions] = useState<string[]>(["store.read"]);

  const togglePermission = (key: string) => {
    setSelectedPermissions(current =>
      current.includes(key) ? current.filter(item => item !== key) : [...current, key]
    );
  };

  const tabs: { id: TeamTab; label: string }[] = [
    { id: "members", label: "الموظفون والعضويات" },
    { id: "roles", label: "الأدوار" },
    { id: "permissions", label: "الصلاحيات" },
  ];

  return (
    <section className="space-y-5" aria-labelledby="team-access-title">
      <header className="flex flex-wrap items-start justify-between gap-4">
        <div>
          <p className="text-sm font-bold text-primary">مساحة التاجر / الفريق والصلاحيات</p>
          <h1 id="team-access-title" className="mt-1 text-3xl font-black">
            {route.id === "roles" ? "الأدوار والصلاحيات" : "إدارة فريق العمل"}
          </h1>
          <p className={`mt-2 max-w-3xl ${muted}`}>
            إدارة الوصول إلى المتجر وفق العضوية النشطة والدور وصلاحياته، مع إبقاء كل تغيير خاضعاً للتحقق من الخادم.
          </p>
        </div>
        <span className="rounded-full border border-amber-200 bg-amber-50 px-3 py-1.5 text-xs font-bold text-amber-900">
          واجهة أولية · عمليات الإدارة غير مفعلة
        </span>
      </header>

      <div className="grid gap-3 sm:grid-cols-3">
        {[
          { label: "أعضاء الفريق", value: "—" },
          { label: "الدعوات المعلقة", value: "—" },
          { label: "الأدوار المعرفة", value: "—" },
        ].map(item => (
          <article key={item.label} className={`${panel} p-4`}>
            <p className="text-xs font-bold text-muted">{item.label}</p>
            <p className="mt-3 text-2xl font-black text-muted">{item.value}</p>
            <p className="mt-1 text-[11px] text-muted">لا يوجد endpoint موثق لقراءة هذه البيانات.</p>
          </article>
        ))}
      </div>

      <nav className={`${panel} flex flex-wrap gap-2 p-2`} aria-label="أقسام إدارة الفريق" role="tablist">
        {tabs.map(item => (
          <button
            key={item.id}
            id={`team-tab-${item.id}`}
            type="button"
            role="tab"
            aria-selected={tab === item.id}
            aria-controls={`team-panel-${item.id}`}
            tabIndex={tab === item.id ? 0 : -1}
            onClick={() => setTab(item.id)}
            className={`rounded-xl px-4 py-2.5 text-sm font-bold transition ${tab === item.id ? "bg-[#fff1f3] text-[#d11a32]" : "text-muted hover:bg-[#f7f7f8]"}`}
          >
            {item.label}
          </button>
        ))}
      </nav>

      {tab === "members" && (
        <div id="team-panel-members" role="tabpanel" aria-labelledby="team-tab-members" tabIndex={0} className="space-y-4">
          <section className={`${panel} space-y-4 p-5`}>
            <div className="flex flex-wrap items-center justify-between gap-3">
              <div>
                <h2 className="font-black">أعضاء المتجر</h2>
                <p className={muted}>ستتاح أدوات البحث والتصفية بعد توفير واجهات قراءة العضويات من الخادم.</p>
              </div>
              <button
                type="button"
                onClick={() => setShowInviteForm(value => !value)}
                aria-expanded={showInviteForm}
                aria-controls="team-invite-preview"
                className="rounded-xl border border-line px-4 py-2.5 text-sm font-bold hover:border-primary hover:text-primary"
              >
                {showInviteForm ? "إغلاق نموذج الدعوة" : "معاينة دعوة موظف"}
              </button>
            </div>
            <div className="grid gap-3 sm:grid-cols-[1fr_220px]">
              <label className="text-xs font-bold">
                البحث بالاسم أو البريد الإلكتروني
                <input disabled className={field + " cursor-not-allowed bg-surface"} value={memberSearch} onChange={event => setMemberSearch(event.target.value)} placeholder="ابحث عن عضو..." />
              </label>
              <label className="text-xs font-bold">
                حالة العضوية
                <select disabled className={field + " cursor-not-allowed bg-surface"} value={memberStatus} onChange={event => setMemberStatus(event.target.value)}>
                  <option value="all">كل الحالات</option>
                  {membershipStates.map(state => <option key={state.key} value={state.key}>{state.label}</option>)}
                </select>
              </label>
            </div>
            <div className="overflow-x-auto rounded-xl border border-line">
              <table className="w-full min-w-[620px] text-right text-sm">
                <thead className="bg-[#f7f7f8] text-xs text-muted">
                  <tr>
                    {["العضو", "البريد الإلكتروني", "الدور", "حالة العضوية", "الإجراءات"].map(label => (
                      <th key={label} scope="col" className="whitespace-nowrap px-4 py-3 font-bold">{label}</th>
                    ))}
                  </tr>
                </thead>
                <tbody>
                  <tr>
                    <td colSpan={5} className="px-4 py-12 text-center">
                      <p className="font-black">لا توجد عضويات معروضة</p>
                      <p className="mt-2 text-sm leading-6 text-muted">
                        جداول العضويات موجودة في قاعدة البيانات، لكن واجهات قراءة الأعضاء وإدارة الدعوات غير متوفرة في API الحالي.
                      </p>
                    </td>
                  </tr>
                </tbody>
              </table>
            </div>
            <p className="text-xs text-muted">
              حالات العضوية المعرفة في مخطط البيانات: {membershipStates.map(state => state.label).join("، ")}.
            </p>
          </section>

          {showInviteForm && (
            <section id="team-invite-preview" className={`${panel} space-y-4 p-5`} aria-labelledby="team-invite-preview-title">
              <div>
                <h2 id="team-invite-preview-title" className="font-black">معاينة دعوة موظف</h2>
                <p className={muted}>الحقول للمعاينة فقط؛ لا يتم إرسال دعوة أو إنشاء عضوية.</p>
              </div>
              <div className="grid gap-3 sm:grid-cols-2">
                <label className="text-xs font-bold">اسم الموظف
                  <input className={field} value={inviteName} onChange={event => setInviteName(event.target.value)} placeholder="الاسم الظاهر" />
                </label>
                <label className="text-xs font-bold">البريد الإلكتروني
                  <input className={field} type="email" dir="ltr" value={inviteEmail} onChange={event => setInviteEmail(event.target.value)} placeholder="employee@example.com" />
                </label>
              </div>
              <div className="rounded-xl border border-amber-200 bg-amber-50 p-3 text-xs leading-6 text-amber-900">
                لا توجد خدمة دعوات أو تحقق من البريد أو قبول عضوية موثقة. لن يتم إرسال بيانات هذا النموذج.
              </div>
              <button type="button" disabled className="cursor-not-allowed rounded-xl bg-primary px-5 py-3 text-sm font-bold text-white opacity-40">
                إرسال الدعوة — غير متاح
              </button>
            </section>
          )}
        </div>
      )}

      {tab === "roles" && (
        <section id="team-panel-roles" role="tabpanel" aria-labelledby="team-tab-roles" tabIndex={0} className={`${panel} space-y-4 p-5`}>
          <div className="flex flex-wrap items-center justify-between gap-3">
            <div>
              <h2 className="font-black">الأدوار المخصصة</h2>
              <p className={muted}>أنشئ تصوراً محلياً للدور والصلاحيات دون حفظه في المتجر.</p>
            </div>
            <button type="button" onClick={() => setShowRoleEditor(value => !value)} aria-expanded={showRoleEditor} aria-controls="team-role-preview" className="rounded-xl border border-line px-4 py-2.5 text-sm font-bold hover:border-primary hover:text-primary">
              {showRoleEditor ? "إغلاق المحرر" : "معاينة إنشاء دور"}
            </button>
          </div>
          <div className="rounded-xl border border-dashed border-line px-5 py-10 text-center">
            <p className="font-black">لا توجد أدوار محفوظة للعرض</p>
            <p className="mt-2 text-sm leading-6 text-muted">
              مخطط البيانات يدعم أدواراً مرتبطة بالمتجر، لكن لا توجد endpoints موثقة لإنشاء الأدوار أو قراءتها أو تعديلها.
            </p>
          </div>
          {showRoleEditor && (
            <div id="team-role-preview" className="space-y-4 rounded-xl border border-line bg-[#f7f7f8] p-4" aria-labelledby="team-role-preview-title">
              <h3 id="team-role-preview-title" className="font-black">محرر دور تجريبي</h3>
              <label className="block text-xs font-bold">اسم الدور
                <input className={field} value={roleName} onChange={event => setRoleName(event.target.value)} placeholder="مثال: مسؤول الطلبات" />
              </label>
              <label className="block text-xs font-bold">الوصف
                <textarea className={field} rows={3} value={roleDescription} onChange={event => setRoleDescription(event.target.value)} placeholder="مسؤوليات هذا الدور داخل المتجر" />
              </label>
              <div>
                <p className="text-xs font-bold">الصلاحيات الموثقة في وصف API</p>
                <div className="mt-2 grid gap-2 sm:grid-cols-2">
                  {documentedPermissions.map(permission => (
                    <label key={permission.key} className="flex items-start gap-3 rounded-xl border border-line bg-white p-3">
                      <input type="checkbox" checked={selectedPermissions.includes(permission.key)} onChange={() => togglePermission(permission.key)} className="mt-1 accent-[#d11a32]" />
                      <span className="min-w-0">
                        <span className="block text-sm font-bold">{permission.label}</span>
                        <span className="mt-1 block text-xs text-muted">{permission.detail}</span>
                        <code dir="ltr" className="mt-2 block text-[11px] text-muted">{permission.key}</code>
                      </span>
                    </label>
                  ))}
                </div>
              </div>
              <div className="rounded-xl border border-amber-200 bg-amber-50 p-3 text-xs leading-6 text-amber-900">
                هذا التحديد محلي داخل الصفحة ولا يمنح أي صلاحية فعلية. مفاتيح الصلاحيات المعروضة أمثلة موثقة وليست دليلاً على اكتمال كتالوج الصلاحيات.
              </div>
              <button type="button" disabled className="cursor-not-allowed rounded-xl bg-primary px-5 py-3 text-sm font-bold text-white opacity-40">
                حفظ الدور — غير متاح
              </button>
            </div>
          )}
        </section>
      )}

      {tab === "permissions" && (
        <section id="team-panel-permissions" role="tabpanel" aria-labelledby="team-tab-permissions" tabIndex={0} className={`${panel} space-y-4 p-5`}>
          <div>
            <h2 className="font-black">كتالوج الصلاحيات الموثقة</h2>
            <p className={muted}>الصلاحيات تُفحص في الخادم ضمن نطاق المتجر، ولا يكفي إخفاء عناصر الواجهة لمنع الوصول.</p>
          </div>
          <div className="grid gap-3">
            {documentedPermissions.map(permission => (
              <article key={permission.key} className="rounded-xl border border-line p-4">
                <div className="flex flex-wrap items-center justify-between gap-2">
                  <h3 className="font-bold">{permission.label}</h3>
                  <code dir="ltr" className="rounded-lg bg-[#f7f7f8] px-2.5 py-1.5 text-xs">{permission.key}</code>
                </div>
                <p className="mt-2 text-sm text-muted">{permission.detail}</p>
              </article>
            ))}
          </div>
          <div className="rounded-xl border border-amber-200 bg-amber-50 p-3 text-xs leading-6 text-amber-900">
            القائمة محدودة بما ورد في توثيق API الحالي: store.read و orders.read و orders.manage. لا تتوفر بعد واجهة API لقراءة كتالوج الصلاحيات كاملاً أو إسنادها للأدوار.
          </div>
        </section>
      )}

      <p className="rounded-xl border border-line bg-white px-4 py-3 text-xs leading-6 text-muted">
        نموذج التفويض الحالي يتطلب مالكاً أساسياً أو عضوية نشطة مع دور وصلاحيات مسندة. العضويات المعلقة أو الموقوفة أو المحذوفة لا تمنح الوصول. جميع العمليات الإدارية تبقى غير مفعلة حتى توفير API واختبارات العزل والصلاحيات.
      </p>
    </section>
  );
}
