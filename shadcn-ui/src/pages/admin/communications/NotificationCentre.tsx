import { useCallback, useEffect, useState } from 'react';
import { Activity, AlertTriangle, CheckCircle2, Clock3, Mail, RefreshCw, RotateCw } from 'lucide-react';
import { toast } from 'sonner';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';
import { apiFetch, apiUrl } from '@/lib/api';

interface EmailSummary {
  enabled: boolean;
  worker: {
    enabled: boolean;
    processing: boolean;
    lastPollAtUtc: string | null;
    lastSuccessfulDeliveryAtUtc: string | null;
  };
  smtpConnectivity: string;
  senders: Array<{ senderKey: string; configured: boolean; missingFields: string[] }>;
  statuses: Record<string, number>;
  oldestQueuedAgeSeconds: number | null;
  averageDeliveryLatencyMilliseconds: number | null;
}

interface EmailDelivery {
  emailId: string;
  senderKey: string;
  templateKey: string;
  templateVersion: number;
  category: string;
  status: string;
  attemptCount: number;
  createdAtUtc: string;
  lastAttemptAtUtc: string | null;
  sentAtUtc: string | null;
  lastErrorType: string | null;
}

interface EmailAttempt {
  attemptNumber: number;
  status: string;
  startedAtUtc: string;
  completedAtUtc: string | null;
  durationMilliseconds: number | null;
  errorType: string | null;
}

async function getJson<T>(path: string): Promise<T> {
  const response = await apiFetch(apiUrl(path));
  if (!response.ok) {
    throw new Error(`Email operations request failed with HTTP ${response.status}.`);
  }
  return response.json() as Promise<T>;
}

function formatTime(value: string | null): string {
  return value ? new Date(value).toLocaleString() : '—';
}

function formatAge(seconds: number | null): string {
  if (seconds === null) return 'None';
  if (seconds < 60) return `${Math.floor(seconds)}s`;
  if (seconds < 3600) return `${Math.floor(seconds / 60)}m`;
  return `${Math.floor(seconds / 3600)}h`;
}

function StatusBadge({ status }: { status: string }) {
  return <Badge variant="outline">{status.replace(/_/g, ' ')}</Badge>;
}

