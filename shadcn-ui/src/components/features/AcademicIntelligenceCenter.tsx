import React, { useState } from 'react';
import { Card, CardContent, CardHeader, CardTitle, CardDescription } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Badge } from '@/components/ui/badge';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select';
import { Calendar, Award, BookOpen, Clock, Target, ArrowRight, ShieldCheck, Sparkles, CheckCircle2 } from 'lucide-react';
import LampOfWisdomLogo from '@/components/common/LampOfWisdomLogo';
import { toast } from 'sonner';

export default function AcademicIntelligenceCenter() {
  const [activeTab, setActiveTab] = useState<'calendar' | 'results' | 'timetable' | 'progression' | 'aps'>('results');
  const [mathMark, setMathMark] = useState(68);
  const [physicsMark, setPhysicsMark] = useState(65);
  const [englishMark, setEnglishMark] = useState(75);
  const [bioMark, setBioMark] = useState(72);
  const [accountMark, setAccountMark] = useState(70);

  // APS Score Calculation (Level 1-7 per subject, max 42 excl LO)
  const calcLevel = (mark: number) => {
    if (mark >= 80) return 7;
    if (mark >= 70) return 6;
    if (mark >= 60) return 5;
    if (mark >= 50) return 4;
    if (mark >= 40) return 3;
    if (mark >= 30) return 2;
    return 1;
  };

  const apsScore = calcLevel(mathMark) + calcLevel(physicsMark) + calcLevel(englishMark) + calcLevel(bioMark) + calcLevel(accountMark) + 7; // +7 for Life Orientation

  return (
    <div className="max-w-7xl mx-auto p-4 sm:p-6 space-y-6 bg-[#F8F6F1] text-[#11152B] min-h-screen">
      {/* Header */}
      <div className="flex flex-col md:flex-row items-start md:items-center justify-between gap-4 border-b border-slate-200 pb-4">
        <div className="space-y-1">
          <div className="flex items-center gap-2">
            <LampOfWisdomLogo height={40} />
            <Badge className="bg-[#44208C] text-white">Academic Intelligence Engine</Badge>
            <Badge variant="outline" className="border-amber-400 text-amber-800 bg-amber-50 font-bold">
              CAPS / IEB / Cambridge
            </Badge>
          </div>
          <h1 className="text-2xl font-extrabold text-[#11152B]">
            Global Academic Intelligence, Timetabling & Progression
          </h1>
          <p className="text-xs text-slate-600">
            Proactive academic analysis, 20-minute study reminders, APS university pathway calculator & grade promotion rules.
          </p>
        </div>

        {/* Tab Navigation */}
        <div className="flex flex-wrap items-center gap-2 bg-white p-1.5 rounded-lg border border-slate-200 shadow-xs">
          <Button
            size="sm"
            variant={activeTab === 'results' ? 'default' : 'ghost'}
            className={activeTab === 'results' ? 'bg-[#44208C] text-white' : 'text-slate-600'}
            onClick={() => setActiveTab('results')}
          >
            <Award className="h-3.5 w-3.5 mr-1" />
            Results & Diagnostic
          </Button>
          <Button
            size="sm"
            variant={activeTab === 'timetable' ? 'default' : 'ghost'}
            className={activeTab === 'timetable' ? 'bg-[#44208C] text-white' : 'text-slate-600'}
            onClick={() => setActiveTab('timetable')}
          >
            <Clock className="h-3.5 w-3.5 mr-1" />
            20-Min Timetable
          </Button>
          <Button
            size="sm"
            variant={activeTab === 'aps' ? 'default' : 'ghost'}
            className={activeTab === 'aps' ? 'bg-[#44208C] text-white' : 'text-slate-600'}
            onClick={() => setActiveTab('aps')}
          >
            <Target className="h-3.5 w-3.5 mr-1 text-[#C9A34E]" />
            APS & Careers
          </Button>
          <Button
            size="sm"
            variant={activeTab === 'progression' ? 'default' : 'ghost'}
            className={activeTab === 'progression' ? 'bg-[#44208C] text-white' : 'text-slate-600'}
            onClick={() => setActiveTab('progression')}
          >
            <ShieldCheck className="h-3.5 w-3.5 mr-1" />
            Grade Progression
          </Button>
        </div>
      </div>

      {/* Tab Content: Results & Diagnostic */}
      {activeTab === 'results' && (
        <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
          <Card className="lg:col-span-1 bg-white border border-slate-200 shadow-sm">
            <CardHeader className="pb-3 border-b border-slate-100">
              <CardTitle className="text-base font-bold text-[#11152B]">Submit Term Academic Results</CardTitle>
              <CardDescription className="text-xs">Enter your school report card percentages</CardDescription>
            </CardHeader>
            <CardContent className="space-y-3 pt-4 text-xs">
              <div className="space-y-1">
                <Label>Mathematics (%)</Label>
                <Input type="number" value={mathMark} onChange={e => setMathMark(Number(e.target.value))} />
              </div>
              <div className="space-y-1">
                <Label>Physical Sciences (%)</Label>
                <Input type="number" value={physicsMark} onChange={e => setPhysicsMark(Number(e.target.value))} />
              </div>
              <div className="space-y-1">
                <Label>English Home Language (%)</Label>
                <Input type="number" value={englishMark} onChange={e => setEnglishMark(Number(e.target.value))} />
              </div>
              <div className="space-y-1">
                <Label>Life Sciences (%)</Label>
                <Input type="number" value={bioMark} onChange={e => setBioMark(Number(e.target.value))} />
              </div>
              <div className="space-y-1">
                <Label>Accounting (%)</Label>
                <Input type="number" value={accountMark} onChange={e => setAccountMark(Number(e.target.value))} />
              </div>

              <Button
                className="w-full bg-[#44208C] hover:bg-[#33186B] text-white font-bold mt-2"
                onClick={() => toast.success('Academic results submitted & AI performance analysis updated!')}
              >
                Submit Results & Analyze
              </Button>
            </CardContent>
          </Card>

          <Card className="lg:col-span-2 bg-white border border-slate-200 shadow-sm">
            <CardHeader className="pb-3 border-b border-slate-100">
              <div className="flex items-center justify-between">
                <CardTitle className="text-base font-bold text-[#11152B] flex items-center gap-2">
                  <Sparkles className="h-4 w-4 text-[#C9A34E]" />
                  AI Diagnostic Performance Analysis
                </CardTitle>
                <Badge className="bg-emerald-600 text-white">Good Standing</Badge>
              </div>
            </CardHeader>
            <CardContent className="space-y-4 pt-4 text-xs">
              <div className="grid grid-cols-2 sm:grid-cols-4 gap-3">
                <div className="p-3 bg-purple-50 rounded-lg border border-purple-100">
                  <p className="text-slate-500">Overall Average</p>
                  <p className="text-2xl font-extrabold text-[#44208C]">
                    {Math.round((mathMark + physicsMark + englishMark + bioMark + accountMark) / 5)}%
                  </p>
                </div>
                <div className="p-3 bg-amber-50 rounded-lg border border-amber-200">
                  <p className="text-slate-500">Calculated APS</p>
                  <p className="text-2xl font-extrabold text-amber-800">{apsScore} pts</p>
                </div>
                <div className="p-3 bg-slate-50 rounded-lg border border-slate-200">
                  <p className="text-slate-500">Strongest Subject</p>
                  <p className="text-base font-bold text-[#11152B]">English ({englishMark}%)</p>
                </div>
                <div className="p-3 bg-red-50 rounded-lg border border-red-200">
                  <p className="text-slate-500">Priority Focus</p>
                  <p className="text-base font-bold text-red-700">Physics ({physicsMark}%)</p>
                </div>
              </div>

              <div className="space-y-2 p-4 bg-[#11152B] text-white rounded-xl">
                <h4 className="font-bold text-xs text-[#C9A34E] uppercase tracking-wider">Recommended Learning Interventions</h4>
                <ul className="space-y-1.5 text-xs text-slate-200">
                  <li className="flex items-center gap-2">
                    <CheckCircle2 className="h-4 w-4 text-[#C9A34E]" />
                    <span>Focus 40% of weekly study time on Physical Sciences (Newton's Laws & Stoichiometry).</span>
                  </li>
                  <li className="flex items-center gap-2">
                    <CheckCircle2 className="h-4 w-4 text-[#C9A34E]" />
                    <span>Practice 2024 November CAPS Mathematics past exam papers for Differential Calculus.</span>
                  </li>
                  <li className="flex items-center gap-2">
                    <CheckCircle2 className="h-4 w-4 text-[#C9A34E]" />
                    <span>Schedule 20-minute voice tutoring sessions with Ralph (Male AI Tutor) for step-by-step problem solving.</span>
                  </li>
                </ul>
              </div>
            </CardContent>
          </Card>
        </div>
      )}

      {/* Tab Content: 20-Min Timetable */}
      {activeTab === 'timetable' && (
        <Card className="bg-white border border-slate-200 shadow-sm">
          <CardHeader className="pb-3 border-b border-slate-100">
            <div className="flex items-center justify-between">
              <CardTitle className="text-base font-bold text-[#11152B] flex items-center gap-2">
                <Clock className="h-4 w-4 text-[#44208C]" />
                Personalized 20-Minute Study Session Timetable
              </CardTitle>
              <Badge className="bg-[#44208C] text-white">Default 20-Min Reminders Enabled</Badge>
            </div>
          </CardHeader>
          <CardContent className="pt-4 space-y-3">
            <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
              <div className="p-4 bg-purple-50 rounded-xl border border-purple-200 space-y-2">
                <div className="flex items-center justify-between">
                  <Badge className="bg-[#44208C] text-white text-[10px]">Tomorrow 16:00</Badge>
                  <span className="text-[10px] text-slate-500">20 Mins</span>
                </div>
                <h4 className="font-bold text-sm text-[#11152B]">Physical Sciences</h4>
                <p className="text-xs text-slate-600">Stoichiometry & Organic Reactions</p>
                <div className="text-[10px] text-amber-800 font-bold bg-amber-100 px-2 py-0.5 rounded">
                  🔔 Reminder set: Tomorrow 15:40
                </div>
              </div>

              <div className="p-4 bg-purple-50 rounded-xl border border-purple-200 space-y-2">
                <div className="flex items-center justify-between">
                  <Badge className="bg-[#44208C] text-white text-[10px]">Tomorrow 17:00</Badge>
                  <span className="text-[10px] text-slate-500">20 Mins</span>
                </div>
                <h4 className="font-bold text-sm text-[#11152B]">Mathematics</h4>
                <p className="text-xs text-slate-600">Functions & Differential Calculus</p>
                <div className="text-[10px] text-amber-800 font-bold bg-amber-100 px-2 py-0.5 rounded">
                  🔔 Reminder set: Tomorrow 16:40
                </div>
              </div>

              <div className="p-4 bg-slate-50 rounded-xl border border-slate-200 space-y-2">
                <div className="flex items-center justify-between">
                  <Badge variant="outline" className="text-[10px]">Saturday 10:00</Badge>
                  <span className="text-[10px] text-slate-500">20 Mins</span>
                </div>
                <h4 className="font-bold text-sm text-[#11152B]">Life Sciences</h4>
                <p className="text-xs text-slate-600">Genetics & DNA Replication</p>
                <div className="text-[10px] text-slate-600 font-medium bg-slate-200 px-2 py-0.5 rounded">
                  🔔 Reminder set: Saturday 09:40
                </div>
              </div>

              <div className="p-4 bg-slate-50 rounded-xl border border-slate-200 space-y-2">
                <div className="flex items-center justify-between">
                  <Badge variant="outline" className="text-[10px]">Saturday 11:00</Badge>
                  <span className="text-[10px] text-slate-500">20 Mins</span>
                </div>
                <h4 className="font-bold text-sm text-[#11152B]">English Home Language</h4>
                <p className="text-xs text-slate-600">Literature & Essay Analysis</p>
                <div className="text-[10px] text-slate-600 font-medium bg-slate-200 px-2 py-0.5 rounded">
                  🔔 Reminder set: Saturday 10:40
                </div>
              </div>
            </div>
          </CardContent>
        </Card>
      )}

      {/* Tab Content: APS & Career Guidance */}
      {activeTab === 'aps' && (
        <Card className="bg-white border border-slate-200 shadow-sm">
          <CardHeader className="pb-3 border-b border-slate-100">
            <div className="flex items-center justify-between">
              <CardTitle className="text-base font-bold text-[#11152B] flex items-center gap-2">
                <Target className="h-4 w-4 text-[#C9A34E]" />
                South African APS Calculator & University Eligibility Matching
              </CardTitle>
              <Badge className="bg-[#44208C] text-white">Calculated APS: {apsScore} Points</Badge>
            </div>
          </CardHeader>
          <CardContent className="pt-4 space-y-4 text-xs">
            <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
              <div className="p-4 bg-emerald-50 rounded-xl border border-emerald-200 space-y-2">
                <Badge className="bg-emerald-700 text-white text-[10px]">ELIGIBLE</Badge>
                <h4 className="font-bold text-sm text-[#11152B]">BSc Computer Science (Wits)</h4>
                <p className="text-xs text-slate-600">APS Required: 34 pts | Your APS: {apsScore} pts</p>
                <p className="text-[11px] text-emerald-800 font-semibold">Prerequisites met: Maths & Physical Sciences</p>
              </div>

              <div className="p-4 bg-emerald-50 rounded-xl border border-emerald-200 space-y-2">
                <Badge className="bg-emerald-700 text-white text-[10px]">ELIGIBLE</Badge>
                <h4 className="font-bold text-sm text-[#11152B]">BCom Accounting Sciences (UP)</h4>
                <p className="text-xs text-slate-600">APS Required: 32 pts | Your APS: {apsScore} pts</p>
                <p className="text-[11px] text-emerald-800 font-semibold">Prerequisites met: Maths & Accounting</p>
              </div>

              <div className="p-4 bg-amber-50 rounded-xl border border-amber-200 space-y-2">
                <Badge className="bg-amber-700 text-white text-[10px]">BORDERLINE (+1 PT NEEDED)</Badge>
                <h4 className="font-bold text-sm text-[#11152B]">BSc Engineering (UCT)</h4>
                <p className="text-xs text-slate-600">APS Required: 36 pts | Your APS: {apsScore} pts</p>
                <p className="text-[11px] text-amber-900 font-semibold">Improve Physics by +5% to reach Level 6</p>
              </div>
            </div>
          </CardContent>
        </Card>
      )}

      {/* Tab Content: Grade Progression */}
      {activeTab === 'progression' && (
        <Card className="bg-white border border-slate-200 shadow-sm">
          <CardHeader className="pb-3 border-b border-slate-100">
            <div className="flex items-center justify-between">
              <CardTitle className="text-base font-bold text-[#11152B] flex items-center gap-2">
                <ShieldCheck className="h-4 w-4 text-[#44208C]" />
                End-of-Year Academic Progression Engine
              </CardTitle>
              <Badge className="bg-emerald-600 text-white">PROMOTED_AUTOMATICALLY</Badge>
            </div>
          </CardHeader>
          <CardContent className="pt-4 space-y-3 text-xs">
            <div className="p-4 bg-purple-50 rounded-xl border border-purple-200 space-y-2">
              <h4 className="font-bold text-sm text-[#11152B]">Grade 11 $\rightarrow$ Grade 12 Promotion Status</h4>
              <p className="text-xs text-slate-700 leading-relaxed">
                Your submitted Term 4 results meet the verified CAPS/IEB promotion requirements. You are automatically promoted to <strong>Grade 12 (Matric 2027)</strong>.
              </p>
              <div className="flex items-center gap-2 pt-2">
                <Button className="bg-[#44208C] hover:bg-[#33186B] text-white text-xs font-bold" onClick={() => toast.success('Grade 12 Matric subject enrolment confirmed!')}>
                  Confirm Grade 12 Enrolment <ArrowRight className="h-3.5 w-3.5 ml-1 text-[#C9A34E]" />
                </Button>
              </div>
            </div>
          </CardContent>
        </Card>
      )}
    </div>
  );
}
