import MatjariIcon from "./MatjariIcon";

type Props = { storeId: string };

/**
 * UI-first customer workspace.
 * The current API does not expose a customer directory or persisted customer
 * profile model, so this page deliberately avoids deriving customers from orders.
 */
export default function CustomersWorkspace({ storeId }: Props) {
  return (
    <section className="space-y-6" aria-labelledby="customers-heading" data-store-id={storeId}>
      <header className="flex flex-wrap items-start justify-between gap-4">
        <div>
          <p className="text-sm font-bold text-primary">إدارة علاقات العملاء</p>
          <h1 id="customers-heading" className="mt-1 text-3xl font-black">العملاء</h1>
          <p className="mt-2 max-w-2xl text-sm leading-7 text-muted">مساحة موحدة لملفات العملاء ووسائل التواصل وسجل الطلبات والتعاملات.</p>
        </div>
        <span className="rounded-full border border-amber-200 bg-amber-50 px-3 py-1.5 text-xs font-bold text-amber-900">بانتظار ربط بيانات العملاء</span>
      </header>

      <div className="rounded-2xl border border-amber-200 bg-amber-50 px-4 py-3 text-sm leading-7 text-amber-900">
        لا يوجد حالياً مصدر API مستقل لقراءة العملاء أو إدارة ملفاتهم. لذلك لا نستنتج أسماء العملاء أو أرقامهم أو مؤشراتهم من الطلبات، ولا نعرض أرقاماً تقديرية.
      </div>

      <div className="grid gap-3 sm:grid-cols-2 xl:grid-cols-4">
        {[
          ["إجمالي العملاء", "يتطلب دليل العملاء"],
          ["عملاء جدد", "يتطلب تاريخ إنشاء موثوق"],
          ["عملاء متكررون", "يتطلب ربط الطلبات بالعملاء"],
          ["متوسط قيمة العميل", "يتطلب بيانات مالية مكتملة"],
        ].map(([label, requirement]) => (
          <article key={label} className="rounded-2xl border border-line bg-white p-5">
            <p className="text-xs font-bold text-muted">{label}</p>
            <p className="mt-3 text-2xl font-black text-muted" aria-label="غير متاح">—</p>
            <p className="mt-2 text-[11px] leading-5 text-muted">{requirement}</p>
          </article>
        ))}
      </div>

      <section className="overflow-hidden rounded-2xl border border-line bg-white">
        <div className="border-b border-line p-5">
          <h2 className="font-black">دليل العملاء</h2>
          <p className="mt-1 text-sm text-muted">البحث والفرز والشرائح ستظهر عند توفر مصدر بيانات العملاء.</p>
        </div>
        <div className="px-5 py-12 text-center sm:py-16">
          <div className="mx-auto grid size-14 place-items-center rounded-2xl bg-[#fff1f3] text-primary" aria-hidden="true"><MatjariIcon name="users" size={28} /></div>
          <h3 className="mt-4 font-black">دليل العملاء غير متصل بعد</h3>
          <p className="mx-auto mt-2 max-w-xl text-sm leading-7 text-muted">
            عند توفير واجهات العملاء وربطها بالطلبات، ستظهر هنا بيانات الاتصال والملفات وسجل المشتريات وإمكانية البحث والتصفية.
          </p>
          <p className="mt-4 text-xs font-bold text-muted">لا توجد سجلات تجريبية أو عمليات وهمية في هذه الصفحة.</p>
        </div>
      </section>

      <section className="grid gap-4 lg:grid-cols-2">
        <article className="rounded-2xl border border-line bg-white p-5">
          <h2 className="font-black">ملف العميل</h2>
          <p className="mt-2 text-sm leading-7 text-muted">سيجمع بيانات الاتصال والعناوين الاختيارية وتاريخ أول وآخر طلب وسجل التعاملات المرتبطة بالعميل.</p>
          <ul className="mt-3 space-y-2 text-xs leading-6 text-muted">
            <li>• معلومات الاتصال وتفضيلات التواصل</li>
            <li>• الطلبات السابقة وحالاتها</li>
            <li>• ملاحظات داخلية وصلاحيات الوصول إليها</li>
          </ul>
        </article>
        <article className="rounded-2xl border border-line bg-white p-5">
          <h2 className="font-black">شرائح العملاء</h2>
          <p className="mt-2 text-sm leading-7 text-muted">تُبنى الشرائح بعد اعتماد قواعد واضحة حتى لا تتداخل الفئات أو تُحسب مؤشرات غير دقيقة.</p>
          <ul className="mt-3 space-y-2 text-xs leading-6 text-muted">
            <li>• عملاء جدد وفق تاريخ أول طلب</li>
            <li>• عملاء متكررون وفق الطلبات المكتملة</li>
            <li>• عملاء غير نشطين وفق فترة محددة</li>
          </ul>
        </article>
      </section>
    </section>
  );
}
