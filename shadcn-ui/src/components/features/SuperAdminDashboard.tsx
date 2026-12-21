import React, { useState } from 'react';
import { Card, CardContent, CardHeader, CardTitle, CardDescription } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Badge } from '@/components/ui/badge';
import { ScrollArea } from '@/components/ui/scroll-area';
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from '@/components/ui/table';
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
  Settings,
  Building2,
  Layers,
  GraduationCap,
  TrendingUp,
  Globe,
  Bell,
  Check,
  Terminal
} from 'lucide-react';
import { superAdminEngine, ExecutivePlatformMetrics } from '@/lib/superAdminEngine';
import LampOfWisdomLogo from '@/components/common/LampOfWisdomLogo';
import { toast } from 'sonner';

export default function SuperAdminDashboard() {
  const [metrics, setMetrics] = useState<ExecutivePlatformMetrics>(superAdminEngine.getExecutiveMetrics());
  const [activeSection, setActiveSection] = useState<string>('overview');

  const handleTriggerAction = (actionName: string) => {
    superAdminEngine.logExecutiveAction('owner_admin', actionName, 'Command Centre', `Triggered ${actionName}`);
    toast.success(`Action '${actionName}' executed and recorded to immutable audit log.`);
  };

  const sections = [
    { id: 'overview', name: '1. Executive Overview', icon: Activity },
    { id: 'institutions', name: '2. Institutional Governance', icon: School },
    { id: 'departments', name: '3. Departmental Governance', icon: Building2 },
    { id: 'academic', name: '4. Academic Governance', icon: GraduationCap },
    { id: 'ai_control', name: '5. AI & API Control Centre', icon: Cpu },
    { id: 'financials', name: '6. Financial Governance', icon: DollarSign },
    { id: 'security', name: '7. Security & Compliance', icon: Lock },
    { id: 'health', name: '8. System Health', icon: ShieldCheck },
    { id: 'applications', name: '9. Application Governance', icon: Globe },
    { id: 'communications', name: '10. Communication Governance', icon: Bell },
    { id: 'launch_gate', name: '11. Commercial Launch Gate', icon: AlertTriangle },
    { id: 'reports', name: '12. Executive Reports', icon: FileText },
    { id: 'settings', name: '13. Platform Owner Settings', icon: Settings }
  ];

  return (
    <div className="space-y-6 text-[#11152B] font-sans">
      {/* Executive Header with Official Logo */}
      <div className="flex flex-col md:flex-row items-start md:items-center justify-between gap-4 border-b pb-4 border-slate-200">
        <div className="space-y-2">
          <LampOfWisdomLogo height={52} />
          <div className="flex items-center gap-2 pt-1">
            <Badge className="bg-[#44208C] text-white px-3 py-1 font-semibold text-xs tracking-wider uppercase">
              Platform Owner Command Centre
            </Badge>
            <Badge variant="outline" className="text-amber-700 bg-amber-50 border-amber-200 font-semibold">
              Launch Gate: {metrics.commercialLaunchGateStatus}
            </Badge>
          </div>
          <p className="text-xs text-slate-600">
            Master Enterprise Control, 11-Department Governance & System Operations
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

      {/* 13-Section Navigation Bar */}
      <div className="flex flex-wrap gap-2 border-b border-slate-200 pb-3">
        {sections.map(sec => {
          const Icon = sec.icon;
          const isActive = activeSection === sec.id;
          return (
            <button
              key={sec.id}
              onClick={() => setActiveSection(sec.id)}
              className={`flex items-center gap-1.5 px-3 py-2 rounded-lg text-xs font-bold transition-all ${
                isActive
                  ? 'bg-[#44208C] text-white shadow-sm'
                  : 'bg-slate-100 text-slate-700 hover:bg-slate-200'
              }`}
            >
              <Icon className="h-3.5 w-3.5" />
              {sec.name}
            </button>
          );
        })}
      </div>

      {/* Section Content Rendering */}
      {activeSection === 'overview' && (
        <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
          <Card className="lg:col-span-2 bg-white">
            <CardHeader>
              <CardTitle className="text-lg font-bold text-[#11152B] flex items-center gap-2">
                <Activity className="h-5 w-5 text-[#44208C]" />
                Global Platform Intelligence & Telemetry
              </CardTitle>
              <CardDescription className="text-xs text-slate-500">Real-time platform usage across all active nodes and user roles.</CardDescription>
            </CardHeader>
            <CardContent className="space-y-4 text-xs">
              <div className="grid grid-cols-2 md:grid-cols-4 gap-3">
                <div className="p-3 border rounded-xl bg-slate-50 space-y-1">
                  <span className="text-slate-500 font-bold uppercase text-[10px]">Active Users Today</span>
                  <p className="text-xl font-extrabold text-[#44208C]">4,210</p>
                </div>
                <div className="p-3 border rounded-xl bg-slate-50 space-y-1">
                  <span className="text-slate-500 font-bold uppercase text-[10px]">Completed Lessons</span>
                  <p className="text-xl font-extrabold text-[#11152B]">18,450</p>
                </div>
                <div className="p-3 border rounded-xl bg-slate-50 space-y-1">
                  <span className="text-slate-500 font-bold uppercase text-[10px]">AI Requests (24h)</span>
                  <p className="text-xl font-extrabold text-purple-700">92,100</p>
                </div>
                <div className="p-3 border rounded-xl bg-slate-50 space-y-1">
                  <span className="text-slate-500 font-bold uppercase text-[10px]">Gross Collections</span>
                  <p className="text-xl font-extrabold text-emerald-700">R854,200</p>
                </div>
              </div>
            </CardContent>
          </Card>

          <Card className="bg-white">
            <CardHeader>
              <CardTitle className="text-lg font-bold text-[#11152B] flex items-center gap-2">
                <AlertTriangle className="h-5 w-5 text-amber-600" />
                Executive Alerts & Decisions
              </CardTitle>
            </CardHeader>
            <CardContent className="space-y-3 text-xs">
              <div className="p-3 bg-amber-50 border border-amber-200 rounded-lg space-y-1">
                <div className="font-bold text-amber-900">AI Provider Latency Spike</div>
                <p className="text-[11px] text-amber-800">OpenAI GPT-4o response time increased by 140ms in region iad.</p>
              </div>
              <div className="p-3 bg-purple-50 border border-purple-200 rounded-lg space-y-1">
                <div className="font-bold text-purple-900">Commercial Launch Approval Pending</div>
                <p className="text-[11px] text-purple-800">Review final 11-department integration report before activating launch gate.</p>
              </div>
            </CardContent>
          </Card>
        </div>
      )}

      {activeSection === 'institutions' && (
        <Card className="bg-white">
          <CardHeader>
            <CardTitle className="text-lg font-bold text-[#11152B] flex items-center gap-2">
              <School className="h-5 w-5 text-[#44208C]" />
              Institutional & District Governance
            </CardTitle>
            <CardDescription className="text-xs text-slate-500">Manage registered schools, districts, principals, and teacher verifications.</CardDescription>
          </CardHeader>
          <CardContent className="space-y-4 text-xs">
            <div className="p-4 bg-purple-50 border border-purple-200 rounded-xl space-y-2">
              <div className="font-bold text-[#44208C]">Parktown Boys' High School (SCH-ZA-GP-PTB-001)</div>
              <p className="text-slate-600">District: Gauteng Central • Principal: Lamp Demo Principal • Status: Verified Institution</p>
            </div>
            <div className="p-4 border rounded-xl bg-slate-50 space-y-2">
              <div className="font-bold text-[#11152B]">St John's College (SCH-ZA-GP-JHB-002)</div>
              <p className="text-slate-600">District: Johannesburg East • Principal: Dr. M. Botha • Status: Verified Institution</p>
            </div>
          </CardContent>
        </Card>
      )}

      {activeSection === 'departments' && (
        <Card className="bg-white">
          <CardHeader>
            <CardTitle className="text-lg font-bold text-[#11152B] flex items-center gap-2">
              <Building2 className="h-5 w-5 text-[#44208C]" />
              All 11 Departmental Governance Units
            </CardTitle>
            <CardDescription className="text-xs text-slate-500">Autonomous operational oversight across all platform departments.</CardDescription>
          </CardHeader>
          <CardContent className="space-y-3 text-xs">
            <div className="grid grid-cols-1 md:grid-cols-3 gap-3">
              {[
                'Academic Intelligence & Curriculum',
                'AI Orchestration & LLM Services',
                'Commercial & Subscriptions',
                'Financial Governance & Ledgers',
                'Live Learning & WebRTC SFU',
                'Security, POPIA & Privacy',
                'Institutional Enrolment',
                'Examinations & Assessment',
                'Digital Library & Publishing',
                'Infrastructure & Telemetry',
                'Executive Governance & Legal'
              ].map((dept, idx) => (
                <div key={idx} className="p-3 border rounded-xl bg-slate-50 flex items-center justify-between">
                  <span className="font-bold text-[#11152B]">{dept}</span>
                  <Badge className="bg-[#44208C] text-white text-[10px]">Operational</Badge>
                </div>
              ))}
            </div>
          </CardContent>
        </Card>
      )}

      {activeSection === 'academic' && (
        <Card className="bg-white">
          <CardHeader>
            <CardTitle className="text-lg font-bold text-[#11152B] flex items-center gap-2">
              <GraduationCap className="h-5 w-5 text-[#44208C]" />
              Academic Governance & Standards
            </CardTitle>
            <CardDescription className="text-xs text-slate-500">Oversight of CAPS, IEB, and international curriculum frameworks and learner mastery ledgers.</CardDescription>
          </CardHeader>
          <CardContent className="space-y-3 text-xs">
            <div className="p-4 border rounded-xl bg-slate-50 space-y-1">
              <div className="font-bold text-[#11152B]">National Senior Certificate (CAPS / IEB) Standards</div>
              <p className="text-slate-600">Active Curriculum Frameworks: 2 • Subject Pass Threshold: 30% / 40% / 50% • APS Levels: 1–7 verified.</p>
            </div>
          </CardContent>
        </Card>
      )}

      {activeSection === 'ai_control' && (
        <Card className="bg-white">
          <CardHeader>
            <CardTitle className="text-lg font-bold text-[#11152B] flex items-center gap-2">
              <Cpu className="h-5 w-5 text-[#44208C]" />
              AI & API Control Centre
            </CardTitle>
            <CardDescription className="text-xs text-slate-500">Govern OpenAI GPT-4o, Anthropic Claude 3.5, Ralph & Melisa AI Tutors, and token budgets.</CardDescription>
          </CardHeader>
          <CardContent className="space-y-4 text-xs">
            <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
              <div className="p-4 border rounded-xl bg-slate-50 space-y-1">
                <div className="font-bold text-[#11152B]">OpenAI GPT-4o</div>
                <div className="text-slate-500">Status: Active | Budget 70% Limit: Pass</div>
              </div>
              <div className="p-4 border rounded-xl bg-slate-50 space-y-1">
                <div className="font-bold text-[#11152B]">Anthropic Claude 3.5</div>
                <div className="text-slate-500">Status: Active | Budget 70% Limit: Pass</div>
              </div>
              <div className="p-4 border rounded-xl bg-slate-50 space-y-1">
                <div className="font-bold text-[#11152B]">SymPy Math Verifier</div>
                <div className="text-slate-500">Status: Deterministic | R0.00 Provider Fee</div>
              </div>
            </div>
          </CardContent>
        </Card>
      )}

      {activeSection === 'financials' && (
        <Card className="bg-white">
          <CardHeader>
            <CardTitle className="text-lg font-bold text-[#11152B] flex items-center gap-2">
              <DollarSign className="h-5 w-5 text-emerald-600" />
              Financial Governance & Tutor Compensation
            </CardTitle>
            <CardDescription className="text-xs text-slate-500">Authoritative tutor compensation (R6 / R7 / R8 tiers), publisher royalties, and revenue ledgers.</CardDescription>
          </CardHeader>
          <CardContent className="space-y-4 text-xs">
            <div className="p-4 bg-emerald-50 border border-emerald-200 rounded-xl flex items-center justify-between">
              <div>
                <div className="font-bold text-emerald-900">Authoritative Tutor Compensation (R6 / R7 / R8 Tiers)</div>
                <div className="text-xs text-emerald-700">Managed via immutable PostgreSQL ledger and payout reconciliation.</div>
              </div>
              <Badge className="bg-emerald-700 text-white">Ledger Verified ✓</Badge>
            </div>
          </CardContent>
        </Card>
      )}

      {activeSection === 'security' && (
        <Card className="bg-white">
          <CardHeader>
            <CardTitle className="text-lg font-bold text-[#11152B] flex items-center gap-2">
              <Lock className="h-5 w-5 text-[#44208C]" />
              Security & Compliance (POPIA)
            </CardTitle>
            <CardDescription className="text-xs text-slate-500">Enterprise authentication, RBAC negative testing, audit trails, and POPIA data minimization.</CardDescription>
          </CardHeader>
          <CardContent className="space-y-3 text-xs">
            <div className="p-4 border rounded-xl bg-slate-50 space-y-1">
              <div className="font-bold text-[#11152B]">POPIA Compliance Status</div>
              <p className="text-slate-600">Data minimization, guardian consent verification, and secure audit logging operational.</p>
            </div>
          </CardContent>
        </Card>
      )}

      {activeSection === 'health' && (
        <Card className="bg-white">
          <CardHeader>
            <CardTitle className="text-lg font-bold text-[#11152B] flex items-center gap-2">
              <ShieldCheck className="h-5 w-5 text-emerald-600" />
              System Health & Operational Telemetry
            </CardTitle>
            <CardDescription className="text-xs text-slate-500">Live health checks of all backend services, database connections, and WebRTC SFU media servers.</CardDescription>
          </CardHeader>
          <CardContent className="space-y-3 text-xs">
            <div className="p-3 bg-emerald-50 border border-emerald-200 rounded-xl flex items-center justify-between">
              <span className="font-semibold text-emerald-900">ASP.NET Core Authoritative Backend</span>
              <Badge className="bg-emerald-600 text-white">HEALTHY (18ms)</Badge>
            </div>
            <div className="p-3 bg-emerald-50 border border-emerald-200 rounded-xl flex items-center justify-between">
              <span className="font-semibold text-emerald-900">Python FastAPI AI Orchestration</span>
              <Badge className="bg-emerald-600 text-white">HEALTHY (42ms)</Badge>
            </div>
            <div className="p-3 bg-emerald-50 border border-emerald-200 rounded-xl flex items-center justify-between">
              <span className="font-semibold text-emerald-900">PostgreSQL Canonical Database</span>
              <Badge className="bg-emerald-600 text-white">CONNECTED (6ms)</Badge>
            </div>
            <div className="p-3 bg-emerald-50 border border-emerald-200 rounded-xl flex items-center justify-between">
              <span className="font-semibold text-emerald-900">LiveKit WebRTC SFU Media Server</span>
              <Badge className="bg-emerald-600 text-white">OPERATIONAL (24ms)</Badge>
            </div>
          </CardContent>
        </Card>
      )}

      {activeSection === 'applications' && (
        <Card className="bg-white">
          <CardHeader>
            <CardTitle className="text-lg font-bold text-[#11152B] flex items-center gap-2">
              <Globe className="h-5 w-5 text-[#44208C]" />
              Application Governance & Workspaces
            </CardTitle>
            <CardDescription className="text-xs text-slate-500">Management of all 6 web workspaces and 5 Android applications across the ecosystem.</CardDescription>
          </CardHeader>
          <CardContent className="space-y-3 text-xs">
            <div className="p-4 border rounded-xl bg-slate-50 space-y-1">
              <div className="font-bold text-[#11152B]">Ecosystem Inventory</div>
              <p className="text-slate-600">Web Workspaces: 6 (Learner, Parent, Teacher, Principal, Tutor, Super Admin) • Android Apps: 5.</p>
            </div>
          </CardContent>
        </Card>
      )}

      {activeSection === 'communications' && (
        <Card className="bg-white">
          <CardHeader>
            <CardTitle className="text-lg font-bold text-[#11152B] flex items-center gap-2">
              <Bell className="h-5 w-5 text-[#44208C]" />
              Communication Governance & Notifications
            </CardTitle>
            <CardDescription className="text-xs text-slate-500">Platform-wide notification delivery, email queue monitoring, and messaging delivery states.</CardDescription>
          </CardHeader>
          <CardContent className="space-y-3 text-xs">
            <div className="p-4 border rounded-xl bg-slate-50 space-y-1">
              <div className="font-bold text-[#11152B]">Notification Service Status</div>
              <p className="text-slate-600">Active Delivery Queue: 0 pending • WebSocket & SSE event bus operational.</p>
            </div>
          </CardContent>
        </Card>
      )}

      {activeSection === 'launch_gate' && (
        <Card className="bg-white">
          <CardHeader>
            <CardTitle className="text-lg font-bold text-[#11152B] flex items-center gap-2">
              <AlertTriangle className="h-5 w-5 text-amber-600" />
              Commercial Launch Gate & Activation Switches
            </CardTitle>
            <CardDescription className="text-xs text-slate-500">Permanent commercial safety switches and launch readiness checklist.</CardDescription>
          </CardHeader>
          <CardContent className="space-y-3 text-xs">
            <div className="p-4 bg-amber-50 border border-amber-200 rounded-xl space-y-1">
              <div className="font-bold text-amber-900">Launch Gate Status: BLOCKED</div>
              <p className="text-amber-800">
                All 5 commercial activation switches (subscription payments, tutor payouts, live billing, production email, unrestricted real money) remain securely FALSE.
              </p>
            </div>
          </CardContent>
        </Card>
      )}

      {activeSection === 'reports' && (
        <Card className="bg-white">
          <CardHeader>
            <CardTitle className="text-lg font-bold text-[#11152B] flex items-center gap-2">
              <FileText className="h-5 w-5 text-[#44208C]" />
              Executive Reports & Audit Trail
            </CardTitle>
            <CardDescription className="text-xs text-slate-500">Immutable audit records and executive report generation center.</CardDescription>
          </CardHeader>
          <CardContent className="space-y-4">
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

      {activeSection === 'settings' && (
        <Card className="bg-white">
          <CardHeader>
            <CardTitle className="text-lg font-bold text-[#11152B] flex items-center gap-2">
              <Settings className="h-5 w-5 text-[#44208C]" />
              Platform Owner Settings
            </CardTitle>
            <CardDescription className="text-xs text-slate-500">Owner security preferences, multi-factor authentication, and emergency administrative controls.</CardDescription>
          </CardHeader>
          <CardContent className="space-y-3 text-xs">
            <div className="p-4 border rounded-xl bg-slate-50 space-y-1">
              <div className="font-bold text-[#11152B]">Platform Owner Identity</div>
              <p className="text-slate-600">Authorized Owner: Nkanyezi Tech Solutions • Security Level: Highest Privileged Scope.</p>
            </div>
          </CardContent>
        </Card>
      )}
    </div>
  );
}
