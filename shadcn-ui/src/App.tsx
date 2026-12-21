import React, { useState } from 'react';
import { BrowserRouter as Router, Routes, Route, Navigate, Link, useLocation, useNavigate } from 'react-router-dom';
import { Toaster } from '@/components/ui/sonner';
import { AuthProvider, useAuth } from '@/contexts/AuthContext';
import { StudyProvider } from '@/contexts/StudyContext';

// Public Pages
import LandingPage from '@/pages/Index';
import Login from '@/pages/Login';
import Register from '@/pages/Register';
import { TermsPage, PrivacyPage } from '@/pages/LegalPages';
import NotFound from '@/pages/NotFound';

// Core Learning & Feature Pages
import Dashboard from '@/pages/Dashboard';
import StudyRoom from '@/pages/StudyRoom';
import VoiceChat from '@/pages/VoiceChat';
import ContentManager from '@/pages/ContentManager';
import DigitalLibrary from '@/pages/DigitalLibrary';
import PhotoSolver from '@/components/features/PhotoSolver';
import QuestionPaperGenerator from '@/components/features/QuestionPaperGenerator';
import AcademicIntelligenceCenter from '@/components/features/AcademicIntelligenceCenter';
import CareerGuidanceView from '@/components/features/CareerGuidanceView';
import GroupStudyHubView from '@/components/features/GroupStudyHubView';
import StudyScheduleView from '@/components/features/StudyScheduleView';
import FindTutorView from '@/components/features/FindTutorView';
import LiveClassesView from '@/components/features/LiveClassesView';

// Role-Based Portals & Account Pages
import ParentConnectPortal from '@/pages/ParentConnectPortal';
import SchoolAdminPortal from '@/pages/SchoolAdminPortal';
import DistrictGovernancePortal from '@/pages/DistrictGovernancePortal';
import UserSettings from '@/pages/UserSettings';
import SubscriptionCheckoutPage from '@/pages/SubscriptionCheckoutPage';
import SuperAdminDashboard from '@/components/features/SuperAdminDashboard';
import QaCommandCentre from '@/components/features/QaCommandCentre';
import LearnerDashboardView from '@/components/features/LearnerDashboardView';
import TeacherDashboardView from '@/components/features/TeacherDashboardView';
import PrincipalDashboardView from '@/components/features/PrincipalDashboardView';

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

// Global safeguard to ensure icon symbol is always present across dynamic imports and legacy references
if (typeof window !== 'undefined') {
  (window as any).Users = Users;
}

// Helper to check admin/owner access
function isSuperAdminOrOwner(user: { email?: string; role?: string } | null): boolean {
  if (!user) return false;
  const email = user.email?.trim().toLowerCase() || '';
  const role = user.role?.trim().toLowerCase() || '';

  return (
    role === 'owner' ||
    role === 'admin' ||
    role === 'super_admin' ||
    email === 'owner@lampofwisdom.com'
  );
}

// Header Component with Global Search & Notifications Drawer
function Header({ onToggleMobileMenu, isMobileMenuOpen }: { onToggleMobileMenu: () => void; isMobileMenuOpen: boolean }) {
  const { user, logout } = useAuth();
  const navigate = useNavigate();

  const [isSearchOpen, setIsSearchOpen] = useState(false);
  const [isNotificationsOpen, setIsNotificationsOpen] = useState(false);
  const [searchQuery, setSearchQuery] = useState('');

  const [notifications, setNotifications] = useState([
    { id: '1', title: 'Mathematics Study Reminder', message: 'Calculus optimization session scheduled today at 16:00.', time: '10m ago', read: false },
    { id: '2', title: 'New Exam Paper Published', message: 'Grade 12 Physical Sciences Prelim Paper 1 published.', time: '1h ago', read: false },
    { id: '3', title: 'Voice AI Minutes Updated', message: 'Monthly allowance refreshed: 30 minutes available.', time: '1d ago', read: true }
  ]);

  const handleLogout = () => {
    logout();
    navigate('/');
  };

  const markAllNotificationsRead = () => {
    setNotifications(prev => prev.map(n => ({ ...n, read: true })));
    toast.success('All notifications marked as read.');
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
              <DropdownMenuContent className="w-56" align="end" forceMount>
                <DropdownMenuLabel className="font-normal">
                  <div className="flex flex-col space-y-1">
                    <p className="text-sm font-medium leading-none">{user?.name}</p>
                    <p className="text-xs leading-none text-muted-foreground">
                      {user?.email}
                    </p>
                  </div>
                </DropdownMenuLabel>
                <DropdownMenuSeparator />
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
              Real-time study reminders, paper publications & guardian updates.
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
    </>
  );
}

