import { useEffect, useState } from "react";
import BrandLogo from "./BrandLogo";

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
      <a href="/" className="inline-flex shrink-0 items-center gap-2.5" aria-label="MATJARI | متجري">
        <BrandLogo tone="light" />
        <span className="inline-flex items-center gap-2.5 whitespace-nowrap text-[#111111]">
          <span className="text-[19px] font-black leading-none tracking-[.08em]">MATJARI</span>
          <span aria-hidden="true" className="h-6 w-px bg-[#111111]/35" />
          <span dir="rtl" className="text-[19px] font-extrabold leading-none">متجري</span>
        </span>
      </a>
      <nav aria-label="التنقل الرئيسي" className="hidden items-center gap-6 lg:flex">{nav.map(item=><a key={item.href} href={item.href} className="text-sm font-bold text-muted transition hover:text-primary">{item.label}</a>)}</nav>
      <div className="hidden items-center gap-3 sm:flex"><a href="/login" className="px-3 py-2 text-sm font-bold">دخول التاجر</a><ActionLink href="/register">ابدأ مجاناً</ActionLink></div>
      <button type="button" aria-expanded={open} aria-label="فتح القائمة" onClick={()=>setOpen(v=>!v)} className="grid size-10 place-items-center rounded-xl border border-line text-xl lg:hidden">{open ? "×" : "☰"}</button>
    </div>
    {open && <nav aria-label="قائمة الهاتف" className="border-t border-line bg-white px-5 py-4 lg:hidden"><div className="grid gap-3">{[...nav,...moreLinks.map(([label,href])=>({label,href}))].map(item=><a key={item.href} href={item.href} className="py-1 text-sm font-bold" onClick={()=>setOpen(false)}>{item.label}</a>)}<a href="/register" className="mt-2 rounded-xl bg-primary px-4 py-3 text-center text-sm font-bold text-white">ابدأ مجاناً</a></div></nav>}
  </header>;
}
function MarketingFooter() {
  return <footer className="bg-ink text-white">
    <div className="matjari-footer-content mx-auto grid max-w-7xl gap-10 px-5 py-12 text-center md:grid-cols-[1.4fr_1fr_1fr] md:text-right lg:px-10">
      <div className="flex flex-col items-center md:items-start"><a href="/" className="matjari-footer-brand inline-flex items-center gap-2.5" aria-label="MATJARI | متجري"><BrandLogo tone="dark" /><span className="inline-flex items-center gap-2.5 whitespace-nowrap text-white"><span className="text-[19px] font-black leading-none tracking-[.08em]">MATJARI</span><span aria-hidden="true" className="h-6 w-px bg-white/45" /><span dir="rtl" className="text-[19px] font-extrabold leading-none">متجري</span></span></a><p className="matjari-footer-copy mt-4 max-w-sm text-sm leading-7 text-white/70">منصة تساعدك على إنشاء متجرك الإلكتروني وتجهيز حضورك التجاري الرقمي</p><span className="mt-4 inline-flex rounded-full border border-white/20 bg-white/[.06] px-3 py-1.5 text-xs font-bold text-white/85">مجاني عند الإطلاق</span></div>
      <div className="flex flex-col items-center md:items-start"><h3 className="font-extrabold text-white">اكتشف المنصة</h3><div className="mt-4 grid justify-items-center gap-3 md:justify-items-start">{[...nav.slice(1),{label:"الأسعار",href:"/pricing"}].map(x=><a key={x.href} href={x.href} className="text-sm text-white/70 transition hover:text-white">{x.label}</a>)}</div></div>
      <div className="flex flex-col items-center md:items-start"><h3 className="font-extrabold text-white">المساعدة والسياسات</h3><div className="mt-4 grid justify-items-center gap-3 md:justify-items-start">{[["مركز المساعدة","/help"],["الأسئلة الشائعة","/faq"],["تواصل معنا","/contact"],["سياسة الخصوصية","/privacy"],["شروط الاستخدام","/terms"]].map(([label,href])=><a key={href} href={href} className="text-sm text-white/70 transition hover:text-white">{label}</a>)}</div></div>
    </div>
    <div className="border-t border-white/10"><div className="mx-auto flex max-w-7xl flex-col items-center gap-2 px-5 py-5 text-center text-xs text-white/60 sm:flex-row sm:justify-between sm:text-right lg:px-10"><span>© {new Date().getFullYear()} متجري | MATJARI</span><span>صُنع للتجارة الرقمية</span></div></div>
  </footer>;
}
function StatusTag({ status }: { status?: "available" | "planned" | "in-progress" }) {
  if (!status) return null;
  const label = status === "available" ? "متاح حالياً" : status === "planned" ? "ضمن خارطة التطوير" : "قيد الاستكمال";
  return <span className="inline-flex rounded-full bg-red-50 px-3 py-1 text-[11px] font-extrabold text-primary">{label}</span>;
}
function HomePage() {
  const [activeService, setActiveService] = useState(0);
  const [activeFaq, setActiveFaq] = useState(0);
  const serviceItems = [
    { number: "01", title: "متجرك الإلكتروني", description: "واجهة عرض مرتبة لمنتجاتك، قابلة للتكيّف مع نشاطك التجاري.", icon: "▦", detail: "ابدأ باسم متجرك ورابطه، ثم جهّز هويته وأقسامه خطوة بخطوة." },
    { number: "02", title: "إدارة المنتجات", description: "كتالوج منظم لعرض المنتجات والخصائص والصور.", icon: "◇", detail: "هيكل المنتجات والخصائص مصمم ليتسع لاختلاف المجالات التجارية." },
    { number: "03", title: "الطلبات والعملاء", description: "تصور واضح لرحلة الطلب وتفاصيل العملاء.", icon: "↗", detail: "اجمع قنوات استقبال الطلبات وتابع تعاملات العملاء من مساحة واحدة." },
    { number: "04", title: "التوصيل والشحن", description: "إعدادات مرنة لتوصيل الطلبات حسب مناطق خدمتك.", icon: "⌁", detail: "خطط لمناطق التوصيل ورسومها، مع قابلية إضافة مزودي الشحن." },
  ];
  const questions = [
    ["هل استخدام MATJARI مجاني؟", "نعم، المنصة مجانية في مرحلة الإطلاق الأولي، ولا توجد حالياً باقات مدفوعة مفعّلة."],
    ["هل يتم إنشاء المتجر بمجرد التسجيل؟", "لا. تنشئ حسابك أولاً، ثم تنشئ مساحة متجرك وتبدأ خطوات الإعداد."],
    ["هل أحتاج إلى خبرة برمجية؟", "المنصة مصممة لتسهيل إنشاء المتجر وإعداده من خلال واجهات واضحة دون كتابة كود."],
  ];
  return <>
    <section className="relative isolate overflow-hidden bg-[#f5f5f6]">
      <div className="absolute inset-y-0 left-0 -z-10 hidden w-[48%] bg-[#111111] lg:block" />
      <div className="mx-auto grid max-w-7xl items-center gap-10 px-5 pb-14 pt-12 sm:pt-16 lg:min-h-[650px] lg:grid-cols-[1fr_1fr] lg:gap-16 lg:px-10 lg:py-20">
        <div className="order-2 lg:order-1">
          <span className="inline-flex items-center gap-2 rounded-full border border-[#d11a32]/15 bg-white px-4 py-2 text-xs font-extrabold text-[#d11a32]"><span className="size-2 rounded-full bg-[#d11a32]" /> منصة التجارة الإلكترونية العربية</span>
          <h1 className="mt-6 max-w-2xl text-[2.55rem] font-black leading-[1.28] tracking-tight text-[#111] sm:text-5xl lg:text-[3.65rem]">متجرك يبدأ من هنا، <span className="text-[#d11a32]">وتجارتك تكبر بطريقتك.</span></h1>
          <p className="mt-6 max-w-xl text-base leading-8 text-[#66666e] sm:text-lg">أنشئ واجهتك التجارية الرقمية، نظّم منتجاتك، وابدأ تجهيز متجرك بتجربة عربية واضحة صُممت لتناسب نشاطك.</p>
          <div className="mt-8 flex flex-wrap gap-3"><a href="/register" className="inline-flex min-h-12 items-center justify-center rounded-xl bg-[#d11a32] px-6 py-3 text-sm font-extrabold text-white shadow-lg shadow-red-900/15 transition hover:-translate-y-1 hover:bg-[#b9152b]">ابدأ متجرك مجاناً <span className="ms-2">←</span></a><a href="/how-it-works" className="inline-flex min-h-12 items-center justify-center rounded-xl border border-[#dedee2] bg-white px-6 py-3 text-sm font-bold text-[#222] transition hover:border-[#d11a32]">اكتشف طريقة العمل</a></div>
          <div className="mt-8 flex flex-wrap gap-x-6 gap-y-3 text-xs font-semibold text-[#777780]"><span className="flex items-center gap-2"><b className="text-[#d11a32]">✓</b> مجاني عند الإطلاق</span><span className="flex items-center gap-2"><b className="text-[#d11a32]">✓</b> واجهة عربية RTL</span><span className="flex items-center gap-2"><b className="text-[#d11a32]">✓</b> إعداد تدريجي محفوظ</span></div>
        </div>
        <div className="relative order-1 mx-auto w-full max-w-[520px] lg:order-2">
          <div className="absolute -right-5 top-8 h-40 w-40 rounded-full bg-[#d11a32]/15 blur-3xl" />
          <div className="relative rounded-[2rem] bg-[#171719] p-3 shadow-[0_30px_80px_rgba(17,17,17,.2)] sm:p-4">
            <div className="overflow-hidden rounded-[1.45rem] bg-white">
              <div className="flex items-center justify-between border-b border-[#eeeef0] px-5 py-4"><div className="flex items-center gap-3"><span className="grid size-10 place-items-center rounded-xl bg-[#d11a32] text-lg font-black text-white">م</span><div><b className="block text-sm text-[#111]">مساحة متجري</b><span className="text-[10px] text-[#888]">لوحة التاجر</span></div></div><span className="rounded-full bg-[#fff0f2] px-3 py-1.5 text-[10px] font-bold text-[#d11a32]">معاينة توضيحية</span></div>
              <div className="p-4 sm:p-6">
                <div className="flex items-center justify-between"><div><span className="text-xs text-[#999]">مرحباً بك</span><h2 className="mt-1 text-xl font-black text-[#171717]">جهّز متجرك للنمو</h2></div><span className="grid size-10 place-items-center rounded-full bg-[#f5f5f6] text-xl">⌂</span></div>
                <div className="mt-5 grid grid-cols-3 gap-2"><div className="rounded-xl bg-[#fff1f3] p-3"><span className="text-[10px] font-bold text-[#d11a32]">01</span><b className="mt-2 block text-xs text-[#222]">النشاط</b></div><div className="rounded-xl bg-[#f5f5f6] p-3"><span className="text-[10px] font-bold text-[#d11a32]">02</span><b className="mt-2 block text-xs text-[#222]">الهوية</b></div><div className="rounded-xl bg-[#f5f5f6] p-3"><span className="text-[10px] font-bold text-[#d11a32]">03</span><b className="mt-2 block text-xs text-[#222]">القالب</b></div></div>
                <div className="mt-4 rounded-2xl bg-[#111] p-4 text-white"><div className="flex items-center justify-between"><span className="text-xs text-white/65">تقدم إعداد المتجر</span><b className="text-sm text-[#ff5268]">40%</b></div><div className="mt-3 h-2 overflow-hidden rounded-full bg-white/15"><div className="h-full w-2/5 rounded-full bg-[#d11a32]" /></div><div className="mt-3 flex justify-between text-[10px] text-white/55"><span>خطوات الإعداد</span><span>تصور تجريبي</span></div></div>
                <div className="mt-4 grid grid-cols-2 gap-3"><div className="rounded-xl border border-[#eeeef0] p-3"><span className="text-[10px] text-[#999]">نشاطك التجاري</span><b className="mt-1 block text-xs text-[#222]">اختر مجال متجرك</b></div><div className="rounded-xl border border-[#eeeef0] p-3"><span className="text-[10px] text-[#999]">تصميم المتجر</span><b className="mt-1 block text-xs text-[#222]">قالب مناسب لنشاطك</b></div></div>
              </div>
            </div>
          </div>
          <div className="mt-3 text-center text-[10px] text-[#999]">تصميم توضيحي للواجهة — لا يمثل بيانات متجر حقيقي</div>
        </div>
      </div>
    </section>

    <section className="bg-white py-16 sm:py-20"><div className="mx-auto max-w-7xl px-5 lg:px-10">
      <div className="mx-auto max-w-2xl text-center"><span className="text-xs font-black tracking-wide text-[#d11a32]">تجربة متكاملة لتجارتك</span><h2 className="mt-3 text-3xl font-black leading-tight text-[#111] sm:text-4xl">كل ما تحتاجه لبناء حضورك التجاري</h2><p className="mt-4 text-sm leading-8 text-[#777780] sm:text-base">من أول خطوة في إنشاء المتجر، إلى تنظيم تفاصيله وتجهيز تجربة عملائك.</p></div>
      <div className="mt-10 grid gap-4 sm:grid-cols-2 lg:grid-cols-4">{[["01","إنشاء المتجر","أنشئ مساحة مستقلة تحمل اسم تجارتك."],["02","هوية نشاطك","هيّئ بنية متجرك بما يناسب مجالك."],["03","عرض المنتجات","جهّز كتالوجك بصورة واضحة ومنظمة."],["04","إدارة تجارتك","تابع إعداد المتجر من مساحة واحدة."]].map(([n,t,d])=><article key={n} className="group rounded-2xl border border-[#ececef] bg-white p-6 transition duration-300 hover:-translate-y-1 hover:border-[#d11a32]/35 hover:shadow-xl hover:shadow-black/5"><span className="grid size-11 place-items-center rounded-xl bg-[#fff0f2] text-sm font-black text-[#d11a32]">{n}</span><h3 className="mt-5 text-lg font-black text-[#171717]">{t}</h3><p className="mt-3 text-sm leading-7 text-[#777780]">{d}</p><span className="mt-6 block text-xl text-[#d11a32] transition group-hover:-translate-x-1">←</span></article>)}</div>
    </div></section>

    <section className="overflow-hidden bg-[#f5f5f6] py-16 sm:py-20"><div className="mx-auto max-w-7xl px-5 lg:px-10">
      <div className="grid items-center gap-10 lg:grid-cols-[.8fr_1.2fr]"><div><span className="text-xs font-black text-[#d11a32]">منظومة متجرك</span><h2 className="mt-3 text-3xl font-black leading-tight text-[#111] sm:text-4xl">أدوات تجارتك في مكان واحد</h2><p className="mt-4 text-sm leading-8 text-[#777780]">اختر الخدمة واستكشف كيف تتكامل مكونات متجرك. بعض الإمكانات ما زالت ضمن خطة التطوير، وستظهر بوضوح قبل تفعيلها.</p><div className="mt-7 flex flex-wrap gap-2">{serviceItems.map((item,index)=><button key={item.number} type="button" onClick={()=>setActiveService(index)} aria-pressed={activeService===index} className={activeService===index?"rounded-full bg-[#d11a32] px-4 py-2.5 text-xs font-bold text-white shadow-md shadow-red-900/15":"rounded-full border border-[#e5e5e8] bg-white px-4 py-2.5 text-xs font-bold text-[#555] transition hover:border-[#d11a32]"}>{item.title}</button>)}</div></div>
        <div className="grid gap-4 sm:grid-cols-[.85fr_1.15fr]"><div className="flex min-h-64 flex-col justify-between rounded-[1.7rem] bg-[#171719] p-6 text-white sm:p-8"><span className="grid size-12 place-items-center rounded-2xl bg-[#d11a32] text-2xl">{serviceItems[activeService].icon}</span><div><span className="text-xs font-bold text-[#ff6578]">{serviceItems[activeService].number} / خدمات MATJARI</span><h3 className="mt-3 text-2xl font-black">{serviceItems[activeService].title}</h3><p className="mt-3 text-sm leading-7 text-white/65">{serviceItems[activeService].detail}</p></div></div>
          <div className="rounded-[1.7rem] border border-[#e7e7ea] bg-white p-6 sm:p-8"><div className="flex items-center justify-between"><span className="text-xs font-bold text-[#999]">داخل مساحة التاجر</span><span className="rounded-full bg-[#fff0f2] px-3 py-1 text-[10px] font-bold text-[#d11a32]">تصور للواجهة</span></div><div className="mt-7 space-y-3">{["نظرة عامة","المنتجات والتصنيفات","الطلبات والعملاء","التوصيل والإعدادات"].map((label,index)=><div key={label} className="flex items-center gap-3 rounded-xl bg-[#f7f7f8] p-3"><span className={index===activeService?"grid size-9 place-items-center rounded-lg bg-[#d11a32] text-sm text-white":"grid size-9 place-items-center rounded-lg bg-white text-sm text-[#d11a32]"}>{["⌂","▦","↗","⌁"][index]}</span><span className="flex-1 text-xs font-bold text-[#333]">{label}</span><span className="text-xs text-[#aaa]">←</span></div>)}</div><p className="mt-5 text-xs leading-6 text-[#999]">{serviceItems[activeService].description}</p></div>
        </div>
      </div>
    </div></section>

    <section className="bg-white py-16 sm:py-20"><div className="mx-auto max-w-7xl px-5 lg:px-10"><div className="flex flex-wrap items-end justify-between gap-4"><div><span className="text-xs font-black text-[#d11a32]">قوالب حسب المجال</span><h2 className="mt-3 text-3xl font-black text-[#111] sm:text-4xl">كل نشاط له طريقة عرض تناسبه</h2><p className="mt-3 text-sm leading-7 text-[#777780]">ابدأ من بنية متجر تراعي طبيعة المنتجات التي تقدمها.</p></div><a href="/templates" className="text-sm font-extrabold text-[#d11a32]">استكشف القوالب ←</a></div>
      <div className="mt-8 grid gap-3 sm:grid-cols-2 lg:grid-cols-3">{industries.map(([name,href],i)=><a key={href} href={href} className="group flex min-h-28 items-center justify-between rounded-2xl border border-[#ececef] bg-white p-5 transition hover:-translate-y-1 hover:border-[#d11a32]/40 hover:shadow-lg hover:shadow-black/5"><span><span className="text-[11px] font-black text-[#d11a32]">0{i+1} / MATJARI</span><b className="mt-2 block text-base text-[#171717]">{name}</b></span><span className="grid size-10 place-items-center rounded-full bg-[#f6f6f7] text-lg text-[#555] transition group-hover:bg-[#d11a32] group-hover:text-white">←</span></a>)}</div>
    </div></section>

    <section className="bg-[#f5f5f6] py-16 sm:py-20"><div className="mx-auto grid max-w-7xl gap-10 px-5 lg:grid-cols-[.8fr_1.2fr] lg:px-10"><div><span className="text-xs font-black text-[#d11a32]">أسئلة شائعة</span><h2 className="mt-3 text-3xl font-black text-[#111] sm:text-4xl">قبل أن تبدأ متجرك</h2><p className="mt-4 text-sm leading-8 text-[#777780]">إجابات مختصرة تساعدك على معرفة ما ينتظرك في مرحلة الإطلاق الأولي.</p><a href="/faq" className="mt-6 inline-flex text-sm font-bold text-[#d11a32]">كل الأسئلة والأجوبة ←</a></div><div className="space-y-3">{questions.map(([question,answer],index)=><div key={question} className="overflow-hidden rounded-2xl border border-[#e7e7ea] bg-white"><button type="button" aria-expanded={activeFaq===index} onClick={()=>setActiveFaq(activeFaq===index?-1:index)} className="flex w-full items-center justify-between gap-4 p-5 text-right"><span className="text-sm font-extrabold text-[#222]">{question}</span><span className="grid size-8 shrink-0 place-items-center rounded-full bg-[#fff0f2] text-lg text-[#d11a32]">{activeFaq===index?"−":"+"}</span></button>{activeFaq===index&&<p className="border-t border-[#f0f0f2] px-5 py-4 text-sm leading-7 text-[#777780]">{answer}</p>}</div>)}</div></div></section>

    <section className="matjari-cta-section bg-[#f5f5f6] px-5 py-16 sm:py-20"><div className="matjari-cta-card mx-auto flex max-w-7xl flex-col items-center justify-between gap-8 rounded-[2rem] border border-[#a91429]/20 p-7 text-center text-white sm:p-10 lg:flex-row lg:items-center lg:px-12 lg:text-right"><div className="flex flex-col items-center lg:items-start"><span className="inline-flex rounded-full border border-white/25 bg-white/10 px-3 py-1.5 text-xs font-bold text-white">ابدأ الآن</span><h2 className="mt-4 max-w-2xl text-3xl font-black leading-tight text-white sm:text-4xl">حوّل فكرتك التجارية إلى متجر إلكتروني</h2><p className="mt-4 text-sm leading-7 text-white/90">أنشئ حسابك مجاناً وابدأ تجهيز مساحة متجرك خطوة بخطوة</p><p className="mt-3 text-xs font-semibold text-white/80">مجاني في مرحلة الإطلاق الأولي · لا توجد باقات مدفوعة حالياً</p></div><a href="/register" className="inline-flex min-h-12 w-full shrink-0 items-center justify-center rounded-xl px-7 py-3 text-sm font-extrabold transition hover:-translate-y-1 sm:w-auto">إنشاء حساب مجاني <span className="ms-2" aria-hidden="true">←</span></a></div></section>
  </>;
}
function DetailPage({ page, path }: { page: Page; path: string }) {
  const industry = industryNames[path];
  const sections = industry ? [
    {title:"واجهة تناسب منتجاتك",body:"رتّب المنتجات والتصنيفات في بنية واضحة تساعد العميل على اكتشاف ما تقدمه.",status:"planned" as const},
    {title:"هوية تعكس نشاطك",body:"اختر النشاط المناسب لتجهيز ملف تصميم أولي يتلاءم مع طبيعة المجال.",status:"available" as const},
    {title:"رحلة طلب أكثر وضوحاً",body:"خطط لتجربة متكاملة تبدأ من استعراض المنتجات وتصل إلى التواصل واستلام الطلب.",status:"planned" as const},
    {title:"إعداد تدريجي",body:"ابدأ بالأساسيات واحفظ تقدمك ثم عد لإكمال بقية الإعدادات.",status:"available" as const},
  ] : page.sections;
  return <>
    <section className="relative isolate overflow-hidden bg-[#111] text-white">
      <div className="absolute -left-28 -top-28 -z-10 size-96 rounded-full bg-[#d11a32]/20 blur-3xl" />
      <div className="mx-auto grid max-w-7xl items-center gap-10 px-5 py-14 sm:py-20 lg:grid-cols-[1.1fr_.9fr] lg:px-10 lg:py-24">
        <div><span className="inline-flex rounded-full border border-white/15 bg-white/5 px-4 py-2 text-xs font-bold text-[#ff6578]">{industry ? "حلول حسب النشاط" : page.eyebrow}</span>
          <h1 className="mt-6 max-w-3xl text-4xl font-black leading-[1.3] sm:text-5xl">{industry ? "متجرك " + industry + " يبدأ من هنا" : page.title}</h1>
          <p className="mt-5 max-w-2xl text-sm leading-8 text-white/65 sm:text-base">{industry ? "سواء كنت تدير " + industry + "، تساعدك MATJARI على بناء حضور رقمي منظم. اختر نشاطك وجهّز متجرك تدريجياً مع تطور أدوات المنصة." : page.intro}</p>
          <div className="mt-8 flex flex-wrap gap-3"><a href="/register" className="inline-flex items-center rounded-xl bg-[#d11a32] px-6 py-3 text-sm font-extrabold text-white transition hover:-translate-y-1 hover:bg-[#b9152b]">ابدأ مجاناً ←</a><a href="/how-it-works" className="inline-flex items-center rounded-xl border border-white/20 px-6 py-3 text-sm font-bold text-white transition hover:bg-white/10">كيف تعمل المنصة؟</a></div>
        </div>
        <div className="relative mx-auto w-full max-w-md"><div className="rounded-[2rem] border border-white/10 bg-white/[.06] p-4 shadow-2xl"><div className="rounded-[1.4rem] bg-white p-5 text-[#111]"><div className="flex items-center justify-between border-b border-[#eee] pb-4"><div className="flex items-center gap-3"><span className="grid size-10 place-items-center rounded-xl bg-[#d11a32] font-black text-white">م</span><div><b className="block text-sm">مساحة متجرك</b><span className="text-[10px] text-[#999]">MATJARI WORKSPACE</span></div></div><span className="rounded-full bg-[#fff0f2] px-3 py-1 text-[10px] font-bold text-[#d11a32]">معاينة</span></div><div className="mt-5 grid grid-cols-2 gap-3">{["إعداد المتجر","هوية النشاط","قالب المتجر","المنتجات"].map((label,index)=><div key={label} className="rounded-xl bg-[#f6f6f7] p-4"><span className="text-xs font-black text-[#d11a32]">0{index+1}</span><b className="mt-2 block text-xs">{label}</b></div>)}</div><div className="mt-4 rounded-xl bg-[#111] p-4 text-white"><span className="text-[10px] text-white/55">مساحة التاجر</span><p className="mt-2 text-lg font-black">كل تجارتك في مكان واحد</p><div className="mt-4 h-1.5 rounded-full bg-white/15"><div className="h-full w-2/5 rounded-full bg-[#d11a32]" /></div></div></div></div><p className="mt-3 text-center text-[10px] text-white/35">تصور توضيحي وليس لقطة من نظام تشغيل فعلي</p></div>
      </div>
    </section>
    <section className="bg-white py-14 sm:py-20"><div className="mx-auto max-w-7xl px-5 lg:px-10">
      <div className="mb-9 flex flex-wrap items-end justify-between gap-4"><div><span className="text-xs font-black text-[#d11a32]">اكتشف التفاصيل</span><h2 className="mt-3 text-3xl font-black text-[#111] sm:text-4xl">{industry ? "كيف تخدم MATJARI نشاطك؟" : "مكونات التجربة"}</h2></div><span className="rounded-full bg-[#f5f5f6] px-4 py-2 text-xs font-bold text-[#777]">{sections.length} عناصر</span></div>
      <div className="grid gap-4 sm:grid-cols-2">{sections.map((section,i)=><article key={section.title} className="group rounded-[1.5rem] border border-[#e9e9ec] bg-white p-6 transition duration-300 hover:-translate-y-1 hover:border-[#d11a32]/30 hover:shadow-xl hover:shadow-black/5 sm:p-8"><div className="flex items-center justify-between"><span className="grid size-11 place-items-center rounded-xl bg-[#fff0f2] text-sm font-black text-[#d11a32]">0{i+1}</span><StatusTag status={section.status} /></div><h2 className="mt-6 text-xl font-black text-[#171717]">{section.title}</h2><p className="mt-3 text-sm leading-8 text-[#777780]">{section.body}</p>{section.points && <ul className="mt-5 grid gap-3">{section.points.map(point=><li key={point} className="flex items-start gap-3 text-sm text-[#555]"><span className="mt-0.5 font-black text-[#d11a32]">✓</span>{point}</li>)}</ul>}<span className="mt-7 block text-lg text-[#d11a32] transition group-hover:-translate-x-1">←</span></article>)}</div>
      <div className="mt-12 grid items-center gap-5 rounded-[1.75rem] bg-[#f5f5f6] p-7 sm:p-9 lg:grid-cols-[1fr_auto]"><div><span className="text-xs font-black text-[#d11a32]">خطوتك التالية</span><h2 className="mt-2 text-2xl font-black text-[#111]">هل أنت مستعد للبدء؟</h2><p className="mt-2 text-sm leading-7 text-[#777780]">أنشئ حسابك، ثم أنشئ مساحة متجرك وأكمل الإعداد وفق الخطوات المتاحة.</p></div><a href="/register" className="inline-flex items-center justify-center rounded-xl bg-[#d11a32] px-6 py-3 text-sm font-bold text-white">إنشاء حساب مجاني ←</a></div>
    </div></section>
  </>;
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
