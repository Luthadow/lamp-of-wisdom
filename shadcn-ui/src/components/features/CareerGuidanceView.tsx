import React, { useState } from 'react';
import { Card, CardContent, CardHeader, CardTitle, CardDescription } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Badge } from '@/components/ui/badge';
import { GraduationCap, BookOpen, CheckCircle, AlertTriangle, XCircle, Info, Award, Compass } from 'lucide-react';
import { studentCareerGuidanceEngine, SubjectMarkInput, ApsCalculationResult } from '@/lib/studentCareerGuidanceEngine';
import { BRAND_CONFIG } from '@/lib/brandConfig';
import { toast } from 'sonner';

export default function CareerGuidanceView() {
  const [subjects, setSubjects] = useState<SubjectMarkInput[]>([
    { subjectName: 'Mathematics', percentageMark: 82, mathType: 'MATHEMATICS' },
    { subjectName: 'Physical Sciences', percentageMark: 78 },
    { subjectName: 'Life Sciences', percentageMark: 75 },
    { subjectName: 'English Home Language', percentageMark: 72, languageType: 'HOME_LANGUAGE' },
    { subjectName: 'Afrikaans First Additional Language', percentageMark: 70, languageType: 'FIRST_ADDITIONAL_LANGUAGE' },
    { subjectName: 'Accounting', percentageMark: 85 }
  ]);

  const [apsResult, setApsResult] = useState<ApsCalculationResult>(
    studentCareerGuidanceEngine.evaluateCareerPathways(subjects)
  );

  const handleMarkChange = (index: number, newMark: number) => {
    const updated = [...subjects];
    updated[index].percentageMark = Math.max(0, Math.min(100, isNaN(newMark) ? 0 : newMark));
    setSubjects(updated);
    setApsResult(studentCareerGuidanceEngine.evaluateCareerPathways(updated));
  };

  return (
    <div className="max-w-5xl mx-auto p-6 space-y-6 bg-[#F8F6F1] min-h-screen text-[#25213A]">
      {/* Header */}
      <div className="flex flex-col md:flex-row items-start md:items-center justify-between gap-4 border-b pb-4 border-slate-200">
        <div>
          <div className="flex items-center gap-2">
            <Badge className="bg-[#44208C] text-white">Academic Intelligence</Badge>
            <Badge variant="outline" className="text-amber-700 bg-amber-50 border-amber-300">
              NSC / IEB APS Calculator
            </Badge>
          </div>
          <h1 className="text-3xl font-extrabold text-[#11152B] mt-2">
            Career Guidance & University Admission Explorer
          </h1>
          <p className="text-sm text-slate-600">
            Calculate your Admission Point Score (APS) and evaluate degree qualification entrance requirements.
          </p>
        </div>

        <div className="flex items-center gap-3">
          <Badge className="bg-[#C9A34E] text-[#11152B] font-extrabold text-lg px-4 py-2">
            Total APS: {apsResult.totalApsScore} Points
          </Badge>
        </div>
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        {/* Subject Marks Input Panel */}
        <Card className="bg-white shadow-sm">
          <CardHeader className="py-4 border-b bg-slate-50">
            <CardTitle className="text-base font-bold text-[#11152B] flex items-center gap-2">
              <BookOpen className="h-5 w-5 text-[#44208C]" />
              Subject Marks (Grade 11/12)
            </CardTitle>
            <CardDescription className="text-xs">
              Enter your percentage marks (0-100%) to calculate your APS points.
            </CardDescription>
          </CardHeader>
          <CardContent className="p-4 space-y-3">
            {subjects.map((s, idx) => (
              <div key={idx} className="flex items-center justify-between gap-2 border-b pb-2">
                <div className="space-y-0.5">
                  <div className="text-xs font-semibold text-[#11152B]">{s.subjectName}</div>
                  <div className="text-[10px] text-slate-500">
                    Level {studentCareerGuidanceEngine.calculateApsLevel(s.percentageMark, s.isLifeOrientation)}
                  </div>
                </div>
                <div className="flex items-center gap-2">
                  <Input
                    type="number"
                    min="0"
                    max="100"
                    className="w-16 text-center text-xs font-bold"
                    value={s.percentageMark}
                    onChange={e => handleMarkChange(idx, parseInt(e.target.value))}
                  />
                  <span className="text-xs font-bold text-slate-600">%</span>
                </div>
              </div>
            ))}
          </CardContent>
        </Card>

        {/* University Qualification Evaluations */}
        <div className="lg:col-span-2 space-y-4">
          <Card className="bg-white shadow-sm">
            <CardHeader className="py-4 border-b bg-slate-50">
              <CardTitle className="text-base font-bold text-[#11152B] flex items-center gap-2">
                <GraduationCap className="h-5 w-5 text-[#C9A34E]" />
                University Qualification Eligibility
              </CardTitle>
            </CardHeader>
            <CardContent className="p-4 space-y-3">
              {apsResult.evaluations.map((ev, idx) => (
                <div key={idx} className="p-4 border rounded-lg space-y-2 bg-slate-50">
                  <div className="flex items-center justify-between">
                    <div>
                      <div className="font-extrabold text-sm text-[#11152B]">{ev.programme.programName}</div>
                      <div className="text-xs text-slate-500">{ev.programme.universityName} • {ev.programme.facultyName}</div>
                    </div>
                    {ev.outcome === 'MEETS_REQUIREMENTS' && (
                      <Badge className="bg-emerald-600 text-white flex items-center gap-1">
                        <CheckCircle className="h-3 w-3" /> Meets Requirements
                      </Badge>
                    )}
                    {ev.outcome === 'PREREQUISITE_FAILURE' && (
                      <Badge className="bg-amber-600 text-white flex items-center gap-1">
                        <AlertTriangle className="h-3 w-3" /> Prerequisite Failure
                      </Badge>
                    )}
                    {ev.outcome === 'DOES_NOT_MEET_REQUIREMENTS' && (
                      <Badge variant="destructive" className="flex items-center gap-1">
                        <XCircle className="h-3 w-3" /> Below APS Target
                      </Badge>
                    )}
                  </div>

                  <div className="text-xs text-slate-700 bg-white p-2.5 rounded border">
                    {ev.explanation}
                  </div>

                  {ev.programme.disclaimerNote && (
                    <div className="text-[11px] text-slate-500 flex items-center gap-1">
                      <Info className="h-3 w-3 text-indigo-600" />
                      {ev.programme.disclaimerNote}
                    </div>
                  )}
                </div>
              ))}
            </CardContent>
          </Card>

          {/* Recommended Career Pathways */}
          <Card className="bg-white shadow-sm border-l-4 border-l-[#C9A34E]">
            <CardHeader className="py-3">
              <CardTitle className="text-sm font-bold text-[#11152B] flex items-center gap-2">
                <Compass className="h-4 w-4 text-[#C9A34E]" />
                Recommended Career Pathways
              </CardTitle>
            </CardHeader>
            <CardContent className="py-2 text-xs space-y-2">
              <div className="flex flex-wrap gap-2">
                {apsResult.recommendedCareerPathways.map((path, idx) => (
                  <Badge key={idx} className="bg-indigo-50 text-indigo-900 border-indigo-200">
                    {path}
                  </Badge>
                ))}
              </div>
              <p className="text-[10px] text-slate-500 italic mt-2">
                {apsResult.disclaimer}
              </p>
            </CardContent>
          </Card>
        </div>
      </div>
    </div>
  );
}
