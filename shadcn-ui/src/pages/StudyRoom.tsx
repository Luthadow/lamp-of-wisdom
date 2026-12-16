import React, { useState, useRef, useEffect } from 'react';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Badge } from '@/components/ui/badge';
import { Textarea } from '@/components/ui/textarea';
import { Input } from '@/components/ui/input';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select';
import { useAuth } from '@/contexts/AuthContext';
import { useStudy } from '@/contexts/StudyContext';
import { internationalSubjects } from '@/lib/internationalCurriculum';
import { intelligentAI } from '@/lib/intelligentAI';
import { AIMessage } from '@/types';
import { useAI } from '@/hooks/useAI';
import { Send, Camera, FileQuestion, Mic, ArrowLeft, Sparkles, Brain, Zap, Play, Pause, Clock, BookOpen, MessageCircleQuestion, Timer, Heart, Globe } from 'lucide-react';
import { useNavigate } from 'react-router-dom';

export default function StudyRoom() {
  const navigate = useNavigate();
  const { user } = useAuth();
  const { sendMessage, generateQuestions, analyzePhoto, isProcessing } = useAI();
  const { currentSession, startStudySession, endStudySession, getLastStudySession, progress } = useStudy();
  const [selectedSubject, setSelectedSubject] = useState<string>('');
  const [selectedModule, setSelectedModule] = useState<string>('');
  const [selectedTopic, setSelectedTopic] = useState<string>('');
  const [messages, setMessages] = useState<AIMessage[]>([]);
  const [inputMessage, setInputMessage] = useState('');
  const [activeTab, setActiveTab] = useState<'chat' | 'photo' | 'questions'>('chat');
  const [difficulty, setDifficulty] = useState<'easy' | 'medium' | 'hard'>('medium');
  const [sessionTimer, setSessionTimer] = useState(0);
  const [currentTeachingMode, setCurrentTeachingMode] = useState<string>('lecture');
  const messagesEndRef = useRef<HTMLDivElement>(null);
  const timerRef = useRef<NodeJS.Timeout>();

  const scrollToBottom = () => {
    messagesEndRef.current?.scrollIntoView({ behavior: 'smooth' });
  };

  useEffect(() => {
    scrollToBottom();
  }, [messages]);

  // Timer effect
  useEffect(() => {
    if (currentSession) {
      timerRef.current = setInterval(() => {
        const now = new Date().getTime();
        const start = new Date(currentSession.startTime).getTime();
        setSessionTimer(Math.floor((now - start) / 1000 / 60));
      }, 1000);
    } else {
      if (timerRef.current) {
        clearInterval(timerRef.current);
      }
      setSessionTimer(0);
    }

    return () => {
      if (timerRef.current) {
        clearInterval(timerRef.current);
      }
    };
  }, [currentSession]);

  // Initialize AI with user context
  useEffect(() => {
    if (user) {
      const lastSession = getLastStudySession();
      intelligentAI.setUserContext(user, lastSession, progress);
      
      // Generate intelligent welcome message
      const welcomeMessage: AIMessage = {
        id: 'welcome',
        type: 'ai',
        content: intelligentAI.generateWelcomeMessage(),
        timestamp: new Date().toISOString()
      };
      setMessages([welcomeMessage]);
    }
  }, [user, progress]);

  const userSubjects = user?.subjects.map(subjectId => 
    internationalSubjects.find(s => s.id === subjectId)
  ).filter(Boolean) || [];

  const selectedSubjectData = userSubjects.find(s => s?.id === selectedSubject);
  const selectedModuleData = selectedSubjectData?.modules.find(m => m.id === selectedModule);

  const handleStartSession = () => {
    if (selectedSubject && selectedModule && selectedTopic) {
      startStudySession(selectedSubject, selectedModule, selectedTopic);
      
      const sessionMessage: AIMessage = {
        id: Date.now().toString(),
        type: 'ai',
        content: `🎯 Perfect, ${user?.name}! Let's start your focused study session on ${selectedModuleData?.name} - ${selectedModuleData?.topics.find(t => t.id === selectedTopic)?.name}.

I'm here to guide you through this topic step by step. We can:
• Work through specific problems together
• Review key concepts and principles  
• Practice with examples
• Clear up any confusion you might have

**Choose your learning style for this session:**
• Say **"lecture mode"** for structured teaching
• Say **"ask me questions"** for Socratic discovery
• Say **"test me"** for exam-style assessment
• Say **"motivate me"** for encouraging support
• Say **"teach in [language]"** for multilingual learning

What would you like to focus on first? 🚀`,
        timestamp: new Date().toISOString()
      };
      setMessages(prev => [...prev, sessionMessage]);
    }
  };

  const handleEndSession = () => {
    if (currentSession) {
      endStudySession('Completed study session');
      
      const endMessage: AIMessage = {
        id: Date.now().toString(),
        type: 'ai',
        content: `🎉 Outstanding work, ${user?.name}! You've just completed a ${sessionTimer}-minute focused study session. That's real dedication to your learning!

**Session Summary:**
• Time invested: ${formatTime(sessionTimer)}
• Topic covered: ${selectedModuleData?.topics.find(t => t.id === selectedTopic)?.name}
• Teaching mode used: ${currentTeachingMode}
• Progress saved automatically

How do you feel about what we covered today? Any concepts you'd like to review again, or are you ready to tackle the next challenge? 

Remember, consistent effort like this is what builds real mastery! 💪✨`,
        timestamp: new Date().toISOString()
      };
      setMessages(prev => [...prev, endMessage]);
    }
  };

  const handleSendMessage = async () => {
    if (!inputMessage.trim()) return;

    const userMessage: AIMessage = {
      id: Date.now().toString(),
      type: 'user',
      content: inputMessage,
      timestamp: new Date().toISOString()
    };

    setMessages(prev => [...prev, userMessage]);
    const messageToSend = inputMessage;
    setInputMessage('');

    try {
      const selectedSubjectName = selectedSubjectData?.name;
      const selectedModuleName = selectedModuleData?.name;
      
      const aiResponse = await sendMessage(
        messageToSend, 
        selectedSubjectName, 
        selectedModuleName
      );
      
      setMessages(prev => [...prev, aiResponse]);
      
      // Update current teaching mode based on AI response
      const currentMode = intelligentAI.getCurrentMode();
      setCurrentTeachingMode(currentMode);
    } catch (error) {
      console.error('Error sending message:', error);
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
          content: 'I uploaded a photo of a problem. Can you help me solve it?',
          timestamp: new Date().toISOString(),
          imageUrl
        };
        setMessages(prev => [...prev, photoMessage]);

        try {
          const aiResponse = await analyzePhoto(imageUrl, selectedSubjectData?.name);
          setMessages(prev => [...prev, aiResponse]);
        } catch (error) {
          console.error('Error analyzing photo:', error);
        }
      };
      reader.readAsDataURL(file);
    }
  };

  const handleGenerateQuestions = async () => {
    if (!selectedSubject) {
      const errorMessage: AIMessage = {
        id: Date.now().toString(),
        type: 'ai',
        content: `${user?.name}, I'd love to generate practice questions for you! 

Please select a subject first so I can create questions that are perfectly tailored to what you're studying. Once you choose a subject, I'll generate ${difficulty} level questions that will challenge you appropriately! 📚✨`,
        timestamp: new Date().toISOString()
      };
      setMessages(prev => [...prev, errorMessage]);
      return;
    }
    
    try {
      const selectedSubjectName = selectedSubjectData?.name || selectedSubject;
      const selectedModuleName = selectedModuleData?.name || 'General';

      const aiResponse = await generateQuestions(selectedSubjectName, selectedModuleName, difficulty);
      setMessages(prev => [...prev, aiResponse]);
    } catch (error) {
      console.error('Error generating questions:', error);
    }
  };

  const handleQuickModeSwitch = (mode: string) => {
    const modeMessage: AIMessage = {
      id: Date.now().toString(),
      type: 'user',
      content: `Switch to ${mode} mode`,
      timestamp: new Date().toISOString()
    };
    setMessages(prev => [...prev, modeMessage]);
    
    // Trigger AI response for mode switch
    handleSendMessage();
  };

  const formatTime = (minutes: number) => {
    const hrs = Math.floor(minutes / 60);
    const mins = minutes % 60;
    return hrs > 0 ? `${hrs}h ${mins}m` : `${mins}m`;
  };

  const getTeachingModeIcon = (mode: string) => {
    switch (mode) {
      case 'lecture': return <BookOpen className="h-4 w-4" />;
      case 'socratic': return <MessageCircleQuestion className="h-4 w-4" />;
      case 'exam_prep': return <Timer className="h-4 w-4" />;
      case 'motivation': return <Heart className="h-4 w-4" />;
      case 'multilingual': return <Globe className="h-4 w-4" />;
      default: return <Brain className="h-4 w-4" />;
    }
  };

  const getTeachingModeColor = (mode: string) => {
    switch (mode) {
      case 'lecture': return 'bg-blue-100 text-blue-700 border-blue-300';
      case 'socratic': return 'bg-purple-100 text-purple-700 border-purple-300';
      case 'exam_prep': return 'bg-red-100 text-red-700 border-red-300';
      case 'motivation': return 'bg-green-100 text-green-700 border-green-300';
      case 'multilingual': return 'bg-orange-100 text-orange-700 border-orange-300';
      default: return 'bg-gray-100 text-gray-700 border-gray-300';
    }
  };

  return (
    <div className="min-h-screen bg-gradient-to-br from-blue-50 via-indigo-50 to-purple-50">
      <div className="container mx-auto px-4 py-6">
        {/* Header */}
        <div className="flex items-center justify-between mb-6">
          <div className="flex items-center gap-4">
            <Button variant="ghost" onClick={() => navigate('/dashboard')}>
              <ArrowLeft className="h-4 w-4 mr-2" />
              Back to Dashboard
            </Button>
            <div className="flex items-center gap-2">
              <Brain className="h-6 w-6 text-blue-600" />
              <h1 className="text-2xl font-bold bg-gradient-to-r from-blue-600 to-indigo-600 bg-clip-text text-transparent">
                AI Study Room
              </h1>
              {isProcessing && (
                <div className="flex items-center gap-2 text-blue-600">
                  <Sparkles className="h-4 w-4 animate-pulse" />
                  <span className="text-sm">AI analyzing...</span>
                </div>
              )}
            </div>
          </div>

          {/* Session Status */}
          {currentSession ? (
            <div className="flex items-center gap-4">
              <div className="flex items-center gap-2 text-green-600">
                <div className="w-2 h-2 bg-green-500 rounded-full animate-pulse"></div>
                <span className="text-sm font-medium">Study Session Active</span>
              </div>
              <div className="flex items-center gap-2">
                <Clock className="h-4 w-4 text-gray-600" />
                <span className="font-mono">{formatTime(sessionTimer)}</span>
              </div>
              <Button onClick={handleEndSession} variant="outline" size="sm">
                <Pause className="h-3 w-3 mr-1" />
                End Session
              </Button>
            </div>
          ) : (
            <Button 
              onClick={handleStartSession} 
              disabled={!selectedSubject || !selectedModule || !selectedTopic}
              className="bg-green-600 hover:bg-green-700"
            >
              <Play className="h-4 w-4 mr-2" />
              Start Study Session
            </Button>
          )}
        </div>

        <div className="grid grid-cols-1 lg:grid-cols-4 gap-6">
          {/* Enhanced Sidebar */}
          <div className="lg:col-span-1">
            <Card className="mb-4">
              <CardHeader>
                <CardTitle className="flex items-center gap-2">
                  <Zap className="h-5 w-5 text-yellow-500" />
                  Study Settings
                </CardTitle>
              </CardHeader>
              <CardContent className="space-y-4">
                <div>
                  <label className="text-sm font-medium mb-2 block">Subject</label>
                  <Select value={selectedSubject} onValueChange={setSelectedSubject}>
                    <SelectTrigger>
                      <SelectValue placeholder="Choose subject" />
                    </SelectTrigger>
                    <SelectContent>
                      {userSubjects.map(subject => subject && (
                        <SelectItem key={subject.id} value={subject.id}>
                          {subject.name}
                        </SelectItem>
                      ))}
                    </SelectContent>
                  </Select>
                </div>

                {selectedSubjectData && (
                  <div>
                    <label className="text-sm font-medium mb-2 block">Module</label>
                    <Select value={selectedModule} onValueChange={setSelectedModule}>
                      <SelectTrigger>
                        <SelectValue placeholder="Choose module" />
                      </SelectTrigger>
                      <SelectContent>
                        {selectedSubjectData.modules.map(module => (
                          <SelectItem key={module.id} value={module.id}>
                            {module.name}
                          </SelectItem>
                        ))}
                      </SelectContent>
                    </Select>
                  </div>
                )}

                {selectedModuleData && (
                  <div>
                    <label className="text-sm font-medium mb-2 block">Topic</label>
                    <Select value={selectedTopic} onValueChange={setSelectedTopic}>
                      <SelectTrigger>
                        <SelectValue placeholder="Choose topic" />
                      </SelectTrigger>
                      <SelectContent>
                        {selectedModuleData.topics.map(topic => (
                          <SelectItem key={topic.id} value={topic.id}>
                            <div className="flex items-center justify-between w-full">
                              <span>{topic.name}</span>
                              {topic.completed && <Badge variant="secondary" className="ml-2 text-xs">✓</Badge>}
                            </div>
                          </SelectItem>
                        ))}
                      </SelectContent>
                    </Select>
                  </div>
                )}

                <div>
                  <label className="text-sm font-medium mb-2 block">Question Difficulty</label>
                  <Select value={difficulty} onValueChange={(value: 'easy' | 'medium' | 'hard') => setDifficulty(value)}>
                    <SelectTrigger>
                      <SelectValue />
                    </SelectTrigger>
                    <SelectContent>
                      <SelectItem value="easy">Easy</SelectItem>
                      <SelectItem value="medium">Medium</SelectItem>
                      <SelectItem value="hard">Hard</SelectItem>
                    </SelectContent>
                  </Select>
                </div>
              </CardContent>
            </Card>

            {/* Teaching Modes Quick Switch */}
            <Card className="mb-4">
              <CardHeader>
                <CardTitle className="text-sm flex items-center gap-2">
                  <Brain className="h-4 w-4" />
                  Teaching Modes
                  <Badge variant="outline" className={getTeachingModeColor(currentTeachingMode)}>
                    {getTeachingModeIcon(currentTeachingMode)}
                    {currentTeachingMode}
                  </Badge>
                </CardTitle>
              </CardHeader>
              <CardContent className="space-y-2">
                <Button 
                  variant="outline" 
                  size="sm"
                  className="w-full justify-start text-xs" 
                  onClick={() => handleQuickModeSwitch('lecture')}
                >
                  <BookOpen className="h-3 w-3 mr-2" />
                  Lecture Mode
                </Button>
                <Button 
                  variant="outline" 
                  size="sm"
                  className="w-full justify-start text-xs" 
                  onClick={() => handleQuickModeSwitch('socratic')}
                >
                  <MessageCircleQuestion className="h-3 w-3 mr-2" />
                  Socratic Mode
                </Button>
                <Button 
                  variant="outline" 
                  size="sm"
                  className="w-full justify-start text-xs" 
                  onClick={() => handleQuickModeSwitch('exam prep')}
                >
                  <Timer className="h-3 w-3 mr-2" />
                  Exam Prep
                </Button>
                <Button 
                  variant="outline" 
                  size="sm"
                  className="w-full justify-start text-xs" 
                  onClick={() => handleQuickModeSwitch('motivation')}
                >
                  <Heart className="h-3 w-3 mr-2" />
                  Motivation
                </Button>
                <Button 
                  variant="outline" 
                  size="sm"
                  className="w-full justify-start text-xs" 
                  onClick={() => handleQuickModeSwitch('multilingual')}
                >
                  <Globe className="h-3 w-3 mr-2" />
                  Multilingual
                </Button>
              </CardContent>
            </Card>

            <Card>
              <CardHeader>
                <CardTitle className="text-sm">Learning Tools</CardTitle>
              </CardHeader>
              <CardContent className="space-y-2">
                <Button 
                  variant={activeTab === 'chat' ? 'default' : 'outline'}
                  className="w-full justify-start" 
                  onClick={() => setActiveTab('chat')}
                >
                  <Send className="h-4 w-4 mr-2" />
                  Chat with AI
                </Button>
                <Button 
                  variant={activeTab === 'photo' ? 'default' : 'outline'}
                  className="w-full justify-start" 
                  onClick={() => setActiveTab('photo')}
                >
                  <Camera className="h-4 w-4 mr-2" />
                  Photo Solver
                </Button>
                <Button 
                  variant={activeTab === 'questions' ? 'default' : 'outline'}
                  className="w-full justify-start" 
                  onClick={() => setActiveTab('questions')}
                >
                  <FileQuestion className="h-4 w-4 mr-2" />
                  Practice Questions
                </Button>
                <Button 
                  variant="outline" 
                  className="w-full justify-start" 
                  disabled
                >
                  <Mic className="h-4 w-4 mr-2" />
                  Voice Chat
                  <Badge variant="secondary" className="ml-auto text-xs">Soon</Badge>
                </Button>
              </CardContent>
            </Card>
          </div>

          {/* Enhanced Main Content */}
          <div className="lg:col-span-3">
            <Card className="h-[700px] flex flex-col">
              <CardHeader className="pb-4">
                <div className="flex items-center justify-between">
                  <CardTitle className="flex items-center gap-2">
                    <Brain className="h-5 w-5 text-blue-600" />
                    {user?.name}'s Adaptive AI Tutor
                    {selectedSubject && (
                      <Badge variant="secondary" className="bg-blue-100 text-blue-700">
                        {selectedSubjectData?.name}
                      </Badge>
                    )}
                    {selectedModule && (
                      <Badge variant="outline" className="text-xs">
                        {selectedModuleData?.name}
                      </Badge>
                    )}
                  </CardTitle>
                  <div className="flex items-center gap-2">
                    <Badge variant="outline" className={getTeachingModeColor(currentTeachingMode)}>
                      {getTeachingModeIcon(currentTeachingMode)}
                      <span className="ml-1 capitalize">{currentTeachingMode.replace('_', ' ')}</span>
                    </Badge>
                    <div className="flex items-center gap-2">
                      <div className="w-2 h-2 bg-green-500 rounded-full animate-pulse"></div>
                      <span className="text-xs text-green-600 font-medium">Adaptive & Ready</span>
                    </div>
                  </div>
                </div>
              </CardHeader>
              
              <CardContent className="flex-1 flex flex-col p-0">
                {/* Enhanced Messages */}
                <div className="flex-1 overflow-y-auto space-y-4 p-6 bg-gradient-to-b from-gray-50 to-white">
                  {messages.map(message => (
                    <div key={message.id} className={`flex ${message.type === 'user' ? 'justify-end' : 'justify-start'}`}>
                      <div className={`max-w-[85%] p-4 rounded-2xl shadow-sm ${
                        message.type === 'user' 
                          ? 'bg-gradient-to-r from-blue-600 to-blue-700 text-white' 
                          : 'bg-white border border-gray-200 shadow-md'
                      }`}>
                        {message.imageUrl && (
                          <img src={message.imageUrl} alt="Uploaded problem" className="max-w-full h-auto rounded-lg mb-3 border" />
                        )}
                        <div className="whitespace-pre-wrap leading-relaxed">
                          {message.content.split('\n').map((line, index) => {
                            if (line.startsWith('**') && line.endsWith('**')) {
                              return <div key={index} className="font-semibold mt-2 mb-1">{line.replace(/\*\*/g, '')}</div>;
                            }
                            if (line.startsWith('• ')) {
                              return <div key={index} className="ml-4 mb-1">{line}</div>;
                            }
                            return <div key={index} className={line.trim() === '' ? 'h-2' : ''}>{line}</div>;
                          })}
                        </div>
                        <p className={`text-xs mt-2 ${message.type === 'user' ? 'text-blue-200' : 'text-gray-500'}`}>
                          {new Date(message.timestamp).toLocaleTimeString()}
                        </p>
                      </div>
                    </div>
                  ))}
                  
                  {isProcessing && (
                    <div className="flex justify-start">
                      <div className="bg-white border border-gray-200 shadow-md p-4 rounded-2xl">
                        <div className="flex items-center space-x-2">
                          <div className="flex space-x-1">
                            <div className="w-2 h-2 bg-blue-500 rounded-full animate-bounce"></div>
                            <div className="w-2 h-2 bg-blue-500 rounded-full animate-bounce" style={{ animationDelay: '0.1s' }}></div>
                            <div className="w-2 h-2 bg-blue-500 rounded-full animate-bounce" style={{ animationDelay: '0.2s' }}></div>
                          </div>
                          <span className="text-sm text-gray-600">Adapting to your learning style...</span>
                        </div>
                      </div>
                    </div>
                  )}
                  <div ref={messagesEndRef} />
                </div>

                {/* Enhanced Input Area */}
                <div className="border-t bg-white p-4">
                  {activeTab === 'chat' && (
                    <div className="flex gap-3">
                      <Textarea
                        placeholder={`Hi ${user?.name}! Try: "teach me algebra in lecture mode", "ask me questions about photosynthesis", "test me on calculus", "motivate me with math", or "explain in isiZulu" 🎓`}
                        value={inputMessage}
                        onChange={(e) => setInputMessage(e.target.value)}
                        onKeyPress={(e) => e.key === 'Enter' && !e.shiftKey && (e.preventDefault(), handleSendMessage())}
                        className="flex-1 min-h-[60px] max-h-[120px] resize-none border-gray-300 focus:border-blue-500"
                      />
                      <Button 
                        onClick={handleSendMessage} 
                        disabled={!inputMessage.trim() || isProcessing}
                        className="px-6 bg-gradient-to-r from-blue-600 to-blue-700 hover:from-blue-700 hover:to-blue-800"
                      >
                        <Send className="h-4 w-4" />
                      </Button>
                    </div>
                  )}

                  {activeTab === 'photo' && (
                    <div className="space-y-4">
                      <div className="border-2 border-dashed border-blue-300 rounded-xl p-8 text-center bg-blue-50 hover:bg-blue-100 transition-colors">
                        <Camera className="h-12 w-12 mx-auto mb-4 text-blue-500" />
                        <h3 className="font-medium text-gray-900 mb-2">Upload Your Problem</h3>
                        <p className="text-sm text-gray-600 mb-4">Take a photo of any problem, diagram, or text you need help with</p>
                        <Input
                          type="file"
                          accept="image/*"
                          onChange={handlePhotoUpload}
                          className="hidden"
                          id="photo-upload"
                          disabled={isProcessing}
                        />
                        <Button asChild variant="outline" className="border-blue-300 text-blue-700 hover:bg-blue-100">
                          <label htmlFor="photo-upload" className="cursor-pointer">
                            {isProcessing ? 'Analyzing...' : 'Choose Photo'}
                          </label>
                        </Button>
                      </div>
                    </div>
                  )}

                  {activeTab === 'questions' && (
                    <div className="space-y-4">
                      <div className="text-center">
                        <Button 
                          onClick={handleGenerateQuestions} 
                          className="w-full bg-gradient-to-r from-purple-600 to-purple-700 hover:from-purple-700 hover:to-purple-800"
                          disabled={isProcessing}
                        >
                          <FileQuestion className="h-4 w-4 mr-2" />
                          {isProcessing ? 'Generating Questions...' : `Generate ${difficulty.charAt(0).toUpperCase() + difficulty.slice(1)} Questions`}
                        </Button>
                      </div>
                      <p className="text-sm text-gray-600 text-center">
                        🎯 I'll create personalized practice questions based on your selected subject, module, and difficulty level
                      </p>
                    </div>
                  )}
                </div>
              </CardContent>
            </Card>
          </div>
        </div>
      </div>
    </div>
  );
}