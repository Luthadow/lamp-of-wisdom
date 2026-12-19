// Lamp of Wisdom™ — Dedicated Teacher Dashboard with Teacher Identity Code & Class Management

import React, { useState, useEffect } from 'react';
import { Card, CardContent, CardHeader, CardTitle, CardDescription } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Badge } from '@/components/ui/badge';
import { Avatar, AvatarFallback, AvatarImage } from '@/components/ui/avatar';
import { ShieldCheck, Copy, Share2, BookOpen, Users, FileText, CheckCircle2, Award, ArrowRight, Plus } from 'lucide-react';
import { useAuth } from '@/contexts/AuthContext';
import { toast } from 'sonner';

export default function TeacherDashboardView() {
  const { user } = useAuth();
  const [teacherCode, setTeacherCode] = useState('LW-TCH-4C8B1E9F0A3D');
  const [isCopied, setIsCopied] = useState(false);

  useEffect(() => {
    if (user?.email) {
      const hash = user.email.split('').reduce((acc, char) => acc + char.charCodeAt(0), 0);
      setTeacherCode(`LW-TCH-${hash.toString(16).toUpperCase().padStart(12, '0')}`);
    }
  }, [user]);

  const handleCopyCode = () => {
    navigator.clipboard.writeText(teacherCode);
    setIsCopied(true);
    toast.success('Teacher Identification Code copied to clipboard!');
    setTimeout(() => setIsCopied(false), 2500);
  };

  return (
    <div className="space-y-6 text-[#11152B] font-sans">
      {/* Teacher Identity Banner */}
      <Card className="bg-gradient-to-r from-[#11152B] to-[#2B1359] text-white border-0 shadow-lg rounded-2xl overflow-hidden relative">
        <div className="absolute right-0 top-0 bottom-0 w-1/3 bg-[radial-gradient(circle_at_top_right,rgba(201,163,78,0.2),transparent_50%)] pointer-events-none" />
        <CardContent className="p-6 sm:p-8 flex flex-col md:flex-row items-start md:items-center justify-between gap-6 relative z-10">
          <div className="flex items-center gap-4 sm:gap-6">
            <Avatar className="h-20 w-20 sm:h-24 sm:w-24 border-4 border-[#C9A34E] shadow-md bg-white">
              <AvatarImage src={`https://api.dicebear.com/7.x/avataaars/svg?seed=${user?.name || 'Teacher'}`} />
              <AvatarFallback className="text-2xl font-bold bg-[#11152B] text-white">
                {user?.name?.substring(0, 2).toUpperCase() || 'LW'}
              </AvatarFallback>
            </Avatar>
            <div className="space-y-1.5">
              <div className="flex items-center gap-2">
                <Badge className="bg-[#C9A34E] text-[#11152B] font-extrabold text-xs">
                  Verified Educator Profile
                </Badge>
                <Badge variant="outline" className="border-slate-500 text-slate-200 text-xs">
                  SACE Registered
                </Badge>
              </div>
              <h1 className="text-2xl sm:text-3xl font-extrabold tracking-tight">
                Educator Portal • {user?.name || 'Teacher'}
              </h1>
              <p className="text-slate-300 text-xs sm:text-sm">
                Manage assigned classes, learner gradebooks, assessments, and school relationships.
              </p>
            </div>
          </div>

          {/* Teacher Identity Code Box */}
          <div className="bg-white/10 backdrop-blur-md p-4 rounded-xl border border-white/20 shadow-inner flex flex-col items-center sm:items-start gap-2 w-full md:w-auto">
            <span className="text-[11px] font-bold uppercase tracking-wider text-slate-300 flex items-center gap-1">
              <ShieldCheck className="h-3.5 w-3.5 text-[#C9A34E]" />
              Secure Teacher Code
            </span>
            <div className="flex items-center gap-2 bg-black/30 px-3 py-2 rounded-lg border border-white/10 w-full justify-between">
              <span className="font-mono font-extrabold text-sm sm:text-base text-amber-300 tracking-wider">
                {teacherCode}
              </span>
              <Button
                size="sm"
                variant="ghost"
                className="h-7 w-7 p-0 text-white hover:bg-white/20"
                onClick={handleCopyCode}
                title="Copy Code"
              >
                <Copy className="h-4 w-4" />
              </Button>
            </div>
            <span className="text-[10px] text-slate-300 italic">
              Share this code with your school principal to link your teacher account.
            </span>
          </div>
        </CardContent>
      </Card>

      {/* Quick Stats Grid */}
      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
        <Card className="bg-white border-slate-200 shadow-xs rounded-xl">
          <CardContent className="p-5 flex items-center justify-between">
            <div className="space-y-1">
              <p className="text-xs font-bold text-slate-500 uppercase">Assigned Classes</p>
              <p className="text-2xl font-extrabold text-[#44208C]">4 Classes</p>
              <p className="text-[11px] text-slate-600 font-semibold">Grade 10 & 12 Mathematics</p>
            </div>
            <div className="p-3 bg-purple-50 rounded-xl text-[#44208C]">
              <BookOpen className="h-6 w-6" />
            </div>
          </CardContent>
        </Card>

        <Card className="bg-white border-slate-200 shadow-xs rounded-xl">
          <CardContent className="p-5 flex items-center justify-between">
            <div className="space-y-1">
              <p className="text-xs font-bold text-slate-500 uppercase">Total Learners</p>
              <p className="text-2xl font-extrabold text-[#11152B]">142 Learners</p>
              <p className="text-[11px] text-emerald-600 font-semibold flex items-center gap-1">
                <CheckCircle2 className="h-3 w-3" /> 98% attendance avg
              </p>
            </div>
            <div className="p-3 bg-blue-50 rounded-xl text-blue-700">
              <Users className="h-6 w-6" />
            </div>
          </CardContent>
        </Card>

        <Card className="bg-white border-slate-200 shadow-xs rounded-xl">
          <CardContent className="p-5 flex items-center justify-between">
            <div className="space-y-1">
              <p className="text-xs font-bold text-slate-500 uppercase">Pending Submissions</p>
              <p className="text-2xl font-extrabold text-amber-700">18 Papers</p>
              <p className="text-[11px] text-slate-600 font-semibold">Awaiting teacher grading</p>
            </div>
            <div className="p-3 bg-amber-50 rounded-xl text-amber-700">
              <FileText className="h-6 w-6" />
            </div>
          </CardContent>
        </Card>

        <Card className="bg-white border-slate-200 shadow-xs rounded-xl">
          <CardContent className="p-5 flex items-center justify-between">
            <div className="space-y-1">
              <p className="text-xs font-bold text-slate-500 uppercase">School Status</p>
              <p className="text-xl font-extrabold text-emerald-700">Linked</p>
              <p className="text-[11px] text-slate-600 font-semibold">Parktown Boys' High</p>
            </div>
            <div className="p-3 bg-emerald-50 rounded-xl text-emerald-700">
              <ShieldCheck className="h-6 w-6" />
            </div>
          </CardContent>
        </Card>
      </div>

      {/* Classes & Roster Section */}
      <Card className="bg-white border-slate-200 shadow-xs rounded-2xl">
        <CardHeader className="border-b border-slate-100 pb-4 flex flex-row items-center justify-between">
          <div>
            <CardTitle className="text-lg font-extrabold text-[#11152B]">My Classes & Teaching Roster</CardTitle>
            <CardDescription className="text-xs text-slate-500">Manage active subject classes, assignments, and learner gradebooks</CardDescription>
          </div>
          <Button size="sm" className="bg-[#44208C] hover:bg-[#33186B] text-white font-bold text-xs">
            <Plus className="h-4 w-4 mr-1.5" /> Create New Class
          </Button>
        </CardHeader>
        <CardContent className="p-6">
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <div className="p-4 bg-slate-50 rounded-xl border border-slate-200 flex items-center justify-between">
              <div className="space-y-1">
                <Badge className="bg-[#44208C] text-white text-[10px]">Grade 12</Badge>
                <h3 className="text-sm font-extrabold text-[#11152B]">Mathematics P1 & P2 (Set A)</h3>
                <p className="text-xs text-slate-500">38 Enrolled Learners • Calculus & Algebra</p>
              </div>
              <Button size="sm" variant="outline" className="border-slate-300 text-slate-700 text-xs font-bold">
                View Roster <ArrowRight className="ml-1.5 h-3.5 w-3.5" />
              </Button>
            </div>

            <div className="p-4 bg-slate-50 rounded-xl border border-slate-200 flex items-center justify-between">
              <div className="space-y-1">
                <Badge className="bg-amber-600 text-white text-[10px]">Grade 10</Badge>
                <h3 className="text-sm font-extrabold text-[#11152B]">Core Mathematics (Class 10B)</h3>
                <p className="text-xs text-slate-500">34 Enrolled Learners • Functions & Geometry</p>
              </div>
              <Button size="sm" variant="outline" className="border-slate-300 text-slate-700 text-xs font-bold">
                View Roster <ArrowRight className="ml-1.5 h-3.5 w-3.5" />
              </Button>
            </div>
          </div>
        </CardContent>
      </Card>
    </div>
  );
}
