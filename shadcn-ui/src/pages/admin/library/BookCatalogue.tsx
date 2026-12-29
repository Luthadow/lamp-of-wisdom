import { useCallback, useEffect, useState } from 'react';
import type { FormEvent, ReactNode } from 'react';
import { AlertTriangle, CheckCircle2, LoaderCircle, Search, XCircle } from 'lucide-react';
import { toast } from 'sonner';
import { apiFetch, apiUrl } from '@/lib/api';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';
import { Input } from '@/components/ui/input';
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from '@/components/ui/table';

interface Edition {
  bookId: string;
  title: string;
  editionIdentifier: string;
  author: string;
  publisher: string;
  isbn: string;
  subjectId: string;
  language: string;
  academicYearFrom: number;
  academicYearTo: number;
  publisherLicenseExpiresAtUtc: string;
  status: string;
  submittedAtUtc: string;
  currentRentalPriceCents: number | null;
  currentRentalPriceCurrency: string | null;
}

interface CatalogueResponse {
  asOfUtc: string;
  returnedCount: number;
  limit: number;
  editions: Edition[];
}

interface PendingBook {
  bookId: string;
  subjectId: string;
  editionIdentifier: string;
  title: string;
  author: string;
  publisher: string;
  isbn: string;
  language: string;
  publisherLicenseReference: string;
  publisherLicenseExpiresAtUtc: string;
  sourceDocument: string;
  sourceUrl: string;
  submittedByUserId: string;
  submittedAtUtc: string;
}

interface PendingPrice {
  priceId: string;
  bookId: string;
  rentalPriceCents: number;
  taxIncludedCents: number;
  currency: string;
  rentalDurationMonths: number;
  installmentCount: number;
  paymentPlanEligible: boolean;
  cancellationTerms: string;
  refundTerms: string;
  effectiveFromUtc: string;
  effectiveToUtc: string;
  submittedByUserId: string;
  submittedAtUtc: string;
}

interface PendingPremiumProduct {
  premiumProductId: string;
  displayName: string;
  priceCents: number;
  currency: string;
  billingFrequency: string;
  billingDurationMonths: number;
  benefitsJson: string;
  terms: string;
  effectiveFromUtc: string;
  effectiveToUtc: string;
  submittedByUserId: string;
  submittedAtUtc: string;
}

interface PendingResponse {
  pendingBooks: PendingBook[];
  pendingPrices: PendingPrice[];
  pendingPremiumProducts: PendingPremiumProduct[];
}

const statuses = ['ALL', 'PENDING_REVIEW', 'APPROVED_FOR_USE', 'REJECTED', 'SUSPENDED', 'WITHDRAWN', 'LICENCE_EXPIRED'];
const formatMoney = (cents: number, currency = 'ZAR') => new Intl.NumberFormat('en-ZA', {
  style: 'currency',
  currency,
}).format(cents / 100);
const formatDate = (value: string) => new Date(value).toLocaleDateString();

async function requestError(response: Response): Promise<Error> {
  const body = await response.json() as { message?: string; code?: string };
  return new Error(body.message || body.code || `Request failed (${response.status}).`);
}