// Sidebar Component
function Sidebar({ isOpen, onClose }: { isOpen: boolean; onClose: () => void }) {
  const location = useLocation();
  const { user } = useAuth();
  const isOwner = isSuperAdminOrOwner(user);
  const isLearner = user?.role === 'learner' || !user?.role;
  const isParent = user?.role === 'parent';
  const isPrincipal = user?.role === 'principal';
  const isDistrict = user?.role === 'district_user';

  const [expandedGroup, setExpandedGroup] = useState<string | null>('HOME');

  const getNavGroupsForRole = () => {
    const role = (user?.role || 'learner').toLowerCase();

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
            { name: 'Assigned Classes', href: '/teacher/dashboard', icon: Users },
            { name: 'Student Roster', href: '/teacher/dashboard', icon: Award }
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

    if (role === 'parent') {
      return [
        {
          group: 'PARENT PORTAL',
          icon: Heart,
          items: [
            { name: 'Parent Connect', href: '/parent-connect', icon: Heart },
            { name: 'Child Academic Overview', href: '/parent-connect', icon: Sparkles }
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

    if (role === 'principal') {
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
            { name: 'Teacher Roster', href: '/principal/dashboard', icon: Users },
            { name: 'Enrolled Learners', href: '/principal/dashboard', icon: Award }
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
            { name: 'Command Centre', href: '/admin', icon: ShieldCheck },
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
          { name: 'Practice Tests', href: '/question-generator', icon: FileText },
          { name: 'Question Generator', href: '/question-generator', icon: FileText }
        ]
      },
      {
        group: 'CAREER & GUIDANCE',
        icon: Target,
        items: [
          { name: 'APS Calculator', href: '/career-guidance', icon: Target },
          { name: 'Global Career Pathways', href: '/career-guidance', icon: Target }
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

  React.useEffect(() => {
    const activeGroupObj = navGroups.find(g => g.items.some(i => i.href === location.pathname));
    if (activeGroupObj) {
      setExpandedGroup(activeGroupObj.group);
    }
  }, [location.pathname]);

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
              const hasActiveChild = group.items.some(i => location.pathname === i.href);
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
                        const isActive = location.pathname === item.href;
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
    return <Navigate to="/dashboard" />;
  }

  return <Layout>{children}</Layout>;
}

function getRoleDestination(role?: string): string {
  const r = (role || 'learner').toLowerCase();
  switch (r) {
    case 'parent':
      return '/parent-connect';
    case 'learner':
      return '/learner/dashboard';
    case 'teacher':
      return '/teacher/dashboard';
    case 'principal':
      return '/principal/dashboard';
    case 'tutor':
      return '/study-room';
    case 'owner':
    case 'super_admin':
    case 'admin':
      return '/admin';
    default:
      return '/dashboard';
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
          <Routes>
            {/* Public Routes */}
            <Route path="/" element={<PublicRoute><LandingPage /></PublicRoute>} />
            <Route path="/login" element={<PublicRoute><Login /></PublicRoute>} />
            <Route path="/register" element={<PublicRoute><Register /></PublicRoute>} />
            <Route path="/terms" element={<TermsPage />} />
            <Route path="/privacy" element={<PrivacyPage />} />

            {/* Protected Routes */}
            <Route path="/dashboard" element={<ProtectedRoute><Dashboard /></ProtectedRoute>} />
            <Route path="/academic-intelligence" element={<ProtectedRoute><AcademicIntelligenceCenter /></ProtectedRoute>} />
            <Route path="/career-guidance" element={<ProtectedRoute><CareerGuidanceView /></ProtectedRoute>} />
            <Route path="/library" element={<ProtectedRoute><DigitalLibrary /></ProtectedRoute>} />
            <Route path="/study-room" element={<ProtectedRoute><StudyRoom /></ProtectedRoute>} />
            <Route path="/group-study" element={<ProtectedRoute><GroupStudyHubView /></ProtectedRoute>} />
            <Route path="/study-schedule" element={<ProtectedRoute><StudyScheduleView /></ProtectedRoute>} />
            <Route path="/find-tutor" element={<ProtectedRoute><FindTutorView /></ProtectedRoute>} />
            <Route path="/live-classes" element={<ProtectedRoute><LiveClassesView /></ProtectedRoute>} />
            <Route path="/voice-chat" element={<ProtectedRoute><VoiceChat /></ProtectedRoute>} />
            <Route path="/content-manager" element={<ProtectedRoute><ContentManager /></ProtectedRoute>} />
            <Route path="/photo-solver" element={<ProtectedRoute><PhotoSolver /></ProtectedRoute>} />
            <Route path="/question-generator" element={<ProtectedRoute><QuestionPaperGenerator /></ProtectedRoute>} />

            {/* Role-Based Portals & Account Routes */}
            <Route path="/learner/dashboard" element={<ProtectedRoute><LearnerDashboardView /></ProtectedRoute>} />
            <Route path="/teacher/dashboard" element={<ProtectedRoute><TeacherDashboardView /></ProtectedRoute>} />
            <Route path="/principal/dashboard" element={<ProtectedRoute><PrincipalDashboardView /></ProtectedRoute>} />
            <Route path="/parent-connect" element={<ProtectedRoute><ParentConnectPortal /></ProtectedRoute>} />
            <Route path="/school-admin" element={<ProtectedRoute><SchoolAdminPortal /></ProtectedRoute>} />
            <Route path="/governance" element={<ProtectedRoute><DistrictGovernancePortal /></ProtectedRoute>} />
            <Route path="/settings" element={<ProtectedRoute><UserSettings /></ProtectedRoute>} />
            <Route path="/subscriptions" element={<ProtectedRoute><SubscriptionCheckoutPage /></ProtectedRoute>} />
            <Route path="/custom-cart" element={<ProtectedRoute><SubscriptionCheckoutPage /></ProtectedRoute>} />

            {/* Super Admin Command Centre Route */}
            <Route path="/admin" element={<AdminRoute><SuperAdminDashboard /></AdminRoute>} />
            <Route path="/admin/qa-command-centre" element={<AdminRoute><QaCommandCentre /></AdminRoute>} />

            {/* Catch all route */}
            <Route path="*" element={<NotFound />} />
          </Routes>
          <Toaster />
        </Router>
      </StudyProvider>
    </AuthProvider>
  );
}
