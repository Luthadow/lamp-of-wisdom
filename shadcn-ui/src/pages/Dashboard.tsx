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
  Gamepad2,
  Upload
} from 'lucide-react';
import { useAuth } from '@/contexts/AuthContext';
import { useStudy } from '@/contexts/StudyContext';
import { useNavigate } from 'react-router-dom';
import AnalyticsDashboard from '@/components/dashboard/AnalyticsDashboard';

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
  const currentStreak = Math.floor(Math.random() * 7) + 1; // Placeholder
  const avgSession = studySessions.length > 0 ? totalHours / studySessions.length * 60 : 0;

  const quickActions = [
    {
      title: 'Voice Tutor Chat',
      description: 'Talk with Ralph or Melisa AI tutors',
      icon: Mic,
      color: 'bg-gradient-to-r from-purple-500 to-pink-500',
      action: () => navigate('/voice-chat'),
      badge: 'NEW'
    },
    {
      title: 'Study Room',
      description: 'Interactive AI learning session',
      icon: MessageSquare,
      color: 'bg-gradient-to-r from-blue-500 to-cyan-500',
      action: () => navigate('/study-room')
    },
    {
      title: 'Content Manager',
      description: 'Upload & manage educational content',
      icon: Upload,
      color: 'bg-gradient-to-r from-green-500 to-emerald-500',
      action: () => navigate('/content-manager'),
      badge: 'NEW'
    },
    {
      title: 'Photo Solver',
      description: 'Upload problem photos for solutions',
      icon: Camera,
      color: 'bg-gradient-to-r from-orange-500 to-yellow-500',
      action: () => console.log('Photo solver coming soon!'),
      badge: 'SOON'
    },
    {
      title: 'Study Games',
      description: 'Gamified learning experience',
      icon: Gamepad2,
      color: 'bg-gradient-to-r from-red-500 to-pink-500',
      action: () => console.log('Study games coming soon!'),
      badge: 'SOON'
    }
  ];

  if (showAnalytics) {
    return (
      <div className="min-h-screen bg-gradient-to-br from-blue-50 via-white to-purple-50 p-6">
        <div className="max-w-7xl mx-auto">
          <div className="flex items-center justify-between mb-6">
            <h1 className="text-3xl font-bold bg-gradient-to-r from-blue-600 to-purple-600 bg-clip-text text-transparent">
              Analytics Dashboard
            </h1>
            <Button onClick={() => setShowAnalytics(false)} variant="outline">
              Back to Dashboard
            </Button>
          </div>
          <AnalyticsDashboard />
        </div>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-gradient-to-br from-blue-50 via-white to-purple-50 p-6">
      <div className="max-w-7xl mx-auto space-y-6">
        {/* Welcome Header */}
        <div className="text-center space-y-2">
          <h1 className="text-4xl font-bold bg-gradient-to-r from-blue-600 to-purple-600 bg-clip-text text-transparent">
            Welcome back, {user?.name || 'Student'}! 🎓
          </h1>
          <p className="text-lg text-muted-foreground">
            Ready to continue your learning journey with Lamp Of Wisdom?
          </p>
        </div>

        {/* Quick Actions */}
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-5 gap-4">
          {quickActions.map((action, index) => (
            <Card 
              key={index} 
              className="group hover:shadow-lg transition-all duration-300 cursor-pointer border-0 bg-white/80 backdrop-blur-sm"
              onClick={action.action}
            >
              <CardContent className="p-6">
                <div className="flex items-center justify-between mb-4">
                  <div className={`p-3 rounded-lg ${action.color} text-white group-hover:scale-110 transition-transform`}>
                    <action.icon className="h-6 w-6" />
                  </div>
                  {action.badge && (
                    <Badge variant={action.badge === 'NEW' ? 'default' : 'secondary'} className="text-xs">
                      {action.badge}
                    </Badge>
                  )}
                </div>
                <h3 className="font-semibold text-lg mb-2 group-hover:text-blue-600 transition-colors">
                  {action.title}
                </h3>
                <p className="text-sm text-muted-foreground">
                  {action.description}
                </p>
              </CardContent>
            </Card>
          ))}
        </div>

        {/* Stats Overview */}
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
          <Card className="bg-gradient-to-r from-blue-500 to-blue-600 text-white border-0">
            <CardContent className="p-6">
              <div className="flex items-center justify-between">
                <div>
                  <p className="text-blue-100 text-sm font-medium">Study Hours</p>
                  <p className="text-3xl font-bold">{totalHours.toFixed(1)}</p>
                </div>
                <Clock className="h-8 w-8 text-blue-200" />
              </div>
            </CardContent>
          </Card>

          <Card className="bg-gradient-to-r from-green-500 to-green-600 text-white border-0">
            <CardContent className="p-6">
              <div className="flex items-center justify-between">
                <div>
                  <p className="text-green-100 text-sm font-medium">Completed Topics</p>
                  <p className="text-3xl font-bold">{completedTopics}</p>
                </div>
                <Target className="h-8 w-8 text-green-200" />
              </div>
            </CardContent>
          </Card>

          <Card className="bg-gradient-to-r from-purple-500 to-purple-600 text-white border-0">
            <CardContent className="p-6">
              <div className="flex items-center justify-between">
                <div>
                  <p className="text-purple-100 text-sm font-medium">Study Streak</p>
                  <p className="text-3xl font-bold">{currentStreak} days</p>
                </div>
                <Award className="h-8 w-8 text-purple-200" />
              </div>
            </CardContent>
          </Card>

          <Card className="bg-gradient-to-r from-orange-500 to-orange-600 text-white border-0">
            <CardContent className="p-6">
              <div className="flex items-center justify-between">
                <div>
                  <p className="text-orange-100 text-sm font-medium">Avg Session</p>
                  <p className="text-3xl font-bold">{avgSession.toFixed(0)}m</p>
                </div>
                <TrendingUp className="h-8 w-8 text-orange-200" />
              </div>
            </CardContent>
          </Card>
        </div>

        <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
          {/* Today's Reminders */}
          <Card className="lg:col-span-1">
            <CardHeader>
              <CardTitle className="flex items-center gap-2">
                <Bell className="h-5 w-5" />
                Today's Reminders
              </CardTitle>
            </CardHeader>
            <CardContent>
              {todayReminders.length > 0 ? (
                <div className="space-y-3">
                  {todayReminders.slice(0, 3).map((reminder) => (
                    <div key={reminder.id} className="p-3 bg-blue-50 rounded-lg border-l-4 border-blue-500">
                      <p className="font-medium text-sm">{reminder.title}</p>
                      <p className="text-xs text-muted-foreground mt-1">{reminder.message}</p>
                    </div>
                  ))}
                  {todayReminders.length > 3 && (
                    <p className="text-sm text-muted-foreground text-center">
                      +{todayReminders.length - 3} more reminders
                    </p>
                  )}
                </div>
              ) : (
                <div className="text-center py-8">
                  <Calendar className="h-12 w-12 text-muted-foreground mx-auto mb-3" />
                  <p className="text-muted-foreground">No reminders for today</p>
                  <p className="text-sm text-muted-foreground">Great job staying on track! 🎉</p>
                </div>
              )}
            </CardContent>
          </Card>

          {/* Recent Progress */}
          <Card className="lg:col-span-2">
            <CardHeader>
              <div className="flex items-center justify-between">
                <CardTitle className="flex items-center gap-2">
                  <BookOpen className="h-5 w-5" />
                  Recent Progress
                </CardTitle>
                <Button 
                  variant="outline" 
                  size="sm"
                  onClick={() => setShowAnalytics(true)}
                  className="flex items-center gap-2"
                >
                  <BarChart3 className="h-4 w-4" />
                  View Analytics
                </Button>
              </div>
            </CardHeader>
            <CardContent>
              {progress.length > 0 ? (
                <div className="space-y-4">
                  {progress.slice(0, 4).map((item, index) => (
                    <div key={index} className="space-y-2">
                      <div className="flex items-center justify-between">
                        <div>
                          <p className="font-medium">{item.subjectId}</p>
                          <p className="text-sm text-muted-foreground">{item.topicId}</p>
                        </div>
                        <Badge variant={item.progressPercentage >= 80 ? "default" : "secondary"}>
                          {item.progressPercentage}%
                        </Badge>
                      </div>
                      <Progress value={item.progressPercentage} className="h-2" />
                    </div>
                  ))}
                  
                  <Separator />
                  
                  {lastSession && (
                    <div className="bg-gradient-to-r from-green-50 to-blue-50 p-4 rounded-lg">
                      <h4 className="font-medium text-sm mb-2">Last Study Session</h4>
                      <div className="grid grid-cols-2 gap-4 text-sm">
                        <div>
                          <p className="text-muted-foreground">Subject</p>
                          <p className="font-medium">{lastSession.subjectId}</p>
                        </div>
                        <div>
                          <p className="text-muted-foreground">Duration</p>
                          <p className="font-medium">{lastSession.duration} minutes</p>
                        </div>
                      </div>
                    </div>
                  )}
                </div>
              ) : (
                <div className="text-center py-8">
                  <BookOpen className="h-12 w-12 text-muted-foreground mx-auto mb-3" />
                  <p className="text-muted-foreground mb-2">No study progress yet</p>
                  <Button onClick={() => navigate('/study-room')} className="mt-2">
                    Start Your First Session
                  </Button>
                </div>
              )}
            </CardContent>
          </Card>
        </div>

        {/* Quick Tips */}
        <Card className="bg-gradient-to-r from-indigo-50 to-purple-50 border-indigo-200">
          <CardContent className="p-6">
            <div className="flex items-start gap-4">
              <div className="p-2 bg-indigo-500 text-white rounded-lg">
                <TrendingUp className="h-5 w-5" />
              </div>
              <div>
                <h3 className="font-semibold text-lg mb-2">💡 Study Tip of the Day</h3>
                <p className="text-muted-foreground">
                  Welcome to <strong>Lamp Of Wisdom</strong>! Try our new <strong>Content Manager</strong> to upload 
                  your study materials (PDFs, images, documents) and let our AI help you learn more effectively. 
                  Upload past papers, textbooks, or handwritten notes! 📚✨
                </p>
              </div>
            </div>
          </CardContent>
        </Card>
      </div>
    </div>
  );
}