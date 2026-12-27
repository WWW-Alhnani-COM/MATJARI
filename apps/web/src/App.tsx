import { useCallback, useEffect, useMemo, useRef, useState } from "react";
import type { FormEvent } from "react";
import MarketingSite from "./MarketingSite";
import BrandLogo from "./BrandLogo";
import OrdersWorkspace from "./OrdersWorkspace";
import StorefrontPreview from "./StorefrontPreview";
import { MerchantOverview, MerchantProductsWorkspace } from "./MerchantDashboardPages";
import { getMerchantNavigation, getMerchantRoute, resolveMerchantRoute } from "./MerchantRoutes";
import MerchantRoutePage from "./MerchantRoutePage";
import CustomersWorkspace from "./CustomersWorkspace";
import MerchantShippingContactWorkspace from "./MerchantShippingContactWorkspace";
import MerchantSettingsNotificationsWorkspace from "./MerchantSettingsNotificationsWorkspace";
import MerchantActivitySeoWorkspace from "./MerchantActivitySeoWorkspace";
import PublicStorefrontPage from "./PublicStorefrontPage";

type AuthUser = { id: string; email: string; emailVerified: boolean; status: string };
type OnboardingStep = { stepKey: string; sortOrder: number; status: "pending" | "in_progress" | "deferred" | "completed"; isRequired: boolean; updatedAt: string; completedAt: string | null };
type OnboardingProgress = { storeId: string; totalSteps: number; completedSteps: number; completionPercent: number; steps: OnboardingStep[] };
type StoreCreated = { storeId: string; slug: string; name: string; status: string; storefrontUrl?: string | null };
type ActivityOption = { id: string; parentId: string | null; key: string; level: number; nameAr: string; nameEn: string; name: string; isSelectable: boolean; sortOrder: number };
type SelectedActivity = { activityCategoryId: string; key: string; level: number; nameAr: string; nameEn: string; isActive: boolean };
type StoreIdentity = { storeId: string; name: string; description: string | null };
type PublishReadiness = { storeId: string; storeStatus: string; storeSlug: string; canPublish: boolean; checks: { key: string; label: string; isReady: boolean; message: string; isRequired: boolean }[] };
type StoreProduct = { productId: string; slug: string; name: string; description: string | null; price: number; compareAtPrice: number | null; currency: string; sku: string | null; attributes: Record<string, unknown>; status: string };
type ContactMethod = { contactMethodId: string; methodType: string; label: string; value: string; isPrimary: boolean; isActive: boolean };
type DeliveryRegion = { deliveryRegionId: string; regionKey: string; name: string; fee: number; currency: string; minDays: number; maxDays: number; isActive: boolean };
type StorePreview = { previewId: string; storeName: string; storeSlug: string; templateKey: string | null; configurationFingerprint: string; createdAt: string; expiresAt: string; products: { productId: string; slug: string; name: string; description: string | null; price: number; currency: string; attributesJson: string }[]; contactMethods: { contactMethodId: string; methodType: string; label: string; value: string; isPrimary: boolean }[]; deliveryRegions: { deliveryRegionId: string; regionKey: string; name: string; fee: number; currency: string; minDays: number; maxDays: number }[] };
type TemplateDesign = { templateKey: string; nameAr: string; nameEn: string; activityProfileKey: string; version: number; templateDefinition: { baseSections: string[]; sections: { key: string; labelAr: string; labelEn: string }[]; activityProfiles: Record<string, { sections: string[] }> }; designConfig: Record<string, unknown> };
const MERCHANT_ICON_GLYPHS: Record<string, string> = {
  "layout-dashboard": "▦", "shopping-bag": "▱", "package-x": "▧", package: "▣",
  "package-plus": "⊞", folders: "▤", "badge-check": "✓", warehouse: "▥",
  "clipboard-list": "☷", users: "♧", "ticket-percent": "%", megaphone: "◁",
  store: "▣", palette: "◉", "panels-top-left": "▦", eye: "◎", globe: "◉",
  truck: "▰", "messages-square": "▱", "user-round-plus": "⊕", "shield-check": "◇",
  "chart-no-axes-combined": "⌁", "chart-column": "▥", "chart-bar": "▤",
  bell: "♢", history: "↶", settings: "⚙", search: "⌕", "shopping-cart": "⌑",
};

const API = (import.meta.env.VITE_API_BASE_URL ?? "").replace(/\/$/, "");

