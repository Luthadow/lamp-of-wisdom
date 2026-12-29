import { useCallback, useEffect, useState } from 'react';
import { AlertTriangle, RefreshCw, ShieldCheck } from 'lucide-react';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';
import { apiFetch, apiUrl } from '@/lib/api';

interface AuditEvent {
  auditId: string;
  actorId: string;
  action: string;
  result: string;
  module: string;
  details: string;
  timestamp: string;
}

function formatTimestamp(timestamp: string): string {
  const date = new Date(timestamp);
  return Number.isNaN(date.getTime()) ? timestamp : date.toLocaleString('en-ZA');
}

export default function SecurityOverview() {
  const [events, setEvents] = useState<AuditEvent[]>([]);
  const [loading, setLoading] = useState(true);
  const [loadError, setLoadError] = useState<string | null>(null);

  const refresh = useCallback(async () => {
    setLoading(true);
    setLoadError(null);
    try {
      const response = await apiFetch(apiUrl('/api/v1/admin/audit-logs?limit=25'));
      if (!response.ok) {
        throw new Error(`Security event request failed with HTTP ${response.status}.`);
      }
      setEvents(await response.json() as AuditEvent[]);
    } catch (error) {
      setEvents([]);
      setLoadError(error instanceof Error ? error.message : 'Security events are unavailable.');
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
          <h2 className="text-2xl font-bold tracking-tight text-[#11152B]">Security &amp; Threat Overview</h2>
          <p className="text-sm text-slate-500">Recent server-recorded governance events; not a complete security assessment.</p>
        </div>
        <Button variant="outline" onClick={() => void refresh()} disabled={loading}>
          <RefreshCw className={`mr-2 h-4 w-4 ${loading ? 'animate-spin' : ''}`} />
          Refresh
        </Button>
      </div>

      <div role="note" className="rounded-lg border border-amber-300 bg-amber-50 p-4 text-sm text-amber-900">
        Session totals, failed-login analytics, geographic anomaly detection, and privacy-retention evidence are not backed by verified telemetry. This screen makes no security-posture or compliance certification claim.
      </div>

      {loadError && (
        <div role="alert" className="rounded-lg border border-red-300 bg-red-50 p-4 text-sm text-red-800">
          Security events could not be loaded: {loadError}
        </div>
      )}

      <Card>
        <CardHeader>
          <CardTitle className="flex items-center gap-2">
            <ShieldCheck className="h-5 w-5 text-[#44208C]" />
            Recent server-recorded events
          </CardTitle>
          <CardDescription>Latest 25 durable audit events returned by the owner-authorized API.</CardDescription>
        </CardHeader>
        <CardContent>
          <div className="space-y-3">
            {loading && <p role="status" className="py-6 text-center text-sm text-slate-500">Loading security events…</p>}
            {!loading && events.length === 0 && (
              <div className="flex flex-col items-center justify-center rounded-xl border border-dashed border-slate-200 bg-slate-50 p-8 text-center">
                <AlertTriangle className="mb-2 h-8 w-8 text-amber-500" />
                <p className="text-sm font-medium text-slate-700">
                  {loadError ? 'Security events are unavailable.' : 'No audit events are currently recorded.'}
                </p>
              </div>
            )}
            {!loading && events.map((event) => (
              <div key={event.auditId} className="flex flex-col justify-between gap-3 rounded-lg border p-4 sm:flex-row">
                <div className="min-w-0">
                  <div className="flex flex-wrap items-center gap-2">
                    <span className="font-semibold text-slate-800">{event.action}</span>
                    <Badge variant="outline">{event.result}</Badge>
                    {event.module && <Badge variant="secondary">{event.module}</Badge>}
                  </div>
                  <p className="mt-1 break-words text-sm text-slate-600">{event.details || 'No details recorded.'}</p>
                  <p className="mt-2 text-xs text-slate-500">Actor: {event.actorId || 'Not recorded'}</p>
                </div>
                <time className="shrink-0 text-xs text-slate-500" dateTime={event.timestamp}>
                  {formatTimestamp(event.timestamp)}
                </time>
              </div>
            ))}
          </div>
        </CardContent>
      </Card>
    </div>
  );
}
