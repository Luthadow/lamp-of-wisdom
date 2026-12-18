import React, { useState } from 'react';
import { BrowserRouter as Router, Routes, Route, Navigate } from 'react-router-dom';
import { Toaster } from '@/components/ui/sonner';
import { AuthProvider, useAuth } from '@/contexts/AuthContext';
import { StudyProvider } from '@/contexts/StudyContext';

// Pages
import LandingPage from '@/pages/Index';
import Login from '@/pages/Login';
import Register from '@/pages/Register';
import Dashboard from '@/pages/Dashboard';
import StudyRoom from '@/pages/StudyRoom';
import VoiceChat from '@/pages/VoiceChat';
import ContentManager from '@/pages/ContentManager';
import DigitalLibrary from '@/pages/DigitalLibrary';
import NotFound from '@/pages/NotFound';

// Features
import PhotoSolver from '@/components/features/PhotoSolver';
import QuestionPaperGenerator from '@/components/features/QuestionPaperGenerator';
import SuperAdminDashboard from '@/components/features/SuperAdminDashboard';
import AcademicIntelligenceCenter from '@/components/features/AcademicIntelligenceCenter';

// Layout Components
import Logo from '@/components/ui/logo';
import { Button } from '@/components/ui/button';
import { Avatar, AvatarFallback } from '@/components/ui/avatar';
import { 
  DropdownMenu, 
  DropdownMenuContent, 
  DropdownMenuItem, 
  DropdownMenuLabel, 
  DropdownMenuSeparator, 
  DropdownMenuTrigger 
} from '@/components/ui/dropdown-menu';
import { Bell, Search, Settings, User, LogOut, LayoutDashboard, BookOpen, Mic, Upload, Camera, FileText, ShieldCheck, Menu, X, Sparkles, Award, Heart, Target, ChevronDown, ChevronRight } from 'lucide-react';
import { Link, useLocation, useNavigate } from 'react-router-dom';
import { cn } from '@/lib/utils';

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

// Header Component
function Header({ onToggleMobileMenu, isMobileMenuOpen }: { onToggleMobileMenu: () => void; isMobileMenuOpen: boolean }) {
  const { user, logout } = useAuth();
  const navigate = useNavigate();

  const handleLogout = () => {
    logout();
    navigate('/');
  };

  const isOwner = isSuperAdminOrOwner(user);

  return (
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

          <Button variant="ghost" size="sm" className="hidden sm:inline-flex">
            <Search className="h-4 w-4 text-slate-500" />
          </Button>

          <Button variant="ghost" size="sm" className="hidden sm:inline-flex">
            <Bell className="h-4 w-4 text-slate-500" />
          </Button>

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
              <DropdownMenuItem>
                <User className="mr-2 h-4 w-4" />
                <span>Profile</span>
              </DropdownMenuItem>
              {isOwner && (
                <DropdownMenuItem onClick={() => navigate('/admin')}>
                  <ShieldCheck className="mr-2 h-4 w-4 text-[#44208C]" />
                  <span>Command Centre (/admin)</span>
                </DropdownMenuItem>
              )}
              <DropdownMenuItem>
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
  );
}

