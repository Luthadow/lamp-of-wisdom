import React, { useState, useEffect, useMemo, useCallback } from 'react';
import { Outlet, useNavigate, useLocation } from 'react-router-dom';
import { Button } from '@/components/ui/button';
import { Badge } from '@/components/ui/badge';
import { ScrollArea } from '@/components/ui/scroll-area';
import { Input } from '@/components/ui/input';
import {
  ShieldCheck, Activity, Users, School, Cpu, DollarSign, Lock, Video,
  AlertTriangle, FileText, Settings, Building2, GraduationCap, Globe,
  Bell, ChevronDown, ChevronRight, Search, PanelLeftClose, PanelLeft,
  Server, HelpCircle, LogOut, BookMarked, RefreshCw
} from 'lucide-react';
import LampOfWisdomLogo from '@/components/common/LampOfWisdomLogo';
import { toast } from 'sonner';
import { apiFetch, apiUrl } from '@/lib/api';
import { useAuth } from '@/contexts/AuthContext';

interface NavSubItem {
  id: string;
  name: string;
  href?: string;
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
      { id: 'command_centre', name: 'Command Centre', href: '/admin/dashboard' },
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
      { id: 'school_command_centre', name: 'School Command Centre', href: '/admin/institutional/schools' },
      { id: 'district_governance', name: 'District Governance', href: '/admin/institutional/districts' },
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
      { id: 'user_directory', name: 'User Directory', href: '/admin/identity/users' },
      { id: 'learners', name: 'Learners' },
      { id: 'teachers', name: 'Teachers' },
      { id: 'tutors', name: 'Tutors' },
      { id: 'parents_guardians', name: 'Parents & Guardians' },
      { id: 'principals', name: 'Principals' },
      { id: 'district_administrators', name: 'District Administrators' },
      { id: 'roles_permissions', name: 'Roles & Permissions', href: '/admin/identity/roles' },
      { id: 'account_verification', name: 'Account Verification' },
      { id: 'suspensions_restrictions', name: 'Suspensions & Restrictions' }
    ]
  },
  {
    id: 'ai_control_centre',
    title: 'AI & API Control Centre',
    icon: Cpu,
    items: [
      { id: 'ai_overview', name: 'AI Overview', href: '/admin/ai/overview' },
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
      { id: 'financial_overview', name: 'Financial Overview', href: '/admin/finance/overview' },
      { id: 'subscription_management', name: 'Subscription Management', href: '/admin/finance/subscriptions' },
      { id: 'plans_pricing', name: 'Plans & Pricing', href: '/admin/finance/plans' },
      { id: 'addons_allowances', name: 'Add-ons & Allowances', href: '/admin/finance/addons' },
      { id: 'shopping_cart_checkout', name: 'Shopping Cart & Checkout', href: '/admin/finance/cart' },
      { id: 'digital_library_licences', name: 'Digital Library Licences', href: '/admin/finance/licences' },
      { id: 'payment_providers', name: 'Payment Providers', href: '/admin/finance/payment-providers' },
      { id: 'collections_settlements', name: 'Collections & Settlements', href: '/admin/finance/collections' },
      { id: 'vat_tax_governance', name: 'VAT & Tax Governance', href: '/admin/finance/tax' },
      { id: 'refunds_cancellations', name: 'Refunds & Cancellations', href: '/admin/finance/refunds' },
      { id: 'tutor_wallets_compensation', name: 'Tutor Wallets & Compensation', href: '/admin/finance/tutor-wallets' },
      { id: 'publisher_royalties', name: 'Publisher Royalties', href: '/admin/finance/royalties' },
      { id: 'operating_expenses', name: 'Operating Expenses', href: '/admin/finance/opex' },
      { id: 'profitability_margins', name: 'Profitability & Margins', href: '/admin/finance/margins' }
    ]
  },
  {
    id: 'security_audit_trail',
    title: 'Security & Audit Trail',
    icon: Lock,
    items: [
      { id: 'security_overview', name: 'Security Overview', href: '/admin/security/overview' },
      { id: 'authentication_activity', name: 'Authentication Activity' },
      { id: 'access_permission_audits', name: 'Access & Permission Audits' },
      { id: 'security_incidents', name: 'Security Incidents' },
      { id: 'privacy_popia_governance', name: 'Privacy & POPIA Governance' },
      { id: 'safeguarding_governance', name: 'Safeguarding Governance' },
      { id: 'api_security', name: 'API Security' },
      { id: 'administrative_action_logs', name: 'Administrative Action Logs' },
      { id: 'audit_records', name: 'Audit Records', href: '/admin/security/audit-records' }
    ]
  },
  {
    id: 'system_health_operations',
    title: 'System Health & Operations',
    icon: Server,
    items: [
      { id: 'infrastructure_overview', name: 'Infrastructure Overview', href: '/admin/system/infrastructure' },
      { id: 'aspnet_core_backend', name: 'ASP.NET Core Backend', href: '/admin/system/health' },
      { id: 'postgresql_database', name: 'PostgreSQL Database', href: '/admin/system/health' },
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
      { id: 'curriculum_frameworks', name: 'Curriculum Frameworks', href: '/admin/academic/frameworks' },
      { id: 'curriculum_coverage', name: 'Curriculum Coverage' },
      { id: 'subjects_learning_outcomes', name: 'Subjects & Learning Outcomes' },
      { id: 'academic_standards', name: 'Academic Standards' },
      { id: 'question_paper_governance', name: 'Question Paper Governance', href: '/admin/academic/question-papers' },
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
      { id: 'active_classrooms', name: 'Active Classrooms', href: '/admin/live-learning/active' },
      { id: 'livekit_operations', name: 'LiveKit Operations' },
      { id: 'tutor_operations', name: 'Tutor Operations', href: '/admin/live-learning/tutors' },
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
      { id: 'library_overview', name: 'Library Overview', href: '/admin/library/overview' },
      { id: 'book_catalogue', name: 'Book Catalogue', href: '/admin/library/catalogue' },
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
      { id: 'notification_centre', name: 'Notification Centre', href: '/admin/communications/notifications' },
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
      { id: 'launch_gate_overview', name: 'Launch Gate Overview', href: '/admin/launch-gate/overview' },
      { id: 'launch_requirements', name: 'Launch Requirements', href: '/admin/launch-gate/requirements' },
      { id: 'payment_provider_verification', name: 'Payment Provider Verification', href: '/admin/launch-gate/payment' },
      { id: 'recurring_payment_tests', name: 'Recurring Payment Tests', href: '/admin/launch-gate/recurring' },
      { id: 'refund_reconciliation_tests', name: 'Refund & Reconciliation Tests', href: '/admin/launch-gate/refund' },
      { id: 'tutor_payout_readiness', name: 'Tutor Payout Readiness', href: '/admin/launch-gate/payout' },
      { id: 'security_privacy_approval', name: 'Security & Privacy Approval', href: '/admin/launch-gate/security' },
      { id: 'backup_recovery_approval', name: 'Backup & Recovery Approval', href: '/admin/launch-gate/backup' },
      { id: 'final_owner_approval', name: 'Final Owner Approval', href: '/admin/launch-gate/final' }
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

export default function AdminLayout() {
  const navigate = useNavigate();
  const location = useLocation();
  const { logout, user } = useAuth();

  const [activeSubId, setActiveSubId] = useState<string>('command_centre');
  const [searchQuery, setSearchQuery] = useState<string>('');
  const [sidebarExpanded, setSidebarExpanded] = useState<boolean>(true);
  const [dataFreshness, setDataFreshness] = useState<string | null>(null);
  const [launchGateStatus, setLaunchGateStatus] = useState<string>('UNKNOWN');

  const [expandedCategories, setExpandedCategories] = useState<Record<string, boolean>>({
    platform_owner: true,
    institutional_governance: true,
    commercial_launch_gate: true
  });

  const toggleCategory = (categoryId: string) => {
    setExpandedCategories(prev => ({
      ...prev,
      [categoryId]: !prev[categoryId]
    }));
  };

  const refreshTelemetry = useCallback(async () => {
    try {
      const response = await apiFetch(apiUrl('/api/v1/admin/launch-gate'));
      if (!response.ok) {
        throw new Error(`Launch-gate request failed (${response.status}).`);
      }

      const data = await response.json();
      setLaunchGateStatus(data.status || 'UNKNOWN');
      setDataFreshness(new Date().toISOString());
    } catch (error) {
      setLaunchGateStatus('UNAVAILABLE');
      setDataFreshness(null);
      toast.error(error instanceof Error ? error.message : 'Failed to load launch-gate status.');
    }
  }, []);

  useEffect(() => {
    void refreshTelemetry();
  }, [refreshTelemetry]);

  useEffect(() => {
    const activeRouteItem = navCategories
      .flatMap(category => category.items)
      .find(item => item.href === location.pathname);
    if (activeRouteItem) {
      setActiveSubId(activeRouteItem.id);
    } else if (location.pathname === '/admin') {
      setActiveSubId('command_centre');
    }

    navCategories.forEach(cat => {
      if (cat.items.some(item => item.id === (activeRouteItem?.id ?? activeSubId))) {
        setExpandedCategories(prev => ({ ...prev, [cat.id]: true }));
      }
    });
  }, [activeSubId, location.pathname]);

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

  const handleSignOut = async () => {
    try {
      await logout();
    } catch (error) {
      console.error('Server sign-out failed.', error);
    }
    navigate('/login', { replace: true });
  };

  const activeItemName = useMemo(() => {
    for (const cat of navCategories) {
      const found = cat.items.find(i => i.id === activeSubId);
      if (found) return found.name;
    }
    return 'Command Centre';
  }, [activeSubId]);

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
                  LAUNCH: {launchGateStatus}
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
                            disabled={!sub.href}
                            title={sub.href ? sub.name : `${sub.name} is not available yet`}
                            onClick={() => {
                              if (!sub.href) return;
                              setActiveSubId(sub.id);
                              navigate(sub.href);
                            }}
                            className={`w-full text-left px-3 py-1.5 rounded-md text-xs font-medium transition-all flex items-center justify-between ${
                              !sub.href
                                ? 'text-slate-600 cursor-not-allowed'
                                : isActive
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
              {(user?.name || '??').slice(0, 2).toUpperCase()}
              </div>
              <div className="text-xs">
              <div className="font-bold text-white">{user?.name || 'Account'}</div>
              <div className="text-[10px] text-slate-400">Authenticated session</div>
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
              LAUNCH GATE: {launchGateStatus}
            </Badge>
          </div>

          <div className="flex items-center gap-3">
            <span className="text-[11px] text-slate-500 font-mono">
              Freshness: {dataFreshness ? new Date(dataFreshness).toLocaleTimeString() : 'Not available'}
            </span>
            <Button
              variant="outline"
              size="sm"
              onClick={() => void refreshTelemetry()}
              className="text-xs font-semibold"
            >
              <RefreshCw className="h-3.5 w-3.5 mr-1.5 text-indigo-600" />
              Refresh Telemetry
            </Button>
            <Button
              className="bg-[#44208C] hover:bg-[#33186B] text-white text-xs font-bold"
              size="sm"
              disabled
              title="Audit actions are unavailable until durable audit storage is configured."
            >
              <ShieldCheck className="h-3.5 w-3.5 mr-1.5 text-[#C9A34E]" />
              Audit Unavailable
            </Button>
          </div>
        </header>

        <ScrollArea className="flex-1 p-6 bg-slate-50">
          <div
            className="mb-6 flex items-start gap-3 rounded-lg border border-amber-300 bg-amber-50 p-4 text-amber-950"
            role="alert"
          >
            <AlertTriangle className="mt-0.5 h-5 w-5 shrink-0" />
            <div>
              <p className="font-semibold">Production data is not connected</p>
              <p className="mt-1 text-sm">
                This console includes static, demo, or in-memory records and metrics. They are not authoritative;
                do not use them for financial, security, institutional, or operational decisions. Some workflows
                remain unavailable until connected to verified durable services.
              </p>
            </div>
          </div>
          <Outlet context={{ activeSubId, activeItemName }} />
        </ScrollArea>
      </div>
    </div>
  );
}
