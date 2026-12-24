import { useCallback, useEffect, useState } from 'react';
import { Activity, AlertTriangle, Database, RefreshCw, Server } from 'lucide-react';
import { toast } from 'sonner';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';
import { apiFetch, apiUrl } from '@/lib/api';

interface ReadinessResponse {
  status: string;
  database: string;
  pendingMigrationCount?: number;
}

interface EventQueueSummary {
  statuses: Record<string, number>;
  oldestUnprocessedEventAgeSeconds: number | null;
  retryAttemptsForRetryingOrDeadLettered: number;
}

interface DeadLetteredEvent {
  eventId: string;
  eventType: string;
  schemaVersion: number;
  correlationId: string;
  retryCount: number;
  createdAtUtc: string;
  lastError: string | null;
}

async function getJson<T>(path: string): Promise<T> {
  const response = await apiFetch(apiUrl(path));
  if (!response.ok) {
    throw new Error(`Monitoring request failed with HTTP ${response.status}.`);
  }

  return response.json() as Promise<T>;
}

function formatAge(seconds: number | null): string {
  if (seconds === null) return 'None';
  if (seconds < 60) return `${Math.floor(seconds)}s`;
  if (seconds < 3600) return `${Math.floor(seconds / 60)}m`;
  return `${Math.floor(seconds / 3600)}h`;
}