export default function NotificationCentre() {
  const [summary, setSummary] = useState<EmailSummary | null>(null);
  const [deliveries, setDeliveries] = useState<EmailDelivery[]>([]);
  const [attempts, setAttempts] = useState<Record<string, EmailAttempt[]>>({});
  const [expandedEmailId, setExpandedEmailId] = useState<string | null>(null);
  const [loadError, setLoadError] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);
  const [retryingEmailId, setRetryingEmailId] = useState<string | null>(null);
  const [searchText, setSearchText] = useState('');
  const [statusFilter, setStatusFilter] = useState('ALL');

  const refresh = useCallback(async () => {
    setLoading(true);
    setLoadError(null);
    try {
      const [nextSummary, nextDeliveries] = await Promise.all([
        getJson<EmailSummary>('/api/v1/admin/email/summary'),
        getJson<EmailDelivery[]>('/api/v1/admin/email/deliveries?limit=50')
      ]);
      setSummary(nextSummary);
      setDeliveries(nextDeliveries);
    } catch (error) {
      const message = error instanceof Error ? error.message : 'Email delivery data is unavailable.';
      setSummary(null);
      setDeliveries([]);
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

  const loadAttempts = async (emailId: string) => {
    if (expandedEmailId === emailId) {
      setExpandedEmailId(null);
      return;
    }

    setExpandedEmailId(emailId);
    if (attempts[emailId]) return;

    try {
      const history = await getJson<EmailAttempt[]>(
        `/api/v1/admin/email/${encodeURIComponent(emailId)}/attempts`
      );
      setAttempts((current) => ({ ...current, [emailId]: history }));
    } catch (error) {
      toast.error(error instanceof Error ? error.message : 'Could not load delivery history.');
    }
  };

  const retryEmail = async (emailId: string) => {
    setRetryingEmailId(emailId);
    try {
      const response = await apiFetch(apiUrl(`/api/v1/admin/email/${encodeURIComponent(emailId)}/retry`), {
        method: 'POST'
      });
      if (!response.ok) {
        throw new Error(`Retry request failed with HTTP ${response.status}.`);
      }

      toast.success('Email queued for retry.');
      await refresh();
    } catch (error) {
      toast.error(error instanceof Error ? error.message : 'Could not retry the email.');
    } finally {
      setRetryingEmailId(null);
    }
  };

  const statusCounts = summary?.statuses ?? {};
  const filteredDeliveries = deliveries.filter((email) => {
    const matchesStatus = statusFilter === 'ALL' || email.status === statusFilter;
    const search = searchText.trim().toLowerCase();
    const matchesSearch = search.length === 0 ||
      `${email.templateKey} ${email.senderKey} ${email.category} ${email.status}`.toLowerCase().includes(search);
    return matchesStatus && matchesSearch;
  });

  return (
    <div className="space-y-6">
      <div className="flex flex-col items-start justify-between gap-4 sm:flex-row sm:items-center">
        <div>
          <h2 className="text-2xl font-bold tracking-tight text-[#11152B]">Email Delivery Operations</h2>
          <p className="text-sm text-slate-500">Persisted SMTP outbox status, sender configuration, and retry history.</p>
        </div>
        <Button variant="outline" onClick={() => void refresh()} disabled={loading}>
          <RefreshCw className={`mr-2 h-4 w-4 ${loading ? 'animate-spin' : ''}`} />
          Refresh
        </Button>
      </div>

      {loadError && (
        <div role="alert" className="rounded-lg border border-amber-300 bg-amber-50 p-4 text-sm text-amber-900">
          Email operations data could not be loaded: {loadError}
        </div>
      )}

      <div className="grid grid-cols-1 gap-4 md:grid-cols-2 lg:grid-cols-4">
        <MetricCard title="Queued" value={statusCounts.QUEUED ?? 0} icon={<Mail className="h-4 w-4" />} />
        <MetricCard title="Processing" value={statusCounts.PROCESSING ?? 0} icon={<Activity className="h-4 w-4" />} />
        <MetricCard title="Sent" value={statusCounts.SENT ?? 0} icon={<CheckCircle2 className="h-4 w-4" />} />
        <MetricCard
          title="Failed / dead-letter"
          value={(statusCounts.FAILED ?? 0) + (statusCounts.DEAD_LETTER ?? 0)}
          icon={<AlertTriangle className="h-4 w-4" />}
        />
      </div>

      <Card>
        <CardHeader>
          <CardTitle>Delivery worker and sender accounts</CardTitle>
          <CardDescription>
            SMTP connectivity is not probed here; status reflects saved delivery records and configured-variable presence only.
          </CardDescription>
        </CardHeader>
        <CardContent className="space-y-4">
          <div className="flex flex-wrap gap-3 text-sm">
            <span>Email enabled: <strong>{summary?.enabled ? 'Yes' : 'No'}</strong></span>
            <span>Worker: <strong>{summary?.worker.enabled ? 'Ready' : 'Not ready'}</strong></span>
            <span>SMTP connectivity: <strong>{summary?.smtpConnectivity ?? 'Unavailable'}</strong></span>
            <span className="inline-flex items-center gap-1">
              <Clock3 className="h-4 w-4" />
              Oldest queued: <strong>{formatAge(summary?.oldestQueuedAgeSeconds ?? null)}</strong>
            </span>
            <span>Mean send time: <strong>{summary?.averageDeliveryLatencyMilliseconds == null
              ? '—'
              : `${Math.round(summary.averageDeliveryLatencyMilliseconds)} ms`}</strong></span>
          </div>
          <div className="grid gap-3 md:grid-cols-2">
            {(summary?.senders ?? []).map((sender) => (
              <div key={sender.senderKey} className="flex items-start justify-between gap-3 rounded-lg border p-3">
                <div>
                  <p className="font-medium">{sender.senderKey}</p>
                  {sender.missingFields.length > 0 && (
                    <p className="mt-1 text-xs text-slate-500">
                      Missing or invalid: {sender.missingFields.join(', ')}
                    </p>
                  )}
                </div>
                <StatusBadge status={sender.configured ? 'CONFIGURED' : 'INCOMPLETE'} />
              </div>
            ))}
          </div>
        </CardContent>
      </Card>

      <Card>
        <CardHeader>
          <CardTitle>Recent email deliveries</CardTitle>
          <CardDescription>Recipient addresses and message bodies are deliberately not exposed in this dashboard.</CardDescription>
        </CardHeader>
        <CardContent>
          <div className="mb-4 flex flex-col gap-3 sm:flex-row">
            <label className="flex-1 text-sm">
              <span className="sr-only">Search email deliveries</span>
              <input
                type="search"
                value={searchText}
                onChange={(event) => setSearchText(event.target.value)}
                placeholder="Search template, sender, category or status"
                className="h-10 w-full rounded-md border border-input bg-background px-3 py-2 text-sm"
              />
            </label>
            <label className="text-sm">
              <span className="sr-only">Filter by delivery status</span>
              <select
                value={statusFilter}
                onChange={(event) => setStatusFilter(event.target.value)}
                className="h-10 rounded-md border border-input bg-background px-3 py-2 text-sm"
              >
                <option value="ALL">All statuses</option>
                {Object.keys(statusCounts).sort().map((status) => (
                  <option key={status} value={status}>{status.replace(/_/g, ' ')}</option>
                ))}
              </select>
            </label>
          </div>
          {filteredDeliveries.length === 0 ? (
            <p className="text-sm text-slate-500">No persisted email deliveries are available.</p>
          ) : (
            <div className="space-y-3">
              {filteredDeliveries.map((email) => (
                <div key={email.emailId} className="rounded-lg border p-4">
                  <div className="flex flex-col justify-between gap-3 md:flex-row md:items-center">
                    <div className="min-w-0">
                      <div className="flex flex-wrap items-center gap-2">
                        <StatusBadge status={email.status} />
                        <Badge variant="secondary">{email.category}</Badge>
                        <span className="text-xs text-slate-500">{email.senderKey}</span>
                      </div>
                      <p className="mt-2 break-all text-sm font-medium">
                        {email.templateKey} · v{email.templateVersion}
                      </p>
                      <p className="mt-1 text-xs text-slate-500">
                        Created {formatTime(email.createdAtUtc)} · Attempts {email.attemptCount}
                        {email.sentAtUtc ? ` · Sent ${formatTime(email.sentAtUtc)}` : ''}
                        {email.lastErrorType ? ` · Last error: ${email.lastErrorType}` : ''}
                      </p>
                    </div>
                    <div className="flex shrink-0 gap-2">
                      <Button variant="outline" size="sm" onClick={() => void loadAttempts(email.emailId)}>
                        {expandedEmailId === email.emailId ? 'Hide history' : 'History'}
                      </Button>
                      {(email.status === 'FAILED' || email.status === 'DEAD_LETTER') && (
                        <Button
                          size="sm"
                          onClick={() => void retryEmail(email.emailId)}
                          disabled={retryingEmailId === email.emailId}
                        >
                          <RotateCw className="mr-2 h-4 w-4" />
                          Retry
                        </Button>
                      )}
                    </div>
                  </div>
                  {expandedEmailId === email.emailId && (
                    <div className="mt-4 border-t pt-3">
                      {(attempts[email.emailId] ?? []).length === 0 ? (
                        <p className="text-xs text-slate-500">No completed attempts recorded.</p>
                      ) : (
                        <ul className="space-y-2">
                          {attempts[email.emailId].map((attempt) => (
                            <li key={attempt.attemptNumber} className="flex flex-wrap items-center gap-2 text-xs">
                              <StatusBadge status={attempt.status} />
                              <span>Attempt {attempt.attemptNumber}</span>
                              <span>{formatTime(attempt.startedAtUtc)}</span>
                              {attempt.durationMilliseconds != null && <span>{attempt.durationMilliseconds} ms</span>}
                              {attempt.errorType && <span>Error type: {attempt.errorType}</span>}
                            </li>
                          ))}
                        </ul>
                      )}
                    </div>
                  )}
                </div>
              ))}
            </div>
          )}
        </CardContent>
      </Card>
    </div>
  );
}

function MetricCard({ title, value, icon }: { title: string; value: number; icon: React.ReactNode }) {
  return (
    <Card>
      <CardHeader className="pb-2">
        <CardTitle className="flex items-center gap-2 text-sm text-slate-500">{icon}{title}</CardTitle>
      </CardHeader>
      <CardContent className="text-3xl font-bold text-[#11152B]">{value}</CardContent>
    </Card>
  );
}
