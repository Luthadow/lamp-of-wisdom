import React, { useState } from 'react';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select';
import { Checkbox } from '@/components/ui/checkbox';
import { Badge } from '@/components/ui/badge';
import { ScrollArea } from '@/components/ui/scroll-area';
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@/components/ui/tabs';
import { 
  FileText, 
  Settings, 
  Download, 
  Eye, 
  Clock,
  Target,
  BookOpen,
  Zap,
  ShieldCheck,
  AlertTriangle,
  CheckCircle2,
  FileCheck,
  Award,
  Sparkles
} from 'lucide-react';
import { toast } from 'sonner';
import { useAuth } from '@/contexts/AuthContext';
import { examinationIntelligence, ExaminationValidationReport } from '@/lib/examinationIntelligence';
import { QuestionPaper, Question } from '@/lib/questionGenerator';
import { apiFetch, apiUrl } from '@/lib/api';

type GeneratedPaperResponse = Partial<Omit<QuestionPaper, 'sections'>> & {
  paperId?: string;
  createdAtUtc?: string;
  sections?: Array<{
    id?: string;
    title?: string;
    instructions?: string;
    totalMarks?: number;
    timeAllocation?: number;
    questions?: Partial<Question>[];
  }>;
};

export default function QuestionPaperGenerator() {
  const { user } = useAuth();
  const isLearner = user?.role === 'learner';
  const [paperConfig, setPaperConfig] = useState({
    title: '',
    subject: 'Mathematics',
    grade: 'Grade 12',
    curriculum: 'CAPS', // 'CAPS' | 'IEB' | 'Cambridge International'
    duration: 120,
    totalMarks: 100, // 50, 100, 150
    topics: ['Algebra', 'Functions', 'Calculus'] as string[],
    difficulty: 'mixed' as 'easy' | 'medium' | 'hard' | 'mixed',
    examType: 'exam' as QuestionPaper['examType']
  });

  const [generatedPaper, setGeneratedPaper] = useState<QuestionPaper | null>(null);
  const [validationReport, setValidationReport] = useState<ExaminationValidationReport | null>(null);
  const [isGenerating, setIsGenerating] = useState(false);
  const [activeTab, setActiveTab] = useState<'paper' | 'memorandum' | 'validation'>('paper');

  const subjects = [
    'Mathematics', 'Physical Sciences', 'Life Sciences', 'English', 
    'Afrikaans', 'History', 'Geography', 'Accounting', 'Business Studies'
  ];

  const grades = [
    'Grade 8', 'Grade 9', 'Grade 10', 'Grade 11', 'Grade 12'
  ];

  const curricula = ['CAPS', 'IEB', 'Cambridge International'];

  const topicsBySubject = {
    'Mathematics': [
      'Algebra', 'Functions', 'Calculus', 'Geometry', 'Trigonometry', 
      'Statistics', 'Probability', 'Number Patterns'
    ],
    'Physical Sciences': [
      'Mechanics', 'Waves', 'Electricity', 'Magnetism', 'Matter', 
      'Chemical Systems', 'Chemical Change', 'Organic Chemistry'
    ],
    'Life Sciences': [
      'Life at Molecular Level', 'Life Processes', 'Environmental Studies', 
      'Diversity', 'Evolution', 'Human Impact'
    ],
    'English': [
      'Comprehension', 'Language', 'Literature', 'Creative Writing', 
      'Grammar', 'Poetry Analysis'
    ]
  };

  const PAPER_STORAGE_KEY = 'lampofwisdom_generated_paper';

  React.useEffect(() => {
    try {
      const saved = localStorage.getItem(PAPER_STORAGE_KEY);
      if (saved) {
        const parsed = JSON.parse(saved);
        if (parsed.paper) setGeneratedPaper(parsed.paper);
        if (parsed.report) setValidationReport(parsed.report);
      }
    } catch {
      // Ignore storage error
    }
  }, []);

  const savePaperToStorage = (paper: QuestionPaper | null, report: ExaminationValidationReport | null) => {
    try {
      if (paper) {
        localStorage.setItem(PAPER_STORAGE_KEY, JSON.stringify({ paper, report }));
      }
    } catch {
      // Ignore storage error
    }
  };

  const handleGeneratePaper = async () => {
    if (!paperConfig.title || !paperConfig.subject || !paperConfig.grade) {
      toast.error('Please complete paper title, subject, and grade');
      return;
    }

    setIsGenerating(true);

    try {
      const response = await apiFetch(apiUrl('/api/v1/academic/paper/generate'), {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          title: paperConfig.title,
          subject: paperConfig.subject,
          grade: paperConfig.grade,
          curriculum: paperConfig.curriculum,
          duration: paperConfig.duration,
          totalMarks: paperConfig.totalMarks,
          topics: paperConfig.topics,
          difficulty: paperConfig.difficulty,
          examType: paperConfig.examType
        })
      });
      if (!response.ok) {
        throw new Error(`Question generation service is unavailable (HTTP ${response.status}).`);
      }

      const apiPaper: GeneratedPaperResponse = await response.json();
      if (!apiPaper.paperId || !apiPaper.sections?.length) {
        throw new Error('Question generation service returned an incomplete paper.');
      }

      const paper: QuestionPaper = {
        id: apiPaper.paperId,
        title: apiPaper.title || paperConfig.title,
        subject: apiPaper.subject || paperConfig.subject,
        grade: apiPaper.grade || paperConfig.grade,
        curriculum: apiPaper.curriculum || paperConfig.curriculum,
        duration: apiPaper.duration || paperConfig.duration,
        totalMarks: apiPaper.totalMarks || paperConfig.totalMarks,
        instructions: apiPaper.instructions || [],
        sections: apiPaper.sections.map(sec => ({
          id: sec.id || `sec_${Date.now()}`,
          title: sec.title || 'Section',
          instructions: sec.instructions || '',
          totalMarks: sec.totalMarks || 0,
          timeAllocation: sec.timeAllocation || 0,
          questions: (sec.questions || []).map(q => ({
            id: q.id || `q_${Date.now()}`,
            type: q.type || 'multiple_choice',
            subject: paperConfig.subject,
            topic: paperConfig.topics[0] || 'Core Concepts',
            difficulty: paperConfig.difficulty === 'mixed' ? 'medium' : paperConfig.difficulty,
            grade: paperConfig.grade,
            curriculum: paperConfig.curriculum,
            question: q.question || '',
            options: q.options || [],
            correctAnswer: q.correctAnswer || '',
            explanation: q.explanation || '',
            points: q.points || 2,
            timeEstimate: q.timeEstimate || 2,
            bloomsTaxonomy: q.bloomsTaxonomy || 'remember',
            keywords: [paperConfig.subject.toLowerCase()],
            visualSvg: q.visualSvg,
            sympyValidated: q.sympyValidated ?? false
          }))
        })),
        createdAt: apiPaper.createdAtUtc || new Date().toISOString(),
        createdBy: apiPaper.createdBy || user?.name || 'Unknown',
        difficulty: paperConfig.difficulty,
        examType: paperConfig.examType,
        status: apiPaper.status || 'DRAFT',
        version: 1
      };

      const report = examinationIntelligence.validateExamination(paper);
      setGeneratedPaper(paper);
      setValidationReport(report);
      savePaperToStorage(paper, report);
      toast.success(`Question paper generated (${paper.totalMarks} Marks) & validated successfully!`);

    } catch (error: unknown) {
      toast.error(`Generation error: ${error instanceof Error ? error.message : 'Failed to generate paper'}`);
    } finally {
      setIsGenerating(false);
    }
  };

  const handleTopicToggle = (topic: string) => {
    setPaperConfig(prev => ({
      ...prev,
      topics: prev.topics.includes(topic)
        ? prev.topics.filter(t => t !== topic)
        : [...prev.topics, topic]
    }));
  };

  const handleApprove = async () => {
    if (!generatedPaper) return;

    try {
      const response = await apiFetch(apiUrl('/api/v1/academic/paper/approve'), {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          paperId: generatedPaper.id,
          moderatorId: 'Teacher_Studio_Mod_01',
          notes: 'Approved via Teacher Moderation Studio'
        })
      });
      if (!response.ok) {
        throw new Error(`Approval service returned HTTP ${response.status}.`);
      }
    } catch (error) {
      toast.error(error instanceof Error ? error.message : 'Unable to approve the paper.');
      return;
    }

    const updatedPaper: QuestionPaper = {
      ...generatedPaper,
      status: 'APPROVED',
      moderatedBy: 'Teacher_Studio_Mod_01',
      moderatedAt: new Date().toISOString()
    };
    const updatedReport = validationReport ? { ...validationReport, status: 'APPROVED' as const } : null;
    setGeneratedPaper(updatedPaper);
    setValidationReport(updatedReport);
    savePaperToStorage(updatedPaper, updatedReport);
    toast.success('Assessment paper approved by teacher moderation');
  };

  const handlePublish = async () => {
    if (!generatedPaper) return;
    if (generatedPaper.status !== 'APPROVED') {
      toast.error('Teacher approval is required prior to learner publication');
      return;
    }

    try {
      const response = await apiFetch(apiUrl('/api/v1/academic/paper/publish'), {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          paperId: generatedPaper.id,
          moderatorId: 'Teacher_Studio_Mod_01',
          notes: 'Published for learner universe access'
        })
      });
      if (!response.ok) {
        throw new Error(`Publication service returned HTTP ${response.status}.`);
      }
    } catch (error) {
      toast.error(error instanceof Error ? error.message : 'Unable to publish the paper.');
      return;
    }

    const updatedPaper: QuestionPaper = {
      ...generatedPaper,
      status: 'PUBLISHED',
      publicationDate: new Date().toISOString()
    };
    const updatedReport = validationReport ? { ...validationReport, status: 'PUBLISHED' as const } : null;
    setGeneratedPaper(updatedPaper);
    setValidationReport(updatedReport);
    savePaperToStorage(updatedPaper, updatedReport);
    toast.success('Assessment paper officially published for learner universe access!');
  };

  const escapeHtml = (value: string): string => value.replace(/[&<>"']/g, character => ({
    '&': '&amp;',
    '<': '&lt;',
    '>': '&gt;',
    '"': '&quot;',
    "'": '&#39;'
  })[character] || character);

  const openPrintView = (includeAnswers: boolean) => {
    if (!generatedPaper) return;
    try {
      const printWindow = window.open('', '_blank');
      if (!printWindow) {
        throw new Error('Allow pop-ups to open the print view.');
      }

      const sections = generatedPaper.sections.map(section => `
        <section>
          <h2>${escapeHtml(section.title)} <small>(${section.totalMarks} marks)</small></h2>
          ${section.instructions ? `<p>${escapeHtml(section.instructions)}</p>` : ''}
          ${section.questions.map((question, index) => `
            <article>
              <h3>Question ${index + 1} <span>[${question.points} marks]</span></h3>
              <p>${escapeHtml(question.question)}</p>
              ${question.options?.length
                ? `<ol type="A">${question.options.map(option => `<li>${escapeHtml(option)}</li>`).join('')}</ol>`
                : ''}
              ${includeAnswers
                ? `<p><strong>Answer:</strong> ${escapeHtml(Array.isArray(question.correctAnswer) ? question.correctAnswer.join(', ') : question.correctAnswer || 'Not provided')}</p>
                   <p><strong>Explanation:</strong> ${escapeHtml(question.explanation || 'Not provided')}</p>`
                : ''}
            </article>
          `).join('')}
        </section>
      `).join('');
      const documentTitle = `${generatedPaper.title} — ${includeAnswers ? 'Confidential Memorandum' : 'Question Paper'}`;
      printWindow.document.write(`<!doctype html>
        <html lang="en">
          <head>
            <meta charset="utf-8">
            <title>${escapeHtml(documentTitle)}</title>
            <style>
              body { color: #11152b; font: 12pt Arial, sans-serif; margin: 24mm; }
              header { border-bottom: 3px solid #c9a34e; margin-bottom: 24px; padding-bottom: 16px; }
              h1 { color: #44208c; margin-bottom: 8px; }
              h2 { border-bottom: 1px solid #ccc; color: #44208c; padding-bottom: 6px; }
              h2 small, article h3 span { color: #555; font-size: 10pt; }
              article { break-inside: avoid; margin: 20px 0; }
              article h3 { font-size: 12pt; }
              @media print { body { margin: 15mm; } }
            </style>
          </head>
          <body>
            <header>
              <h1>${escapeHtml(documentTitle)}</h1>
              <p>${escapeHtml(generatedPaper.subject)} · ${escapeHtml(generatedPaper.grade)} · ${escapeHtml(generatedPaper.curriculum || '')}</p>
              <p>${generatedPaper.duration} minutes · ${generatedPaper.totalMarks} marks</p>
            </header>
            ${generatedPaper.instructions.length
              ? `<section><h2>Instructions</h2><ul>${generatedPaper.instructions.map(instruction => `<li>${escapeHtml(instruction)}</li>`).join('')}</ul></section>`
              : ''}
            ${sections}
          </body>
        </html>`);
      printWindow.document.close();
      printWindow.focus();
      window.setTimeout(() => printWindow.print(), 250);
      toast.success('Print view opened. Choose “Save as PDF” in the print dialog to export.');
    } catch (error) {
      toast.error(error instanceof Error ? error.message : 'Unable to open the print view.');
    }
  };

  return (
    <div className="space-y-6 text-[#11152B] font-sans">
      {/* Header */}
      <div className="text-center">
        <h1 className="text-3xl font-bold bg-gradient-to-r from-purple-700 via-indigo-600 to-amber-600 bg-clip-text text-transparent">
          📝 AI Question Generator & Examination Intelligence
        </h1>
        <p className="text-muted-foreground mt-2">
          Generate CAPS, IEB & Cambridge exam papers with SymPy validation, SVG diagrams & marking memorandums
        </p>
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        {/* Configuration Panel */}
        <div className="lg:col-span-1">
          <Card className="border-purple-200 shadow-sm">
            <CardHeader className="bg-purple-50/50 pb-4">
              <CardTitle className="flex items-center gap-2 text-purple-900 text-lg">
                <Settings className="h-5 w-5 text-purple-700" />
                Assessment Blueprint Config
              </CardTitle>
            </CardHeader>
            <CardContent className="space-y-4 pt-4">
              <div className="space-y-2">
                <Label htmlFor="title">Paper Title *</Label>
                <Input
                  id="title"
                  placeholder="e.g., Grade 12 Mathematics Prelim Paper 1"
                  value={paperConfig.title}
                  onChange={(e) => setPaperConfig(prev => ({ ...prev, title: e.target.value }))}
                />
              </div>

              <div className="grid grid-cols-2 gap-3">
                <div className="space-y-2">
                  <Label htmlFor="curriculum">Curriculum</Label>
                  <Select
                    value={paperConfig.curriculum}
                    onValueChange={(value) => setPaperConfig(prev => ({ ...prev, curriculum: value }))}
                  >
                    <SelectTrigger>
                      <SelectValue placeholder="Curriculum" />
                    </SelectTrigger>
                    <SelectContent>
                      {curricula.map((curr) => (
                        <SelectItem key={curr} value={curr}>
                          {curr}
                        </SelectItem>
                      ))}
                    </SelectContent>
                  </Select>
                </div>

                <div className="space-y-2">
                  <Label htmlFor="subject">Subject</Label>
                  <Select
                    value={paperConfig.subject}
                    onValueChange={(value) => setPaperConfig(prev => ({ ...prev, subject: value, topics: [] }))}
                  >
                    <SelectTrigger>
                      <SelectValue placeholder="Subject" />
                    </SelectTrigger>
                    <SelectContent>
                      {subjects.map((subject) => (
                        <SelectItem key={subject} value={subject}>
                          {subject}
                        </SelectItem>
                      ))}
                    </SelectContent>
                  </Select>
                </div>
              </div>

              <div className="grid grid-cols-2 gap-3">
                <div className="space-y-2">
                  <Label htmlFor="grade">Grade</Label>
                  <Select
                    value={paperConfig.grade}
                    onValueChange={(value) => setPaperConfig(prev => ({ ...prev, grade: value }))}
                  >
                    <SelectTrigger>
                      <SelectValue placeholder="Grade" />
                    </SelectTrigger>
                    <SelectContent>
                      {grades.map((grade) => (
                        <SelectItem key={grade} value={grade}>
                          {grade}
                        </SelectItem>
                      ))}
                    </SelectContent>
                  </Select>
                </div>

                <div className="space-y-2">
                  <Label htmlFor="examType">Exam Type</Label>
                  <Select
                    value={paperConfig.examType}
                    onValueChange={(value) => {
                      if (value === 'exam' || value === 'test' || value === 'quiz' || value === 'assignment' || value === 'practice') {
                        setPaperConfig(prev => ({ ...prev, examType: value }));
                      }
                    }}
                  >
                    <SelectTrigger>
                      <SelectValue placeholder="Type" />
                    </SelectTrigger>
                    <SelectContent>
                      <SelectItem value="exam">Examination</SelectItem>
                      <SelectItem value="test">Class Test</SelectItem>
                      <SelectItem value="quiz">Quiz</SelectItem>
                      <SelectItem value="assignment">Assignment</SelectItem>
                      <SelectItem value="practice">Practice Set</SelectItem>
                    </SelectContent>
                  </Select>
                </div>
              </div>

              {/* Total Marks Preset (50, 100, 150) */}
              <div className="space-y-2">
                <Label>Total Marks Target</Label>
                <div className="grid grid-cols-3 gap-2">
                  {[50, 100, 150].map((marks) => (
                    <Button
                      key={marks}
                      type="button"
                      variant={paperConfig.totalMarks === marks ? 'default' : 'outline'}
                      className={paperConfig.totalMarks === marks ? 'bg-purple-700 hover:bg-purple-800' : ''}
                      onClick={() => setPaperConfig(prev => ({
                        ...prev,
                        totalMarks: marks,
                        duration: marks === 50 ? 60 : marks === 100 ? 120 : 180
                      }))}
                    >
                      {marks} Marks
                    </Button>
                  ))}
                </div>
              </div>

              <div className="space-y-2">
                <Label htmlFor="duration">Duration (Minutes)</Label>
                <Input
                  id="duration"
                  type="number"
                  value={paperConfig.duration}
                  onChange={(e) => setPaperConfig(prev => ({ ...prev, duration: parseInt(e.target.value) || 60 }))}
                />
              </div>

              {/* Topics Selection */}
              {paperConfig.subject && (
                <div className="space-y-2">
                  <Label className="text-sm font-medium">Focus Topics</Label>
                  <div className="space-y-1.5 max-h-28 overflow-y-auto border rounded-md p-2 bg-slate-50/50">
                    {topicsBySubject[paperConfig.subject as keyof typeof topicsBySubject]?.map((topic) => (
                      <div key={topic} className="flex items-center space-x-2">
                        <Checkbox
                          id={topic}
                          checked={paperConfig.topics.includes(topic)}
                          onCheckedChange={() => handleTopicToggle(topic)}
                        />
                        <Label htmlFor={topic} className="text-xs cursor-pointer">{topic}</Label>
                      </div>
                    ))}
                  </div>
                </div>
              )}

              {/* Generate Trigger */}
              <Button 
                onClick={handleGeneratePaper} 
                className="w-full bg-purple-700 hover:bg-purple-800 text-white font-medium py-2.5 shadow-sm"
                disabled={isGenerating}
              >
                {isGenerating ? (
                  <>
                    <Zap className="h-4 w-4 mr-2 animate-spin" />
                    Generating Paper & Validation...
                  </>
                ) : (
                  <>
                    <Sparkles className="h-4 w-4 mr-2" />
                    Generate AI Assessment
                  </>
                )}
              </Button>
            </CardContent>
          </Card>
        </div>

        {/* Display & Moderation Panel */}
        <div className="lg:col-span-2">
          {generatedPaper ? (
            <Card className="border-purple-200">
              <CardHeader className="pb-3 border-b">
                <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-3">
                  <div>
                    <CardTitle className="text-xl font-bold flex items-center gap-2 text-purple-950">
                      <BookOpen className="h-5 w-5 text-purple-700" />
                      {generatedPaper.title}
                    </CardTitle>
                    <div className="flex items-center gap-2 mt-1">
                      <Badge variant="outline">{generatedPaper.curriculum}</Badge>
                      <Badge variant="outline">{generatedPaper.subject}</Badge>
                      <Badge variant="outline">{generatedPaper.grade}</Badge>
                      <Badge className={
                        generatedPaper.status === 'PUBLISHED' ? 'bg-green-600' :
                        generatedPaper.status === 'APPROVED' ? 'bg-blue-600' : 'bg-amber-600'
                      }>
                        {generatedPaper.status}
                      </Badge>
                    </div>
                  </div>

                  <div className="flex items-center gap-2 flex-wrap">
                    {/* Educator / Admin Moderation Actions */}
                    {!isLearner && generatedPaper.status === 'DRAFT' && (
                      <Button variant="default" size="sm" onClick={handleApprove} className="bg-blue-600 hover:bg-blue-700">
                        <CheckCircle2 className="h-4 w-4 mr-1.5" />
                        Approve Paper
                      </Button>
                    )}
                    {!isLearner && generatedPaper.status === 'APPROVED' && (
                      <Button variant="default" size="sm" onClick={handlePublish} className="bg-green-600 hover:bg-green-700">
                        <Award className="h-4 w-4 mr-1.5" />
                        Publish
                      </Button>
                    )}

                    {/* Learners can print only papers that have been published. */}
                    {(!isLearner || generatedPaper.status === 'PUBLISHED') && (
                      <Button variant="outline" size="sm" onClick={() => openPrintView(false)} className="border-purple-300 text-purple-900 hover:bg-purple-50">
                        <Download className="h-4 w-4 mr-1.5 text-purple-700" />
                        Print Question Paper / Save PDF
                      </Button>
                    )}

                    {isLearner && generatedPaper.status !== 'PUBLISHED' && (
                      <Badge variant="outline" className="border-amber-300 bg-amber-50 text-amber-800 p-2 text-xs">
                        <AlertTriangle className="h-3.5 w-3.5 mr-1 text-amber-600" />
                        Paper Not Yet Published by Teacher
                      </Badge>
                    )}

                    {/* Teacher-only confidential memorandum. */}
                    {!isLearner && (
                      <>
                        <Button variant="outline" size="sm" onClick={() => openPrintView(true)} className="border-indigo-300 text-indigo-900 hover:bg-indigo-50">
                          <FileText className="h-4 w-4 mr-1.5 text-indigo-700" />
                          Print Memorandum / Save PDF
                        </Button>
                        <Button variant="default" size="sm" disabled title="ZIP export is unavailable until the backend returns a real archive." className="bg-[#44208C] hover:bg-[#33186B] text-white font-semibold">
                          <Download className="h-4 w-4 mr-1.5" />
                          ZIP Package Unavailable
                        </Button>
                      </>
                    )}
                  </div>
                </div>

                <Tabs
                  value={activeTab}
                  onValueChange={(value) => {
                    if (value === 'paper' || value === 'memorandum' || value === 'validation') {
                      setActiveTab(value);
                    }
                  }}
                  className="mt-4"
                >
                  <TabsList className={`grid ${!isLearner ? 'grid-cols-3' : 'grid-cols-2'} w-full sm:w-auto`}>
                    <TabsTrigger value="paper">Question Paper</TabsTrigger>
                    {!isLearner && <TabsTrigger value="memorandum">Marking Memorandum</TabsTrigger>}
                    <TabsTrigger value="validation">QA Validation ({validationReport?.qualityScore || 100}%)</TabsTrigger>
                  </TabsList>
                </Tabs>
              </CardHeader>

              <CardContent className="pt-4">
                <ScrollArea className="h-[520px] pr-3">
                  {activeTab === 'paper' && (
                    <div className="space-y-6">
                      {/* Paper Summary Header */}
                      <div className="bg-purple-50/60 p-4 rounded-lg border border-purple-100 flex justify-between items-center text-sm">
                        <div className="flex items-center gap-4">
                          <span className="flex items-center gap-1 font-medium text-purple-900">
                            <Clock className="h-4 w-4 text-purple-700" />
                            Duration: {generatedPaper.duration} Mins
                          </span>
                          <span className="flex items-center gap-1 font-medium text-purple-900">
                            <Target className="h-4 w-4 text-purple-700" />
                            Total Marks: {generatedPaper.totalMarks}
                          </span>
                        </div>
                        {generatedPaper.estimatedCostZAR && (
                          <span className="text-xs text-slate-500">
                            AI Attributed Cost: R{generatedPaper.estimatedCostZAR.toFixed(2)} ZAR
                          </span>
                        )}
                      </div>

                      {/* Instructions */}
                      <div className="space-y-2">
                        <h3 className="font-semibold text-sm text-slate-900">Examination Instructions:</h3>
                        <ul className="list-disc list-inside space-y-1 text-xs text-slate-600 bg-slate-50 p-3 rounded-md">
                          {generatedPaper.instructions.map((inst, i) => (
                            <li key={i}>{inst}</li>
                          ))}
                        </ul>
                      </div>

                      {/* Sections & Questions */}
                      {generatedPaper.sections.map((section, sIdx) => (
                        <div key={section.id} className="space-y-4">
                          <div className="border-b pb-2 flex justify-between items-center bg-slate-100/70 p-2 rounded">
                            <h3 className="font-bold text-slate-800 text-sm">{section.title}</h3>
                            <Badge variant="secondary">[{section.totalMarks} Marks]</Badge>
                          </div>

                          {section.questions.map((q, qIdx) => (
                            <div key={q.id} className="border rounded-lg p-4 space-y-3 bg-white shadow-2xs">
                              <div className="flex items-start justify-between">
                                <span className="font-semibold text-sm text-purple-900">
                                  Q{sIdx + 1}.{qIdx + 1} ({q.points} Marks)
                                </span>
                                <div className="flex items-center gap-1.5 flex-wrap">
                                  <Badge variant="outline" className="text-xs">{q.bloomsTaxonomy}</Badge>
                                  <Badge variant="outline" className="text-xs">{q.difficulty}</Badge>
                                  {q.sympyValidated && (
                                    <Badge className="bg-emerald-100 text-emerald-800 text-xs border-emerald-300">
                                      SymPy Verified
                                    </Badge>
                                  )}
                                </div>
                              </div>

                              <p className="text-sm text-slate-800 font-medium">{q.question}</p>

                              {/* Visual SVG Diagram if present */}
                              {q.visualSvg && (
                                <div
                                  className="my-2 max-w-md mx-auto"
                                  dangerouslySetInnerHTML={{ __html: q.visualSvg }}
                                />
                              )}

                              {/* Multiple Choice Options */}
                              {q.options && (
                                <div className="grid grid-cols-1 sm:grid-cols-2 gap-2 mt-2">
                                  {q.options.map((opt, oIdx) => (
                                    <div key={oIdx} className="text-xs p-2 rounded border bg-slate-50/70 text-slate-700">
                                      {opt}
                                    </div>
                                  ))}
                                </div>
                              )}
                            </div>
                          ))}
                        </div>
                      ))}
                    </div>
                  )}

                  {activeTab === 'memorandum' && (
                    <div className="space-y-6">
                      <div className="bg-emerald-50 border border-emerald-200 p-4 rounded-lg">
                        <h3 className="font-bold text-emerald-900 text-sm mb-1 flex items-center gap-2">
                          <CheckCircle2 className="h-4 w-4 text-emerald-700" />
                          Official Teacher Marking Memorandum & Rubric
                        </h3>
                        <p className="text-xs text-emerald-700">
                          Step-by-step marking guidelines independently validated for 100% mark total balance.
                        </p>
                      </div>

                      {generatedPaper.sections.map((sec, sIdx) => (
                        <div key={sec.id} className="space-y-4">
                          <h4 className="font-semibold text-sm text-slate-900 border-b pb-1">{sec.title} Memorandum</h4>
                          {sec.questions.map((q, qIdx) => (
                            <div key={q.id} className="border border-emerald-100 rounded-lg p-4 bg-emerald-50/20 space-y-2">
                              <div className="flex justify-between items-center">
                                <span className="font-semibold text-xs text-emerald-950">
                                  Memorandum Q{sIdx + 1}.{qIdx + 1} [{q.points} Marks]
                                </span>
                                <Badge className="bg-emerald-100 text-emerald-800">
                                  Answer: {q.correctAnswer}
                                </Badge>
                              </div>

                              <p className="text-xs text-slate-700"><strong>Explanation:</strong> {q.explanation}</p>

                              {q.memorandum && (
                                <div className="mt-3 space-y-1.5 border-t pt-2">
                                  <span className="text-xs font-semibold text-slate-800">Step-by-Step Mark Breakdown:</span>
                                  {q.memorandum.stepByStepSolutions.map((step) => (
                                    <div key={step.stepNumber} className="text-xs flex justify-between bg-white p-2 rounded border text-slate-700">
                                      <span>Step {step.stepNumber}: {step.description}</span>
                                      <Badge variant="outline" className="text-xs">[{step.marks} mark{step.marks > 1 ? 's' : ''}]</Badge>
                                    </div>
                                  ))}
                                  {q.memorandum.partialCreditRules && (
                                    <p className="text-[11px] text-amber-700 italic mt-1">
                                      Note: {q.memorandum.partialCreditRules}
                                    </p>
                                  )}
                                </div>
                              )}
                            </div>
                          ))}
                        </div>
                      ))}
                    </div>
                  )}

                  {activeTab === 'validation' && (
                    <div className="space-y-4">
                      {validationReport && (
                        <div className="space-y-4">
                          <div className="flex items-center justify-between p-4 bg-slate-50 border rounded-lg">
                            <div className="flex items-center gap-3">
                              <ShieldCheck className="h-6 w-6 text-purple-700" />
                              <div>
                                <h4 className="font-bold text-sm text-slate-900">Academic Quality & Originality Audit</h4>
                                <p className="text-xs text-slate-500">SymPy Math Validated Count: {validationReport.sympyValidatedCount} Questions</p>
                              </div>
                            </div>
                            <div className="text-right">
                              <Badge className={validationReport.qualityScore >= 80 ? 'bg-green-600 text-white' : 'bg-amber-600 text-white'}>
                                Quality Score: {validationReport.qualityScore}%
                              </Badge>
                            </div>
                          </div>

                          <div className="space-y-2">
                            <h4 className="font-semibold text-xs text-slate-800">Validation Findings & Rules Checklist:</h4>
                            {validationReport.findings.length > 0 ? (
                              validationReport.findings.map((finding, idx) => (
                                <div key={idx} className="p-3 border rounded-md bg-amber-50/50 border-amber-200 text-xs flex items-start gap-2 text-amber-900">
                                  <AlertTriangle className="h-4 w-4 text-amber-600 shrink-0 mt-0.5" />
                                  <div>
                                    <span className="font-bold">[{finding.category.toUpperCase()}]</span> {finding.message}
                                  </div>
                                </div>
                              ))
                            ) : (
                              <div className="p-4 border rounded-md bg-green-50 border-green-200 text-xs text-green-800 flex items-center gap-2">
                                <CheckCircle2 className="h-4 w-4 text-green-600" />
                                <span>Zero validation defects detected. Examination paper complies with CAPS/IEB/Cambridge assessment standards.</span>
                              </div>
                            )}
                          </div>
                        </div>
                      )}
                    </div>
                  )}
                </ScrollArea>
              </CardContent>
            </Card>
          ) : (
            <Card className="border-dashed border-2">
              <CardContent className="p-16 text-center">
                <FileText className="h-16 w-16 text-purple-300 mx-auto mb-4" />
                <h3 className="text-lg font-medium text-slate-900 mb-1">
                  No Question Paper Generated Yet
                </h3>
                <p className="text-sm text-slate-500 max-w-sm mx-auto">
                  Configure curriculum (CAPS/IEB/Cambridge), total marks (50, 100, 150), and click "Generate AI Assessment" to build an examination.
                </p>
              </CardContent>
            </Card>
          )}
        </div>
      </div>
    </div>
  );
}
