import { useCallback, useEffect, useMemo, useState } from 'react';
import { BookOpen, Loader2, ShieldCheck, ShoppingCart, Trash2 } from 'lucide-react';
import { toast } from 'sonner';
import { useAuth } from '@/contexts/AuthContext';
import { useLearnerOfficialSubjects } from '@/hooks/useLearnerOfficialSubjects';
import { apiFetch, apiUrl } from '@/lib/api';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';

interface Book {
  bookId: string;
  editionIdentifier: string;
  title: string;
  author: string;
  publisher: string;
  isbn: string;
  subjectId: string;
  subjectName: string;
  grade: number;
  curriculum: string;
  academicYear: number;
  language: string;
  description: string;
  coverImageUrl: string;
  pageCount: number;
  rentalPriceCents: number;
  taxIncludedCents: number;
  currency: string;
  rentalDurationMonths: number;
  installmentCount: number;
  paymentPlanEligible: boolean;
  cancellationTerms: string;
  refundTerms: string;
}

interface CartItem {
  bookId: string;
  addedAtUtc: string;
  book: Book | null;
  availabilityIssue?: string | null;
}

interface Installment {
  number: number;
  dueDate: string;
  amountCents: number;
}

interface RentalQuoteBook {
  bookId: string;
  rentalPriceCents: number;
  installmentCount: number;
  installments: Installment[];
}

interface PaymentMonth {
  number: number;
  dueDate: string;
  amountCents: number;
}

interface RentalQuote {
  currency: string;
  selectedBookCount: number;
  books: RentalQuoteBook[];
  bookRentalValueCents: number;
  includedBookTaxCents: number;
  combinedMonthlyBookInstallmentCents: number;
  premiumSelected: boolean;
  premiumAlreadyActive: boolean;
  premiumProductId: string | null;
  premiumDisplayName: string | null;
  premiumBillingFrequency: 'Monthly' | 'OnceOff' | null;
  premiumPriceCents: number;
  premiumFirstPaymentCents: number;
  premiumMonthlyChargeCents: number;
  premiumBenefits: string[];
  firstPaymentAmountCents: number;
  subsequentMonthlyAmountCents: number;
  totalContractualAmountCents: number;
  paymentSchedule: PaymentMonth[];
}

interface CommercialAddOnLine {
  productId: string;
  subjectId: string | null;
  quantity: number;
  displayName: string;
  unitPriceCents: number;
  lineTotalCents: number;
  billingType: string;
  entitlementQuantity: number;
  durationMinutes: number | null;
  termsStatus: string;
}

interface UnifiedPaymentMonth {
  number: number;
  dueDate: string;
  bookAmountCents: number;
  packageAmountCents: number;
  oneOffAddOnsCents: number;
  amountCents: number;
}

interface UnifiedCheckoutQuote {
  currency: string;
  catalogueVersion: string;
  packageId: string | null;
  packageName: string | null;
  packageMonthlyChargeCents: number;
  packageFeatures: string[];
  includedAssessmentSetsPerSubject: number;
  includedVoiceMinutes: number;
  addOns: CommercialAddOnLine[];
  oneOffAddOnTotalCents: number;
  books: RentalQuote | null;
  bookRentalValueCents: number;
  firstPaymentAmountCents: number;
  subsequentMonthlyAmountCents: number;
  totalContractualAmountCents: number;
  hasUnboundedMonthlySubscription: boolean;
  projectedScheduleTotalCents: number;
  taxPolicyConfigured: boolean;
  paymentSchedule: UnifiedPaymentMonth[];
}

interface CommercialCart {
  cartId: string;
  updatedAtUtc: string;
  selectedPackageId: string | null;
  books: CartItem[];
  addOns: CommercialAddOnLine[];
  quote: UnifiedCheckoutQuote | null;
}

interface CommercialPackage {
  packageId: string;
  displayName: string;
  monthlyPriceCents: number;
  includedFeatures: string[];
  includedAssessmentSetsPerSubject: number;
  includedVoiceMinutes: number;
}

