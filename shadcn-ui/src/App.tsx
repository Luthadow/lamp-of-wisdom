import React, { lazy, Suspense, useState } from 'react';
import { BrowserRouter as Router, Routes, Route, Navigate, Link, useLocation, useNavigate } from 'react-router-dom';
import { Toaster } from '@/components/ui/sonner';
import { AuthProvider, useAuth } from '@/contexts/AuthContext';
import { StudyProvider } from '@/contexts/StudyContext';

const LandingPage = lazy(() => import('@/pages/Index'));
const Login = lazy(() => import('@/pages/Login'));
const Register = lazy(() => import('@/pages/Register'));
const AccountEmailAction = lazy(() => import('@/pages/AccountEmailAction'));
const TermsPage = lazy(() => import('@/pages/LegalPages').then((module) => ({ default: module.TermsPage })));
const PrivacyPage = lazy(() => import('@/pages/LegalPages').then((module) => ({ default: module.PrivacyPage })));
const NotFound = lazy(() => import('@/pages/NotFound'));
const Dashboard = lazy(() => import('@/pages/Dashboard'));
const StudyRoom = lazy(() => import('@/pages/SubjectStudyRoom'));
const VoiceChat = lazy(() => import('@/pages/VoiceChat'));
const ContentManager = lazy(() => import('@/pages/ContentManager'));
const DigitalLibrary = lazy(() => import('@/pages/DigitalLibrary'));
const PhotoSolver = lazy(() => import('@/components/features/PhotoSolver'));
const QuestionPaperGenerator = lazy(() => import('@/pages/AssessmentWorkflow'));
const AcademicIntelligenceCenter = lazy(() => import('@/components/features/AcademicIntelligenceCenter'));
const CareerGuidanceView = lazy(() => import('@/components/features/CareerGuidanceView'));
const GroupStudyHubView = lazy(() => import('@/pages/SubjectFeatureUnavailable'));
const StudyScheduleView = lazy(() => import('@/pages/SubjectFeatureUnavailable'));
const FindTutorView = lazy(() => import('@/components/features/FindTutorView'));
const LiveClassesView = lazy(() => import('@/pages/SubjectFeatureUnavailable'));
const ParentConnectPortal = lazy(() => import('@/pages/ParentConnectPortal'));
const SchoolAdminPortal = lazy(() => import('@/pages/SchoolAdminPortal'));
const DistrictGovernancePortal = lazy(() => import('@/pages/DistrictGovernancePortal'));
const UserSettings = lazy(() => import('@/pages/UserSettings'));
const SubscriptionCheckoutPage = lazy(() => import('@/pages/SubscriptionCheckoutPage'));
const SuperAdminDashboard = lazy(() => import('@/components/features/SuperAdminDashboard'));
const AdminLayout = lazy(() => import('@/layouts/AdminLayout'));
const QaCommandCentre = lazy(() => import('@/components/features/QaCommandCentre'));
const UserDirectory = lazy(() => import('@/pages/admin/identity/UserDirectory'));
const RolesPermissions = lazy(() => import('@/pages/admin/identity/RolesPermissions'));
const SubscriptionManagement = lazy(() => import('@/pages/admin/finance/SubscriptionManagement'));
const PlansPricing = lazy(() => import('@/pages/admin/finance/PlansPricing'));
const FinancialOverview = lazy(() => import('@/pages/admin/finance/FinancialOverview'));
const AddonsAllowances = lazy(() => import('@/pages/admin/finance/AddonsAllowances'));
const ShoppingCart = lazy(() => import('@/pages/admin/finance/ShoppingCart'));
const LibraryLicences = lazy(() => import('@/pages/admin/finance/LibraryLicences'));
const PaymentProviders = lazy(() => import('@/pages/admin/finance/PaymentProviders'));
const CollectionsSettlements = lazy(() => import('@/pages/admin/finance/CollectionsSettlements'));
const VatTaxGovernance = lazy(() => import('@/pages/admin/finance/VatTaxGovernance'));
const RefundsCancellations = lazy(() => import('@/pages/admin/finance/RefundsCancellations'));
const TutorWallets = lazy(() => import('@/pages/admin/finance/TutorWallets'));
const PublisherRoyalties = lazy(() => import('@/pages/admin/finance/PublisherRoyalties'));
const OperatingExpenses = lazy(() => import('@/pages/admin/finance/OperatingExpenses'));
const ProfitabilityMargins = lazy(() => import('@/pages/admin/finance/ProfitabilityMargins'));
const LaunchGateOverview = lazy(() => import('@/pages/admin/launch-gate/LaunchGateOverview'));
const LaunchRequirements = lazy(() => import('@/pages/admin/launch-gate/LaunchRequirements'));
const PaymentProviderApproval = lazy(() => import('@/pages/admin/launch-gate/approvals/PaymentProviderApproval'));
const RecurringPaymentTests = lazy(() => import('@/pages/admin/launch-gate/approvals/RecurringPaymentTests'));
const RefundTests = lazy(() => import('@/pages/admin/launch-gate/approvals/RefundTests'));
const TutorPayoutApproval = lazy(() => import('@/pages/admin/launch-gate/approvals/TutorPayoutApproval'));
const SecurityPrivacyApproval = lazy(() => import('@/pages/admin/launch-gate/approvals/SecurityPrivacyApproval'));
const BackupRecoveryApproval = lazy(() => import('@/pages/admin/launch-gate/approvals/BackupRecoveryApproval'));
const FinalOwnerApproval = lazy(() => import('@/pages/admin/launch-gate/approvals/FinalOwnerApproval'));
const SystemHealth = lazy(() => import('@/pages/admin/system/SystemHealth'));
const InfrastructureOverview = lazy(() => import('@/pages/admin/system/InfrastructureOverview'));
const LibraryOverview = lazy(() => import('@/pages/admin/library/LibraryOverview'));
const BookCatalogue = lazy(() => import('@/pages/admin/library/BookCatalogue'));
const CurriculumFrameworks = lazy(() => import('@/pages/admin/academic/CurriculumFrameworks'));
const QuestionPaperGovernance = lazy(() => import('@/pages/admin/academic/QuestionPaperGovernance'));
const SchoolCommandCentre = lazy(() => import('@/pages/admin/institutional/SchoolCommandCentre'));
const DistrictGovernance = lazy(() => import('@/pages/admin/institutional/DistrictGovernance'));
const ActiveClassrooms = lazy(() => import('@/pages/admin/live-learning/ActiveClassrooms'));
const TutorOperations = lazy(() => import('@/pages/admin/live-learning/TutorOperations'));
const AuditRecords = lazy(() => import('@/pages/admin/security/AuditRecords'));
const SecurityOverview = lazy(() => import('@/pages/admin/security/SecurityOverview'));
const AiOverview = lazy(() => import('@/pages/admin/ai/AiOverview'));
const NotificationCentre = lazy(() => import('@/pages/admin/communications/NotificationCentre'));
const LearnerDashboardView = lazy(() => import('@/components/features/LearnerDashboardView'));
const LearnerSubjectWorkspace = lazy(() => import('@/pages/LearnerSubjectWorkspace'));
const TeacherDashboardView = lazy(() => import('@/components/features/TeacherDashboardView'));
const PrincipalDashboardView = lazy(() => import('@/components/features/PrincipalDashboardView'));
const TutorDashboardView = lazy(() => import('@/components/features/TutorDashboardView'));
const TutorApplicationView = lazy(() => import('@/components/features/TutorApplicationView'));

