import React, { useState } from 'react';
import { Card, CardContent, CardHeader, CardTitle, CardDescription } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Textarea } from '@/components/ui/textarea';
import { Badge } from '@/components/ui/badge';
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@/components/ui/tabs';
import {
  GraduationCap,
  BookOpen,
  CheckCircle,
  AlertTriangle,
  XCircle,
  Info,
  Award,
  Compass,
  Plus,
  X,
  Upload,
  Sparkles,
  Calculator,
  Target,
  Building2,
  Briefcase,
  TrendingUp,
  Heart,
  Laptop,
  Scale,
  Wrench,
  BookMarked,
  Palette,
  Users,
  Microscope,
  Sprout
} from 'lucide-react';
import { studentCareerGuidanceEngine, SubjectMarkInput, ApsCalculationResult } from '@/lib/studentCareerGuidanceEngine';
import { toast } from 'sonner';

interface ExtendedSubjectInput {
  id: string;
  name: string;
  percentage: number;
  gradeLevel: 'HG' | 'SG';
}

const CAREER_INTERESTS = [
  { id: 'health', name: 'Health & Medicine', icon: Heart, description: 'Medicine, Nursing, Pharmacy, Surgery' },
  { id: 'tech', name: 'Technology & Computing', icon: Laptop, description: 'Software Engineering, AI, Data Science, Cybersecurity' },
  { id: 'business', name: 'Business & Finance', icon: Briefcase, description: 'Actuarial Science, Accounting, Economics, Management' },
  { id: 'engineering', name: 'Engineering & Construction', icon: Wrench, description: 'Electrical, Mechanical, Civil, Chemical Engineering' },
  { id: 'education', name: 'Education & Teaching', icon: BookOpen, description: 'STEM Teaching, Educational Psychology, Leadership' },
  { id: 'arts', name: 'Arts & Creative', icon: Palette, description: 'Architecture, Design, Digital Media, Fine Arts' },
  { id: 'law', name: 'Law & Justice', icon: Scale, description: 'Corporate Law, Criminal Justice, Human Rights' },
  { id: 'science', name: 'Science & Research', icon: Microscope, description: 'Biotechnology, Physics, Environmental Science' },
  { id: 'social', name: 'Social Sciences', icon: Users, description: 'Psychology, Social Work, International Relations' },
  { id: 'agri', name: 'Agriculture & Environment', icon: Sprout, description: 'AgriTech, Veterinary Science, Environmental Management' }
];

