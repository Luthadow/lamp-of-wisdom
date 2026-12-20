// Lamp of Wisdom™ — Dedicated Learner Dashboard with Identity Card & Progress Tracking

import React, { useState, useEffect } from 'react';
import { Card, CardContent, CardHeader, CardTitle, CardDescription } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Badge } from '@/components/ui/badge';
import { Avatar, AvatarFallback, AvatarImage } from '@/components/ui/avatar';
import { Sparkles, Copy, Share2, ShieldCheck, BookOpen, Award, CheckCircle2, Clock, Target, ArrowRight, Users } from 'lucide-react';
import { useAuth } from '@/contexts/AuthContext';
import { toast } from 'sonner';

export default function LearnerDashboardView() {
  const { user } = useAuth();
  const [learnerCode, setLearnerCode] = useState('LW-LRN-9F8A2B4C1D6E');
  const [isCopied, setIsCopied] = useState(false);

  useEffect(() => {
    // Generate deterministic or stored learner code based on user id/email
    if (user?.email) {
      const hash = user.email.split('').reduce((acc, char) => acc + char.charCodeAt(0), 0);
      setLearnerCode(`LW-LRN-${hash.toString(16).toUpperCase().padStart(12, '0')}`);
    }
  }, [user]);

  const handleCopyCode = () => {
    navigator.clipboard.writeText(learnerCode);
    setIsCopied(true);
    toast.success('Learner Identification Code copied to clipboard!');
    setTimeout(() => setIsCopied(false), 2500);
  };

  const handleShareCode = () => {
    if (navigator.share) {
      navigator.share({
        title: 'Lamp of Wisdom Learner Code',
        text: `My Lamp of Wisdom Learner ID is ${learnerCode}. Link securely in Parent Connect.`,
        url: window.location.origin
      }).catch(() => {});
    } else {
      handleCopyCode();
    }
  };

  return (
    <div className="space-y-6 text-[#11152B] font-sans">
      {/* Top Banner / Learner Identity Card */}
      <Card className="bg-gradient-to-r from-[#44208C] to-[#2B1359] text-white border-0 shadow-lg rounded-2xl overflow-hidden relative">
        <div className="absolute right-0 top-0 bottom-0 w-1/3 bg-[radial-gradient(circle_at_top_right,rgba(201,163,78,0.2),transparent_50%)] pointer-events-none" />
        <CardContent className="p-6 sm:p-8 flex flex-col md:flex-row items-start md:items-center justify-between gap-6 relative z-10">
          <div className="flex items-center gap-4 sm:gap-6">
            <Avatar className="h-20 w-20 sm:h-24 sm:w-24 border-4 border-[#C9A34E] shadow-md bg-white">
              <AvatarImage src={`https://api.dicebear.com/7.x/avataaars/svg?seed=${user?.name || 'Learner'}`} />
              <AvatarFallback className="text-2xl font-bold bg-[#44208C] text-white">
                {user?.name?.substring(0, 2).toUpperCase() || 'LW'}
              </AvatarFallback>
            </Avatar>
            <div className="space-y-1.5">
              <div className="flex items-center gap-2">
                <Badge className="bg-[#C9A34E] text-[#11152B] font-extrabold text-xs">
                  Verified Learner Profile
                </Badge>
                <Badge variant="outline" className="border-purple-300 text-purple-100 text-xs">
                  Grade 12 NSC / CAPS
                </Badge>
              </div>
              <h1 className="text-2xl sm:text-3xl font-extrabold tracking-tight">
                Welcome back, {user?.name || 'Scholar'}!
              </h1>
              <p className="text-purple-200 text-xs sm:text-sm">
                Access your secure learning universe, AI tutoring sessions, and academic mastery tools.
              </p>
            </div>
          </div>

          {/* Learner Identity Card Box */}
          <div className="bg-white/10 backdrop-blur-md p-4 rounded-xl border border-white/20 shadow-inner flex flex-col items-center sm:items-start gap-2 w-full md:w-auto">
            <span className="text-[11px] font-bold uppercase tracking-wider text-purple-200 flex items-center gap-1">
              <ShieldCheck className="h-3.5 w-3.5 text-[#C9A34E]" />
              Secure Learner Code
            </span>
            <div className="flex items-center gap-2 bg-black/30 px-3 py-2 rounded-lg border border-white/10 w-full justify-between">
              <span className="font-mono font-extrabold text-sm sm:text-base text-amber-300 tracking-wider">
                {learnerCode}
              </span>
              <div className="flex items-center gap-1">
                <Button
                  size="sm"
                  variant="ghost"
                  className="h-7 w-7 p-0 text-white hover:bg-white/20"
                  onClick={handleCopyCode}
                  title="Copy Code"
                >
                  <Copy className="h-4 w-4" />
                </Button>
                <Button
                  size="sm"
                  variant="ghost"
                  className="h-7 w-7 p-0 text-white hover:bg-white/20"
                  onClick={handleShareCode}
                  title="Share Code"
                >
                  <Share2 className="h-4 w-4" />
                </Button>
              </div>
            </div>
            <span className="text-[10px] text-purple-300 italic">
              Share this code with your verified parent or school principal to link accounts.
            </span>
          </div>
        </CardContent>
      </Card>

      {/* Quick Stats Grid */}
      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
        <Card className="bg-white border-slate-200 shadow-xs rounded-xl">
          <CardContent className="p-5 flex items-center justify-between">
            <div className="space-y-1">
              <p className="text-xs font-bold text-slate-500 uppercase">Mastery Average</p>
              <p className="text-2xl font-extrabold text-[#44208C]">82%</p>
              <p className="text-[11px] text-emerald-600 font-semibold flex items-center gap-1">
                <CheckCircle2 className="h-3 w-3" /> +4% this week
              </p>
            </div>
            <div className="p-3 bg-purple-50 rounded-xl text-[#44208C]">
              <Award className="h-6 w-6" />
            </div>
          </CardContent>
        </Card>

        <Card className="bg-white border-slate-200 shadow-xs rounded-xl">
          <CardContent className="p-5 flex items-center justify-between">
            <div className="space-y-1">
              <p className="text-xs font-bold text-slate-500 uppercase">Study Hours</p>
              <p className="text-2xl font-extrabold text-[#11152B]">14.5 hrs</p>
              <p className="text-[11px] text-slate-600 font-semibold flex items-center gap-1">
                <Clock className="h-3 w-3" /> 6 active sessions
              </p>
            </div>
            <div className="p-3 bg-amber-50 rounded-xl text-amber-700">
              <BookOpen className="h-6 w-6" />
            </div>
          </CardContent>
        </Card>

        <Card className="bg-white border-slate-200 shadow-xs rounded-xl">
          <CardContent className="p-5 flex items-center justify-between">
            <div className="space-y-1">
              <p className="text-xs font-bold text-slate-500 uppercase">AI Tutor Credits</p>
              <p className="text-2xl font-extrabold text-[#44208C]">28 / 30</p>
              <p className="text-[11px] text-purple-600 font-semibold">Active Plus Allowance</p>
            </div>
            <div className="p-3 bg-indigo-50 rounded-xl text-indigo-700">
              <Sparkles className="h-6 w-6" />
            </div>
          </CardContent>
        </Card>

        <Card className="bg-white border-slate-200 shadow-xs rounded-xl">
          <CardContent className="p-5 flex items-center justify-between">
            <div className="space-y-1">
              <p className="text-xs font-bold text-slate-500 uppercase">School Status</p>
              <p className="text-xl font-extrabold text-emerald-700">Verified</p>
              <p className="text-[11px] text-slate-600 font-semibold">Parktown Boys' High</p>
            </div>
            <div className="p-3 bg-emerald-50 rounded-xl text-emerald-700">
              <ShieldCheck className="h-6 w-6" />
            </div>
          </CardContent>
        </Card>
      </div>

      {/* Main Content Sections */}
      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        <div className="lg:col-span-2 space-y-6">
          <Card className="bg-white border-slate-200 shadow-xs rounded-2xl">
            <CardHeader className="border-b border-slate-100 pb-4">
              <div className="flex items-center justify-between">
                <div>
                  <CardTitle className="text-lg font-extrabold text-[#11152B]">Active Study Roadmap</CardTitle>
                  <CardDescription className="text-xs text-slate-500">Your AI-recommended curriculum progression for NSC/CAPS</CardDescription>
                </div>
                <Badge className="bg-purple-100 text-[#44208C] font-bold">Term 2 Progress</Badge>
              </div>
            </CardHeader>
            <CardContent className="p-6 space-y-4">
              <div className="space-y-3">
                <div className="p-4 bg-slate-50 rounded-xl border border-slate-200 flex items-center justify-between">
                  <div className="space-y-1">
                    <span className="text-xs font-bold text-[#44208C] uppercase">Mathematics • Calculus</span>
                    <h3 className="text-sm font-extrabold text-[#11152B]">Optimization & Rate of Change Problems</h3>
                  </div>
                  <Button size="sm" className="bg-[#44208C] hover:bg-[#33186B] text-white text-xs font-bold">
                    Continue <ArrowRight className="ml-1.5 h-3.5 w-3.5" />
                  </Button>
                </div>

                <div className="p-4 bg-slate-50 rounded-xl border border-slate-200 flex items-center justify-between">
                  <div className="space-y-1">
                    <span className="text-xs font-bold text-amber-700 uppercase">Physical Sciences • Chemistry</span>
                    <h3 className="text-sm font-extrabold text-[#11152B]">Chemical Equilibrium & Le Chatelier's Principle</h3>
                  </div>
                  <Button size="sm" variant="outline" className="border-slate-300 text-slate-700 text-xs font-bold">
                    Review <ArrowRight className="ml-1.5 h-3.5 w-3.5" />
                  </Button>
                </div>
              </div>
            </CardContent>
          </Card>
        </div>

        {/* Right Column: Linked Guardians & Teachers */}
        <div className="space-y-6">
          <Card className="bg-white border-slate-200 shadow-xs rounded-2xl">
            <CardHeader className="border-b border-slate-100 pb-4">
              <CardTitle className="text-base font-extrabold text-[#11152B]">Authorised Guardians</CardTitle>
              <CardDescription className="text-xs text-slate-500">Connected parents or legal guardians</CardDescription>
            </CardHeader>
            <CardContent className="p-6 space-y-4">
              <div className="flex items-center justify-between p-3 bg-purple-50 rounded-xl border border-purple-100">
                <div className="flex items-center gap-3">
                  <Avatar className="h-10 w-10 border border-purple-200">
                    <AvatarFallback className="bg-[#44208C] text-white font-bold text-xs">SN</AvatarFallback>
                  </Avatar>
                  <div>
                    <h4 className="text-xs font-extrabold text-[#11152B]">Grace Ndlovu</h4>
                    <p className="text-[11px] text-slate-500">Primary Guardian • Verified</p>
                  </div>
                </div>
                <Badge className="bg-emerald-100 text-emerald-800 text-[10px]">Active</Badge>
              </div>
            </CardContent>
          </Card>
        </div>
      </div>
    </div>
  );
}