// Layout & UI Components
import Logo from '@/components/ui/logo';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Avatar, AvatarFallback } from '@/components/ui/avatar';
import { Badge } from '@/components/ui/badge';
import { Dialog, DialogContent, DialogHeader, DialogTitle, DialogDescription } from '@/components/ui/dialog';
import { Sheet, SheetContent, SheetHeader, SheetTitle, SheetDescription } from '@/components/ui/sheet';
import {
  DropdownMenu, 
  DropdownMenuContent, 
  DropdownMenuItem, 
  DropdownMenuLabel, 
  DropdownMenuSeparator, 
  DropdownMenuTrigger 
} from '@/components/ui/dropdown-menu';
import {
  Bell,
  Search,
  Settings,
  User,
  LogOut,
  LayoutDashboard,
  BookOpen,
  Mic,
  Upload,
  Camera,
  FileText,
  ShieldCheck,
  Menu,
  X,
  Sparkles,
  Award,
  Heart,
  Target,
  ChevronDown,
  ChevronRight,
  School,
  Building2,
  CheckCircle2,
  Users,
  Calendar,
  Activity
} from 'lucide-react';
import { cn } from '@/lib/utils';
import { toast } from 'sonner';

// Helper to check admin/owner access
function isSuperAdminOrOwner(user: { email?: string; role?: string } | null): boolean {
  if (!user) return false;
  const role = user.role?.trim().toLowerCase() || '';

  return (
    role === 'owner' ||
    role === 'platform_owner' ||
    role === 'admin' ||
    role === 'super_admin'
  );
}