// Sidebar Component
function Sidebar({ isOpen, onClose }: { isOpen: boolean; onClose: () => void }) {
  const location = useLocation();
  const { user } = useAuth();
  const isOwner = isSuperAdminOrOwner(user);
  const isLearner = user?.role === 'learner';

  const [expandedGroup, setExpandedGroup] = useState<string | null>('HOME');

  const navGroups = [
    {
      group: 'HOME',
      icon: LayoutDashboard,
      items: [
        { name: 'Dashboard', href: '/dashboard', icon: LayoutDashboard },
        { name: 'Learning Activity', href: '/dashboard', icon: Sparkles }
      ]
    },
    {
      group: 'MY LEARNING',
      icon: Sparkles,
      items: [
        { name: 'Academic Profile', href: '/academic-intelligence', icon: Sparkles },
        { name: 'Study Rooms', href: '/study-room', icon: BookOpen }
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
      group: 'DIGITAL LIBRARY',
      icon: BookOpen,
      items: [
        { name: 'Discover Catalogue', href: '/library', icon: BookOpen },
        { name: 'My Bookshelf', href: '/library', icon: BookOpen }
      ]
    },
    {
      group: 'LIVE LEARNING',
      icon: BookOpen,
      items: [
        { name: 'Live Classes', href: '/study-room', icon: BookOpen },
        { name: 'Find a Tutor', href: '/study-room', icon: User }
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
      group: 'COMPETITIONS & ACHIEVEMENTS',
      icon: Award,
      items: [
        { name: 'Academic Competitions', href: '/academic-intelligence', icon: Award },
        { name: 'Leaderboards & Badges', href: '/academic-intelligence', icon: Award }
      ]
    },
    {
      group: 'ACADEMIC PROGRESS',
      icon: Sparkles,
      items: [
        { name: 'Mastery Ledger', href: '/academic-intelligence', icon: Sparkles },
        { name: 'Performance Reports', href: '/academic-intelligence', icon: FileText }
      ]
    },
    {
      group: 'CAREER & GUIDANCE',
      icon: Target,
      items: [
        { name: 'APS Calculator', href: '/academic-intelligence', icon: Target },
        { name: 'Global Career Pathways', href: '/academic-intelligence', icon: Target }
      ]
    },
    {
      group: 'ACCOUNT & SUPPORT',
      icon: Heart,
      items: [
        { name: 'Parent Connect', href: '/parent-connect', icon: Heart },
        { name: 'Account Settings', href: '/dashboard', icon: Settings }
      ]
    }
  ];

  if (!isLearner) {
    navGroups[1].items.push({ name: 'Content Manager', href: '/content-manager', icon: Upload });
  }

  if (isOwner) {
    navGroups.push({
      group: 'ADMINISTRATION',
      icon: ShieldCheck,
      items: [
        { name: 'Command Centre', href: '/admin', icon: ShieldCheck }
      ]
    });
  }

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
      <div
        className={cn(
          "fixed inset-y-0 left-0 z-40 w-64 bg-white border-r border-slate-200 pt-16 transition-transform duration-300 ease-in-out md:translate-x-0",
          isOpen ? "translate-x-0" : "-translate-x-full md:translate-x-0"
        )}
      >
        <div className="flex flex-col h-full">
          <nav className="flex-1 px-3 py-4 space-y-2 overflow-y-auto">
            {navGroups.map((group) => {
              const isExpanded = expandedGroup === group.group;
              const hasActiveChild = group.items.some(i => location.pathname === i.href);

              return (
                <div key={group.group} className="space-y-1 rounded-lg border border-slate-100 overflow-hidden shadow-2xs bg-white">
                  {/* Expandable Accordion Header */}
                  <button
                    type="button"
                    onClick={() => toggleGroup(group.group)}
                    className={cn(
                      "w-full flex items-center justify-between px-3 py-2 text-xs font-bold transition-all duration-150 rounded-md select-none",
                      hasActiveChild
                        ? "bg-purple-50 text-[#44208C] border-l-4 border-[#44208C]"
                        : "text-slate-800 hover:bg-slate-50"
                    )}
                  >
                    <div className="flex items-center gap-2">
                      <group.icon className={cn("h-4 w-4", hasActiveChild ? "text-[#44208C]" : "text-slate-500")} />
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
                            <item.icon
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
      </div>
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
        <main className="flex-1 md:ml-64 pt-16 p-4 sm:p-6 min-h-screen">
          {children}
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

function PublicRoute({ children }: { children: React.ReactNode }) {
  const { user, loading } = useAuth();
  
  if (loading) {
    return (
      <div className="min-h-screen flex items-center justify-center bg-[#F8F6F1]">
        <div className="animate-spin rounded-full h-16 w-16 border-b-2 border-[#44208C]"></div>
      </div>
    );
  }
  
  return user ? <Navigate to="/dashboard" /> : <>{children}</>;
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
            
            {/* Protected Routes */}
            <Route path="/dashboard" element={<ProtectedRoute><Dashboard /></ProtectedRoute>} />
            <Route path="/academic-intelligence" element={<ProtectedRoute><AcademicIntelligenceCenter /></ProtectedRoute>} />
            <Route path="/library" element={<ProtectedRoute><DigitalLibrary /></ProtectedRoute>} />
            <Route path="/study-room" element={<ProtectedRoute><StudyRoom /></ProtectedRoute>} />
            <Route path="/voice-chat" element={<ProtectedRoute><VoiceChat /></ProtectedRoute>} />
            <Route path="/content-manager" element={<ProtectedRoute><ContentManager /></ProtectedRoute>} />
            <Route path="/photo-solver" element={<ProtectedRoute><PhotoSolver /></ProtectedRoute>} />
            <Route path="/question-generator" element={<ProtectedRoute><QuestionPaperGenerator /></ProtectedRoute>} />

            {/* Super Admin Command Centre Route */}
            <Route path="/admin" element={<AdminRoute><SuperAdminDashboard /></AdminRoute>} />

            {/* Catch all route */}
            <Route path="*" element={<NotFound />} />
          </Routes>
          <Toaster />
        </Router>
      </StudyProvider>
    </AuthProvider>
  );
}
