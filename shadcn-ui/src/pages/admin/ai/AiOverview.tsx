import { useCallback, useEffect, useState } from 'react';
import { Activity, Cpu, DollarSign, RefreshCw, XCircle, Zap } from 'lucide-react';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';
import { apiFetch, apiUrl } from '@/lib/api';

interface AiOverviewData {
  asOfUtc: string;
  aiRequestsLast30Days: number;
  failedAiRequestsLast30Days: number;
  aiSpendZarLast30Days: number;
}

interface AiConfiguration {
  defaultModel: string;
  requestsPerMinute: number;
  maxConcurrentRequests: number;
  isConfigured: boolean;
}

async function getJson<T>(path: string): Promise<T> {
  const response = await apiFetch(apiUrl(path));
  if (!response.ok) {
    throw new Error(`AI monitoring request failed with HTTP ${response.status}.`);
  }

  return response.json() as Promise<T>;
}

export default function AiOverview() {
  const [overview, setOverview] = useState<AiOverviewData | null>(null);
  const [configuration, setConfiguration] = useState<AiConfiguration | null>(null);
  const [loading, setLoading] = useState(false);
  const [loadError, setLoadError] = useState<string | null>(null);

  const refresh = useCallback(async () => {
    setLoading(true);
    setLoadError(null);
    try {
      const [nextOverview, nextConfiguration] = await Promise.all([
        getJson<AiOverviewData>('/api/v1/admin/overview'),
        getJson<AiConfiguration>('/api/v1/ai/config')
      ]);
      setOverview(nextOverview);
      setConfiguration(nextConfiguration);
    } catch (error) {
      setOverview(null);
      setConfiguration(null);
      setLoadError(error instanceof Error ? error.message : 'AI monitoring data is unavailable.');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    void refresh();
  }, [refresh]);

  const formatZar = (amount: number) =>
    new Intl.NumberFormat('en-ZA', { style: 'currency', currency: 'ZAR' }).format(amount);

  return (
    <div className="space-y-6">
      <div className="flex flex-wrap items-start justify-between gap-4">
        <div>
          <h2 className="text-2xl font-bold tracking-tight text-[#11152B]">AI &amp; API Control Centre</h2>
          <p className="text-sm text-slate-500">Backend-reported AI usage and redacted runtime configuration.</p>
        </div>
        <Button variant="outline" onClick={() => void refresh()} disabled={loading}>
          <RefreshCw className={`mr-2 h-4 w-4 ${loading ? 'animate-spin' : ''}`} />
          Refresh
        </Button>
      </div>

      {loadError && (
        <div role="alert" className="rounded-lg border border-amber-300 bg-amber-50 p-4 text-sm text-amber-900">
          AI monitoring data could not be loaded: {loadError}
        </div>
      )}

      <div className="grid grid-cols-1 gap-6 md:grid-cols-2 xl:grid-cols-4">
        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="flex items-center gap-2 text-sm font-medium text-slate-500">
              <Cpu className="h-4 w-4" /> Requests (30 days)
            </CardTitle>
          </CardHeader>
          <CardContent className="text-3xl font-bold text-[#11152B]">{overview?.aiRequestsLast30Days ?? '—'}</CardContent>
        </Card>
        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="flex items-center gap-2 text-sm font-medium text-slate-500">
              <XCircle className="h-4 w-4" /> Failed Requests (30 days)
            </CardTitle>
          </CardHeader>
          <CardContent className="text-3xl font-bold text-[#11152B]">{overview?.failedAiRequestsLast30Days ?? '—'}</CardContent>
        </Card>
        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="flex items-center gap-2 text-sm font-medium text-slate-500">
              <DollarSign className="h-4 w-4" /> Recorded Spend (30 days)
            </CardTitle>
          </CardHeader>
          <CardContent className="text-3xl font-bold text-[#11152B]">
            {overview ? formatZar(overview.aiSpendZarLast30Days) : '—'}
          </CardContent>
        </Card>
        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="flex items-center gap-2 text-sm font-medium text-slate-500">
              <Activity className="h-4 w-4" /> Current Default Model
            </CardTitle>
          </CardHeader>
          <CardContent className="flex flex-wrap items-center gap-2 text-xl font-bold text-[#11152B]">
            {configuration?.defaultModel ?? '—'}
            {configuration && (
              <Badge variant={configuration.isConfigured ? 'default' : 'destructive'}>
                {configuration.isConfigured ? 'Configured' : 'Not configured'}
              </Badge>
            )}
          </CardContent>
        </Card>
      </div>

      <Card>
        <CardHeader>
          <CardTitle>Runtime configuration</CardTitle>
          <CardDescription>
            Read-only values reported by the backend. Provider credentials and task-specific routing are not exposed here.
          </CardDescription>
        </CardHeader>
        <CardContent className="grid gap-4 sm:grid-cols-3">
          <div className="rounded-lg border p-4">
            <div className="flex items-center gap-2 text-sm font-medium text-slate-600">
              <Zap className="h-4 w-4" /> Request limit
            </div>
            <p className="mt-2 text-xl font-semibold">{configuration?.requestsPerMinute ?? '—'} / minute</p>
          </div>
          <div className="rounded-lg border p-4">
            <div className="text-sm font-medium text-slate-600">Maximum concurrent requests</div>
            <p className="mt-2 text-xl font-semibold">{configuration?.maxConcurrentRequests ?? '—'}</p>
          </div>
          <div className="rounded-lg border p-4">
            <div className="text-sm font-medium text-slate-600">Metrics timestamp</div>
            <p className="mt-2 text-sm font-semibold">
              {overview ? new Date(overview.asOfUtc).toLocaleString() : '—'}
            </p>
          </div>
        </CardContent>
      </Card>
    </div>
  );
}