function resolveStorefrontUrl(value: string): string | null {
  try {
    const url = new URL(value, window.location.origin);
    return url.protocol === "http:" || url.protocol === "https:" ? url.toString() : null;
  } catch {
    return null;
  }
}
const labels: Record<string, string> = {
  store_created: "إنشاء المتجر", activity: "اختيار النشاط التجاري", store_identity: "بيانات المتجر",
  template: "اختيار القالب الذكي", visual_identity: "الهوية البصرية", first_product: "إضافة أول منتج",
  contact: "بيانات التواصل وواتساب", delivery: "إعداد التوصيل", preview: "معاينة المتجر", publish: "نشر المتجر",
};
const descriptions: Record<string, string> = {
  store_created: "تم إنشاء مساحة متجرك بنجاح.",
  activity: "حدد المجال الذي تعمل فيه ليتم تهيئة تجربة متجرك.",
  store_identity: "أضف اسم المتجر ووصفه وشعاره.",
  template: "اختر القالب الافتراضي المناسب لنشاطك.",
  visual_identity: "خصص ألوان متجرك وخطوطه وصوره.",
  first_product: "ابدأ بإضافة منتج واحد على الأقل.",
  contact: "وسائل التواصل اختيارية، لكنها موصى بها لتسهيل تواصل العملاء معك.",
  delivery: "إعداد مناطق التوصيل ورسومها اختياري، لكنه موصى به لتوضيح خيارات الشحن للعملاء.",
  preview: "راجع شكل المتجر قبل إتاحته للزوار.",
  publish: "انشر المتجر بعد استكمال متطلبات الإطلاق.",
};
async function readError(response: Response) {
  const data = await response.json().catch(() => null);
  if (data?.errors) return Object.values(data.errors).flat().join(" ");
  return data?.error ?? data?.title ?? "تعذر إكمال العملية. تحقق من اتصال الخادم وحاول مجدداً.";
}
async function csrfHeaders() {
  const response = await fetch(`${API}/api/v1/auth/csrf`, { credentials: "include" });
  if (!response.ok) throw new Error("تعذر الحصول على رمز حماية الطلب. تحقق من اتصال API.");
  const data = await response.json();
  return { "Content-Type": "application/json", "X-CSRF-TOKEN": data.requestToken as string };
}
export default function App() {
  const [user, setUser] = useState<AuthUser | null>(null);
  const [authMode, setAuthMode] = useState<"login" | "register">("register");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [storeName, setStoreName] = useState("");
  const [slug, setSlug] = useState("");
  const [store, setStore] = useState<StoreCreated | null>(null);
  const [progress, setProgress] = useState<OnboardingProgress | null>(null);
  const [publishReadiness, setPublishReadiness] = useState<PublishReadiness | null>(null);
  const [previewSummary, setPreviewSummary] = useState<StorePreview | null>(null);
  const [products, setProducts] = useState<StoreProduct[]>([]);
  const [productName, setProductName] = useState("");
  const [productSlug, setProductSlug] = useState("");
  const [productPrice, setProductPrice] = useState("");
  const [contactMethods, setContactMethods] = useState<ContactMethod[]>([]);
  const [contactType, setContactType] = useState("whatsapp");
  const [contactLabel, setContactLabel] = useState("واتساب");
  const [contactValue, setContactValue] = useState("");
  const [deliveryRegions, setDeliveryRegions] = useState<DeliveryRegion[]>([]);
  const [deliveryRegionName, setDeliveryRegionName] = useState("");
  const [deliveryRegionKey, setDeliveryRegionKey] = useState("");
  const [deliveryFee, setDeliveryFee] = useState("");
  const [deliveryMinDays, setDeliveryMinDays] = useState("1");
  const [deliveryMaxDays, setDeliveryMaxDays] = useState("3");
  const [brandColor, setBrandColor] = useState("#111111");
  const [accentColor, setAccentColor] = useState("#D11A32");
  const [fontFamily, setFontFamily] = useState("Cairo");
  const [logoUrl, setLogoUrl] = useState("");
  const [coverImageUrl, setCoverImageUrl] = useState("");
  const [activities, setActivities] = useState<ActivityOption[]>([]);
  const [selectedActivityId, setSelectedActivityId] = useState("");
  const [savedActivity, setSavedActivity] = useState<SelectedActivity | null>(null);
  const [activityLocale, setActivityLocale] = useState<"ar" | "en">("ar");
  const [activityLoading, setActivityLoading] = useState(false);
  const [activityError, setActivityError] = useState("");
  const activityRequestId = useRef(0);
  const [identityName, setIdentityName] = useState("");
  const [identityDescription, setIdentityDescription] = useState("");
  const [templateDesign, setTemplateDesign] = useState<TemplateDesign | null>(null);
  const [busy, setBusy] = useState(false);
  const [identitySaveStatus, setIdentitySaveStatus] = useState<"idle" | "saving" | "saved" | "error">("idle");
  const [designSaveStatus, setDesignSaveStatus] = useState<"idle" | "saving" | "saved" | "error">("idle");
  const hydratedStoreId = useRef("");
  const identitySavedSnapshot = useRef("");
  const designSavedSnapshot = useRef("");
  const identitySaveTimer = useRef<ReturnType<typeof setTimeout> | null>(null);
  const designSaveTimer = useRef<ReturnType<typeof setTimeout> | null>(null);
  const identitySaveInFlight = useRef(false);
  const designSaveInFlight = useRef(false);
  const identityQueuedSnapshot = useRef<string | null>(null);
  const designQueuedSnapshot = useRef<string | null>(null);
  const identityCurrentSnapshot = useRef("");
  const designCurrentSnapshot = useRef("");
  const [error, setError] = useState("");
  const [notice, setNotice] = useState("");
  const [workspaceNavOpen, setWorkspaceNavOpen] = useState(false);
  const [workspaceNavCollapsed, setWorkspaceNavCollapsed] = useState(false);
  const [workspaceActiveStep, setWorkspaceActiveStep] = useState("");
  const [workspaceView, setWorkspaceView] = useState(() => resolveMerchantRoute(window.location.pathname)?.id ?? "overview");
  const navigateWorkspace = useCallback((view: string) => {
    const route = getMerchantRoute(view);
    if (!route) return;
    setWorkspaceView(route.id);
    if (window.location.pathname !== route.path) window.history.pushState({}, "", route.path);
  }, []);
  useEffect(() => {
    if (!workspaceNavOpen) return;
    const closeOnEscape = (event: KeyboardEvent) => {
      if (event.key === "Escape") setWorkspaceNavOpen(false);
    };
    window.addEventListener("keydown", closeOnEscape);
    return () => window.removeEventListener("keydown", closeOnEscape);
  }, [workspaceNavOpen]);

  useEffect(() => {
    const syncWorkspaceRoute = () => {
      setWorkspaceView(resolveMerchantRoute(window.location.pathname)?.id ?? "overview");
      setWorkspaceNavOpen(false);
    };
    window.addEventListener("popstate", syncWorkspaceRoute);
    return () => window.removeEventListener("popstate", syncWorkspaceRoute);
  }, []);
  useEffect(() => {
    if (workspaceView !== "setup" || !workspaceActiveStep) return;
    document.getElementById("workspace-step-" + workspaceActiveStep)?.scrollIntoView({ behavior: "smooth", block: "start" });
  }, [workspaceView, workspaceActiveStep]);

  const loadProgress = useCallback(async (storeId: string) => {
    const response = await fetch(`${API}/api/v1/merchant/stores/${storeId}/onboarding`, { credentials: "include" });
    if (!response.ok) throw new Error(await readError(response));
    setProgress(await response.json());
  }, []);

  const loadPublishReadiness = useCallback(async (storeId: string) => {
    const response = await fetch(`${API}/api/v1/merchant/stores/${storeId}/publish-readiness`, { credentials: "include" });
    if (!response.ok) throw new Error(await readError(response));
    setPublishReadiness(await response.json());
  }, []);

  const restoreStore = useCallback(async (storeId: string) => {
    const [overviewResponse, progressResponse, activityResponse, identityResponse, designResponse, readinessResponse, productsResponse, contactsResponse, deliveryResponse, previewResponse] = await Promise.all([
      fetch(`${API}/api/v1/merchant/stores/${storeId}/overview`, { credentials: "include" }),
      fetch(`${API}/api/v1/merchant/stores/${storeId}/onboarding`, { credentials: "include" }),
      fetch(`${API}/api/v1/merchant/stores/${storeId}/activity`, { credentials: "include" }),
      fetch(`${API}/api/v1/merchant/stores/${storeId}/identity`, { credentials: "include" }),
      fetch(`${API}/api/v1/merchant/stores/${storeId}/design`, { credentials: "include" }),
      fetch(`${API}/api/v1/merchant/stores/${storeId}/publish-readiness`, { credentials: "include" }),
      fetch(`${API}/api/v1/merchant/stores/${storeId}/products`, { credentials: "include" }),
      fetch(`${API}/api/v1/merchant/stores/${storeId}/contact-methods`, { credentials: "include" }),
      fetch(`${API}/api/v1/merchant/stores/${storeId}/delivery-regions`, { credentials: "include" }),
      fetch(`${API}/api/v1/merchant/stores/${storeId}/preview`, { credentials: "include" }),
    ]);
    if (!overviewResponse.ok) throw new Error(await readError(overviewResponse));
    if (!progressResponse.ok) throw new Error(await readError(progressResponse));
    if (!identityResponse.ok) throw new Error(await readError(identityResponse));
    if (!readinessResponse.ok) throw new Error(await readError(readinessResponse));
    if (!productsResponse.ok) throw new Error(await readError(productsResponse));
    if (!contactsResponse.ok) throw new Error(await readError(contactsResponse));
    if (!deliveryResponse.ok) throw new Error(await readError(deliveryResponse));
    if (previewResponse.status !== 204 && !previewResponse.ok) throw new Error(await readError(previewResponse));
    setStore(await overviewResponse.json());
    setPublishReadiness(await readinessResponse.json());
    setProducts(await productsResponse.json());
    setContactMethods(await contactsResponse.json());
    setDeliveryRegions(await deliveryResponse.json());
    setPreviewSummary(previewResponse.status === 204 ? null : await previewResponse.json());
    setProgress(await progressResponse.json());
    const identity: StoreIdentity = await identityResponse.json();
    const identitySnapshot = JSON.stringify({ name: identity.name, description: identity.description ?? "" });
    identitySavedSnapshot.current = identitySnapshot;
    identityCurrentSnapshot.current = identitySnapshot;
    setIdentitySaveStatus("saved");
    setIdentityName(identity.name);
    setIdentityDescription(identity.description ?? "");
    if (designResponse.status === 204) {
      designSavedSnapshot.current = "";
      designCurrentSnapshot.current = "";
      setDesignSaveStatus("idle");
      setTemplateDesign(null);
    }
    else {
      if (!designResponse.ok) throw new Error(await readError(designResponse));
      const design: TemplateDesign = await designResponse.json();
      setTemplateDesign(design);
      const overrides = (design.designConfig?.overrides ?? {}) as Record<string, string | undefined>;
      setBrandColor(overrides.brandColor ?? "#111111");
      setAccentColor(overrides.accentColor ?? "#D11A32");
      setFontFamily(overrides.fontFamily ?? "Cairo");
      setLogoUrl(overrides.logoUrl ?? "");
      setCoverImageUrl(overrides.coverImageUrl ?? "");
      const designSnapshot = JSON.stringify({
        brandColor: overrides.brandColor ?? "#111111",
        accentColor: overrides.accentColor ?? "#D11A32",
        fontFamily: overrides.fontFamily ?? "Cairo",
        logoUrl: overrides.logoUrl ?? "",
        coverImageUrl: overrides.coverImageUrl ?? "",
      });
      designSavedSnapshot.current = designSnapshot;
      designCurrentSnapshot.current = designSnapshot;
      setDesignSaveStatus("saved");
    }
    hydratedStoreId.current = storeId;
    if (activityResponse.status === 204) {
      setSavedActivity(null);
      setSelectedActivityId("");
    } else {
      if (!activityResponse.ok) throw new Error(await readError(activityResponse));
      const selected: SelectedActivity = await activityResponse.json();
      setSavedActivity(selected);
      setSelectedActivityId(selected.activityCategoryId);
    }
  }, []);

  const loadActivityCatalog = useCallback(async (locale: "ar" | "en") => {
    const requestId = ++activityRequestId.current;
    setActivityLoading(true); setActivityError("");
    try {
      const response = await fetch(`${API}/api/v1/catalog/activities?locale=${locale}&scope=main`);
      if (!response.ok) throw new Error(await readError(response));
      const catalog = await response.json() as { items: ActivityOption[] };
      if (requestId === activityRequestId.current) setActivities(catalog.items ?? []);
    } catch (e) {
      if (requestId === activityRequestId.current) setActivityError(e instanceof Error ? e.message : "تعذر تحميل تصنيفات الأنشطة.");
    } finally {
      if (requestId === activityRequestId.current) setActivityLoading(false);
    }
  }, []);

  useEffect(() => {
    if (store?.storeId) void loadActivityCatalog(activityLocale);
  }, [store?.storeId, activityLocale, loadActivityCatalog]);

  useEffect(() => {
    if (!selectedActivityId || activities.length === 0) return;
    const selected = activities.find(item => item.id === selectedActivityId);
    if (!selected) return;
  }, [selectedActivityId, activities]);

  const primaryActivities = activities.filter(item => item.level === 1 && item.parentId === null);
  const selectedActivity = activities.find(item => item.id === selectedActivityId);
  const canSaveActivity = Boolean(selectedActivity?.isSelectable && selectedActivity.level === 1 && selectedActivity.parentId === null);

  useEffect(() => {
    let active = true;
    fetch(`${API}/api/v1/auth/me`, { credentials: "include" })
      .then(async response => response.ok ? response.json() : null)
      .then(async data => {
        if (!active || !data) return;
        setUser(data);
        const savedStore = localStorage.getItem("matjari:active-store");
        if (savedStore) {
          try { await restoreStore(savedStore); }
          catch { localStorage.removeItem("matjari:active-store"); }
        }
      })
      .catch(() => undefined);
    return () => { active = false; };
  }, [restoreStore]);

  const submitAuth = async (event: FormEvent) => {
    event.preventDefault(); setBusy(true); setError(""); setNotice("");
    try {
      const response = await fetch(`${API}/api/v1/auth/${authMode === "register" ? "register" : "login"}`, {
        method: "POST", credentials: "include", headers: await csrfHeaders(),
        body: JSON.stringify({ email, password }),
      });
      if (!response.ok) throw new Error(await readError(response));
      const data = await response.json();
      setUser(data); setPassword("");
      if (authMode === "login") {
        const savedStore = localStorage.getItem("matjari:active-store");
        if (savedStore) await restoreStore(savedStore);
      }
      setNotice(authMode === "register" ? "تم إنشاء الحساب. يمكنك الآن إنشاء متجرك." : "تم تسجيل الدخول بنجاح.");
    } catch (e) { setError(e instanceof Error ? e.message : "حدث خطأ غير متوقع."); }
    finally { setBusy(false); }
  };

  const createStore = async (event: React.FormEvent) => {
    event.preventDefault(); setBusy(true); setError(""); setNotice("");
    try {
      const response = await fetch(`${API}/api/v1/merchant/stores/`, {
        method: "POST", credentials: "include", headers: await csrfHeaders(),
        body: JSON.stringify({ name: storeName, slug, defaultCurrency: "YER", defaultLocale: "ar-YE" }),
      });
      if (!response.ok) throw new Error(await readError(response));
      const created: StoreCreated = await response.json();
      localStorage.setItem("matjari:active-store", created.storeId);
      await restoreStore(created.storeId);
      setNotice("تم إنشاء متجرك وحفظ خطوات الإعداد.");
    } catch (e) { setError(e instanceof Error ? e.message : "تعذر إنشاء المتجر."); }
    finally { setBusy(false); }
  };

  const updateStep = async (stepKey: string, status: "in_progress" | "deferred") => {
    if (!store) return; setBusy(true); setError(""); setNotice("");
    try {
      const response = await fetch(`${API}/api/v1/merchant/stores/${store.storeId}/onboarding/steps/${stepKey}`, {
        method: "PATCH", credentials: "include", headers: await csrfHeaders(), body: JSON.stringify({ status }),
      });
      if (!response.ok) throw new Error(await readError(response));
      await loadProgress(store.storeId);
      setNotice(status === "deferred" ? "تم تأجيل الخطوة. يمكنك العودة إليها لاحقاً." : "تم تحديث تقدم الخطوة.");
    } catch (e) { setError(e instanceof Error ? e.message : "تعذر تحديث الخطوة."); }
    finally { setBusy(false); }
  };

  const saveActivity = async () => {
    if (!store || !selectedActivityId) return;
    setBusy(true); setError(""); setNotice("");
    try {
      const response = await fetch(`${API}/api/v1/merchant/stores/${store.storeId}/activity`, {
        method: "PUT", credentials: "include", headers: await csrfHeaders(),
        body: JSON.stringify({ activityCategoryId: selectedActivityId }),
      });
      if (!response.ok) throw new Error(await readError(response));
      const selected: SelectedActivity = await response.json();
      setSavedActivity(selected);
      await restoreStore(store.storeId);
      setNotice("تم حفظ النشاط التجاري وتجهيز القالب الذكي المناسب.");
    } catch (e) { setError(e instanceof Error ? e.message : "تعذر حفظ النشاط التجاري."); }
    finally { setBusy(false); }
  };

  const createStorePreview = async () => {
    if (!store) return;
    setBusy(true); setError(""); setNotice("");
    try {
      const response = await fetch(`${API}/api/v1/merchant/stores/${store.storeId}/preview`, {
        method: "POST", credentials: "include", headers: await csrfHeaders(),
      });
      if (!response.ok) {
        if (response.status === 409) {
          const blocked = await response.json();
          if (blocked.readiness) setPublishReadiness(blocked.readiness);
          throw new Error("أكمل متطلبات المتجر أولاً، ثم أنشئ المعاينة.");
        }
        throw new Error(await readError(response));
      }
      const preview: StorePreview = await response.json();
      setPreviewSummary(preview);
      await restoreStore(store.storeId);
      setNotice("تم إنشاء معاينة محفوظة للإعدادات الحالية. ستحتاج إلى معاينة جديدة عند تعديل البيانات.");
    } catch (e) { setError(e instanceof Error ? e.message : "تعذر إنشاء معاينة المتجر."); }
    finally { setBusy(false); }
  };

  const persistIdentitySnapshot = async (snapshot: string) => {
    if (!store || hydratedStoreId.current !== store.storeId) return;
    if (identitySaveInFlight.current) { identityQueuedSnapshot.current = snapshot; return; }
    identitySaveInFlight.current = true;
    setIdentitySaveStatus("saving");
    try {
      const value = JSON.parse(snapshot) as { name: string; description: string };
      const response = await fetch(`${API}/api/v1/merchant/stores/${store.storeId}/identity`, {
        method: "PUT", credentials: "include", headers: await csrfHeaders(),
        body: JSON.stringify({ name: value.name, description: value.description }),
      });
      if (!response.ok) throw new Error(await readError(response));
      const identity: StoreIdentity = await response.json();
      identitySavedSnapshot.current = snapshot;
      setStore(current => current?.storeId === store.storeId ? { ...current, name: identity.name } : current);
      if (identityCurrentSnapshot.current === snapshot) setIdentitySaveStatus("saved");
      await Promise.all([loadProgress(store.storeId), loadPublishReadiness(store.storeId)]);
    } catch {
      if (identityCurrentSnapshot.current === snapshot) setIdentitySaveStatus("error");
    } finally {
      identitySaveInFlight.current = false;
      const queued = identityQueuedSnapshot.current;
      identityQueuedSnapshot.current = null;
      if (queued && queued !== identitySavedSnapshot.current) void persistIdentitySnapshot(queued);
    }
  };

  const persistDesignSnapshot = async (snapshot: string) => {
    if (!store || hydratedStoreId.current !== store.storeId || !templateDesign) return;
    if (designSaveInFlight.current) { designQueuedSnapshot.current = snapshot; return; }
    designSaveInFlight.current = true;
    setDesignSaveStatus("saving");
    try {
      const value = JSON.parse(snapshot) as { brandColor: string; accentColor: string; fontFamily: string; logoUrl: string; coverImageUrl: string };
      const response = await fetch(`${API}/api/v1/merchant/stores/${store.storeId}/design/visual-identity`, {
        method: "PUT", credentials: "include", headers: await csrfHeaders(),
        body: JSON.stringify({ ...value, logoUrl: value.logoUrl || null, coverImageUrl: value.coverImageUrl || null }),
      });
      if (!response.ok) throw new Error(await readError(response));
      designSavedSnapshot.current = snapshot;
      if (designCurrentSnapshot.current === snapshot) setDesignSaveStatus("saved");
      await Promise.all([loadProgress(store.storeId), loadPublishReadiness(store.storeId)]);
    } catch {
      if (designCurrentSnapshot.current === snapshot) setDesignSaveStatus("error");
    } finally {
      designSaveInFlight.current = false;
      const queued = designQueuedSnapshot.current;
      designQueuedSnapshot.current = null;
      if (queued && queued !== designSavedSnapshot.current) void persistDesignSnapshot(queued);
    }
  };

  useEffect(() => {
    if (!store || hydratedStoreId.current !== store.storeId) return;
    const snapshot = JSON.stringify({ name: identityName.trim(), description: identityDescription });
    identityCurrentSnapshot.current = snapshot;
    if (snapshot === identitySavedSnapshot.current) return;
    if (snapshot.length < 2 || identityName.trim().length < 2) return;
    if (identitySaveTimer.current) clearTimeout(identitySaveTimer.current);
    setIdentitySaveStatus("idle");
    identitySaveTimer.current = setTimeout(() => { void persistIdentitySnapshot(snapshot); }, 700);
    return () => { if (identitySaveTimer.current) clearTimeout(identitySaveTimer.current); };
  }, [store?.storeId, identityName, identityDescription]);

  useEffect(() => {
    if (!store || !templateDesign || hydratedStoreId.current !== store.storeId) return;
    const snapshot = JSON.stringify({ brandColor, accentColor, fontFamily, logoUrl, coverImageUrl });
    designCurrentSnapshot.current = snapshot;
    if (snapshot === designSavedSnapshot.current) return;
    if (designSaveTimer.current) clearTimeout(designSaveTimer.current);
    setDesignSaveStatus("idle");
    designSaveTimer.current = setTimeout(() => { void persistDesignSnapshot(snapshot); }, 700);
    return () => { if (designSaveTimer.current) clearTimeout(designSaveTimer.current); };
  }, [store?.storeId, templateDesign?.templateKey, brandColor, accentColor, fontFamily, logoUrl, coverImageUrl]);

  const createContactMethod = async () => {
    if (!store) return;
    setBusy(true); setError(""); setNotice("");
    try {
      const response = await fetch(`${API}/api/v1/merchant/stores/${store.storeId}/contact-methods`, {
        method: "POST", credentials: "include", headers: await csrfHeaders(),
        body: JSON.stringify({
          methodType: contactType,
          label: contactLabel,
          value: contactValue,
          sortOrder: contactMethods.length,
          isPrimary: contactMethods.filter(item => item.isActive).length === 0,
        }),
      });
      if (!response.ok) throw new Error(await readError(response));
      setContactValue("");
      await restoreStore(store.storeId);
      setNotice("تم حفظ وسيلة التواصل وإكمال خطوة التواصل.");
    } catch (e) { setError(e instanceof Error ? e.message : "تعذر حفظ وسيلة التواصل."); }
    finally { setBusy(false); }
  };

  const createDeliveryRegion = async () => {
    if (!store) return;
    setBusy(true); setError(""); setNotice("");
    try {
      const response = await fetch(`${API}/api/v1/merchant/stores/${store.storeId}/delivery-regions`, {
        method: "POST", credentials: "include", headers: await csrfHeaders(),
        body: JSON.stringify({
          regionKey: deliveryRegionKey,
          name: deliveryRegionName,
          fee: Number(deliveryFee),
          currency: "YER",
          minDays: Number(deliveryMinDays),
          maxDays: Number(deliveryMaxDays),
        }),
      });
      if (!response.ok) throw new Error(await readError(response));
      setDeliveryRegionName(""); setDeliveryRegionKey(""); setDeliveryFee("");
      await restoreStore(store.storeId);
      setNotice("تم حفظ منطقة التوصيل ورسومها وإكمال خطوة التوصيل.");
    } catch (e) { setError(e instanceof Error ? e.message : "تعذر حفظ منطقة التوصيل."); }
    finally { setBusy(false); }
  };

  const createFirstProduct = async () => {
    if (!store) return;
    setBusy(true); setError(""); setNotice("");
    try {
      const response = await fetch(`${API}/api/v1/merchant/stores/${store.storeId}/products`, {
        method: "POST", credentials: "include", headers: await csrfHeaders(),
        body: JSON.stringify({
          slug: productSlug,
          name: productName,
          price: Number(productPrice),
          currency: "YER",
          status: "active",
          attributes: {},
        }),
      });
      if (!response.ok) throw new Error(await readError(response));
      setProductName(""); setProductSlug(""); setProductPrice("");
      await restoreStore(store.storeId);
      setNotice("تم حفظ المنتج الأول وتفعيل خطوة المنتجات.");
    } catch (e) { setError(e instanceof Error ? e.message : "تعذر حفظ المنتج."); }
    finally { setBusy(false); }
  };

  const publishStore = async () => {
    if (!store) return;
    setBusy(true); setError(""); setNotice("");
    try {
      const response = await fetch(`${API}/api/v1/merchant/stores/${store.storeId}/publish`, {
        method: "POST", credentials: "include", headers: await csrfHeaders(),
      });
      if (!response.ok) {
        if (response.status === 409) {
          const blocked = await response.json();
          if (blocked.readiness) setPublishReadiness(blocked.readiness);
          throw new Error("لا يمكن نشر المتجر قبل استكمال جميع متطلبات الجاهزية.");
        }
        throw new Error(await readError(response));
      }
      const published: { status: string; storefrontUrl: string | null } = await response.json();
      setStore(current => current ? { ...current, status: published.status, storefrontUrl: published.storefrontUrl } : current);
      await loadPublishReadiness(store.storeId);
      await loadProgress(store.storeId);
      setNotice(published.storefrontUrl ? "تم نشر المتجر بنجاح. أصبح رابط المتجر متاحاً للزيارة." : "تم نشر المتجر، لكن عنوان الواجهة غير مضبوط في إعدادات الخادم؛ لم يتم إنشاء رابط زيارة.");
    } catch (e) { setError(e instanceof Error ? e.message : "تعذر نشر المتجر."); }
    finally { setBusy(false); }
  };

  const logout = async () => {
    setBusy(true);
    try {
      const response = await fetch(`${API}/api/v1/auth/logout`, { method: "POST", credentials: "include", headers: await csrfHeaders() });
      if (!response.ok) throw new Error(await readError(response));
      setUser(null); setStore(null); setProgress(null); setPublishReadiness(null); setPreviewSummary(null); setProducts([]); setContactMethods([]); setDeliveryRegions([]); setNotice("تم تسجيل الخروج.");
    } catch (e) { setError(e instanceof Error ? e.message : "تعذر تسجيل الخروج."); }
    finally { setBusy(false); }
  };

  const safeOnboardingPercent = Math.max(0, Math.min(100, Number.isFinite(progress?.completionPercent) ? progress?.completionPercent ?? 0 : 0));
  const storefrontHref = store?.storefrontUrl ? resolveStorefrontUrl(store.storefrontUrl) : null;
  const orderedSteps = useMemo(() => progress?.steps.slice().sort((a,b) => a.sortOrder-b.sortOrder) ?? [], [progress]);
  const activeSetupStep = orderedSteps.find(step => step.stepKey === workspaceActiveStep) ?? orderedSteps.find(step => step.status !== "completed") ?? orderedSteps[0];
  const rawPathname = window.location.pathname;
  const pathname = rawPathname.length > 1 && rawPathname.endsWith("/") ? rawPathname.slice(0, -1) : rawPathname;
  const activeMerchantRoute = resolveMerchantRoute(pathname);
  const publicStoreSlug = pathname.startsWith("/store/") ? pathname.slice("/store/".length) : null;
  if (publicStoreSlug !== null) return <PublicStorefrontPage slug={publicStoreSlug} />;
  if (pathname !== "/register" && pathname !== "/login" && !activeMerchantRoute) return <MarketingSite />;
  // An empty API base uses the same-origin proxy provided by the Render preview service.
  const apiConfigured = true;
  return (
    <main dir="rtl" className={`min-h-screen bg-[#f5f5f6] text-[#111111] ${user ? "matjari-dashboard-shell" : "overflow-hidden"}`}>
      <header className={`relative sticky top-0 z-40 flex items-center justify-between border-b border-line/70 bg-white/95 px-4 py-3 backdrop-blur-xl sm:px-6 lg:px-8 ${user ? "matjari-dashboard-header" : "mx-auto max-w-7xl"}`}>
        <a href="/" className={`inline-flex items-center gap-2.5 ${user ? "matjari-dashboard-brand" : ""}`} aria-label="MATJARI | متجري">
          <BrandLogo tone="light" className={user ? "h-9 sm:h-10" : ""} />
          <span className="inline-flex items-center gap-2.5 whitespace-nowrap text-[#111111]">
            <span className="text-[19px] font-black leading-none tracking-[.08em]">MATJARI</span>
            <span aria-hidden="true" className="h-6 w-px bg-[#111111]/35" />
            <span dir="rtl" className="text-[19px] font-extrabold leading-none">متجري</span>
          </span>
        </a>
        {store ? <div className="flex min-w-0 items-center gap-2 sm:gap-3"><div className="hidden min-w-0 text-left sm:block"><p className="truncate text-xs font-bold text-[#111111]">{store.name}</p><p className="text-[11px] text-muted">مساحة إدارة المتجر</p></div><button type="button" onClick={()=>setWorkspaceNavCollapsed(value=>!value)} aria-expanded={!workspaceNavCollapsed} aria-controls="workspace-sidebar" className="hidden min-h-10 items-center gap-2 rounded-xl border border-line bg-white px-3 text-xs font-bold text-ink hover:border-primary lg:inline-flex"><span aria-hidden="true">{workspaceNavCollapsed?"⇤":"⇥"}</span><span>{workspaceNavCollapsed?"توسيع القائمة":"طي القائمة"}</span></button><span className="hidden text-xs text-muted xl:block">{user?.email}</span><button type="button" disabled={busy} onClick={logout} aria-label="تسجيل الخروج" title="تسجيل الخروج" className="inline-flex size-10 shrink-0 items-center justify-center rounded-xl border border-line bg-white text-[#55555f] transition hover:border-primary hover:bg-[#fff0f2] hover:text-primary disabled:cursor-not-allowed disabled:opacity-50"><svg aria-hidden="true" viewBox="0 0 24 24" fill="none" className="size-5" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" strokeLinejoin="round"><path d="M10 17l5-5-5-5" /><path d="M15 12H3" /><path d="M12 3h6a2 2 0 0 1 2 2v14a2 2 0 0 1-2 2h-6" /></svg></button></div> : user ? <div className="flex items-center gap-3"><span className="hidden text-sm text-muted sm:block">{user.email}</span><button type="button" disabled={busy} onClick={logout} aria-label="تسجيل الخروج" title="تسجيل الخروج" className="inline-flex size-10 items-center justify-center rounded-xl border border-line bg-white text-[#55555f] transition hover:border-primary hover:bg-[#fff0f2] hover:text-primary disabled:cursor-not-allowed disabled:opacity-50"><svg aria-hidden="true" viewBox="0 0 24 24" fill="none" className="size-5" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" strokeLinejoin="round"><path d="M10 17l5-5-5-5" /><path d="M15 12H3" /><path d="M12 3h6a2 2 0 0 1 2 2v14a2 2 0 0 1-2 2h-6" /></svg></button></div> : <span className="rounded-full bg-red-50 px-3 py-1.5 text-xs font-bold text-primary">الإطلاق الأولي المجاني</span>}
        {store && <button type="button" onClick={()=>setWorkspaceNavOpen(value=>!value)} aria-expanded={workspaceNavOpen} aria-controls="workspace-sidebar" aria-label={workspaceNavOpen ? "إغلاق القائمة" : "فتح القائمة"} title="القائمة" className="matjari-mobile-menu inline-flex size-10 items-center justify-center rounded-xl border border-line bg-white text-ink transition hover:border-primary hover:bg-[#fff0f2] hover:text-primary lg:hidden"><svg aria-hidden="true" viewBox="0 0 24 24" fill="none" className="size-5" stroke="currentColor" strokeWidth="1.9" strokeLinecap="round"><path d="M4 6h16M4 12h16M4 18h16" /></svg></button>}
      </header>

      <div className={user ? "matjari-dashboard-body" : "mx-auto max-w-7xl px-5 pb-16 lg:px-10"}>
        {error && <div role="alert" className="mb-5 rounded-xl border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-800">{error}</div>}
        {notice && <div role="status" className="mb-5 rounded-xl border border-green-200 bg-green-50 px-4 py-3 text-sm text-green-800">{notice}</div>}
        {!apiConfigured && <div className="mb-5 rounded-xl border border-amber-200 bg-amber-50 px-4 py-3 text-sm text-amber-900">لم يتم ضبط عنوان API. أضف VITE_API_BASE_URL إلى متغيرات بيئة الواجهة.</div>}

        {!user ? (
          <section className="grid min-h-[78vh] items-center gap-10 py-10 lg:grid-cols-[minmax(0,1fr)_minmax(390px,460px)] lg:gap-16 lg:py-16">
            <div className="relative isolate overflow-hidden rounded-[2rem] bg-[#111111] p-7 text-white shadow-2xl shadow-black/10 sm:p-10 lg:p-12">
              <span className="absolute -left-16 -top-16 -z-10 size-64 rounded-full bg-[#d11a32]/25 blur-3xl" />
              <span className="inline-flex rounded-full border border-white/15 bg-white/5 px-4 py-2 text-xs font-bold text-white/75">منصة التجارة الإلكترونية للتجار</span>
              <h1 className="mt-7 max-w-2xl text-4xl font-black leading-[1.3] tracking-tight text-white sm:text-5xl lg:text-[3.4rem]">ابدأ تجارتك من <span className="text-[#ff5268]">متجرك الخاص.</span></h1>
              <p className="mt-6 max-w-xl text-base leading-8 text-white/65">أنشئ متجرك الإلكتروني وأدر منتجاتك وطلباتك من لوحة واحدة، بتجربة عربية تبدأ من احتياجات السوق المحلي.</p>
              <div className="mt-9 grid max-w-xl gap-3 sm:grid-cols-3">
                {["إعداد متجرك خطوة بخطوة","قوالب تتكيف مع نشاطك","إدارة موحدة لتجارتك"].map((item,i)=><div key={item} className="rounded-2xl border border-white/10 bg-white/[.06] p-4"><span className="text-xs font-black text-[#ff6578]">0{i+1}</span><p className="mt-3 text-sm font-bold leading-6 text-white">{item}</p></div>)}
              </div>
            </div>
            <form onSubmit={submitAuth} className="relative overflow-hidden rounded-[2rem] border border-[#e8e8eb] bg-white p-6 shadow-[0_24px_70px_rgba(17,17,17,.09)] sm:p-9">
              <div className="mb-7 flex rounded-xl bg-[#f4f4f5] p-1.5">
                <button type="button" onClick={()=>setAuthMode("register")} className={`flex-1 rounded-lg py-2.5 text-sm font-bold ${authMode==="register"?"bg-white text-primary shadow-sm":"text-muted"}`}>إنشاء حساب</button>
                <button type="button" onClick={()=>setAuthMode("login")} className={`flex-1 rounded-lg py-2.5 text-sm font-bold ${authMode==="login"?"bg-white text-primary shadow-sm":"text-muted"}`}>تسجيل الدخول</button>
              </div>
              <span className="mb-3 block text-xs font-black text-[#d11a32]">MATJARI / مساحة التاجر</span><h2 className="text-2xl font-black tracking-tight text-[#111]">{authMode==="register"?"أنشئ حسابك":"مرحباً بعودتك"}</h2>
              <p className="mt-2 text-sm leading-6 text-muted">{authMode==="register"?"ابدأ بحسابك، ثم أنشئ مساحة متجرك.":"سجل الدخول لمتابعة إدارة متجرك."}</p>
              <label className="mt-6 block text-sm font-bold" htmlFor="email">البريد الإلكتروني</label>
              <input id="email" type="email" autoComplete="email" required value={email} onChange={e=>setEmail(e.target.value)} className="mt-2 w-full rounded-xl border border-line px-4 py-3 outline-none focus:border-primary" placeholder="name@example.com" />
              <label className="mt-4 block text-sm font-bold" htmlFor="password">كلمة المرور</label>
              <input id="password" type="password" autoComplete={authMode==="register"?"new-password":"current-password"} minLength={authMode==="register"?12:1} required value={password} onChange={e=>setPassword(e.target.value)} className="mt-2 w-full rounded-xl border border-line px-4 py-3 outline-none focus:border-primary" placeholder={authMode==="register"?"12 حرفاً على الأقل":"كلمة المرور"} />
              {authMode==="register" && <p className="mt-2 text-xs text-muted">يجب أن تتكون كلمة المرور من 12 حرفاً على الأقل.</p>}
              <button type="submit" disabled={busy || !apiConfigured} className="mt-6 w-full rounded-xl bg-primary px-5 py-3.5 text-sm font-extrabold text-white transition hover:brightness-95 disabled:opacity-50">{busy?"جارٍ التنفيذ…":authMode==="register"?"إنشاء الحساب":"تسجيل الدخول"}</button>
              <p className="mt-4 text-center text-xs text-muted">لا توجد باقات مدفوعة مفعلة في الإطلاق الأولي.</p>
            </form>
          </section>
        ) : !store ? (
          <section className="space-y-7 py-8 sm:py-10">
            <header className="flex flex-wrap items-end justify-between gap-4">
              <div><span className="text-sm font-bold text-primary">مساحة التاجر</span><h1 className="mt-2 text-3xl font-black">لوحة التحكم</h1><p className="mt-2 text-sm leading-7 text-muted">ابدأ بإنشاء مساحة متجرك، ثم ستظهر هنا أدوات إدارة المنتجات والطلبات والعملاء والإعدادات.</p></div>
              <span className="rounded-xl border border-line bg-white px-4 py-3 text-sm font-bold text-muted">حالة المتجر: لم يتم الإنشاء</span>
            </header>
            <div className="grid gap-3 sm:grid-cols-2 xl:grid-cols-4">
              {[
                {label:"المنتجات",value:"تظهر بعد إنشاء المتجر"},
                {label:"الطلبات",value:"تظهر بعد إنشاء المتجر"},
                {label:"العملاء",value:"تظهر بعد إنشاء المتجر"},
                {label:"إعداد المتجر",value:"الخطوة الحالية"}
              ].map(item=><article key={item.label} className="rounded-2xl border border-line bg-white p-4"><p className="text-xs font-bold text-muted">{item.label}</p><p className="mt-3 text-sm font-extrabold">{item.value}</p></article>)}
            </div>
            <div className="grid items-start gap-5 lg:grid-cols-[250px_minmax(0,1fr)]">
              <aside className="rounded-2xl border border-line bg-white p-3">
                <p className="px-3 py-2 text-xs font-black text-muted">إدارة المتجر</p>
                <div className="grid gap-1">
                  <div className="flex min-h-11 items-center gap-3 rounded-xl bg-[#fff0f2] px-3 py-2 text-sm font-bold text-primary"><span className="grid size-8 place-items-center rounded-lg bg-white">▦</span>الرئيسية</div>
                  {["المنتجات","الطلبات","العملاء","التسويق","التصميم","الشحن والتوصيل","الفريق والصلاحيات","الإعدادات"].map(item=><div key={item} aria-disabled="true" className="flex min-h-11 items-center gap-3 rounded-xl px-3 py-2 text-sm font-semibold text-muted/60"><span className="grid size-8 place-items-center rounded-lg bg-surface">—</span>{item}<span className="ms-auto text-[10px]">بعد إنشاء المتجر</span></div>)}
                </div>
              </aside>
              <div className="rounded-3xl border border-line bg-white p-5 sm:p-8">
                <div className="mb-6"><p className="text-xs font-black text-primary">إعداد المتجر · الخطوة الأولى</p><h2 className="mt-2 text-2xl font-black">إنشاء مساحة متجرك</h2><p className="mt-2 max-w-2xl text-sm leading-7 text-muted">أنشئ مساحة المتجر كمسودة. بعد نجاح الحفظ ستنتقل مباشرة إلى لوحة التاجر وإعدادات المتجر المتدرجة.</p></div>
                <form onSubmit={createStore} className="space-y-5">
                  <div><label htmlFor="storeName" className="block text-sm font-bold">اسم المتجر</label><input id="storeName" required minLength={2} maxLength={160} value={storeName} onChange={e=>setStoreName(e.target.value)} className="mt-2 w-full rounded-xl border border-line px-4 py-3 outline-none focus:border-primary" placeholder="مثال: متجر الأناقة" /></div>
                  <div><label htmlFor="slug" className="block text-sm font-bold">رابط المتجر</label><div className="mt-2 flex items-center overflow-hidden rounded-xl border border-line focus-within:border-primary"><input id="slug" required minLength={3} maxLength={80} dir="ltr" value={slug} onChange={e=>setSlug(e.target.value.toLowerCase().replace(/[^a-z0-9-]/g,"-").replace(/--+/g,"-").replace(/^-+|-+$/g,""))} className="min-w-0 flex-1 px-4 py-3 text-left outline-none" placeholder="my-store" /><span className="border-s border-line bg-surface px-3 py-3 text-xs text-muted">/store/</span></div><p className="mt-2 text-xs text-muted">استخدم أحرفاً إنجليزية صغيرة وأرقاماً وشرطة واحدة بين الكلمات.</p></div>
                  <div className="flex flex-wrap items-center justify-between gap-3 border-t border-line pt-5"><p className="text-xs text-muted">سيتم حفظ المتجر في الخادم بحالة مسودة.</p><button type="submit" disabled={busy} className="rounded-xl bg-primary px-6 py-3.5 text-sm font-extrabold text-white disabled:opacity-50">{busy?"جارٍ إنشاء المتجر…":"إنشاء المتجر والمتابعة"}</button></div>
                </form>
              </div>
            </div>
          </section>
        ) : (
          <section className="py-8 sm:py-10">
            <div className="flex flex-col justify-between gap-5 md:flex-row md:items-end">
              <div><span className="text-sm font-bold text-primary">مساحة التاجر</span><h1 className="mt-2 text-3xl font-black">{({overview:"الرئيسية",orders:"إدارة الطلبات",products:"إدارة المنتجات",setup:"إعداد المتجر",preview:"معاينة المتجر"} as const)[workspaceView] ?? activeMerchantRoute?.label ?? "لوحة التاجر"}</h1><p className="mt-2 text-sm text-muted">{store.name} · {workspaceView==="overview"?"تابع أداء متجرك والمهام اليومية.":workspaceView==="orders"?"راجع الطلبات وحدّث مراحلها التشغيلية.":workspaceView==="products"?"أدر كتالوج المنتجات وحالات النشر.":workspaceView==="preview"?"راجع آخر نسخة معاينة محفوظة.":workspaceView==="setup"?"أكمل بيانات المتجر والهوية والتوصيل.":activeMerchantRoute?.description ?? "إدارة متجرك من مكان واحد."}</p>{store.status === "active" && storefrontHref && <div className="mt-4 flex flex-wrap items-center gap-2 rounded-xl border border-line bg-white p-3"><a href={storefrontHref!} target="_blank" rel="noreferrer" className="rounded-lg bg-primary px-4 py-2.5 text-xs font-bold text-white">زيارة المتجر</a><button type="button" onClick={() => void navigator.clipboard.writeText(storefrontHref!).then(() => setNotice("تم نسخ رابط المتجر." )).catch(() => setError("تعذر نسخ الرابط من المتصفح."))} className="rounded-lg border border-line px-4 py-2.5 text-xs font-bold">نسخ رابط المتجر</button><span dir="ltr" className="min-w-0 break-all text-xs text-muted">{storefrontHref!}</span></div>}</div>
              <div className="min-w-[170px] rounded-2xl border border-line bg-white px-5 py-3 shadow-sm"><p className="text-[11px] font-bold text-muted">حالة المتجر</p><div className="mt-2 flex items-center gap-2"><span aria-hidden="true" className={`size-2.5 rounded-full ${store.status === "active" ? "bg-emerald-600" : "bg-amber-500"}`} /><p className="text-sm font-extrabold">{store.status === "active" ? "منشور" : "مسودة — غير منشور"}</p></div><p className="mt-1 text-[11px] text-muted">{activeMerchantRoute?.label ?? "مساحة التاجر"}</p></div>
            </div>
            <div className={`matjari-workspace-grid mt-8 ${workspaceNavCollapsed?"is-collapsed":""}`}>
              <div className={workspaceView !== "setup" ? "hidden" : "mb-5 rounded-3xl border border-line bg-white p-5 sm:p-7"}>
                <div className="flex flex-wrap items-center justify-between gap-3">
                  <div><h2 className="text-xl font-black">جاهزية النشر</h2><p className="mt-1 text-sm text-muted">يتم التحقق من بيانات المتجر المحفوظة في الخادم، وليس من علامات إكمال الخطوات فقط.</p></div>
                  <button type="button" disabled={busy || !publishReadiness?.canPublish} onClick={publishStore} className="rounded-xl bg-primary px-5 py-3 text-sm font-extrabold text-white disabled:cursor-not-allowed disabled:opacity-40">{busy ? "جارٍ التحقق…" : store.status === "active" ? "تم النشر" : "نشر المتجر"}</button>
                </div>
                <div className="mt-5 grid gap-2 sm:grid-cols-2">
                  {(publishReadiness?.checks ?? []).map(check => <div key={check.key} className="flex items-start gap-3 rounded-xl border border-line p-3">
                    <span aria-hidden="true" className={check.isReady ? "mt-0.5 text-green-700" : check.isRequired ? "mt-0.5 text-primary" : "mt-0.5 text-amber-700"}>{check.isReady ? "✓" : check.isRequired ? "!" : "•"}</span>
                    <div className="min-w-0 flex-1"><div className="flex items-center gap-2"><p className="text-sm font-bold">{check.label}</p>{!check.isRequired && <span className="rounded-full bg-amber-50 px-2 py-0.5 text-[10px] font-bold text-amber-800">موصى به</span>}</div><p className="mt-1 text-xs leading-5 text-muted">{check.message}</p></div>
                  </div>)}
                </div>
                {!publishReadiness?.canPublish && <p className="mt-4 rounded-xl bg-surface p-3 text-xs leading-6 text-muted">لن يتاح النشر حتى تصبح جميع المتطلبات جاهزة.</p>}
              </div>
              <div className={workspaceView !== "setup" ? "hidden" : "rounded-3xl border border-line bg-white p-5 sm:p-7"}>
                <div className="flex flex-wrap items-center justify-between gap-3"><div><h2 className="text-xl font-black">قائمة إعداد المتجر</h2><p className="mt-1 text-sm text-muted">يمكنك التوقف والعودة لاحقاً؛ يتم حفظ تقدمك.</p></div><strong className="text-2xl text-primary">{safeOnboardingPercent}%</strong></div>
                <div className="mt-5 h-2 overflow-hidden rounded-full bg-surface"><div className="h-full rounded-full bg-primary transition-all" style={{width:`${safeOnboardingPercent}%`}} /></div>
                <div className="mt-6 grid gap-5 lg:grid-cols-[250px_minmax(0,1fr)]">
                  <nav aria-label="خطوات إعداد المتجر" className="h-fit rounded-2xl border border-line bg-[#fafafa] p-2">
                    {orderedSteps.map((step,index)=><button key={step.stepKey} type="button" onClick={()=>setWorkspaceActiveStep(step.stepKey)}
                      aria-current={activeSetupStep?.stepKey===step.stepKey?"step":undefined}
                      className={`mb-1 flex w-full items-center gap-3 rounded-xl px-3 py-3 text-right transition last:mb-0 ${activeSetupStep?.stepKey===step.stepKey?"bg-white text-primary shadow-sm ring-1 ring-primary/15":"text-muted hover:bg-white"}`}>
                      <span className={`grid size-8 shrink-0 place-items-center rounded-full text-xs font-black ${step.status==="completed"?"bg-green-50 text-green-700":"bg-[#ededee] text-muted"}`}>{step.status==="completed"?"✓":String(index+1).padStart(2,"0")}</span>
                      <span className="min-w-0 flex-1"><span className="block text-sm font-bold">{labels[step.stepKey] ?? step.stepKey}</span><span className="mt-1 block text-[11px] text-muted">{step.status==="completed"?"مكتملة":step.status==="in_progress"?"قيد التنفيذ":step.status==="deferred"?"مؤجلة":"لم تبدأ"}</span></span>
                    </button>)}
                  </nav>
                  <div className="min-w-0">
                  {orderedSteps.filter(step=>step.stepKey===activeSetupStep?.stepKey).map((step,index)=><article id={`workspace-step-${step.stepKey}`} key={step.stepKey} className="scroll-mt-28 rounded-2xl border border-line bg-white p-5 sm:p-6">
                    <div className="flex items-start gap-3">
                      <span className={`grid size-9 shrink-0 place-items-center rounded-full text-sm font-black ${step.status==="completed"?"bg-green-50 text-green-700":"bg-surface text-muted"}`}>{step.status==="completed"?"✓":String(index+1).padStart(2,"0")}</span>
                      <div className="min-w-0 flex-1"><div className="flex flex-wrap items-center gap-2"><h3 className="font-extrabold">{labels[step.stepKey] ?? step.stepKey}</h3><span className="rounded-full bg-surface px-2.5 py-1 text-[11px] font-bold text-muted">{step.status==="completed"?"مكتملة":step.status==="in_progress"?"قيد التنفيذ":step.status==="deferred"?"مؤجلة":"لم تبدأ"}</span>{step.isRequired&&<span className="text-[11px] text-muted">مطلوبة</span>}</div><p className="mt-1 text-sm leading-6 text-muted">{descriptions[step.stepKey] ?? "أكمل هذه الخطوة لتجهيز متجرك."}</p>
                        {step.stepKey==="preview" ? <div className="mt-4 space-y-3">
                          <p className="text-sm leading-6 text-muted">أنشئ معاينة من البيانات المحفوظة وراجع شكل المتجر قبل النشر. وسائل التواصل ومناطق التوصيل اختيارية ويمكن إضافتها لاحقاً. صلاحية المعاينة 24 ساعة، وأي تعديل لاحق على الإعدادات يتطلب معاينة جديدة.</p>
                          <button type="button" disabled={busy || !publishReadiness?.checks.filter(check=>check.key!=="preview").every(check=>!check.isRequired || check.isReady)} onClick={createStorePreview} className="rounded-lg bg-primary px-4 py-2.5 text-xs font-bold text-white disabled:opacity-50">{busy ? "جارٍ إنشاء المعاينة…" : previewSummary ? "تحديث المعاينة" : "إنشاء معاينة المتجر"}</button>
                          {previewSummary && <StorefrontPreview
                            storeName={previewSummary.storeName}
                            storeDescription={identityDescription}
                            storeSlug={previewSummary.storeSlug}
                            template={templateDesign}
                            products={products.filter(item=>item.status==="active")}
                            contacts={contactMethods.filter(item=>item.isActive)}
                            deliveryRegions={deliveryRegions.filter(item=>item.isActive)}
                            brandColor={brandColor}
                            accentColor={accentColor}
                            fontFamily={fontFamily}
                            logoUrl={logoUrl}
                            coverImageUrl={coverImageUrl}
                            expiresAt={previewSummary.expiresAt}
                          />}
                        </div> : step.stepKey==="visual_identity" ? <div className="mt-4 space-y-3">
                          <div className="grid gap-3 sm:grid-cols-2">
                            <label className="flex items-center justify-between gap-3 rounded-xl border border-line p-3 text-xs font-bold">اللون الأساسي
                              <input type="color" value={brandColor} onChange={e=>setBrandColor(e.target.value.toUpperCase())} className="h-10 w-14 cursor-pointer rounded-lg border-0 bg-transparent p-0" />
                            </label>
                            <label className="flex items-center justify-between gap-3 rounded-xl border border-line p-3 text-xs font-bold">اللون المساعد
                              <input type="color" value={accentColor} onChange={e=>setAccentColor(e.target.value.toUpperCase())} className="h-10 w-14 cursor-pointer rounded-lg border-0 bg-transparent p-0" />
                            </label>
                            <label className="block text-xs font-bold">الخط
                              <select value={fontFamily} onChange={e=>setFontFamily(e.target.value)} className="mt-2 w-full rounded-xl border border-line bg-white px-3 py-3 text-sm font-normal">
                                <option value="Cairo">Cairo</option><option value="Tajawal">Tajawal</option><option value="IBM Plex Sans Arabic">IBM Plex Sans Arabic</option><option value="Inter">Inter</option>
                              </select>
                            </label>
                            <label className="block text-xs font-bold">رابط الشعار (اختياري)
                              <input dir="ltr" type="url" value={logoUrl} onChange={e=>setLogoUrl(e.target.value)} className="mt-2 w-full rounded-xl border border-line px-3 py-3 text-sm font-normal" placeholder="https://…" />
                            </label>
                            <label className="block text-xs font-bold sm:col-span-2">رابط صورة الغلاف (اختياري)
                              <input dir="ltr" type="url" value={coverImageUrl} onChange={e=>setCoverImageUrl(e.target.value)} className="mt-2 w-full rounded-xl border border-line px-3 py-3 text-sm font-normal" placeholder="https://…" />
                            </label>
                          </div>
                          <div className="flex items-center gap-2 rounded-xl bg-surface p-3"><span className="h-8 w-8 rounded-lg" style={{backgroundColor:brandColor}}/><span className="h-8 w-8 rounded-lg" style={{backgroundColor:accentColor}}/><span className="text-xs text-muted">معاينة ألوان الهوية</span></div>
                          <p role="status" aria-live="polite" className="text-xs font-semibold text-muted">{designSaveStatus==="saving"?"جارٍ حفظ الهوية البصرية…":designSaveStatus==="saved"?"تم حفظ الهوية البصرية":designSaveStatus==="error"?"تعذر الحفظ. عدّل الحقول لإعادة المحاولة.":"يُحفظ التعديل تلقائياً بعد التوقف عن التغيير."}</p>
                        </div> : step.stepKey==="contact" ? <div className="mt-4 space-y-3">
                          <div className="grid gap-3 sm:grid-cols-3">
                            <label className="block text-xs font-bold">نوع التواصل
                              <select value={contactType} onChange={e=>{setContactType(e.target.value);setContactLabel(e.target.value==="whatsapp"?"واتساب":e.target.value==="phone"?"هاتف":e.target.value==="email"?"البريد الإلكتروني":"حساب اجتماعي");}} className="mt-2 w-full rounded-xl border border-line bg-white px-3 py-3 text-sm font-normal">
                                <option value="whatsapp">واتساب</option><option value="phone">هاتف</option><option value="email">بريد إلكتروني</option><option value="instagram">Instagram</option><option value="facebook">Facebook</option><option value="tiktok">TikTok</option><option value="snapchat">Snapchat</option><option value="telegram">Telegram</option><option value="website">موقع إلكتروني</option><option value="x">X</option>
                              </select>
                            </label>
                            <label className="block text-xs font-bold">اسم الوسيلة
                              <input value={contactLabel} onChange={e=>setContactLabel(e.target.value)} maxLength={80} className="mt-2 w-full rounded-xl border border-line px-3 py-3 text-sm font-normal" />
                            </label>
                            <label className="block text-xs font-bold">الرقم أو الرابط
                              <input dir="ltr" value={contactValue} onChange={e=>setContactValue(e.target.value)} maxLength={500} className="mt-2 w-full rounded-xl border border-line px-3 py-3 text-sm font-normal" placeholder={contactType==="whatsapp"||contactType==="phone"?"+9677…":"https://…"} />
                            </label>
                          </div>
                          <button type="button" disabled={busy || contactLabel.trim().length<1 || contactValue.trim().length<2} onClick={createContactMethod} className="rounded-lg bg-primary px-4 py-2.5 text-xs font-bold text-white disabled:opacity-50">{busy ? "جارٍ الحفظ…" : "حفظ وسيلة التواصل"}</button>
                          {contactMethods.length>0 && <div className="rounded-xl bg-surface p-3"><p className="text-xs font-bold">وسائل التواصل ({contactMethods.length})</p><div className="mt-2 space-y-2">{contactMethods.filter(item=>item.isActive).map(item=><div key={item.contactMethodId} className="flex items-center justify-between gap-3 text-sm"><span className="font-semibold">{item.label}</span><span dir="ltr" className="max-w-[60%] truncate text-xs text-muted">{item.value}</span></div>)}</div></div>}
                        </div> : step.stepKey==="delivery" ? <div className="mt-4 space-y-3">
                          <div className="grid gap-3 sm:grid-cols-2 lg:grid-cols-3">
                            <label className="block text-xs font-bold">اسم المنطقة
                              <input value={deliveryRegionName} onChange={e=>setDeliveryRegionName(e.target.value)} maxLength={120} className="mt-2 w-full rounded-xl border border-line px-3 py-3 text-sm font-normal" placeholder="مثال: مدينة تعز" />
                            </label>
                            <label className="block text-xs font-bold">مفتاح المنطقة
                              <input dir="ltr" value={deliveryRegionKey} onChange={e=>setDeliveryRegionKey(e.target.value)} maxLength={80} className="mt-2 w-full rounded-xl border border-line px-3 py-3 text-sm font-normal" placeholder="taiz-city" />
                            </label>
                            <label className="block text-xs font-bold">رسوم التوصيل (YER)
                              <input dir="ltr" type="number" min="0" step="0.01" value={deliveryFee} onChange={e=>setDeliveryFee(e.target.value)} className="mt-2 w-full rounded-xl border border-line px-3 py-3 text-sm font-normal" placeholder="500" />
                            </label>
                            <label className="block text-xs font-bold">أقل مدة (أيام)
                              <input dir="ltr" type="number" min="0" max="90" value={deliveryMinDays} onChange={e=>setDeliveryMinDays(e.target.value)} className="mt-2 w-full rounded-xl border border-line px-3 py-3 text-sm font-normal" />
                            </label>
                            <label className="block text-xs font-bold">أقصى مدة (أيام)
                              <input dir="ltr" type="number" min="0" max="90" value={deliveryMaxDays} onChange={e=>setDeliveryMaxDays(e.target.value)} className="mt-2 w-full rounded-xl border border-line px-3 py-3 text-sm font-normal" />
                            </label>
                          </div>
                          <button type="button" disabled={busy || deliveryRegionName.trim().length<2 || deliveryRegionKey.trim().length<2 || deliveryFee==="" || !Number.isFinite(Number(deliveryFee)) || Number(deliveryFee)<0 || Number(deliveryMaxDays)<Number(deliveryMinDays)} onClick={createDeliveryRegion} className="rounded-lg bg-primary px-4 py-2.5 text-xs font-bold text-white disabled:opacity-50">{busy ? "جارٍ الحفظ…" : "حفظ منطقة التوصيل"}</button>
                          {deliveryRegions.length>0 && <div className="rounded-xl bg-surface p-3"><p className="text-xs font-bold">مناطق التوصيل ({deliveryRegions.length})</p><div className="mt-2 space-y-2">{deliveryRegions.filter(item=>item.isActive).map(item=><div key={item.deliveryRegionId} className="flex items-center justify-between gap-3 text-sm"><span className="font-semibold">{item.name}</span><span className="text-xs text-muted">{item.fee} {item.currency} · {item.minDays}–{item.maxDays} أيام</span></div>)}</div></div>}
                        </div> : step.stepKey==="first_product" ? <div className="mt-4 space-y-3">
                          <div className="grid gap-3 sm:grid-cols-3">
                            <label className="block text-xs font-bold">اسم المنتج
                              <input value={productName} onChange={e=>setProductName(e.target.value)} maxLength={160} className="mt-2 w-full rounded-xl border border-line px-3 py-3 text-sm font-normal" placeholder="مثال: قميص قطني" />
                            </label>
                            <label className="block text-xs font-bold">رابط المنتج
                              <input dir="ltr" value={productSlug} onChange={e=>setProductSlug(e.target.value)} maxLength={120} className="mt-2 w-full rounded-xl border border-line px-3 py-3 text-sm font-normal" placeholder="cotton-shirt" />
                            </label>
                            <label className="block text-xs font-bold">السعر (YER)
                              <input dir="ltr" type="number" min="0" step="0.01" value={productPrice} onChange={e=>setProductPrice(e.target.value)} className="mt-2 w-full rounded-xl border border-line px-3 py-3 text-sm font-normal" placeholder="1500" />
                            </label>
                          </div>
                          <button type="button" disabled={busy || productName.trim().length<2 || productSlug.trim().length<2 || productPrice==="" || !Number.isFinite(Number(productPrice)) || Number(productPrice)<0} onClick={createFirstProduct} className="rounded-lg bg-primary px-4 py-2.5 text-xs font-bold text-white disabled:opacity-50">{busy ? "جارٍ حفظ المنتج…" : "حفظ المنتج الأول"}</button>
                          {products.length>0 && <div className="rounded-xl bg-surface p-3"><p className="text-xs font-bold">المنتجات المسجلة ({products.length})</p><div className="mt-2 space-y-2">{products.slice(0,5).map(product=><div key={product.productId} className="flex items-center justify-between gap-3 text-sm"><span className="font-semibold">{product.name}</span><span className="text-xs text-muted">{product.price} {product.currency} · {product.status==="active"?"نشط":"مسودة"}</span></div>)}</div></div>}
                        </div> : step.stepKey==="store_identity" ? <div className="mt-4 space-y-3">
                          <label htmlFor="store-identity-name" className="block text-xs font-bold">اسم المتجر</label>
                          <input id="store-identity-name" required minLength={2} maxLength={160} value={identityName} onChange={e=>setIdentityName(e.target.value)} className="w-full rounded-xl border border-line px-3 py-3 text-sm outline-none focus:border-primary" />
                          <label htmlFor="store-identity-description" className="block text-xs font-bold">وصف المتجر (اختياري)</label>
                          <textarea id="store-identity-description" rows={4} maxLength={1000} value={identityDescription} onChange={e=>setIdentityDescription(e.target.value)} className="w-full resize-y rounded-xl border border-line px-3 py-3 text-sm outline-none focus:border-primary" placeholder="اكتب وصفاً مختصراً يعرّف العملاء بمتجرك." />
                          <p role="status" aria-live="polite" className="text-xs font-semibold text-muted">{identitySaveStatus==="saving"?"جارٍ حفظ بيانات المتجر…":identitySaveStatus==="saved"?"تم حفظ بيانات المتجر":identitySaveStatus==="error"?"تعذر الحفظ. عدّل الحقول لإعادة المحاولة.":"يُحفظ التعديل تلقائياً بعد التوقف عن الكتابة."}</p>
                        </div> : step.stepKey==="template" ? <div className="mt-4 rounded-xl bg-surface p-4">
                          {templateDesign ? <>
                            <p className="font-bold">{templateDesign.nameAr}</p>
                            <p className="mt-1 text-xs text-muted">ملف النشاط: {templateDesign.activityProfileKey} · الإصدار {templateDesign.version}</p>
                            <p className="mt-3 text-xs font-bold">الأقسام التي تم تجهيزها تلقائياً</p>
                            <div className="mt-2 flex flex-wrap gap-2">
                              {(templateDesign.templateDefinition.activityProfiles[templateDesign.activityProfileKey]?.sections ?? templateDesign.templateDefinition.baseSections).map(sectionKey=>{
                                const section=templateDesign.templateDefinition.sections.find(item=>item.key===sectionKey);
                                return <span key={sectionKey} className="rounded-lg border border-line bg-white px-3 py-1.5 text-xs font-semibold">{section?.labelAr ?? sectionKey}</span>;
                              })}
                            </div>
                          </> : <p className="text-sm text-muted">سيتم تجهيز القالب الرئيسي تلقائياً بعد اختيار النشاط التجاري.</p>}
                        </div> : step.stepKey==="activity" ? <div className="mt-4 space-y-3">
                          <div className="flex flex-wrap items-center justify-between gap-3">
                            {savedActivity && <p className="text-sm font-bold text-green-700">النشاط الحالي: {activityLocale === "ar" ? savedActivity.nameAr : savedActivity.nameEn}</p>}
                            <label htmlFor="activity-locale" className="text-xs font-bold text-muted">لغة التصنيفات
                              <select id="activity-locale" value={activityLocale} onChange={e=>setActivityLocale(e.target.value as "ar"|"en")} className="ms-2 rounded-lg border border-line bg-white px-3 py-2 text-sm text-ink"><option value="ar">العربية</option><option value="en">English</option></select>
                            </label>
                          </div>
                          {activityError && <div role="alert" className="rounded-xl border border-red-200 bg-red-50 p-3 text-xs text-red-800"><p>{activityError}</p><button type="button" onClick={()=>void loadActivityCatalog(activityLocale)} className="mt-2 font-bold underline">إعادة المحاولة</button></div>}
                          {activityLoading ? <p role="status" className="text-sm text-muted">جارٍ تحميل الأنشطة…</p> :
                            activities.length === 0 ? <p className="rounded-xl bg-surface p-3 text-sm text-muted">لا توجد أنشطة متاحة حالياً.</p> :
                            <div className="grid gap-3 sm:grid-cols-2 xl:grid-cols-3">
                              {primaryActivities.map(item => {
                                const selected = selectedActivityId === item.id;
                                return <button key={item.id} type="button" aria-pressed={selected}
                                  onClick={() => setSelectedActivityId(item.id)}
                                  className={`min-h-28 rounded-2xl border p-4 text-right transition ${selected ? "border-primary bg-[#fff0f2] ring-1 ring-primary" : "border-line bg-white hover:border-primary/50 hover:bg-surface"}`}>
                                  <span className="flex items-center justify-between gap-3">
                                    <span className="grid size-10 place-items-center rounded-xl bg-[#f5f5f6] text-lg font-black text-primary">{item.name.slice(0,1)}</span>
                                    <span className={`grid size-5 place-items-center rounded-full border text-xs ${selected ? "border-primary bg-primary text-white" : "border-line text-transparent"}`}>✓</span>
                                  </span>
                                  <span className="mt-4 block font-extrabold">{item.name}</span>
                                  <span className="mt-1 block text-xs leading-5 text-muted">{item.nameEn}</span>
                                </button>;
                              })}
                            </div>}
                          <button type="button" disabled={busy || activityLoading || !canSaveActivity} onClick={saveActivity} className="rounded-lg bg-primary px-4 py-2.5 text-xs font-bold text-white disabled:opacity-50">{busy?"جارٍ الحفظ…":savedActivity?"تحديث النشاط":"حفظ النشاط والمتابعة"}</button>
                        </div> : step.status!=="completed"&&step.stepKey!=="store_created"&&<div className="mt-3 matjari-balanced-actions"><button type="button" disabled={busy} onClick={()=>updateStep(step.stepKey,"in_progress")} className="rounded-lg bg-primary px-3 py-2 text-xs font-bold text-white disabled:opacity-50">متابعة الخطوة</button>{!step.isRequired && <button type="button" disabled={busy} onClick={()=>updateStep(step.stepKey,"deferred")} className="rounded-lg border border-line px-3 py-2 text-xs font-bold text-muted disabled:opacity-50">تأجيل</button>}</div>}
                      </div>
                    </div>
                  </article>)}
                  </div>
                </div>
              </div>
              <div className={workspaceView === "overview" ? "block" : "hidden"}><MerchantOverview storeId={store.storeId} storeName={store.name} storeStatus={store.status} progressPercent={progress?.completionPercent ?? 0} onNavigate={navigateWorkspace} /></div>
              <div className={workspaceView === "products" ? "block" : "hidden"}><MerchantProductsWorkspace storeId={store.storeId} onNavigate={navigateWorkspace} onOpenProduct={productId => { setWorkspaceView("product-detail"); window.history.pushState({}, "", "/merchant/products/" + encodeURIComponent(productId)); }} /></div>
              <div className={workspaceView === "orders" ? "block" : "hidden"}><OrdersWorkspace storeId={store.storeId} /></div>
              <div className={workspaceView === "preview" ? "block" : "hidden"}><section className="space-y-5"><div><p className="text-sm font-bold text-primary">واجهة المتجر</p><h2 className="mt-1 text-3xl font-black">معاينة متجرك</h2><p className="mt-2 text-sm text-muted">اعرض آخر معاينة محفوظة من بيانات متجرك.</p></div>{previewSummary ? <StorefrontPreview storeName={previewSummary.storeName} storeDescription={identityDescription} storeSlug={previewSummary.storeSlug} template={templateDesign} products={products.filter(item=>item.status==="active")} contacts={contactMethods.filter(item=>item.isActive)} deliveryRegions={deliveryRegions.filter(item=>item.isActive)} brandColor={brandColor} accentColor={accentColor} fontFamily={fontFamily} logoUrl={logoUrl} coverImageUrl={coverImageUrl} expiresAt={previewSummary.expiresAt} /> : <div className="rounded-2xl border border-dashed border-line bg-white p-10 text-center"><p className="font-black">لا توجد معاينة محفوظة</p><p className="mt-2 text-sm text-muted">أنشئ معاينة من صفحة إعداد المتجر بعد استكمال البيانات المطلوبة.</p><button type="button" onClick={()=>navigateWorkspace("setup")} className="mt-4 rounded-xl bg-primary px-5 py-3 text-sm font-bold text-white">الانتقال إلى إعداد المتجر</button></div>}</section></div>
              <div className={workspaceView === "customers" ? "block" : "hidden"}>{workspaceView === "customers" && store && <CustomersWorkspace storeId={store.storeId} />}</div>
              <div className={workspaceView === "shipping" || workspaceView === "contact-methods" ? "block" : "hidden"}>{store && activeMerchantRoute && (workspaceView === "shipping" || workspaceView === "contact-methods") && <MerchantShippingContactWorkspace route={activeMerchantRoute} storeId={store.storeId} contactMethods={contactMethods} deliveryRegions={deliveryRegions} onRefresh={() => restoreStore(store.storeId)} />}</div>
              <div className={workspaceView === "store-settings" || workspaceView === "notifications" ? "block" : "hidden"}>{store && activeMerchantRoute && (workspaceView === "store-settings" || workspaceView === "notifications") && <MerchantSettingsNotificationsWorkspace route={activeMerchantRoute} identityName={identityName} setIdentityName={setIdentityName} identityDescription={identityDescription} setIdentityDescription={setIdentityDescription} brandColor={brandColor} setBrandColor={setBrandColor} accentColor={accentColor} setAccentColor={setAccentColor} fontFamily={fontFamily} setFontFamily={setFontFamily} logoUrl={logoUrl} setLogoUrl={setLogoUrl} coverImageUrl={coverImageUrl} setCoverImageUrl={setCoverImageUrl} onSaveIdentity={() => persistIdentitySnapshot(JSON.stringify({ name: identityName.trim(), description: identityDescription }))} onSaveVisualIdentity={() => persistDesignSnapshot(JSON.stringify({ brandColor, accentColor, fontFamily, logoUrl, coverImageUrl }))} busy={busy} error={error} notice={notice} />}</div>
              <div className={["activity-log", "seo"].includes(workspaceView) ? "block" : "hidden"}>{activeMerchantRoute && ["activity-log", "seo"].includes(workspaceView) && <MerchantActivitySeoWorkspace route={activeMerchantRoute} />}</div>
              <div className={activeMerchantRoute?.status === "ui-first" && !["customers", "shipping", "contact-methods", "store-settings", "notifications", "activity-log", "seo"].includes(workspaceView) ? "block" : "hidden"}>{activeMerchantRoute && !["customers", "shipping", "contact-methods", "store-settings", "notifications", "activity-log", "seo"].includes(workspaceView) && <MerchantRoutePage route={activeMerchantRoute} />}</div>
              {workspaceNavOpen && <button type="button" aria-label="إغلاق القائمة الجانبية" onClick={()=>setWorkspaceNavOpen(false)} className="matjari-sidebar-backdrop lg:hidden" />}<aside id="workspace-sidebar" className={`${workspaceNavOpen?"block":"hidden"} space-y-4 lg:block`}><nav aria-label="القائمة الرئيسية للمتجر" className="rounded-3xl border border-line bg-white p-3 shadow-sm">
                  <div className={`mb-3 flex items-center ${workspaceNavCollapsed?"justify-center":"justify-between"}`}><h2 className={workspaceNavCollapsed?"sr-only":"px-2 text-sm font-black"}>إدارة المتجر</h2><button type="button" onClick={()=>setWorkspaceNavCollapsed(value=>!value)} aria-label={workspaceNavCollapsed?"توسيع القائمة":"طي القائمة"} className="hidden size-9 place-items-center rounded-lg border border-line text-sm font-bold text-muted hover:border-primary hover:text-primary lg:grid">{workspaceNavCollapsed?"«":"»"}</button></div>
                  <div className="grid gap-1.5">
                    {getMerchantNavigation().map(section=><div key={section.id} className="mb-4 last:mb-0">{!workspaceNavCollapsed && <p className="px-3 pb-2 text-[11px] font-black text-muted">{section.label}</p>}<div className="grid gap-1">{section.items.map(item=><button key={item.id} type="button" title={item.label} aria-label={item.label} onClick={()=>{navigateWorkspace(item.id);setWorkspaceNavOpen(false);}} aria-current={workspaceView===item.id?"page":undefined} className={`flex min-h-11 items-center gap-3 rounded-xl px-3 py-2 text-sm font-bold transition ${workspaceView===item.id?"bg-[#fff0f2] text-[#d11a32]":"text-[#55555f] hover:bg-[#f6f6f7] hover:text-[#d11a32]"} ${workspaceNavCollapsed?"justify-center":""}`}><span aria-hidden="true" className="grid size-9 shrink-0 place-items-center rounded-xl bg-[#f5f5f6] text-lg font-bold text-[#d11a32]">{MERCHANT_ICON_GLYPHS[item.icon] ?? "•"}</span>{!workspaceNavCollapsed&&<span className="min-w-0 flex-1 text-right">{item.label}</span>}{!workspaceNavCollapsed&&workspaceView===item.id&&<span className="size-1.5 rounded-full bg-primary" />}</button>)}</div></div>)}
                  </div>
                  {!workspaceNavCollapsed&&<><div className="my-4 border-t border-line" /><p className="px-3 text-[11px] font-bold text-muted">إعدادات المتجر</p><div className="mt-2 grid gap-1">{[{key:"store_identity",label:"بيانات المتجر"},{key:"visual_identity",label:"الهوية البصرية"},{key:"contact",label:"وسائل التواصل"},{key:"delivery",label:"التوصيل"}].map(item=><button key={item.key} type="button" onClick={()=>{navigateWorkspace("setup");setWorkspaceActiveStep(item.key);setWorkspaceNavOpen(false);}} className="rounded-lg px-3 py-2 text-right text-xs font-semibold text-muted hover:bg-surface hover:text-primary">{item.label}</button>)}</div></>}
                </nav>
                <div className="relative overflow-hidden rounded-[1.75rem] bg-[#111111] p-6 text-white shadow-xl shadow-black/10"><span className="grid size-11 place-items-center rounded-xl bg-primary text-lg font-black">م</span><h2 className="mt-5 text-xl font-black">متجرك، بطريقتك</h2><p className="mt-2 text-sm leading-7 text-white/65">تجربة واحدة لإدارة المنتجات والطلبات والعملاء، مع إعدادات تتوسع مع نشاطك.</p></div>
                <div className="rounded-3xl border border-line bg-white p-5"><h3 className="font-extrabold">معلومات المتجر</h3><p className="mt-3 text-xs text-muted">اسم المتجر</p><p className="mt-1 font-bold">{store.name}</p><p className="mt-3 text-xs text-muted">معرّف المتجر</p><p dir="ltr" className="mt-1 break-all text-xs font-semibold">{store.storeId}</p><p className="mt-3 text-xs text-muted">العملة واللغة الافتراضيتان</p><p className="mt-1 text-sm font-bold">YER · العربية</p></div>
              </aside>
            </div>
          </section>
        )}
      </div>
      {!user && <footer className="border-t border-line bg-white"><div className="mx-auto flex max-w-7xl flex-col items-center gap-4 px-5 py-6 sm:flex-row sm:justify-between lg:px-10"><a href="/" className="inline-flex items-center gap-2.5" aria-label="MATJARI | متجري"><BrandLogo tone="light" /><span className="inline-flex items-center gap-2.5 whitespace-nowrap text-[#111111]"><span className="text-[19px] font-black leading-none tracking-[.08em]">MATJARI</span><span aria-hidden="true" className="h-6 w-px bg-[#111111]/35" /><span dir="rtl" className="text-[19px] font-extrabold leading-none">متجري</span></span></a><span className="text-xs text-muted">© {new Date().getFullYear()} متجري | منصة تجارة إلكترونية متعددة المتاجر</span></div></footer>}
    </main>
  );
}
