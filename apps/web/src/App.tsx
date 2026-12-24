const features = [
  { number: "01", title: "أنشئ متجرك", description: "ابدأ بإعداد متجرك واختر نشاطك التجاري." },
  { number: "02", title: "خصص هويتك", description: "اختر القالب وعدّل الأقسام والألوان بما يناسب علامتك." },
  { number: "03", title: "أدر تجارتك", description: "تابع المنتجات والطلبات والعملاء من لوحة واحدة." },
];

export default function App() {
  return (
    <main className="min-h-screen overflow-hidden">
      <header className="mx-auto flex w-full max-w-7xl items-center justify-between px-6 py-6 lg:px-10">
        <a className="flex items-center gap-3" href="/" aria-label="متجري">
          <span className="grid size-11 place-items-center rounded-xl bg-primary text-lg font-black text-white">م</span>
          <span><span className="block text-lg font-extrabold tracking-tight">متجري</span><span className="block text-[10px] font-semibold tracking-[0.22em] text-muted">MATJARI</span></span>
        </a>
        <nav className="hidden items-center gap-8 text-sm font-medium text-muted md:flex" aria-label="التنقل الرئيسي">
          <a className="transition hover:text-foreground" href="#features">المميزات</a>
          <a className="transition hover:text-foreground" href="#how-it-works">كيف تعمل المنصة</a>
        </nav>
        <a className="rounded-lg border border-line px-4 py-2.5 text-sm font-bold transition hover:border-primary hover:text-primary" href="#start">قريباً</a>
      </header>
      <section className="relative mx-auto grid min-h-[620px] w-full max-w-7xl items-center gap-14 px-6 py-20 lg:grid-cols-[1.05fr_0.95fr] lg:px-10">
        <div className="relative z-10">
          <span className="mb-6 inline-flex items-center gap-2 rounded-full border border-line bg-white px-3 py-1.5 text-xs font-bold text-muted"><span className="size-2 rounded-full bg-primary" />منصة التجارة الإلكترونية للتجار</span>
          <h1 className="max-w-2xl text-5xl font-black leading-[1.2] tracking-tight sm:text-6xl lg:text-7xl">تجارتك تبدأ من<span className="block text-primary">متجرك الخاص.</span></h1>
          <p className="mt-7 max-w-xl text-base leading-8 text-muted sm:text-lg">أنشئ متجرك الإلكتروني، اعرض منتجاتك، وأدر طلباتك وعملاءك من مكان واحد — بتجربة عربية مصممة للتجارة المحلية.</p>
          <div className="mt-9 flex flex-wrap items-center gap-3" id="start"><span className="rounded-lg bg-primary px-6 py-3.5 text-sm font-extrabold text-white">الإطلاق قيد التجهيز</span><a className="rounded-lg border border-line px-6 py-3.5 text-sm font-bold transition hover:border-foreground" href="#features">اكتشف المنصة</a></div>
          <p className="mt-5 text-xs text-muted">إطلاق أولي مجاني للتجار — وفق حدود التشغيل المتاحة.</p>
        </div>
        <div className="relative mx-auto w-full max-w-lg"><div className="absolute -inset-8 rounded-[2.5rem] bg-primary/5 blur-3xl" /><div className="relative rounded-3xl border border-line bg-white p-5 shadow-2xl shadow-black/5">
          <div className="flex items-center justify-between border-b border-line pb-4"><div><p className="text-xs font-semibold text-muted">لوحة التاجر</p><p className="mt-1 text-lg font-extrabold">ملخص المتجر</p></div><span className="rounded-lg bg-primary/10 px-3 py-1.5 text-xs font-bold text-primary">معاينة تصميمية</span></div>
          <div className="mt-5 grid grid-cols-2 gap-3"><div className="rounded-2xl bg-surface p-4"><p className="text-xs text-muted">الطلبات</p><p className="mt-2 text-3xl font-black">—</p></div><div className="rounded-2xl bg-surface p-4"><p className="text-xs text-muted">المنتجات</p><p className="mt-2 text-3xl font-black">—</p></div></div>
          <div className="mt-4 rounded-2xl border border-line p-4"><div className="mb-4 flex items-center justify-between"><p className="text-sm font-extrabold">إعداد المتجر</p><span className="text-xs font-semibold text-muted">خطوات البدء</span></div>{["بيانات المتجر","الهوية والقالب","إضافة المنتجات"].map((item,index)=><div className="flex items-center gap-3 border-t border-line py-3" key={item}><span className="grid size-7 place-items-center rounded-full bg-surface text-xs font-bold text-muted">{index+1}</span><span className="text-sm font-semibold">{item}</span><span className="ms-auto text-xs text-muted">قيد الإعداد</span></div>)}</div>
          <div className="mt-4 flex items-center gap-3 rounded-2xl bg-ink p-4 text-white"><span className="grid size-10 place-items-center rounded-xl bg-primary text-lg font-black">م</span><div><p className="text-sm font-extrabold">متجرك، بطريقتك</p><p className="mt-1 text-xs text-white/60">إدارة وتجربة موحدة</p></div></div>
        </div></div>
      </section>
      <section className="border-y border-line bg-surface/70" id="features"><div className="mx-auto grid max-w-7xl gap-8 px-6 py-20 md:grid-cols-3 lg:px-10">{features.map(feature=><article className="rounded-2xl border border-line bg-white p-7" key={feature.number}><span className="text-sm font-black text-primary">{feature.number}</span><h2 className="mt-5 text-xl font-extrabold">{feature.title}</h2><p className="mt-3 text-sm leading-7 text-muted">{feature.description}</p></article>)}</div></section>
      <footer className="mx-auto flex max-w-7xl flex-col gap-3 px-6 py-8 text-xs text-muted sm:flex-row sm:items-center sm:justify-between lg:px-10"><span>© {new Date().getFullYear()} متجري | MATJARI</span><span>منصة تجارة إلكترونية متعددة المتاجر</span></footer>
    </main>
  );
}
