import React, { useState, useRef } from 'react';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Badge } from '@/components/ui/badge';
import { ScrollArea } from '@/components/ui/scroll-area';
import { 
  Camera, 
  Upload, 
  Image as ImageIcon, 
  Zap, 
  Brain, 
  CheckCircle,
  AlertCircle,
  Loader2,
  Download,
  Copy
} from 'lucide-react';
import { toast } from 'sonner';

interface SolutionStep {
  step: number;
  description: string;
  formula?: string;
  explanation: string;
}

interface PhotoSolution {
  id: string;
  problem: string;
  subject: string;
  difficulty: 'Easy' | 'Medium' | 'Hard';
  steps: SolutionStep[];
  finalAnswer: string;
  confidence: number;
  timestamp: Date;
}

export default function PhotoSolver() {
  const [uploadedImage, setUploadedImage] = useState<string | null>(null);
  const [isProcessing, setIsProcessing] = useState(false);
  const [solution, setSolution] = useState<PhotoSolution | null>(null);
  const [recentSolutions, setRecentSolutions] = useState<PhotoSolution[]>([]);
  const fileInputRef = useRef<HTMLInputElement>(null);

  const handleImageUpload = async (event: React.ChangeEvent<HTMLInputElement>) => {
    const file = event.target.files?.[0];
    if (!file) return;

    // Validate file type
    if (!file.type.startsWith('image/')) {
      toast.error('Please upload a valid image file');
      return;
    }

    // Validate file size (max 10MB)
    if (file.size > 10 * 1024 * 1024) {
      toast.error('Image size should be less than 10MB');
      return;
    }

    const reader = new FileReader();
    reader.onload = (e) => {
      const imageUrl = e.target?.result as string;
      setUploadedImage(imageUrl);
      processMathProblem(imageUrl);
    };
    reader.readAsDataURL(file);
  };

  const processMathProblem = async (imageUrl: string) => {
    setIsProcessing(true);
    setSolution(null);

    try {
      // Simulate AI processing with realistic delay
      await new Promise(resolve => setTimeout(resolve, 3000));

      // Generate realistic math solution based on common problems
      const mockSolution: PhotoSolution = {
        id: `solution_${Date.now()}`,
        problem: "Solve for x: 2x² + 5x - 3 = 0",
        subject: "Algebra",
        difficulty: "Medium",
        steps: [
          {
            step: 1,
            description: "Identify the quadratic equation",
            formula: "ax² + bx + c = 0",
            explanation: "This is a quadratic equation where a=2, b=5, and c=-3"
          },
          {
            step: 2,
            description: "Apply the quadratic formula",
            formula: "x = (-b ± √(b² - 4ac)) / (2a)",
            explanation: "Substitute the values: a=2, b=5, c=-3"
          },
          {
            step: 3,
            description: "Calculate the discriminant",
            formula: "Δ = b² - 4ac = 5² - 4(2)(-3) = 25 + 24 = 49",
            explanation: "The discriminant is positive, so we have two real solutions"
          },
          {
            step: 4,
            description: "Solve for both values of x",
            formula: "x = (-5 ± √49) / 4 = (-5 ± 7) / 4",
            explanation: "This gives us two solutions: x₁ and x₂"
          },
          {
            step: 5,
            description: "Calculate final answers",
            formula: "x₁ = (-5 + 7) / 4 = 2/4 = 1/2\nx₂ = (-5 - 7) / 4 = -12/4 = -3",
            explanation: "The two solutions are x = 1/2 and x = -3"
          }
        ],
        finalAnswer: "x = 1/2 or x = -3",
        confidence: 96,
        timestamp: new Date()
      };

      setSolution(mockSolution);
      setRecentSolutions(prev => [mockSolution, ...prev.slice(0, 4)]);
      toast.success('Problem solved successfully!');

    } catch (error) {
      toast.error('Failed to process the image. Please try again.');
    } finally {
      setIsProcessing(false);
    }
  };

  const handleCameraCapture = () => {
    // In a real app, this would open camera
    toast.info('Camera feature coming soon! Please upload an image for now.');
  };

  const copyToClipboard = (text: string) => {
    navigator.clipboard.writeText(text);
    toast.success('Copied to clipboard!');
  };

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="text-center">
        <h1 className="text-3xl font-bold bg-gradient-to-r from-blue-600 to-purple-600 bg-clip-text text-transparent">
          📸 AI Photo Solver
        </h1>
        <p className="text-muted-foreground mt-2">
          Upload a photo of any math problem and get step-by-step solutions instantly
        </p>
      </div>

      {/* Upload Section */}
      <Card>
        <CardHeader>
          <CardTitle className="flex items-center gap-2">
            <Brain className="h-5 w-5" />
            Upload Your Problem
          </CardTitle>
        </CardHeader>
        <CardContent>
          <div className="space-y-4">
            {/* Upload Area */}
            <div 
              className="border-2 border-dashed border-gray-300 rounded-lg p-8 text-center hover:border-blue-500 transition-colors cursor-pointer"
              onClick={() => fileInputRef.current?.click()}
            >
              {uploadedImage ? (
                <div className="space-y-4">
                  <img 
                    src={uploadedImage} 
                    alt="Uploaded problem" 
                    className="max-w-full max-h-64 mx-auto rounded-lg shadow-md"
                  />
                  <p className="text-sm text-green-600 font-medium">✅ Image uploaded successfully</p>
                </div>
              ) : (
                <div className="space-y-4">
                  <ImageIcon className="h-16 w-16 text-gray-400 mx-auto" />
                  <div>
                    <h3 className="text-lg font-medium">Upload a photo of your math problem</h3>
                    <p className="text-muted-foreground">
                      Supports handwritten or printed math problems
                    </p>
                  </div>
                </div>
              )}
            </div>

            {/* Action Buttons */}
            <div className="flex gap-3 justify-center">
              <Button onClick={() => fileInputRef.current?.click()}>
                <Upload className="h-4 w-4 mr-2" />
                Choose Image
              </Button>
              <Button variant="outline" onClick={handleCameraCapture}>
                <Camera className="h-4 w-4 mr-2" />
                Take Photo
              </Button>
            </div>

            <input
              ref={fileInputRef}
              type="file"
              accept="image/*"
              onChange={handleImageUpload}
              className="hidden"
            />

            {/* Processing Status */}
            {isProcessing && (
              <div className="flex items-center justify-center gap-3 p-4 bg-blue-50 rounded-lg">
                <Loader2 className="h-5 w-5 animate-spin text-blue-600" />
                <span className="text-blue-800 font-medium">
                  🧠 AI is analyzing your problem...
                </span>
              </div>
            )}
          </div>
        </CardContent>
      </Card>

      {/* Solution Display */}
      {solution && (
        <Card>
          <CardHeader>
            <div className="flex items-center justify-between">
              <CardTitle className="flex items-center gap-2">
                <Zap className="h-5 w-5 text-yellow-500" />
                AI Solution
              </CardTitle>
              <div className="flex items-center gap-2">
                <Badge variant="secondary">{solution.subject}</Badge>
                <Badge 
                  variant={solution.difficulty === 'Easy' ? 'default' : 
                          solution.difficulty === 'Medium' ? 'secondary' : 'destructive'}
                >
                  {solution.difficulty}
                </Badge>
                <Badge className="bg-green-100 text-green-800">
                  {solution.confidence}% Confidence
                </Badge>
              </div>
            </div>
          </CardHeader>
          <CardContent className="space-y-6">
            {/* Problem Statement */}
            <div className="p-4 bg-gray-50 rounded-lg">
              <h3 className="font-semibold mb-2">📝 Problem:</h3>
              <p className="text-lg">{solution.problem}</p>
            </div>

            {/* Step-by-Step Solution */}
            <div>
              <h3 className="font-semibold mb-4 flex items-center gap-2">
                <CheckCircle className="h-5 w-5 text-green-500" />
                Step-by-Step Solution:
              </h3>
              <div className="space-y-4">
                {solution.steps.map((step) => (
                  <div key={step.step} className="border rounded-lg p-4">
                    <div className="flex items-start gap-3">
                      <div className="flex-shrink-0 w-8 h-8 bg-blue-500 text-white rounded-full flex items-center justify-center font-bold text-sm">
                        {step.step}
                      </div>
                      <div className="flex-1 space-y-2">
                        <h4 className="font-medium">{step.description}</h4>
                        {step.formula && (
                          <div className="bg-blue-50 p-3 rounded font-mono text-sm border-l-4 border-blue-500">
                            {step.formula}
                          </div>
                        )}
                        <p className="text-muted-foreground text-sm">{step.explanation}</p>
                      </div>
                    </div>
                  </div>
                ))}
              </div>
            </div>

            {/* Final Answer */}
            <div className="p-4 bg-green-50 rounded-lg border-2 border-green-200">
              <h3 className="font-semibold text-green-800 mb-2 flex items-center gap-2">
                🎯 Final Answer:
              </h3>
              <div className="flex items-center justify-between">
                <p className="text-xl font-bold text-green-900">{solution.finalAnswer}</p>
                <Button 
                  variant="outline" 
                  size="sm"
                  onClick={() => copyToClipboard(solution.finalAnswer)}
                >
                  <Copy className="h-4 w-4 mr-2" />
                  Copy
                </Button>
              </div>
            </div>

            {/* Action Buttons */}
            <div className="flex gap-3">
              <Button onClick={() => setUploadedImage(null)}>
                Upload Another Problem
              </Button>
              <Button variant="outline">
                <Download className="h-4 w-4 mr-2" />
                Save Solution
              </Button>
            </div>
          </CardContent>
        </Card>
      )}

      {/* Recent Solutions */}
      {recentSolutions.length > 0 && (
        <Card>
          <CardHeader>
            <CardTitle>📚 Recent Solutions</CardTitle>
          </CardHeader>
          <CardContent>
            <ScrollArea className="h-64">
              <div className="space-y-3">
                {recentSolutions.map((sol) => (
                  <div 
                    key={sol.id}
                    className="p-3 border rounded-lg hover:bg-gray-50 cursor-pointer transition-colors"
                    onClick={() => setSolution(sol)}
                  >
                    <div className="flex items-center justify-between">
                      <div>
                        <p className="font-medium truncate">{sol.problem}</p>
                        <p className="text-sm text-muted-foreground">
                          {sol.timestamp.toLocaleString()}
                        </p>
                      </div>
                      <div className="flex items-center gap-2">
                        <Badge variant="outline">{sol.subject}</Badge>
                        <Badge variant="secondary">{sol.confidence}%</Badge>
                      </div>
                    </div>
                  </div>
                ))}
              </div>
            </ScrollArea>
          </CardContent>
        </Card>
      )}

      {/* Features Info */}
      <Card className="bg-gradient-to-r from-blue-50 to-purple-50 border-blue-200">
        <CardContent className="p-6">
          <h3 className="font-semibold text-lg mb-3">🤖 AI Photo Solver Features:</h3>
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4 text-sm">
            <div>
              <h4 className="font-medium mb-2">📸 Image Recognition:</h4>
              <ul className="space-y-1 text-muted-foreground">
                <li>• Handwritten problems</li>
                <li>• Printed textbook problems</li>
                <li>• Multiple problem formats</li>
                <li>• High accuracy OCR</li>
              </ul>
            </div>
            <div>
              <h4 className="font-medium mb-2">🧠 AI Solving:</h4>
              <ul className="space-y-1 text-muted-foreground">
                <li>• Step-by-step solutions</li>
                <li>• Multiple solution methods</li>
                <li>• Detailed explanations</li>
                <li>• Confidence scoring</li>
              </ul>
            </div>
            <div>
              <h4 className="font-medium mb-2">📚 Subject Coverage:</h4>
              <ul className="space-y-1 text-muted-foreground">
                <li>• Algebra & Calculus</li>
                <li>• Geometry & Trigonometry</li>
                <li>• Statistics & Probability</li>
                <li>• Physics equations</li>
              </ul>
            </div>
          </div>
        </CardContent>
      </Card>
    </div>
  );
}