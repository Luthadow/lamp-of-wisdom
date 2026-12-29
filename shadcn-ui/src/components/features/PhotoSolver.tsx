import React, { useState, useRef } from 'react';
import { Link } from 'react-router-dom';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Badge } from '@/components/ui/badge';
import { ScrollArea } from '@/components/ui/scroll-area';
import { Alert, AlertDescription, AlertTitle } from '@/components/ui/alert';
import { 
  Camera, 
  Upload, 
  Image as ImageIcon, 
  Zap, 
  Brain, 
  CheckCircle,
  Loader2,
  Download,
} from 'lucide-react';
import { useAuth } from '@/contexts/AuthContext';
import { useCurrentLearnerSubject } from '@/hooks/useLearnerOfficialSubjects';
import { apiFetch, apiUrl } from '@/lib/api';
import { toast } from 'sonner';

type PhotoSolverMode = 'DIRECT_ANSWER' | 'GUIDED_LEARNING' | 'PRACTICE';

interface PhotoSolution {
  id: string;
  problem: string;
  subject: string;
  steps: {
    step: number;
    description: string;
    formula?: string;
    explanation: string;
  }[];
  timestamp: Date;
  mode: PhotoSolverMode;
}

interface PhotoSolverApiResponse {
  success: boolean;
  scanId: string;
  extractedText: string;
  solutionSteps: string[];
  error?: string;
}