// Header Component with Global Search & Notifications Drawer
function Header({ onToggleMobileMenu, isMobileMenuOpen }: { onToggleMobileMenu: () => void; isMobileMenuOpen: boolean }) {
  const { user, logout, activateWorkspace, mfaChallenge, verifyMfa } = useAuth();
  const navigate = useNavigate();

  const [isSearchOpen, setIsSearchOpen] = useState(false);
  const [isNotificationsOpen, setIsNotificationsOpen] = useState(false);
  const [searchQuery, setSearchQuery] = useState('');
  const [mfaCode, setMfaCode] = useState('');
  const [isWorkspaceSwitching, setIsWorkspaceSwitching] = useState(false);

  const handleWorkspaceSwitch = async (assignmentId: string) => {
    setIsWorkspaceSwitching(true);
    try {
      const destination = await activateWorkspace(assignmentId);
      if (destination) {
        navigate(destination, { replace: true });
      }
    } catch (error) {
      toast.error(error instanceof Error ? error.message : 'Unable to switch workspace.');
    } finally {
      setIsWorkspaceSwitching(false);
    }
  };

  const handleMfaSubmit = async (event: React.FormEvent) => {
    event.preventDefault();
    try {
      const result = await verifyMfa(mfaCode);
      setMfaCode('');
      navigate(result.destination, { replace: true });
    } catch (error) {
      toast.error(error instanceof Error ? error.message : 'MFA verification failed.');
    }
  };

  const [notifications, setNotifications] = useState([
    { id: '1', title: 'Mathematics Study Reminder', message: 'Calculus optimization session scheduled today at 16:00.', time: '10m ago', read: false },
    { id: '2', title: 'New Exam Paper Published', message: 'Grade 12 Physical Sciences Prelim Paper 1 published.', time: '1h ago', read: false },
    { id: '3', title: 'Voice AI Minutes Updated', message: 'Monthly allowance refreshed: 30 minutes available.', time: '1d ago', read: true }
  ]);

  const handleLogout = async () => {
    try {
      await logout();
    } catch (error) {
      console.error('Server sign-out failed.', error);
    }
    navigate('/');
  };

  const markAllNotificationsRead = () => {
    setNotifications(prev => prev.map(n => ({ ...n, read: true })));
    toast.info('Sample notifications marked as read for this page session.');
  };

  const isOwner = isSuperAdminOrOwner(user);

  const searchResults = searchQuery.trim() === '' ? [] : [
    { title: 'Calculus & Optimization', category: 'Study Topic', href: '/study-room' },
    { title: 'Grade 12 Mathematics Prelim Paper 1', category: 'Exam Generator', href: '/question-generator' },
    { title: 'Ralph & Melisa AI Voice Tutors', category: 'Voice AI', href: '/voice-chat' },
    { title: 'NSC CAPS Physical Sciences Textbook', category: 'Digital Library', href: '/library' },
    { title: 'APS University Pathway Calculator', category: 'Career Guidance', href: '/career-guidance' }
  ].filter(item => item.title.toLowerCase().includes(searchQuery.toLowerCase()) || item.category.toLowerCase().includes(searchQuery.toLowerCase()));

  return (
    <>
      <header className="bg-white border-b border-gray-200 h-16 fixed top-0 left-0 right-0 z-50">
        <div className="flex items-center justify-between h-full px-4 sm:px-6">
          <div className="flex items-center gap-3">
            <Button
              variant="ghost"
              size="sm"
              className="md:hidden p-1.5"
              onClick={onToggleMobileMenu}
              aria-label="Toggle Mobile Menu"
            >
              {isMobileMenuOpen ? <X className="h-5 w-5 text-slate-700" /> : <Menu className="h-5 w-5 text-slate-700" />}
            </Button>
            <Logo size="sm" />
          </div>

          <div className="flex items-center space-x-2 sm:space-x-4">
            {isOwner && (
              <Link to="/admin" className="hidden sm:inline-block">
                <Button size="sm" className="bg-[#44208C] hover:bg-[#33186B] text-white font-bold text-xs">
                  <ShieldCheck className="h-4 w-4 mr-1.5 text-[#C9A34E]" />
                  Command Centre
                </Button>
              </Link>
            )}

            {/* Functional Search Button */}
            <Button
              variant="ghost"
              size="sm"
              className="hidden sm:inline-flex"
              onClick={() => setIsSearchOpen(true)}
              aria-label="Global Search"
            >
              <Search className="h-4 w-4 text-slate-500" />
            </Button>

            {/* Functional Notifications Bell */}
            <Button
              variant="ghost"
              size="sm"
              className="hidden sm:inline-flex relative"
              onClick={() => setIsNotificationsOpen(true)}
              aria-label="Notifications"
            >
              <Bell className="h-4 w-4 text-slate-500" />
              {notifications.some(n => !n.read) && (
                <span className="absolute top-1 right-1 h-2 w-2 rounded-full bg-red-500 animate-pulse" />
              )}
            </Button>

            {/* User Profile Dropdown */}
            <DropdownMenu>
              <DropdownMenuTrigger asChild>
                <Button variant="ghost" className="relative h-8 w-8 rounded-full">
                  <Avatar className="h-8 w-8 border border-slate-200">
                    <AvatarFallback className="bg-[#44208C] text-white font-bold text-xs">
                      {user?.name?.charAt(0)?.toUpperCase() || 'U'}
                    </AvatarFallback>
                  </Avatar>
                </Button>
              </DropdownMenuTrigger>
              <DropdownMenuContent className="w-64" align="end" forceMount>
                <DropdownMenuLabel className="font-normal">
                  <div className="flex flex-col space-y-1">
                    <p className="text-sm font-medium leading-none">{user?.name}</p>
                    <p className="text-xs leading-none text-muted-foreground">
                      {user?.email}
                    </p>
                  </div>
                </DropdownMenuLabel>
                <DropdownMenuSeparator />
                {(user?.workspaces?.length ?? 0) > 1 && (
                  <>
                    <DropdownMenuLabel>Switch workspace</DropdownMenuLabel>
                    {user?.workspaces?.map((workspace) => (
                      <DropdownMenuItem
                        key={workspace.assignmentId}
                        disabled={isWorkspaceSwitching || workspace.assignmentId === user.activeRoleAssignmentId}
                        onClick={() => { void handleWorkspaceSwitch(workspace.assignmentId); }}
                      >
                        <span className="truncate">{workspace.displayName}</span>
                      </DropdownMenuItem>
                    ))}
                    <DropdownMenuSeparator />
                  </>
                )}
                <DropdownMenuItem onClick={() => navigate('/settings')}>
                  <User className="mr-2 h-4 w-4" />
                  <span>Profile</span>
                </DropdownMenuItem>
                {isOwner && (
                  <DropdownMenuItem onClick={() => navigate('/admin')}>
                    <ShieldCheck className="mr-2 h-4 w-4 text-[#44208C]" />
                    <span>Command Centre (/admin)</span>
                  </DropdownMenuItem>
                )}
                <DropdownMenuItem onClick={() => navigate('/settings')}>
                  <Settings className="mr-2 h-4 w-4" />
                  <span>Settings</span>
                </DropdownMenuItem>
                <DropdownMenuSeparator />
                <DropdownMenuItem onClick={handleLogout}>
                  <LogOut className="mr-2 h-4 w-4 text-red-500" />
                  <span className="text-red-600">Log out</span>
                </DropdownMenuItem>
              </DropdownMenuContent>
            </DropdownMenu>
          </div>
        </div>
      </header>

      {/* Global Search Dialog Modal */}
      <Dialog open={isSearchOpen} onOpenChange={setIsSearchOpen}>
        <DialogContent className="sm:max-w-xl bg-white p-6 rounded-xl font-sans">
          <DialogHeader>
            <DialogTitle className="text-lg font-bold text-[#11152B] flex items-center gap-2">
              <Search className="h-5 w-5 text-[#44208C]" />
              Search Lamp of Wisdom™ System
            </DialogTitle>
            <DialogDescription className="text-xs text-slate-500">
              Find textbooks, past exam papers, study topics, AI tutors & university career pathways.
            </DialogDescription>
          </DialogHeader>

          <div className="space-y-4 pt-2">
            <div className="relative">
              <Search className="absolute left-3 top-3 h-4 w-4 text-slate-400" />
              <Input
                placeholder="Type to search (e.g. Calculus, Physics, Ralph, APS)..."
                value={searchQuery}
                onChange={e => setSearchQuery(e.target.value)}
                className="pl-9 text-xs bg-slate-50 border-slate-200"
                autoFocus
              />
            </div>

            <div className="max-h-64 overflow-y-auto space-y-2">
              {searchResults.length > 0 ? (
                searchResults.map((res, idx) => (
                  <div
                    key={idx}
                    onClick={() => {
                      setIsSearchOpen(false);
                      setSearchQuery('');
                      navigate(res.href);
                    }}
                    className="p-3 border rounded-lg hover:bg-purple-50 cursor-pointer transition-colors flex items-center justify-between text-xs"
                  >
                    <div>
                      <p className="font-bold text-[#11152B]">{res.title}</p>
                      <Badge variant="outline" className="text-[10px] mt-1">{res.category}</Badge>
                    </div>
                    <ChevronRight className="h-4 w-4 text-slate-400" />
                  </div>
                ))
              ) : searchQuery.trim() !== '' ? (
                <div className="text-center py-6 text-slate-500 text-xs">
                  No matching results found for "{searchQuery}".
                </div>
              ) : (
                <div className="text-center py-6 text-slate-400 text-xs">
                  Start typing above to search across the entire platform.
                </div>
              )}
            </div>
          </div>
        </DialogContent>
      </Dialog>

      {/* Notifications Drawer */}
      <Sheet open={isNotificationsOpen} onOpenChange={setIsNotificationsOpen}>
        <SheetContent className="w-full sm:max-w-md bg-white p-6 font-sans">
          <SheetHeader className="pb-4 border-b">
            <div className="flex items-center justify-between">
              <SheetTitle className="text-base font-bold text-[#11152B] flex items-center gap-2">
                <Bell className="h-5 w-5 text-[#44208C]" />
                Notifications & Reminders
              </SheetTitle>
              <Button variant="ghost" size="sm" onClick={markAllNotificationsRead} className="text-xs text-purple-700">
                Mark all read
              </Button>
            </div>
            <SheetDescription className="text-xs text-slate-500">
              Sample notifications only; this list is not synchronized with a live feed.
            </SheetDescription>
          </SheetHeader>

          <div className="space-y-3 pt-4 overflow-y-auto max-h-[calc(100vh-140px)]">
            {notifications.map((n) => (
              <div
                key={n.id}
                className={`p-3 rounded-xl border text-xs space-y-1 ${
                  n.read ? 'bg-slate-50 border-slate-200' : 'bg-purple-50/70 border-purple-200'
                }`}
              >
                <div className="flex items-center justify-between font-bold text-[#11152B]">
                  <span>{n.title}</span>
                  <span className="text-[10px] text-slate-400 font-normal">{n.time}</span>
                </div>
                <p className="text-slate-600 text-[11px] leading-relaxed">{n.message}</p>
              </div>
            ))}
          </div>
        </SheetContent>
      </Sheet>

      <Dialog open={Boolean(mfaChallenge)}>
        <DialogContent className="sm:max-w-md" onPointerDownOutside={(event) => event.preventDefault()}>
          <DialogHeader>
            <DialogTitle>Verify your identity</DialogTitle>
            <DialogDescription>Enter the current code from your authenticator app or a recovery code to switch workspaces.</DialogDescription>
          </DialogHeader>
          <form onSubmit={handleMfaSubmit} className="space-y-4">
            <Input
              aria-label="Authenticator or recovery code"
              autoComplete="one-time-code"
              value={mfaCode}
              onChange={(event) => setMfaCode(event.target.value)}
              required
            />
            <Button type="submit" className="w-full bg-[#44208C] text-white">Verify and switch</Button>
          </form>
        </DialogContent>
      </Dialog>
    </>
  );
}

