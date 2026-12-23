// Lamp of Wisdom™ — Dedicated Learner Dashboard with Identity Card & Progress Tracking

import React from 'react';
import { Card, CardContent, CardHeader, CardTitle, CardDescription } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Badge } from '@/components/ui/badge';
import { Avatar, AvatarFallback, AvatarImage } from '@/components/ui/avatar';
import { Sparkles, Copy, Share2, ShieldCheck, BookOpen, Award, CheckCircle2, Clock, Target, ArrowRight, Users } from 'lucide-react';
import { useAuth } from '@/contexts/AuthContext';
import { toast } from 'sonner';
import { useNavigate } from 'react-router-dom';

export default function LearnerDashboardView() {
  const { user } = useAuth();
  const navigate = useNavigate();
  const learnerCode = user?.id ?? '';

  const handleCopyCode = async () => {
    if (!learnerCode) {
      toast.error('Your learner account ID is unavailable.');
      return;
    }
    try {
      await navigator.clipboard.writeText(learnerCode);
      toast.success('Learner account ID copied to clipboard.');
    } catch (error) {
      console.error('Unable to copy the learner account ID.', error);
      toast.error('Unable to copy the learner account ID.');
    }
  };

  const handleShareCode = async () => {
    if (!learnerCode) {
      toast.error('Your learner account ID is unavailable.');
      return;
    }
    if (navigator.share) {
      await navigator.share({
        title: 'Lamp of Wisdom Learner Account ID',
        text: `My Lamp of Wisdom learner account ID is ${learnerCode}. Use it to request a Parent Connect link.`,
        url: window.location.origin
      }).catch((error: unknown) => {
        if (!(error instanceof Error) || error.name !== 'AbortError') {
          toast.error('Unable to share your learner account ID.');
        }
      });
    } else {
      await handleCopyCode();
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
                <Badge className="bg-amber-100 text-amber-900 font-extrabold text-xs">Preview metrics</Badge>
                <Badge variant="outline" className="border-purple-300 text-purple-100 text-xs">
                  {user?.grade || 'Grade not set'}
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
              Learner Account ID
            </span>
            <div className="flex items-center gap-2 bg-black/30 px-3 py-2 rounded-lg border border-white/10 w-full justify-between">
              <span className="font-mono font-extrabold text-sm sm:text-base text-amber-300 tracking-wider">
                {learnerCode || 'Unavailable'}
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
              Share this account ID with a parent to request a verified Parent Connect link.
            </span>
          </div>
        </CardContent>
      </Card>

      <p className="rounded-lg border border-amber-200 bg-amber-50 p-3 text-xs text-amber-950" role="status">
        Preview data: academic metrics and roadmap items below are examples, not records from your account.
      </p>

      {/* Quick Stats Grid */}
      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
        <Card className="bg-white border-slate-200 shadow-xs rounded-xl">
          <CardContent className="p-5 flex items-center justify-between">
            <div className="space-y-1">
              <p className="text-xs font-bold text-slate-500 uppercase">Mastery Average</p>
              <p className="text-2xl font-extrabold text-[#44208C]">—</p>
              <p className="text-[11px] text-emerald-600 font-semibold flex items-center gap-1">
                Academic mastery data unavailable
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
              <p className="text-2xl font-extrabold text-[#11152B]">—</p>
              <p className="text-[11px] text-slate-600 font-semibold flex items-center gap-1">
                Study session data unavailable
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
              <p className="text-2xl font-extrabold text-[#44208C]">—</p>
              <p className="text-[11px] text-purple-600 font-semibold">Allowance data unavailable</p>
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
              <p className="text-xl font-extrabold text-slate-600">{user?.school ? 'Unverified' : 'Not linked'}</p>
              <p className="text-[11px] text-slate-600 font-semibold">{user?.school || 'School affiliation unavailable'}</p>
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
                  <Button size="sm" onClick={() => navigate('/study-room')} className="bg-[#44208C] hover:bg-[#33186B] text-white text-xs font-bold">
                    Continue <ArrowRight className="ml-1.5 h-3.5 w-3.5" />
                  </Button>
                </div>

                <div className="p-4 bg-slate-50 rounded-xl border border-slate-200 flex items-center justify-between">
                  <div className="space-y-1">
                    <span className="text-xs font-bold text-amber-700 uppercase">Physical Sciences • Chemistry</span>
                    <h3 className="text-sm font-extrabold text-[#11152B]">Chemical Equilibrium & Le Chatelier's Principle</h3>
                  </div>
                  <Button size="sm" variant="outline" onClick={() => navigate('/study-room')} className="border-slate-300 text-slate-700 text-xs font-bold">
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
              <p className="text-xs text-slate-500">
                Guardian relationship details are not available in this dashboard yet. Share your learner account ID to request a Parent Connect link.
              </p>
            </CardContent>
          </Card>
        </div>
      </div>
    </div>
  );
}
