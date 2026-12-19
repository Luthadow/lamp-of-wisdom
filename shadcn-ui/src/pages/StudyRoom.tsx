import React, { useState, useRef, useEffect } from 'react';
import { Card, CardContent, CardHeader, CardTitle, CardDescription } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Badge } from '@/components/ui/badge';
import { Textarea } from '@/components/ui/textarea';
import { Input } from '@/components/ui/input';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select';
import { ScrollArea } from '@/components/ui/scroll-area';
import { useAuth } from '@/contexts/AuthContext';
import { useStudy } from '@/contexts/StudyContext';
import { AIMessage } from '@/types';
import { useAI } from '@/hooks/useAI';
import {
  Send,
  Camera,
  FileQuestion,
  Mic,
  ArrowLeft,
  Sparkles,
  Brain,
  Play,
  Pause,
  Clock,
  BookOpen,
  ShieldCheck,
  CheckCircle2,
  AlertTriangle,
  ChevronRight,
  SlidersHorizontal,
  HelpCircle,
  RotateCcw
} from 'lucide-react';
import { useNavigate } from 'react-router-dom';
import { toast } from 'sonner';

export default function StudyRoom() {
  const navigate = useNavigate();
  const { user } = useAuth();
  const { sendMessage, generateQuestions, analyzePhoto, isProcessing } = useAI();
  const { currentSession, startStudySession, endStudySession } = useStudy();

  const [selectedSubject, setSelectedSubject] = useState<string>('Mathematics');
  const [selectedCurriculum, setSelectedCurriculum] = useState<string>('CAPS');
  const [selectedGrade, setSelectedGrade] = useState<string>('Grade 12');
  const [selectedTopic, setSelectedTopic] = useState<string>('Calculus & Optimization');
  const [difficulty, setDifficulty] = useState<'easy' | 'medium' | 'hard' | 'adaptive'>('adaptive');
  const [teachingLanguage, setTeachingLanguage] = useState<string>('English');
  const [explanationPace, setExplanationPace] = useState<'standard' | 'simplified' | 'advanced'>('standard');

  const [messages, setMessages] = useState<AIMessage[]>([]);
  const [inputMessage, setInputMessage] = useState('');
  const [activeTab, setActiveTab] = useState<'chat' | 'photo' | 'questions'>('chat');
  const [sessionTimer, setSessionTimer] = useState(0);
  const [showConfigPanel, setShowConfigPanel] = useState(true);
  const [showIntelligencePanel, setShowIntelligencePanel] = useState(true);

  const messagesEndRef = useRef<HTMLDivElement>(null);
  const timerRef = useRef<NodeJS.Timeout>();

  const subjects = ['Mathematics', 'Physical Sciences', 'Life Sciences', 'English', 'Geography', 'History', 'Accounting', 'Computer Science'];
  const grades = ['Grade 10', 'Grade 11', 'Grade 12', 'A-Level', 'IB DP'];

  useEffect(() => {
    messagesEndRef.current?.scrollIntoView({ behavior: 'smooth' });
  }, [messages]);

  useEffect(() => {
    if (currentSession) {
      timerRef.current = setInterval(() => {
        const now = new Date().getTime();
        const start = new Date(currentSession.startTime).getTime();
        setSessionTimer(Math.floor((now - start) / 1000 / 60));
      }, 1000);
    } else {
      if (timerRef.current) clearInterval(timerRef.current);
      setSessionTimer(0);
    }
    return () => {
      if (timerRef.current) clearInterval(timerRef.current);
    };
  }, [currentSession]);

  useEffect(() => {
    // Streamlined concise academic greeting with 3 entry points
    const welcomeMsg: AIMessage = {
      id: 'welcome',
      type: 'ai',
      content: `Hello, ${user?.name || 'Learner'}! 👋

Ready to master **${selectedSubject} (${selectedTopic})** today? I automatically adapt my teaching to your questions and pace.

**Quick Entry Points:**
• **Continue Learning:** Resume your ${selectedTopic} session
• **Choose a Subject:** Switch to another topic or grade
• **Ask Anything:** Type your question or problem below in plain English, Afrikaans, or isiZulu!`,
      timestamp: new Date().toISOString()
    };
    setMessages([welcomeMsg]);
  }, [selectedSubject, selectedGrade, selectedCurriculum, selectedTopic]);

  const handleStartSession = () => {
    startStudySession(selectedSubject, 'Core Module', selectedTopic);
    toast.success(`Study Session Started: ${selectedSubject} (${selectedTopic})`);
  };

  const handleEndSession = () => {
    if (currentSession) {
      endStudySession('Completed study session');
      toast.success('Study session completed and mastery evidence ledger updated!');
    }
  };

  const handleSendMessage = async (textToSend?: string) => {
    const msg = textToSend || inputMessage;
    if (!msg.trim()) return;

    const userMessage: AIMessage = {
      id: Date.now().toString(),
      type: 'user',
      content: msg,
      timestamp: new Date().toISOString()
    };

    setMessages(prev => [...prev, userMessage]);
    if (!textToSend) setInputMessage('');

    try {
      const adaptiveInstruction = `[LANG: ${teachingLanguage} | PACE: ${explanationPace}] ${msg}`;
      const aiResponse = await sendMessage(adaptiveInstruction, selectedSubject, selectedTopic);
      setMessages(prev => [...prev, aiResponse]);
    } catch (error) {
      toast.error('AI Tutor connection error. Please retry.');
    }
  };

  const handlePhotoUpload = async (event: React.ChangeEvent<HTMLInputElement>) => {
    const file = event.target.files?.[0];
    if (file) {
      const reader = new FileReader();
      reader.onload = async (e) => {
        const imageUrl = e.target?.result as string;
        const photoMessage: AIMessage = {
          id: Date.now().toString(),
          type: 'user',
          content: 'Uploaded problem photo for analysis.',
          timestamp: new Date().toISOString(),
          imageUrl
        };
        setMessages(prev => [...prev, photoMessage]);

        try {
          const aiResponse = await analyzePhoto(imageUrl, selectedSubject);
          setMessages(prev => [...prev, aiResponse]);
        } catch (error) {
          toast.error('Photo solver analysis error.');
        }
      };
      reader.readAsDataURL(file);
    }
  };

  const handleGenerateQuestions = async () => {
    try {
      const aiResponse = await generateQuestions(selectedSubject, selectedTopic, difficulty === 'adaptive' ? 'medium' : difficulty);
      setMessages(prev => [...prev, aiResponse]);
    } catch (error) {
      toast.error('Question generation error.');
    }
  };

  const formatTime = (minutes: number) => {
    const hrs = Math.floor(minutes / 60);
    const mins = minutes % 60;
    return hrs > 0 ? `${hrs}h ${mins}m` : `${mins}m`;
  };

  return (
    <div className="min-h-screen bg-[#F8F6F1] text-[#11152B] p-4 md:p-6 space-y-4 font-sans">
      {/* Top Bar */}
      <div className="bg-[#11152B] text-white p-4 rounded-xl border-b-4 border-[#C9A34E] shadow-xl flex flex-col md:flex-row items-start md:items-center justify-between gap-4">
        <div className="flex items-center gap-3">
          <Button variant="ghost" size="sm" onClick={() => navigate('/dashboard')} className="text-white hover:bg-slate-800 text-xs">
            <ArrowLeft className="h-4 w-4 mr-1 text-[#C9A34E]" /> Dashboard
          </Button>
          <div className="border-l border-slate-700 pl-3">
            <h1 className="text-lg md:text-xl font-extrabold text-white flex items-center gap-2">
              <Brain className="h-6 w-6 text-[#C9A34E]" />
              Lamp of Wisdom™ Socratic AI Study Room
            </h1>
            <p className="text-xs text-slate-300">
              Adaptive AI Tutor automatically tailoring explanations, practice, & language to your progress.
            </p>
          </div>
        </div>

        <div className="flex items-center gap-3">
          {currentSession ? (
            <div className="flex items-center gap-3 bg-slate-800 px-3 py-1.5 rounded-lg border border-slate-700 text-xs">
              <span className="flex items-center gap-1.5 text-green-400 font-bold">
                <div className="w-2 h-2 bg-green-500 rounded-full animate-pulse"></div> Session Active
              </span>
              <span className="font-mono text-white">{formatTime(sessionTimer)}</span>
              <Button onClick={handleEndSession} variant="outline" size="sm" className="h-6 text-[10px] bg-red-950 text-red-300 border-red-800 hover:bg-red-900">
                <Pause className="h-3 w-3 mr-1" /> End Session
              </Button>
            </div>
          ) : (
            <Button onClick={handleStartSession} size="sm" className="bg-[#44208C] hover:bg-[#33186B] text-white font-bold text-xs shadow">
              <Play className="h-3.5 w-3.5 mr-1.5 text-[#C9A34E]" /> Start Study Session
            </Button>
          )}
        </div>
      </div>

      {/* 3-Panel Main Layout */}
      <div className="grid grid-cols-1 lg:grid-cols-4 gap-4">
        {/* PANEL 1 (LEFT): Learning Configuration */}
        {showConfigPanel && (
          <Card className="lg:col-span-1 bg-white border-slate-200 shadow-md">
            <CardHeader className="pb-3 border-b border-slate-100 bg-purple-50/40">
              <CardTitle className="text-xs font-bold uppercase tracking-wider text-[#44208C] flex items-center gap-1.5">
                <SlidersHorizontal className="h-4 w-4 text-[#C9A34E]" /> Academic Setup
              </CardTitle>
            </CardHeader>
            <CardContent className="p-4 space-y-4 text-xs">
              <div className="space-y-1">
                <label className="font-bold text-slate-700">Subject</label>
                <Select value={selectedSubject} onValueChange={setSelectedSubject}>
                  <SelectTrigger className="bg-slate-50 border-slate-200 text-xs"><SelectValue /></SelectTrigger>
                  <SelectContent>
                    {subjects.map(s => <SelectItem key={s} value={s}>{s}</SelectItem>)}
                  </SelectContent>
                </Select>
              </div>

              <div className="space-y-1">
                <label className="font-bold text-slate-700">Grade / Stage</label>
                <Select value={selectedGrade} onValueChange={setSelectedGrade}>
                  <SelectTrigger className="bg-slate-50 border-slate-200 text-xs"><SelectValue /></SelectTrigger>
                  <SelectContent>
                    {grades.map(g => <SelectItem key={g} value={g}>{g}</SelectItem>)}
                  </SelectContent>
                </Select>
              </div>

              <div className="space-y-1">
                <label className="font-bold text-slate-700">Topic</label>
                <Input value={selectedTopic} onChange={e => setSelectedTopic(e.target.value)} className="bg-slate-50 text-xs" />
              </div>

              <div className="space-y-1">
                <label className="font-bold text-slate-700">Difficulty</label>
                <Select value={difficulty} onValueChange={(v: any) => setDifficulty(v)}>
                  <SelectTrigger className="bg-slate-50 border-slate-200 text-xs"><SelectValue /></SelectTrigger>
                  <SelectContent>
                    <SelectItem value="adaptive">Adaptive AI (Recommended)</SelectItem>
                    <SelectItem value="easy">Easy (Foundation)</SelectItem>
                    <SelectItem value="medium">Medium (Standard)</SelectItem>
                    <SelectItem value="hard">Hard (Advanced)</SelectItem>
                  </SelectContent>
                </Select>
              </div>

              <div className="space-y-1 pt-2 border-t">
                <label className="font-bold text-slate-700">Optional Preferences</label>
                <div className="space-y-2">
                  <div>
                    <span className="text-[11px] text-slate-500 block mb-1">Language</span>
                    <Select value={teachingLanguage} onValueChange={setTeachingLanguage}>
                      <SelectTrigger className="bg-slate-50 border-slate-200 text-xs h-8"><SelectValue /></SelectTrigger>
                      <SelectContent>
                        <SelectItem value="English">English</SelectItem>
                        <SelectItem value="Afrikaans">Afrikaans</SelectItem>
                        <SelectItem value="isiZulu">isiZulu</SelectItem>
                        <SelectItem value="isiXhosa">isiXhosa</SelectItem>
                        <SelectItem value="French">French</SelectItem>
                        <SelectItem value="Spanish">Spanish</SelectItem>
                      </SelectContent>
                    </Select>
                  </div>
                  <div>
                    <span className="text-[11px] text-slate-500 block mb-1">Explanation Pace</span>
                    <Select value={explanationPace} onValueChange={(v: any) => setExplanationPace(v)}>
                      <SelectTrigger className="bg-slate-50 border-slate-200 text-xs h-8"><SelectValue /></SelectTrigger>
                      <SelectContent>
                        <SelectItem value="standard">Standard Pace</SelectItem>
                        <SelectItem value="simplified">Simplified Step-by-Step</SelectItem>
                        <SelectItem value="advanced">Advanced Accelerated</SelectItem>
                      </SelectContent>
                    </Select>
                  </div>
                </div>
              </div>

              <div className="pt-2 border-t space-y-2">
                <label className="font-bold text-slate-700">Learning Tools</label>
                <Button variant="outline" size="sm" onClick={() => navigate('/voice-chat')} className="w-full justify-start text-xs border-purple-200 text-[#44208C]">
                  <Mic className="h-3.5 w-3.5 mr-2 text-[#C9A34E]" /> Open Voice AI Tutor
                </Button>
                <Button variant="outline" size="sm" onClick={() => setActiveTab('photo')} className="w-full justify-start text-xs border-indigo-200 text-indigo-900">
                  <Camera className="h-3.5 w-3.5 mr-2 text-indigo-700" /> Photo Solver
                </Button>
                <Button variant="outline" size="sm" onClick={() => setActiveTab('questions')} className="w-full justify-start text-xs border-amber-200 text-amber-900">
                  <FileQuestion className="h-3.5 w-3.5 mr-2 text-amber-700" /> Practice Questions
                </Button>
              </div>
            </CardContent>
          </Card>
        )}

        {/* PANEL 2 (CENTRE): AI Teaching Workspace */}
        <div className={`lg:col-span-${showConfigPanel && showIntelligencePanel ? '2' : showConfigPanel || showIntelligencePanel ? '3' : '4'}`}>
          <Card className="h-[650px] flex flex-col bg-white border-slate-300 shadow-xl">
            <CardHeader className="p-4 bg-[#11152B] text-white border-b-2 border-[#C9A34E]">
              <div className="flex items-center justify-between">
                <div className="flex items-center gap-2">
                  <Brain className="h-5 w-5 text-[#C9A34E]" />
                  <CardTitle className="text-sm font-bold text-white">
                    {user?.name || 'Learner'}'s Socratic AI Workspace ({selectedSubject})
                  </CardTitle>
                </div>
                <Badge className="bg-[#44208C] text-[#C9A34E] border border-[#C9A34E]/30 text-[10px] uppercase font-bold">
                  ADAPTIVE TUTOR
                </Badge>
              </div>
            </CardHeader>

            <CardContent className="flex-1 flex flex-col p-0 overflow-hidden">
              {/* 3 Quick Entry Buttons */}
              <div className="p-3 bg-purple-50/60 border-b border-purple-100 flex flex-wrap gap-2 text-xs">
                <Button size="sm" onClick={handleStartSession} className="bg-[#44208C] hover:bg-[#33186B] text-white text-xs h-7">
                  <Play className="h-3 w-3 mr-1 text-[#C9A34E]" /> Continue Learning
                </Button>
                <Button size="sm" variant="outline" onClick={() => setShowConfigPanel(true)} className="border-purple-300 text-purple-900 text-xs h-7">
                  <BookOpen className="h-3 w-3 mr-1 text-purple-700" /> Choose a Subject
                </Button>
                <Button size="sm" variant="outline" onClick={() => handleSendMessage("Ask me a Socratic practice question on this topic.")} className="border-indigo-300 text-indigo-900 text-xs h-7">
                  <HelpCircle className="h-3 w-3 mr-1 text-indigo-700" /> Ask Anything
                </Button>
              </div>

              {/* Message List */}
              <ScrollArea className="flex-1 p-4 bg-[#F8F6F1]/50 space-y-4">
                {messages.map(msg => (
                  <div key={msg.id} className={`flex ${msg.type === 'user' ? 'justify-end' : 'justify-start'} mb-3`}>
                    <div className={`max-w-[85%] p-4 rounded-xl text-xs leading-relaxed ${
                      msg.type === 'user'
                        ? 'bg-[#44208C] text-white shadow-md'
                        : 'bg-white border border-slate-200 text-slate-800 shadow-md'
                    }`}>
                      {msg.imageUrl && (
                        <img src={msg.imageUrl} alt="Problem scan" className="max-w-full h-auto rounded mb-2 border" />
                      )}
                      <div className="whitespace-pre-wrap">{msg.content}</div>
                      <div className={`text-[10px] mt-2 text-right ${msg.type === 'user' ? 'text-purple-200' : 'text-slate-400'}`}>
                        {new Date(msg.timestamp).toLocaleTimeString()}
                      </div>
                    </div>
                  </div>
                ))}
                {isProcessing && (
                  <div className="flex justify-start mb-3">
                    <div className="bg-white border border-slate-200 p-3 rounded-xl shadow text-xs flex items-center gap-2 text-slate-600">
                      <Sparkles className="h-4 w-4 text-[#44208C] animate-spin" />
                      Adaptive AI is formulating response...
                    </div>
                  </div>
                )}
                <div ref={messagesEndRef} />
              </ScrollArea>

              {/* Input Area */}
              <div className="p-3 bg-white border-t border-slate-200">
                {activeTab === 'chat' && (
                  <div className="flex gap-2">
                    <Textarea
                      placeholder={`Ask a question or try: "explain like a teacher", "quiz me", "explain in ${teachingLanguage}"...`}
                      value={inputMessage}
                      onChange={e => setInputMessage(e.target.value)}
                      onKeyPress={e => e.key === 'Enter' && !e.shiftKey && (e.preventDefault(), handleSendMessage())}
                      className="min-h-[50px] max-h-[100px] text-xs bg-slate-50 border-slate-200"
                    />
                    <Button onClick={() => handleSendMessage()} disabled={!inputMessage.trim() || isProcessing} className="bg-[#44208C] hover:bg-[#33186B] text-white px-5">
                      <Send className="h-4 w-4" />
                    </Button>
                  </div>
                )}

                {activeTab === 'photo' && (
                  <div className="p-4 border-2 border-dashed border-purple-200 rounded-lg bg-purple-50/50 text-center space-y-2">
                    <Camera className="h-8 w-8 mx-auto text-[#44208C]" />
                    <div className="text-xs font-bold text-[#11152B]">Upload Problem Photo</div>
                    <Input type="file" accept="image/*" onChange={handlePhotoUpload} className="text-xs max-w-xs mx-auto" />
                  </div>
                )}

                {activeTab === 'questions' && (
                  <div className="p-3 bg-slate-50 rounded-lg border text-center space-y-2">
                    <Button onClick={handleGenerateQuestions} disabled={isProcessing} className="bg-[#44208C] hover:bg-[#33186B] text-white text-xs font-bold px-6">
                      <FileQuestion className="h-4 w-4 mr-1.5 text-[#C9A34E]" /> Generate Practice Questions
                    </Button>
                  </div>
                )}
              </div>
            </CardContent>
          </Card>
        </div>

        {/* PANEL 3 (RIGHT): Learning Intelligence */}
        {showIntelligencePanel && (
          <Card className="lg:col-span-1 bg-white border-slate-200 shadow-md">
            <CardHeader className="pb-3 border-b border-slate-100 bg-purple-50/40">
              <CardTitle className="text-xs font-bold uppercase tracking-wider text-[#44208C] flex items-center gap-1.5">
                <Sparkles className="h-4 w-4 text-[#C9A34E]" /> Learning Intelligence
              </CardTitle>
            </CardHeader>
            <CardContent className="p-4 space-y-4 text-xs">
              <div className="p-3 bg-purple-50 rounded-lg border border-purple-100 space-y-1">
                <div className="font-bold text-[#44208C]">Session Mastery Progress</div>
                <Badge className="bg-[#44208C] text-white font-bold text-[10px]">DEMONSTRATED MASTERY (Level 4)</Badge>
                <div className="text-[11px] text-slate-600 mt-1">Accuracy: 92% • Solved Problems: 12</div>
              </div>

              <div className="space-y-2">
                <div className="font-bold text-slate-700">Concepts Covered</div>
                <div className="space-y-1 text-[11px]">
                  <div className="flex items-center gap-1.5 text-slate-700">
                    <CheckCircle2 className="h-3.5 w-3.5 text-green-600" />
                    <span>Derivative Chain Rule & Vertex Analysis</span>
                  </div>
                  <div className="flex items-center gap-1.5 text-slate-700">
                    <CheckCircle2 className="h-3.5 w-3.5 text-green-600" />
                    <span>Perimeter Constraint Model (L + 2x = 120)</span>
                  </div>
                </div>
              </div>

              <div className="pt-2 border-t">
                <Button onClick={() => navigate('/academic-intelligence')} className="w-full bg-[#11152B] hover:bg-slate-800 text-white font-bold text-xs">
                  View Full Mastery Ledger
                </Button>
              </div>
            </CardContent>
          </Card>
        )}
      </div>
    </div>
  );
}
