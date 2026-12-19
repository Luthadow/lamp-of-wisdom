// Lamp of Wisdom™ — Principal School Command Centre & Oversight Dashboard

import React, { useState } from 'react';
import { Card, CardContent, CardHeader, CardTitle, CardDescription } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Badge } from '@/components/ui/badge';
import { Building2, ShieldCheck, Users, BookOpen, UserPlus, CheckCircle2, AlertCircle, Award, Search, ArrowRight } from 'lucide-react';
import { useAuth } from '@/contexts/AuthContext';
import { toast } from 'sonner';

export default function PrincipalDashboardView() {
  const { user } = useAuth();
  const [teacherCodeInput, setTeacherCodeInput] = useState('');
  const [learnerCodeInput, setLearnerCodeInput] = useState('');
  const [isLinkingTeacher, setIsLinkingTeacher] = useState(false);
  const [isLinkingLearner, setIsLinkingLearner] = useState(false);

  const handleLinkTeacher = (e: React.FormEvent) => {
    e.preventDefault();
    if (!teacherCodeInput.trim()) {
      toast.error('Please enter a valid Teacher Identification Code (e.g. LW-TCH-...)');
      return;
    }
    const code = teacherCodeInput.trim().toUpperCase();
    setIsLinkingTeacher(true);
    setTimeout(() => {
      setIsLinkingTeacher(false);
      setTeacherCodeInput('');
      toast.success(`Teacher code ${code} linked to school successfully and submitted for verification!`);
    }, 600);
  };

  const handleLinkLearner = (e: React.FormEvent) => {
    e.preventDefault();
    if (!learnerCodeInput.trim()) {
      toast.error('Please enter a valid Learner Identification Code (e.g. LW-LRN-...)');
      return;
    }
    const code = learnerCodeInput.trim().toUpperCase();
    setIsLinkingLearner(true);
    setTimeout(() => {
      setIsLinkingLearner(false);
      setLearnerCodeInput('');
      toast.success(`Learner code ${code} enrolled and linked to school successfully!`);
    }, 600);
  };

  return (
    <div className="space-y-6 text-[#11152B] font-sans">
      {/* Principal Header Banner */}
      <Card className="bg-gradient-to-r from-[#44208C] to-[#11152B] text-white border-0 shadow-lg rounded-2xl overflow-hidden relative">
        <div className="absolute right-0 top-0 bottom-0 w-1/3 bg-[radial-gradient(circle_at_top_right,rgba(201,163,78,0.2),transparent_50%)] pointer-events-none" />
        <CardContent className="p-6 sm:p-8 flex flex-col md:flex-row items-start md:items-center justify-between gap-6 relative z-10">
          <div className="space-y-2">
            <div className="flex items-center gap-2">
              <Badge className="bg-[#C9A34E] text-[#11152B] font-extrabold text-xs">
                Principal School Command Centre
              </Badge>
              <Badge variant="outline" className="border-purple-300 text-purple-100 text-xs">
                Parktown Boys' High School
              </Badge>
            </div>
            <h1 className="text-2xl sm:text-3xl font-extrabold tracking-tight">
              Institutional Oversight • {user?.name || 'Principal'}
            </h1>
            <p className="text-purple-200 text-xs sm:text-sm">
              Manage school-wide teachers, learner enrolments, academic oversight, and institutional reporting.
            </p>
          </div>

          <div className="bg-white/10 backdrop-blur-md p-4 rounded-xl border border-white/20 shadow-inner flex flex-col gap-2">
            <span className="text-[11px] font-bold uppercase tracking-wider text-[#C9A34E] flex items-center gap-1">
              <Building2 className="h-3.5 w-3.5" /> School Tenant ID
            </span>
            <span className="font-mono font-extrabold text-sm text-white">
              SCH-ZA-GP-PTB-001
            </span>
          </div>
        </CardContent>
      </Card>

      {/* Quick Stats Grid */}
      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
        <Card className="bg-white border-slate-200 shadow-xs rounded-xl">
          <CardContent className="p-5 flex items-center justify-between">
            <div className="space-y-1">
              <p className="text-xs font-bold text-slate-500 uppercase">Total Enrolled Learners</p>
              <p className="text-2xl font-extrabold text-[#44208C]">846</p>
              <p className="text-[11px] text-emerald-600 font-semibold flex items-center gap-1">
                <CheckCircle2 className="h-3 w-3" /> Active enrolments
              </p>
            </div>
            <div className="p-3 bg-purple-50 rounded-xl text-[#44208C]">
              <Users className="h-6 w-6" />
            </div>
          </CardContent>
        </Card>

        <Card className="bg-white border-slate-200 shadow-xs rounded-xl">
          <CardContent className="p-5 flex items-center justify-between">
            <div className="space-y-1">
              <p className="text-xs font-bold text-slate-500 uppercase">Verified Teachers</p>
              <p className="text-2xl font-extrabold text-[#11152B]">48 Staff</p>
              <p className="text-[11px] text-slate-600 font-semibold">SACE Verified</p>
            </div>
            <div className="p-3 bg-amber-50 rounded-xl text-amber-700">
              <ShieldCheck className="h-6 w-6" />
            </div>
          </CardContent>
        </Card>

        <Card className="bg-white border-slate-200 shadow-xs rounded-xl">
          <CardContent className="p-5 flex items-center justify-between">
            <div className="space-y-1">
              <p className="text-xs font-bold text-slate-500 uppercase">Active Classes</p>
              <p className="text-2xl font-extrabold text-[#44208C]">24 Classes</p>
              <p className="text-[11px] text-purple-600 font-semibold">Grades 8 through 12</p>
            </div>
            <div className="p-3 bg-indigo-50 rounded-xl text-indigo-700">
              <BookOpen className="h-6 w-6" />
            </div>
          </CardContent>
        </Card>

        <Card className="bg-white border-slate-200 shadow-xs rounded-xl">
          <CardContent className="p-5 flex items-center justify-between">
            <div className="space-y-1">
              <p className="text-xs font-bold text-slate-500 uppercase">School Average</p>
              <p className="text-2xl font-extrabold text-emerald-700">76.4%</p>
              <p className="text-[11px] text-emerald-600 font-semibold">+2.1% vs last term</p>
            </div>
            <div className="p-3 bg-emerald-50 rounded-xl text-emerald-700">
              <Award className="h-6 w-6" />
            </div>
          </CardContent>
        </Card>
      </div>

      {/* Code Linking Workflows */}
      <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
        {/* Link Teacher Card */}
        <Card className="bg-white border-slate-200 shadow-xs rounded-2xl">
          <CardHeader className="border-b border-slate-100 pb-4">
            <CardTitle className="text-base font-extrabold text-[#11152B] flex items-center gap-2">
              <UserPlus className="h-5 w-5 text-[#44208C]" /> Add Teacher to School
            </CardTitle>
            <CardDescription className="text-xs text-slate-500">
              Enter a teacher's secure identification code (e.g. LW-TCH-...) to link them to your institution.
            </CardDescription>
          </CardHeader>
          <CardContent className="p-6">
            <form onSubmit={handleLinkTeacher} className="space-y-4">
              <div className="space-y-2">
                <label className="text-xs font-bold text-slate-700">Teacher Identification Code</label>
                <Input
                  placeholder="LW-TCH-XXXXXXXXXXXX"
                  value={teacherCodeInput}
                  onChange={(e) => setTeacherCodeInput(e.target.value)}
                  className="font-mono uppercase"
                />
              </div>
              <Button type="submit" disabled={isLinkingTeacher} className="w-full bg-[#44208C] hover:bg-[#33186B] text-white font-bold text-xs">
                {isLinkingTeacher ? 'Linking Teacher...' : 'Initiate Teacher Relationship'}
              </Button>
            </form>
          </CardContent>
        </Card>

        {/* Link Learner Card */}
        <Card className="bg-white border-slate-200 shadow-xs rounded-2xl">
          <CardHeader className="border-b border-slate-100 pb-4">
            <CardTitle className="text-base font-extrabold text-[#11152B] flex items-center gap-2">
              <UserPlus className="h-5 w-5 text-[#C9A34E]" /> Enrol Learner to School
            </CardTitle>
            <CardDescription className="text-xs text-slate-500">
              Enter a learner's secure identification code (e.g. LW-LRN-...) to officially enrol them.
            </CardDescription>
          </CardHeader>
          <CardContent className="p-6">
            <form onSubmit={handleLinkLearner} className="space-y-4">
              <div className="space-y-2">
                <label className="text-xs font-bold text-slate-700">Learner Identification Code</label>
                <Input
                  placeholder="LW-LRN-XXXXXXXXXXXX"
                  value={learnerCodeInput}
                  onChange={(e) => setLearnerCodeInput(e.target.value)}
                  className="font-mono uppercase"
                />
              </div>
              <Button type="submit" disabled={isLinkingLearner} className="w-full bg-[#11152B] hover:bg-slate-900 text-white font-bold text-xs">
                {isLinkingLearner ? 'Enrolling Learner...' : 'Enrol Learner & Verify Enrolment'}
              </Button>
            </form>
          </CardContent>
        </Card>
      </div>
    </div>
  );
}