// Sidebar Component
function Sidebar({ isOpen, onClose }: { isOpen: boolean; onClose: () => void }) {
  const location = useLocation();
  const { user } = useAuth();
  const isOwner = isSuperAdminOrOwner(user);
  const role = (user?.role || 'learner').trim().toLowerCase();

  const [expandedGroup, setExpandedGroup] = useState<string | null>('HOME');

  const getNavGroupsForRole = () => {
    if (role === 'teacher') {
      return [
        {
          group: 'TEACHER PORTAL',
          icon: Users,
          items: [
            { name: 'Teacher Dashboard', href: '/teacher/dashboard', icon: Users },
            { name: 'Content Manager', href: '/content-manager', icon: Upload }
          ]
        },
        {
          group: 'CLASSES & ROSTER',
          icon: Building2,
          items: [
            { name: 'Classes & Learner Rosters', href: '/teacher/dashboard?tab=classes', icon: Users }
          ]
        },
        {
          group: 'ASSESSMENTS & GRADING',
          icon: FileText,
          items: [
            { name: 'Question Generator', href: '/question-generator', icon: FileText },
            { name: 'Photo Solver', href: '/photo-solver', icon: Camera }
          ]
        },
        {
          group: 'ACCOUNT & SUPPORT',
          icon: Heart,
          items: [
            { name: 'Account Settings', href: '/settings', icon: Settings }
          ]
        }
      ];
    }

    if (role === 'district_admin' || role === 'district_user' || role === 'district_administrator' || role === 'education_governance_official') {
      return [
        {
          group: 'DISTRICT GOVERNANCE',
          icon: School,
          items: [
            { name: 'District Governance', href: '/governance', icon: School }
          ]
        },
        {
          group: 'ACCOUNT & SUPPORT',
          icon: Heart,
          items: [
            { name: 'Account Settings', href: '/settings', icon: Settings }
          ]
        }
      ];
    }

    if (role === 'parent' || role === 'parent_guardian') {
      return [
        {
          group: 'PARENT PORTAL',
          icon: Heart,
          items: [
            { name: 'Parent Connect', href: '/parent-connect', icon: Heart }
          ]
        },
        {
          group: 'LEARNING RESOURCES',
          icon: BookOpen,
          items: [
            { name: 'Digital Library', href: '/library', icon: BookOpen },
            { name: 'Study Schedule', href: '/study-schedule', icon: Calendar }
          ]
        },
        {
          group: 'ACCOUNT & SUPPORT',
          icon: Heart,
          items: [
            { name: 'Subscription & Billing', href: '/subscriptions', icon: Award },
            { name: 'Account Settings', href: '/settings', icon: Settings }
          ]
        }
      ];
    }

    if (role === 'principal' || role === 'school_administrator') {
      return [
        {
          group: 'PRINCIPAL PORTAL',
          icon: Building2,
          items: [
            { name: 'Principal Command Centre', href: '/principal/dashboard', icon: Building2 },
            { name: 'School Command Centre', href: '/school-admin', icon: School }
          ]
        },
        {
          group: 'OVERSIGHT & STAFF',
          icon: Users,
          items: [
            { name: 'Teacher Roster', href: '/principal/dashboard?tab=teachers', icon: Users },
            { name: 'Enrolled Learners', href: '/principal/dashboard?tab=learners', icon: Award }
          ]
        },
        {
          group: 'ACCOUNT & SUPPORT',
          icon: Heart,
          items: [
            { name: 'Account Settings', href: '/settings', icon: Settings }
          ]
        }
      ];
    }

    if (isOwner || role === 'admin' || role === 'super_admin') {
      return [
        {
          group: 'ADMINISTRATION',
          icon: ShieldCheck,
          items: [
          { name: 'Command Centre', href: '/admin/dashboard', icon: ShieldCheck },
            { name: 'QA Command Centre', href: '/admin/qa-command-centre', icon: Activity }
          ]
        },
        {
          group: 'FOUR-DASHBOARD ECOSYSTEM',
          icon: LayoutDashboard,
          items: [
            { name: 'Learner Dashboard', href: '/learner/dashboard', icon: LayoutDashboard },
            { name: 'Parent Connect', href: '/parent-connect', icon: Heart },
            { name: 'Teacher Dashboard', href: '/teacher/dashboard', icon: Users },
            { name: 'Principal Command Centre', href: '/principal/dashboard', icon: Building2 }
          ]
        },
        {
          group: 'PORTALS',
          icon: Building2,
          items: [
            { name: 'School Command Centre', href: '/school-admin', icon: Building2 },
            { name: 'District Governance', href: '/governance', icon: School }
          ]
        },
        {
          group: 'SYSTEM MANAGEMENT',
          icon: Upload,
          items: [
            { name: 'Content Manager', href: '/content-manager', icon: Upload },
            { name: 'Account Settings', href: '/settings', icon: Settings }
          ]
        }
      ];
    }

    // Default Learner Navigation
    return [
      {
        group: 'LEARNER PORTAL',
        icon: LayoutDashboard,
        items: [
          { name: 'Learner Dashboard', href: '/learner/dashboard', icon: LayoutDashboard },
          { name: 'Academic Profile', href: '/academic-intelligence', icon: Sparkles }
        ]
      },
      {
        group: 'MY LEARNING',
        icon: BookOpen,
        items: [
          { name: 'Study Rooms', href: '/study-room', icon: BookOpen },
          { name: 'Study Schedule', href: '/study-schedule', icon: Calendar },
          { name: 'Discover Catalogue', href: '/library', icon: BookOpen }
        ]
      },
      {
        group: 'AI LEARNING TOOLS',
        icon: Mic,
        items: [
          { name: 'Voice AI Tutor', href: '/voice-chat', icon: Mic },
          { name: 'Photo Solver', href: '/photo-solver', icon: Camera }
        ]
      },
      {
        group: 'LIVE LEARNING',
        icon: Users,
        items: [
          { name: 'Live Classes', href: '/live-classes', icon: BookOpen },
          { name: 'Find a Tutor', href: '/find-tutor', icon: User },
          { name: 'Group Study', href: '/group-study', icon: Users }
        ]
      },
      {
        group: 'ASSESSMENTS & PRACTICE',
        icon: FileText,
        items: [
          { name: 'Question Generator', href: '/question-generator', icon: FileText }
        ]
      },
      {
        group: 'CAREER & GUIDANCE',
        icon: Target,
        items: [
          { name: 'Career Guidance & APS', href: '/career-guidance', icon: Target }
        ]
      },
      {
        group: 'ACCOUNT & SUPPORT',
        icon: Heart,
        items: [
          { name: 'Parent Connect', href: '/parent-connect', icon: Heart },
          { name: 'Account Settings', href: '/settings', icon: Settings }
        ]
      }
    ];
  };

  const navGroups = getNavGroupsForRole();
  const currentLocation = `${location.pathname}${location.search}`;

  React.useEffect(() => {
    const activeGroupObj = navGroups.find(g => g.items.some(i => i.href === currentLocation));
    if (activeGroupObj) {
      setExpandedGroup(activeGroupObj.group);
    }
  }, [currentLocation]);

  const toggleGroup = (groupName: string) => {
    setExpandedGroup(prev => prev === groupName ? null : groupName);
  };

  return (
    <>
      {/* Mobile Backdrop */}
      {isOpen && (
        <div
          className="fixed inset-0 bg-slate-900/50 backdrop-blur-xs z-40 md:hidden"
          onClick={onClose}
        />
      )}

      {/* Sidebar Container */}
      <aside
        className={cn(
          "fixed top-16 bottom-0 left-0 z-40 w-64 bg-white border-r border-slate-200 transition-transform duration-300 ease-in-out md:translate-x-0 overflow-y-auto",
          isOpen ? "translate-x-0" : "-translate-x-full md:translate-x-0"
        )}
      >
        <div className="flex flex-col h-full">
          <nav className="flex-1 px-3 py-4 space-y-2 overflow-y-auto">
            {navGroups.map((group) => {
              const isExpanded = expandedGroup === group.group;
              const hasActiveChild = group.items.some(i => currentLocation === i.href);
              const GroupIcon = group.icon || LayoutDashboard;

              return (
                <div key={group.group} className="space-y-1 rounded-lg border border-slate-100 overflow-hidden bg-white">
                  {/* Expandable Accordion Header */}
                  <button
                    type="button"
                    onClick={() => toggleGroup(group.group)}
                    className={cn(
                      "w-full flex items-center justify-between px-3 py-2 text-xs font-bold transition-all duration-150 rounded-md select-none text-slate-800 hover:bg-slate-50",
                      hasActiveChild && "text-[#44208C]"
                    )}
                  >
                    <div className="flex items-center gap-2">
                      <GroupIcon className={cn("h-4 w-4", hasActiveChild ? "text-[#44208C]" : "text-slate-500")} />
                      <span className="uppercase tracking-wider text-[11px] font-extrabold">{group.group}</span>
                    </div>
                    {isExpanded ? (
                      <ChevronDown className="h-3.5 w-3.5 text-[#44208C] shrink-0" />
                    ) : (
                      <ChevronRight className="h-3.5 w-3.5 text-slate-400 shrink-0" />
                    )}
                  </button>

                  {/* Subheadings Accordion Content */}
                  {isExpanded && (
                    <div className="pl-6 pr-2 py-1 space-y-1 bg-slate-50/60 border-t border-slate-100">
                      {group.items.map((item) => {
                        const isActive = currentLocation === item.href;
                        const ItemIcon = item.icon || LayoutDashboard;
                        return (
                          <Link
                            key={item.name}
                            to={item.href}
                            onClick={onClose}
                            className={cn(
                              'group flex items-center px-2.5 py-1.5 text-xs font-semibold rounded-md transition-all duration-150',
                              isActive
                                ? 'bg-[#44208C] text-white font-bold shadow-sm border-r-4 border-[#C9A34E]'
                                : 'text-slate-700 hover:text-[#44208C] hover:bg-purple-50'
                            )}
                          >
                            <ItemIcon
                              className={cn(
                                'mr-2 h-3.5 w-3.5 flex-shrink-0',
                                isActive ? 'text-[#C9A34E]' : 'text-slate-400 group-hover:text-[#44208C]'
                              )}
                            />
                            {item.name}
                          </Link>
                        );
                      })}
                    </div>
                  )}
                </div>
              );
            })}
          </nav>
        </div>
      </aside>
    </>
  );
}

