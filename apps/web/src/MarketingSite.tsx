import { useEffect, useState } from "react";

type Page = { title: string; eyebrow: string; intro: string; sections: { title: string; body: string; points?: string[]; status?: "available" | "planned" | "in-progress" }[] };
const nav = [
  { label: "الرئيسية", href: "/" },
  { label: "المميزات", href: "/features" },
  { label: "كيف تعمل", href: "/how-it-works" },
  { label: "القوالب", href: "/templates" },
  { label: "الأسعار", href: "/pricing" },
];
const moreLinks = [
  ["إدارة المنتجات", "/products"], ["الطلبات والعملاء", "/orders-customers"],
  ["التوصيل والشحن", "/delivery"], ["التسويق والنمو", "/marketing"],
  ["الأسئلة الشائعة", "/faq"], ["مركز المساعدة", "/help"],
  ["من نحن", "/about"], ["تواصل معنا", "/contact"],
];
const industries = [
  ["المتاجر العامة", "/for/retail"], ["الأزياء والملابس", "/for/fashion"],
  ["الأغذية والمنتجات", "/for/food"], ["الإلكترونيات", "/for/electronics"],
  ["الجمال والعناية", "/for/beauty"], ["المنزل والأثاث", "/for/home"],
];
const pages: Record<string, Page> = {
  "/features": { eyebrow: "إمكانات المنصة", title: "كل ما تحتاجه لبناء حضورك التجاري", intro: "تعرّف على تجربة MATJARI ومكوناتها، مع توضيح ما هو متاح حالياً وما يزال ضمن مراحل التطوير.", sections: [
    { title: "حساب واحد ومساحة متجر مستقلة", body: "ابدأ بإنشاء حسابك، ثم أنشئ مساحة متجرك بشكل منفصل. لا يتم إنشاء متجر تلقائياً بمجرد التسجيل.", status: "available", points: ["رحلة تسجيل واضحة", "متجر واحد لكل حساب في الإطلاق الأولي", "إعداد تدريجي قابل للحفظ والعودة"] },
    { title: "تهيئة المتجر حسب نشاطك", body: "اختر نشاطك التجاري من تصنيفات متعددة، ليتم تجهيز بنية القالب الافتراضي وفق طبيعة النشاط.", status: "available", points: ["تصنيفات رئيسية وفرعية", "ملف تصميم مرتبط بالنشاط", "أقسام متجر ملائمة لطبيعة المنتجات"] },
    { title: "المنتجات والمخزون", body: "تجربة لإدارة كتالوج المنتجات وتفاصيلها ومتابعة المخزون ضمن لوحة التاجر.", status: "planned", points: ["بيانات وصور المنتجات", "خيارات ومتغيرات المنتج", "متابعة الكميات"] },
    { title: "الطلبات والعملاء", body: "مساحة موحدة لمتابعة الطلبات وبيانات العملاء وحالات تنفيذ الطلب.", status: "planned" },
    { title: "التوصيل والتسويق", body: "إعداد مناطق التوصيل وأدوات تساعد المتجر على الوصول إلى عملائه وتنمية مبيعاته.", status: "planned" },
  ] },
  "/how-it-works": { eyebrow: "بداية واضحة", title: "من الفكرة إلى متجر جاهز للنشر", intro: "رحلة إعداد تدريجية تساعدك على تجهيز متجرك دون الحاجة إلى إكمال كل شيء في زيارة واحدة.", sections: [
    { title: "1. أنشئ حسابك", body: "سجّل بالبريد الإلكتروني وكلمة المرور. الحساب منفصل عن المتجر حتى تتمكن من البدء بإعداد مساحة تجارتك بعد ذلك.", status: "available" },
    { title: "2. أنشئ مساحة متجرك", body: "أدخل اسم المتجر والرابط المخصص له، ثم أنشئ المتجر كمسودة.", status: "available" },
    { title: "3. اختر نشاطك التجاري", body: "حدد النشاط الرئيسي والتصنيف الفرعي والتخصص المناسب حتى تُجهز المنصة ملف القالب الملائم.", status: "available" },
    { title: "4. أكمل إعداد المتجر", body: "أضف هوية المتجر ومنتجاتك وبيانات التواصل والتوصيل، وراجع المعاينة قبل النشر.", status: "in-progress" },
    { title: "5. انشر وابدأ استقبال العملاء", body: "بعد اكتمال متطلبات النشر وتوفر وظائف النشر في الإصدار المستهدف، يصبح متجرك متاحاً لعملائك.", status: "planned" },
  ] },
  "/templates": { eyebrow: "تصميم متجرك", title: "قوالب تتشكل حول نشاطك التجاري", intro: "لا ينبغي أن يبدو متجر الملابس مثل متجر الأجهزة أو الأغذية. لذلك تعتمد MATJARI على بنية تصميم قابلة للتكيّف حسب النشاط.", sections: [
    { title: "القالب الرئيسي الذكي", body: "قالب أساسي يوفّر بنية مشتركة، ثم يختار الأقسام المناسبة وفق ملف النشاط التجاري.", status: "available" },
    { title: "أقسام مرنة حسب المجال", body: "يمكن أن تختلف طريقة عرض التصنيفات والمنتجات والعناصر التعريفية بحسب نوع المتجر.", status: "in-progress" },
    { title: "مكتبة قوالب ومحرر بصري", body: "مكتبة قوالب إضافية ومحرر تخصيص مرئي لتعديل مظهر المتجر دون كتابة كود.", status: "planned" },
  ] },
  "/products": { eyebrow: "كتالوجك التجاري", title: "اعرض منتجاتك بطريقة منظمة", intro: "صفحة تعريفية بخطة إدارة المنتجات في MATJARI. تفعيل وظائف الإدارة الفعلية يرتبط بإصدارها داخل لوحة التاجر.", sections: [
    { title: "بيانات المنتج", body: "تنظيم اسم المنتج ووصفه وصوره وسعره وتصنيفاته.", status: "planned" },
    { title: "الخيارات والخصائص", body: "دعم خصائص تختلف باختلاف النشاط، مثل المقاس واللون والسعة والوزن.", status: "planned" },
    { title: "المخزون", body: "متابعة الكميات وحالة توفر المنتجات ضمن عمليات المتجر.", status: "planned" },
  ] },
  "/orders-customers": { eyebrow: "الطلبات والعملاء", title: "تابع رحلة الطلب من مكان واحد", intro: "تصور موحد لإدارة الطلبات والعملاء يساعد التاجر على تنظيم العمل اليومي.", sections: [
    { title: "متابعة الطلبات", body: "عرض الطلبات وحالاتها وتفاصيل المنتجات وبيانات الاستلام.", status: "planned" },
    { title: "إدارة العملاء", body: "الاحتفاظ ببيانات العملاء وسجل تعاملاتهم وفق صلاحيات الوصول وسياسة الخصوصية.", status: "planned" },
    { title: "الطلبات عبر الموقع وواتساب", body: "تسهيل وصول العميل إلى المتجر والتواصل مع التاجر عبر قنوات التواصل التي يحددها.", status: "planned" },
  ] },
  "/delivery": { eyebrow: "التوصيل والشحن", title: "رتّب طريقة وصول الطلبات إلى عملائك", intro: "تصميم مرن لاحتياجات التوصيل داخل المدن وبين المناطق، مع إمكانية التوسع لمزودي الشحن.", sections: [
    { title: "مناطق ورسوم التوصيل", body: "إعداد مناطق الخدمة ورسومها وفق نطاق عمل المتجر.", status: "planned" },
    { title: "خيارات توصيل متعددة", body: "الاعتماد على توصيل التاجر أو شركات الشحن عند توفر التكاملات المناسبة.", status: "planned" },
    { title: "وضوح للعميل قبل الطلب", body: "إظهار معلومات التوصيل والتكلفة المتاحة للعميل قبل إتمام الطلب.", status: "planned" },
  ] },
  "/marketing": { eyebrow: "التسويق والنمو", title: "اجعل متجرك مستعداً للنمو", intro: "مجموعة من القدرات المخطط لها لمساعدة التاجر على تحسين ظهور متجره والوصول إلى العملاء.", sections: [
    { title: "الظهور في محركات البحث", body: "إعداد عناوين الصفحات ووصفها وروابطها وبيانات المشاركة.", status: "planned" },
    { title: "العروض والحملات", body: "إدارة الخصومات والرسائل الترويجية وأدوات جذب العملاء عند إطلاقها.", status: "planned" },
    { title: "تحليلات الأداء", body: "مؤشرات تساعد التاجر على فهم الزيارات والطلبات وأداء المنتجات.", status: "planned" },
  ] },
  "/pricing": { eyebrow: "بداية بلا تكلفة", title: "مجاني عند الإطلاق", intro: "تبدأ MATJARI بإتاحة الاستخدام مجاناً في مرحلة الإطلاق الأولي. لا توجد حالياً باقات مدفوعة أو أسعار مستقبلية معلنة.", sections: [
    { title: "الإطلاق الأولي", body: "استخدم المنصة مجاناً خلال مرحلة الإطلاق الأولي، مع الالتزام بشروط الاستخدام وحدود الخدمات المنشورة.", status: "available", points: ["لا توجد رسوم اشتراك حالياً", "متجر واحد لكل حساب في الإصدار الأولي", "لا توجد باقات مدفوعة مفعّلة"] },
    { title: "الشفافية أولاً", body: "أي تغيير مستقبلي في نموذج الأسعار سيُعلن بوضوح قبل تطبيقه، ولن نعرض سعراً غير معتمد على هذه الصفحة.", status: "available" },
  ] },
  "/faq": { eyebrow: "إجابات سريعة", title: "الأسئلة الشائعة", intro: "إجابات عن أكثر الأسئلة المتوقعة حول بدء استخدام MATJARI.", sections: [
    { title: "هل المنصة مجانية؟", body: "نعم، الاستخدام مجاني في مرحلة الإطلاق الأولي، ولا توجد حالياً باقات مدفوعة معلنة." },
    { title: "هل إنشاء الحساب ينشئ المتجر تلقائياً؟", body: "لا. تنشئ حسابك أولاً، ثم تنشئ مساحة متجرك من لوحة التاجر." },
    { title: "كم متجراً يمكنني إنشاؤه؟", body: "الإصدار الأولي يعتمد متجراً واحداً لكل حساب." },
    { title: "هل أحتاج إلى خبرة برمجية؟", body: "الهدف هو توفير إعداد وإدارة دون الحاجة إلى كتابة كود، مع تطوير أدوات التخصيص تدريجياً." },
    { title: "هل يمكنني استخدام نطاق خاص؟", body: "دعم النطاقات المخصصة ضمن نطاق التطوير؛ تحقق من وثائق الإصدار قبل الاعتماد عليه." },
    { title: "هل المنصة مخصصة لليمن؟", body: "تبدأ MATJARI من احتياجات السوق اليمني مع تصميم قابل للتوسع لأسواق أخرى." },
  ] },
  "/about": { eyebrow: "عن متجري", title: "تقنية عملية للتجارة اليومية", intro: "MATJARI منصة لإنشاء المتاجر الإلكترونية وإدارتها، تبدأ من احتياجات التاجر المحلي وتبني تجربة قابلة للتوسع.", sections: [
    { title: "رؤيتنا", body: "تسهيل انتقال الأنشطة التجارية إلى الإنترنت عبر أدوات واضحة وتجربة عربية مناسبة." },
    { title: "نهجنا", body: "نبدأ بالأساسيات، ونبني الميزات تدريجياً، مع فصل بيانات المتاجر واحترام خصوصية المستخدمين." },
    { title: "لمن نبني؟", body: "للتجار وأصحاب المشاريع الصغيرة والمتوسطة والأنشطة التي تريد حضوراً رقمياً منظماً." },
  ] },
  "/contact": { eyebrow: "تواصل معنا", title: "نحن هنا لمساعدتك", intro: "للاستفسارات المتعلقة ببدء الاستخدام أو الدعم، استخدم مركز المساعدة. ستُضاف قنوات التواصل الرسمية المعتمدة هنا عند تهيئتها.", sections: [
    { title: "الدعم والمساعدة", body: "ابدأ من مركز المساعدة للاطلاع على الإرشادات والمعلومات الأساسية." },
    { title: "الشراكات والاستفسارات", body: "سيتم نشر قناة التواصل الرسمية للشراكات والاستفسارات بعد اعتمادها." },
  ] },
  "/help": { eyebrow: "مركز المساعدة", title: "خطوات واضحة لاستخدام MATJARI", intro: "مرجع إرشادي لمساعدتك على فهم رحلة التسجيل وتجهيز المتجر.", sections: [
    { title: "إنشاء الحساب", body: "افتح صفحة التسجيل، وأدخل بريدك الإلكتروني وكلمة المرور المطلوبة." },
    { title: "إنشاء المتجر", body: "بعد تسجيل الدخول، أدخل اسم المتجر والرابط المطلوب لإنشاء مساحة المتجر." },
    { title: "إكمال الإعداد", body: "اتبع قائمة الإعداد واحفظ تقدمك. يمكنك تأجيل الخطوات والعودة إليها لاحقاً." },
  ] },
  "/privacy": { eyebrow: "الخصوصية", title: "سياسة الخصوصية", intro: "توضح هذه الصفحة المبادئ العامة التي يجب أن تحكم التعامل مع بيانات مستخدمي MATJARI. يجب مراجعة النص قانونياً واعتماد بيانات الجهة ووسائل التواصل قبل الإطلاق العام.", sections: [
    { title: "البيانات التي يقدمها المستخدم", body: "قد تشمل بيانات الحساب وبيانات المتجر والمحتوى الذي يضيفه التاجر عند استخدام الخدمة." },
    { title: "استخدام البيانات", body: "تُستخدم البيانات لتشغيل الخدمة وتأمين الحسابات وتقديم الوظائف المطلوبة وتحسين التجربة." },
    { title: "الحماية والوصول", body: "يجب تطبيق ضوابط مناسبة لحماية البيانات وقصر الوصول إليها على الأغراض والصلاحيات المصرح بها." },
    { title: "التواصل والتحديثات", body: "يجب نشر تاريخ سريان السياسة وقناة التواصل الرسمية وآلية طلبات الخصوصية قبل اعتماد هذه السياسة نهائياً." },
  ] },
  "/terms": { eyebrow: "الشروط والأحكام", title: "شروط استخدام MATJARI", intro: "مسودة تعريفية للشروط، وليست بديلاً عن مراجعة قانونية واعتماد النص النهائي قبل الإطلاق العام.", sections: [
    { title: "الحساب والمسؤولية", body: "يتحمل المستخدم مسؤولية دقة بيانات الحساب والمحافظة على سرية بيانات الدخول." },
    { title: "المحتوى التجاري", body: "يتحمل التاجر مسؤولية قانونية المحتوى والمنتجات والأسعار والالتزام بالأنظمة ذات الصلة." },
    { title: "الاستخدام المقبول", body: "يُحظر استخدام المنصة في أنشطة غير قانونية أو الإضرار بالخدمة أو محاولة الوصول غير المصرح به." },
    { title: "توفر الخدمة والتحديثات", body: "قد تتغير الوظائف خلال مرحلة الإطلاق والتطوير، مع توضيح التغييرات الجوهرية للمستخدمين." },
  ] },
};
const industryNames: Record<string, string> = {
  "/for/retail": "المتاجر العامة", "/for/fashion": "الأزياء والملابس", "/for/food": "الأغذية والمنتجات",
  "/for/electronics": "الإلكترونيات", "/for/beauty": "الجمال والعناية", "/for/home": "المنزل والأثاث",
};
function ActionLink({ href, children, secondary = false }: { href: string; children: string; secondary?: boolean }) {
  return <a href={href} className={secondary ? "inline-flex items-center justify-center rounded-xl border border-white/25 px-5 py-3 text-sm font-bold text-white transition hover:bg-white/10" : "inline-flex items-center justify-center rounded-xl bg-primary px-5 py-3 text-sm font-extrabold text-white shadow-lg shadow-red-950/10 transition hover:-translate-y-0.5 hover:brightness-95"}>{children}</a>;
}
function MarketingHeader() {
  const [open, setOpen] = useState(false);
  return <header className="sticky top-0 z-40 border-b border-line/80 bg-white/95 backdrop-blur">
    <div className="mx-auto flex max-w-7xl items-center justify-between gap-5 px-5 py-4 lg:px-10">
      <a href="/" className="flex shrink-0 items-center gap-3" aria-label="متجري MATJARI">
        <span className="grid size-11 place-items-center rounded-xl bg-primary text-lg font-black text-white">م</span>
        <span><strong className="block text-lg font-black">متجري</strong><span className="text-[10px] font-bold tracking-[.22em] text-muted">MATJARI</span></span>
      </a>
      <nav aria-label="التنقل الرئيسي" className="hidden items-center gap-6 lg:flex">{nav.map(item=><a key={item.href} href={item.href} className="text-sm font-bold text-muted transition hover:text-primary">{item.label}</a>)}</nav>
      <div className="hidden items-center gap-3 sm:flex"><a href="/login" className="px-3 py-2 text-sm font-bold">دخول التاجر</a><ActionLink href="/register">ابدأ مجاناً</ActionLink></div>
      <button type="button" aria-expanded={open} aria-label="فتح القائمة" onClick={()=>setOpen(v=>!v)} className="grid size-10 place-items-center rounded-xl border border-line text-xl lg:hidden">{open ? "×" : "☰"}</button>
    </div>
    {open && <nav aria-label="قائمة الهاتف" className="border-t border-line bg-white px-5 py-4 lg:hidden"><div className="grid gap-3">{[...nav,...moreLinks.map(([label,href])=>({label,href}))].map(item=><a key={item.href} href={item.href} className="py-1 text-sm font-bold" onClick={()=>setOpen(false)}>{item.label}</a>)}<a href="/register" className="mt-2 rounded-xl bg-primary px-4 py-3 text-center text-sm font-bold text-white">ابدأ مجاناً</a></div></nav>}
  </header>;
}
function MarketingFooter() {
  return <footer className="bg-ink text-white"><div className="mx-auto grid max-w-7xl gap-10 px-5 py-12 md:grid-cols-[1.4fr_1fr_1fr] lg:px-10">
    <div><a href="/" className="inline-flex items-center gap-3"><span className="grid size-10 place-items-center rounded-xl bg-primary font-black">م</span><span className="text-lg font-black">متجري | MATJARI</span></a><p className="mt-4 max-w-sm text-sm leading-7 text-white/60">منصة تساعدك على إنشاء متجرك الإلكتروني وتجهيز حضورك التجاري الرقمي.</p><span className="mt-4 inline-flex rounded-full border border-white/15 px-3 py-1.5 text-xs font-bold text-white/75">مجاني عند الإطلاق</span></div>
    <div><h3 className="font-extrabold">اكتشف المنصة</h3><div className="mt-4 grid gap-3">{[...nav.slice(1),{label:"الأسعار",href:"/pricing"}].map(x=><a key={x.href} href={x.href} className="text-sm text-white/60 hover:text-white">{x.label}</a>)}</div></div>
    <div><h3 className="font-extrabold">المساعدة والسياسات</h3><div className="mt-4 grid gap-3">{[["مركز المساعدة","/help"],["الأسئلة الشائعة","/faq"],["تواصل معنا","/contact"],["سياسة الخصوصية","/privacy"],["شروط الاستخدام","/terms"]].map(([label,href])=><a key={href} href={href} className="text-sm text-white/60 hover:text-white">{label}</a>)}</div></div>
  </div><div className="border-t border-white/10"><div className="mx-auto flex max-w-7xl flex-col gap-2 px-5 py-5 text-xs text-white/45 sm:flex-row sm:justify-between lg:px-10"><span>© {new Date().getFullYear()} متجري | MATJARI</span><span>صُنع للتجارة الرقمية</span></div></div></footer>;
}
function StatusTag({ status }: { status?: "available" | "planned" | "in-progress" }) {
  if (!status) return null;
  const label = status === "available" ? "متاح حالياً" : status === "planned" ? "ضمن خارطة التطوير" : "قيد الاستكمال";
  return <span className="inline-flex rounded-full bg-red-50 px-3 py-1 text-[11px] font-extrabold text-primary">{label}</span>;
}
function HomePage() {
  return <>
    <section className="relative overflow-hidden bg-ink text-white"><div className="pointer-events-none absolute -left-28 -top-28 size-96 rounded-full bg-primary/20 blur-3xl" /><div className="pointer-events-none absolute -bottom-40 right-1/3 size-96 rounded-full bg-primary/10 blur-3xl" />
      <div className="relative mx-auto grid max-w-7xl items-center gap-12 px-5 py-20 lg:grid-cols-[1.05fr_.95fr] lg:px-10 lg:py-28">
        <div><span className="inline-flex rounded-full border border-white/15 bg-white/5 px-4 py-2 text-xs font-bold text-white/75">منصة المتاجر الإلكترونية · انطلاقتك من اليمن</span>
          <h1 className="mt-7 max-w-3xl text-4xl font-black leading-[1.35] sm:text-5xl lg:text-6xl">تجارتك تستحق <span className="text-primary">متجراً</span> يليق بها.</h1>
          <p className="mt-6 max-w-xl text-base leading-8 text-white/65 sm:text-lg">أنشئ حضورك التجاري على الإنترنت، جهّز متجرك حسب نشاطك، وابدأ رحلتك الرقمية من مكان واحد.</p>
          <div className="mt-8 flex flex-wrap gap-3"><ActionLink href="/register">أنشئ حسابك مجاناً</ActionLink><ActionLink href="/how-it-works" secondary>اكتشف كيف تعمل المنصة</ActionLink></div>
          <p className="mt-5 text-xs text-white/45">مجاني في مرحلة الإطلاق الأولي · لا توجد باقات مدفوعة حالياً</p>
        </div>
        <div className="relative mx-auto w-full max-w-xl"><div className="rounded-[2rem] border border-white/10 bg-white/[.06] p-3 shadow-2xl shadow-black/30">
          <div className="rounded-[1.5rem] bg-white p-5 text-ink sm:p-7"><div className="flex items-center justify-between border-b border-line pb-4"><div className="flex items-center gap-2"><span className="grid size-9 place-items-center rounded-lg bg-primary text-sm font-black text-white">م</span><div><b className="block text-sm">مساحة متجرك</b><span className="text-[10px] text-muted">لوحة إدارة التجارة</span></div></div><span className="rounded-full bg-red-50 px-3 py-1 text-[10px] font-bold text-primary">معاينة توضيحية</span></div>
            <div className="mt-6 grid grid-cols-3 gap-3">{[["01","النشاط"],["02","الهوية"],["03","القالب"]].map(([n,t])=><div key={n} className="rounded-xl bg-surface p-3"><b className="text-xs text-primary">{n}</b><p className="mt-2 text-xs font-bold">{t}</p></div>)}</div>
            <div className="mt-5 rounded-2xl bg-ink p-5 text-white"><span className="text-xs text-white/55">خطوات إعداد متجرك</span><h3 className="mt-2 text-xl font-black">ابدأ خطوة بخطوة</h3><div className="mt-4 h-2 overflow-hidden rounded-full bg-white/15"><div className="h-full w-2/5 rounded-full bg-primary" /></div><div className="mt-3 flex justify-between text-[10px] text-white/55"><span>حسابك ومتجرك</span><span>تجربة توضيحية</span></div></div>
            <div className="mt-4 grid grid-cols-2 gap-3"><div className="rounded-xl border border-line p-3"><span className="text-[10px] text-muted">نشاطك التجاري</span><b className="mt-1 block text-sm">اختر مجالك</b></div><div className="rounded-xl border border-line p-3"><span className="text-[10px] text-muted">تصميم متجرك</span><b className="mt-1 block text-sm">قالب ملائم</b></div></div>
          </div></div><p className="mt-3 text-center text-[11px] text-white/35">تصور توضيحي للرحلة — ليس لقطة من لوحة تشغيل فعلية.</p></div>
      </div>
    </section>
    <section className="mx-auto max-w-7xl px-5 py-16 lg:px-10"><div className="max-w-2xl"><span className="text-xs font-black text-primary">لماذا متجري؟</span><h2 className="mt-3 text-3xl font-black leading-snug">أدوات تجارتك في تجربة واحدة</h2><p className="mt-4 leading-8 text-muted">نساعدك على تنظيم حضورك الرقمي من أول خطوة، مع تجربة عربية واضحة وقابلة للتوسع.</p></div>
      <div className="mt-9 grid gap-4 md:grid-cols-3">{[["01","بداية منظمة","حساب مستقل ثم مساحة متجر وإعداد تدريجي محفوظ."],["02","تصميم يناسب نشاطك","تهيئة أولية للقالب وفق التصنيف التجاري."],["03","تجربة عربية أولاً","واجهة عربية RTL مع مراعاة احتياجات السوق المحلي."]].map(([n,t,b])=><article key={n} className="rounded-2xl border border-line bg-white p-6"><span className="text-sm font-black text-primary">{n}</span><h3 className="mt-4 text-lg font-extrabold">{t}</h3><p className="mt-3 text-sm leading-7 text-muted">{b}</p></article>)}</div>
    </section>
    <section className="bg-surface py-16"><div className="mx-auto max-w-7xl px-5 lg:px-10"><div className="flex flex-wrap items-end justify-between gap-4"><div><span className="text-xs font-black text-primary">ماذا يمكنك أن تدير؟</span><h2 className="mt-3 text-3xl font-black">مصممة لمجالات تجارية متعددة</h2></div><a href="/features" className="text-sm font-extrabold text-primary">استكشف المميزات ←</a></div>
      <div className="mt-8 grid gap-3 sm:grid-cols-2 lg:grid-cols-3">{industries.map(([name,href],i)=><a key={href} href={href} className="group flex items-center justify-between rounded-2xl border border-line bg-white p-5 transition hover:-translate-y-1 hover:border-primary"><span><span className="text-[11px] font-bold text-primary">0{i+1}</span><b className="mt-2 block">{name}</b></span><span className="text-xl text-muted transition group-hover:text-primary">←</span></a>)}</div>
    </div></section>
    <section className="mx-auto max-w-7xl px-5 py-16 lg:px-10"><div className="grid items-center gap-8 rounded-3xl bg-primary p-7 text-white sm:p-10 lg:grid-cols-[1fr_auto]"><div><span className="text-xs font-bold text-white/70">ابدأ اليوم</span><h2 className="mt-3 text-3xl font-black">خطوتك الأولى لا تحتاج إلى تعقيد</h2><p className="mt-3 max-w-2xl text-sm leading-7 text-white/75">أنشئ حسابك مجاناً وابدأ تجهيز مساحة متجرك وفق نشاطك.</p></div><a href="/register" className="rounded-xl bg-white px-6 py-3.5 text-center text-sm font-black text-primary">إنشاء حساب مجاني</a></div></section>
  </>;
}
function DetailPage({ page, path }: { page: Page; path: string }) {
  const industry = industryNames[path];
  return <><section className="bg-ink text-white"><div className="mx-auto max-w-7xl px-5 py-16 lg:px-10 lg:py-20"><span className="text-xs font-extrabold text-primary">{industry ? "حلول حسب النشاط" : page.eyebrow}</span><h1 className="mt-4 max-w-3xl text-4xl font-black leading-tight sm:text-5xl">{industry ? `متجرك ${industry} يبدأ من هنا` : page.title}</h1><p className="mt-5 max-w-2xl text-base leading-8 text-white/65">{industry ? `سواء كنت تدير ${industry}، تساعدك MATJARI على بناء حضور رقمي منظم. اختر نشاطك وجهّز متجرك تدريجياً مع تطور أدوات المنصة.` : page.intro}</p><div className="mt-7 flex flex-wrap gap-3"><ActionLink href="/register">ابدأ مجاناً</ActionLink><ActionLink href="/how-it-works" secondary>كيف تعمل المنصة؟</ActionLink></div></div></section>
    <section className="mx-auto max-w-7xl px-5 py-14 lg:px-10"><div className="grid gap-5 md:grid-cols-2">{(industry ? [
      {title:"اعرض منتجاتك بوضوح",body:"رتّب معلومات المنتجات والتصنيفات بطريقة تسهّل على العميل اكتشاف ما تقدمه.",status:"planned" as const},
      {title:"هوية تعكس نشاطك",body:"اختر النشاط المناسب ليتم تهيئة بنية المتجر وفق طبيعة المجال.",status:"available" as const},
      {title:"نظّم الطلبات والعملاء",body:"مساحة لإدارة رحلة الطلب ومتابعة العملاء ضمن لوحة التاجر.",status:"planned" as const},
      {title:"ابدأ مجاناً",body:"أنشئ حسابك وابدأ إعداد مساحة متجرك خلال مرحلة الإطلاق الأولي.",status:"available" as const},
    ] : page.sections).map((section,i)=><article key={section.title} className="rounded-2xl border border-line bg-white p-6"><div className="flex items-start justify-between gap-3"><span className="text-sm font-black text-primary">0{i+1}</span><StatusTag status={section.status} /></div><h2 className="mt-4 text-xl font-extrabold">{section.title}</h2><p className="mt-3 text-sm leading-7 text-muted">{section.body}</p>{section.points && <ul className="mt-4 grid gap-2">{section.points.map(point=><li key={point} className="flex gap-2 text-sm text-muted"><span className="font-black text-primary">✓</span>{point}</li>)}</ul>}</article>)}</div>
      <div className="mt-10 rounded-2xl bg-surface p-6"><h2 className="text-xl font-black">هل أنت مستعد للبدء؟</h2><p className="mt-2 text-sm leading-7 text-muted">ابدأ بإنشاء حسابك، ثم أنشئ مساحة متجرك وأكمل الإعداد حسب الخطوات المتاحة.</p><a href="/register" className="mt-5 inline-flex rounded-xl bg-primary px-5 py-3 text-sm font-bold text-white">إنشاء حساب مجاني</a></div>
    </section></>;
}
export default function MarketingSite() {
  const path = window.location.pathname.replace(/\/$/, "") || "/";
  const page = pages[path];
  const industry = industryNames[path];
  const isHome = path === "/";
  const isKnown = isHome || Boolean(page) || Boolean(industry);
  const activePage = page ?? { eyebrow: "متجري MATJARI", title: "الصفحة غير موجودة", intro: "لم نعثر على الصفحة المطلوبة. يمكنك العودة إلى الرئيسية أو استكشاف مميزات المنصة.", sections: [] };
  useEffect(() => {
    document.documentElement.lang = "ar";
    document.documentElement.dir = "rtl";
    document.title = isHome ? "متجري MATJARI | أنشئ متجرك الإلكتروني" : `${activePage.title} | متجري MATJARI`;
    let description = document.querySelector('meta[name="description"]');
    if (!description) { description = document.createElement("meta"); description.setAttribute("name","description"); document.head.appendChild(description); }
    description.setAttribute("content", isHome ? "أنشئ متجرك الإلكتروني مع متجري MATJARI. تجربة عربية تبدأ من احتياجات التاجر المحلي، ومجانية عند الإطلاق." : activePage.intro);
  }, [activePage.intro, activePage.title, isHome]);
  return <div dir="rtl" className="min-h-screen bg-white text-ink"><MarketingHeader />
    <main>{isHome ? <HomePage /> : <DetailPage page={activePage} path={isKnown ? path : "/not-found"} />}</main>
    <MarketingFooter />
  </div>;
}
