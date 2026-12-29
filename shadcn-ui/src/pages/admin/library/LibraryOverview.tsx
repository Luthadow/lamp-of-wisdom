import { useCallback, useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { Activity, AlertTriangle, BookOpen, CheckCircle2, Clock3, RefreshCw, ShoppingCart, Users } from 'lucide-react';
import { toast } from 'sonner';
import { apiFetch, apiUrl } from '@/lib/api';
import { Button } from '@/components/ui/button';
import { Badge } from '@/components/ui/badge';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';

interface LibraryOverviewData {
  asOfUtc: string;
  totalEditions: number;
  approvedEditions: number;
  pendingBookReviews: number;
  rejectedEditions: number;
  expiredPublisherLicences: number;
  pendingPriceReviews: number;
  currentApprovedPrices: number;
  pendingPremiumReviews: number;
  activeRentalEntitlements: number;
  expiredRentalEntitlements: number;
  unactivatedOrders: number;
  paymentExecutionEnabled: boolean;
  protectedReaderStatus: string;
  publisherOnboardingStatus: string;
  publisherSettlementsStatus: string;
  commercialSwitches: Record<string, boolean>;
}

const number = (value: number) => new Intl.NumberFormat('en-ZA').format(value);

export default function LibraryOverview() {
  const [overview, setOverview] = useState<LibraryOverviewData | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const load = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const response = await apiFetch(apiUrl('/api/v1/admin/library/overview'));
      if (!response.ok) {
        throw new Error(`Library overview request failed (${response.status}).`);
      }
      setOverview(await response.json() as LibraryOverviewData);
    } catch (loadError) {
      const message = loadError instanceof Error ? loadError.message : 'Library overview is unavailable.';
      setOverview(null);
      setError(message);
      toast.error(message);
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    void load();
  }, [load]);

  const metrics = overview ? [
    { label: 'Catalogue editions', value: number(overview.totalEditions), detail: 'Persisted edition records', icon: BookOpen },
    { label: 'Approval status: approved', value: number(overview.approvedEditions), detail: 'Counts approval state; licence validity is reported separately', icon: CheckCircle2 },
    { label: 'Reviews awaiting action', value: number(overview.pendingBookReviews + overview.pendingPriceReviews + overview.pendingPremiumReviews), detail: `${number(overview.pendingBookReviews)} books · ${number(overview.pendingPriceReviews)} prices · ${number(overview.pendingPremiumReviews)} offers`, icon: Clock3 },
    { label: 'Active rental entitlements', value: number(overview.activeRentalEntitlements), detail: 'Unexpired records and licences', icon: Users },
    { label: 'Expired publisher licences', value: number(overview.expiredPublisherLicences), detail: 'Approved editions past licence expiry', icon: AlertTriangle },
    { label: 'Unactivated checkout orders', value: number(overview.unactivatedOrders), detail: 'Payment remains disabled', icon: ShoppingCart },
  ] : [];

  return (
    <div className="space-y-6">
      <div className="flex flex-wrap items-start justify-between gap-4">
        <div>
          <h2 className="text-2xl font-bold tracking-tight text-[#11152B]">Library Governance</h2>
          <p className="mt-1 text-sm text-slate-500">
            Live counts from catalogue, pricing, order, and entitlement records. Unsupported feeds are identified below.
          </p>
          {overview && (
            <p className="mt-1 text-xs text-slate-500">
              Updated {new Date(overview.asOfUtc).toLocaleString()}
            </p>
          )}
        </div>
        <div className="flex gap-2">
          <Button asChild variant="outline">
            <Link to="/admin/library/catalogue">Review catalogue</Link>
          </Button>
          <Button variant="outline" onClick={() => void load()} disabled={loading}>
            <RefreshCw className={`mr-2 h-4 w-4 ${loading ? 'animate-spin' : ''}`} />
            Refresh
          </Button>
        </div>
      </div>

      {error && (
        <div role="alert" className="rounded-lg border border-red-200 bg-red-50 p-4 text-sm text-red-800">
          Live library data could not be loaded: {error}
        </div>
      )}

      <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 xl:grid-cols-3">
        {metrics.map(({ label, value, detail, icon: Icon }) => (
          <Card key={label}>
            <CardHeader className="pb-2">
              <CardDescription className="flex items-center justify-between">
                {label}
                <Icon className="h-4 w-4 text-[#44208C]" />
              </CardDescription>
              <CardTitle className="text-3xl">{value}</CardTitle>
            </CardHeader>
            <CardContent className="text-xs text-slate-500">{detail}</CardContent>
          </Card>
        ))}
      </div>

      {!overview && !loading && !error && (
        <div className="rounded-lg border p-6 text-sm text-slate-500">No library telemetry was returned.</div>
      )}

      {overview && (
        <>
          <div className="grid gap-6 lg:grid-cols-2">
            <Card>
              <CardHeader>
                <CardTitle className="flex items-center gap-2">
                  <Activity className="h-5 w-5 text-[#44208C]" />
                  Platform capability status
                </CardTitle>
                <CardDescription>Actual implementation state; unavailable services are not represented as healthy.</CardDescription>
              </CardHeader>
              <CardContent className="space-y-3">
                <Capability label="Protected reader" status={overview.protectedReaderStatus} detail="Protected-content delivery currently returns unavailable; no book URLs are exposed." />
                <Capability label="Publisher onboarding" status={overview.publisherOnboardingStatus} detail="Publisher organisation and scoped staff models are not implemented." />
                <Capability label="Publisher settlements" status={overview.publisherSettlementsStatus} detail="No publisher ledger, statements, or settlement records exist." />
                <Capability label="Payment execution" status={overview.paymentExecutionEnabled ? 'ENABLED' : 'BLOCKED'} detail="Checkout records do not prove payment and do not activate access." />
              </CardContent>
            </Card>

            <Card>
              <CardHeader>
                <CardTitle>Commercial safety switches</CardTitle>
                <CardDescription>Configuration read from the backend. A disabled switch does not constitute payment verification.</CardDescription>
              </CardHeader>
              <CardContent className="space-y-2">
                {Object.entries(overview.commercialSwitches).map(([name, enabled]) => (
                  <div key={name} className="flex items-center justify-between gap-3 rounded-md border px-3 py-2 text-sm">
                    <span className="break-all">{name}</span>
                    <Badge variant="outline" className={enabled ? 'border-red-300 text-red-700' : 'border-emerald-300 text-emerald-700'}>
                      {enabled ? 'ON' : 'OFF'}
                    </Badge>
                  </div>
                ))}
                <p className="pt-2 text-xs text-slate-500">
                  {number(overview.currentApprovedPrices)} currently effective approved prices · {number(overview.expiredRentalEntitlements)} expired rental records · {number(overview.rejectedEditions)} rejected editions
                </p>
              </CardContent>
            </Card>
          </div>
          <div className="rounded-lg border border-amber-200 bg-amber-50 p-4 text-sm text-amber-950">
            <strong>Not activated:</strong> publisher file ingestion, malware scanning, protected reader delivery, payment confirmation, publisher royalties, and settlements require their missing provider, legal, and ledger foundations. This console does not simulate those operations.
          </div>
        </>
      )}
    </div>
  );
}

function Capability({ label, status, detail }: { label: string; status: string; detail: string }) {
  const available = status === 'AVAILABLE' || status === 'ENABLED';
  return (
    <div className="flex items-start justify-between gap-4 rounded-md border p-3">
      <div>
        <div className="font-medium text-slate-900">{label}</div>
        <div className="mt-1 text-xs text-slate-500">{detail}</div>
      </div>
      <Badge variant="outline" className={available ? 'border-emerald-300 text-emerald-700' : 'border-amber-300 text-amber-800'}>
        {status}
      </Badge>
    </div>
  );
}
