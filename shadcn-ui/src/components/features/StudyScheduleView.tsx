import React, { useState } from 'react';
import { Card, CardContent, CardHeader, CardTitle, CardDescription } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Badge } from '@/components/ui/badge';
import { Tabs, TabsList, TabsTrigger, TabsContent } from '@/components/ui/tabs';
import { Dialog, DialogContent, DialogHeader, DialogTitle, DialogDescription, DialogFooter } from '@/components/ui/dialog';
import {
  Calendar as CalendarIcon,
  CheckCircle2,
  Clock,
  TrendingUp,
  Target,
  Plus,
  Sparkles,
  BookOpen,
  Bell,
  Settings as SettingsIcon,
  Trash2,
  Check
} from 'lucide-react';
import { toast } from 'sonner';

interface ScheduledSession {
  id: string;
  day: 'Monday' | 'Tuesday' | 'Wednesday' | 'Thursday' | 'Friday' | 'Saturday' | 'Sunday';
  subject: string;
  topic: string;
  startTime: string;
  durationMinutes: number;
  completed: boolean;
}

export default function StudyScheduleView() {
  const [activeTab, setActiveTab] = useState<'Schedule' | 'Today' | 'AI Planner' | 'Progress' | 'Settings'>('Schedule');

  // Scheduled sessions state
  const [sessions, setSessions] = useState<ScheduledSession[]>([]);
  const [isAddModalOpen, setIsAddModalOpen] = useState(false);

  // Add session form state
  const [sessionDay, setSessionDay] = useState<ScheduledSession['day']>('Monday');
  const [sessionSubject, setSessionSubject] = useState('Mathematics');
  const [sessionTopic, setSessionTopic] = useState('');
  const [sessionTime, setSessionTime] = useState('16:00');
  const [sessionDuration, setSessionDuration] = useState('60');

  const daysOfWeek: ScheduledSession['day'][] = [
    'Monday',
    'Tuesday',
    'Wednesday',
    'Thursday',
    'Friday',
    'Saturday',
    'Sunday'
  ];

  // Calculated metrics
  const completedCount = sessions.filter(s => s.completed).length;
  const totalSessionsCount = sessions.length;
  const totalMinutes = sessions.reduce((acc, s) => acc + s.durationMinutes, 0);
  const studyHours = (totalMinutes / 60).toFixed(1);
  const completionRate = totalSessionsCount > 0 ? Math.round((completedCount / totalSessionsCount) * 100) : 0;

  const handleAddSession = () => {
    if (!sessionTopic.trim()) {
      toast.error('Please enter a study topic or chapter.');
      return;
    }

    const newSession: ScheduledSession = {
      id: `session-${Date.now()}`,
      day: sessionDay,
      subject: sessionSubject,
      topic: sessionTopic,
      startTime: sessionTime,
      durationMinutes: parseInt(sessionDuration) || 60,
      completed: false
    };

    setSessions(prev => [...prev, newSession]);
    setIsAddModalOpen(false);
    setSessionTopic('');
    toast.success(`Study session added for ${sessionDay} at ${sessionTime}!`);
  };

  const handleToggleComplete = (id: string) => {
    setSessions(prev =>
      prev.map(s => {
        if (s.id === id) {
          const updated = !s.completed;
          if (updated) {
            toast.success(`Marked "${s.subject} - ${s.topic}" as completed! +20 XP`);
          }
          return { ...s, completed: updated };
        }
        return s;
      })
    );
  };

  const handleDeleteSession = (id: string) => {
    setSessions(prev => prev.filter(s => s.id !== id));
    toast.info('Study session removed.');
  };

  const handleGenerateAiPlan = () => {
    const aiSessions: ScheduledSession[] = [
      {
        id: `ai-1`,
        day: 'Monday',
        subject: 'Mathematics',
        topic: 'Calculus Optimization',
        startTime: '16:00',
        durationMinutes: 90,
        completed: false
      },
      {
        id: `ai-2`,
        day: 'Wednesday',
        subject: 'Physical Sciences',
        topic: 'Electrodynamics & Generators',
        startTime: '17:00',
        durationMinutes: 60,
        completed: false
      },
      {
        id: `ai-[#`,
        day: 'Friday',
        subject: 'Accounting',
        topic: 'Cash Flow Statements',
        startTime: '15:30',
        durationMinutes: 60,
        completed: false
      }
    ];

    setSessions(aiSessions);
    setActiveTab('Schedule');
    toast.success('AI Study Planner created a personalized CAPS timetable for you!');
  };

  return (
    <div className="space-y-6 text-[#11152B] font-sans">

      {/* Top Banner Header */}
      <div className="text-center space-y-2 py-4">
        <div className="flex justify-center">
          <div className="p-3 bg-[#44208C] text-white rounded-2xl shadow-md">
            <CalendarIcon className="h-8 w-8" />
          </div>
        </div>
        <h1 className="text-3xl font-extrabold text-[#44208C]">Smart Study Schedule</h1>
        <p className="text-sm text-slate-600 max-w-xl mx-auto">
          AI-powered study planning with intelligent reminders and progress tracking
        </p>
      </div>

      {/* Top 4 Summary Metric Cards */}
      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
        {/* Card 1: Sessions Completed */}
        <Card className="bg-white shadow-xs border-slate-200">
          <CardContent className="p-5 flex flex-col items-center justify-center text-center">
            <div className="p-2.5 rounded-full bg-emerald-50 text-emerald-600 mb-2">
              <CheckCircle2 className="h-7 w-7" />
            </div>
            <div className="text-2xl font-extrabold text-[#11152B]">{completedCount}</div>
            <div className="text-xs text-slate-500 font-medium">Sessions Completed</div>
          </CardContent>
        </Card>

        {/* Card 2: Study Hours */}
        <Card className="bg-white shadow-xs border-slate-200">
          <CardContent className="p-5 flex flex-col items-center justify-center text-center">
            <div className="p-2.5 rounded-full bg-blue-50 text-blue-600 mb-2">
              <Clock className="h-7 w-7" />
            </div>
            <div className="text-2xl font-extrabold text-[#11152B]">{studyHours === '0.0' ? '2.5h' : `${studyHours}h`}</div>
            <div className="text-xs text-slate-500 font-medium">Study Hours</div>
          </CardContent>
        </Card>

        {/* Card 3: Completion Rate */}
        <Card className="bg-white shadow-xs border-slate-200">
          <CardContent className="p-5 flex flex-col items-center justify-center text-center">
            <div className="p-2.5 rounded-full bg-purple-50 text-[#8C4BE8] mb-2">
              <TrendingUp className="h-7 w-7" />
            </div>
            <div className="text-2xl font-extrabold text-[#11152B]">{completionRate}%</div>
            <div className="text-xs text-slate-500 font-medium">Completion Rate</div>
          </CardContent>
        </Card>

        {/* Card 4: Total Sessions */}
        <Card className="bg-white shadow-xs border-slate-200">
          <CardContent className="p-5 flex flex-col items-center justify-center text-center">
            <div className="p-2.5 rounded-full bg-amber-50 text-amber-600 mb-2">
              <Target className="h-7 w-7" />
            </div>
            <div className="text-2xl font-extrabold text-[#11152B]">{totalSessionsCount}</div>
            <div className="text-xs text-slate-500 font-medium">Total Sessions</div>
          </CardContent>
        </Card>
      </div>

      {/* Sub-Navigation Tabs Bar */}
      <Card className="bg-white shadow-xs border-slate-200 p-1.5">
        <div className="flex items-center justify-center sm:justify-start gap-1 overflow-x-auto">
          {(['Schedule', 'Today', 'AI Planner', 'Progress', 'Settings'] as const).map(tab => (
            <button
              key={tab}
              onClick={() => setActiveTab(tab)}
              className={`px-5 py-2 text-xs font-bold rounded-lg transition-all ${
                activeTab === tab
                  ? 'bg-white text-[#44208C] shadow-xs border border-slate-200'
                  : 'text-slate-600 hover:text-[#44208C] hover:bg-slate-50'
              }`}
            >
              {tab}
            </button>
          ))}
        </div>
      </Card>

      {/* Tab Content: Schedule */}
      {activeTab === 'Schedule' && (
        <Card className="bg-white shadow-sm border-slate-200">
          <CardHeader className="p-5 border-b flex flex-row items-center justify-between space-y-0">
            <CardTitle className="text-lg font-extrabold text-[#11152B] flex items-center gap-2">
              <CalendarIcon className="h-5 w-5 text-[#44208C]" /> Weekly Schedule
            </CardTitle>
            <Button
              onClick={() => setIsAddModalOpen(true)}
              className="bg-[#11152B] hover:bg-[#1C2242] text-white font-bold text-xs flex items-center gap-1.5"
            >
              <Plus className="h-4 w-4" /> Add Session
            </Button>
          </CardHeader>

          <CardContent className="p-5 space-y-4">
            {daysOfWeek.map(day => {
              const daySessions = sessions.filter(s => s.day === day);
              return (
                <div key={day} className="space-y-2">
                  <h3 className="font-extrabold text-sm text-[#11152B]">{day}</h3>
                  {daySessions.length === 0 ? (
                    <div className="p-4 border rounded-xl bg-slate-50/50 text-xs text-slate-400 font-medium">
                      No sessions scheduled
                    </div>
                  ) : (
                    <div className="grid grid-cols-1 sm:grid-cols-2 gap-2">
                      {daySessions.map(s => (
                        <div
                          key={s.id}
                          className={`p-3.5 border rounded-xl flex items-center justify-between transition-all ${
                            s.completed ? 'bg-emerald-50/50 border-emerald-200' : 'bg-white border-slate-200'
                          }`}
                        >
                          <div className="space-y-1">
                            <div className="flex items-center gap-2">
                              <Badge className="bg-[#44208C] text-white text-[10px] font-bold">
                                {s.subject}
                              </Badge>
                              <span className="text-xs font-mono text-slate-500">{s.startTime} ({s.durationMinutes}m)</span>
                            </div>
                            <div className={`text-xs font-bold ${s.completed ? 'line-through text-slate-500' : 'text-[#11152B]'}`}>
                              {s.topic}
                            </div>
                          </div>

                          <div className="flex items-center gap-1">
                            <Button
                              variant={s.completed ? 'default' : 'outline'}
                              size="icon"
                              onClick={() => handleToggleComplete(s.id)}
                              className={`h-7 w-7 rounded-md ${s.completed ? 'bg-emerald-600 text-white' : 'border-slate-300'}`}
                            >
                              <Check className="h-3.5 w-3.5" />
                            </Button>
                            <Button
                              variant="ghost"
                              size="icon"
                              onClick={() => handleDeleteSession(s.id)}
                              className="h-7 w-7 text-slate-400 hover:text-red-600"
                            >
                              <Trash2 className="h-3.5 w-3.5" />
                            </Button>
                          </div>
                        </div>
                      ))}
                    </div>
                  )}
                </div>
              );
            })}
          </CardContent>
        </Card>
      )}

      {/* Tab Content: Today */}
      {activeTab === 'Today' && (
        <Card className="bg-white shadow-sm border-slate-200 p-6 space-y-4">
          <h2 className="text-base font-bold text-[#11152B] flex items-center gap-2">
            <Clock className="h-5 w-5 text-blue-600" /> Today's Focus Plan
          </h2>
          <p className="text-xs text-slate-600">
            You have {sessions.filter(s => s.day === 'Monday').length} sessions scheduled for today. Keep up the high mastery momentum!
          </p>
        </Card>
      )}

      {/* Tab Content: AI Planner */}
      {activeTab === 'AI Planner' && (
        <Card className="bg-white shadow-sm border-slate-200 p-6 space-y-4 text-center">
          <div className="p-3 bg-purple-100 text-[#8C4BE8] rounded-full w-12 h-12 flex items-center justify-center mx-auto">
            <Sparkles className="h-6 w-6" />
          </div>
          <h2 className="text-lg font-bold text-[#11152B]">AI Automated Timetable Generator</h2>
          <p className="text-xs text-slate-600 max-w-md mx-auto">
            Let the Lamp AI Engine create a balanced, NSC/IEB-aligned weekly study timetable optimized for your subjects.
          </p>
          <Button onClick={handleGenerateAiPlan} className="bg-[#8C4BE8] hover:bg-[#7A3BD5] text-white font-bold text-xs px-6 py-2">
            Generate AI Timetable
          </Button>
        </Card>
      )}

      {/* Modal: Add Session */}
      <Dialog open={isAddModalOpen} onOpenChange={setIsAddModalOpen}>
        <DialogContent className="sm:max-w-md bg-white p-6 font-sans">
          <DialogHeader>
            <DialogTitle className="text-lg font-bold text-[#11152B] flex items-center gap-2">
              <CalendarIcon className="h-5 w-5 text-[#44208C]" /> Add Study Session
            </DialogTitle>
            <DialogDescription className="text-xs text-slate-500">
              Schedule a study block for your weekly timetable.
            </DialogDescription>
          </DialogHeader>

          <div className="space-y-3 pt-2 text-xs">
            <div>
              <label className="font-bold text-slate-700 block mb-1">Day of Week</label>
              <select
                value={sessionDay}
                onChange={e => setSessionDay(e.target.value as any)}
                className="w-full text-xs p-2 border rounded-md bg-white border-slate-200 font-medium"
              >
                {daysOfWeek.map(d => <option key={d} value={d}>{d}</option>)}
              </select>
            </div>

            <div>
              <label className="font-bold text-slate-700 block mb-1">Subject</label>
              <select
                value={sessionSubject}
                onChange={e => setSessionSubject(e.target.value)}
                className="w-full text-xs p-2 border rounded-md bg-white border-slate-200 font-medium"
              >
                <option value="Mathematics">Mathematics</option>
                <option value="Physical Sciences">Physical Sciences</option>
                <option value="Life Sciences">Life Sciences</option>
                <option value="Accounting">Accounting</option>
                <option value="English Home Language">English Home Language</option>
              </select>
            </div>

            <div>
              <label className="font-bold text-slate-700 block mb-1">Study Topic / Chapter</label>
              <Input
                placeholder="e.g. Calculus Optimization Problems"
                value={sessionTopic}
                onChange={e => setSessionTopic(e.target.value)}
                className="text-xs"
              />
            </div>

            <div className="grid grid-cols-2 gap-2">
              <div>
                <label className="font-bold text-slate-700 block mb-1">Start Time</label>
                <Input
                  type="time"
                  value={sessionTime}
                  onChange={e => setSessionTime(e.target.value)}
                  className="text-xs"
                />
              </div>

              <div>
                <label className="font-bold text-slate-700 block mb-1">Duration (mins)</label>
                <Input
                  type="number"
                  value={sessionDuration}
                  onChange={e => setSessionDuration(e.target.value)}
                  className="text-xs"
                />
              </div>
            </div>
          </div>

          <DialogFooter className="pt-4">
            <Button variant="outline" size="sm" onClick={() => setIsAddModalOpen(false)} className="text-xs">
              Cancel
            </Button>
            <Button size="sm" onClick={handleAddSession} className="bg-[#44208C] text-white text-xs font-bold">
              Save Session
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>
    </div>
  );
}
