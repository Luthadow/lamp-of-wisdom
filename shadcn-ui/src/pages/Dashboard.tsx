import React, { useState } from 'react';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Badge } from '@/components/ui/badge';
import { Progress } from '@/components/ui/progress';
import { Separator } from '@/components/ui/separator';
import { 
  BookOpen, 
  Clock, 
  Target, 
  TrendingUp, 
  Calendar,
  Bell,
  Award,
  BarChart3,
  Mic,
  MessageSquare,
  Camera,
  FileText,
  Upload,
  ShieldCheck,
  Sparkles
} from 'lucide-react';
import { useAuth } from '@/contexts/AuthContext';
import { useStudy } from '@/contexts/StudyContext';
import { useNavigate } from 'react-router-dom';
import AnalyticsDashboard from '@/components/dashboard/AnalyticsDashboard';
import LampOfWisdomLogo from '@/components/common/LampOfWisdomLogo';

export default function Dashboard() {
  const { user } = useAuth();
  const { progress, getTodayReminders, getLastStudySession, studySessions } = useStudy();
  const navigate = useNavigate();
  const [showAnalytics, setShowAnalytics] = useState(false);

  const todayReminders = getTodayReminders();
  const lastSession = getLastStudySession();

  // Simple analytics calculation
  const totalHours = studySessions.reduce((total, session) => total + (session.duration || 0), 0) / 60;
  const completedTopics = progress.filter(p => p.progressPercentage >= 100).length;
  const currentStreak = Math.floor(Math.random() * 7) + 1;
  const avgSession = studySessions.length > 0 ? (totalHours / studySessions.length) * 60 : 0;

  const quickActions = [
    {
      title: 'Voice AI Tutor',
      description: 'Interactive voice study sessions with Ralph & Melisa',
      icon: Mic,
      color: 'bg-[#44208C] text-white',
      action: () => navigate('/voice-chat'),
      badge: 'VOICE AI'
    },
    {
      title: 'Smart Study Room',
      description: 'Adaptive curriculum study sessions & notes',
      icon: MessageSquare,
      color: 'bg-indigo-600 text-white',
      action: () => navigate('/study-room'),
      badge: 'INTERACTIVE'
    },
    {
      title: 'Photo Solver',
      description: 'Step-by-step mathematical & science solutions',
      icon: Camera,
      color: 'bg-amber-600 text-white',
      action: () => navigate('/photo-solver'),
      badge: 'VISION AI'
    },
    {
      title: 'Question Generator',
      description: 'Create custom CAPS & IEB exams and memoranda',
      icon: FileText,
      color: 'bg-blue-600 text-white',
      action: () => navigate('/question-generator'),
      badge: 'CAPS & IEB'
    },
    {
      title: 'Content Manager',
      description: 'Upload & manage study materials and past papers',
      icon: Upload,
      color: 'bg-purple-700 text-white',
      action: () => navigate('/content-manager'),
      badge: 'MATERIALS'
    }
  ];

  const mockAnalyticsData = {
    totalHoursThisWeek: totalHours,
    totalHoursAllTime: totalHours,
    averageSessionLength: avgSession,
    longestStreak: 7,
    currentStreak: currentStreak,
    topicsCompleted: completedTopics,
    totalTopics: Math.max(10, completedTopics + 5),
    strongTopics: progress.filter(p => p.progressPercentage >= 80).map(p => ({
      topicId: p.topicId,
      topicName: p.topicId,
      subject: p.subjectId,
      score: p.progressPercentage,
      timeSpent: 120,
      completionRate: p.progressPercentage / 100,
      lastStudied: new Date().toISOString()
    })),
    weakTopics: progress.filter(p => p.progressPercentage < 80).map(p => ({
      topicId: p.topicId,
      topicName: p.topicId,
      subject: p.subjectId,
      score: p.progressPercentage,
      timeSpent: 60,
      completionRate: p.progressPercentage / 100,
      lastStudied: new Date().toISOString()
    })),
    weeklyProgress: [
      { week: '2026-02-01', hoursStudied: 4.5, topicsLearned: 3 },
      { week: '2026-02-08', hoursStudied: 6.0, topicsLearned: 5 },
      { week: '2026-02-15', hoursStudied: totalHours, topicsLearned: completedTopics }
    ],
    upcomingChallenges: [
      { id: 'ch_1', title: 'Calculus Optimization Sprint', description: 'Solve 5 calculus optimization problems', subject: 'Mathematics', difficulty: 'hard' as const, dueDate: new Date(Date.now() + 86400000 * 2).toISOString(), reward: '100 XP + Calculus Badge', estimatedTime: 30 }
    ]
  };

  if (showAnalytics) {
    return (
      <div className="space-y-6 text-[#11152B] font-sans">
        <div className="flex items-center justify-between border-b border-slate-200 pb-4">
          <div className="flex items-center gap-3">
            <LampOfWisdomLogo height={44} />
            <h1 className="text-2xl font-bold text-[#44208C]">
              Learning Analytics & Governance Intelligence
            </h1>
          </div>
          <Button onClick={() => setShowAnalytics(false)} variant="outline">
            Back to Dashboard
          </Button>
        </div>
        <AnalyticsDashboard analytics={mockAnalyticsData} userName={user?.name || 'Learner'} />
      </div>
    );
  }

  return (
    <div className="space-y-6 text-[#11152B] font-sans">
        {/* Official Brand Header */}
        <div className="flex flex-col md:flex-row items-start md:items-center justify-between bg-white p-6 rounded-xl border border-slate-200 shadow-sm gap-4">
          <div className="space-y-1">
            <div className="flex items-center gap-2">
              <Badge className="bg-[#44208C] text-white">Learner Universe</Badge>
              <Badge variant="outline" className="border-amber-400 text-amber-800 bg-amber-50">
                CAPS / IEB / Cambridge
              </Badge>
            </div>
            <h1 className="text-3xl font-extrabold text-[#11152B]">
              Welcome back, {user?.name || 'Learner'}! 🎓
            </h1>
            <p className="text-sm text-slate-600">
              Lamp of Wisdom™ — Your smart learning companion for academic excellence.
            </p>
          </div>

          <div className="flex items-center gap-3">
            <Button
              className="bg-[#44208C] hover:bg-[#33186B] text-white"
              onClick={() => navigate('/study-room')}
            >
              <Sparkles className="h-4 w-4 mr-2 text-[#C9A34E]" />
              Start Study Session
            </Button>
          </div>
        </div>

        {/* Quick Actions Grid */}
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-5 gap-4">
          {quickActions.map((action, index) => (
            <Card 
              key={index} 
              className="group hover:shadow-md transition-all duration-200 cursor-pointer border border-slate-200 bg-white"
              onClick={action.action}
            >
              <CardContent className="p-5 flex flex-col justify-between h-full space-y-3">
                <div className="flex items-center justify-between">
                  <div className={`p-3 rounded-lg ${action.color} group-hover:scale-105 transition-transform`}>
                    <action.icon className="h-5 w-5" />
                  </div>
                  {action.badge && (
                    <Badge variant="secondary" className="text-[10px] bg-slate-100 text-slate-800 font-bold">
                      {action.badge}
                    </Badge>
                  )}
                </div>
                <div>
                  <h3 className="font-bold text-base text-[#11152B] group-hover:text-[#44208C] transition-colors">
                    {action.title}
                  </h3>
                  <p className="text-xs text-slate-500 mt-1">
                    {action.description}
                  </p>
                </div>
              </CardContent>
            </Card>
          ))}
        </div>

        {/* Stats Overview */}
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-5">
          <Card className="bg-[#44208C] text-white border-0 shadow-sm">
            <CardContent className="p-6">
              <div className="flex items-center justify-between">
                <div>
                  <p className="text-purple-200 text-xs font-semibold uppercase tracking-wider">Study Hours</p>
                  <p className="text-3xl font-extrabold">{totalHours.toFixed(1)} hrs</p>
                </div>
                <Clock className="h-8 w-8 text-[#C9A34E]" />
              </div>
            </CardContent>
          </Card>

          <Card className="bg-[#11152B] text-white border-0 shadow-sm">
            <CardContent className="p-6">
              <div className="flex items-center justify-between">
                <div>
                  <p className="text-slate-300 text-xs font-semibold uppercase tracking-wider">Completed Topics</p>
                  <p className="text-3xl font-extrabold">{completedTopics}</p>
                </div>
                <Target className="h-8 w-8 text-[#C9A34E]" />
              </div>
            </CardContent>
          </Card>

          <Card className="bg-white border border-slate-200 shadow-sm">
            <CardContent className="p-6">
              <div className="flex items-center justify-between">
                <div>
                  <p className="text-slate-500 text-xs font-semibold uppercase tracking-wider">Study Streak</p>
                  <p className="text-3xl font-extrabold text-[#44208C]">{currentStreak} days 🔥</p>
                </div>
                <Award className="h-8 w-8 text-amber-500" />
              </div>
            </CardContent>
          </Card>

          <Card className="bg-white border border-slate-200 shadow-sm">
            <CardContent className="p-6">
              <div className="flex items-center justify-between">
                <div>
                  <p className="text-slate-500 text-xs font-semibold uppercase tracking-wider">Avg Session</p>
                  <p className="text-3xl font-extrabold text-[#11152B]">{avgSession.toFixed(0)} mins</p>
                </div>
                <TrendingUp className="h-8 w-8 text-indigo-600" />
              </div>
            </CardContent>
          </Card>
        </div>

        <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
          {/* Today's Reminders */}
          <Card className="lg:col-span-1 border border-slate-200 bg-white">
            <CardHeader className="pb-3">
              <CardTitle className="flex items-center gap-2 text-base font-bold text-[#11152B]">
                <Bell className="h-4 w-4 text-[#44208C]" />
                Today's Reminders
              </CardTitle>
            </CardHeader>
            <CardContent>
              {todayReminders.length > 0 ? (
                <div className="space-y-3">
                  {todayReminders.slice(0, 3).map((reminder) => (
                    <div
                      key={reminder.id}
                      onClick={() => navigate('/study-room')}
                      className="p-3 bg-purple-50 hover:bg-purple-100 cursor-pointer transition-colors rounded-lg border-l-4 border-[#44208C]"
                    >
                      <p className="font-semibold text-sm text-[#11152B]">{reminder.title}</p>
                      <p className="text-xs text-slate-600 mt-1">{reminder.message}</p>
                    </div>
                  ))}
                  {todayReminders.length > 3 && (
                    <p className="text-xs text-slate-500 text-center">
                      +{todayReminders.length - 3} more reminders
                    </p>
                  )}
                </div>
              ) : (
                <div className="text-center py-8">
                  <Calendar className="h-10 w-10 text-slate-300 mx-auto mb-2" />
                  <p className="font-semibold text-slate-700 text-sm">No reminders for today</p>
                  <p className="text-xs text-slate-500 mt-1">Great job staying on track! 🎉</p>
                </div>
              )}
            </CardContent>
          </Card>

          {/* Recent Progress */}
          <Card className="lg:col-span-2 border border-slate-200 bg-white">
            <CardHeader className="pb-3">
              <div className="flex items-center justify-between">
                <CardTitle className="flex items-center gap-2 text-base font-bold text-[#11152B]">
                  <BookOpen className="h-4 w-4 text-[#44208C]" />
                  Curriculum & Subject Progress
                </CardTitle>
                <Button 
                  variant="outline" 
                  size="sm"
                  onClick={() => setShowAnalytics(true)}
                  className="flex items-center gap-2 text-xs"
                >
                  <BarChart3 className="h-3.5 w-3.5 text-[#44208C]" />
                  Analytics
                </Button>
              </div>
            </CardHeader>
            <CardContent>
              {progress.length > 0 ? (
                <div className="space-y-4">
                  {progress.slice(0, 4).map((item, index) => (
                    <div key={index} className="space-y-1.5">
                      <div className="flex items-center justify-between text-sm">
                        <div>
                          <p className="font-bold text-[#11152B]">{item.subjectId}</p>
                          <p className="text-xs text-slate-500">{item.topicId}</p>
                        </div>
                        <Badge className="bg-[#44208C] text-white">
                          {item.progressPercentage}%
                        </Badge>
                      </div>
                      <Progress value={item.progressPercentage} className="h-2 bg-slate-100" />
                    </div>
                  ))}
                  
                  <Separator />
                  
                  {lastSession && (
                    <div className="bg-purple-50 p-4 rounded-lg border border-purple-100">
                      <h4 className="font-bold text-xs text-[#44208C] uppercase tracking-wider mb-2">Last Study Session</h4>
                      <div className="grid grid-cols-2 gap-4 text-xs">
                        <div>
                          <p className="text-slate-500">Subject</p>
                          <p className="font-bold text-[#11152B]">{lastSession.subjectId}</p>
                        </div>
                        <div>
                          <p className="text-slate-500">Duration</p>
                          <p className="font-bold text-[#11152B]">{lastSession.duration} minutes</p>
                        </div>
                      </div>
                    </div>
                  )}
                </div>
              ) : (
                <div className="text-center py-8">
                  <BookOpen className="h-10 w-10 text-slate-300 mx-auto mb-2" />
                  <p className="font-semibold text-slate-700 text-sm mb-1">No study progress logged yet</p>
                  <Button onClick={() => navigate('/study-room')} className="bg-[#44208C] hover:bg-[#33186B] text-white text-xs mt-2">
                    Start Your First Session
                  </Button>
                </div>
              )}
            </CardContent>
          </Card>
        </div>

        {/* Official Platform Guidance */}
        <Card className="bg-gradient-to-r from-[#11152B] to-[#44208C] text-white border-0 shadow-sm">
          <CardContent className="p-6">
            <div className="flex items-start gap-4">
              <div className="p-3 bg-[#C9A34E] text-[#11152B] rounded-xl font-bold">
                💡
              </div>
              <div className="space-y-1">
                <h3 className="font-bold text-base text-[#C9A34E]">
                  Lamp of Wisdom™ — Academic Excellence Guidance
                </h3>
                <p className="text-xs text-slate-200 leading-relaxed">
                  Welcome to <strong>Lamp of Wisdom™</strong>! Explore <strong>Voice AI Tutors</strong> for interactive step-by-step tutoring,
                  <strong> Photo Solver</strong> for instant vision problem solving, and <strong>Question Paper Generator</strong> to create CAPS & IEB practice exams and marking memos. 📚✨
                </p>
              </div>
            </div>
          </CardContent>
        </Card>
    </div>
  );
}