export default function BookCatalogue() {
  const [editions, setEditions] = useState<Edition[]>([]);
  const [pending, setPending] = useState<PendingResponse>({
    pendingBooks: [],
    pendingPrices: [],
    pendingPremiumProducts: [],
  });
  const [status, setStatus] = useState('ALL');
  const [searchInput, setSearchInput] = useState('');
  const [search, setSearch] = useState('');
  const [reviewNotes, setReviewNotes] = useState<Record<string, string>>({});
  const [loading, setLoading] = useState(true);
  const [busyKey, setBusyKey] = useState<string | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [asOfUtc, setAsOfUtc] = useState<string | null>(null);

  const load = useCallback(async () => {
    setLoading(true);
    setError(null);
    const query = new URLSearchParams({ limit: '100' });
    if (status !== 'ALL') query.set('status', status);
    if (search) query.set('search', search);
    try {
      const [catalogueResponse, pendingResponse] = await Promise.all([
        apiFetch(apiUrl(`/api/v1/admin/library/catalogue?${query.toString()}`)),
        apiFetch(apiUrl('/api/v1/academic/library/catalogue/pending-review')),
      ]);
      if (!catalogueResponse.ok) throw await requestError(catalogueResponse);
      if (!pendingResponse.ok) throw await requestError(pendingResponse);
      const catalogue = await catalogueResponse.json() as CatalogueResponse;
      setEditions(catalogue.editions);
      setAsOfUtc(catalogue.asOfUtc);
      setPending(await pendingResponse.json() as PendingResponse);
    } catch (loadError) {
      const message = loadError instanceof Error ? loadError.message : 'The library catalogue could not be loaded.';
      setEditions([]);
      setPending({ pendingBooks: [], pendingPrices: [], pendingPremiumProducts: [] });
      setError(message);
      toast.error(message);
    } finally {
      setLoading(false);
    }
  }, [search, status]);

  useEffect(() => {
    void load();
  }, [load]);

  const searchCatalogue = (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    setSearch(searchInput.trim());
  };

  const submitReview = async (
    key: string,
    endpoint: string,
    approve: boolean,
  ) => {
    const notes = reviewNotes[key]?.trim();
    if (!notes) {
      toast.error('Enter review notes before recording a decision.');
      return;
    }

    setBusyKey(key);
    try {
      const response = await apiFetch(apiUrl(endpoint), {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ approve, notes }),
      });
      if (!response.ok) throw await requestError(response);
      setReviewNotes(current => ({ ...current, [key]: '' }));
      toast.success(approve ? 'Approval recorded.' : 'Rejection recorded.');
      await load();
    } catch (reviewError) {
      toast.error(reviewError instanceof Error ? reviewError.message : 'The review decision could not be recorded.');
    } finally {
      setBusyKey(null);
    }
  };

  return (
    <div className="space-y-6">
      <div>
        <h2 className="text-2xl font-bold tracking-tight text-[#11152B]">Book Catalogue Governance</h2>
        <p className="mt-1 text-sm text-slate-500">
          Edition records and review queues are loaded from the authoritative catalogue database.
          {asOfUtc ? ` Updated ${new Date(asOfUtc).toLocaleString()}.` : ''}
        </p>
      </div>

      <div role="status" className="flex gap-3 rounded-lg border border-amber-200 bg-amber-50 p-4 text-sm text-amber-950">
        <AlertTriangle className="mt-0.5 h-5 w-5 shrink-0" />
        <div>
          <strong>Book approvals are blocked.</strong> No protected content store, malware scanner, or rendition verifier is configured.
          A storage-reference string alone is not proof that a safe reader asset exists. Rejection and price review remain available.
        </div>
      </div>

      {error && (
        <div role="alert" className="rounded-lg border border-red-200 bg-red-50 p-4 text-sm text-red-800">
          Catalogue data unavailable: {error}
        </div>
      )}

      <Card>
        <CardHeader>
          <div className="flex flex-wrap items-end justify-between gap-4">
            <div>
              <CardTitle>Catalogue editions</CardTitle>
              <CardDescription>Actual book records only. Private content references and source URLs are not returned by this endpoint.</CardDescription>
            </div>
            <form onSubmit={searchCatalogue} className="flex flex-wrap gap-2">
              <Input
                aria-label="Search book catalogue"
                placeholder="Search title, publisher, ISBN, or ID"
                value={searchInput}
                onChange={event => setSearchInput(event.target.value)}
                className="min-w-60"
              />
              <select
                aria-label="Filter catalogue status"
                className="h-10 rounded-md border bg-white px-3 text-sm"
                value={status}
                onChange={event => setStatus(event.target.value)}
              >
                {statuses.map(item => <option key={item} value={item}>{item.replaceAll('_', ' ')}</option>)}
              </select>
              <Button type="submit" variant="outline" disabled={loading}>
                <Search className="mr-2 h-4 w-4" />
                Search
              </Button>
              <Button type="button" variant="outline" onClick={() => void load()} disabled={loading}>
                Refresh
              </Button>
            </form>
          </div>
        </CardHeader>
        <CardContent>
          <div className="rounded-md border">
            <Table>
              <TableHeader>
                <TableRow>
                  <TableHead>Edition</TableHead>
                  <TableHead>Publisher / ISBN</TableHead>
                  <TableHead>Subject · language · years</TableHead>
                  <TableHead>Licence expiry</TableHead>
                  <TableHead>Current approved price</TableHead>
                  <TableHead>Status</TableHead>
                </TableRow>
              </TableHeader>
              <TableBody>
                {loading ? (
                  <TableRow><TableCell colSpan={6} className="py-8 text-center text-slate-500">Loading authoritative catalogue…</TableCell></TableRow>
                ) : editions.length === 0 ? (
                  <TableRow><TableCell colSpan={6} className="py-8 text-center text-slate-500">No catalogue editions match this filter.</TableCell></TableRow>
                ) : editions.map(edition => (
                  <TableRow key={edition.bookId}>
                    <TableCell>
                      <div className="font-medium">{edition.title}</div>
                      <div className="text-xs text-slate-500">{edition.editionIdentifier} · {edition.author}</div>
                      <div className="font-mono text-[10px] text-slate-400">{edition.bookId}</div>
                    </TableCell>
                    <TableCell>
                      <div>{edition.publisher}</div>
                      <div className="text-xs text-slate-500">{edition.isbn}</div>
                    </TableCell>
                    <TableCell className="text-xs">
                      {edition.subjectId}<br />{edition.language} · {edition.academicYearFrom}–{edition.academicYearTo}
                    </TableCell>
                    <TableCell>{formatDate(edition.publisherLicenseExpiresAtUtc)}</TableCell>
                    <TableCell>
                      {edition.currentRentalPriceCents === null
                        ? 'No effective approved price'
                        : formatMoney(edition.currentRentalPriceCents, edition.currentRentalPriceCurrency || 'ZAR')}
                    </TableCell>
                    <TableCell><Badge variant="outline">{edition.status.replaceAll('_', ' ')}</Badge></TableCell>
                  </TableRow>
                ))}
              </TableBody>
            </Table>
          </div>
          <p className="mt-2 text-xs text-slate-500">Showing up to 100 matching editions. Status and amounts come from current persisted records.</p>
        </CardContent>
      </Card>

      <ReviewQueue title="Book metadata and rights review" description="Book metadata may be rejected with notes. Approval is blocked until the uploaded asset can be verified." empty={pending.pendingBooks.length === 0}>
        {pending.pendingBooks.map(book => {
          const key = `book:${book.bookId}`;
          return (
            <div key={book.bookId} className="space-y-3 rounded-lg border p-4">
              <div className="flex flex-wrap items-start justify-between gap-3">
                <div>
                  <div className="font-semibold">{book.title} · {book.editionIdentifier}</div>
                  <div className="text-sm text-slate-600">{book.author} · {book.publisher} · ISBN {book.isbn}</div>
                  <div className="mt-1 text-xs text-slate-500">Subject {book.subjectId} · {book.language} · submitted {formatDate(book.submittedAtUtc)} · licence expires {formatDate(book.publisherLicenseExpiresAtUtc)}</div>
                  <div className="mt-1 text-xs text-slate-500">Rights reference: {book.publisherLicenseReference}</div>
                </div>
                <Badge variant="outline">PENDING REVIEW</Badge>
              </div>
              <textarea
                aria-label={`Review notes for ${book.title}`}
                className="min-h-20 w-full rounded-md border bg-white p-3 text-sm"
                maxLength={2000}
                placeholder="Record the review decision and any correction required."
                value={reviewNotes[key] || ''}
                onChange={event => setReviewNotes(current => ({ ...current, [key]: event.target.value }))}
              />
              <div className="flex flex-wrap gap-2">
                <Button
                  variant="outline"
                  disabled
                  title="A verified protected-content provider is required before approval."
                >
                  <CheckCircle2 className="mr-2 h-4 w-4" />
                  Approve unavailable
                </Button>
                <Button
                  variant="destructive"
                  disabled={busyKey === key}
                  onClick={() => void submitReview(key, `/api/v1/academic/library/catalogue/books/${encodeURIComponent(book.bookId)}/review`, false)}
                >
                  {busyKey === key ? <LoaderCircle className="mr-2 h-4 w-4 animate-spin" /> : <XCircle className="mr-2 h-4 w-4" />}
                  Reject edition
                </Button>
              </div>
            </div>
          );
        })}
      </ReviewQueue>

      <ReviewQueue title="Rental price review" description="Approve or reject submitted ZAR prices and terms. Approved price changes do not alter historical checkout snapshots." empty={pending.pendingPrices.length === 0}>
        {pending.pendingPrices.map(price => {
          const key = `price:${price.priceId}`;
          return (
            <div key={price.priceId} className="space-y-3 rounded-lg border p-4">
              <div className="flex flex-wrap items-start justify-between gap-3">
                <div>
                  <div className="font-semibold">{formatMoney(price.rentalPriceCents, price.currency)} · {price.rentalDurationMonths} month access</div>
                  <div className="text-sm text-slate-600">Edition {price.bookId} · {price.installmentCount} payment(s) · eligible: {price.paymentPlanEligible ? 'yes' : 'no'}</div>
                  <div className="mt-1 text-xs text-slate-500">Effective {formatDate(price.effectiveFromUtc)} – {formatDate(price.effectiveToUtc)} · submitted {formatDate(price.submittedAtUtc)}</div>
                  <div className="mt-1 text-xs text-slate-500">Cancellation: {price.cancellationTerms} · Refund: {price.refundTerms}</div>
                </div>
                <Badge variant="outline">PENDING REVIEW</Badge>
              </div>
              <textarea
                aria-label={`Review notes for price ${price.priceId}`}
                className="min-h-20 w-full rounded-md border bg-white p-3 text-sm"
                maxLength={2000}
                placeholder="Record the pricing review decision."
                value={reviewNotes[key] || ''}
                onChange={event => setReviewNotes(current => ({ ...current, [key]: event.target.value }))}
              />
              <ReviewButtons
                busy={busyKey === key}
                onApprove={() => void submitReview(key, `/api/v1/academic/library/catalogue/prices/${encodeURIComponent(price.priceId)}/review`, true)}
                onReject={() => void submitReview(key, `/api/v1/academic/library/catalogue/prices/${encodeURIComponent(price.priceId)}/review`, false)}
              />
            </div>
          );
        })}
      </ReviewQueue>

      <ReviewQueue title="Library Premium offer review" description="These offers remain non-transactional while the payment gate is disabled." empty={pending.pendingPremiumProducts.length === 0}>
        {pending.pendingPremiumProducts.map(product => {
          const key = `premium:${product.premiumProductId}`;
          return (
            <div key={product.premiumProductId} className="space-y-3 rounded-lg border p-4">
              <div className="flex flex-wrap items-start justify-between gap-3">
                <div>
                  <div className="font-semibold">{product.displayName} · {formatMoney(product.priceCents, product.currency)}</div>
                  <div className="text-sm text-slate-600">{product.billingFrequency} · {product.billingDurationMonths} month term</div>
                  <div className="mt-1 text-xs text-slate-500">{product.terms}</div>
                </div>
                <Badge variant="outline">PENDING REVIEW</Badge>
              </div>
              <textarea
                aria-label={`Review notes for ${product.displayName}`}
                className="min-h-20 w-full rounded-md border bg-white p-3 text-sm"
                maxLength={2000}
                placeholder="Record the offer review decision."
                value={reviewNotes[key] || ''}
                onChange={event => setReviewNotes(current => ({ ...current, [key]: event.target.value }))}
              />
              <ReviewButtons
                busy={busyKey === key}
                onApprove={() => void submitReview(key, `/api/v1/academic/library/premium-products/${encodeURIComponent(product.premiumProductId)}/review`, true)}
                onReject={() => void submitReview(key, `/api/v1/academic/library/premium-products/${encodeURIComponent(product.premiumProductId)}/review`, false)}
              />
            </div>
          );
        })}
      </ReviewQueue>

      <Card className="border-amber-200 bg-amber-50">
        <CardHeader>
          <CardTitle className="text-base">Publisher intake and protected assets are not activated</CardTitle>
          <CardDescription>
            This repository has no publisher organisation/membership workflow or verified upload, malware scanning, and protected rendition provider. There is no safe “Add New Title” shortcut. Existing metadata review is available above; a book cannot be approved for learner discovery through this screen until the asset verification foundation exists.
          </CardDescription>
        </CardHeader>
      </Card>
    </div>
  );
}

function ReviewQueue({
  title,
  description,
  empty,
  children,
}: {
  title: string;
  description: string;
  empty: boolean;
  children: ReactNode;
}) {
  return (
    <Card>
      <CardHeader>
        <CardTitle>{title}</CardTitle>
        <CardDescription>{description}</CardDescription>
      </CardHeader>
      <CardContent className="space-y-3">
        {empty ? <p className="text-sm text-slate-500">No pending records in the database.</p> : children}
      </CardContent>
    </Card>
  );
}

function ReviewButtons({ busy, onApprove, onReject }: { busy: boolean; onApprove: () => void; onReject: () => void }) {
  return (
    <div className="flex flex-wrap gap-2">
      <Button disabled={busy} onClick={onApprove}>
        {busy ? <LoaderCircle className="mr-2 h-4 w-4 animate-spin" /> : <CheckCircle2 className="mr-2 h-4 w-4" />}
        Approve
      </Button>
      <Button variant="destructive" disabled={busy} onClick={onReject}>
        <XCircle className="mr-2 h-4 w-4" />
        Reject
      </Button>
    </div>
  );
}
