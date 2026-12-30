import { useCallback, useEffect, useState } from 'react';
import { Activity, RefreshCw, Server } from 'lucide-react';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';
import { apiFetch, apiUrl } from '@/lib/api';

interface SubsystemStatus {
  serviceName: string;
  status: string;
  latencyMs: number;
  details: string;
}

interface InfrastructureHealth {
  overallStatus: string;
  timestamp: string;
  version: string;
  environment: string;
  subsystems: SubsystemStatus[];
}

async function getHealth(): Promise<InfrastructureHealth> {
  const response = await apiFetch(apiUrl('/api/v1/admin/health'));
  if (!response.ok) {
    throw new Error(`Infrastructure health request failed with HTTP ${response.status}.`);
  }

  return response.json() as Promise<InfrastructureHealth>;
}

export default function InfrastructureOverview() {
  const [health, setHealth] = useState<InfrastructureHealth | null>(null);
  const [loading, setLoading] = useState(false);
  const [loadError, setLoadError] = useState<string | null>(null);

  const refresh = useCallback(async () => {
    setLoading(true);
    setLoadError(null);
    try {
      setHealth(await getHealth());
    } catch (error) {
      setHealth(null);
      setLoadError(error instanceof Error ? error.message : 'Infrastructure health is unavailable.');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    void refresh();
  }, [refresh]);

  return (
    <div className="space-y-6">
      <div className="flex flex-wrap items-start justify-between gap-4">
        <div>
          <h2 className="text-2xl font-bold tracking-tight text-[#11152B]">Infrastructure &amp; Dependency Health</h2>
          <p className="text-sm text-slate-500">
            Backend-reported environment and dependency checks. Cloud CPU, memory, and capacity telemetry is not exposed by this API.
          </p>
        </div>
        <Button variant="outline" onClick={() => void refresh()} disabled={loading}>
          <RefreshCw className={`mr-2 h-4 w-4 ${loading ? 'animate-spin' : ''}`} />
          Refresh
        </Button>
      </div>

      {loadError && (
        <div role="alert" className="rounded-lg border border-amber-300 bg-amber-50 p-4 text-sm text-amber-900">
          Infrastructure health could not be loaded: {loadError}
        </div>
      )}

      <div className="grid gap-4 sm:grid-cols-3">
        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="flex items-center gap-2 text-sm font-medium text-slate-500">
              <Activity className="h-4 w-4" /> Overall status
            </CardTitle>
          </CardHeader>
          <CardContent>
            <Badge variant={health?.overallStatus === 'HEALTHY' ? 'default' : 'outline'}>
              {health?.overallStatus ?? 'UNAVAILABLE'}
            </Badge>
          </CardContent>
        </Card>
        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="flex items-center gap-2 text-sm font-medium text-slate-500">
              <Server className="h-4 w-4" /> Environment
            </CardTitle>
          </CardHeader>
          <CardContent className="text-xl font-semibold">{health?.environment ?? '—'}</CardContent>
        </Card>
        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium text-slate-500">Backend version</CardTitle>
          </CardHeader>
          <CardContent className="text-xl font-semibold">{health?.version ?? '—'}</CardContent>
        </Card>
      </div>

      <Card>
        <CardHeader>
          <CardTitle>Dependency checks</CardTitle>
          <CardDescription>
            Status, latency, and details returned by the backend preflight endpoint as of{' '}
            {health ? new Date(health.timestamp).toLocaleString() : '—'}.
          </CardDescription>
        </CardHeader>
        <CardContent>
          {loading && !health ? (
            <p role="status" className="text-sm text-slate-500">Loading dependency health…</p>
          ) : health?.subsystems.length ? (
            <div className="space-y-3">
              {health.subsystems.map((subsystem) => (
                <div
                  key={subsystem.serviceName}
                  className="flex flex-col justify-between gap-2 rounded-lg border p-4 sm:flex-row sm:items-center"
                >
                  <div>
                    <h3 className="font-medium text-[#11152B]">{subsystem.serviceName}</h3>
                    <p className="mt-1 text-sm text-slate-600">{subsystem.details}</p>
                  </div>
                  <div className="flex shrink-0 items-center gap-2">
                    <Badge variant="outline">{subsystem.status}</Badge>
                    <span className="text-sm text-slate-500">{subsystem.latencyMs} ms</span>
                  </div>
                </div>
              ))}
            </div>
          ) : (
            <p className="rounded-lg border border-dashed p-6 text-center text-sm text-slate-500">
              No dependency checks were returned.
            </p>
          )}
        </CardContent>
      </Card>
    </div>
  );
}
