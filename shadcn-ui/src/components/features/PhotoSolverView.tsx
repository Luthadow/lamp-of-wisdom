import React, { useState } from 'react';
import { Card, CardContent, CardHeader, CardTitle, CardDescription, CardFooter } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Badge } from '@/components/ui/badge';
import { Camera, Image, CheckCircle, Sparkles, HelpCircle, Layers, ShieldCheck, RefreshCw } from 'lucide-react';
import { photoSolverEngine, PhotoSolverMode, PhotoSolverResponseResult } from '@/lib/photoSolverEngine';
import { subscriptionEntitlementService } from '@/lib/subscriptionEntitlementService';
import { toast } from 'sonner';

export default function PhotoSolverView() {
  const [selectedMode, setSelectedMode] = useState<PhotoSolverMode>('DIRECT_ANSWER');
  const [selectedFileName, setSelectedFileName] = useState<string>('quadratic_function_scan.png');
  const [isProcessing, setIsProcessing] = useState<boolean>(false);
  const [solutionResult, setSolutionResult] = useState<PhotoSolverResponseResult | null>(null);

  const handleProcessScan = () => {
    setIsProcessing(true);
    try {
      // Register a mock Plus subscription for testing if needed
      subscriptionEntitlementService.registerSubscription({
        subscriptionId: 'sub_plus_demo_01',
        learnerId: 'learner_demo_01',
        payerId: 'parent_demo_01',
        productTier: 'plus',
        productName: 'Lamp Plus',
        billingFrequency: 'monthly',
        status: 'ACTIVE',
        activeSubjects: ['Mathematics'],
        startDate: new Date().toISOString(),
        validUntil: new Date(Date.now() + 30 * 24 * 3600 * 1000).toISOString()
      });

      const res = photoSolverEngine.processImageScan({
        learnerId: 'learner_plus_01',
        imageFileName: selectedFileName,
        imageSizeBytes: 500 * 1024,
        mimeType: 'image/png',
        subjectContext: 'Mathematics',
        selectedMode
      });

      setTimeout(() => {
        setSolutionResult(res);
        setIsProcessing(false);
        toast.success(`Image scanned successfully! Solved with ${res.confidenceScore * 100}% OCR confidence.`);
      }, 600);
    } catch (e: any) {
      setIsProcessing(false);
      toast.error(e.message || 'Failed to process image scan.');
    }
  };

  return (
    <div className="max-w-4xl mx-auto p-6 space-y-6 bg-[#F8F6F1] min-h-screen text-[#25213A]">
      {/* Header */}
      <div className="flex flex-col md:flex-row items-start md:items-center justify-between gap-4 border-b pb-4 border-slate-200">
        <div>
          <div className="flex items-center gap-2">
            <Badge className="bg-[#44208C] text-white">Visual AI Intelligence</Badge>
            <Badge variant="outline" className="text-amber-700 bg-amber-50 border-amber-300">
              Photo Solver & Vision OCR
            </Badge>
          </div>
          <h1 className="text-3xl font-extrabold text-[#11152B] mt-2">
            Photo Solver & Step-by-Step Math Explainer
          </h1>
          <p className="text-sm text-slate-600">
            Upload or capture a math equation or science problem to receive a verified step-by-step solution.
          </p>
        </div>
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        {/* Upload & Controls */}
        <div className="space-y-4">
          <Card className="bg-white shadow-sm">
            <CardHeader className="py-3 bg-slate-50 border-b">
              <CardTitle className="text-sm font-bold text-[#11152B] flex items-center gap-2">
                <Camera className="h-4 w-4 text-[#44208C]" />
                Image Intake & Selection
              </CardTitle>
            </CardHeader>
            <CardContent className="p-4 space-y-3 text-xs">
              <div className="border-2 border-dashed border-slate-200 rounded-lg p-6 text-center space-y-2 bg-slate-50 hover:bg-slate-100 cursor-pointer">
                <Image className="h-8 w-8 text-[#44208C] mx-auto" />
                <div className="font-semibold text-slate-700">Click to upload or drag image</div>
                <div className="text-[10px] text-slate-400">JPEG, PNG or WebP up to 10MB</div>
              </div>

              <div className="space-y-1">
                <label className="font-semibold text-slate-700">Selected File:</label>
                <Input
                  value={selectedFileName}
                  onChange={e => setSelectedFileName(e.target.value)}
                  className="text-xs"
                />
              </div>

              <div className="space-y-1">
                <label className="font-semibold text-slate-700">Learning Mode:</label>
                <div className="grid grid-cols-3 gap-1">
                  <Button
                    size="sm"
                    variant={selectedMode === 'DIRECT_ANSWER' ? 'default' : 'outline'}
                    className={`text-[10px] px-1 ${selectedMode === 'DIRECT_ANSWER' ? 'bg-[#44208C] text-white' : ''}`}
                    onClick={() => setSelectedMode('DIRECT_ANSWER')}
                  >
                    Direct
                  </Button>
                  <Button
                    size="sm"
                    variant={selectedMode === 'GUIDED_LEARNING' ? 'default' : 'outline'}
                    className={`text-[10px] px-1 ${selectedMode === 'GUIDED_LEARNING' ? 'bg-[#44208C] text-white' : ''}`}
                    onClick={() => setSelectedMode('GUIDED_LEARNING')}
                  >
                    Guided
                  </Button>
                  <Button
                    size="sm"
                    variant={selectedMode === 'PRACTICE' ? 'default' : 'outline'}
                    className={`text-[10px] px-1 ${selectedMode === 'PRACTICE' ? 'bg-[#44208C] text-white' : ''}`}
                    onClick={() => setSelectedMode('PRACTICE')}
                  >
                    Practice
                  </Button>
                </div>
              </div>

              <Button
                className="w-full bg-[#44208C] hover:bg-[#33186B] text-white font-bold text-xs"
                onClick={handleProcessScan}
                disabled={isProcessing}
              >
                {isProcessing ? (
                  <>
                    <RefreshCw className="h-3 w-3 mr-2 animate-spin" />
                    OCR Scanning...
                  </>
                ) : (
                  <>
                    <Sparkles className="h-3 w-3 mr-2 text-[#C9A34E]" />
                    Process & Solve Image
                  </>
                )}
              </Button>
            </CardContent>
          </Card>
        </div>

        {/* Solution Output Panel */}
        <div className="lg:col-span-2 space-y-4">
          {solutionResult ? (
            <Card className="bg-white shadow-sm border-l-4 border-l-[#44208C]">
              <CardHeader className="py-3 border-b bg-slate-50 flex flex-row items-center justify-between">
                <div>
                  <CardTitle className="text-base font-bold text-[#11152B] flex items-center gap-2">
                    <CheckCircle className="h-5 w-5 text-emerald-600" />
                    Solution: {solutionResult.detectedSubject} ({solutionResult.problemCategory})
                  </CardTitle>
                  <CardDescription className="text-xs">
                    OCR Confidence: {solutionResult.confidenceScore * 100}% • Scan ID: {solutionResult.scanId}
                  </CardDescription>
                </div>
                <Badge className="bg-[#C9A34E] text-[#11152B] font-bold text-xs">
                  {solutionResult.selectedMode}
                </Badge>
              </CardHeader>

              <CardContent className="p-4 space-y-4 text-xs">
                {/* Extracted Problem */}
                <div className="p-3 bg-slate-100 rounded-lg border font-mono font-bold text-[#11152B]">
                  Extracted: "{solutionResult.extractedText}"
                </div>

                {/* Step by Step Breakdown */}
                <div className="space-y-3">
                  <div className="font-bold text-sm text-[#11152B]">Step-by-Step Reasoning:</div>
                  {solutionResult.solutionSteps.map((step, idx) => (
                    <div key={idx} className="p-3 border rounded-lg bg-slate-50 space-y-1">
                      <div className="font-bold text-xs text-[#44208C]">
                        Step {step.stepNumber}: {step.stepTitle}
                      </div>
                      <div className="font-mono bg-white p-2 rounded border text-sm text-[#11152B]">
                        {step.mathematicalExpression}
                      </div>
                      <p className="text-slate-600">{step.explanation}</p>
                      {solutionResult.selectedMode === 'GUIDED_LEARNING' && step.hintForGuidedLearning && (
                        <div className="text-[11px] text-amber-700 bg-amber-50 p-2 rounded border border-amber-200 mt-1">
                          💡 <strong>Guided Hint:</strong> {step.hintForGuidedLearning}
                        </div>
                      )}
                    </div>
                  ))}
                </div>

                {/* Final Answer */}
                <div className="p-3 bg-emerald-50 border border-emerald-200 rounded-lg flex items-center justify-between">
                  <div>
                    <div className="font-bold text-xs text-emerald-900">Final Verified Answer</div>
                    <div className="font-mono text-sm font-extrabold text-emerald-950 mt-1">
                      {solutionResult.finalAnswer}
                    </div>
                  </div>
                  <Badge className="bg-emerald-600 text-white">Verified ✓</Badge>
                </div>

                {/* Practice Question */}
                {solutionResult.selectedMode === 'PRACTICE' && solutionResult.practiceProblem && (
                  <div className="p-3 bg-indigo-50 border border-indigo-200 rounded-lg space-y-1">
                    <div className="font-bold text-xs text-indigo-900">Follow-up Practice Challenge</div>
                    <div className="text-xs text-indigo-950">{solutionResult.practiceProblem.questionText}</div>
                    <div className="text-[10px] text-slate-500 mt-1">Target Answer: {solutionResult.practiceProblem.targetAnswer}</div>
                  </div>
                )}
              </CardContent>
            </Card>
          ) : (
            <Card className="bg-white shadow-sm border-dashed text-center p-8">
              <CardContent className="space-y-3">
                <HelpCircle className="h-10 w-10 text-slate-300 mx-auto" />
                <div className="font-semibold text-slate-600">No Image Scanned Yet</div>
                <p className="text-xs text-slate-400 max-w-sm mx-auto">
                  Select or upload an image on the left and click "Process & Solve Image" to view the step-by-step solution.
                </p>
              </CardContent>
            </Card>
          )}
        </div>
      </div>
    </div>
  );
}
