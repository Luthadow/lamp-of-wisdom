import React from 'react';
import { Card, CardHeader, CardTitle, CardDescription, CardContent } from '@/components/ui/card';
import { Badge } from '@/components/ui/badge';
import { Server, Database, Cpu, Video, Activity } from 'lucide-react';

const subsystems = [
  { id: 'aspnet', name: 'ASP.NET Core Backend', icon: Server, status: 'HEALTHY', latency: 45, uptime: '99.99%', version: 'v2.4.1' },
  { id: 'postgres', name: 'PostgreSQL Database', icon: Database, status: 'HEALTHY', latency: 12, uptime: '100%', version: 'v15.2' },
  { id: 'python', name: 'Python AI Services', icon: Cpu, status: 'HEALTHY', latency: 120, uptime: '99.95%', version: 'v1.8.0' },
  { id: 'livekit', name: 'LiveKit SFU', icon: Video, status: 'DEGRADED', latency: 250, uptime: '99.90%', version: 'v1.2.4' },
];

export default function SystemHealth() {
  return (
    <div className="space-y-6">
      <div>
        <h2 className="text-2xl font-bold tracking-tight text-[#11152B]">System Health & Operations</h2>
        <p className="text-sm text-slate-500">Real-time telemetry and health monitoring for all core infrastructure.</p>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
        {subsystems.map(sys => (
          <Card key={sys.id} className="bg-white">
            <CardContent className="p-5 flex flex-col items-center text-center space-y-3">
              <div className={`p-3 rounded-full ${sys.status === 'HEALTHY' ? 'bg-emerald-100 text-emerald-600' : 'bg-amber-100 text-amber-600'}`}>
                <sys.icon className="w-6 h-6" />
              </div>
              <div>
                <div className="font-bold text-sm text-[#11152B]">{sys.name}</div>
                <div className="text-xs text-slate-500">{sys.version}</div>
              </div>
              <Badge variant="outline" className={sys.status === 'HEALTHY' ? 'text-emerald-600 border-emerald-200 bg-emerald-50' : 'text-amber-600 border-amber-200 bg-amber-50'}>
                {sys.status}
              </Badge>
              <div className="w-full pt-3 mt-3 border-t grid grid-cols-2 gap-2 text-xs">
                <div>
                  <div className="text-slate-500">Latency</div>
                  <div className="font-mono font-medium">{sys.latency}ms</div>
                </div>
                <div>
                  <div className="text-slate-500">Uptime</div>
                  <div className="font-mono font-medium">{sys.uptime}</div>
                </div>
              </div>
            </CardContent>
          </Card>
        ))}
      </div>

      <Card className="bg-white">
        <CardHeader>
          <CardTitle className="flex items-center gap-2">
            <Activity className="w-5 h-5 text-[#44208C]" />
            Live Telemetry Log
          </CardTitle>
          <CardDescription>Recent system events and heartbeat checks.</CardDescription>
        </CardHeader>
        <CardContent>
          <div className="space-y-3 text-sm font-mono bg-slate-950 text-emerald-400 p-4 rounded-xl h-64 overflow-y-auto">
            <div>[10:45:01] INFO  - ASP.NET API Heartbeat OK (42ms)</div>
            <div>[10:45:03] INFO  - PostgreSQL Connection Pool: 14/100 active</div>
            <div>[10:45:10] WARN  - LiveKit Edge (Frankfurt) experiencing high jitter (240ms)</div>
            <div>[10:45:15] INFO  - Python AI Worker successfully processed 12 LLM generations</div>
            <div>[10:45:22] INFO  - Database Vacuum completed successfully</div>
            <div>[10:45:30] INFO  - All systems operational.</div>
          </div>
        </CardContent>
      </Card>
    </div>
  );
}
