import { useCallback, useEffect, useMemo, useState } from 'react';
import { FileText, RefreshCw, Search } from 'lucide-react';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';
import { Input } from '@/components/ui/input';
import { ScrollArea } from '@/components/ui/scroll-area';
import { apiFetch, apiUrl } from '@/lib/api';

interface AuditLogEntry {
  auditId: string;
  actorId: string;
  targetUserId: string | null;
  action: string;
  result: string;
  module: string;
  details: string;
  resourceType: string | null;
  resourceId: string | null;
  correlationId: string;
  timestamp: string;
}

function escapeCsv(value: string | null | undefined): string {
  const text = value ?? '';
  const safeText = /^[=+\-@\t\r]/.test(text) ? `'${text}` : text;
  return `"${safeText.replaceAll('"', '""')}"`;
}

function formatTimestamp(timestamp: string): string {
  const date = new Date(timestamp);
  return Number.isNaN(date.getTime()) ? timestamp : date.toLocaleString('en-ZA');
}

export default function AuditRecords() {
  const [search, setSearch] = useState('');
  const [logs, setLogs] = useState<AuditLogEntry[]>([]);
  const [loading, setLoading] = useState(true);
  const [loadError, setLoadError] = useState<string | null>(null);

  const refresh = useCallback(async () => {
    setLoading(true);
    setLoadError(null);
    try {
      const response = await apiFetch(apiUrl('/api/v1/admin/audit-logs?limit=100'));
      if (!response.ok) {
        throw new Error(`Audit-log request failed with HTTP ${response.status}.`);
      }
      setLogs(await response.json() as AuditLogEntry[]);
    } catch (error) {
      setLogs([]);
      setLoadError(error instanceof Error ? error.message : 'Audit records are unavailable.');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    void refresh();
  }, [refresh]);

  const filteredLogs = useMemo(() => {
    const term = search.trim().toLocaleLowerCase();
    if (!term) return logs;
    return logs.filter((log) =>
      [
        log.auditId,
        log.action,
        log.result,
        log.module,
        log.details,
        log.actorId,
        log.targetUserId,
        log.resourceType,
        log.resourceId,
        log.correlationId
      ].some((value) => value?.toLocaleLowerCase().includes(term))
    );
  }, [logs, search]);

  const exportCsv = () => {
    const headers = [
      'Audit ID',
      'Action',
      'Result',
      'Module',
      'Details',
      'Actor ID',
      'Target User ID',
      'Resource Type',
      'Resource ID',
      'Correlation ID',
      'Timestamp'
    ];
    const rows = filteredLogs.map((log) => [
      log.auditId,
      log.action,
      log.result,
      log.module,
      log.details,
      log.actorId,
      log.targetUserId,
      log.resourceType,
      log.resourceId,
      log.correlationId,
      log.timestamp
    ]);
    const content = [headers, ...rows].map((row) => row.map(escapeCsv).join(',')).join('\r\n');
    const url = URL.createObjectURL(new Blob([content], { type: 'text/csv;charset=utf-8' }));
    const link = document.createElement('a');
    link.href = url;
    link.download = `lamp-audit-records-${new Date().toISOString().slice(0, 10)}.csv`;
    link.click();
    window.setTimeout(() => URL.revokeObjectURL(url), 0);
  };

  return (
    <div className="space-y-6">
      <div className="flex flex-col items-start justify-between gap-4 sm:flex-row sm:items-center">
        <div>
          <h2 className="text-2xl font-bold tracking-tight text-[#11152B]">Server-Authoritative Audit Trail</h2>
          <p className="text-sm text-slate-500">Recent durable audit events returned by the owner-authorized API.</p>
        </div>
        <div className="flex gap-2">
          <Button variant="outline" onClick={() => void refresh()} disabled={loading}>
            <RefreshCw className={`mr-2 h-4 w-4 ${loading ? 'animate-spin' : ''}`} />
            Refresh
          </Button>
          <Button variant="outline" onClick={exportCsv} disabled={loading || filteredLogs.length === 0}>
            Export loaded records
          </Button>
        </div>
      </div>

      {loadError && (
        <div role="alert" className="rounded-lg border border-red-300 bg-red-50 p-4 text-sm text-red-800">
          Audit records could not be loaded: {loadError}
        </div>
      )}

      <Card className="bg-white">
        <CardHeader>
          <div className="flex flex-col justify-between gap-4 sm:flex-row">
            <div>
              <CardTitle className="flex items-center gap-2">
                <FileText className="h-5 w-5 text-[#44208C]" />
                Recent audit events
              </CardTitle>
              <CardDescription>
                {loading ? 'Loading records…' : `Showing up to ${logs.length} of the latest 100 records returned by the API.`}
              </CardDescription>
            </div>
            <div className="relative w-full sm:w-72">
              <Search className="absolute left-2.5 top-2.5 h-4 w-4 text-slate-500" />
              <Input
                placeholder="Search events or actors"
                className="bg-slate-50 pl-9"
                value={search}
                onChange={(event) => setSearch(event.target.value)}
              />
            </div>
          </div>
        </CardHeader>
        <CardContent>
          <div className="rounded-xl border">
            <ScrollArea className="h-[500px]">
              <div className="space-y-0 text-sm">
                {loading && <p className="p-6 text-center text-slate-500">Loading audit records…</p>}
                {!loading && filteredLogs.length === 0 && (
                  <p className="p-6 text-center text-slate-500">
                    {loadError ? 'Audit records are unavailable.' : 'No matching audit records found.'}
                  </p>
                )}
                {!loading && filteredLogs.map((log, index) => (
                  <div
                    key={log.auditId}
                    className={`flex items-start justify-between gap-4 p-4 ${index !== filteredLogs.length - 1 ? 'border-b' : ''} ${index % 2 === 0 ? 'bg-slate-50' : 'bg-white'}`}
                  >
                    <div className="min-w-0">
                      <div className="flex flex-wrap items-center gap-2">
                        <span className="text-xs font-bold uppercase tracking-wide text-[#44208C]">[{log.action}]</span>
                        <Badge variant="secondary" className="font-mono text-[10px]">{log.result}</Badge>
                        <span className="break-words font-medium text-slate-700">{log.details || 'No details recorded.'}</span>
                      </div>
                      <div className="flex flex-wrap items-center gap-x-3 gap-y-1 pt-1.5 text-xs text-slate-500">
                        <span>Audit ID: <strong className="font-mono">{log.auditId}</strong></span>
                        <span>Module: <strong>{log.module || 'Not recorded'}</strong></span>
                        <span>Actor: <strong>{log.actorId || 'Not recorded'}</strong></span>
                        {log.resourceType && <span>Resource: <strong>{log.resourceType}{log.resourceId ? ` · ${log.resourceId}` : ''}</strong></span>}
                      </div>
                    </div>
                    <time className="shrink-0 text-right font-mono text-xs text-slate-500" dateTime={log.timestamp}>
                      {formatTimestamp(log.timestamp)}
                    </time>
                  </div>
                ))}
              </div>
            </ScrollArea>
          </div>
        </CardContent>
      </Card>
    </div>
  );
}