export default function PhotoSolver() {
  const { user } = useAuth();
  const { subject, isLoading: isLoadingSubject, error: subjectError, hasContextParameters } = useCurrentLearnerSubject();
  const [uploadedImage, setUploadedImage] = useState<string | null>(null);
  const [uploadedFileName, setUploadedFileName] = useState<string>('math_problem_scan.png');
  const [selectedMode, setSelectedMode] = useState<PhotoSolverMode>('GUIDED_LEARNING');
  const [isProcessing, setIsProcessing] = useState(false);
  const [solution, setSolution] = useState<PhotoSolution | null>(null);
  const [recentSolutions, setRecentSolutions] = useState<PhotoSolution[]>([]);
  const [requestError, setRequestError] = useState<string | null>(null);
  const fileInputRef = useRef<HTMLInputElement>(null);
  const cameraInputRef = useRef<HTMLInputElement>(null);

  const handleImageUpload = async (event: React.ChangeEvent<HTMLInputElement>) => {
    const file = event.target.files?.[0];
    if (!file) return;

    if (!file.type.startsWith('image/')) {
      toast.error('Please upload a valid image file');
      return;
    }

    if (file.size > 10 * 1024 * 1024) {
      toast.error('Image size should be less than 10MB');
      return;
    }

    setUploadedFileName(file.name);
    const reader = new FileReader();
    reader.onload = (e) => {
      const imageUrl = typeof e.target?.result === 'string' ? e.target.result : null;
      if (!imageUrl) {
        toast.error('The selected image could not be read.');
        return;
      }
      setUploadedImage(imageUrl);
      void processMathProblem(file.name, imageUrl);
    };
    reader.onerror = () => toast.error('The selected image could not be read.');
    reader.readAsDataURL(file);
  };

  const processMathProblem = async (fileName: string, imageDataBase64: string) => {
    if (!subject || !user?.id) {
      toast.error('Open Photo Solver from one of your approved subject workspaces.');
      return;
    }

    setIsProcessing(true);
    setSolution(null);
    setRequestError(null);
    try {
      const response = await apiFetch(apiUrl('/api/v1/ai/photosolver'), {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          learnerId: user.id,
          subjectId: subject.subjectId,
          canonicalSubjectId: subject.canonicalSubjectId,
          academicYear: subject.academicYear,
          subjectContext: subject.subjectName,
          mode: selectedMode,
          imageDataBase64
        })
      });
      const result = await response.json() as PhotoSolverApiResponse;
      if (!response.ok || !result.success) {
        throw new Error(result.error ?? `Photo Solver request failed (${response.status}).`);
      }

      const formattedSolution: PhotoSolution = {
        id: result.scanId,
        problem: result.extractedText,
        subject: subject.subjectName,
        steps: result.solutionSteps.map((step, index) => ({
          step: index + 1,
          description: `AI response ${index + 1}`,
          explanation: step
        })),
        timestamp: new Date(),
        mode: selectedMode
      };
      setSolution(formattedSolution);
      setRecentSolutions((previous) => [formattedSolution, ...previous.slice(0, 4)]);
    } catch (cause: unknown) {
      const message = cause instanceof Error ? cause.message : 'Photo Solver request failed.';
      setRequestError(message);
      toast.error(message);
    } finally {
      setIsProcessing(false);
    }
  };

  const handleCameraCapture = () => {
    if (cameraInputRef.current) {
      cameraInputRef.current.click();
    } else {
      fileInputRef.current?.click();
    }
  };

  const saveSolutionFile = () => {
    if (!solution) return;
    const content = `LAMP OF WISDOM — AI PHOTO SOLVER RESPONSE
Problem: ${solution.problem}
Subject: ${solution.subject}
Mode: ${solution.mode}

AI-GENERATED RESPONSE (review before relying on it):
${solution.steps.map(s => `Step ${s.step}: ${s.description}\nFormula: ${s.formula || 'N/A'}\nExplanation: ${s.explanation}`).join('\n\n')}
`;

    const blob = new Blob([content], { type: 'text/plain;charset=utf-8' });
    const url = URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = `PhotoSolver_Solution_${solution.id}.txt`;
    document.body.appendChild(a);
    a.click();
    document.body.removeChild(a);
    setTimeout(() => URL.revokeObjectURL(url), 1000);
    toast.success('Solution file saved successfully!');
  };

  if (isLoadingSubject) return <main className="p-6 text-slate-600" role="status">Checking approved subject context…</main>;
  if (subjectError || !subject) {
    return (
      <main className="mx-auto max-w-3xl space-y-4 p-6">
        <Alert variant="destructive">
          <AlertTitle>{hasContextParameters ? 'Subject context could not be verified' : 'Choose an enrolled subject first'}</AlertTitle>
          <AlertDescription>{subjectError ?? 'Open Photo Solver from an approved subject workspace. Subject IDs in a URL are not authorization.'}</AlertDescription>
        </Alert>
        <Button asChild variant="outline"><Link to="/learner/dashboard">My enrolled subjects</Link></Button>
      </main>
    );
  }

  return (
    <div className="space-y-6 text-[#11152B] font-sans">
      {/* Header */}
      <div className="text-center space-y-2">
        <h1 className="text-3xl font-extrabold bg-gradient-to-r from-[#44208C] via-indigo-600 to-amber-600 bg-clip-text text-transparent">
          📸 AI Photo Solver & Vision OCR Engine
        </h1>
        <p className="text-slate-600 text-xs sm:text-sm max-w-xl mx-auto">
          Upload a problem image for an AI-generated explanation in your verified {subject.subjectName} context. Review the response before relying on it.
        </p>
      </div>

      {/* Mode Selection Chips */}
      <Card className="bg-white border border-slate-200">
        <CardContent className="p-4 flex flex-col sm:flex-row items-center justify-between gap-3">
          <div className="text-xs font-bold text-[#11152B]">Response style:</div>
          <div className="flex gap-2">
            <Button
              size="sm"
              variant={selectedMode === 'DIRECT_ANSWER' ? 'default' : 'outline'}
              onClick={() => setSelectedMode('DIRECT_ANSWER')}
              className={selectedMode === 'DIRECT_ANSWER' ? 'bg-[#44208C] text-white font-bold text-xs' : 'text-xs'}
            >
              Direct Answer
            </Button>
            <Button
              size="sm"
              variant={selectedMode === 'GUIDED_LEARNING' ? 'default' : 'outline'}
              onClick={() => setSelectedMode('GUIDED_LEARNING')}
              className={selectedMode === 'GUIDED_LEARNING' ? 'bg-[#44208C] text-white font-bold text-xs' : 'text-xs'}
            >
              Guided Socratic
            </Button>
            <Button
              size="sm"
              variant={selectedMode === 'PRACTICE' ? 'default' : 'outline'}
              onClick={() => setSelectedMode('PRACTICE')}
              className={selectedMode === 'PRACTICE' ? 'bg-[#44208C] text-white font-bold text-xs' : 'text-xs'}
            >
              Practice Challenge
            </Button>
          </div>
        </CardContent>
      </Card>

      {/* Upload Section */}
      <Card className="bg-white border-slate-200 shadow-sm">
        <CardHeader className="pb-3">
          <CardTitle className="flex items-center gap-2 text-base font-bold text-[#11152B]">
            <Brain className="h-5 w-5 text-[#44208C]" />
            Upload or Capture Problem Image
          </CardTitle>
        </CardHeader>
        <CardContent className="space-y-4 text-xs">
          {/* Upload Area */}
          <div
            className="border-2 border-dashed border-purple-200 rounded-xl p-8 text-center hover:border-[#44208C] transition-colors cursor-pointer bg-purple-50/30"
            onClick={() => fileInputRef.current?.click()}
          >
            {uploadedImage ? (
              <div className="space-y-4">
                <img
                  src={uploadedImage}
                  alt="Uploaded problem"
                  className="max-w-full max-h-64 mx-auto rounded-lg shadow-md border border-slate-200"
                />
                <p className="text-xs text-green-700 font-bold">✅ Image loaded: {uploadedFileName}</p>
              </div>
            ) : (
              <div className="space-y-3">
                <ImageIcon className="h-14 w-14 text-[#44208C] mx-auto opacity-70" />
                <div>
                  <h3 className="text-sm font-bold text-[#11152B]">Upload a photo of your math or science problem</h3>
                  <p className="text-xs text-slate-500 mt-1">
                    Supports handwritten equations, printed textbook questions & physics diagrams
                  </p>
                </div>
              </div>
            )}
          </div>

          {/* Action Buttons */}
          <div className="flex gap-3 justify-center">
            <Button onClick={() => fileInputRef.current?.click()} className="bg-[#44208C] hover:bg-[#33186B] text-white font-bold text-xs">
              <Upload className="h-4 w-4 mr-2" />
              Choose File
            </Button>
            <Button variant="outline" onClick={handleCameraCapture} className="border-slate-300 text-xs font-bold">
              <Camera className="h-4 w-4 mr-2 text-[#44208C]" />
              Capture via Camera
            </Button>
          </div>

          <input
            ref={fileInputRef}
            type="file"
            accept="image/*"
            onChange={handleImageUpload}
            className="hidden"
          />

          <input
            ref={cameraInputRef}
            type="file"
            accept="image/*"
            capture="environment"
            onChange={handleImageUpload}
            className="hidden"
          />

          {/* Processing Status */}
          {isProcessing && (
            <div className="flex items-center justify-center gap-3 p-4 bg-purple-50 rounded-lg border border-purple-200">
              <Loader2 className="h-5 w-5 animate-spin text-[#44208C]" />
              <span className="text-[#44208C] font-bold text-xs">
                Sending the image to the configured AI provider…
              </span>
            </div>
          )}
          {requestError && <p className="text-sm text-red-700" role="alert">{requestError}</p>}
        </CardContent>
      </Card>

      {/* Solution Display */}
      {solution && (
        <Card className="bg-white border-2 border-[#44208C] shadow-lg">
          <CardHeader className="bg-[#11152B] text-white rounded-t-xl border-b-2 border-[#C9A34E]">
            <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-3">
              <CardTitle className="flex items-center gap-2 text-base font-bold text-[#C9A34E]">
                <Zap className="h-5 w-5 text-[#C9A34E]" />
                AI-generated response
              </CardTitle>
              <div className="flex items-center gap-2 flex-wrap">
                <Badge className="bg-[#44208C] text-white text-xs">{solution.subject}</Badge>
                <Badge variant="outline">Review before relying</Badge>
              </div>
            </div>
          </CardHeader>
          <CardContent className="space-y-6 p-6 text-xs">
            {/* Extracted Problem */}
            <div className="p-4 bg-purple-50/70 rounded-lg border border-purple-100">
              <h3 className="font-bold text-[#44208C] mb-1">📝 Image processing note:</h3>
              <p className="text-base font-bold text-[#11152B] font-mono">{solution.problem}</p>
            </div>

            {/* Step-by-Step Solution */}
            <div className="space-y-4">
              <h3 className="font-bold text-[#11152B] text-sm flex items-center gap-2">
                <CheckCircle className="h-5 w-5 text-green-600" />
                AI response:
              </h3>
              <div className="space-y-3">
                {solution.steps.map((step) => (
                  <div key={step.step} className="border rounded-xl p-4 bg-slate-50 space-y-2">
                    <div className="flex items-center gap-3">
                      <div className="w-7 h-7 bg-[#44208C] text-white rounded-full flex items-center justify-center font-extrabold text-xs">
                        {step.step}
                      </div>
                      <h4 className="font-bold text-[#11152B] text-xs">{step.description}</h4>
                    </div>
                    {step.formula && (
                      <div className="bg-white p-3 rounded-lg font-mono text-xs border border-slate-200 text-[#44208C] font-bold">
                        {step.formula}
                      </div>
                    )}
                    <p className="text-slate-600 leading-relaxed text-xs">{step.explanation}</p>
                  </div>
                ))}
              </div>
            </div>

            {/* Action Buttons */}
            <div className="flex gap-3 pt-2">
              <Button onClick={() => setUploadedImage(null)} className="bg-[#44208C] hover:bg-[#33186B] text-white font-bold text-xs">
                Solve Another Problem
              </Button>
              <Button variant="outline" onClick={saveSolutionFile} className="border-slate-300 font-bold text-xs">
                <Download className="h-4 w-4 mr-2 text-[#44208C]" />
                Save Solution File
              </Button>
            </div>
          </CardContent>
        </Card>
      )}

      {/* Recent Solutions */}
      {recentSolutions.length > 0 && (
        <Card className="bg-white border-slate-200 shadow-sm">
          <CardHeader className="pb-3 border-b border-slate-100">
            <CardTitle className="text-sm font-bold text-[#11152B]">📚 Recent Photo Solutions</CardTitle>
          </CardHeader>
          <CardContent className="p-4">
            <ScrollArea className="h-44">
              <div className="space-y-2 text-xs">
                {recentSolutions.map((sol) => (
                  <div 
                    key={sol.id}
                    className="p-3 border rounded-lg hover:bg-purple-50 cursor-pointer transition-colors flex items-center justify-between"
                    onClick={() => setSolution(sol)}
                  >
                    <div>
                      <p className="font-bold text-[#11152B] truncate">{sol.problem}</p>
                      <p className="text-[11px] text-slate-500">
                        {sol.timestamp.toLocaleTimeString()} • {sol.subject}
                      </p>
                    </div>
                    <Badge className="bg-emerald-600 text-white text-[10px]">{sol.mode.replace(/_/g, ' ')}</Badge>
                  </div>
                ))}
              </div>
            </ScrollArea>
          </CardContent>
        </Card>
      )}
    </div>
  );
}
