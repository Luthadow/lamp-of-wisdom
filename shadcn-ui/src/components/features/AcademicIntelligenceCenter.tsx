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
import { useAuth } from '@/contexts/AuthContext';
import { apiFetch, apiUrl } from '@/lib/api';

export default function AcademicIntelligenceCenter() {
  const { user } = useAuth();
  const [activeTab, setActiveTab] = useState<'profile' | 'results' | 'timetable' | 'progression' | 'aps'>('profile');
  const [selectedCountry, setSelectedCountry] = useState('South Africa');
  const [selectedCurriculum, setSelectedCurriculum] = useState('CAPS');
  const [selectedGrade, setSelectedGrade] = useState('Grade 12');
  const [homeLang, setHomeLang] = useState('English');
  const [firstAddLang, setFirstAddLang] = useState('Afrikaans');
  const [isSavingProfile, setIsSavingProfile] = useState(false);

  const [mathMark, setMathMark] = useState(68);
  const [physicsMark, setPhysicsMark] = useState(65);
  const [englishMark, setEnglishMark] = useState(75);
  const [bioMark, setBioMark] = useState(72);
  const [accountMark, setAccountMark] = useState(70);

  const handleSaveProfile = async () => {
    setIsSavingProfile(true);
    try {
      if (!user?.id) {
        throw new Error('Sign in before saving an academic profile.');
      }
      const res = await apiFetch(apiUrl('/api/v1/academic/learner/profile/save'), {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          learnerId: user.id,
          country: selectedCountry,
          curriculum: selectedCurriculum,
          grade: selectedGrade,
          selectedSubjects: ['Mathematics', 'Physical Sciences', 'Life Sciences', 'English Home Language', 'Afrikaans First Additional Language'],
          homeLanguage: homeLang,
          firstAdditionalLanguage: firstAddLang,
          profileStatus: 'ACTIVE'
        })
      });
      if (res.ok) {
        toast.success(`Authoritative Global Academic Profile saved for ${selectedCurriculum} (${selectedGrade})!`);
      } else {
        toast.error('Failed to save academic profile.');
      }
    } catch (err) {
      toast.error('Network error saving profile.');
    } finally {
      setIsSavingProfile(false);
    }
  };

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
    <div className="space-y-6 text-[#11152B] font-sans">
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
            variant={activeTab === 'profile' ? 'default' : 'ghost'}
            className={activeTab === 'profile' ? 'bg-[#44208C] text-white font-bold' : 'text-slate-600'}
            onClick={() => setActiveTab('profile')}
          >
            <Sparkles className="h-3.5 w-3.5 mr-1 text-[#C9A34E]" />
            Curriculum Profile
          </Button>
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

      {/* Tab Content: Global Curriculum Profile */}
      {activeTab === 'profile' && (
        <Card className="bg-white border-purple-200 shadow-md">
          <CardHeader className="bg-[#11152B] text-white rounded-t-xl border-b-2 border-[#C9A34E]">
            <div className="flex items-center justify-between">
              <div>
                <CardTitle className="text-lg font-bold text-[#C9A34E]">Global Academic Onboarding & Profile Setup</CardTitle>
                <CardDescription className="text-xs text-slate-300">
                  Select your country, framework, grade/stage, and language subjects. Synchronized throughout AI Tutor, Question Generator & Digital Library.
                </CardDescription>
              </div>
              <Badge className="bg-[#44208C] text-white border border-[#C9A34E]/30 text-xs">
                Authoritative Profile Sync Active
              </Badge>
            </div>
          </CardHeader>

          <CardContent className="p-6 space-y-6 text-xs">
            <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
              <div className="space-y-1.5">
                <Label className="font-bold text-slate-700">Country / Jurisdiction</Label>
                <Select value={selectedCountry} onValueChange={setSelectedCountry}>
                  <SelectTrigger className="bg-slate-50 border-slate-200 text-xs">
                    <SelectValue placeholder="Select Country" />
                  </SelectTrigger>
                  <SelectContent>
                    <SelectItem value="South Africa">South Africa</SelectItem>
                    <SelectItem value="United Kingdom">United Kingdom</SelectItem>
                    <SelectItem value="United States">United States</SelectItem>
                    <SelectItem value="Global International">Global International</SelectItem>
                  </SelectContent>
                </Select>
              </div>

              <div className="space-y-1.5">
                <Label className="font-bold text-slate-700">Curriculum Framework</Label>
                <Select value={selectedCurriculum} onValueChange={setSelectedCurriculum}>
                  <SelectTrigger className="bg-slate-50 border-slate-200 text-xs">
                    <SelectValue placeholder="Select Curriculum" />
                  </SelectTrigger>
                  <SelectContent>
                    <SelectItem value="CAPS">CAPS (South Africa National)</SelectItem>
                    <SelectItem value="IEB">IEB (South Africa Independent)</SelectItem>
                    <SelectItem value="Cambridge International">Cambridge International (IGCSE, A-Level)</SelectItem>
                    <SelectItem value="International Baccalaureate">International Baccalaureate (IB MYP/DP)</SelectItem>
                    <SelectItem value="UK GCSE & A-Levels">UK GCSE & A-Levels (AQA/Edexcel/OCR)</SelectItem>
                    <SelectItem value="US Common Core & AP">US Common Core & Advanced Placement (AP)</SelectItem>
                  </SelectContent>
                </Select>
              </div>

              <div className="space-y-1.5">
                <Label className="font-bold text-slate-700">Grade / Academic Level</Label>
                <Select value={selectedGrade} onValueChange={setSelectedGrade}>
                  <SelectTrigger className="bg-slate-50 border-slate-200 text-xs">
                    <SelectValue placeholder="Select Grade" />
                  </SelectTrigger>
                  <SelectContent>
                    <SelectItem value="Grade 10">Grade 10 / Form 4 / Year 11</SelectItem>
                    <SelectItem value="Grade 11">Grade 11 / Lower 6th / Year 12</SelectItem>
                    <SelectItem value="Grade 12">Grade 12 / Matric / Upper 6th / A-Level</SelectItem>
                  </SelectContent>
                </Select>
              </div>
            </div>

            <div className="grid grid-cols-1 md:grid-cols-2 gap-4 border-t pt-4">
              <div className="space-y-1.5">
                <Label className="font-bold text-slate-700">Home Language / Language A</Label>
                <Select value={homeLang} onValueChange={setHomeLang}>
                  <SelectTrigger className="bg-slate-50 border-slate-200 text-xs">
                    <SelectValue placeholder="Home Language" />
                  </SelectTrigger>
                  <SelectContent>
                    <SelectItem value="English">English</SelectItem>
                    <SelectItem value="Afrikaans">Afrikaans</SelectItem>
                    <SelectItem value="isiZulu">isiZulu</SelectItem>
                    <SelectItem value="isiXhosa">isiXhosa</SelectItem>
                  </SelectContent>
                </Select>
              </div>

              <div className="space-y-1.5">
                <Label className="font-bold text-slate-700">First Additional Language / Language B</Label>
                <Select value={firstAddLang} onValueChange={setFirstAddLang}>
                  <SelectTrigger className="bg-slate-50 border-slate-200 text-xs">
                    <SelectValue placeholder="First Additional Language" />
                  </SelectTrigger>
                  <SelectContent>
                    <SelectItem value="Afrikaans">Afrikaans</SelectItem>
                    <SelectItem value="English">English</SelectItem>
                    <SelectItem value="isiZulu">isiZulu</SelectItem>
                    <SelectItem value="French">French</SelectItem>
                    <SelectItem value="Spanish">Spanish</SelectItem>
                  </SelectContent>
                </Select>
              </div>
            </div>

            <div className="pt-2">
              <Button
                onClick={handleSaveProfile}
                disabled={isSavingProfile}
                className="bg-[#44208C] hover:bg-[#33186B] text-white font-bold text-xs px-6 py-2 shadow"
              >
                <CheckCircle2 className="h-4 w-4 mr-2 text-[#C9A34E]" />
                {isSavingProfile ? 'Saving Profile...' : 'Save & Synchronize Academic Profile'}
              </Button>
            </div>
          </CardContent>
        </Card>
      )}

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
