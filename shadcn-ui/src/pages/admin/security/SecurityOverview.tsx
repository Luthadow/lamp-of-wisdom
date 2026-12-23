import React from 'react';
import { Card, CardHeader, CardTitle, CardDescription, CardContent } from '@/components/ui/card';
import { ShieldCheck, AlertTriangle, Fingerprint, Lock } from 'lucide-react';
import { Badge } from '@/components/ui/badge';

export default function SecurityOverview() {
  return (
    <div className="space-y-6">
      <div>
        <h2 className="text-2xl font-bold tracking-tight text-[#11152B]">Security & Threat Overview</h2>
        <p className="text-sm text-slate-500">Global dashboard for platform security, data privacy (POPIA), and access anomalies.</p>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
        <Card className="bg-emerald-50 border-emerald-200">
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium text-emerald-800 flex items-center gap-2">
              <ShieldCheck className="w-4 h-4" /> Platform Security Posture
            </CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold text-emerald-900">Secure</div>
            <p className="text-xs text-emerald-700 mt-1">
              All infrastructure policies passing
            </p>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium text-slate-500 flex items-center gap-2">
              <Fingerprint className="w-4 h-4" /> Active Sessions (24h)
            </CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold text-[#11152B]">42,108</div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium text-slate-500 flex items-center gap-2">
              <Lock className="w-4 h-4" /> Failed Logins (24h)
            </CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold text-[#11152B]">1,042</div>
            <p className="text-xs text-slate-500 mt-1">Within normal threshold</p>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium text-slate-500 flex items-center gap-2">
              <AlertTriangle className="w-4 h-4 text-amber-500" /> Active Threat Flags
            </CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold text-[#11152B]">0</div>
            <p className="text-xs text-slate-500 mt-1">No API abuse detected</p>
          </CardContent>
        </Card>
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
        <Card className="bg-white">
          <CardHeader>
            <CardTitle>POPIA Data Minimization Compliance</CardTitle>
            <CardDescription>Automated rules for learner and parent data retention.</CardDescription>
          </CardHeader>
          <CardContent>
            <div className="space-y-4">
              <div className="p-4 border rounded-xl bg-slate-50">
                <div className="flex items-center justify-between mb-2">
                  <span className="font-semibold text-sm">Expired Accounts Purged (30d)</span>
                  <Badge variant="outline" className="bg-emerald-50 text-emerald-700">142 Accounts</Badge>
                </div>
                <p className="text-xs text-slate-500">Automatically scrubbed PII from databases following 365 days of account inactivity in accordance with South African privacy laws.</p>
              </div>
              <div className="p-4 border rounded-xl bg-slate-50">
                <div className="flex items-center justify-between mb-2">
                  <span className="font-semibold text-sm">Cross-District Strict Scoping</span>
                  <Badge variant="outline" className="bg-emerald-50 text-emerald-700">Enforced</Badge>
                </div>
                <p className="text-xs text-slate-500">PostgreSQL Row-Level Security (RLS) policies successfully blocked 0 unauthorized cross-tenant queries.</p>
              </div>
            </div>
          </CardContent>
        </Card>

        <Card className="bg-white">
          <CardHeader>
            <CardTitle>Recent Geographic Anomalies</CardTitle>
            <CardDescription>Logins originating from unexpected or sanctioned regions.</CardDescription>
          </CardHeader>
          <CardContent>
            <div className="flex flex-col items-center justify-center p-8 text-center border-2 border-dashed border-slate-200 rounded-xl bg-slate-50">
              <ShieldCheck className="w-8 h-8 text-emerald-400 mb-2" />
              <p className="text-sm font-medium text-slate-600">No Geographic Anomalies Detected</p>
              <p className="text-xs text-slate-400 mt-1">All successful authentications originated from known regional vectors.</p>
            </div>
          </CardContent>
        </Card>
      </div>
    </div>
  );
}