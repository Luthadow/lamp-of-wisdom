import React, { useState, useEffect, useMemo } from 'react';
import { Card, CardContent, CardHeader, CardTitle, CardDescription } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Badge } from '@/components/ui/badge';
import { ScrollArea } from '@/components/ui/scroll-area';
import { Input } from '@/components/ui/input';
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from '@/components/ui/table';
import {
  Video,
  DollarSign,
  Users,
  BookOpen,
  Calendar,
  Award,
  ShieldCheck,
  Activity,
  CheckCircle,
  FileText,
  Clock,
  Sparkles,
  ChevronDown,
  ChevronRight,
  Search,
  PanelLeftClose,
  PanelLeft,
  Bell,
  Wallet,
  Settings,
  HelpCircle,
  LogOut,
  Layers,
  GraduationCap,
  Building2
} from 'lucide-react';
import LampOfWisdomLogo from '@/components/common/LampOfWisdomLogo';
import { toast } from 'sonner';
import { apiFetch, apiUrl } from '@/lib/api';
import { useAuth } from '@/contexts/AuthContext';
import { useNavigate } from 'react-router-dom';
import TutorClassroomWorkspace from '@/components/features/TutorClassroomWorkspace';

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

interface TutorSession {
  sessionId: string;
  title: string;
  subjectName: string;
  grade: number;
  status: string;
  startsAtUtc: string;
  durationMinutes: number;
  admittedLearnerCount: number;
  maxLearners: number;
}

interface TutorLearner {
  assignmentId: string;
  learnerId: string;
  learnerName: string;
  subjectName: string;
  grade: number;
  curriculum: string;
  status: string;
  effectiveAtUtc: string;
}

interface TutorInvitation {
  invitationId: string;
  learnerId: string;
  subjectName: string;
  status: string;
}

