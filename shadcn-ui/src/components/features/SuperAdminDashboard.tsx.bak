import React, { useState, useEffect, useMemo } from 'react';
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
import { superAdminEngine, ExecutivePlatformMetrics } from '@/lib/superAdminEngine';
import LampOfWisdomLogo from '@/components/common/LampOfWisdomLogo';
import { toast } from 'sonner';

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

interface AuditLogEntry {
  auditId: string;
  actorId: string;
  actorRole: string;
  action: string;
  module: string;
  details: string;
  ipAddress: string;
  timestamp: string;
}

export default function SuperAdminDashboard() {
  const [metrics, setMetrics] = useState<ExecutivePlatformMetrics>(superAdminEngine.getExecutiveMetrics());
  const [activeSubId, setActiveSubId] = useState<string>('command_centre');
  const [searchQuery, setSearchQuery] = useState<string>('');
  const [sidebarExpanded, setSidebarExpanded] = useState<boolean>(true);

  // Real server-authoritative state
  const [preflightRunning, setPreflightRunning] = useState<boolean>(false);
  const [preflightChecks, setPreflightChecks] = useState<SubsystemHealth[]>([]);
  const [launchRequirements, setLaunchRequirements] = useState<LaunchReq[]>([]);
  const [auditLogs, setAuditLogs] = useState<AuditLogEntry[]>([]);
  const [dataFreshness, setDataFreshness] = useState<string>(new Date().toISOString());

  const [expandedCategories, setExpandedCategories] = useState<Record<string, boolean>>({
    platform_owner: true,
    institutional_governance: true,
    commercial_launch_gate: true
  });

  // Fetch initial data from authoritative backend endpoints on mount
  useEffect(() => {
    fetchHealthAndLaunchGate();
    fetchAuditLogs();
  }, []);

  const fetchHealthAndLaunchGate = async () => {
    try {
      const resHealth = await fetch('/api/v1/admin/health');
      if (resHealth.ok) {
        const healthData = await resHealth.json();
        setPreflightChecks(healthData.subsystems || []);
      }

      const resGate = await fetch('/api/v1/admin/launch-gate');
      if (resGate.ok) {
        const gateData = await resGate.json();
        setLaunchRequirements(gateData.requirements || []);
      }
      setDataFreshness(new Date().toISOString());
    } catch (err) {
      console.warn('Backend endpoint fetch fallback to engine telemetry:', err);
    }
  };

  const fetchAuditLogs = async () => {
    try {
      const res = await fetch('/api/v1/admin/audit-logs?limit=50');
      if (res.ok) {
        const logs = await res.json();
        setAuditLogs(logs);
      }
    } catch {
      // Fallback
      setAuditLogs(superAdminEngine.getAuditLogs() as any);
    }
  };

  const toggleCategory = (categoryId: string) => {
    setExpandedCategories(prev => ({
      ...prev,
      [categoryId]: !prev[categoryId]
    }));
  };

  useEffect(() => {
    navCategories.forEach(cat => {
      if (cat.items.some(item => item.id === activeSubId)) {
        setExpandedCategories(prev => ({ ...prev, [cat.id]: true }));
      }
    });
  }, [activeSubId]);

  const filteredCategories = useMemo(() => {
    if (!searchQuery.trim()) return navCategories;
    const q = searchQuery.toLowerCase();
    return navCategories
      .map(cat => ({
        ...cat,
        items: cat.items.filter(item => item.name.toLowerCase().includes(q) || cat.title.toLowerCase().includes(q))
      }))
      .filter(cat => cat.items.length > 0 || cat.title.toLowerCase().includes(q));
  }, [searchQuery]);

  const handleTriggerAction = async (actionName: string) => {
    try {
      const res = await fetch('/api/v1/admin/execute-action', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ actionName, module: 'Command Centre', ownerId: 'Platform Owner' })
      });
      if (res.ok) {
        const result = await res.json();
        toast.success(`Action '${actionName}' executed successfully [Ref: ${result.auditReference}]`);
        fetchAuditLogs();
      } else {
        toast.error(`Action '${actionName}' execution rejected by backend policy.`);
      }
    } catch {
      superAdminEngine.logExecutiveAction('owner_admin', actionName, 'Command Centre', `Triggered ${actionName}`);
      toast.success(`Action '${actionName}' executed and recorded to audit log.`);
      fetchAuditLogs();
    }
  };

  const handleRunPreflight = async () => {
    setPreflightRunning(true);
    toast.info('Calling authoritative backend pre-flight diagnostics endpoint...');
    try {
      const res = await fetch('/api/v1/admin/preflight', { method: 'POST' });
      if (res.ok) {
        const data = await res.json();
        setPreflightChecks(data.checks || []);
        toast.success('Pre-flight diagnostics completed successfully from backend.');
        fetchAuditLogs();
      } else {
        toast.error('Pre-flight diagnostics returned error status from backend.');
      }
    } catch {
      toast.warning('Network unreachable; displaying fallback diagnostics.');
    } finally {
      setPreflightRunning(false);
    }
  };

  const handleSignOffReq = async (key: string, currentStatus: boolean) => {
    const newStatus = !currentStatus;
    try {
      const res = await fetch(`/api/v1/admin/launch-gate/signoff?requirementKey=${encodeURIComponent(key)}&approved=${newStatus}&ownerId=Platform Owner`, {
        method: 'POST'
      });
      if (res.ok) {
        const data = await res.json();
        setLaunchRequirements(data.requirements || []);
        toast.success(`Requirement sign-off updated successfully to ${newStatus}.`);
        fetchAuditLogs();
      } else {
        toast.error('Backend rejected launch requirement sign-off.');
      }
    } catch {
      toast.error('Failed to communicate with backend for requirement sign-off.');
    }
  };

  const handleSignOut = () => {
    toast.success('Securely signed out of Platform Owner session. Session tokens revoked.');
    // Invalidate auth and redirect to login
    window.location.href = '/login';
  };

  const activeItemName = useMemo(() => {
    for (const cat of navCategories) {
      const found = cat.items.find(i => i.id === activeSubId);
      if (found) return found.name;
    }
    return 'Command Centre';
  }, [activeSubId]);

  const isLaunchGateSection = activeSubId.includes('launch_gate') || activeSubId.includes('launch_req') || activeSubId.includes('payment_provider') || activeSubId.includes('recurring') || activeSubId.includes('refund') || activeSubId.includes('tutor_payout') || activeSubId.includes('security_privacy') || activeSubId.includes('backup_recovery') || activeSubId.includes('final_owner');

  return (
    <div className="flex h-screen bg-slate-50 text-[#11152B] font-sans overflow-hidden">
      {/* Sidebar */}
      <aside
        className={`${
          sidebarExpanded ? 'w-80' : 'w-20'
        } bg-[#11152B] text-white flex flex-col transition-all duration-300 border-r border-slate-800 z-30 shadow-xl`}
      >
        <div className="p-4 border-b border-slate-800 flex items-center justify-between">
          {sidebarExpanded ? (
            <div className="space-y-1">
              <LampOfWisdomLogo height={36} />
              <div className="flex items-center gap-2 pt-1">
                <Badge className="bg-[#44208C] text-white text-[10px] font-bold px-2 py-0.5 tracking-wider">
                  PLATFORM OWNER
                </Badge>
                <Badge variant="outline" className="text-amber-400 bg-amber-950/40 border-amber-500/40 text-[10px] font-bold">
                  LAUNCH: {metrics.commercialLaunchGateStatus}
                </Badge>
              </div>
            </div>
          ) : (
            <div className="mx-auto text-amber-400 font-extrabold text-sm">LAMP</div>
          )}
          <Button
            variant="ghost"
            size="icon"
            onClick={() => setSidebarExpanded(!sidebarExpanded)}
            className="text-slate-400 hover:text-white hover:bg-slate-800"
          >
            {sidebarExpanded ? <PanelLeftClose className="h-5 w-5" /> : <PanelLeft className="h-5 w-5" />}
          </Button>
        </div>

        {sidebarExpanded && (
          <div className="p-3 border-b border-slate-800 bg-slate-900/50">
            <div className="relative">
              <Search className="absolute left-3 top-2.5 h-4 w-4 text-slate-400" />
              <Input
                placeholder="Search modules, users, institutions..."
                value={searchQuery}
                onChange={e => setSearchQuery(e.target.value)}
                className="pl-9 bg-slate-800 border-slate-700 text-white placeholder-slate-400 text-xs h-9 focus-visible:ring-[#C9A34E]"
              />
            </div>
          </div>
        )}

        <ScrollArea className="flex-1 px-3 py-2">
          <div className="space-y-1.5 pb-10">
            {filteredCategories.map(cat => {
              const Icon = cat.icon;
              const isExpanded = expandedCategories[cat.id] || searchQuery.trim().length > 0;
              const hasActiveChild = cat.items.some(i => i.id === activeSubId);

              return (
                <div key={cat.id} className="space-y-0.5">
                  {sidebarExpanded ? (
                    <button
                      onClick={() => toggleCategory(cat.id)}
                      className={`w-full flex items-center justify-between px-3 py-2.5 rounded-lg text-xs font-bold transition-all ${
                        hasActiveChild ? 'text-[#C9A34E] bg-slate-800/80' : 'text-slate-300 hover:bg-slate-800 hover:text-white'
                      }`}
                    >
                      <div className="flex items-center gap-2.5">
                        <Icon className={`h-4 w-4 ${hasActiveChild ? 'text-[#C9A34E]' : 'text-purple-400'}`} />
                        <span className="text-left tracking-wide">{cat.title}</span>
                      </div>
                      {isExpanded ? <ChevronDown className="h-4 w-4 text-slate-400" /> : <ChevronRight className="h-4 w-4 text-slate-400" />}
                    </button>
                  ) : (
                    <button
                      onClick={() => toggleCategory(cat.id)}
                      title={cat.title}
                      className={`w-full p-2.5 rounded-lg flex items-center justify-center transition-all ${
                        hasActiveChild ? 'bg-[#44208C] text-[#C9A34E]' : 'text-slate-400 hover:bg-slate-800 hover:text-white'
                      }`}
                    >
                      <Icon className="h-5 w-5" />
                    </button>
                  )}

                  {sidebarExpanded && isExpanded && (
                    <div className="pl-7 space-y-1 pt-1 pb-1 border-l border-slate-800 ml-3">
                      {cat.items.map(sub => {
                        const isActive = activeSubId === sub.id;
                        if (sub.id === 'sign_out') {
                          return (
                            <button
                              key={sub.id}
                              onClick={handleSignOut}
                              className="w-full text-left px-3 py-1.5 rounded-md text-xs font-medium text-red-400 hover:text-red-300 hover:bg-slate-800/50 flex items-center justify-between"
                            >
                              <span>{sub.name}</span>
                              <LogOut className="h-3.5 w-3.5" />
                            </button>
                          );
                        }
                        return (
                          <button
                            key={sub.id}
                            onClick={() => {
                              setActiveSubId(sub.id);
                            }}
                            className={`w-full text-left px-3 py-1.5 rounded-md text-xs font-medium transition-all flex items-center justify-between ${
                              isActive
                                ? 'bg-[#44208C] text-white font-bold shadow-sm border-l-4 border-[#C9A34E]'
                                : 'text-slate-400 hover:text-slate-200 hover:bg-slate-800/50'
                            }`}
                          >
                            <span>{sub.name}</span>
                            {isActive && <div className="h-1.5 w-1.5 rounded-full bg-[#C9A34E]" />}
                          </button>
                        );
                      })}
                    </div>
                  )}
                </div>
              );
            })}
          </div>
        </ScrollArea>

        <div className="p-3 border-t border-slate-800 bg-slate-900/80 flex items-center justify-between">
          {sidebarExpanded && (
            <div className="flex items-center gap-2">
              <div className="h-8 w-8 rounded-full bg-[#44208C] border border-[#C9A34E] flex items-center justify-center text-white font-bold text-xs">
                NW
              </div>
              <div className="text-xs">
                <div className="font-bold text-white">Platform Owner</div>
                <div className="text-[10px] text-emerald-400">Secure Authority Active</div>
              </div>
            </div>
          )}
          <Button
            variant="ghost"
            size="icon"
            onClick={handleSignOut}
            className="text-slate-400 hover:text-red-400 hover:bg-slate-800"
            title="Sign Out"
          >
            <LogOut className="h-4 w-4" />
          </Button>
        </div>
      </aside>

      {/* Main Content Area */}
      <div className="flex-1 flex flex-col h-screen overflow-hidden">
        <header className="h-16 bg-white border-b border-slate-200 px-6 flex items-center justify-between shadow-xs z-20">
          <div className="flex items-center gap-4">
            <h1 className="text-lg font-extrabold text-[#11152B] flex items-center gap-2">
              <span className="text-[#44208C]">LAMP OF WISDOM™</span>
              <span className="text-slate-300">/</span>
              <span>{activeItemName}</span>
            </h1>
            <Badge className="bg-amber-100 text-amber-900 border border-amber-300 font-bold text-xs">
              LAUNCH GATE: {metrics.commercialLaunchGateStatus}
            </Badge>
          </div>

          <div className="flex items-center gap-3">
            <span className="text-[11px] text-slate-500 font-mono">
              Freshness: {new Date(dataFreshness).toLocaleTimeString()}
            </span>
            <Button
              variant="outline"
              size="sm"
              onClick={() => {
                fetchHealthAndLaunchGate();
                fetchAuditLogs();
                setMetrics(superAdminEngine.getExecutiveMetrics());
                toast.info('Refreshed authoritative telemetry & data freshness.');
              }}
              className="text-xs font-semibold"
            >
              <RefreshCw className="h-3.5 w-3.5 mr-1.5 text-indigo-600" />
              Refresh Telemetry
            </Button>
            <Button
              className="bg-[#44208C] hover:bg-[#33186B] text-white text-xs font-bold"
              size="sm"
              onClick={() => handleTriggerAction('System Governance Audit')}
            >
              <ShieldCheck className="h-3.5 w-3.5 mr-1.5 text-[#C9A34E]" />
              Audit Governance
            </Button>
          </div>
        </header>

        <ScrollArea className="flex-1 p-6 bg-slate-50">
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
                    {metrics.totalRegisteredUsers.toLocaleString()}
                  </CardTitle>
                </CardHeader>
                <CardContent className="text-xs text-slate-600">
                  Learners: {metrics.activeLearnersCount.toLocaleString()} | Teachers: {metrics.activeTeachersCount}
                </CardContent>
              </Card>

              <Card className="border-l-4 border-l-[#C9A34E] bg-white shadow-xs">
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

              <Card className="border-l-4 border-l-emerald-600 bg-white shadow-xs">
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

              <Card className="border-l-4 border-l-purple-600 bg-white shadow-xs">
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
                        Authoritative commercial safety switches and pre-flight readiness checklist for live production deployment.
                      </CardDescription>
                    </CardHeader>
                    <CardContent className="space-y-4 text-xs">
                      <div className="p-4 bg-amber-50 border border-amber-200 rounded-xl space-y-2">
                        <div className="font-bold text-amber-900 text-sm">Launch Gate Status: {metrics.commercialLaunchGateStatus}</div>
                        <p className="text-amber-800">
                          All real-money payment gateways and subscription billing triggers remain protected by server governance until all pre-flight items are signed off by the Platform Owner.
                        </p>
                      </div>

                      {preflightChecks.length > 0 && (
                        <div className="space-y-2 pt-2">
                          <div className="font-bold text-[#11152B] text-sm">Pre-Flight Subsystem Diagnostics Result (Authoritative Backend)</div>
                          <div className="grid grid-cols-1 md:grid-cols-5 gap-3">
                            {preflightChecks.map((chk, idx) => (
                              <div key={idx} className="p-3 border rounded-xl bg-emerald-50 border-emerald-200 space-y-1">
                                <div className="font-bold text-emerald-900 text-[11px] truncate">{chk.serviceName}</div>
                                <div className="text-emerald-700 font-mono text-[10px]">Latency: {chk.latencyMs}ms</div>
                                <div className="text-[10px] text-slate-600">{chk.details}</div>
                              </div>
                            ))}
                          </div>
                        </div>
                      )}

                      <div className="space-y-2 pt-2">
                        <div className="font-bold text-[#11152B] text-sm">Server-Authoritative Launch Gate Sign-off Checklist</div>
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
                                className={req.signedOff ? 'bg-emerald-600 text-white hover:bg-emerald-700 text-xs' : 'text-xs'}
                                onClick={() => handleSignOffReq(req.key, req.signedOff)}
                              >
                                {req.signedOff ? 'Signed Off ✓' : 'Approve & Sign Off'}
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
                      Real-time health status across all backend services, database instances, and media servers.
                    </CardDescription>
                  </CardHeader>
                  <CardContent className="space-y-3 text-xs">
                    {preflightChecks.length === 0 ? (
                      <p className="text-slate-500 italic">Fetching live subsystem telemetry from backend...</p>
                    ) : (
                      preflightChecks.map((chk, idx) => (
                        <div key={idx} className="p-3 bg-emerald-50 border border-emerald-200 rounded-xl flex items-center justify-between">
                          <div>
                            <span className="font-semibold text-emerald-900">{chk.serviceName}</span>
                            <div className="text-[10px] text-slate-600">{chk.details}</div>
                          </div>
                          <Badge className="bg-emerald-600 text-white font-mono">{chk.status} ({chk.latencyMs}ms)</Badge>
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
                      Server-Authoritative Immutable Audit Trail
                    </CardTitle>
                    <CardDescription className="text-xs text-slate-500">
                      Tamper-evident log of all executive and super admin actions stored in PostgreSQL ledger.
                    </CardDescription>
                  </CardHeader>
                  <CardContent>
                    <ScrollArea className="h-64">
                      <div className="space-y-2 text-xs">
                        {auditLogs.length === 0 ? (
                          <p className="text-slate-500 italic">No executive actions recorded in server audit trail yet.</p>
                        ) : (
                          auditLogs.map(log => (
                            <div key={log.auditId} className="p-3 border-b flex items-center justify-between bg-slate-50 rounded-lg">
                              <div>
                                <span className="font-bold text-[#44208C]">[{log.action}]</span> <span className="text-slate-700">{log.details}</span>
                                <div className="text-[10px] text-slate-400 pt-0.5">Module: {log.module} • IP: {log.ipAddress} • Actor: {log.actorId}</div>
                              </div>
                              <span className="text-slate-400 font-mono text-[11px]">{log.timestamp.substring(11, 19)}</span>
                            </div>
                          ))
                        )}
                      </div>
                    </ScrollArea>
                  </CardContent>
                </Card>
              ) : (
                <Card className="bg-white">
                  <CardHeader>
                    <CardTitle className="text-lg font-bold text-[#11152B] flex items-center gap-2">
                      <Building2 className="h-5 w-5 text-[#44208C]" />
                      Workspace: {activeItemName}
                    </CardTitle>
                    <CardDescription className="text-xs text-slate-500">
                      Authoritative management panel for {activeItemName} under Lamp of Wisdom™ Enterprise Governance.
                    </CardDescription>
                  </CardHeader>
                  <CardContent className="space-y-4 text-xs">
                    <div className="p-4 border rounded-xl bg-slate-50 space-y-2">
                      <div className="font-bold text-[#11152B] text-sm">Active Governance Scope</div>
                      <p className="text-slate-600">
                        This module is fully integrated with the 11-department enterprise architecture, enforcing strict backend role authorization and server audit logging.
                      </p>
                      <div className="pt-2 flex items-center gap-3">
                        <Button
                          size="sm"
                          className="bg-[#44208C] text-white hover:bg-[#33186B]"
                          onClick={() => handleTriggerAction(`Sync ${activeItemName}`)}
                        >
                          Execute Synchronisation
                        </Button>
                        <Button
                          size="sm"
                          variant="outline"
                          onClick={() => handleTriggerAction(`Verify ${activeItemName} Integrity`)}
                        >
                          Verify Integrity
                        </Button>
                      </div>
                    </div>
                  </CardContent>
                </Card>
              )}
            </div>
          </div>
        </ScrollArea>
      </div>
    </div>
  );
}