// Layout Component
function Layout({ children }: { children: React.ReactNode }) {
  const [isMobileMenuOpen, setIsMobileMenuOpen] = useState(false);

  return (
    <div className="min-h-screen bg-[#F8F6F1]">
      <Header
        onToggleMobileMenu={() => setIsMobileMenuOpen(!isMobileMenuOpen)}
        isMobileMenuOpen={isMobileMenuOpen}
      />
      <div className="flex">
        <Sidebar
          isOpen={isMobileMenuOpen}
          onClose={() => setIsMobileMenuOpen(false)}
        />
        <main className="flex-1 md:ml-64 pt-16 min-h-screen bg-[#F8F6F1]">
          <div className="p-4 sm:p-6 md:p-8 max-w-7xl mx-auto space-y-6">
            {children}
          </div>
        </main>
      </div>
    </div>
  );
}

function ProtectedRoute({ children }: { children: React.ReactNode }) {
  const { user, loading } = useAuth();
  
  if (loading) {
    return (
      <div className="min-h-screen flex items-center justify-center bg-[#F8F6F1]">
        <div className="animate-spin rounded-full h-16 w-16 border-b-2 border-[#44208C]"></div>
      </div>
    );
  }
  
  return user ? <Layout>{children}</Layout> : <Navigate to="/login" />;
}

