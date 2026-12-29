import React, { useState, useEffect } from 'react';
import { Link, useOutletContext } from 'react-router-dom';
import { Card, CardContent, CardHeader, CardTitle, CardDescription } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Badge } from '@/components/ui/badge';
import { ScrollArea } from '@/components/ui/scroll-area';
import { Input } from '@/components/ui/input';
import {
  ShieldCheck,
  Activity,
  Users,
  School,
  Cpu,
  DollarSign,
  Lock,
  Video,
  AlertTriangle,
  FileText,
  Settings,
  Building2,
  GraduationCap,
  Globe,
  Bell,
  ChevronDown,
  ChevronRight,
  Search,
  PanelLeftClose,
  PanelLeft,
  Server,
  HelpCircle,
  LogOut,
  BookMarked,
  RefreshCw
} from 'lucide-react';
import LampOfWisdomLogo from '@/components/common/LampOfWisdomLogo';
import { toast } from 'sonner';
import { apiFetch, apiUrl } from '@/lib/api';

interface NavSubItem {
  id: string;
  name: string;
}

interface NavCategory {
  id: string;
  title: string;
  icon: React.ElementType;
  items: NavSubItem[];
}

const navCategories: NavCategory[] = [
  {
    id: 'platform_owner',
    title: 'Platform Owner & Command Centre',
    icon: ShieldCheck,
    items: [
      { id: 'command_centre', name: 'Command Centre' },
      { id: 'executive_overview', name: 'Executive Overview' },
      { id: 'enterprise_intelligence', name: 'Enterprise Intelligence' },
      { id: 'global_activity', name: 'Global Platform Activity' },
      { id: 'executive_reports', name: 'Executive Reports' }
    ]
  },
  {
    id: 'institutional_governance',
    title: 'Institutional Governance',
    icon: School,
    items: [
      { id: 'school_command_centre', name: 'School Command Centre' },
      { id: 'district_governance', name: 'District Governance' },
      { id: 'schools_institutions', name: 'Schools & Institutions' },
      { id: 'institutional_onboarding', name: 'Institutional Onboarding' },
      { id: 'principals_administrators', name: 'Principals & Administrators' }
    ]
  },
  {
    id: 'departmental_governance',
    title: 'Departmental Governance',
    icon: Building2,
    items: [
      { id: 'dept_overview', name: 'Department Overview' },
      { id: 'platform_administration', name: 'Platform Administration' },
      { id: 'school_management', name: 'School Management' },
      { id: 'academic_management', name: 'Academic Management' },
      { id: 'teacher_studio', name: 'Teacher Studio' },
      { id: 'learner_universe', name: 'Learner Universe' },
      { id: 'parent_connect', name: 'Parent Connect' },
      { id: 'learning_intelligence', name: 'Learning Intelligence' },
      { id: 'assessment_examination', name: 'Assessment & Examination' },
      { id: 'competitions_achievement', name: 'Competitions & Achievement' },
      { id: 'communication_notifications', name: 'Communication & Notifications' },
      { id: 'analytics_governance', name: 'Analytics & Governance' },
      { id: 'digital_library_operations', name: 'Digital Library Operations' }
    ]
  },
  {
    id: 'identity_governance',
    title: 'Identity & Account Governance',
    icon: Users,
    items: [
      { id: 'user_directory', name: 'User Directory' },
      { id: 'learners', name: 'Learners' },
      { id: 'teachers', name: 'Teachers' },
      { id: 'tutors', name: 'Tutors' },
      { id: 'parents_guardians', name: 'Parents & Guardians' },
      { id: 'principals', name: 'Principals' },
      { id: 'district_administrators', name: 'District Administrators' },
      { id: 'roles_permissions', name: 'Roles & Permissions' },
      { id: 'account_verification', name: 'Account Verification' },
      { id: 'suspensions_restrictions', name: 'Suspensions & Restrictions' }
    ]
  },
  {
    id: 'ai_control_centre',
    title: 'AI & API Control Centre',
    icon: Cpu,
    items: [
      { id: 'ai_overview', name: 'AI Overview' },
      { id: 'ai_provider_management', name: 'AI Provider Management' },
      { id: 'model_configuration', name: 'Model Configuration' },
      { id: 'ralph_melisa_ai_tutors', name: 'Ralph & Melisa AI Tutors' },
      { id: 'rafiki_language_companion', name: 'Rafiki Language Companion' },
      { id: 'question_memo_ai', name: 'Question & Memorandum AI' },
      { id: 'ai_live_class_notes', name: 'AI Live Class Notes' },
      { id: 'photo_solver_ocr', name: 'Photo Solver & OCR' },
      { id: 'voice_ai_services', name: 'Voice AI & Speech Services' },
      { id: 'api_management', name: 'API Management' },
      { id: 'ai_usage_expenditure', name: 'AI Usage & Expenditure' },
      { id: 'ai_budgets_alerts', name: 'AI Budgets & Alerts' }
    ]
  },
  {
    id: 'financial_governance',
    title: 'Financial Governance',
    icon: DollarSign,
    items: [
      { id: 'financial_overview', name: 'Financial Overview' },
      { id: 'subscription_management', name: 'Subscription Management' },
      { id: 'plans_pricing', name: 'Plans & Pricing' },
      { id: 'addons_allowances', name: 'Add-ons & Allowances' },
      { id: 'shopping_cart_checkout', name: 'Shopping Cart & Checkout' },
      { id: 'digital_library_licences', name: 'Digital Library Licences' },
      { id: 'payment_providers', name: 'Payment Providers' },
      { id: 'collections_settlements', name: 'Collections & Settlements' },
      { id: 'vat_tax_governance', name: 'VAT & Tax Governance' },
      { id: 'refunds_cancellations', name: 'Refunds & Cancellations' },
      { id: 'tutor_wallets_compensation', name: 'Tutor Wallets & Compensation' },
      { id: 'publisher_royalties', name: 'Publisher Royalties' },
      { id: 'operating_expenses', name: 'Operating Expenses' },
      { id: 'profitability_margins', name: 'Profitability & Margins' }
    ]
  },
  {
    id: 'security_audit_trail',
    title: 'Security & Audit Trail',
    icon: Lock,
    items: [
      { id: 'security_overview', name: 'Security Overview' },
      { id: 'authentication_activity', name: 'Authentication Activity' },
      { id: 'access_permission_audits', name: 'Access & Permission Audits' },
      { id: 'security_incidents', name: 'Security Incidents' },
      { id: 'privacy_popia_governance', name: 'Privacy & POPIA Governance' },
      { id: 'safeguarding_governance', name: 'Safeguarding Governance' },
      { id: 'api_security', name: 'API Security' },
      { id: 'administrative_action_logs', name: 'Administrative Action Logs' },
      { id: 'audit_records', name: 'Audit Records' }
    ]
  },
  {
    id: 'system_health_operations',
    title: 'System Health & Operations',
    icon: Server,
    items: [
      { id: 'infrastructure_overview', name: 'Infrastructure Overview' },
      { id: 'aspnet_core_backend', name: 'ASP.NET Core Backend' },
      { id: 'postgresql_database', name: 'PostgreSQL Database' },
      { id: 'python_ai_services', name: 'Python AI Services' },
      { id: 'livekit_sfu', name: 'LiveKit SFU' },
      { id: 'platform_nervous_system', name: 'Platform Nervous System' },
      { id: 'event_bus_outbox', name: 'Event Bus & Outbox' },
      { id: 'background_workers', name: 'Background Workers' },
      { id: 'storage_file_services', name: 'Storage & File Services' },
      { id: 'email_delivery_health', name: 'Email Delivery Health' },
      { id: 'backups_disaster_recovery', name: 'Backups & Disaster Recovery' },
      { id: 'railway_deployments', name: 'Railway Deployments' },
      { id: 'performance_reliability', name: 'Performance & Reliability' }
    ]
  },
  {
    id: 'academic_curriculum_governance',
    title: 'Academic & Curriculum Governance',
    icon: GraduationCap,
    items: [
      { id: 'curriculum_frameworks', name: 'Curriculum Frameworks' },
      { id: 'curriculum_coverage', name: 'Curriculum Coverage' },
      { id: 'subjects_learning_outcomes', name: 'Subjects & Learning Outcomes' },
      { id: 'academic_standards', name: 'Academic Standards' },
      { id: 'question_paper_governance', name: 'Question Paper Governance' },
      { id: 'examination_operations', name: 'Examination Operations' },
      { id: 'memorandum_governance', name: 'Memorandum Governance' },
      { id: 'mastery_evidence_ledger', name: 'Mastery & Evidence Ledger' },
      { id: 'academic_performance_intelligence', name: 'Academic Performance Intelligence' },
      { id: 'career_aps_governance', name: 'Career & APS Governance' }
    ]
  },
  {
    id: 'application_workspace_governance',
    title: 'Application & Workspace Governance',
    icon: Globe,
    items: [
      { id: 'web_application_overview', name: 'Web Application Overview' },
      { id: 'app_command_centre', name: 'Command Centre' },
      { id: 'app_school_command_centre', name: 'School Command Centre' },
      { id: 'app_teacher_studio', name: 'Teacher Studio' },
      { id: 'app_learner_universe', name: 'Learner Universe' },
      { id: 'app_parent_connect', name: 'Parent Connect' },
      { id: 'app_district_intelligence', name: 'District Intelligence' },
      { id: 'android_applications', name: 'Android Applications' },
      { id: 'release_version_management', name: 'Release & Version Management' },
      { id: 'feature_availability', name: 'Feature Availability' }
    ]
  },
  {
    id: 'live_learning_operations',
    title: 'Live Learning Operations',
    icon: Video,
    items: [
      { id: 'live_classroom_overview', name: 'Live Classroom Overview' },
      { id: 'active_classrooms', name: 'Active Classrooms' },
      { id: 'livekit_operations', name: 'LiveKit Operations' },
      { id: 'tutor_operations', name: 'Tutor Operations' },
      { id: 'attendance_monitoring', name: 'Attendance Monitoring' },
      { id: 'classroom_intelligence', name: 'Classroom Intelligence' },
      { id: 'live_class_notes', name: 'Live Class Notes' },
      { id: 'session_incident_management', name: 'Session Incident Management' }
    ]
  },
  {
    id: 'digital_library_governance',
    title: 'Digital Library Governance',
    icon: BookMarked,
    items: [
      { id: 'library_overview', name: 'Library Overview' },
      { id: 'book_catalogue', name: 'Book Catalogue' },
      { id: 'publisher_management', name: 'Publisher Management' },
      { id: 'licensing_rights', name: 'Licensing & Rights' },
      { id: 'book_entitlements', name: 'Book Entitlements' },
      { id: 'reader_operations', name: 'Reader Operations' },
      { id: 'reading_analytics', name: 'Reading Analytics' },
      { id: 'royalty_reconciliation', name: 'Royalty Reconciliation' },
      { id: 'library_ai_assistant', name: 'Library AI Assistant' }
    ]
  },
  {
    id: 'communication_governance',
    title: 'Communication Governance',
    icon: Bell,
    items: [
      { id: 'notification_centre', name: 'Notification Centre' },
      { id: 'transactional_email', name: 'Transactional Email' },
      { id: 'email_templates', name: 'Email Templates' },
      { id: 'sms_push_notifications', name: 'SMS & Push Notifications' },
      { id: 'delivery_monitoring', name: 'Delivery Monitoring' },
      { id: 'announcements', name: 'Announcements' },
      { id: 'communication_preferences', name: 'Communication Preferences' }
    ]
  },
  {
    id: 'system_configuration',
    title: 'System Configuration',
    icon: Settings,
    items: [
      { id: 'platform_settings', name: 'Platform Settings' },
      { id: 'feature_flags', name: 'Feature Flags' },
      { id: 'environment_configuration', name: 'Environment Configuration' },
      { id: 'service_configuration', name: 'Service Configuration' },
      { id: 'integration_management', name: 'Integration Management' },
      { id: 'scheduled_jobs', name: 'Scheduled Jobs' },
      { id: 'maintenance_controls', name: 'Maintenance Controls' }
    ]
  },
  {
    id: 'commercial_launch_gate',
    title: 'Commercial Launch Gate',
    icon: AlertTriangle,
    items: [
      { id: 'launch_gate_overview', name: 'Launch Gate Overview' },
      { id: 'launch_requirements', name: 'Launch Requirements' },
      { id: 'payment_provider_verification', name: 'Payment Provider Verification' },
      { id: 'recurring_payment_tests', name: 'Recurring Payment Tests' },
      { id: 'refund_reconciliation_tests', name: 'Refund & Reconciliation Tests' },
      { id: 'tutor_payout_readiness', name: 'Tutor Payout Readiness' },
      { id: 'security_privacy_approval', name: 'Security & Privacy Approval' },
      { id: 'backup_recovery_approval', name: 'Backup & Recovery Approval' },
      { id: 'final_owner_approval', name: 'Final Owner Approval' }
    ]
  },
  {
    id: 'reports_executive_decisions',
    title: 'Reports & Executive Decisions',
    icon: FileText,
    items: [
      { id: 'exec_reports', name: 'Executive Reports' },
      { id: 'department_reports', name: 'Department Reports' },
      { id: 'institutional_reports', name: 'Institutional Reports' },
      { id: 'financial_reports', name: 'Financial Reports' },
      { id: 'ai_cost_reports', name: 'AI Cost Reports' },
      { id: 'security_reports', name: 'Security Reports' },
      { id: 'operational_reports', name: 'Operational Reports' },
      { id: 'pending_approvals', name: 'Pending Approvals' },
      { id: 'executive_decision_register', name: 'Executive Decision Register' }
    ]
  },
  {
    id: 'owner_account_support',
    title: 'Owner Account & Support',
    icon: HelpCircle,
    items: [
      { id: 'owner_profile', name: 'Owner Profile' },
      { id: 'owner_security_settings', name: 'Security Settings' },
      { id: 'support_help', name: 'Support & Help' },
      { id: 'sign_out', name: 'Sign Out' }
    ]
  }
];

