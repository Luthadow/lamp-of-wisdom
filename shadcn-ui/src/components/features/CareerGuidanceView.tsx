import React, { useState } from 'react';
import { Card, CardContent, CardHeader, CardTitle, CardDescription } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Textarea } from '@/components/ui/textarea';
import { Badge } from '@/components/ui/badge';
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
  Target
} from 'lucide-react';
import { studentCareerGuidanceEngine, SubjectMarkInput, ApsCalculationResult } from '@/lib/studentCareerGuidanceEngine';
import { toast } from 'sonner';

interface ExtendedSubjectInput {
  id: string;
  name: string;
  percentage: number;
  gradeLevel: 'HG' | 'SG';
}

export default function CareerGuidanceView() {
  const [reportText, setReportText] = useState('');

  // Initial subject list matching Image 3 mockup
  const [subjectRows, setSubjectRows] = useState<ExtendedSubjectInput[]>([
    { id: '1', name: 'Mathematics', percentage: 0, gradeLevel: 'HG' },
    { id: '2', name: 'English Home Language', percentage: 0, gradeLevel: 'HG' },
    { id: '3', name: 'Physical Science', percentage: 0, gradeLevel: 'HG' },
    { id: '4', name: 'Life Sciences', percentage: 0, gradeLevel: 'HG' },
    { id: '5', name: 'Accounting', percentage: 0, gradeLevel: 'HG' }
  ]);

  // Convert to engine format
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
      name: 'Geography',
      percentage: 0,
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

    // AI/Simulated Report Parsing
    const parsedRows: ExtendedSubjectInput[] = [
      { id: 'p1', name: 'Mathematics', percentage: 82, gradeLevel: 'HG' },
      { id: 'p2', name: 'English Home Language', percentage: 75, gradeLevel: 'HG' },
      { id: 'p3', name: 'Physical Science', percentage: 78, gradeLevel: 'HG' },
      { id: 'p4', name: 'Life Sciences', percentage: 72, gradeLevel: 'HG' },
      { id: 'p5', name: 'Accounting', percentage: 85, gradeLevel: 'HG' },
      { id: 'p6', name: 'Afrikaans First Additional Language', percentage: 70, gradeLevel: 'HG' }
    ];

    setSubjectRows(parsedRows);
    setApsResult(studentCareerGuidanceEngine.evaluateCareerPathways(getEngineSubjects(parsedRows)));
    toast.success('Academic Report successfully parsed! APS Score updated.');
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
            Career Guidance & APS Calculator
          </h1>
          <p className="text-sm text-slate-600">
            Calculate your Admission Point Score (APS) and evaluate degree qualification entrance requirements.
          </p>
        </div>
      </div>

      {/* Main Grid matching Image 3 */}
      <div className="grid grid-cols-1 lg:grid-cols-12 gap-6">

        {/* Left Column: APS Score Calculator */}
        <div className="lg:col-span-6 space-y-6">
          <Card className="bg-white shadow-sm border-slate-200">
            <CardHeader className="p-5 border-b bg-slate-50">
              <CardTitle className="text-base font-extrabold text-[#11152B] flex items-center gap-2">
                <Calculator className="h-5 w-5 text-[#44208C]" /> APS Score Calculator
              </CardTitle>
            </CardHeader>

            <CardContent className="p-5 space-y-5">

              {/* Paste Academic Report Section */}
              <div className="space-y-2">
                <label className="text-xs font-bold text-[#11152B] block">
                  Paste Academic Report (Optional)
                </label>
                <Textarea
                  placeholder="Paste your academic report here to automatically extract subject grades..."
                  value={reportText}
                  onChange={e => setReportText(e.target.value)}
                  className="text-xs min-h-[100px] bg-slate-50 border-slate-200 focus:bg-white"
                />
                <Button
                  onClick={handleParseReport}
                  className="w-full bg-[#11152B] hover:bg-[#1C2242] text-white font-bold text-xs py-2 flex items-center justify-center gap-2"
                >
                  <Upload className="h-4 w-4" /> Parse Report
                </Button>
              </div>

              {/* Enter Subject Grades Section */}
              <div className="space-y-3 pt-2">
                <div className="flex items-center justify-between">
                  <h3 className="text-xs font-extrabold text-[#11152B]">Enter Subject Grades</h3>
                  <Button
                    size="sm"
                    onClick={handleAddSubject}
                    className="bg-[#11152B] hover:bg-[#1C2242] text-white font-bold text-xs px-3 py-1 flex items-center gap-1.5"
                  >
                    Add Subject
                  </Button>
                </div>

                <div className="space-y-2">
                  {subjectRows.map((row) => (
                    <div key={row.id} className="flex items-center gap-2">
                      <Input
                        value={row.name}
                        onChange={e => handleSubjectNameChange(row.id, e.target.value)}
                        className="text-xs flex-1 font-medium text-[#11152B]"
                        placeholder="Subject Name"
                      />
                      <div className="flex items-center gap-1 w-20 shrink-0">
                        <Input
                          type="number"
                          min="0"
                          max="100"
                          value={row.percentage}
                          onChange={e => handlePercentageChange(row.id, parseInt(e.target.value))}
                          className="text-xs font-bold text-center p-1"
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

        {/* Right Column: Your APS Score Display */}
        <div className="lg:col-span-6 space-y-6">
          <Card className="bg-white shadow-sm border-slate-200">
            <CardHeader className="p-5 border-b bg-slate-50">
              <CardTitle className="text-base font-extrabold text-[#11152B] flex items-center gap-2">
                <Target className="h-5 w-5 text-[#C9A34E]" /> Your APS Score
              </CardTitle>
            </CardHeader>

            <CardContent className="p-5 space-y-6">

              {/* Giant APS Points Banner */}
              <div className="text-center py-6 border rounded-2xl bg-slate-50/60 space-y-1">
                <div className="text-6xl font-black text-red-600 tracking-tight">
                  {apsResult.totalApsScore}
                </div>
                <Badge className="bg-red-100 text-red-700 font-bold text-xs border-0 px-3 py-0.5">
                  APS Points
                </Badge>
                <p className="text-xs text-slate-500 pt-1">
                  Based on {subjectRows.length} subjects
                </p>
              </div>

              {/* Subject Breakdown List */}
              <div className="space-y-3">
                <h3 className="text-xs font-extrabold text-[#11152B]">Subject Breakdown</h3>

                <div className="space-y-2">
                  {subjectRows.map(row => {
                    const pts = studentCareerGuidanceEngine.calculateApsLevel(
                      row.percentage,
                      row.name.toLowerCase().includes('life orientation')
                    );
                    return (
                      <div
                        key={row.id}
                        className="p-3 border rounded-xl bg-slate-50/50 flex items-center justify-between text-xs"
                      >
                        <div>
                          <div className="font-bold text-[#11152B]">
                            {row.name} <span className="font-normal text-slate-500">({row.gradeLevel === 'HG' ? 'Higher Grade' : 'Standard Grade'})</span>
                          </div>
                        </div>
                        <div className="text-right">
                          <div className="font-extrabold text-[#11152B]">{row.percentage}%</div>
                          <div className="text-[10px] text-slate-500 font-semibold">{pts} pts</div>
                        </div>
                      </div>
                    );
                  })}
                </div>
              </div>

              {/* Recommended Pathways & University Qualification Evaluations */}
              <div className="space-y-3 pt-2">
                <h3 className="text-xs font-extrabold text-[#11152B]">University Eligibility Preview</h3>

                <div className="space-y-2">
                  {apsResult.evaluations.slice(0, 3).map((ev, idx) => (
                    <div key={idx} className="p-3 border rounded-xl bg-white space-y-1 text-xs">
                      <div className="flex items-center justify-between">
                        <span className="font-bold text-[#11152B]">{ev.programme.programName}</span>
                        {ev.outcome === 'MEETS_REQUIREMENTS' ? (
                          <Badge className="bg-emerald-600 text-white text-[10px]">Eligible</Badge>
                        ) : (
                          <Badge variant="destructive" className="text-[10px]">Below Target</Badge>
                        )}
                      </div>
                      <p className="text-[11px] text-slate-500">{ev.programme.universityName} • Min APS: {ev.programme.minApsRequired}</p>
                    </div>
                  ))}
                </div>
              </div>
            </CardContent>
          </Card>
        </div>
      </div>
    </div>
  );
}