const tutorNavCategories: NavCategory[] = [
  {
    id: 'dashboard',
    title: 'Dashboard',
    icon: Activity,
    items: [
      { id: 'dashboard_overview', name: 'Dashboard Overview' },
      { id: 'todays_schedule', name: "Today's Teaching Schedule" },
      { id: 'upcoming_classes', name: 'Upcoming Classes' },
      { id: 'teaching_activity', name: 'Teaching Activity' },
      { id: 'performance_overview', name: 'Performance Overview' },
      { id: 'notifications', name: 'Notifications' }
    ]
  },
  {
    id: 'my_teaching',
    title: 'My Teaching',
    icon: BookOpen,
    items: [
      { id: 'my_subjects', name: 'My Subjects' },
      { id: 'my_specialisations', name: 'My Specialisations' },
      { id: 'my_learners', name: 'My Learners' },
      { id: 'individual_tutoring', name: 'Individual Tutoring' },
      { id: 'group_tutoring', name: 'Group Tutoring' },
      { id: 'teaching_history', name: 'Teaching History' },
      { id: 'lesson_preparation', name: 'Lesson Preparation' }
    ]
  },
  {
    id: 'live_classroom',
    title: 'Live Classroom',
    icon: Video,
    items: [
      { id: 'live_classroom_overview', name: 'My Live Classes' },
      { id: 'start_live_class', name: 'Create Classroom' },
      { id: 'upcoming_live_classes', name: 'Upcoming Sessions' },
      { id: 'active_classrooms', name: 'Live Sessions' },
      { id: 'learner_invitations', name: 'Learner Invitations' },
      { id: 'assigned_learners', name: 'Assigned Learners' },
      { id: 'participant_list', name: 'Participant List' },
      { id: 'classroom_attendance', name: 'Attendance Register' },
      { id: 'classroom_history', name: 'Classroom History' },
      { id: 'session_diagnostics', name: 'Session Diagnostics' },
      { id: 'interactive_whiteboard', name: 'Interactive Whiteboard' },
      { id: 'classroom_polls', name: 'Classroom Polls & Quizzes' },
      { id: 'classroom_chat', name: 'Classroom Chat' },
      { id: 'shared_resources', name: 'Shared Resources' },
      { id: 'class_recordings', name: 'Class Recordings' }
    ]
  },
  {
    id: 'ai_teaching_studio',
    title: 'AI Teaching Studio',
    icon: Sparkles,
    items: [
      { id: 'ai_teaching_assistant', name: 'AI Teaching Assistant' },
      { id: 'ai_lesson_plans', name: 'AI Lesson Plans' },
      { id: 'ai_teaching_guides', name: 'AI Teaching Guides' },
      { id: 'ai_class_notes', name: 'AI Class Notes' },
      { id: 'ai_presentations', name: 'AI Presentations' },
      { id: 'ai_worksheets', name: 'AI Worksheets' },
      { id: 'ai_exercises', name: 'AI Exercises' },
      { id: 'ai_flashcards', name: 'AI Flashcards' },
      { id: 'ai_homework', name: 'AI Homework' },
      { id: 'ai_assessments', name: 'AI Assessments' },
      { id: 'ai_memoranda', name: 'AI Memoranda' }
    ]
  },
  {
    id: 'assessments_tools',
    title: 'Assessments & Academic Tools',
    icon: GraduationCap,
    items: [
      { id: 'question_paper_generator', name: 'Question Paper Generator' },
      { id: 'memorandum_generator', name: 'Memorandum Generator' },
      { id: 'assessment_management', name: 'Assessment Management' },
      { id: 'marking_centre', name: 'Marking Centre' },
      { id: 'learner_results', name: 'Learner Results' },
      { id: 'academic_progress', name: 'Academic Progress' },
      { id: 'mastery_learning_gaps', name: 'Mastery & Learning Gaps' },
      { id: 'assessment_history', name: 'Assessment History' }
    ]
  },
  {
    id: 'teaching_materials',
    title: 'Teaching Materials & Resources',
    icon: Layers,
    items: [
      { id: 'my_teaching_materials', name: 'My Teaching Materials' },
      { id: 'digital_library', name: 'Digital Library' },
      { id: 'curriculum_resources', name: 'Curriculum Resources' },
      { id: 'shared_teaching_resources', name: 'Shared Teaching Resources' },
      { id: 'learner_resource_assignments', name: 'Learner Resource Assignments' },
      { id: 'saved_materials', name: 'Saved Materials' }
    ]
  },
  {
    id: 'group_study_management',
    title: 'Group Study Management',
    icon: Users,
    items: [
      { id: 'my_study_groups', name: 'My Study Groups' },
      { id: 'create_study_group', name: 'Create Study Group' },
      { id: 'group_sessions', name: 'Group Sessions' },
      { id: 'group_materials', name: 'Group Materials' },
      { id: 'group_quizzes', name: 'Group Quizzes' },
      { id: 'group_attendance', name: 'Group Attendance' },
      { id: 'group_activity', name: 'Group Activity' }
    ]
  },
  {
    id: 'earnings_wallet',
    title: 'Earnings & Wallet',
    icon: DollarSign,
    items: [
      { id: 'wallet_overview', name: 'Wallet Overview' },
      { id: 'pending_earnings', name: 'Pending Earnings' },
      { id: 'confirmed_earnings', name: 'Confirmed Earnings' },
      { id: 'available_balance', name: 'Available Balance' },
      { id: 'reserved_earnings', name: 'Reserved Earnings' },
      { id: 'withdrawal_requests', name: 'Withdrawal Requests' },
      { id: 'payout_history', name: 'Payout History' },
      { id: 'earnings_statements', name: 'Earnings Statements' }
    ]
  },
  {
    id: 'performance_growth',
    title: 'Performance & Growth',
    icon: Award,
    items: [
      { id: 'tutor_ratings', name: 'Tutor Ratings' },
      { id: 'learner_reviews', name: 'Learner Reviews' },
      { id: 'teaching_statistics', name: 'Teaching Statistics' },
      { id: 'academic_impact', name: 'Academic Impact' },
      { id: 'teaching_quality_insights', name: 'Teaching Quality Insights' },
      { id: 'improvement_recommendations', name: 'Improvement Recommendations' }
    ]
  },
  {
    id: 'availability_scheduling',
    title: 'Availability & Scheduling',
    icon: Calendar,
    items: [
      { id: 'my_calendar', name: 'My Calendar' },
      { id: 'weekly_availability', name: 'Weekly Availability' },
      { id: 'booking_management', name: 'Booking Management' },
      { id: 'session_requests', name: 'Session Requests' },
      { id: 'rescheduling_cancellations', name: 'Rescheduling & Cancellations' },
      { id: 'teaching_preferences', name: 'Teaching Preferences' }
    ]
  },
  {
    id: 'communication_centre',
    title: 'Communication Centre',
    icon: Bell,
    items: [
      { id: 'notifications', name: 'Notifications' },
      { id: 'learner_messages', name: 'Learner Messages' },
      { id: 'parent_communication', name: 'Parent Communication' },
      { id: 'school_communication', name: 'School Communication' },
      { id: 'platform_announcements', name: 'Platform Announcements' },
      { id: 'message_history', name: 'Message History' }
    ]
  },
  {
    id: 'tutor_profile_settings',
    title: 'Tutor Profile & Settings',
    icon: Settings,
    items: [
      { id: 'professional_profile', name: 'Professional Profile' },
      { id: 'qualifications', name: 'Qualifications' },
      { id: 'verification_documents', name: 'Verification Documents' },
      { id: 'subjects_grades', name: 'Subjects & Grades' },
      { id: 'teaching_experience', name: 'Teaching Experience' },
      { id: 'profile_visibility', name: 'Profile Visibility' },
      { id: 'notification_preferences', name: 'Notification Preferences' },
      { id: 'privacy_security', name: 'Privacy & Security' },
      { id: 'help_support', name: 'Help & Support' },
      { id: 'sign_out', name: 'Sign Out' }
    ]
  }
];

