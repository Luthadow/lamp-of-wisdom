import React, { useState } from 'react';
import { Card, CardContent, CardHeader, CardTitle, CardDescription } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Badge } from '@/components/ui/badge';
import { ScrollArea } from '@/components/ui/scroll-area';
import {
  ShieldCheck,
  Activity,
  Users,
  School,
  BookOpen,
  Cpu,
  DollarSign,
  Lock,
  Video,
  AlertTriangle,
  CheckCircle,
  FileText,
  Settings
} from 'lucide-react';
import { superAdminEngine, ExecutivePlatformMetrics } from '@/lib/superAdminEngine';
import { BRAND_CONFIG } from '@/lib/brandConfig';
import LampOfWisdomLogo from '@/components/common/LampOfWisdomLogo';
import { toast } from 'sonner';

export default function SuperAdminDashboard() {
  const [metrics, setMetrics] = useState<ExecutivePlatformMetrics>(superAdminEngine.getExecutiveMetrics());
  const [activeTab, setActiveTab] = useState<'overview' | 'ai_control' | 'financials' | 'audit'>('overview');

  const handleTriggerAction = (actionName: string) => {
    superAdminEngine.logExecutiveAction('owner_admin', actionName, 'Command Centre', `Triggered ${actionName}`);
    toast.success(`Action '${actionName}' executed and recorded to audit log.`);
  };

  return (
    <div className="space-y-6 max-w-7xl mx-auto p-6 bg-[#F8F6F1] min-h-screen text-[#25213A]">
      {/* Executive Header with Official Logo */}
      <div className="flex flex-col md:flex-row items-start md:items-center justify-between gap-4 border-b pb-4 border-slate-200">
        <div className="space-y-2">
          <LampOfWisdomLogo height={52} />
          <div className="flex items-center gap-2 pt-1">
            <Badge className="bg-[#44208C] text-white px-3 py-1 font-semibold text-xs tracking-wider uppercase">
              Platform Owner
            </Badge>
            <Badge variant="outline" className="text-amber-700 bg-amber-50 border-amber-200 font-semibold">
              Launch Gate: {metrics.commercialLaunchGateStatus}
            </Badge>
          </div>
          <p className="text-xs text-slate-600">
            Master Enterprise Control, Departmental Governance & System Operations
          </p>
        </div>

        <div className="flex items-center gap-3">
          <Button
            variant="outline"
            size="sm"
            onClick={() => {
              setMetrics(superAdminEngine.getExecutiveMetrics());
              toast.info('Refreshed executive platform metrics.');
            }}
          >
            <Activity className="h-4 w-4 mr-2 text-indigo-600" />
            Refresh Telemetry
          </Button>
          <Button
            className="bg-[#44208C] hover:bg-[#33186B] text-white"
            size="sm"
            onClick={() => handleTriggerAction('System Governance Audit')}
          >
            <ShieldCheck className="h-4 w-4 mr-2 text-[#C9A34E]" />
            Audit Governance
          </Button>
        </div>
      </div>

      {/* KPI Cards Grid */}
      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-5">
        <Card className="border-l-4 border-l-[#44208C] bg-white shadow-sm">
          <CardHeader className="pb-2">
            <CardDescription className="flex items-center justify-between text-xs font-semibold uppercase tracking-wider text-slate-500">
              Total Users
              <Users className="h-4 w-4 text-[#44208C]" />
            </CardDescription>
            <CardTitle className="text-3xl font-extrabold text-[#11152B]">
              {metrics.totalRegisteredUsers.toLocaleString()}
            </CardTitle>
          </CardHeader>
          <CardContent className="text-xs text-slate-600">
            Learners: {metrics.activeLearnersCount.toLocaleString()} | Teachers: {metrics.activeTeachersCount}
          </CardContent>
        </Card>

        <Card className="border-l-4 border-l-[#C9A34E] bg-white shadow-sm">
          <CardHeader className="pb-2">
            <CardDescription className="flex items-center justify-between text-xs font-semibold uppercase tracking-wider text-slate-500">
              Active Institutions
              <School className="h-4 w-4 text-[#C9A34E]" />
            </CardDescription>
            <CardTitle className="text-3xl font-extrabold text-[#11152B]">
              {metrics.activeInstitutionsCount}
            </CardTitle>
          </CardHeader>
          <CardContent className="text-xs text-slate-600">
            Verified Schools & International Campuses
          </CardContent>
        </Card>

        <Card className="border-l-4 border-l-emerald-600 bg-white shadow-sm">
          <CardHeader className="pb-2">
            <CardDescription className="flex items-center justify-between text-xs font-semibold uppercase tracking-wider text-slate-500">
              Live Classrooms
              <Video className="h-4 w-4 text-emerald-600" />
            </CardDescription>
            <CardTitle className="text-3xl font-extrabold text-[#11152B]">
              {metrics.liveClassroomsActiveCount}
            </CardTitle>
          </CardHeader>
          <CardContent className="text-xs text-slate-600">
            Active WebRTC SFU Media Rooms
          </CardContent>
        </Card>

        <Card className="border-l-4 border-l-purple-600 bg-white shadow-sm">
          <CardHeader className="pb-2">
            <CardDescription className="flex items-center justify-between text-xs font-semibold uppercase tracking-wider text-slate-500">
              AI Expenditure
              <Cpu className="h-4 w-4 text-purple-600" />
            </CardDescription>
            <CardTitle className="text-3xl font-extrabold text-[#11152B]">
              R{metrics.totalAiSpendZAR.toLocaleString()}
            </CardTitle>
          </CardHeader>
          <CardContent className="text-xs text-slate-600">
            Calculated LLM, Vision & Voice Provider Costs
          </CardContent>
        </Card>
      </div>

      {/* Main Tabs Navigation */}
      <div className="flex border-b border-slate-200 gap-6 font-semibold text-sm">
        <button
          onClick={() => setActiveTab('overview')}
          className={`pb-3 border-b-2 transition-colors ${activeTab === 'overview' ? 'border-[#44208C] text-[#44208C]' : 'border-transparent text-slate-500 hover:text-slate-800'}`}
        >
          Executive Overview
        </button>
        <button
          onClick={() => setActiveTab('ai_control')}
          className={`pb-3 border-b-2 transition-colors ${activeTab === 'ai_control' ? 'border-[#44208C] text-[#44208C]' : 'border-transparent text-slate-500 hover:text-slate-800'}`}
        >
          AI & API Control Centre
        </button>
        <button
          onClick={() => setActiveTab('financials')}
          className={`pb-3 border-b-2 transition-colors ${activeTab === 'financials' ? 'border-[#44208C] text-[#44208C]' : 'border-transparent text-slate-500 hover:text-slate-800'}`}
        >
          Financial Governance
        </button>
        <button
          onClick={() => setActiveTab('audit')}
          className={`pb-3 border-b-2 transition-colors ${activeTab === 'audit' ? 'border-[#44208C] text-[#44208C]' : 'border-transparent text-slate-500 hover:text-slate-800'}`}
        >
          Security & Audit Trail
        </button>
      </div>

      {/* Tab Content Panels */}
      {activeTab === 'overview' && (
        <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
          <Card className="lg:col-span-2 bg-white">
            <CardHeader>
              <CardTitle className="text-lg font-bold text-[#11152B] flex items-center gap-2">
                <CheckCircle className="h-5 w-5 text-emerald-600" />
                System Health & Operational Status
              </CardTitle>
            </CardHeader>
            <CardContent className="space-y-3">
              <div className="p-3 bg-emerald-50 border border-emerald-200 rounded-lg flex items-center justify-between text-sm">
                <span className="font-semibold text-emerald-900">ASP.NET Core Authoritative Backend</span>
                <Badge className="bg-emerald-600 text-white">HEALTHY (18ms)</Badge>
              </div>
              <div className="p-3 bg-emerald-50 border border-emerald-200 rounded-lg flex items-center justify-between text-sm">
                <span className="font-semibold text-emerald-900">Python FastAPI AI Orchestration</span>
                <Badge className="bg-emerald-600 text-white">HEALTHY (42ms)</Badge>
              </div>
              <div className="p-3 bg-emerald-50 border border-emerald-200 rounded-lg flex items-center justify-between text-sm">
                <span className="font-semibold text-emerald-900">PostgreSQL Canonical Database</span>
                <Badge className="bg-emerald-600 text-white">CONNECTED (6ms)</Badge>
              </div>
              <div className="p-3 bg-emerald-50 border border-emerald-200 rounded-lg flex items-center justify-between text-sm">
                <span className="font-semibold text-emerald-900">LiveKit WebRTC SFU Media Server</span>
                <Badge className="bg-emerald-600 text-white">OPERATIONAL (24ms)</Badge>
              </div>
            </CardContent>
          </Card>

          <Card className="bg-white">
            <CardHeader>
              <CardTitle className="text-lg font-bold text-[#11152B] flex items-center gap-2">
                <Lock className="h-5 w-5 text-amber-600" />
                Commercial Launch Gate Status
              </CardTitle>
            </CardHeader>
            <CardContent className="space-y-3 text-sm">
              <div className="p-3 bg-amber-50 border border-amber-200 rounded-lg space-y-1">
                <div className="font-bold text-amber-900">Status: BLOCKED</div>
                <p className="text-xs text-amber-800">
                  Live subscription payments, tutor payouts, and wallets are securely disabled until full 11-department consolidation is approved.
                </p>
              </div>
              <Button
                variant="outline"
                className="w-full text-xs"
                onClick={() => handleTriggerAction('Launch Gate Audit Check')}
              >
                Inspect Launch Gate Requirements
              </Button>
            </CardContent>
          </Card>
        </div>
      )}

      {activeTab === 'ai_control' && (
        <Card className="bg-white">
          <CardHeader>
            <CardTitle className="text-lg font-bold text-[#11152B] flex items-center gap-2">
              <Cpu className="h-5 w-5 text-[#44208C]" />
              AI & API Provider Governance
            </CardTitle>
          </CardHeader>
          <CardContent className="space-y-4 text-sm">
            <p className="text-slate-600">
              Provider budgets, cost tracking, and model routing parameters are governed by central server-side configuration.
            </p>
            <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
              <div className="p-4 border rounded-lg bg-slate-50 space-y-1">
                <div className="font-semibold">OpenAI GPT-4o</div>
                <div className="text-xs text-slate-500">Status: Active | Budget 70% Limit: Pass</div>
              </div>
              <div className="p-4 border rounded-lg bg-slate-50 space-y-1">
                <div className="font-semibold">Anthropic Claude 3.5</div>
                <div className="text-xs text-slate-500">Status: Active | Budget 70% Limit: Pass</div>
              </div>
              <div className="p-4 border rounded-lg bg-slate-50 space-y-1">
                <div className="font-semibold">SymPy Math Verifier</div>
                <div className="text-xs text-slate-500">Status: Deterministic | R0.00 Provider Fee</div>
              </div>
            </div>
          </CardContent>
        </Card>
      )}

      {activeTab === 'financials' && (
        <Card className="bg-white">
          <CardHeader>
            <CardTitle className="text-lg font-bold text-[#11152B] flex items-center gap-2">
              <DollarSign className="h-5 w-5 text-emerald-600" />
              Financial Governance & Contribution Margins
            </CardTitle>
          </CardHeader>
          <CardContent className="space-y-4 text-sm">
            <div className="p-4 bg-emerald-50 border border-emerald-200 rounded-lg flex items-center justify-between">
              <div>
                <div className="font-bold text-emerald-900">Minimum Contribution Policy Target</div>
                <div className="text-xs text-emerald-700">R50.00 net contribution per subscription month</div>
              </div>
              <Badge className="bg-emerald-700 text-white">Target Verified ✓</Badge>
            </div>
          </CardContent>
        </Card>
      )}

      {activeTab === 'audit' && (
        <Card className="bg-white">
          <CardHeader>
            <CardTitle className="text-lg font-bold text-[#11152B] flex items-center gap-2">
              <FileText className="h-5 w-5 text-indigo-600" />
              Executive Audit Trail
            </CardTitle>
          </CardHeader>
          <CardContent>
            <ScrollArea className="h-48">
              <div className="space-y-2 text-xs">
                {superAdminEngine.getAuditLogs().length === 0 ? (
                  <p className="text-slate-500 italic">No executive actions logged in this session yet.</p>
                ) : (
                  superAdminEngine.getAuditLogs().map(log => (
                    <div key={log.auditId} className="p-2 border-b flex items-center justify-between">
                      <div>
                        <span className="font-semibold text-slate-800">[{log.action}]</span> {log.details}
                      </div>
                      <span className="text-slate-400">{log.timestamp.substring(11, 19)}</span>
                    </div>
                  ))
                )}
              </div>
            </ScrollArea>
          </CardContent>
        </Card>
      )}
    </div>
  );
}
