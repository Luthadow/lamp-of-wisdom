import React, { useState } from 'react';
import { Card, CardContent, CardHeader, CardTitle, CardDescription } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Badge } from '@/components/ui/badge';
import { Avatar, AvatarFallback } from '@/components/ui/avatar';
import {
  Video,
  Calendar,
  Clock,
  Users,
  Play,
  CheckCircle2,
  Sparkles,
  ArrowLeft,
  BookOpen
} from 'lucide-react';
import { useNavigate } from 'react-router-dom';
import { toast } from 'sonner';

interface LiveClass {
  id: string;
  title: string;
  educator: string;
  subject: string;
  date: string;
  time: string;
  duration: string;
  registeredCount: number;
  status: 'upcoming' | 'live' | 'completed';
  description: string;
}

const LIVE_CLASSES: LiveClass[] = [
  {
    id: 'lc_1',
    title: 'Grade 12 Calculus & Optimization Masterclass',
    educator: 'Prof. Sipho Dlamini',
    subject: 'Mathematics',
    date: 'Today',
    time: '16:00 SAST',
    duration: '90 mins',
    registeredCount: 342,
    status: 'live',
    description: 'Master rate of change, maximum/minimum word problems, and exam-style differential calculus questions.'
  },
  {
    id: 'lc_2',
    title: 'Physical Sciences: Organic Chemistry Reactions & Mechanisms',
    educator: 'Melissa Roberts, M.Sc.',
    subject: 'Physical Sciences',
    date: 'Tomorrow',
    time: '15:00 SAST',
    duration: '60 mins',
    registeredCount: 280,
    status: 'upcoming',
    description: 'Comprehensive walkthrough of esterification, addition, substitution, and elimination reactions.'
  },
  {
    id: 'lc_3',
    title: 'Life Sciences: Meiosis & Genetic Dihybrid Crosses',
    educator: 'Dr. Anika van der Merwe',
    subject: 'Life Sciences',
    date: 'Thursday',
    time: '17:00 SAST',
    duration: '75 mins',
    registeredCount: 215,
    status: 'upcoming',
    description: 'Step-by-step problem solving for genetic inheritance, pedigree charts, and mutations.'
  }
];

export default function LiveClassesView() {
  const navigate = useNavigate();
  const [classes, setClasses] = useState<LiveClass[]>(LIVE_CLASSES);

  const handleRegister = (id: string, title: string) => {
    toast.success(`Successfully registered for "${title}"! Reminders will be sent.`);
  };

  const handleJoinLive = (title: string) => {
    toast.success(`Entering live classroom: "${title}" via LiveKit secure streaming...`);
    navigate('/study-room');
  };

  return (
    <div className="space-y-6 text-[#11152B] font-sans">
      {/* Top Banner */}
      <div className="bg-[#11152B] text-white p-6 rounded-xl border-b-4 border-[#C9A34E] shadow-xl flex flex-col md:flex-row items-start md:items-center justify-between gap-4">
        <div className="space-y-1">
          <div className="flex items-center gap-2">
            <Button variant="ghost" size="sm" onClick={() => navigate('/dashboard')} className="text-white hover:bg-slate-800 text-xs p-0">
              <ArrowLeft className="h-4 w-4 mr-1 text-[#C9A34E]" /> Dashboard
            </Button>
            <Badge className="bg-[#44208C] text-[#C9A34E] border border-[#C9A34E]/30 text-[10px] uppercase font-bold">
              LIVE BROADCASTS
            </Badge>
          </div>
          <h1 className="text-xl md:text-2xl font-extrabold text-white flex items-center gap-2">
            <Video className="h-6 w-6 text-[#C9A34E]" />
            Live Masterclasses & Interactive Lectures
          </h1>
          <p className="text-xs text-slate-300">
            Join live broadcasts hosted by top examiners and professors with real-time Q&A.
          </p>
        </div>
      </div>

      {/* Classes Grid */}
      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
        {classes.map(cls => (
          <Card key={cls.id} className="bg-white border-slate-200 shadow-md hover:shadow-lg transition flex flex-col justify-between">
            <CardHeader className="p-5 pb-3">
              <div className="flex items-center justify-between mb-2">
                <Badge className="bg-purple-100 text-[#44208C] text-[10px] font-bold">{cls.subject}</Badge>
                {cls.status === 'live' ? (
                  <Badge className="bg-red-600 text-white font-bold text-[10px] animate-pulse">🔴 LIVE NOW</Badge>
                ) : (
                  <Badge variant="outline" className="text-slate-600 text-[10px]">{cls.date} • {cls.time}</Badge>
                )}
              </div>
              <CardTitle className="text-sm font-extrabold text-[#11152B] leading-snug">{cls.title}</CardTitle>
              <CardDescription className="text-xs text-slate-500 pt-1">Educator: <strong className="text-slate-700">{cls.educator}</strong></CardDescription>
            </CardHeader>

            <CardContent className="p-5 pt-0 space-y-4">
              <p className="text-xs text-slate-600 leading-relaxed">{cls.description}</p>

              <div className="flex items-center justify-between text-[11px] text-slate-500 pt-2 border-t">
                <span className="flex items-center gap-1"><Clock className="h-3.5 w-3.5" /> {cls.duration}</span>
                <span className="flex items-center gap-1"><Users className="h-3.5 w-3.5" /> {cls.registeredCount} Enrolled</span>
              </div>

              {cls.status === 'live' ? (
                <Button onClick={() => handleJoinLive(cls.title)} className="w-full bg-red-600 hover:bg-red-700 text-white text-xs font-bold shadow">
                  <Play className="h-3.5 w-3.5 mr-1.5 fill-current" /> Join Live Class Now
                </Button>
              ) : (
                <Button onClick={() => handleRegister(cls.id, cls.title)} className="w-full bg-[#44208C] hover:bg-[#33186B] text-white text-xs font-bold">
                  <Calendar className="h-3.5 w-3.5 mr-1.5 text-[#C9A34E]" /> Register for Masterclass
                </Button>
              )}
            </CardContent>
          </Card>
        ))}
      </div>
    </div>
  );
}