function RoleRoute({
  children,
  allowedRoles,
  standalone = false
}: {
  children: React.ReactNode;
  allowedRoles: string[];
  standalone?: boolean;
}) {
  const { user, loading } = useAuth();

  if (loading) {
    return (
      <div className="min-h-screen flex items-center justify-center bg-[#F8F6F1]">
        <div className="animate-spin rounded-full h-16 w-16 border-b-2 border-[#44208C]"></div>
      </div>
    );
  }

  if (!user) {
    return <Navigate to="/login" replace />;
  }

  const role = (user.role || '').trim().toLowerCase();
  if (!isSuperAdminOrOwner(user) && !allowedRoles.includes(role)) {
    return <Navigate to={getRoleDestination(role)} replace />;
  }

  return standalone ? <>{children}</> : <Layout>{children}</Layout>;
}

function AdminRoute({ children }: { children: React.ReactNode }) {
  const { user, loading } = useAuth();

  if (loading) {
    return (
      <div className="min-h-screen flex items-center justify-center bg-[#F8F6F1]">
        <div className="animate-spin rounded-full h-16 w-16 border-b-2 border-[#44208C]"></div>
      </div>
    );
  }

  if (!user) {
    return <Navigate to="/login" />;
  }

  if (!isSuperAdminOrOwner(user)) {
    return <Navigate to={getRoleDestination(user.role)} replace />;
  }

  return <>{children}</>;
}