export default function SystemHealth() {
  const [readiness, setReadiness] = useState<ReadinessResponse | null>(null);
  const [queue, setQueue] = useState<EventQueueSummary | null>(null);
  const [deadLetters, setDeadLetters] = useState<DeadLetteredEvent[]>([]);
  const [loadError, setLoadError] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);
  const [retryingEventId, setRetryingEventId] = useState<string | null>(null);

  const refresh = useCallback(async () => {
    setLoading(true);
    setLoadError(null);
    try {
      const [nextReadiness, nextQueue, nextDeadLetters] = await Promise.all([
        getJson<ReadinessResponse>('/health/ready'),
        getJson<EventQueueSummary>('/api/v1/admin/platform-events/summary'),
        getJson<DeadLetteredEvent[]>('/api/v1/admin/platform-events/dead-lettered?limit=50')
      ]);
      setReadiness(nextReadiness);
      setQueue(nextQueue);
      setDeadLetters(nextDeadLetters);
    } catch (error) {
      const message = error instanceof Error ? error.message : 'Monitoring data is unavailable.';
      setReadiness(null);
      setQueue(null);
      setDeadLetters([]);
      setLoadError(message);
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    void refresh();
    const timer = window.setInterval(() => void refresh(), 30_000);
    return () => window.clearInterval(timer);
  }, [refresh]);

  const retryEvent = async (eventId: string) => {
    setRetryingEventId(eventId);
    try {
      const response = await apiFetch(apiUrl(`/api/v1/admin/platform-events/${encodeURIComponent(eventId)}/retry`), {
        method: 'POST'
      });
      if (!response.ok) {
        throw new Error(`Retry request failed with HTTP ${response.status}.`);
      }

      toast.success('Event queued for retry.');
      await refresh();
    } catch (error) {
      toast.error(error instanceof Error ? error.message : 'Could not retry the event.');
    } finally {
      setRetryingEventId(null);
    }
  };

  const statusCounts = queue?.statuses ?? {};

  return (
    <div className="space-y-6">
      <div className="flex flex-wrap items-start justify-between gap-4">
        <div>
          <h2 className="text-2xl font-bold tracking-tight text-[#11152B]">System Health &amp; Operations</h2>
          <p className="text-sm text-slate-500">Verified API/database readiness and durable event-queue status.</p>
        </div>
        <Button variant="outline" onClick={() => void refresh()} disabled={loading}>
          <RefreshCw className={`mr-2 h-4 w-4 ${loading ? 'animate-spin' : ''}`} />
          Refresh
        </Button>
      </div>

      {loadError && (
        <div role="alert" className="rounded-lg border border-amber-300 bg-amber-50 p-4 text-sm text-amber-900">
          Monitoring data could not be fully loaded: {loadError}
        </div>
      )}

      <div className="grid grid-cols-1 gap-4 md:grid-cols-2 lg:grid-cols-4">
        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="flex items-center gap-2 text-sm"><Server className="h-4 w-4" /> API readiness</CardTitle>
          </CardHeader>
          <CardContent>
            <Badge variant="outline">{readiness?.status ?? 'UNAVAILABLE'}</Badge>
            <p className="mt-2 text-xs text-slate-500">This endpoint reports backend readiness, not end-to-end learner journeys.</p>
          </CardContent>
        </Card>
        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="flex items-center gap-2 text-sm"><Database className="h-4 w-4" /> Database</CardTitle>
          </CardHeader>
          <CardContent>
            <Badge variant="outline">{readiness?.database ?? 'UNAVAILABLE'}</Badge>
            {readiness?.pendingMigrationCount !== undefined && (
              <p className="mt-2 text-xs text-slate-500">{readiness.pendingMigrationCount} pending migrations</p>
            )}
          </CardContent>
        </Card>
        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="flex items-center gap-2 text-sm"><Activity className="h-4 w-4" /> Oldest unprocessed event</CardTitle>
          </CardHeader>
          <CardContent className="text-2xl font-semibold">{formatAge(queue?.oldestUnprocessedEventAgeSeconds ?? null)}</CardContent>
        </Card>
        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="flex items-center gap-2 text-sm"><AlertTriangle className="h-4 w-4" /> Dead-lettered</CardTitle>
          </CardHeader>
          <CardContent className="text-2xl font-semibold">{statusCounts.DEAD_LETTERED ?? '—'}</CardContent>
        </Card>
      </div>

      <Card>
        <CardHeader>
          <CardTitle>Platform event queue</CardTitle>
          <CardDescription>Events remain pending until a registered consumer completes and acknowledges them.</CardDescription>
        </CardHeader>
        <CardContent className="grid grid-cols-2 gap-3 text-sm sm:grid-cols-5">
          {['PENDING', 'PROCESSING', 'RETRYING', 'PROCESSED', 'DEAD_LETTERED'].map((status) => (
            <div key={status} className="rounded-md border p-3">
              <div className="text-xs text-slate-500">{status.replace('_', ' ')}</div>
              <div className="mt-1 text-xl font-semibold">{statusCounts[status] ?? '—'}</div>
            </div>
          ))}
        </CardContent>
      </Card>

      <Card>
        <CardHeader>
          <CardTitle>Dead-lettered events</CardTitle>
          <CardDescription>Payloads are intentionally hidden. Retry is audited and reuses the existing event ID.</CardDescription>
        </CardHeader>
        <CardContent>
          {deadLetters.length === 0 ? (
            <p className="text-sm text-slate-500">No dead-lettered events were returned.</p>
          ) : (
            <div className="space-y-3">
              {deadLetters.map((event) => (
                <div key={event.eventId} className="flex flex-wrap items-center justify-between gap-3 rounded-md border p-3">
                  <div className="min-w-0">
                    <div className="font-medium">{event.eventType} <span className="text-xs text-slate-500">v{event.schemaVersion}</span></div>
                    <div className="break-all text-xs text-slate-500">
                      ID {event.eventId} | {event.retryCount} attempts | {new Date(event.createdAtUtc).toLocaleString()}
                    </div>
                    {event.lastError && <div className="mt-1 text-xs text-amber-700">Failure: {event.lastError}</div>}
                  </div>
                  <Button
                    variant="outline"
                    size="sm"
                    onClick={() => void retryEvent(event.eventId)}
                    disabled={retryingEventId !== null}
                  >
                    {retryingEventId === event.eventId ? 'Queueing...' : 'Retry'}
                  </Button>
                </div>
              ))}
            </div>
          )}
        </CardContent>
      </Card>

      <p className="text-xs text-slate-500">
        AI, LiveKit, frontend/Android journeys, and worker-provider health are not yet connected to this telemetry view; they are not represented as healthy.
      </p>
    </div>
  );
}