interface LaunchReq {
  key: string;
  title: string;
  signedOff: boolean;
  signedOffBy?: string;
  timestamp?: string;
}

interface SubsystemHealth {
  serviceName: string;
  status: string;
  latencyMs: number;
  details: string;
}

interface EnterpriseOverview {
  asOfUtc: string;
  totalUsers: number;
  activeUsers: number;
  activeInstitutions: number;
  liveClassrooms: number;
  aiRequestsLast30Days: number;
  failedAiRequestsLast30Days: number;
  aiSpendZarLast30Days: number;
  outboxBacklog: number;
  deadLetteredEvents: number;
  databaseStatus: string;
  databaseQueryLatencyMs: number;
  commercialSwitches: {
    subscriptionPaymentActivation: boolean;
    recurringBillingActivation: boolean;
    addOnPurchaseActivation: boolean;
    tutorPayoutActivation: boolean;
    bankTransferActivation: boolean;
  };
}

interface AuditLogEntry {
  auditId: string;
  actorId: string;
  targetUserId?: string | null;
  action: string;
  result: string;
  module: string;
  details: string;
  resourceType?: string | null;
  resourceId?: string | null;
  correlationId: string;
  timestamp: string;
}

const formatNumber = (value: number) => new Intl.NumberFormat('en-ZA').format(value);
const formatZar = (value: number) => new Intl.NumberFormat('en-ZA', {
  style: 'currency',
  currency: 'ZAR'
}).format(value);