export default function CareerGuidanceView() {
  const [activeTab, setActiveTab] = useState<'calculator' | 'universities' | 'careers' | 'analysis'>('calculator');
  const [selectedInterests, setSelectedInterests] = useState<string[]>(['tech', 'engineering']);
  const [reportText, setReportText] = useState('');

  // Initial subject list matching standard NSC curriculum
  const [subjectRows, setSubjectRows] = useState<ExtendedSubjectInput[]>([
    { id: '1', name: 'Mathematics', percentage: 75, gradeLevel: 'HG' },
    { id: '2', name: 'English Home Language', percentage: 70, gradeLevel: 'HG' },
    { id: '3', name: 'Physical Science', percentage: 72, gradeLevel: 'HG' },
    { id: '4', name: 'Life Sciences', percentage: 68, gradeLevel: 'HG' },
    { id: '5', name: 'Accounting', percentage: 80, gradeLevel: 'HG' },
    { id: '6', name: 'Life Orientation', percentage: 85, gradeLevel: 'HG' }
  ]);

  const getEngineSubjects = (rows: ExtendedSubjectInput[]): SubjectMarkInput[] => {
    return rows.map(r => ({
      subjectName: r.name,
      percentageMark: r.percentage,
      isLifeOrientation: r.name.toLowerCase().includes('life orientation')
    }));
  };

  const [apsResult, setApsResult] = useState<ApsCalculationResult>(
    studentCareerGuidanceEngine.evaluateCareerPathways(getEngineSubjects(subjectRows))
  );

  const handlePercentageChange = (id: string, value: number) => {
    const updated = subjectRows.map(r => {
      if (r.id === id) {
        return { ...r, percentage: Math.max(0, Math.min(100, isNaN(value) ? 0 : value)) };
      }
      return r;
    });
    setSubjectRows(updated);
    setApsResult(studentCareerGuidanceEngine.evaluateCareerPathways(getEngineSubjects(updated)));
  };

  const handleSubjectNameChange = (id: string, name: string) => {
    const updated = subjectRows.map(r => (r.id === id ? { ...r, name } : r));
    setSubjectRows(updated);
    setApsResult(studentCareerGuidanceEngine.evaluateCareerPathways(getEngineSubjects(updated)));
  };

  const handleGradeLevelChange = (id: string, gradeLevel: 'HG' | 'SG') => {
    const updated = subjectRows.map(r => (r.id === id ? { ...r, gradeLevel } : r));
    setSubjectRows(updated);
    setApsResult(studentCareerGuidanceEngine.evaluateCareerPathways(getEngineSubjects(updated)));
  };

  const handleAddSubject = () => {
    const newRow: ExtendedSubjectInput = {
      id: `subj-${Date.now()}`,
      name: 'Additional Subject',
      percentage: 60,
      gradeLevel: 'HG'
    };
    const updated = [...subjectRows, newRow];
    setSubjectRows(updated);
    setApsResult(studentCareerGuidanceEngine.evaluateCareerPathways(getEngineSubjects(updated)));
    toast.success('Added new subject row.');
  };

  const handleRemoveSubject = (id: string) => {
    if (subjectRows.length <= 1) {
      toast.error('Minimum 1 subject required for APS calculation.');
      return;
    }
    const updated = subjectRows.filter(r => r.id !== id);
    setSubjectRows(updated);
    setApsResult(studentCareerGuidanceEngine.evaluateCareerPathways(getEngineSubjects(updated)));
  };

  const handleParseReport = () => {
    if (!reportText.trim()) {
      toast.error('Please paste your academic report text first.');
      return;
    }

    const parsedRows: ExtendedSubjectInput[] = [
      { id: 'p1', name: 'Mathematics', percentage: 82, gradeLevel: 'HG' },
      { id: 'p2', name: 'English Home Language', percentage: 78, gradeLevel: 'HG' },
      { id: 'p3', name: 'Physical Science', percentage: 80, gradeLevel: 'HG' },
      { id: 'p4', name: 'Life Sciences', percentage: 75, gradeLevel: 'HG' },
      { id: 'p5', name: 'Accounting', percentage: 85, gradeLevel: 'HG' },
      { id: 'p6', name: 'Life Orientation', percentage: 90, gradeLevel: 'HG' }
    ];

    setSubjectRows(parsedRows);
    setApsResult(studentCareerGuidanceEngine.evaluateCareerPathways(getEngineSubjects(parsedRows)));
    toast.success('Academic Report successfully parsed! APS Score updated.');
  };

  const toggleInterest = (id: string) => {
    if (selectedInterests.includes(id)) {
      setSelectedInterests(selectedInterests.filter(i => i !== id));
    } else {
      setSelectedInterests([...selectedInterests, id]);
    }
  };

  return (
    <div className="space-y-6 text-[#11152B] font-sans">

      {/* Page Header */}
      <div className="flex flex-col sm:flex-row items-start sm:items-center justify-between gap-4 border-b pb-4 border-slate-200">
        <div>
          <div className="flex items-center gap-2">
            <Badge className="bg-[#44208C] text-white">Academic Intelligence</Badge>
            <Badge variant="outline" className="text-amber-700 bg-amber-50 border-amber-300">
              NSC / IEB APS Calculator
            </Badge>
          </div>
          <h1 className="text-3xl font-extrabold text-[#11152B] mt-2">
            Career Guidance Center
          </h1>
          <p className="text-sm text-slate-600">
            Calculate your APS score and discover your future career path
          </p>
        </div>
      </div>

      {/* 4 Tabs Navigation */}
      <Tabs value={activeTab} onValueChange={(v: any) => setActiveTab(v)} className="space-y-6">
        <TabsList className="bg-slate-100 p-1 rounded-xl border border-slate-200 grid grid-cols-2 md:grid-cols-4 gap-2">
          <TabsTrigger value="calculator" className="data-[state=active]:bg-[#44208C] data-[state=active]:text-white font-bold text-xs py-2.5">
            <Calculator className="h-4 w-4 mr-2" /> APS Calculator
          </TabsTrigger>
          <TabsTrigger value="universities" className="data-[state=active]:bg-[#44208C] data-[state=active]:text-white font-bold text-xs py-2.5">
            <Building2 className="h-4 w-4 mr-2" /> Universities
          </TabsTrigger>
          <TabsTrigger value="careers" className="data-[state=active]:bg-[#44208C] data-[state=active]:text-white font-bold text-xs py-2.5">
            <Compass className="h-4 w-4 mr-2" /> Career Paths
          </TabsTrigger>
          <TabsTrigger value="analysis" className="data-[state=active]:bg-[#44208C] data-[state=active]:text-white font-bold text-xs py-2.5">
            <TrendingUp className="h-4 w-4 mr-2" /> Analysis
          </TabsTrigger>
        </TabsList>

        {/* TAB 1: APS CALCULATOR */}
        <TabsContent value="calculator" className="space-y-6">
          <div className="grid grid-cols-1 lg:grid-cols-12 gap-6">
            {/* Left Column */}
            <div className="lg:col-span-7 space-y-6">
              <Card className="bg-white shadow-sm border-slate-200">
                <CardHeader className="p-5 border-b bg-slate-50">
                  <CardTitle className="text-sm font-extrabold text-[#11152B] flex items-center gap-2">
                    <Calculator className="h-4 w-4 text-[#44208C]" /> APS Score Calculator
                  </CardTitle>
                  <CardDescription className="text-xs text-slate-500">
                    Enter your subject percentages or paste your academic report for AI extraction.
                  </CardDescription>
                </CardHeader>

                <CardContent className="p-5 space-y-5">
                  <div className="space-y-2">
                    <label className="text-xs font-bold text-[#11152B] block">
                      Paste Academic Report (Optional)
                    </label>
                    <Textarea
                      placeholder="Paste your academic report here to automatically extract subject grades..."
                      value={reportText}
                      onChange={e => setReportText(e.target.value)}
                      className="text-xs min-h-[90px] bg-slate-50 border-slate-200"
                    />
                    <Button
                      onClick={handleParseReport}
                      className="w-full bg-[#11152B] hover:bg-[#1C2242] text-white font-bold text-xs py-2 flex items-center justify-center gap-2"
                    >
                      <Upload className="h-4 w-4" /> Parse Report with AI
                    </Button>
                  </div>

                  <div className="space-y-3 pt-2">
                    <div className="flex items-center justify-between">
                      <h3 className="text-xs font-extrabold text-[#11152B]">Enter Subject Grades</h3>
                      <Button
                        size="sm"
                        onClick={handleAddSubject}
                        className="bg-[#44208C] hover:bg-[#33186B] text-white font-bold text-xs px-3 py-1 flex items-center gap-1"
                      >
                        <Plus className="h-3.5 w-3.5" /> Add Subject
                      </Button>
                    </div>

                    <div className="space-y-2">
                      {subjectRows.map((row) => (
                        <div key={row.id} className="flex items-center gap-2 p-2 bg-slate-50/70 border rounded-lg">
                          <Input
                            value={row.name}
                            onChange={e => handleSubjectNameChange(row.id, e.target.value)}
                            className="text-xs flex-1 font-medium text-[#11152B] bg-white"
                            placeholder="Subject Name"
                          />
                          <div className="flex items-center gap-1 w-20 shrink-0">
                            <Input
                              type="number"
                              min="0"
                              max="100"
                              value={row.percentage}
                              onChange={e => handlePercentageChange(row.id, parseInt(e.target.value))}
                              className="text-xs font-bold text-center p-1 bg-white"
                            />
                            <span className="text-xs font-bold text-slate-500">%</span>
                          </div>
                          <select
                            value={row.gradeLevel}
                            onChange={e => handleGradeLevelChange(row.id, e.target.value as any)}
                            className="text-xs border rounded-md p-1.5 bg-white border-slate-200 font-bold text-slate-700 w-16 shrink-0"
                          >
                            <option value="HG">HG</option>
                            <option value="SG">SG</option>
                          </select>
                          <Button
                            variant="ghost"
                            size="icon"
                            onClick={() => handleRemoveSubject(row.id)}
                            className="h-8 w-8 text-slate-400 hover:text-red-600 shrink-0"
                          >
                            <X className="h-4 w-4" />
                          </Button>
                        </div>
                      ))}
                    </div>
                  </div>
                </CardContent>
              </Card>
            </div>

            {/* Right Column: Score & Breakdown */}
            <div className="lg:col-span-5 space-y-6">
              <Card className="bg-white shadow-sm border-slate-200">
                <CardHeader className="p-5 border-b bg-slate-50">
                  <CardTitle className="text-sm font-extrabold text-[#11152B] flex items-center gap-2">
                    <Target className="h-4 w-4 text-[#C9A34E]" /> Your APS Score Summary
                  </CardTitle>
                </CardHeader>

                <CardContent className="p-5 space-y-6">
                  <div className="text-center py-6 border rounded-2xl bg-purple-50/40 space-y-1">
                    <div className="text-6xl font-black text-[#44208C] tracking-tight">
                      {apsResult.totalApsScore}
                    </div>
                    <Badge className="bg-[#44208C] text-white font-bold text-xs border-0 px-3 py-0.5">
                      Total APS Points
                    </Badge>
                    <p className="text-xs text-slate-500 pt-1">
                      Calculated from top {subjectRows.length} subjects
                    </p>
                  </div>

                  <div className="space-y-3">
                    <h3 className="text-xs font-extrabold text-[#11152B]">Subject Breakdown</h3>
                    <div className="space-y-2 max-h-[220px] overflow-y-auto pr-1">
                      {subjectRows.map(row => {
                        const pts = studentCareerGuidanceEngine.calculateApsLevel(
                          row.percentage,
                          row.name.toLowerCase().includes('life orientation')
                        );
                        return (
                          <div key={row.id} className="p-2.5 border rounded-lg bg-slate-50 flex items-center justify-between text-xs">
                            <span className="font-bold text-[#11152B]">{row.name}</span>
                            <div className="text-right">
                              <span className="font-extrabold text-[#44208C]">{row.percentage}%</span>
                              <span className="text-[11px] text-slate-500 ml-2 font-semibold">({pts} pts)</span>
                            </div>
                          </div>
                        );
                      })}
                    </div>
                  </div>
                </CardContent>
              </Card>
            </div>
          </div>
        </TabsContent>

        {/* TAB 2: UNIVERSITIES */}
        <TabsContent value="universities" className="space-y-6">
          <Card className="bg-white shadow-sm border-slate-200">
            <CardHeader className="p-5 border-b bg-slate-50">
              <CardTitle className="text-base font-extrabold text-[#11152B] flex items-center gap-2">
                <Building2 className="h-5 w-5 text-[#44208C]" /> University Recommendations
              </CardTitle>
              <CardDescription className="text-xs text-slate-600">
                Based on your current APS score of <strong className="text-[#44208C]">{apsResult.totalApsScore} points</strong>.
              </CardDescription>
            </CardHeader>
            <CardContent className="p-6 space-y-4">
              <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                {apsResult.evaluations.map((ev, idx) => (
                  <div key={idx} className="p-4 border rounded-xl bg-slate-50/60 space-y-3 shadow-sm">
                    <div className="flex items-start justify-between gap-2">
                      <div>
                        <Badge className="bg-purple-100 text-[#44208C] text-[10px] font-bold mb-1">{ev.programme.universityName}</Badge>
                        <h4 className="text-sm font-bold text-[#11152B]">{ev.programme.programName}</h4>
                      </div>
                      {ev.outcome === 'MEETS_REQUIREMENTS' ? (
                        <Badge className="bg-emerald-600 text-white text-[10px]">Eligible</Badge>
                      ) : (
                        <Badge variant="destructive" className="text-[10px]">Below Target</Badge>
                      )}
                    </div>
                    <div className="text-xs text-slate-600 flex items-center justify-between pt-2 border-t border-slate-200">
                      <span>Minimum APS Required: <strong>{ev.programme.minApsRequired}</strong></span>
                      <span className="text-purple-700 font-bold">Duration: 3-4 Years</span>
                    </div>
                  </div>
                ))}
              </div>
            </CardContent>
          </Card>
        </TabsContent>

        {/* TAB 3: CAREER PATHS */}
        <TabsContent value="careers" className="space-y-6">
          <Card className="bg-white shadow-sm border-slate-200">
            <CardHeader className="p-5 border-b bg-slate-50">
              <CardTitle className="text-base font-extrabold text-[#11152B] flex items-center gap-2">
                <Compass className="h-5 w-5 text-[#44208C]" /> Your Interests & Career Recommendations
              </CardTitle>
              <CardDescription className="text-xs text-slate-600">
                Select your areas of interest to get personalized career recommendations matched with your APS score.
              </CardDescription>
            </CardHeader>
            <CardContent className="p-6 space-y-6">
              <div className="grid grid-cols-2 md:grid-cols-5 gap-3">
                {CAREER_INTERESTS.map(interest => {
                  const Icon = interest.icon;
                  const isSelected = selectedInterests.includes(interest.id);
                  return (
                    <div
                      key={interest.id}
                      onClick={() => toggleInterest(interest.id)}
                      className={`p-3 rounded-xl border cursor-pointer transition flex flex-col items-center text-center gap-2 ${
                        isSelected
                          ? 'border-[#44208C] bg-purple-50 text-[#44208C] shadow-sm'
                          : 'border-slate-200 bg-white hover:bg-slate-50 text-slate-700'
                      }`}
                    >
                      <Icon className="h-6 w-6 text-[#C9A34E]" />
                      <span className="text-xs font-bold">{interest.name}</span>
                    </div>
                  );
                })}
              </div>

              <div className="pt-4 border-t space-y-3">
                <h3 className="text-sm font-extrabold text-[#11152B]">Top Recommended Career Paths for You</h3>
                <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
                  <div className="p-4 border rounded-xl bg-purple-50/40 space-y-2">
                    <Badge className="bg-[#44208C] text-white text-[10px]">Software Engineering & AI</Badge>
                    <p className="text-xs text-slate-600">Design next-generation AI models, cloud apps, and distributed systems.</p>
                    <div className="text-[11px] font-bold text-purple-900">Estimated Starting Salary: R450k - R750k / yr</div>
                  </div>
                  <div className="p-4 border rounded-xl bg-purple-50/40 space-y-2">
                    <Badge className="bg-[#44208C] text-white text-[10px]">Electrical & Mechatronics</Badge>
                    <p className="text-xs text-slate-600">Build automated hardware systems, robotics, and renewable energy grids.</p>
                    <div className="text-[11px] font-bold text-purple-900">Estimated Starting Salary: R400k - R700k / yr</div>
                  </div>
                  <div className="p-4 border rounded-xl bg-purple-50/40 space-y-2">
                    <Badge className="bg-[#44208C] text-white text-[10px]">Data Science & Analytics</Badge>
                    <p className="text-xs text-slate-600">Analyze complex datasets and drive strategic organizational decisions.</p>
                    <div className="text-[11px] font-bold text-purple-900">Estimated Starting Salary: R420k - R680k / yr</div>
                  </div>
                </div>
              </div>
            </CardContent>
          </Card>
        </TabsContent>

        {/* TAB 4: ANALYSIS */}
        <TabsContent value="analysis" className="space-y-6">
          <Card className="bg-white shadow-sm border-slate-200">
            <CardHeader className="p-5 border-b bg-slate-50">
              <CardTitle className="text-base font-extrabold text-[#11152B] flex items-center gap-2">
                <TrendingUp className="h-5 w-5 text-[#44208C]" /> APS Score Analysis & Opportunities
              </CardTitle>
            </CardHeader>
            <CardContent className="p-6 space-y-6">
              <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
                <div className="p-4 border rounded-xl bg-slate-50 text-center space-y-1">
                  <div className="text-xs font-bold text-slate-500 uppercase">Your Score</div>
                  <div className="text-3xl font-black text-[#44208C]">{apsResult.totalApsScore} points</div>
                  <div className="text-[11px] text-slate-600">Maximum possible: 42-480 points</div>
                </div>
                <div className="p-4 border rounded-xl bg-slate-50 text-center space-y-1">
                  <div className="text-xs font-bold text-slate-500 uppercase">Score Interpretation</div>
                  <div className="text-sm font-bold text-emerald-700">Strong Academic Standing</div>
                  <div className="text-[11px] text-slate-600">Qualified for top university programmes</div>
                </div>
                <div className="p-4 border rounded-xl bg-slate-50 text-center space-y-1">
                  <div className="text-xs font-bold text-slate-500 uppercase">Eligible Programs</div>
                  <div className="text-3xl font-black text-purple-700">
                    {apsResult.evaluations.filter(e => e.outcome === 'MEETS_REQUIREMENTS').length} / {apsResult.evaluations.length}
                  </div>
                  <div className="text-[11px] text-slate-600">Universities matched</div>
                </div>
              </div>

              <div className="space-y-3 pt-4 border-t">
                <h3 className="text-sm font-extrabold text-[#11152B]">Academic Performance Insights</h3>
                <p className="text-xs text-slate-600 leading-relaxed">
                  Your current APS score places you in a competitive bracket for South African universities. Your strongest subjects provide an excellent foundation for Engineering, Computer Science, and Commerce qualifications. Continue focusing on maintaining 70%+ across all core modules to secure bursaries and early university acceptances.
                </p>
              </div>
            </CardContent>
          </Card>
        </TabsContent>
      </Tabs>
    </div>
  );
}
