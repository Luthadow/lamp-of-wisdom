import { useEffect, useState } from 'react';
import { AlertTriangle, RefreshCw } from 'lucide-react';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';
import { apiFetch, apiUrl } from '@/lib/api';

interface FinancialIntelligenceState {
  loading: boolean;
  message: string | null;
}

export default function FinancialOverview() {
  const [state, setState] = useState<FinancialIntelligenceState>({
    loading: true,
    message: null
  });
  const [reloadKey, setReloadKey] = useState(0);

  useEffect(() => {
    let cancelled = false;
    const load = async () => {
      setState({ loading: true, message: null });
      try {
        const response = await apiFetch(apiUrl('/api/v1/academic/owner/financial-intelligence'));
        if (!response.ok) {
          const body = await response.json() as { message?: string };
          throw new Error(body.message ?? `Financial intelligence request failed with HTTP ${response.status}.`);
        }
        if (!cancelled) {
          setState({
            loading: false,
            message: 'The financial intelligence endpoint returned no supported metric contract.'
          });
        }
      } catch (error) {
        if (!cancelled) {
          setState({
            loading: false,
            message: error instanceof Error ? error.message : 'Financial intelligence is unavailable.'
          });
        }
      }
    };

    void load();
    return () => {
      cancelled = true;
    };
  }, [reloadKey]);

  return (
    <div className="space-y-6">
      <div className="flex flex-wrap items-start justify-between gap-4">
        <div>
          <h2 className="text-2xl font-bold tracking-tight text-[#11152B]">Financial Overview</h2>
          <p className="text-sm text-slate-500">Financial reporting requires verified, durable transaction records.</p>
        </div>
        <Button variant="outline" onClick={() => setReloadKey((key) => key + 1)} disabled={state.loading}>
          <RefreshCw className={`mr-2 h-4 w-4 ${state.loading ? 'animate-spin' : ''}`} />
          Refresh
        </Button>
      </div>

      <Card>
        <CardHeader>
          <CardTitle className="flex items-center gap-2">
            <AlertTriangle className="h-5 w-5 text-amber-600" />
            Verified financial metrics unavailable
          </CardTitle>
          <CardDescription>
            Revenue, recurring charges, refunds, and settlements are not estimated or populated with sample values.
          </CardDescription>
        </CardHeader>
        <CardContent>
          <div role={state.loading ? 'status' : 'alert'} className="rounded-lg border border-amber-300 bg-amber-50 p-4 text-sm text-amber-900">
            {state.loading ? 'Checking the financial intelligence service…' : state.message}
          </div>
          <p className="mt-3 text-xs text-slate-500">
            Reporting remains blocked until a verified transaction ledger and reconciliation process are available. Payment activation remains disabled.
          </p>
        </CardContent>
      </Card>
    </div>
  );
}