export default function SuperAdminDashboard() {
  const { activeSubId, activeItemName } = useOutletContext<{ activeSubId: string, activeItemName: string }>();

  // Backend-reported state; the server marks unimplemented dependency checks as unverified.
  const [preflightRunning, setPreflightRunning] = useState<boolean>(false);
  const [preflightChecks, setPreflightChecks] = useState<SubsystemHealth[]>([]);
  const [launchRequirements, setLaunchRequirements] = useState<LaunchReq[]>([]);
  const [launchGateStatus, setLaunchGateStatus] = useState<string>('UNKNOWN');
  const [telemetryError, setTelemetryError] = useState<string | null>(null);
  const [overview, setOverview] = useState<EnterpriseOverview | null>(null);
  const [auditEntries, setAuditEntries] = useState<AuditLogEntry[]>([]);
  const [auditLoading, setAuditLoading] = useState<boolean>(false);
  const [auditError, setAuditError] = useState<string | null>(null);


  // Fetch initial data from backend endpoints on mount
  useEffect(() => {
    fetchHealthAndLaunchGate();
  }, []);

  const fetchHealthAndLaunchGate = async () => {
    setTelemetryError(null);
    const getJson = async (path: string) => {
      const response = await apiFetch(apiUrl(path));
      if (!response.ok) {
        throw new Error(`Request to ${path} failed (${response.status}).`);
      }
      return response.json();
    };

    const [overviewResult, healthResult, gateResult] = await Promise.allSettled([
      getJson('/api/v1/admin/overview'),
      getJson('/api/v1/admin/health'),
      getJson('/api/v1/admin/launch-gate')
    ]);
    const errors: string[] = [];

    if (overviewResult.status === 'fulfilled') {
      setOverview(overviewResult.value as EnterpriseOverview);
    } else {
      setOverview(null);
      errors.push(overviewResult.reason instanceof Error ? overviewResult.reason.message : 'Overview data is unavailable.');
    }
    if (healthResult.status === 'fulfilled') {
      setPreflightChecks(healthResult.value.subsystems || []);
    } else {
      setPreflightChecks([]);
      errors.push(healthResult.reason instanceof Error ? healthResult.reason.message : 'Health telemetry is unavailable.');
    }
    if (gateResult.status === 'fulfilled') {
      setLaunchRequirements(gateResult.value.requirements || []);
      setLaunchGateStatus(gateResult.value.status || 'UNKNOWN');
    } else {
      setLaunchRequirements([]);
      setLaunchGateStatus('UNKNOWN');
      errors.push(gateResult.reason instanceof Error ? gateResult.reason.message : 'Launch-gate status is unavailable.');
    }

    if (errors.length > 0) {
      const message = errors.join(' ');
      console.error('Failed to load admin telemetry.', message);
      setTelemetryError(message);
      toast.error(message);
    }
  };

  useEffect(() => {
    if (activeSubId !== 'audit_records' && activeSubId !== 'administrative_action_logs') {
      return;
    }

    let cancelled = false;
    const loadAuditLogs = async () => {
      setAuditLoading(true);
      setAuditError(null);
      try {
        const response = await apiFetch(apiUrl('/api/v1/admin/audit-logs?limit=50'));
        if (!response.ok) {
          throw new Error(`Audit-log request failed (${response.status}).`);
        }
        const records = await response.json() as AuditLogEntry[];
        if (!cancelled) {
          setAuditEntries(records);
        }
      } catch (err) {
        const message = err instanceof Error ? err.message : 'Audit records are unavailable.';
        if (!cancelled) {
          setAuditEntries([]);
          setAuditError(message);
          toast.error(message);
        }
      } finally {
        if (!cancelled) {
          setAuditLoading(false);
        }
      }
    };

    void loadAuditLogs();
    return () => {
      cancelled = true;
    };
  }, [activeSubId]);

  const handleRunPreflight = async () => {
    setPreflightRunning(true);
    toast.info('Checking the backend readiness diagnostics endpoint...');
    try {
      const res = await apiFetch(apiUrl('/api/v1/admin/preflight'), { method: 'POST' });
      if (res.ok) {
        const data = await res.json();
        setPreflightChecks(data.checks || []);
        if (data.success) {
          toast.success('All reported pre-flight checks passed.');
        } else {
          toast.error('Production dependencies remain unverified; the launch gate stays blocked.');
        }
      } else {
        toast.error('Pre-flight diagnostics returned error status from backend.');
      }
    } catch (err) {
      toast.error(err instanceof Error ? err.message : 'Pre-flight diagnostics failed.');
    } finally {
      setPreflightRunning(false);
    }
  };

  const isLaunchGateSection = activeSubId.includes('launch_gate') || activeSubId.includes('launch_req') || activeSubId.includes('payment_provider') || activeSubId.includes('recurring') || activeSubId.includes('refund') || activeSubId.includes('tutor_payout') || activeSubId.includes('security_privacy') || activeSubId.includes('backup_recovery') || activeSubId.includes('final_owner');

  return (
<>
<div className="max-w-7xl mx-auto space-y-6 pb-12">
            {/* KPI Cards Row */}
            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-5">
              <Card className="border-l-4 border-l-[#44208C] bg-white shadow-xs">
                <CardHeader className="pb-2">
                  <CardDescription className="flex items-center justify-between text-xs font-semibold uppercase tracking-wider text-slate-500">
                    Total Registered Users
                    <Users className="h-4 w-4 text-[#44208C]" />
                  </CardDescription>
                  <CardTitle className="text-3xl font-extrabold text-[#11152B]">
                    {overview ? formatNumber(overview.totalUsers) : '—'}
                  </CardTitle>
                </CardHeader>
                <CardContent className="text-xs text-slate-600">
                  {overview
                    ? `${formatNumber(overview.activeUsers)} active accounts`
                    : telemetryError || 'Loading authoritative user counts…'}
                </CardContent>
              </Card>

              <Card className="border-l-4 border-l-[#C9A34E] bg-white shadow-xs">
                <CardHeader className="pb-2">
                  <CardDescription className="flex items-center justify-between text-xs font-semibold uppercase tracking-wider text-slate-500">
                    Active Institutions
                    <School className="h-4 w-4 text-[#C9A34E]" />
                  </CardDescription>
                  <CardTitle className="text-3xl font-extrabold text-[#11152B]">
                    {overview ? formatNumber(overview.activeInstitutions) : '—'}
                  </CardTitle>
                </CardHeader>
                <CardContent className="text-xs text-slate-600">
                  {overview
                    ? `Active organisations: ${formatNumber(overview.activeInstitutions)}`
                    : telemetryError || 'Loading authoritative institution counts…'}
                </CardContent>
              </Card>

              <Card className="border-l-4 border-l-emerald-600 bg-white shadow-xs">
                <CardHeader className="pb-2">
                  <CardDescription className="flex items-center justify-between text-xs font-semibold uppercase tracking-wider text-slate-500">
                    Live Classrooms
                    <Video className="h-4 w-4 text-emerald-600" />
                  </CardDescription>
                  <CardTitle className="text-3xl font-extrabold text-[#11152B]">
                    {overview ? formatNumber(overview.liveClassrooms) : '—'}
                  </CardTitle>
                </CardHeader>
                <CardContent className="text-xs text-slate-600">
                  {overview
                    ? `Database status: ${overview.databaseStatus} · ${overview.databaseQueryLatencyMs} ms`
                    : telemetryError || 'Loading classroom and database telemetry…'}
                </CardContent>
              </Card>

              <Card className="border-l-4 border-l-purple-600 bg-white shadow-xs">
                <CardHeader className="pb-2">
                  <CardDescription className="flex items-center justify-between text-xs font-semibold uppercase tracking-wider text-slate-500">
                    AI Expenditure · 30d
                    <Cpu className="h-4 w-4 text-purple-600" />
                  </CardDescription>
                  <CardTitle className="text-3xl font-extrabold text-[#11152B]">
                    {overview ? formatZar(overview.aiSpendZarLast30Days) : '—'}
                  </CardTitle>
                </CardHeader>
                <CardContent className="text-xs text-slate-600">
                  {overview
                    ? `Last 30 days · ${formatNumber(overview.aiRequestsLast30Days)} requests`
                    : telemetryError || 'Loading recorded AI usage…'}
                </CardContent>
              </Card>
            </div>

            {(activeSubId === 'command_centre' || activeSubId === 'executive_overview') && overview && (
              <Card className="bg-white">
                <CardHeader className="flex flex-row items-start justify-between gap-4">
                  <div>
                    <CardTitle className="text-lg font-bold text-[#11152B]">Authoritative Platform Snapshot</CardTitle>
                    <CardDescription>
                      Database-backed counts and recorded usage as of {new Date(overview.asOfUtc).toLocaleString()}.
                    </CardDescription>
                  </div>
                  <Button size="sm" variant="outline" onClick={() => void fetchHealthAndLaunchGate()}>
                    <RefreshCw className="mr-2 h-4 w-4" />
                    Refresh
                  </Button>
                </CardHeader>
                <CardContent className="grid grid-cols-1 gap-3 text-sm sm:grid-cols-2 lg:grid-cols-4">
                  <div className="rounded-lg border p-3">
                    <div className="text-xs text-slate-500">Registered users</div>
                    <div className="font-semibold">{formatNumber(overview.totalUsers)}</div>
                  </div>
                  <div className="rounded-lg border p-3">
                    <div className="text-xs text-slate-500">Currently live classrooms</div>
                    <div className="font-semibold">{formatNumber(overview.liveClassrooms)}</div>
                  </div>
                  <div className="rounded-lg border p-3">
                    <div className="text-xs text-slate-500">AI spend · last 30 days</div>
                    <div className="font-semibold">{formatZar(overview.aiSpendZarLast30Days)}</div>
                  </div>
                  <div className="rounded-lg border p-3">
                    <div className="text-xs text-slate-500">Failed AI requests · last 30 days</div>
                    <div className="font-semibold">{formatNumber(overview.failedAiRequestsLast30Days)}</div>
                  </div>
                  <div className="rounded-lg border p-3">
                    <div className="text-xs text-slate-500">Platform event backlog</div>
                    <div className="font-semibold">{formatNumber(overview.outboxBacklog)}</div>
                  </div>
                  <div className="rounded-lg border p-3">
                    <div className="text-xs text-slate-500">Dead-lettered events</div>
                    <div className="font-semibold">{formatNumber(overview.deadLetteredEvents)}</div>
                  </div>
                  <div className="rounded-lg border p-3 sm:col-span-2">
                    <div className="text-xs text-slate-500">Commercial activation switches</div>
                    <div className="mt-1 flex flex-wrap gap-x-3 gap-y-1 text-xs">
                      {Object.entries(overview.commercialSwitches).map(([name, enabled]) => (
                        <span key={name} className={enabled ? 'text-red-700' : 'text-emerald-700'}>
                          {name}: {enabled ? 'ON' : 'OFF'}
                        </span>
                      ))}
                    </div>
                  </div>
                </CardContent>
              </Card>
            )}

            {/* Dynamic Active Workspace View */}
            <div className="space-y-6">
              {isLaunchGateSection ? (
                <div className="space-y-6">
                  <Card className="bg-white border-amber-200">
                    <CardHeader>
                      <CardTitle className="text-lg font-bold text-[#11152B] flex items-center justify-between">
                        <span className="flex items-center gap-2">
                          <AlertTriangle className="h-5 w-5 text-amber-600" />
                          Commercial Launch Gate & Pre-Flight Verification Console
                        </span>
                        <Button
                          size="sm"
                          disabled={preflightRunning}
                          onClick={handleRunPreflight}
                          className="bg-[#44208C] text-white hover:bg-[#33186B]"
                        >
                          {preflightRunning ? 'Running Pre-Flight...' : 'Run Pre-Flight Diagnostics'}
                        </Button>
                      </CardTitle>
                      <CardDescription className="text-xs text-slate-500">
                        Server-reported commercial safety status. External dependency readiness is not yet verified.
                      </CardDescription>
                    </CardHeader>
                    <CardContent className="space-y-4 text-xs">
                      <div className="p-4 bg-amber-50 border border-amber-200 rounded-xl space-y-2">
                        <div className="font-bold text-amber-900 text-sm">Launch Gate Status: {launchGateStatus}</div>
                        <p className="text-amber-800">
                        Payment operations remain blocked. Launch approvals and durable transaction processing are not configured.
                        </p>
                      </div>

                      {preflightChecks.length > 0 && (
                        <div className="space-y-2 pt-2">
                          <div className="font-bold text-[#11152B] text-sm">Backend-Reported Dependency Checks</div>
                          <div className="grid grid-cols-1 md:grid-cols-5 gap-3">
                            {preflightChecks.map((chk, idx) => (
                              <div key={idx} className={`p-3 border rounded-xl space-y-1 ${chk.status === 'HEALTHY' ? 'bg-emerald-50 border-emerald-200' : 'bg-amber-50 border-amber-200'}`}>
                                <div className={`font-bold text-[11px] truncate ${chk.status === 'HEALTHY' ? 'text-emerald-900' : 'text-amber-900'}`}>{chk.serviceName}: {chk.status}</div>
                                {chk.latencyMs > 0 && <div className="text-slate-700 font-mono text-[10px]">Latency: {chk.latencyMs}ms</div>}
                                <div className="text-[10px] text-slate-600">{chk.details}</div>
                              </div>
                            ))}
                          </div>
                        </div>
                      )}

                      <div className="space-y-2 pt-2">
                        <div className="font-bold text-[#11152B] text-sm">Launch Requirements (read-only)</div>
                        <p className="text-xs text-slate-500">Sign-off is disabled until approvals are stored in a durable audit workflow.</p>
                        <div className="grid grid-cols-1 md:grid-cols-2 gap-3">
                          {launchRequirements.map(req => (
                            <div key={req.key} className="p-3 border rounded-xl bg-slate-50 flex items-center justify-between">
                              <div className="space-y-0.5">
                                <span className="font-semibold text-slate-800">{req.title}</span>
                                {req.signedOff && (
                                  <div className="text-[10px] text-emerald-600">
                                    Signed off by {req.signedOffBy || 'Platform Owner'} at {req.timestamp?.substring(0, 19) || 'Just now'}
                                  </div>
                                )}
                              </div>
                              <Button
                                size="sm"
                                variant={req.signedOff ? 'default' : 'outline'}
                                disabled
                                className={req.signedOff ? 'bg-emerald-600 text-white text-xs' : 'text-xs'}
                              >
                                {req.signedOff ? 'Recorded' : 'Unavailable'}
                              </Button>
                            </div>
                          ))}
                        </div>
                      </div>
                    </CardContent>
                  </Card>
                </div>
              ) : activeSubId === 'system_health_operations' || activeSubId === 'infrastructure_overview' || activeSubId === 'aspnet_core_backend' || activeSubId === 'postgresql_database' || activeSubId === 'python_ai_services' || activeSubId === 'livekit_sfu' ? (
                <Card className="bg-white">
                  <CardHeader>
                    <CardTitle className="text-lg font-bold text-[#11152B] flex items-center gap-2">
                      <ShieldCheck className="h-5 w-5 text-emerald-600" />
                      System Health & Operational Telemetry
                    </CardTitle>
                    <CardDescription className="text-xs text-slate-500">
                      Backend-reported status. Dependency checks marked NOT_VERIFIED are not live health results.
                    </CardDescription>
                  </CardHeader>
                  <CardContent className="space-y-3 text-xs">
                    {preflightChecks.length === 0 ? (
                      <p className="text-slate-500 italic">
                        {telemetryError
                          ? `System telemetry unavailable: ${telemetryError}`
                          : 'Fetching live subsystem telemetry from backend...'}
                      </p>
                    ) : (
                      preflightChecks.map((chk, idx) => (
                        <div key={idx} className={`p-3 border rounded-xl flex items-center justify-between ${chk.status === 'HEALTHY' ? 'bg-emerald-50 border-emerald-200' : 'bg-amber-50 border-amber-200'}`}>
                          <div>
                            <span className={`font-semibold ${chk.status === 'HEALTHY' ? 'text-emerald-900' : 'text-amber-900'}`}>{chk.serviceName}</span>
                            <div className="text-[10px] text-slate-600">{chk.details}</div>
                          </div>
                          <Badge className={`${chk.status === 'HEALTHY' ? 'bg-emerald-600' : 'bg-amber-600'} text-white font-mono`}>
                            {chk.status}{chk.latencyMs > 0 ? ` (${chk.latencyMs}ms)` : ''}
                          </Badge>
                        </div>
                      ))
                    )}
                  </CardContent>
                </Card>
              ) : activeSubId === 'audit_records' || activeSubId === 'administrative_action_logs' ? (
                <Card className="bg-white">
                  <CardHeader>
                    <CardTitle className="text-lg font-bold text-[#11152B] flex items-center gap-2">
                      <FileText className="h-5 w-5 text-[#44208C]" />
                      Durable Administrative Audit Trail
                    </CardTitle>
                    <CardDescription className="text-xs text-slate-500">
                      Recent security events recorded by the backend. Payloads and credentials are not exposed.
                    </CardDescription>
                  </CardHeader>
                  <CardContent>
                    <ScrollArea className="h-96">
                      {auditLoading ? (
                        <p className="text-xs text-slate-500">Loading durable audit records…</p>
                      ) : auditError ? (
                        <p className="text-xs text-amber-700">Audit records unavailable: {auditError}</p>
                      ) : auditEntries.length === 0 ? (
                        <p className="text-xs text-slate-500">No audit events have been recorded.</p>
                      ) : (
                        <div className="space-y-2 text-xs">
                          {auditEntries.map(entry => (
                            <div key={entry.auditId} className="rounded-lg border p-3">
                              <div className="flex flex-wrap items-center justify-between gap-2">
                                <span className="font-semibold text-slate-900">{entry.action}</span>
                                <Badge variant="outline">{entry.result}</Badge>
                              </div>
                              <div className="mt-1 text-slate-600">
                                Actor {entry.actorId || 'unknown'}
                                {entry.targetUserId ? ` · Target ${entry.targetUserId}` : ''}
                                {entry.resourceType ? ` · ${entry.resourceType}: ${entry.resourceId || ''}` : ''}
                              </div>
                              {entry.details && <div className="mt-1 text-slate-700">{entry.details}</div>}
                              <div className="mt-1 text-[10px] text-slate-500">
                                {entry.module} · {new Date(entry.timestamp).toLocaleString()} · Correlation {entry.correlationId}
                              </div>
                            </div>
                          ))}
                        </div>
                      )}
                    </ScrollArea>
                  </CardContent>
                </Card>
              ) : activeSubId === 'command_centre' || activeSubId === 'executive_overview' ? (
                <Card className="bg-white">
                  <CardHeader>
                    <CardTitle className="text-lg font-bold text-[#11152B] flex items-center gap-2">
                      <ShieldCheck className="h-5 w-5 text-[#44208C]" />
                      Platform Owner Command Centre
                    </CardTitle>
                    <CardDescription>
                      Operational counts are loaded from Lamp records. Green or healthy states are shown only when supported by live backend data.
                    </CardDescription>
                  </CardHeader>
                  <CardContent className="space-y-5">
                    <div className="grid grid-cols-1 gap-3 sm:grid-cols-2 lg:grid-cols-4">
                      <div className="rounded-lg border p-3">
                        <div className="text-xs text-slate-500">Database</div>
                        <div className="font-semibold">{overview?.databaseStatus ?? 'UNAVAILABLE'}</div>
                        {overview && <div className="text-xs text-slate-500">{overview.databaseQueryLatencyMs} ms query time</div>}
                      </div>
                      <div className="rounded-lg border p-3">
                        <div className="text-xs text-slate-500">Active accounts</div>
                        <div className="font-semibold">{overview ? overview.activeUsers.toLocaleString('en-ZA') : '—'}</div>
                      </div>
                      <div className="rounded-lg border p-3">
                        <div className="text-xs text-slate-500">Platform event backlog</div>
                        <div className="font-semibold">{overview ? overview.outboxBacklog.toLocaleString('en-ZA') : '—'}</div>
                      </div>
                      <div className="rounded-lg border p-3">
                        <div className="text-xs text-slate-500">Commercial launch gate</div>
                        <div className="font-semibold">{launchGateStatus}</div>
                      </div>
                    </div>
                    {telemetryError && (
                      <p role="alert" className="text-sm text-amber-800">Some live telemetry is unavailable: {telemetryError}</p>
                    )}
                    <div>
                      <h3 className="mb-2 font-semibold text-[#11152B]">Connected control surfaces</h3>
                      <div className="flex flex-wrap gap-2">
                        <Button asChild variant="outline"><Link to="/admin/library/overview">Library governance</Link></Button>
                        <Button asChild variant="outline"><Link to="/admin/library/catalogue">Catalogue review</Link></Button>
                        <Button asChild variant="outline"><Link to="/admin/identity/users">User directory</Link></Button>
                        <Button asChild variant="outline"><Link to="/admin/security/audit-records">Audit records</Link></Button>
                        <Button asChild variant="outline"><Link to="/admin/launch-gate/overview">Launch gate</Link></Button>
                      </div>
                    </div>
                  </CardContent>
                </Card>
              ) : (
                <Card className="bg-white">
                  <CardHeader>
                    <CardTitle className="text-lg font-bold text-[#11152B]">{activeItemName}</CardTitle>
                    <CardDescription>
                      No authoritative API workflow is connected to this administration module, so it is not displaying sample records or offering simulated actions.
                    </CardDescription>
                  </CardHeader>
                  <CardContent className="flex flex-wrap gap-2">
                    <Button asChild variant="outline"><Link to="/admin/library/overview">Open library governance</Link></Button>
                    <Button asChild variant="outline"><Link to="/admin/security/audit-records">Open audit records</Link></Button>
                  </CardContent>
                </Card>
              )}
            </div>
          </div>

</>
);
}