interface CommercialAddOn {
  productId: string;
  displayName: string;
  description: string;
  priceCents: number;
  billingType: string;
  entitlementQuantity: number;
  durationMinutes: number | null;
  requiresSubject: boolean;
  termsStatus: string;
}

interface CommercialCatalogue {
  version: string;
  salesEnabled: boolean;
  taxPolicyConfigured: boolean;
  packages: CommercialPackage[];
  addOns: CommercialAddOn[];
}

interface RentalEntitlement {
  entitlementId: string;
  bookId: string;
  title: string;
  status: string;
  startsAtUtc: string;
  expiresAtUtc: string;
}

interface UnifiedCheckoutOrder {
  orderId: string;
  status: string;
  currency: string;
  firstPaymentAmountCents: number;
  subsequentMonthlyAmountCents: number;
  totalContractualAmountCents: number;
  termsVersion: string;
  projectedScheduleTotalCents: number;
  quote: UnifiedCheckoutQuote;
  paymentStatus: string;
  paymentActivationEnabled: boolean;
}

const termsVersion = 'lamp-commercial-v1';

async function getErrorMessage(response: Response): Promise<string> {
  const body = await response.json().catch(() => null) as { message?: string } | null;
  return body?.message ?? `Library request failed (${response.status}).`;
}

function formatMoney(cents: number, currency: string): string {
  return new Intl.NumberFormat('en-ZA', {
    style: 'currency',
    currency,
    minimumFractionDigits: 2,
  }).format(cents / 100);
}

function formatDate(value: string): string {
  return new Intl.DateTimeFormat('en-ZA', { dateStyle: 'medium', timeZone: 'UTC' }).format(new Date(value));
}

