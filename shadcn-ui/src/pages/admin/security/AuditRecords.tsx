import React, { useState } from 'react';
import { Card, CardHeader, CardTitle, CardDescription, CardContent } from '@/components/ui/card';
import { Badge } from '@/components/ui/badge';
import { FileText, Search, Filter } from 'lucide-react';
import { Input } from '@/components/ui/input';
import { Button } from '@/components/ui/button';
import { ScrollArea } from '@/components/ui/scroll-area';

const MOCK_AUDIT_LOGS = [
  { auditId: 'AUD-001', action: 'Configuration Update', module: 'System Settings', details: 'Updated global timeout threshold to 300ms', ipAddress: '192.168.1.45', actorId: 'admin_usr_882', timestamp: new Date().toISOString() },
  { auditId: 'AUD-002', action: 'Subscription Modified', module: 'Financial Governance', details: 'Changed Pro Learner tier pricing ZAR 199 -> ZAR 220', ipAddress: '192.168.1.12', actorId: 'owner_usr_001', timestamp: new Date(Date.now() - 3600000).toISOString() },
  { auditId: 'AUD-003', action: 'Framework Activated', module: 'Academic Governance', details: 'Activated Cambridge IGCSE taxonomy mapping', ipAddress: '192.168.1.18', actorId: 'academic_admin_04', timestamp: new Date(Date.now() - 7200000).toISOString() },
  { auditId: 'AUD-004', action: 'Account Suspended', module: 'Identity Governance', details: 'Suspended Tutor T-8821 for TOS violation', ipAddress: '192.168.1.45', actorId: 'admin_usr_882', timestamp: new Date(Date.now() - 86400000).toISOString() },
  { auditId: 'AUD-005', action: 'Launch Gate Check', module: 'Launch Governance', details: 'Signed off Payment Provider Verification', ipAddress: '192.168.1.12', actorId: 'owner_usr_001', timestamp: new Date(Date.now() - 172800000).toISOString() },
];

export default function AuditRecords() {
  const [search, setSearch] = useState('');

  const filteredLogs = MOCK_AUDIT_LOGS.filter(log =>
    log.action.toLowerCase().includes(search.toLowerCase()) ||
    log.module.toLowerCase().includes(search.toLowerCase()) ||
    log.actorId.toLowerCase().includes(search.toLowerCase())
  );

  return (
    <div className="space-y-6">
      <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
        <div>
          <h2 className="text-2xl font-bold tracking-tight text-[#11152B]">Server-Authoritative Audit Trail</h2>
          <p className="text-sm text-slate-500">Immutable, tamper-evident ledger of all administrative and system actions.</p>
        </div>
        <Button variant="outline">Export CSV Log</Button>
      </div>

      <Card className="bg-white">
        <CardHeader>
          <div className="flex flex-col sm:flex-row justify-between gap-4">
            <div>
              <CardTitle className="flex items-center gap-2">
                <FileText className="h-5 w-5 text-[#44208C]" />
                Immutable Ledger
              </CardTitle>
              <CardDescription>Records are written atomically via PostgreSQL and cannot be modified.</CardDescription>
            </div>
            <div className="flex items-center gap-2">
              <div className="relative w-64">
                <Search className="absolute left-2.5 top-2.5 h-4 w-4 text-slate-500" />
                <Input
                  placeholder="Search actions or actors..."
                  className="pl-9 bg-slate-50"
                  value={search}
                  onChange={(e) => setSearch(e.target.value)}
                />
              </div>
              <Button variant="outline" size="icon"><Filter className="h-4 w-4" /></Button>
            </div>
          </div>
        </CardHeader>
        <CardContent>
          <div className="border rounded-xl">
            <ScrollArea className="h-[500px]">
              <div className="space-y-0 text-sm">
                {filteredLogs.length === 0 ? (
                  <p className="text-slate-500 italic p-6 text-center">No matching audit records found.</p>
                ) : (
                  filteredLogs.map((log, idx) => (
                    <div key={log.auditId} className={`p-4 flex items-start justify-between ${idx !== filteredLogs.length - 1 ? 'border-b' : ''} ${idx % 2 === 0 ? 'bg-slate-50' : 'bg-white'}`}>
                      <div>
                        <div className="flex items-center gap-2">
                          <span className="font-bold text-[#44208C] uppercase tracking-wide text-xs">[{log.action}]</span>
                          <span className="text-slate-700 font-medium">{log.details}</span>
                        </div>
                        <div className="text-xs text-slate-500 pt-1.5 flex items-center gap-3">
                          <Badge variant="secondary" className="font-mono text-[10px]">{log.auditId}</Badge>
                          <span>Module: <strong>{log.module}</strong></span>
                          <span>Actor ID: <strong>{log.actorId}</strong></span>
                          <span>IP: <span className="font-mono">{log.ipAddress}</span></span>
                        </div>
                      </div>
                      <div className="text-right">
                        <span className="text-slate-400 font-mono text-xs block">{log.timestamp.substring(0, 10)}</span>
                        <span className="text-slate-500 font-mono text-xs font-bold">{log.timestamp.substring(11, 19)}</span>
                      </div>
                    </div>
                  ))
                )}
              </div>
            </ScrollArea>
          </div>
        </CardContent>
      </Card>
    </div>
  );
}