export default function TutorDashboardView() {
  const { user, logout } = useAuth();
  const navigate = useNavigate();
  const tutorId = user?.id;
  const [activeSubId, setActiveSubId] = useState<string>('dashboard_overview');
  const [searchQuery, setSearchQuery] = useState<string>('');
  const [sidebarExpanded, setSidebarExpanded] = useState<boolean>(true);

  const [sessionsData, setSessionsData] = useState<TutorSession[] | null>(null);
  const [learnersData, setLearnersData] = useState<TutorLearner[] | null>(null);
  const [invitationsData, setInvitationsData] = useState<TutorInvitation[] | null>(null);
  const [dashboardLoading, setDashboardLoading] = useState(true);
  const [dashboardError, setDashboardError] = useState<string | null>(null);

  const [expandedCategories, setExpandedCategories] = useState<Record<string, boolean>>({
    dashboard: true,
    my_teaching: true,
    live_classroom: true,
    ai_teaching_studio: true,
    earnings_wallet: true
  });

  useEffect(() => {
    let active = true;

    const loadTutorWorkspace = async () => {
      setDashboardLoading(true);
      setDashboardError(null);
      setSessionsData(null);
      setLearnersData(null);
      setInvitationsData(null);

      if (!tutorId) {
        setDashboardError('Tutor account is not available.');
        setDashboardLoading(false);
        return;
      }

      try {
        const [sessionsResponse, assignmentsResponse, invitationsResponse] = await Promise.all([
          apiFetch(apiUrl('/api/v1/classroom/sessions/mine')),
          apiFetch(apiUrl('/api/v1/classroom/assignments/mine')),
          apiFetch(apiUrl('/api/v1/classroom/invitations/mine'))
        ]);

        const failures: string[] = [];
        if (!sessionsResponse.ok) failures.push(`sessions (${sessionsResponse.status})`);
        if (!assignmentsResponse.ok) failures.push(`assignments (${assignmentsResponse.status})`);
        if (!invitationsResponse.ok) failures.push(`invitations (${invitationsResponse.status})`);
        if (failures.length > 0) {
          throw new Error(`Tutor workspace request failed: ${failures.join(', ')}.`);
        }

        const [sessions, assignments, invitations] = await Promise.all([
          sessionsResponse.json() as Promise<TutorSession[]>,
          assignmentsResponse.json() as Promise<TutorLearner[]>,
          invitationsResponse.json() as Promise<TutorInvitation[]>
        ]);

        if (active) {
          setSessionsData(sessions);
          setLearnersData(assignments);
          setInvitationsData(invitations);
        }
      } catch (error) {
        console.error('Failed to load tutor classroom data.', error);
        const message = error instanceof Error ? error.message : 'Failed to load tutor classroom data.';
        if (active) {
          setDashboardError(message);
          toast.error(message);
        }
      } finally {
        if (active) setDashboardLoading(false);
      }
    };

    void loadTutorWorkspace();
    return () => {
      active = false;
    };
  }, [tutorId]);

  const upcomingSessions = useMemo(() => {
    const now = Date.now();
    return (sessionsData ?? [])
      .filter(session => session.status === 'SCHEDULED' && new Date(session.startsAtUtc).getTime() >= now)
      .sort((left, right) => Date.parse(left.startsAtUtc) - Date.parse(right.startsAtUtc));
  }, [sessionsData]);
  const activeLearners = (learnersData ?? []).filter(learner => learner.status === 'ACTIVE');
  const liveSessions = (sessionsData ?? []).filter(session => session.status === 'LIVE');
  const pendingInvitations = (invitationsData ?? []).filter(invitation => invitation.status === 'PENDING');
  const todaysSessions = (sessionsData ?? [])
    .filter(session => new Date(session.startsAtUtc).toDateString() === new Date().toDateString())
    .sort((left, right) => Date.parse(left.startsAtUtc) - Date.parse(right.startsAtUtc));

  const toggleCategory = (categoryId: string) => {
    setExpandedCategories(prev => ({ ...prev, [categoryId]: !prev[categoryId] }));
  };

  useEffect(() => {
    tutorNavCategories.forEach(cat => {
      if (cat.items.some(item => item.id === activeSubId)) {
        setExpandedCategories(prev => ({ ...prev, [cat.id]: true }));
      }
    });
  }, [activeSubId]);

  const filteredCategories = useMemo(() => {
    if (!searchQuery.trim()) return tutorNavCategories;
    const q = searchQuery.toLowerCase();
    return tutorNavCategories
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
    for (const cat of tutorNavCategories) {
      const found = cat.items.find(i => i.id === activeSubId);
      if (found) return found.name;
    }
    return 'Dashboard Overview';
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
                  TUTOR PORTAL
                </Badge>
                <Badge variant="outline" className="text-amber-400 bg-amber-950/40 border-amber-500/40 text-[10px] font-bold">
                  TUTOR ACCOUNT
                </Badge>
              </div>
            </div>
          ) : (
            <div className="mx-auto text-amber-400 font-extrabold text-sm">TUTOR</div>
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
                placeholder="Search teaching modules, learners..."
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
                            onClick={() => setActiveSubId(sub.id)}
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
                {user?.name?.slice(0, 2).toUpperCase() || 'TU'}
              </div>
              <div className="text-xs">
                <div className="font-bold text-white">{user?.name || 'Tutor'}</div>
                <div className="text-[10px] text-slate-400">Tutor workspace</div>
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
              <span className="text-[#44208C]">TUTOR COMMAND CENTRE</span>
              <span className="text-slate-300">/</span>
              <span>{activeItemName}</span>
            </h1>
            <Badge variant="outline" className="font-bold text-xs">
              {dashboardLoading ? 'Loading live tutor data' : dashboardError ? 'Tutor data unavailable' : 'Live tutor data'}
            </Badge>
          </div>

          <div className="flex items-center gap-3">
            <Button
              className="bg-[#44208C] hover:bg-[#33186B] text-white text-xs font-bold"
              size="sm"
              onClick={() => setActiveSubId('live_classroom_overview')}
            >
              <Video className="h-3.5 w-3.5 mr-1.5 text-[#C9A34E]" />
              Open Classroom Workspace
            </Button>
          </div>
        </header>

        <ScrollArea className="flex-1 p-6 bg-slate-50">
          <div className="max-w-7xl mx-auto space-y-6 pb-12">
            {dashboardError && (
              <div role="alert" className="rounded-lg border border-amber-200 bg-amber-50 p-4 text-sm text-amber-950">
                Tutor data is unavailable: {dashboardError}
              </div>
            )}

            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-5">
              <Card className="border-l-4 border-l-[#44208C] bg-white shadow-xs">
                <CardHeader className="pb-2">
                  <CardDescription className="flex items-center justify-between text-xs font-semibold uppercase tracking-wider text-slate-500">
                    Upcoming Classes
                    <Calendar className="h-4 w-4 text-[#44208C]" />
                  </CardDescription>
                  <CardTitle className="text-3xl font-extrabold text-[#11152B]">
                    {dashboardLoading ? '—' : dashboardError ? '—' : upcomingSessions.length}
                  </CardTitle>
                </CardHeader>
                <CardContent className="text-xs text-slate-600">
                  Scheduled from your classroom calendar
                </CardContent>
              </Card>

              <Card className="border-l-4 border-l-[#C9A34E] bg-white shadow-xs">
                <CardHeader className="pb-2">
                  <CardDescription className="flex items-center justify-between text-xs font-semibold uppercase tracking-wider text-slate-500">
                    Assigned Learners
                    <Users className="h-4 w-4 text-[#C9A34E]" />
                  </CardDescription>
                  <CardTitle className="text-3xl font-extrabold text-[#11152B]">
                    {dashboardLoading || dashboardError ? '—' : activeLearners.length}
                  </CardTitle>
                </CardHeader>
                <CardContent className="text-xs text-slate-600">
                  Active tutor–learner assignments
                </CardContent>
              </Card>

              <Card className="border-l-4 border-l-emerald-600 bg-white shadow-xs">
                <CardHeader className="pb-2">
                  <CardDescription className="flex items-center justify-between text-xs font-semibold uppercase tracking-wider text-slate-500">
                    Live Classes
                    <Video className="h-4 w-4 text-emerald-600" />
                  </CardDescription>
                  <CardTitle className="text-3xl font-extrabold text-[#11152B]">
                    {dashboardLoading || dashboardError ? '—' : liveSessions.length}
                  </CardTitle>
                </CardHeader>
                <CardContent className="text-xs text-slate-600">
                  Currently active classrooms
                </CardContent>
              </Card>

              <Card className="border-l-4 border-l-purple-600 bg-white shadow-xs">
                <CardHeader className="pb-2">
                  <CardDescription className="flex items-center justify-between text-xs font-semibold uppercase tracking-wider text-slate-500">
                    Notifications
                    <Bell className="h-4 w-4 text-purple-600" />
                  </CardDescription>
                  <CardTitle className="text-3xl font-extrabold text-[#11152B]">
                    {dashboardLoading || dashboardError ? '—' : pendingInvitations.length}
                  </CardTitle>
                </CardHeader>
                <CardContent className="text-xs text-slate-600">
                  Pending learner invitations
                </CardContent>
              </Card>
            </div>

            {/* Dynamic Active Workspace View */}
            <div className="space-y-6">
              {[
                'live_classroom_overview',
                'start_live_class',
                'upcoming_live_classes',
                'active_classrooms',
                'learner_invitations',
                'assigned_learners',
                'participant_list',
                'classroom_attendance',
                'classroom_history',
                'session_diagnostics'
              ].includes(activeSubId) ? (
                <TutorClassroomWorkspace />
              ) : ['dashboard_overview', 'todays_schedule', 'upcoming_classes'].includes(activeSubId) ? (
                <div className="grid gap-5 xl:grid-cols-2">
                  <Card className="bg-white">
                    <CardHeader>
                      <CardTitle className="flex items-center gap-2 text-lg font-bold text-[#11152B]">
                        <Calendar className="h-5 w-5 text-[#44208C]" />
                        {activeSubId === 'todays_schedule' ? "Today's Classes" : 'Upcoming Classes'}
                      </CardTitle>
                      <CardDescription>Sessions loaded from your production classroom schedule.</CardDescription>
                    </CardHeader>
                    <CardContent className="space-y-3">
                      {dashboardLoading ? (
                        <p role="status" className="text-sm text-slate-600">Loading your sessions…</p>
                      ) : dashboardError ? (
                        <p className="text-sm text-slate-600">Schedule data could not be loaded.</p>
                      ) : (activeSubId === 'todays_schedule' ? todaysSessions : upcomingSessions).length > 0 ? (
                        (activeSubId === 'todays_schedule' ? todaysSessions : upcomingSessions).map(session => (
                          <div key={session.sessionId} className="flex flex-wrap items-center justify-between gap-3 rounded-lg border p-3">
                            <div>
                              <p className="font-semibold text-[#11152B]">{session.title}</p>
                              <p className="text-sm text-slate-600">
                                {session.subjectName} · Grade {session.grade} · {new Date(session.startsAtUtc).toLocaleString()}
                              </p>
                            </div>
                            <Badge variant="outline">{session.status}</Badge>
                          </div>
                        ))
                      ) : (
                        <div className="rounded-lg border border-dashed p-5 text-sm text-slate-600">
                          <p>No classes are scheduled for this view.</p>
                          <Button className="mt-3 bg-[#44208C] text-white hover:bg-[#33186B]" onClick={() => setActiveSubId('start_live_class')}>
                            Schedule a class
                          </Button>
                        </div>
                      )}
                    </CardContent>
                  </Card>

                  <Card className="bg-white">
                    <CardHeader>
                      <CardTitle className="flex items-center gap-2 text-lg font-bold text-[#11152B]">
                        <Users className="h-5 w-5 text-[#44208C]" />
                        Active Learners
                      </CardTitle>
                      <CardDescription>Official learner assignments and pending invitations.</CardDescription>
                    </CardHeader>
                    <CardContent className="space-y-3">
                      {dashboardLoading ? (
                        <p role="status" className="text-sm text-slate-600">Loading learner assignments…</p>
                      ) : dashboardError ? (
                        <p className="text-sm text-slate-600">Learner data could not be loaded.</p>
                      ) : activeLearners.length > 0 ? (
                        activeLearners.slice(0, 5).map(learner => (
                          <div key={learner.assignmentId} className="flex items-center justify-between gap-3 rounded-lg border p-3">
                            <div>
                              <p className="font-semibold text-[#11152B]">{learner.learnerName}</p>
                              <p className="text-sm text-slate-600">
                                {learner.subjectName} · Grade {learner.grade} · {learner.curriculum}
                              </p>
                            </div>
                            <Badge variant="outline">{learner.status}</Badge>
                          </div>
                        ))
                      ) : (
                        <div className="rounded-lg border border-dashed p-5 text-sm text-slate-600">
                          <p>No active learner assignments yet.</p>
                          <Button className="mt-3 bg-[#44208C] text-white hover:bg-[#33186B]" onClick={() => setActiveSubId('learner_invitations')}>
                            Manage learner invitations
                          </Button>
                        </div>
                      )}
                      {!dashboardLoading && !dashboardError && pendingInvitations.length > 0 && (
                        <p className="text-sm text-amber-800">
                          {pendingInvitations.length} learner invitation{pendingInvitations.length === 1 ? '' : 's'} awaiting a response.
                        </p>
                      )}
                    </CardContent>
                  </Card>
                </div>
              ) : activeSubId.startsWith('live_classroom') || activeSubId.startsWith('classroom_') ? (
                <Card className="border-amber-200 bg-amber-50">
                  <CardHeader>
                    <CardTitle>{activeItemName} is unavailable</CardTitle>
                    <CardDescription>
                      This classroom feature is not connected to a persisted service yet. Existing session and admission data remains available in the classroom workspace.
                    </CardDescription>
                  </CardHeader>
                </Card>
              ) : activeSubId.includes('wallet') || activeSubId.includes('earnings') || activeSubId.includes('balance') || activeSubId.includes('withdrawal') || activeSubId.includes('payout') ? (
                <Card className="bg-white">
                  <CardHeader>
                    <CardTitle className="text-lg font-bold text-[#11152B] flex items-center justify-between">
                      <span className="flex items-center gap-2">
                        <DollarSign className="h-5 w-5 text-emerald-600" />
                        Tutor Earnings & Wallet
                      </span>
                      <Button
                        size="sm"
                        className="bg-emerald-600 text-white hover:bg-emerald-700 font-bold"
                        disabled
                        title="Payout provider integration is not configured."
                      >
                        Payouts unavailable
                      </Button>
                    </CardTitle>
                    <CardDescription className="text-xs text-slate-500">
                      Earnings and payout history are unavailable until a durable tutor ledger and verified payout provider are connected.
                    </CardDescription>
                  </CardHeader>
                  <CardContent>
                    <p className="rounded-lg border border-amber-200 bg-amber-50 p-4 text-sm text-amber-950">
                      No earnings or payout figures are shown because production does not yet have a verified tutor compensation ledger.
                    </p>
                  </CardContent>
                </Card>
              ) : activeSubId.includes('ai_') ? (
                <Card className="bg-white">
                  <CardHeader>
                    <CardTitle className="text-lg font-bold text-[#11152B] flex items-center gap-2">
                      <Sparkles className="h-5 w-5 text-purple-600" />
                      AI Teaching Studio: {activeItemName}
                    </CardTitle>
                    <CardDescription className="text-xs text-slate-500">
                      AI generation is unavailable in production until it is connected to the metered AI service.
                    </CardDescription>
                  </CardHeader>
                  <CardContent>
                    <p className="rounded-lg border border-amber-200 bg-amber-50 p-4 text-sm text-amber-950">
                      This workspace is visible, but its generate action is disabled until production has a metered provider connection.
                    </p>
                  </CardContent>
                </Card>
              ) : activeSubId.includes('my_learners') ? (
                <Card className="bg-white">
                  <CardHeader>
                    <CardTitle className="text-lg font-bold text-[#11152B] flex items-center gap-2">
                      <Users className="h-5 w-5 text-[#44208C]" />
                      My Assigned Learners ({dashboardLoading || dashboardError ? '—' : activeLearners.length})
                    </CardTitle>
                    <CardDescription className="text-xs text-slate-500">Active learner assignments from the production classroom service.</CardDescription>
                  </CardHeader>
                  <CardContent>
                    <Table>
                      <TableHeader>
                        <TableRow>
                          <TableHead>Learner Name</TableHead>
                          <TableHead>Subject</TableHead>
                          <TableHead>Grade</TableHead>
                          <TableHead>Curriculum</TableHead>
                          <TableHead>Status</TableHead>
                          <TableHead>Assigned Since</TableHead>
                        </TableRow>
                      </TableHeader>
                      <TableBody>
                        {dashboardLoading ? (
                          <TableRow><TableCell colSpan={6} className="text-center text-slate-500">Loading learner assignments…</TableCell></TableRow>
                        ) : dashboardError ? (
                          <TableRow><TableCell colSpan={6} className="text-center text-slate-500">Learner data could not be loaded.</TableCell></TableRow>
                        ) : activeLearners.length === 0 ? (
                          <TableRow><TableCell colSpan={6} className="text-center text-slate-500">No active learner assignments yet. Use the classroom workspace to invite an officially enrolled learner.</TableCell></TableRow>
                        ) : activeLearners.map(learner => (
                          <TableRow key={learner.assignmentId}>
                            <TableCell className="font-bold text-[#11152B]">{learner.learnerName}</TableCell>
                            <TableCell>{learner.subjectName}</TableCell>
                            <TableCell>Grade {learner.grade}</TableCell>
                            <TableCell>{learner.curriculum}</TableCell>
                            <TableCell><Badge variant="outline">{learner.status}</Badge></TableCell>
                            <TableCell>{new Date(learner.effectiveAtUtc).toLocaleDateString()}</TableCell>
                          </TableRow>
                        ))}
                      </TableBody>
                    </Table>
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
                      {activeItemName} is not connected to a live tutor service yet.
                    </CardDescription>
                  </CardHeader>
                  <CardContent className="space-y-4 text-xs">
                    <div className="p-4 border rounded-xl bg-slate-50 space-y-2">
                      <div className="font-bold text-[#11152B] text-sm">Active Tutoring Scope</div>
                      <p className="text-slate-600">
                        No live data or actions are available for this module yet.
                      </p>
                      <div className="pt-2 flex items-center gap-3">
                        <Button
                          size="sm"
                          disabled
                          title="This module is not connected to a backend service."
                          className="bg-slate-200 text-slate-600"
                        >
                          Module unavailable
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
