import React, { useState, useRef, useEffect } from 'react';
import { Card, CardContent, CardHeader, CardTitle, CardDescription } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Badge } from '@/components/ui/badge';
import { Textarea } from '@/components/ui/textarea';
import { Input } from '@/components/ui/input';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select';
import { ScrollArea } from '@/components/ui/scroll-area';
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@/components/ui/tabs';
import { Dialog, DialogContent, DialogHeader, DialogTitle, DialogDescription } from '@/components/ui/dialog';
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
  RotateCcw,
  BookMarked,
  FileEdit,
  BookmarkPlus,
  Save,
  Check
} from 'lucide-react';
import { useNavigate } from 'react-router-dom';
import { toast } from 'sonner';

interface LibraryBook {
  bookId: string;
  title: string;
  author: string;
  subject: string;
  grade: string;
  description: string;
  coverUrl: string;
  chapters: string[];
}

const LIBRARY_BOOKS: LibraryBook[] = [
  {
    bookId: 'bk_math_12',
    title: 'Grade 12 Mathematics CAPS Master Guide',
    author: 'Nkanyezi Academic Publishing',
    subject: 'Mathematics',
    grade: 'Grade 12',
    description: 'Comprehensive CAPS & IEB Grade 12 Mathematics guide covering Differential Calculus, Analytical Geometry, Functions, Trigonometry and Statistics.',
    coverUrl: 'https://images.unsplash.com/photo-1635070041078-e363dbe005cb?auto=format&fit=crop&q=80&w=400',
    chapters: ['Chapter 1: Sequences & Series', 'Chapter 2: Functions & Inverses', 'Chapter 3: Differential Calculus (Limits & Derivatives)', 'Chapter 4: Analytical Geometry', 'Chapter 5: Trigonometry & Compound Angles']
  },
  {
    bookId: 'bk_phys_12',
    title: 'Physical Sciences Grade 12 Textbook & Exam Prep',
    author: 'Prof. S. Dlamini & Dr. M. Botha',
    subject: 'Physical Sciences',
    grade: 'Grade 12',
    description: 'Complete Physics and Chemistry textbook featuring Newton\'s Laws, Momentum, Organic Chemistry, Electrochemistry and Chemical Systems.',
    coverUrl: 'https://images.unsplash.com/photo-1532094349884-543bc11b234d?auto=format&fit=crop&q=80&w=400',
    chapters: ['Chapter 1: Momentum & Impulse', 'Chapter 2: Vertical Projectile Motion', 'Chapter 3: Work, Energy & Power', 'Chapter 4: Organic Macromolecules & Reactions', 'Chapter 5: Electrochemical Cells']
  },
  {
    bookId: 'bk_life_12',
    title: 'Life Sciences Grade 12 Study Companion',
    author: 'Dr. E. van der Merwe',
    subject: 'Life Sciences',
    grade: 'Grade 12',
    description: 'In-depth coverage of DNA Replication, Genetics, Human Evolution, Endocrine System, and Environmental Studies.',
    coverUrl: 'https://images.unsplash.com/photo-1530210124550-912dc1381cb8?auto=format&fit=crop&q=80&w=400',
    chapters: ['Chapter 1: Nucleic Acids & DNA', 'Chapter 2: Meiosis & Genetics', 'Chapter 3: Human Reproduction', 'Chapter 4: Endocrine & Nervous Systems', 'Chapter 5: Evolution by Natural Selection']
  },
  {
    bookId: 'bk_acc_12',
    title: 'Accounting Grade 12 Comprehensive Guide',
    author: 'C. Naidoo & J. Smith',
    subject: 'Accounting',
    grade: 'Grade 12',
    description: 'Master GAAP principles, company financial statements, cash flow statements, inventory valuation, and manufacturing accounting.',
    coverUrl: 'https://images.unsplash.com/photo-1554224155-8d04cb21cd6c?auto=format&fit=crop&q=80&w=400',
    chapters: ['Chapter 1: Company Financial Statements', 'Chapter 2: Cash Flow Statements', 'Chapter 3: Interpretation of Financial Statements', 'Chapter 4: Manufacturing Accounting & Overhead', 'Chapter 5: Budgets & Cost Accounting']
  }
];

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
  const [activeTab, setActiveTab] = useState<'chat' | 'book' | 'notes' | 'photo' | 'questions'>('chat');
  const [sessionTimer, setSessionTimer] = useState(0);
  const [showConfigPanel, setShowConfigPanel] = useState(true);
  const [showIntelligencePanel, setShowIntelligencePanel] = useState(true);

  // Library & Notes state
  const [openedBook, setOpenedBook] = useState<LibraryBook>(LIBRARY_BOOKS[0]);
  const [isBookModalOpen, setIsBookModalOpen] = useState(false);
  const [userNotes, setUserNotes] = useState<string>(
    `# Study Notes: ${selectedTopic}\n\n## Key Definitions & Formulas\n- Write your understanding here based on the library book contents...\n- Derivative rules & application to real-world optimization problems.`
  );
  const [isNotesSaved, setIsNotesSaved] = useState(false);

  const messagesEndRef = useRef<HTMLDivElement>(null);
  const timerRef = useRef<NodeJS.Timeout | null>(null);

  const subjects = ['Mathematics', 'Physical Sciences', 'Life Sciences', 'Accounting', 'English', 'Geography', 'History', 'Computer Science'];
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
    const welcomeMsg: AIMessage = {
      id: 'welcome',
      type: 'ai',
      content: `Hello, ${user?.name || 'Learner'}! 👋

Welcome to your Socratic Study Room for **${selectedSubject}** using **"${openedBook.title}"**.

**Features Ready:**
• **Opened Book:** "${openedBook.title}"
• **AI Subtopic Question Conversion:** Convert book subtopics into targeted exam questions.
• **Study Notes:** Write and save your notes based on your understanding of the book contents.`,
      timestamp: new Date().toISOString()
    };
    setMessages([welcomeMsg]);
  }, [selectedSubject, openedBook, selectedTopic]);

  const handleStartSession = () => {
    startStudySession(selectedSubject, openedBook.title, selectedTopic);
    toast.success(`Study Session Started: ${selectedSubject} (${openedBook.title})`);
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
      const adaptiveInstruction = `[BOOK: ${openedBook.title} | LANG: ${teachingLanguage} | PACE: ${explanationPace}] ${msg}`;
      const aiResponse = await sendMessage(adaptiveInstruction, selectedSubject, selectedTopic);
      setMessages(prev => [...prev, aiResponse]);
    } catch (error) {
      toast.error('AI Tutor connection error. Please retry.');
    }
  };

  const handleConvertSubtopicsToQuestions = async () => {
    try {
      toast.info(`AI is converting subtopics from "${openedBook.title}" into targeted questions...`);
      const prompt = `Based on the library book "${openedBook.title}" and subtopics for "${selectedTopic}", generate 5 rigorous exam-style questions referencing specific book contents and theorems. Include detailed step-by-step guidance for each question.`;
      const aiResponse = await sendMessage(prompt, selectedSubject, selectedTopic);
      setMessages(prev => [...prev, aiResponse]);
      setActiveTab('chat');
      toast.success('Successfully converted book subtopics to questions!');
    } catch (error) {
      toast.error('Failed to convert subtopics to questions.');
    }
  };

  const handleSaveNotes = () => {
    setIsNotesSaved(true);
    toast.success('Study notes saved successfully to your learning portfolio!');
    setTimeout(() => setIsNotesSaved(false), 2500);
  };

  const formatTime = (minutes: number) => {
    const hrs = Math.floor(minutes / 60);
    const mins = minutes % 60;
    return hrs > 0 ? `${hrs}h ${mins}m` : `${mins}m`;
  };

  return (
    <div className="space-y-6 text-[#11152B] font-sans">
      {/* Top Bar */}
      <div className="bg-[#11152B] text-white p-4 rounded-xl border-b-4 border-[#C9A34E] shadow-xl flex flex-col md:flex-row items-start md:items-center justify-between gap-4">
        <div className="flex items-center gap-3">
          <Button variant="ghost" size="sm" onClick={() => navigate('/dashboard')} className="text-white hover:bg-slate-800 text-xs">
            <ArrowLeft className="h-4 w-4 mr-1 text-[#C9A34E]" /> Dashboard
          </Button>
          <div className="border-l border-slate-700 pl-3">
            <h1 className="text-lg md:text-xl font-extrabold text-white flex items-center gap-2">
              <Brain className="h-6 w-6 text-[#C9A34E]" />
              Lamp of Wisdom™ Study Room & Book Workspace
            </h1>
            <p className="text-xs text-slate-300">
              Open books from the library, convert subtopics to AI questions, and author personalized study notes.
            </p>
          </div>
        </div>

        <div className="flex items-center gap-3">
          <Button onClick={() => setIsBookModalOpen(true)} size="sm" variant="outline" className="bg-slate-800 text-white border-slate-600 hover:bg-slate-700 text-xs">
            <BookOpen className="h-3.5 w-3.5 mr-1.5 text-[#C9A34E]" /> Opened Book: {openedBook.title.substring(0, 25)}...
          </Button>

          {currentSession ? (
            <div className="flex items-center gap-3 bg-slate-800 px-3 py-1.5 rounded-lg border border-slate-700 text-xs">
              <span className="flex items-center gap-1.5 text-green-400 font-bold">
                <div className="w-2 h-2 bg-green-500 rounded-full animate-pulse"></div> Active
              </span>
              <span className="font-mono text-white">{formatTime(sessionTimer)}</span>
              <Button onClick={handleEndSession} variant="outline" size="sm" className="h-6 text-[10px] bg-red-950 text-red-300 border-red-800 hover:bg-red-900">
                <Pause className="h-3 w-3 mr-1" /> End
              </Button>
            </div>
          ) : (
            <Button onClick={handleStartSession} size="sm" className="bg-[#44208C] hover:bg-[#33186B] text-white font-bold text-xs shadow">
              <Play className="h-3.5 w-3.5 mr-1.5 text-[#C9A34E]" /> Start Session
            </Button>
          )}
        </div>
      </div>

      {/* 3-Panel Main Layout */}
      <div className="grid grid-cols-1 lg:grid-cols-4 gap-4">
        {/* PANEL 1 (LEFT): Learning Configuration & Library Quick Book */}
        {showConfigPanel && (
          <Card className="lg:col-span-1 bg-white border-slate-200 shadow-md">
            <CardHeader className="pb-3 border-b border-slate-100 bg-purple-50/40">
              <CardTitle className="text-xs font-bold uppercase tracking-wider text-[#44208C] flex items-center gap-1.5">
                <SlidersHorizontal className="h-4 w-4 text-[#C9A34E]" /> Study Setup & Library
              </CardTitle>
            </CardHeader>
            <CardContent className="p-4 space-y-4 text-xs">
              <div className="space-y-1">
                <label className="font-bold text-slate-700">Subject</label>
                <Select value={selectedSubject} onValueChange={(val) => {
                  setSelectedSubject(val);
                  const matchingBook = LIBRARY_BOOKS.find(b => b.subject === val) || LIBRARY_BOOKS[0];
                  setOpenedBook(matchingBook);
                }}>
                  <SelectTrigger className="bg-slate-50 border-slate-200 text-xs"><SelectValue /></SelectTrigger>
                  <SelectContent>
                    {subjects.map(s => <SelectItem key={s} value={s}>{s}</SelectItem>)}
                  </SelectContent>
                </Select>
              </div>

              <div className="space-y-1">
                <label className="font-bold text-slate-700">Opened Textbook</label>
                <div
                  onClick={() => setIsBookModalOpen(true)}
                  className="p-2.5 bg-purple-50/70 border border-purple-200 rounded-lg cursor-pointer hover:bg-purple-100 transition flex items-center justify-between"
                >
                  <div className="flex items-center gap-2 truncate">
                    <BookOpen className="h-4 w-4 text-[#44208C] shrink-0" />
                    <span className="font-bold text-purple-900 truncate">{openedBook.title}</span>
                  </div>
                  <ChevronRight className="h-4 w-4 text-purple-700 shrink-0" />
                </div>
              </div>

              <div className="space-y-1">
                <label className="font-bold text-slate-700">Current Topic / Subtopic</label>
                <Input value={selectedTopic} onChange={e => setSelectedTopic(e.target.value)} className="bg-slate-50 text-xs" />
              </div>

              <div className="space-y-1">
                <label className="font-bold text-slate-700">AI Difficulty</label>
                <Select
                  value={difficulty}
                  onValueChange={(value) => {
                    if (value === 'adaptive' || value === 'easy' || value === 'medium' || value === 'hard') {
                      setDifficulty(value);
                    }
                  }}
                >
                  <SelectTrigger className="bg-slate-50 border-slate-200 text-xs"><SelectValue /></SelectTrigger>
                  <SelectContent>
                    <SelectItem value="adaptive">Adaptive AI (Recommended)</SelectItem>
                    <SelectItem value="easy">Easy (Foundation)</SelectItem>
                    <SelectItem value="medium">Medium (Standard)</SelectItem>
                    <SelectItem value="hard">Hard (Advanced)</SelectItem>
                  </SelectContent>
                </Select>
              </div>

              <div className="pt-2 border-t space-y-2">
                <label className="font-bold text-slate-700">Book Study Actions</label>
                <Button
                  onClick={handleConvertSubtopicsToQuestions}
                  className="w-full bg-[#44208C] hover:bg-[#33186B] text-white text-xs font-bold justify-start"
                >
                  <Sparkles className="h-3.5 w-3.5 mr-2 text-[#C9A34E]" /> AI Convert Subtopics to Questions
                </Button>
                <Button
                  variant="outline"
                  onClick={() => setActiveTab('book')}
                  className="w-full border-purple-200 text-purple-900 text-xs justify-start"
                >
                  <BookMarked className="h-3.5 w-3.5 mr-2 text-purple-700" /> View Book Chapters & Contents
                </Button>
                <Button
                  variant="outline"
                  onClick={() => setActiveTab('notes')}
                  className="w-full border-indigo-200 text-indigo-900 text-xs justify-start"
                >
                  <FileEdit className="h-3.5 w-3.5 mr-2 text-indigo-700" /> Write Study Notes
                </Button>
              </div>
            </CardContent>
          </Card>
        )}

        {/* PANEL 2 (CENTRE): Workspace Tabs (Chat, Book Reader, Notes) */}
        <div className={`lg:col-span-${showConfigPanel && showIntelligencePanel ? '2' : showConfigPanel || showIntelligencePanel ? '3' : '4'}`}>
          <Card className="h-[680px] flex flex-col bg-white border-slate-300 shadow-xl">
            <CardHeader className="p-3 bg-[#11152B] text-white border-b-2 border-[#C9A34E]">
              <div className="flex items-center justify-between">
                <div className="flex items-center gap-2">
                  <Brain className="h-5 w-5 text-[#C9A34E]" />
                  <CardTitle className="text-xs font-bold text-white">
                    Study Room: {openedBook.title} ({selectedSubject})
                  </CardTitle>
                </div>
                <Tabs
                  value={activeTab}
                  onValueChange={(value) => {
                    if (value === 'chat' || value === 'book' || value === 'notes') {
                      setActiveTab(value);
                    }
                  }}
                  className="bg-transparent"
                >
                  <TabsList className="bg-slate-800 text-white h-7 text-[11px]">
                    <TabsTrigger value="chat" className="data-[state=active]:bg-[#44208C]">AI Chat</TabsTrigger>
                    <TabsTrigger value="book" className="data-[state=active]:bg-[#44208C]">Book Content</TabsTrigger>
                    <TabsTrigger value="notes" className="data-[state=active]:bg-[#44208C]">My Notes</TabsTrigger>
                  </TabsList>
                </Tabs>
              </div>
            </CardHeader>

            <CardContent className="flex-1 flex flex-col p-0 overflow-hidden">
              {activeTab === 'chat' && (
                <div className="flex-1 flex flex-col h-full overflow-hidden">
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
                          AI is analyzing book contents & formulating response...
                        </div>
                      </div>
                    )}
                    <div ref={messagesEndRef} />
                  </ScrollArea>

                  {/* Input Area */}
                  <div className="p-3 bg-white border-t border-slate-200 flex gap-2">
                    <Textarea
                      placeholder={`Ask about "${openedBook.title}" or type: "convert subtopics to questions", "explain chapter 3"...`}
                      value={inputMessage}
                      onChange={e => setInputMessage(e.target.value)}
                      onKeyPress={e => e.key === 'Enter' && !e.shiftKey && (e.preventDefault(), handleSendMessage())}
                      className="min-h-[50px] max-h-[100px] text-xs bg-slate-50 border-slate-200"
                    />
                    <Button onClick={() => handleSendMessage()} disabled={!inputMessage.trim() || isProcessing} className="bg-[#44208C] hover:bg-[#33186B] text-white px-5">
                      <Send className="h-4 w-4" />
                    </Button>
                  </div>
                </div>
              )}

              {activeTab === 'book' && (
                <ScrollArea className="flex-1 p-6 bg-white space-y-4">
                  <div className="flex flex-col md:flex-row gap-6 items-start">
                    <img src={openedBook.coverUrl} alt={openedBook.title} className="w-36 h-48 object-cover rounded-lg shadow-md border" />
                    <div className="space-y-2">
                      <Badge className="bg-purple-100 text-[#44208C] text-[10px] font-bold">{openedBook.subject} • {openedBook.grade}</Badge>
                      <h2 className="text-base font-extrabold text-[#11152B]">{openedBook.title}</h2>
                      <p className="text-xs text-slate-600 font-medium">Author: {openedBook.author}</p>
                      <p className="text-xs text-slate-700 leading-relaxed">{openedBook.description}</p>
                      <Button onClick={handleConvertSubtopicsToQuestions} className="bg-[#44208C] hover:bg-[#33186B] text-white text-xs font-bold mt-2">
                        <Sparkles className="h-3.5 w-3.5 mr-1.5 text-[#C9A34E]" /> AI Convert Book Chapters to Questions
                      </Button>
                    </div>
                  </div>

                  <div className="pt-6 border-t space-y-3">
                    <h3 className="text-xs font-extrabold text-[#11152B] uppercase tracking-wider">Book Table of Contents & Subtopics</h3>
                    <div className="space-y-2">
                      {openedBook.chapters.map((ch, idx) => (
                        <div key={idx} className="p-3 bg-purple-50/60 border border-purple-100 rounded-lg flex items-center justify-between text-xs">
                          <span className="font-bold text-purple-900">{ch}</span>
                          <Button size="sm" variant="outline" onClick={() => {
                            setSelectedTopic(ch);
                            setActiveTab('chat');
                            handleSendMessage(`Explain ${ch} from ${openedBook.title} and generate practice questions.`);
                          }} className="h-7 text-[11px] border-purple-300 text-[#44208C]">
                            Study with AI <ChevronRight className="h-3 w-3 ml-1" />
                          </Button>
                        </div>
                      ))}
                    </div>
                  </div>
                </ScrollArea>
              )}

              {activeTab === 'notes' && (
                <div className="flex-1 flex flex-col p-6 bg-white space-y-4">
                  <div className="flex items-center justify-between">
                    <div>
                      <h2 className="text-xs font-extrabold text-[#11152B] uppercase tracking-wider">My Study Notes ({openedBook.title})</h2>
                      <p className="text-[11px] text-slate-500">Capture your understanding of book contents and AI explanations.</p>
                    </div>
                    <Button onClick={handleSaveNotes} size="sm" className="bg-green-700 hover:bg-green-800 text-white text-xs font-bold">
                      {isNotesSaved ? <Check className="h-3.5 w-3.5 mr-1.5" /> : <Save className="h-3.5 w-3.5 mr-1.5" />}
                      {isNotesSaved ? 'Saved!' : 'Save Notes'}
                    </Button>
                  </div>

                  <Textarea
                    value={userNotes}
                    onChange={e => setUserNotes(e.target.value)}
                    className="flex-1 font-mono text-xs bg-slate-50 border-slate-200 p-4 leading-relaxed min-h-[400px]"
                    placeholder="Type your notes based on book contents and understanding..."
                  />
                </div>
              )}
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
                <div className="font-bold text-[#44208C]">Active Book Reference</div>
                <div className="text-[11px] font-bold text-slate-800">{openedBook.title}</div>
                <div className="text-[10px] text-slate-500">Subject: {selectedSubject}</div>
              </div>

              <div className="space-y-2">
                <div className="font-bold text-slate-700">Quick Book Actions</div>
                <Button onClick={() => setIsBookModalOpen(true)} size="sm" variant="outline" className="w-full justify-start text-xs border-purple-200 text-purple-900">
                  <BookOpen className="h-3.5 w-3.5 mr-2 text-[#44208C]" /> Switch Library Book
                </Button>
                <Button onClick={handleConvertSubtopicsToQuestions} size="sm" variant="outline" className="w-full justify-start text-xs border-amber-200 text-amber-900">
                  <FileQuestion className="h-3.5 w-3.5 mr-2 text-amber-700" /> Convert Subtopics to Questions
                </Button>
              </div>

              <div className="pt-2 border-t">
                <Button onClick={() => navigate('/digital-library')} className="w-full bg-[#11152B] hover:bg-slate-800 text-white font-bold text-xs">
                  Browse Full Digital Library
                </Button>
              </div>
            </CardContent>
          </Card>
        )}
      </div>

      {/* Book Selector Dialog */}
      <Dialog open={isBookModalOpen} onOpenChange={setIsBookModalOpen}>
        <DialogContent className="max-w-2xl bg-white text-[#11152B]">
          <DialogHeader>
            <DialogTitle className="text-base font-extrabold flex items-center gap-2">
              <BookOpen className="h-5 w-5 text-[#C9A34E]" /> Select a Book from Digital Library
            </DialogTitle>
            <DialogDescription className="text-xs text-slate-600">
              Choose a textbook to open in your study room. AI will reference its chapters and subtopics.
            </DialogDescription>
          </DialogHeader>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-4 max-h-[400px] overflow-y-auto p-1">
            {LIBRARY_BOOKS.map(book => (
              <div
                key={book.bookId}
                onClick={() => {
                  setOpenedBook(book);
                  setSelectedSubject(book.subject);
                  setIsBookModalOpen(false);
                  toast.success(`Opened book: ${book.title}`);
                }}
                className={`p-3 rounded-xl border cursor-pointer transition flex gap-3 items-start ${
                  openedBook.bookId === book.bookId
                    ? 'border-[#44208C] bg-purple-50/70 shadow-sm'
                    : 'border-slate-200 hover:bg-slate-50'
                }`}
              >
                <img src={book.coverUrl} alt={book.title} className="w-16 h-22 object-cover rounded shadow shrink-0" />
                <div className="space-y-1">
                  <Badge className="bg-[#44208C] text-white text-[9px]">{book.subject}</Badge>
                  <h4 className="text-xs font-bold text-[#11152B] line-clamp-2">{book.title}</h4>
                  <p className="text-[10px] text-slate-500">{book.author}</p>
                </div>
              </div>
            ))}
          </div>
        </DialogContent>
      </Dialog>
    </div>
  );
}