function getRoleDestination(role?: string): string {
  const r = (role || 'learner').toLowerCase();
  switch (r) {
    case 'parent':
    case 'parent_guardian':
      return '/parent-connect';
    case 'learner':
      return '/learner/dashboard';
    case 'teacher':
      return '/teacher/dashboard';
    case 'principal':
      return '/principal/dashboard';
    case 'school_administrator':
      return '/school-admin';
    case 'tutor':
      return '/tutor/dashboard';
    case 'district_admin':
    case 'district_user':
    case 'district_administrator':
    case 'education_governance_official':
      return '/governance';
    case 'owner':
    case 'super_admin':
    case 'admin':
    case 'platform_owner':
      return '/admin';
    case 'platform_operations':
    case 'platform_support':
      return '/settings';
    default:
      return '/learner/dashboard';
  }
}

function PublicRoute({ children }: { children: React.ReactNode }) {
  const { user, loading } = useAuth();
  
  if (loading) {
    return (
      <div className="min-h-screen flex items-center justify-center bg-[#F8F6F1]">
        <div className="animate-spin rounded-full h-16 w-16 border-b-2 border-[#44208C]"></div>
      </div>
    );
  }
  
  return user ? <Navigate to={getRoleDestination(user.role)} replace /> : <>{children}</>;
}