export default function DigitalLibrary() {
  const { user } = useAuth();
  const {
    subjects,
    academicYear,
    isLoading: isAcademicContextLoading,
    error: academicContextError,
  } = useLearnerOfficialSubjects();
  const [books, setBooks] = useState<Book[]>([]);
  const [cart, setCart] = useState<CommercialCart | null>(null);
  const [commercialCatalogue, setCommercialCatalogue] = useState<CommercialCatalogue | null>(null);
  const [selectedPackageId, setSelectedPackageId] = useState('');
  const [paperSubjectId, setPaperSubjectId] = useState('');
  const [rentals, setRentals] = useState<RentalEntitlement[]>([]);
  const [order, setOrder] = useState<UnifiedCheckoutOrder | null>(null);
  const [acceptedTerms, setAcceptedTerms] = useState(false);
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [checkoutKey, setCheckoutKey] = useState<string | null>(null);

  const fetchCart = useCallback(async () => {
    const response = await apiFetch(apiUrl('/api/v1/commerce/cart'));
    if (!response.ok) throw new Error(await getErrorMessage(response));
    const nextCart = await response.json() as CommercialCart;
    setCart(nextCart);
    setSelectedPackageId(nextCart.selectedPackageId ?? '');
  }, []);

  const load = useCallback(async () => {
    if (!user?.id) {
      setError('Sign in to view verified library books and your rental cart.');
      return;
    }
    if (isAcademicContextLoading) return;
    if (academicYear === null) {
      setError(academicContextError ?? 'A verified academic profile is required to browse books.');
      return;
    }
    setError(null);
    try {
      const [catalogueResponse, rentalsResponse, commercialResponse] = await Promise.all([
        apiFetch(apiUrl(`/api/v1/academic/library/catalogue/books?academicYear=${academicYear}`)),
        apiFetch(apiUrl('/api/v1/academic/library/my-rentals')),
        apiFetch(apiUrl('/api/v1/commerce/catalogue')),
      ]);
      if (!catalogueResponse.ok) throw new Error(await getErrorMessage(catalogueResponse));
      if (!rentalsResponse.ok) throw new Error(await getErrorMessage(rentalsResponse));
      if (!commercialResponse.ok) throw new Error(await getErrorMessage(commercialResponse));
      setBooks(await catalogueResponse.json() as Book[]);
      setRentals(await rentalsResponse.json() as RentalEntitlement[]);
      setCommercialCatalogue(await commercialResponse.json() as CommercialCatalogue);
      await fetchCart();
    } catch (loadError) {
      setError(loadError instanceof Error ? loadError.message : 'The verified library could not be loaded.');
    }
  }, [academicContextError, academicYear, fetchCart, isAcademicContextLoading, user?.id]);

  useEffect(() => {
    void load();
  }, [load]);

  useEffect(() => {
    if (!paperSubjectId && subjects.length > 0) {
      setPaperSubjectId(subjects[0].subjectId);
    }
  }, [paperSubjectId, subjects]);

  const bookCount = useMemo(() => cart?.books.length ?? 0, [cart]);
  const addOnCount = useMemo(
    () => cart?.addOns.reduce((total, item) => total + item.quantity, 0) ?? 0,
    [cart],
  );
  const paperBundle = commercialCatalogue?.addOns.find((item) => item.productId === 'question_paper_bundle');
  const tutoringLesson = commercialCatalogue?.addOns.find((item) => item.productId === 'live_tutoring_lesson');

  const addToCart = async (book: Book) => {
    setBusy(true);
    try {
      const response = await apiFetch(apiUrl('/api/v1/academic/library/cart/items'), {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ bookId: book.bookId }),
      });
      if (!response.ok) throw new Error(await getErrorMessage(response));
      await fetchCart();
      setCheckoutKey(null);
      setOrder(null);
      setAcceptedTerms(false);
      toast.success(`${book.title} added to your cart.`);
    } catch (addError) {
      toast.error(addError instanceof Error ? addError.message : 'Could not add this book.');
    } finally {
      setBusy(false);
    }
  };

  const removeFromCart = async (bookId: string) => {
    setBusy(true);
    try {
      const response = await apiFetch(apiUrl(`/api/v1/academic/library/cart/items/${encodeURIComponent(bookId)}`), {
        method: 'DELETE',
      });
      if (!response.ok) throw new Error(await getErrorMessage(response));
      await fetchCart();
      setCheckoutKey(null);
      setOrder(null);
      setAcceptedTerms(false);
    } catch (removeError) {
      toast.error(removeError instanceof Error ? removeError.message : 'Could not remove this book.');
    } finally {
      setBusy(false);
    }
  };

  const updatePackage = async (packageId: string) => {
    setSelectedPackageId(packageId);
    setCheckoutKey(null);
    setOrder(null);
    setAcceptedTerms(false);
    setBusy(true);
    try {
      const response = await apiFetch(apiUrl('/api/v1/commerce/cart/package'), {
        method: 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ packageId: packageId || null }),
      });
      if (!response.ok) throw new Error(await getErrorMessage(response));
      setCart(await response.json() as CommercialCart);
    } catch (packageError) {
      setSelectedPackageId(cart?.selectedPackageId ?? '');
      toast.error(packageError instanceof Error ? packageError.message : 'Could not select the package.');
    } finally {
      setBusy(false);
    }
  };

  const updateAddOn = async (productId: string, subjectId: string | null, quantity: number) => {
    setCheckoutKey(null);
    setOrder(null);
    setAcceptedTerms(false);
    setBusy(true);
    try {
      const response = await apiFetch(apiUrl('/api/v1/commerce/cart/add-ons'), {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ productId, subjectId, quantity }),
      });
      if (!response.ok) throw new Error(await getErrorMessage(response));
      setCart(await response.json() as CommercialCart);
    } catch (addOnError) {
      toast.error(addOnError instanceof Error ? addOnError.message : 'Could not update the add-on.');
    } finally {
      setBusy(false);
    }
  };

  const removeAddOn = async (line: CommercialAddOnLine) => {
    setBusy(true);
    try {
      const subjectQuery = line.subjectId ? `?subjectId=${encodeURIComponent(line.subjectId)}` : '';
      const response = await apiFetch(apiUrl(`/api/v1/commerce/cart/add-ons/${encodeURIComponent(line.productId)}${subjectQuery}`), {
        method: 'DELETE',
      });
      if (!response.ok) throw new Error(await getErrorMessage(response));
      setCart(await response.json() as CommercialCart);
      setCheckoutKey(null);
      setOrder(null);
      setAcceptedTerms(false);
    } catch (removeError) {
      toast.error(removeError instanceof Error ? removeError.message : 'Could not remove the add-on.');
    } finally {
      setBusy(false);
    }
  };

  const beginCheckout = async () => {
    if (!cart?.quote || !acceptedTerms) return;
    setBusy(true);
    const idempotencyKey = checkoutKey ?? crypto.randomUUID();
    setCheckoutKey(idempotencyKey);
    try {
      const response = await apiFetch(apiUrl('/api/v1/commerce/checkout'), {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          idempotencyKey,
          acceptedTerms: true,
          termsVersion,
        }),
      });
      if (!response.ok) throw new Error(await getErrorMessage(response));
      setOrder(await response.json() as UnifiedCheckoutOrder);
    } catch (checkoutError) {
      toast.error(checkoutError instanceof Error ? checkoutError.message : 'Checkout could not be created.');
    } finally {
      setBusy(false);
    }
  };

  if (error) {
    return (
      <Card className="mx-auto max-w-3xl border-amber-200 bg-amber-50">
        <CardHeader>
          <CardTitle>Verified library unavailable</CardTitle>
          <CardDescription role="status">{error}</CardDescription>
        </CardHeader>
        <CardContent>
          <p className="text-sm text-slate-700">Only approved catalogue records are shown. No sample books, prices, payment confirmations, or reader content are fabricated.</p>
          <Button className="mt-4" onClick={() => void load()}>Try again</Button>
        </CardContent>
      </Card>
    );
  }

  return (
    <main className="mx-auto max-w-7xl space-y-6 p-4 text-slate-900 md:p-6">
      <header className="rounded-xl border-b-4 border-amber-500 bg-slate-950 p-5 text-white">
        <div className="flex flex-wrap items-center justify-between gap-4">
          <div>
            <div className="flex items-center gap-2 text-xs font-semibold uppercase tracking-wider text-amber-300">
              <ShieldCheck className="h-4 w-4" /> Verified curriculum library
            </div>
            <h1 className="mt-2 text-2xl font-bold">My Lamp Library</h1>
            <p className="mt-1 text-sm text-slate-300">Books are listed only when verified subject enrolment, approved pricing, and current publisher rights match.</p>
          </div>
          <Badge className="flex items-center gap-2 bg-violet-800 px-3 py-2 text-white">
            <ShoppingCart className="h-4 w-4" /> Unified cart ({bookCount + addOnCount + (cart?.selectedPackageId ? 1 : 0)})
          </Badge>
        </div>
      </header>

      <section aria-labelledby="verified-books-heading">
        <h2 id="verified-books-heading" className="mb-3 text-xl font-semibold">Books matched to your confirmed subjects</h2>
        {books.length === 0 ? (
          <p className="rounded-lg border border-dashed p-5 text-sm text-slate-600">No currently approved book editions and rental prices match your verified academic profile.</p>
        ) : (
          <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
            {books.map((book) => (
              <Card key={book.bookId} className="flex flex-col">
                <CardHeader className="pb-3">
                  <div className="flex gap-3">
                    {book.coverImageUrl && <img src={book.coverImageUrl} alt="" className="h-28 w-20 rounded border object-cover" />}
                    <div className="min-w-0">
                      <Badge variant="outline">{book.curriculum} · Grade {book.grade} · {book.academicYear}</Badge>
                      <CardTitle className="mt-2 text-base">{book.title}</CardTitle>
                      <CardDescription>{book.subjectName} · {book.language}</CardDescription>
                    </div>
                  </div>
                </CardHeader>
                <CardContent className="mt-auto space-y-3">
                  <p className="text-sm text-slate-600">{book.description}</p>
                  <div className="border-t pt-3 text-sm">
                    <p className="font-semibold">{formatMoney(book.rentalPriceCents, book.currency)} total rental</p>
                    <p>{book.installmentCount} monthly instalments · {book.rentalDurationMonths} months reading term</p>
                    <p className="mt-1 text-xs text-slate-500">Payment and reading-access durations are separate.</p>
                  </div>
                  <Button className="w-full bg-violet-800 hover:bg-violet-900" disabled={busy} onClick={() => void addToCart(book)}>
                    Add rental to cart
                  </Button>
                </CardContent>
              </Card>
            ))}
          </div>
        )}
      </section>

      <section aria-labelledby="cart-heading">
        <Card>
          <CardHeader>
            <CardTitle id="cart-heading" className="flex items-center gap-2"><ShoppingCart className="h-5 w-5" /> One unified checkout</CardTitle>
            <CardDescription>Package, book rentals, and eligible add-ons share one learner-owned cart and one server-calculated order.</CardDescription>
          </CardHeader>
          <CardContent className="space-y-4">
            <div className="grid gap-4 rounded-lg border p-4 md:grid-cols-2">
              <div className="space-y-2">
                <label htmlFor="commercial-package" className="block text-sm font-medium">Monthly package</label>
                <select
                  id="commercial-package"
                  value={selectedPackageId}
                  disabled={busy}
                  onChange={(event) => void updatePackage(event.target.value)}
                  className="w-full rounded-md border bg-white p-2 text-sm"
                >
                  <option value="">No package</option>
                  {(commercialCatalogue?.packages ?? []).map((plan) => (
                    <option key={plan.packageId} value={plan.packageId}>
                      {plan.displayName} · {formatMoney(plan.monthlyPriceCents, 'ZAR')} / month
                    </option>
                  ))}
                </select>
                {selectedPackageId && (() => {
                  const plan = commercialCatalogue?.packages.find((item) => item.packageId === selectedPackageId);
                  if (!plan) return null;
                  return (
                    <div className="text-xs text-slate-600">
                      <p>{plan.includedAssessmentSetsPerSubject} assessment sets per confirmed subject; reset period requires approval.</p>
                      <p>{plan.includedVoiceMinutes} included voice minutes per month.</p>
                      <p>Included features: {plan.includedFeatures.join(', ').replaceAll('_', ' ')}.</p>
                    </div>
                  );
                })()}
              </div>
              <div className="space-y-3">
                <p className="text-sm font-medium">One-off add-ons</p>
                <div className="space-y-2 rounded-md bg-slate-50 p-3 text-sm">
                  <label htmlFor="paper-subject" className="block text-xs text-slate-600">Subject for two-paper bundle</label>
                  <select
                    id="paper-subject"
                    value={paperSubjectId}
                    disabled={busy || subjects.length === 0}
                    onChange={(event) => setPaperSubjectId(event.target.value)}
                    className="w-full rounded-md border bg-white p-2 text-sm"
                  >
                    <option value="">Choose a confirmed subject</option>
                    {subjects.map((subject) => (
                      <option key={subject.subjectId} value={subject.subjectId}>{subject.subjectName}</option>
                    ))}
                  </select>
                  <Button
                    variant="outline"
                    disabled={busy || !paperSubjectId || !paperBundle}
                    onClick={() => {
                      const quantity = cart?.addOns.find((item) =>
                        item.productId === 'question_paper_bundle' && item.subjectId === paperSubjectId)?.quantity ?? 0;
                      void updateAddOn('question_paper_bundle', paperSubjectId, quantity + 1);
                    }}
                  >
                    Add 2 papers · {paperBundle ? formatMoney(paperBundle.priceCents, 'ZAR') : 'price unavailable'}
                  </Button>
                  <Button
                    variant="outline"
                    disabled={busy || !tutoringLesson}
                    onClick={() => {
                      const quantity = cart?.addOns.find((item) => item.productId === 'live_tutoring_lesson' && !item.subjectId)?.quantity ?? 0;
                      void updateAddOn('live_tutoring_lesson', null, quantity + 1);
                    }}
                  >
                    Add 1 tutoring hour · {tutoringLesson ? formatMoney(tutoringLesson.priceCents, 'ZAR') : 'price unavailable'}
                  </Button>
                </div>
                {(commercialCatalogue?.addOns ?? []).map((product) => (
                  <p key={product.productId} className="text-xs text-slate-500">
                    {product.description} Terms: {product.termsStatus.toLowerCase().replaceAll('_', ' ')}.
                  </p>
                ))}
              </div>
            </div>

            {(cart?.books ?? []).map((item) => {
              const bookQuote = cart?.quote?.books?.books.find((quoteBook) => quoteBook.bookId === item.bookId);
              return (
                <div key={item.bookId} className="flex flex-wrap items-start justify-between gap-3 border-b pb-3">
                  <div>
                    <p className="font-medium">{item.book?.title ?? item.bookId}</p>
                    {item.book ? (
                      <>
                        <p className="text-sm text-slate-600">
                          {formatMoney(item.book.rentalPriceCents, item.book.currency)} · {item.book.installmentCount} payments · {item.book.rentalDurationMonths} month rental
                        </p>
                        <p className="text-xs text-slate-600">Cancellation: {item.book.cancellationTerms}</p>
                        <p className="text-xs text-slate-600">Refunds: {item.book.refundTerms}</p>
                        {bookQuote && <p className="text-xs text-slate-600">Schedule: {bookQuote.installments.map((part) => formatMoney(part.amountCents, item.book!.currency)).join(' · ')}</p>}
                      </>
                    ) : <p className="text-sm text-amber-700">{item.availabilityIssue ?? 'This edition is no longer eligible.'}</p>}
                  </div>
                  <Button variant="outline" size="sm" disabled={busy} onClick={() => void removeFromCart(item.bookId)} aria-label={`Remove ${item.book?.title ?? 'book'} from cart`}>
                    <Trash2 className="mr-1 h-4 w-4" /> Remove
                  </Button>
                </div>
              );
            })}

            {(cart?.addOns ?? []).map((line) => (
              <div key={`${line.productId}:${line.subjectId ?? ''}`} className="flex flex-wrap items-start justify-between gap-3 border-b pb-3">
                <div>
                  <p className="font-medium">{line.displayName}{line.subjectId ? ` · ${subjects.find((subject) => subject.subjectId === line.subjectId)?.subjectName ?? line.subjectId}` : ''}</p>
                  <p className="text-sm text-slate-600">
                    {line.quantity} × {formatMoney(line.unitPriceCents, cart?.quote?.currency ?? 'ZAR')} · {line.entitlementQuantity} {line.productId === 'question_paper_bundle' ? 'papers' : 'lesson(s)'}
                    {line.durationMinutes ? ` · ${line.durationMinutes} minutes each` : ''} · charged once
                  </p>
                  <p className="text-xs text-amber-700">Purchase terms: {line.termsStatus.toLowerCase().replaceAll('_', ' ')}.</p>
                </div>
                <Button variant="outline" size="sm" disabled={busy} onClick={() => void removeAddOn(line)}>
                  <Trash2 className="mr-1 h-4 w-4" /> Remove
                </Button>
              </div>
            ))}

            {cart?.quote && (
              <div className="grid gap-4 rounded-lg bg-slate-50 p-4 md:grid-cols-2">
                <div className="space-y-1 text-sm">
                  {cart.quote.packageName && (
                    <p>{cart.quote.packageName}: <strong>{formatMoney(cart.quote.packageMonthlyChargeCents, cart.quote.currency)} monthly</strong></p>
                  )}
                  <p>Book rental value: <strong>{formatMoney(cart.quote.bookRentalValueCents, cart.quote.currency)}</strong></p>
                  <p>One-off add-ons: <strong>{formatMoney(cart.quote.oneOffAddOnTotalCents, cart.quote.currency)}</strong></p>
                  <p>Book instalment in first payment: <strong>{formatMoney(cart.quote.books?.combinedMonthlyBookInstallmentCents ?? 0, cart.quote.currency)}</strong></p>
                  <p>Tax: {cart.quote.taxPolicyConfigured ? 'included as shown in approved catalogue prices' : 'not configured; no tax amount is asserted'}</p>
                  <p className="pt-2 font-semibold">First payment: {formatMoney(cart.quote.firstPaymentAmountCents, cart.quote.currency)}</p>
                  <p>Subsequent payment: {formatMoney(cart.quote.subsequentMonthlyAmountCents, cart.quote.currency)}</p>
                  {cart.quote.hasUnboundedMonthlySubscription ? (
                    <p className="text-xs text-amber-700">The package recurs monthly. Its cancellation terms are not approved, so a fixed contractual total cannot be stated.</p>
                  ) : (
                    <p>Fixed contractual amount: {formatMoney(cart.quote.totalContractualAmountCents, cart.quote.currency)}</p>
                  )}
                  <p className="text-xs text-slate-500">Displayed schedule projection: {formatMoney(cart.quote.projectedScheduleTotalCents, cart.quote.currency)}; this is not a fixed subscription commitment.</p>
                  {cart.quote.books?.books.map((book) => {
                    const finalPayment = book.installments[book.installments.length - 1];
                    return (
                      <p key={book.bookId} className="text-xs text-slate-600">
                        {book.bookId} final instalment: {formatMoney(finalPayment.amountCents, cart.quote!.currency)}.
                      </p>
                    );
                  })}
                  {cart.quote.paymentSchedule.map((month) => (
                    <p key={month.number} className="text-xs text-slate-600">
                      Payment {month.number} ({formatDate(month.dueDate)}): {formatMoney(month.amountCents, cart.quote!.currency)}
                    </p>
                  ))}
                </div>
                <div className="space-y-3">
                  <p className="text-sm font-semibold">Package and add-on selections</p>
                  <p className="text-xs text-slate-600">The server revalidates each line and stores an immutable price snapshot with the order.</p>
                  {!commercialCatalogue?.salesEnabled && (
                    <p className="rounded-md border border-amber-300 bg-amber-50 p-3 text-xs text-amber-900">
                      Commercial checkout is disabled. Prices are for calculation only; purchase terms and tax treatment are not approved.
                    </p>
                  )}
                </div>
              </div>
            )}

            {cart?.quote && (
              <>
                <label className="flex items-start gap-2 text-sm">
                  <input type="checkbox" checked={acceptedTerms} onChange={(event) => { setAcceptedTerms(event.target.checked); setCheckoutKey(null); setOrder(null); }} className="mt-1" />
                  <span>I acknowledge this is a quote-only review, not consent to purchase or payment authorization. Saving it does not charge me or activate any entitlement.</span>
                </label>
                <Button onClick={() => void beginCheckout()} disabled={busy || !acceptedTerms} className="w-full bg-violet-800 hover:bg-violet-900 md:w-auto">
                  {busy && <Loader2 className="mr-2 h-4 w-4 animate-spin" />}
                  Save unified checkout order
                </Button>
              </>
            )}

            {order && (
              <div role="status" className="rounded-lg border border-amber-300 bg-amber-50 p-4 text-sm">
                <p className="font-semibold">Order {order.orderId} saved · {order.status}</p>
                <p>First payment: {formatMoney(order.firstPaymentAmountCents, order.currency)}</p>
                <p>Next monthly payment: {formatMoney(order.subsequentMonthlyAmountCents, order.currency)}</p>
                <p>Payment activation: {order.paymentActivationEnabled ? 'enabled' : 'disabled'}. No payment was taken and all purchase entitlements remain pending.</p>
              </div>
            )}

            <p className="text-xs text-slate-500">
              No charge or feature activation occurs here. A verified provider settlement and approved package/add-on terms are required before any purchase can grant access.
            </p>
          </CardContent>
        </Card>
      </section>

      <section aria-labelledby="rentals-heading">
        <h2 id="rentals-heading" className="mb-3 text-xl font-semibold">My rentals</h2>
        {rentals.length === 0 ? (
          <p className="rounded-lg border border-dashed p-5 text-sm text-slate-600">No active paid rentals.</p>
        ) : (
          <div className="grid gap-3 sm:grid-cols-2">
            {rentals.map((rental) => (
              <Card key={rental.entitlementId}>
                <CardContent className="flex items-center gap-3 p-4">
                  <BookOpen className="h-5 w-5 text-violet-800" />
                  <div>
                    <p className="font-semibold">{rental.title}</p>
                    <p className="text-xs text-slate-600">Access expires {formatDate(rental.expiresAtUtc)}</p>
                    <p className="text-xs text-amber-700">Protected reader is unavailable until a licensed content provider is configured.</p>
                  </div>
                </CardContent>
              </Card>
            ))}
          </div>
        )}
      </section>
    </main>
  );
}