export default function App() {
  return (
    <AuthProvider>
      <StudyProvider>
        <Router>
          <Suspense fallback={<div className="flex min-h-screen items-center justify-center" role="status">Loading page…</div>}>
            <Routes>
            {/* Public Routes */}
            <Route path="/" element={<PublicRoute><LandingPage /></PublicRoute>} />
            <Route path="/login" element={<PublicRoute><Login /></PublicRoute>} />
            <Route path="/register" element={<PublicRoute><Register /></PublicRoute>} />
            <Route path="/verify-email" element={<AccountEmailAction mode="verify" />} />
            <Route path="/reset-password" element={<AccountEmailAction mode="reset" />} />
            <Route path="/forgot-password" element={<AccountEmailAction mode="request-reset" />} />
            <Route path="/terms" element={<TermsPage />} />
            <Route path="/privacy" element={<PrivacyPage />} />

            {/* Protected Routes */}
            <Route path="/dashboard" element={<RoleRoute allowedRoles={['learner']}><Dashboard /></RoleRoute>} />
            <Route path="/academic-intelligence" element={<ProtectedRoute><AcademicIntelligenceCenter /></ProtectedRoute>} />
            <Route path="/career-guidance" element={<ProtectedRoute><CareerGuidanceView /></ProtectedRoute>} />
            <Route path="/library" element={<ProtectedRoute><DigitalLibrary /></ProtectedRoute>} />
            <Route path="/study-room" element={<ProtectedRoute><StudyRoom /></ProtectedRoute>} />
            <Route path="/group-study" element={<ProtectedRoute><GroupStudyHubView /></ProtectedRoute>} />
            <Route path="/study-schedule" element={<ProtectedRoute><StudyScheduleView /></ProtectedRoute>} />
            <Route path="/find-tutor" element={<ProtectedRoute><FindTutorView /></ProtectedRoute>} />
            <Route path="/tutor/apply" element={<ProtectedRoute><TutorApplicationView /></ProtectedRoute>} />
            <Route path="/live-classes" element={<ProtectedRoute><LiveClassesView /></ProtectedRoute>} />
            <Route path="/voice-chat" element={<ProtectedRoute><VoiceChat /></ProtectedRoute>} />
            <Route path="/content-manager" element={<ProtectedRoute><ContentManager /></ProtectedRoute>} />
            <Route path="/photo-solver" element={<ProtectedRoute><PhotoSolver /></ProtectedRoute>} />
            <Route path="/question-generator" element={<ProtectedRoute><QuestionPaperGenerator /></ProtectedRoute>} />

            {/* Role-Based Portals & Account Routes */}
            <Route path="/learner/dashboard" element={<RoleRoute allowedRoles={['learner']}><LearnerDashboardView /></RoleRoute>} />
            <Route path="/learner/subjects/:subjectId" element={<RoleRoute allowedRoles={['learner']}><LearnerSubjectWorkspace /></RoleRoute>} />
            <Route path="/teacher/dashboard" element={<RoleRoute allowedRoles={['teacher']}><TeacherDashboardView /></RoleRoute>} />
            <Route path="/principal/dashboard" element={<RoleRoute allowedRoles={['principal']}><PrincipalDashboardView /></RoleRoute>} />
            <Route path="/tutor/dashboard" element={<RoleRoute allowedRoles={['tutor']} standalone><TutorDashboardView /></RoleRoute>} />
            <Route path="/parent-connect" element={<RoleRoute allowedRoles={['parent', 'parent_guardian']}><ParentConnectPortal /></RoleRoute>} />
            <Route path="/school-admin" element={<RoleRoute allowedRoles={['principal', 'school_administrator']}><SchoolAdminPortal /></RoleRoute>} />
            <Route path="/governance" element={<RoleRoute allowedRoles={['district_admin', 'district_user', 'district_administrator', 'education_governance_official']}><DistrictGovernancePortal /></RoleRoute>} />
            <Route path="/settings" element={<ProtectedRoute><UserSettings /></ProtectedRoute>} />
            <Route path="/subscriptions" element={<ProtectedRoute><SubscriptionCheckoutPage /></ProtectedRoute>} />
            <Route path="/custom-cart" element={<ProtectedRoute><SubscriptionCheckoutPage /></ProtectedRoute>} />

            {/* Super Admin Command Centre Routes */}
            <Route path="/admin" element={<AdminRoute><AdminLayout /></AdminRoute>}>
              <Route index element={<Navigate to="dashboard" replace />} />
              <Route path="dashboard" element={<SuperAdminDashboard />} />
              <Route path="qa-command-centre" element={<QaCommandCentre />} />
              <Route path="identity/users" element={<UserDirectory />} />
              <Route path="identity/roles" element={<RolesPermissions />} />
              <Route path="finance/overview" element={<FinancialOverview />} />
              <Route path="finance/subscriptions" element={<SubscriptionManagement />} />
              <Route path="finance/plans" element={<PlansPricing />} />
              <Route path="finance/addons" element={<AddonsAllowances />} />
              <Route path="finance/cart" element={<ShoppingCart />} />
              <Route path="finance/licences" element={<LibraryLicences />} />
              <Route path="finance/payment-providers" element={<PaymentProviders />} />
              <Route path="finance/collections" element={<CollectionsSettlements />} />
              <Route path="finance/tax" element={<VatTaxGovernance />} />
              <Route path="finance/refunds" element={<RefundsCancellations />} />
              <Route path="finance/tutor-wallets" element={<TutorWallets />} />
              <Route path="finance/royalties" element={<PublisherRoyalties />} />
              <Route path="finance/opex" element={<OperatingExpenses />} />
              <Route path="finance/margins" element={<ProfitabilityMargins />} />
              <Route path="launch-gate/overview" element={<LaunchGateOverview />} />
              <Route path="launch-gate/requirements" element={<LaunchRequirements />} />
              <Route path="launch-gate/payment" element={<PaymentProviderApproval />} />
              <Route path="launch-gate/recurring" element={<RecurringPaymentTests />} />
              <Route path="launch-gate/refund" element={<RefundTests />} />
              <Route path="launch-gate/payout" element={<TutorPayoutApproval />} />
              <Route path="launch-gate/security" element={<SecurityPrivacyApproval />} />
              <Route path="launch-gate/backup" element={<BackupRecoveryApproval />} />
              <Route path="launch-gate/final" element={<FinalOwnerApproval />} />
              <Route path="system/health" element={<SystemHealth />} />
              <Route path="system/infrastructure" element={<InfrastructureOverview />} />
              <Route path="library/overview" element={<LibraryOverview />} />
              <Route path="library/catalogue" element={<BookCatalogue />} />
              <Route path="academic/frameworks" element={<CurriculumFrameworks />} />
              <Route path="academic/question-papers" element={<QuestionPaperGovernance />} />
              <Route path="institutional/schools" element={<SchoolCommandCentre />} />
              <Route path="institutional/districts" element={<DistrictGovernance />} />
              <Route path="live-learning/active" element={<ActiveClassrooms />} />
              <Route path="live-learning/tutors" element={<TutorOperations />} />
              <Route path="security/audit-records" element={<AuditRecords />} />
              <Route path="security/overview" element={<SecurityOverview />} />
              <Route path="ai/overview" element={<AiOverview />} />
              <Route path="communications/notifications" element={<NotificationCentre />} />
            </Route>

            {/* Catch all route */}
            <Route path="*" element={<NotFound />} />
            </Routes>
          </Suspense>
          <Toaster />
        </Router>
      </StudyProvider>
    </AuthProvider>
  );
}
