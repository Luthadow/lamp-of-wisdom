import React, { useState, useEffect, useMemo } from 'react';
import { useSearchParams } from 'react-router-dom';
import { Card, CardContent, CardHeader, CardTitle, CardDescription } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Badge } from '@/components/ui/badge';
import { Tabs, TabsList, TabsTrigger, TabsContent } from '@/components/ui/tabs';
import { Dialog, DialogContent, DialogHeader, DialogTitle, DialogDescription, DialogFooter } from '@/components/ui/dialog';
import {
  Users,
  Plus,
  UserPlus,
  Copy,
  Check,
  BrainCircuit,
  Mic,
  MicOff,
  Volume2,
  VolumeX,
  Send,
  ImageIcon,
  ThumbsUp,
  Sparkles,
  BookOpen,
  FileText,
  Search,
  Upload,
  Link as LinkIcon
} from 'lucide-react';
import { toast } from 'sonner';
import { useAuth } from '@/contexts/AuthContext';
import { useStudy, GroupStudyRoom } from '@/contexts/StudyContext';
import { EducationalAI } from '@/lib/aiTutor';

export default function GroupStudyHubView() {
  const { user } = useAuth();
  const [searchParams] = useSearchParams();

  const {
    groupRooms,
    groupMessages,
    groupMembers,
    groupMaterials,
    createGroupRoom,
    joinGroupRoom,
    sendGroupMessage,
    likeGroupMessage,
    inviteGroupMember,
    uploadGroupMaterial
  } = useStudy();

  const [activeGroupId, setActiveGroupId] = useState<string>('grp-1');
  const [activeTab, setActiveTab] = useState<'groups' | 'members' | 'materials'>('groups');
  const [groupSearchQuery, setGroupSearchQuery] = useState<string>('');

  // Audio / Mic controls
  const [isMicOn, setIsMicOn] = useState<boolean>(false);
  const [isAudioOn, setIsAudioOn] = useState<boolean>(true);

  // Copy feedback states
  const [isCopied, setIsCopied] = useState<boolean>(false);
  const [isLinkCopied, setIsLinkCopied] = useState<boolean>(false);

  // Modal dialog states
  const [isCreateModalOpen, setIsCreateModalOpen] = useState<boolean>(false);
  const [isJoinModalOpen, setIsJoinModalOpen] = useState<boolean>(false);
  const [isInviteModalOpen, setIsInviteModalOpen] = useState<boolean>(false);
  const [isQuizModalOpen, setIsQuizModalOpen] = useState<boolean>(false);
  const [isUploadModalOpen, setIsUploadModalOpen] = useState<boolean>(false);

  // Form states
  const [newGroupName, setNewGroupName] = useState('');
  const [newGroupSubject, setNewGroupSubject] = useState('Mathematics');
  const [newGroupTopic, setNewGroupTopic] = useState('');
  const [joinCode, setJoinCode] = useState('');
  const [inviteAccountCode, setInviteAccountCode] = useState('');
  const [uploadFileName, setUploadFileName] = useState('');
  const [inputMessage, setInputMessage] = useState('');

  // Interactive Quiz state
  const [quizScore, setQuizScore] = useState<number | null>(null);
  const [selectedAnswers, setSelectedAnswers] = useState<Record<number, number>>({});

  // Registered classmates directory
  const registeredClassmates = [
    { name: 'Spho Mthembu', accountCode: 'LW-LRN-8A7B6C5D4E3F', grade: 'Grade 12 NSC' },
    { name: 'Akani Baloyi', accountCode: 'LW-LRN-3E2D1C0B9A8F', grade: 'Grade 12 IEB' },
    { name: 'Thabo Ndlovu', accountCode: 'LW-LRN-7F6E5D4C3B2A', grade: 'Grade 11 CAPS' },
    { name: 'Lamp Demo Learner', accountCode: 'LW-LRN-9F8A2B4C1D6E', grade: 'Grade 12 NSC' }
  ];

  // Active group resolution
  const activeGroup: GroupStudyRoom = useMemo(() => {
    return groupRooms.find(g => g.id === activeGroupId) || groupRooms[0] || {
      id: 'grp-1',
      name: 'Mathematics Study Group',
      subject: 'Mathematics',
      topic: 'Calculus - Derivatives',
      phase: 'studying',
      code: 'MATH2024',
      membersCount: 3,
      status: 'Active',
      description: 'Collaborative Grade 12 NSC Mathematics problem solving.',
      createdBy: 'system'
    };
  }, [groupRooms, activeGroupId]);

  // Active group messages, members, materials
  const currentGroupMessages = useMemo(() => {
    return groupMessages.filter(m => m.groupId === activeGroup.id);
  }, [groupMessages, activeGroup.id]);

  const currentGroupMembers = useMemo(() => {
    return groupMembers.filter(m => m.groupId === activeGroup.id);
  }, [groupMembers, activeGroup.id]);

  const currentGroupMaterials = useMemo(() => {
    return groupMaterials.filter(m => m.groupId === activeGroup.id);
  }, [groupMaterials, activeGroup.id]);

  // Initialize EducationalAI engine
  const aiEngine = useMemo(() => {
    const engine = new EducationalAI();
    engine.setContext(activeGroup.subject, 'Grade 12 CAPS');
    return engine;
  }, [activeGroup.subject]);

  // Check URL query params for direct group joins
  useEffect(() => {
    const codeParam = searchParams.get('code') || searchParams.get('group');
    if (codeParam) {
      const matched = joinGroupRoom(codeParam);
      if (matched) {
        setActiveGroupId(matched.id);
        toast.success(`Accessed "${matched.name}" via share link (Code: ${matched.code})!`);
      }
    }
  }, [searchParams]);

  const filteredGroups = groupRooms.filter(g => {
    const q = groupSearchQuery.trim().toLowerCase();
    if (!q) return true;
    return (
      g.name.toLowerCase().includes(q) ||
      g.subject.toLowerCase().includes(q) ||
      g.topic.toLowerCase().includes(q) ||
      g.code.toLowerCase().includes(q)
    );
  });

  const handleCopyCode = () => {
    navigator.clipboard.writeText(activeGroup.code);
    setIsCopied(true);
    toast.success(`Share code ${activeGroup.code} copied to clipboard!`);
    setTimeout(() => setIsCopied(false), 2000);
  };

  const handleCopyGroupLink = () => {
    const shareableUrl = `${window.location.origin}/group-study?code=${activeGroup.code}`;
    navigator.clipboard.writeText(shareableUrl);
    setIsLinkCopied(true);
    toast.success(`Direct group invite URL copied: ${shareableUrl}`);
    setTimeout(() => setIsLinkCopied(false), 2000);
  };

  const handleSendMessage = () => {
    if (!inputMessage.trim()) return;

    const currentText = inputMessage;
    sendGroupMessage(activeGroup.id, currentText, 'student');
    setInputMessage('');

    // Trigger live AI Tutor response using EducationalAI
    setTimeout(() => {
      const aiReplyText = aiEngine.generateResponse(currentText);
      sendGroupMessage(activeGroup.id, aiReplyText, 'ai_tutor');
    }, 1000);
  };

  const handleCreateGroup = () => {
    if (!newGroupName.trim() || !newGroupTopic.trim()) {
      toast.error('Please enter a group name and study topic.');
      return;
    }

    const created = createGroupRoom(newGroupName, newGroupSubject, newGroupTopic);
    setActiveGroupId(created.id);
    setIsCreateModalOpen(false);
    setNewGroupName('');
    setNewGroupTopic('');
    toast.success(`Study Group "${created.name}" created successfully! Share Code: ${created.code}`);
  };

  const handleJoinGroup = () => {
    if (!joinCode.trim()) {
      toast.error('Please enter a valid group share code.');
      return;
    }

    const matched = joinGroupRoom(joinCode);
    if (matched) {
      setActiveGroupId(matched.id);
      toast.success(`Successfully joined "${matched.name}"!`);
    } else {
      toast.error(`Invalid group code: ${joinCode.toUpperCase()}`);
    }

    setIsJoinModalOpen(false);
    setJoinCode('');
  };

  const handleInviteClassmate = (customCode?: string) => {
    const codeToUse = customCode || inviteAccountCode;
    if (!codeToUse.trim()) {
      toast.error('Please enter a unique Learner Account Code (e.g. LW-LRN-8A7B6C5D4E3F).');
      return;
    }

    const matchedPeer = registeredClassmates.find(c => c.accountCode.toLowerCase() === codeToUse.trim().toLowerCase());
    const invitedName = matchedPeer ? matchedPeer.name : `Learner (${codeToUse.trim().toUpperCase()})`;

    inviteGroupMember(activeGroup.id, codeToUse, invitedName);
    sendGroupMessage(activeGroup.id, `📢 ${user?.name || 'Lamp Student'} invited ${invitedName} [${codeToUse.toUpperCase()}] to the study group!`, 'system');

    setIsInviteModalOpen(false);
    setInviteAccountCode('');
    toast.success(`Invitation dispatched to ${invitedName} [${codeToUse.toUpperCase()}]!`);
  };

  const handleUploadMaterial = () => {
    if (!uploadFileName.trim()) {
      toast.error('Please enter a file name to upload.');
      return;
    }

    uploadGroupMaterial(activeGroup.id, uploadFileName, '1.5 MB');
    sendGroupMessage(activeGroup.id, `📎 Uploaded new study material: ${uploadFileName}`, 'system');

    setIsUploadModalOpen(false);
    setUploadFileName('');
    toast.success(`Material "${uploadFileName}" uploaded to group storage!`);
  };

  const sampleQuizQuestions = [
    {
      question: `For f(x) = 3x² - 5x + 2, what is f'(x)?`,
      options: ['6x - 5', '3x - 5', '6x + 2', '6x² - 5'],
      answerIndex: 0
    },
    {
      question: `Find the derivative of f(x) = x³ with respect to x.`,
      options: ['3x', '3x²', 'x²', '2x³'],
      answerIndex: 1
    },
    {
      question: `What is the derivative of a constant value c?`,
      options: ['1', 'c', '0', 'undefined'],
      answerIndex: 2
    }
  ];

  const handleGradeQuiz = () => {
    let score = 0;
    sampleQuizQuestions.forEach((q, idx) => {
      if (selectedAnswers[idx] === q.answerIndex) {
        score++;
      }
    });
    setQuizScore(score);
    toast.success(`Quiz completed! You scored ${score} / ${sampleQuizQuestions.length}`);
  };

  return (
    <div className="space-y-6 text-[#11152B] font-sans">
      {/* Page Header */}
      <div className="flex flex-col sm:flex-row items-start sm:items-center justify-between gap-4 border-b pb-4 border-slate-200">
        <div className="flex items-center gap-3">
          <div className="p-2.5 bg-[#44208C] text-white rounded-xl shadow-md">
            <Users className="h-6 w-6" />
          </div>
          <div>
            <div className="flex items-center gap-2">
              <h1 className="text-2xl font-extrabold text-[#11152B]">Group Study Hub</h1>
              <Badge variant="secondary" className="bg-purple-100 text-[#44208C] font-bold text-xs">
                {activeGroup.membersCount} members
              </Badge>
            </div>
            <p className="text-xs text-slate-500 mt-0.5">
              Multi-learner collaborative peer study, unique account invites & integrated AI Tutor assistance
            </p>
          </div>
        </div>

        {/* Share & Invite Action Bar */}
        <div className="flex flex-wrap items-center gap-2">
          <Button
            size="sm"
            onClick={() => setIsInviteModalOpen(true)}
            className="bg-[#11152B] hover:bg-[#1C2242] text-white font-bold text-xs flex items-center gap-1.5 px-3 py-1.5 shadow-xs"
          >
            <UserPlus className="h-3.5 w-3.5 text-[#C9A34E]" />
            Invite Classmate
          </Button>

          <Badge className="bg-slate-100 text-slate-800 border border-slate-300 font-mono text-xs px-3 py-1.5 flex items-center gap-2">
            <span>{activeGroup.code}</span>
            <button onClick={handleCopyCode} className="hover:text-[#44208C] transition-colors" title="Copy Group Code">
              {isCopied ? <Check className="h-3.5 w-3.5 text-emerald-600" /> : <Copy className="h-3.5 w-3.5" />}
            </button>
          </Badge>

          <Button
            variant="outline"
            size="sm"
            onClick={handleCopyGroupLink}
            className="text-xs border-slate-300 text-slate-700 hover:bg-slate-50 flex items-center gap-1.5"
          >
            <LinkIcon className="h-3.5 w-3.5 text-[#44208C]" />
            {isLinkCopied ? 'Link Copied!' : 'Copy Direct Link'}
          </Button>
        </div>
      </div>

      {/* Main Layout Grid */}
      <div className="grid grid-cols-1 lg:grid-cols-12 gap-6">

        {/* Left Column: Group Navigation, Search Bar & Member List */}
        <div className="lg:col-span-4 space-y-4">
          <Card className="bg-white shadow-sm border-slate-200">
            <CardHeader className="p-4 pb-2 space-y-3">
              <Tabs
                value={activeTab}
                onValueChange={(value) => {
                  if (value === 'groups' || value === 'members' || value === 'materials') {
                    setActiveTab(value);
                  }
                }}
                className="w-full"
              >
                <TabsList className="grid grid-cols-3 w-full bg-slate-100 p-1 rounded-lg">
                  <TabsTrigger value="groups" className="text-xs font-bold data-[state=active]:bg-white data-[state=active]:text-[#44208C]">
                    Groups ({groupRooms.length})
                  </TabsTrigger>
                  <TabsTrigger value="members" className="text-xs font-bold data-[state=active]:bg-white data-[state=active]:text-[#44208C]">
                    Members ({currentGroupMembers.length})
                  </TabsTrigger>
                  <TabsTrigger value="materials" className="text-xs font-bold data-[state=active]:bg-white data-[state=active]:text-[#44208C]">
                    Materials ({currentGroupMaterials.length})
                  </TabsTrigger>
                </TabsList>
              </Tabs>

              {activeTab === 'groups' && (
                <div className="relative pt-1">
                  <Search className="absolute left-2.5 top-3.5 h-3.5 w-3.5 text-slate-400" />
                  <Input
                    placeholder="Search groups, topics, or code (e.g. MATH2024)..."
                    value={groupSearchQuery}
                    onChange={e => setGroupSearchQuery(e.target.value)}
                    className="pl-8 text-xs bg-slate-50 border-slate-200 focus:bg-white"
                  />
                </div>
              )}
            </CardHeader>

            <CardContent className="p-4 space-y-3">
              <div className="grid grid-cols-2 gap-2">
                <Button
                  onClick={() => setIsCreateModalOpen(true)}
                  className="bg-[#11152B] hover:bg-[#1C2242] text-white font-bold text-xs flex items-center justify-center gap-1.5"
                >
                  <Plus className="h-4 w-4" /> Create Group
                </Button>
                <Button
                  variant="outline"
                  onClick={() => setIsJoinModalOpen(true)}
                  className="border-slate-300 text-slate-800 font-bold text-xs flex items-center justify-center gap-1.5 hover:bg-slate-50"
                >
                  <UserPlus className="h-4 w-4 text-[#44208C]" /> Join Code
                </Button>
              </div>

              {activeTab === 'groups' && (
                <div className="space-y-2.5 pt-2 max-h-[420px] overflow-y-auto">
                  {filteredGroups.length === 0 ? (
                    <div className="text-center py-6 border rounded-xl bg-slate-50 space-y-2 text-xs">
                      <p className="text-slate-500 font-medium">No matching study groups found.</p>
                      <Button
                        size="sm"
                        variant="outline"
                        onClick={() => {
                          setJoinCode(groupSearchQuery);
                          setIsJoinModalOpen(true);
                        }}
                        className="text-xs text-[#44208C] border-purple-300"
                      >
                        Join Code "{groupSearchQuery.toUpperCase()}"
                      </Button>
                    </div>
                  ) : (
                    filteredGroups.map(group => {
                      const isSelected = group.id === activeGroupId;
                      return (
                        <div
                          key={group.id}
                          onClick={() => setActiveGroupId(group.id)}
                          className={`p-3.5 rounded-xl border transition-all cursor-pointer ${
                            isSelected
                              ? 'border-2 border-[#44208C] bg-purple-50/40 shadow-xs'
                              : 'border-slate-200 bg-white hover:border-purple-200 hover:bg-slate-50/50'
                          }`}
                        >
                          <div className="flex items-center justify-between mb-1">
                            <h3 className="font-extrabold text-sm text-[#11152B]">{group.name}</h3>
                            <Badge className="bg-[#11152B] text-white text-[10px] font-bold px-2 py-0.5 rounded-full">
                              Active
                            </Badge>
                          </div>
                          <p className="text-xs text-slate-600 font-medium">
                            {group.subject} • {group.topic}
                          </p>
                          <p className="text-[11px] text-slate-400 mt-1 flex items-center justify-between">
                            <span>{group.membersCount} members</span>
                            <span className="font-mono text-purple-700 font-bold">{group.code}</span>
                          </p>
                        </div>
                      );
                    })
                  )}
                </div>
              )}

              {activeTab === 'members' && (
                <div className="space-y-2 pt-2">
                  <div className="flex items-center justify-between pb-2 border-b">
                    <span className="text-xs font-bold text-slate-700">Group Members ({currentGroupMembers.length})</span>
                    <Button
                      size="sm"
                      variant="ghost"
                      onClick={() => setIsInviteModalOpen(true)}
                      className="text-xs text-[#44208C] font-bold p-1 h-auto flex items-center gap-1"
                    >
                      <UserPlus className="h-3.5 w-3.5" /> + Invite
                    </Button>
                  </div>

                  {currentGroupMembers.map(mem => (
                    <div key={mem.id} className="p-2.5 rounded-lg border bg-slate-50 flex items-center justify-between text-xs">
                      <div className="flex items-center gap-2">
                        <div className="h-7 w-7 rounded-full bg-[#44208C] text-white font-bold text-xs flex items-center justify-center">
                          {mem.avatarInitials}
                        </div>
                        <div>
                          <div className="font-bold text-[#11152B]">{mem.name}</div>
                          <div className="text-[10px] text-slate-500 font-mono">{mem.accountCode} • {mem.role}</div>
                        </div>
                      </div>
                      <Badge
                        variant="outline"
                        className={`text-[10px] ${
                          mem.status === 'Online'
                            ? 'bg-emerald-50 text-emerald-700 border-emerald-300'
                            : 'bg-purple-50 text-purple-700 border-purple-300'
                        }`}
                      >
                        {mem.status}
                      </Badge>
                    </div>
                  ))}
                </div>
              )}

              {activeTab === 'materials' && (
                <div className="space-y-2 pt-2 text-xs">
                  <div className="flex items-center justify-between pb-2 border-b">
                    <span className="text-xs font-bold text-slate-700">Group Materials</span>
                    <Button
                      size="sm"
                      variant="ghost"
                      onClick={() => setIsUploadModalOpen(true)}
                      className="text-xs text-[#44208C] font-bold p-1 h-auto flex items-center gap-1"
                    >
                      <Upload className="h-3.5 w-3.5" /> + Upload
                    </Button>
                  </div>

                  {currentGroupMaterials.length === 0 ? (
                    <p className="text-slate-400 text-center py-4">No materials uploaded yet.</p>
                  ) : (
                    currentGroupMaterials.map(mat => (
                      <div key={mat.id} className="p-3 border rounded-lg bg-slate-50 space-y-1">
                        <div className="font-bold text-[#11152B] flex items-center gap-1.5">
                          <FileText className="h-4 w-4 text-[#44208C]" /> {mat.name}
                        </div>
                        <p className="text-[10px] text-slate-500">Shared by {mat.uploadedBy} • {mat.fileSize}</p>
                      </div>
                    ))
                  )}
                </div>
              )}
            </CardContent>
          </Card>
        </div>

        {/* Right Column: Active Group Workspace & Chat Feed */}
        <div className="lg:col-span-8 space-y-4">
          <Card className="bg-white shadow-sm border-slate-200 flex flex-col h-[640px]">
            <CardHeader className="p-4 border-b bg-slate-50 flex-row items-center justify-between space-y-0">
              <div>
                <CardTitle className="text-lg font-extrabold text-[#11152B] flex items-center gap-2">
                  <span>{activeGroup.name}</span>
                  <Badge variant="outline" className="text-[10px] font-mono border-purple-300 text-[#44208C]">
                    {activeGroup.code}
                  </Badge>
                </CardTitle>
                <CardDescription className="text-xs text-slate-500 mt-0.5">
                  {activeGroup.subject} • {activeGroup.topic} • Phase: <span className="font-semibold text-purple-700">{activeGroup.phase}</span>
                </CardDescription>
              </div>

              <div className="flex items-center gap-2">
                <Button
                  size="sm"
                  onClick={() => setIsQuizModalOpen(true)}
                  className="bg-[#8C4BE8] hover:bg-[#7A3BD5] text-white font-bold text-xs flex items-center gap-1.5 px-3 py-1.5 shadow-xs"
                >
                  <BrainCircuit className="h-4 w-4" /> Generate Quiz
                </Button>

                <Button
                  variant="outline"
                  size="icon"
                  onClick={() => setIsMicOn(!isMicOn)}
                  className={`h-8 w-8 rounded-lg ${isMicOn ? 'bg-red-50 border-red-300 text-red-600' : 'border-slate-300 text-slate-700 hover:bg-slate-100'}`}
                  title={isMicOn ? 'Mute Microphone' : 'Unmute Microphone'}
                >
                  {isMicOn ? <MicOff className="h-4 w-4" /> : <Mic className="h-4 w-4" />}
                </Button>

                <Button
                  variant="outline"
                  size="icon"
                  onClick={() => setIsAudioOn(!isAudioOn)}
                  className={`h-8 w-8 rounded-lg ${!isAudioOn ? 'bg-amber-50 border-amber-300 text-amber-600' : 'border-slate-300 text-slate-700 hover:bg-slate-100'}`}
                  title={isAudioOn ? 'Mute Session Audio' : 'Enable Session Audio'}
                >
                  {isAudioOn ? <Volume2 className="h-4 w-4" /> : <VolumeX className="h-4 w-4" />}
                </Button>
              </div>
            </CardHeader>

            {/* Chat Messages Feed */}
            <CardContent className="p-4 flex-1 overflow-y-auto space-y-4 bg-slate-50/50">
              <div className="p-4 bg-blue-50/80 border border-blue-200 rounded-xl text-xs text-blue-900 leading-relaxed font-medium flex items-center justify-between">
                <div>
                  Welcome to <span className="font-bold">{activeGroup.name}</span>! Focus topic: <span className="font-bold">{activeGroup.topic}</span>.
                </div>
                <Button
                  size="sm"
                  variant="ghost"
                  onClick={() => setIsInviteModalOpen(true)}
                  className="text-xs text-[#44208C] font-bold hover:bg-blue-100/50 flex items-center gap-1 shrink-0"
                >
                  <UserPlus className="h-3.5 w-3.5" /> + Invite Classmate
                </Button>
              </div>

              {currentGroupMessages.map(msg => {
                const isAI = msg.senderRole === 'ai_tutor';
                const isSys = msg.senderRole === 'system';

                if (isSys) {
                  return (
                    <div key={msg.id} className="p-2.5 bg-amber-50/90 border border-amber-200 rounded-lg text-xs font-semibold text-amber-900 text-center my-2 shadow-2xs">
                      {msg.content}
                    </div>
                  );
                }

                return (
                  <div key={msg.id} className="space-y-1">
                    <div className="flex items-center gap-2 text-[11px] text-slate-500 font-medium">
                      <span className={`font-bold ${isAI ? 'text-[#8C4BE8]' : 'text-slate-800'}`}>
                        {msg.senderName}
                      </span>
                      <span>•</span>
                      <span>{msg.timestamp}</span>
                    </div>

                    <div className={`p-3.5 rounded-xl text-xs leading-relaxed ${
                      isAI
                        ? 'bg-[#F5EEFF] border border-purple-200 text-[#2B1B4D] font-medium shadow-2xs'
                        : 'bg-white border border-slate-200 text-slate-800 shadow-2xs'
                    }`}>
                      {msg.content}
                    </div>

                    <div className="flex items-center gap-2 pt-0.5 pl-1">
                      <button
                        onClick={() => likeGroupMessage(msg.id)}
                        className={`text-[11px] font-bold flex items-center gap-1 px-2 py-0.5 rounded-full border transition-colors ${
                          msg.likedByMe
                            ? 'bg-amber-100 border-amber-300 text-amber-900'
                            : 'bg-white border-slate-200 text-slate-600 hover:bg-slate-100'
                        }`}
                      >
                        <ThumbsUp className="h-3 w-3 text-amber-600" />
                        <span>{msg.likes}</span>
                      </button>
                    </div>
                  </div>
                );
              })}
            </CardContent>

            <div className="p-3 border-t bg-white flex items-center gap-2">
              <Button
                variant="ghost"
                size="icon"
                onClick={() => setIsUploadModalOpen(true)}
                className="text-slate-500 hover:text-slate-800 shrink-0"
              >
                <ImageIcon className="h-5 w-5" />
              </Button>
              <Input
                placeholder="Type your message..."
                value={inputMessage}
                onChange={e => setInputMessage(e.target.value)}
                onKeyDown={e => e.key === 'Enter' && handleSendMessage()}
                className="text-xs bg-slate-50 border-slate-200 focus:bg-white"
              />
              <Button
                onClick={handleSendMessage}
                className="bg-[#8C4BE8] hover:bg-[#7A3BD5] text-white rounded-full h-9 w-9 p-0 shrink-0 flex items-center justify-center shadow-sm"
              >
                <Send className="h-4 w-4" />
              </Button>
            </div>
          </Card>
        </div>
      </div>

      {/* Modal: Create Group */}
      <Dialog open={isCreateModalOpen} onOpenChange={setIsCreateModalOpen}>
        <DialogContent className="sm:max-w-md bg-white p-6 font-sans">
          <DialogHeader>
            <DialogTitle className="text-lg font-bold text-[#11152B] flex items-center gap-2">
              <Plus className="h-5 w-5 text-[#44208C]" /> Create Study Group
            </DialogTitle>
            <DialogDescription className="text-xs text-slate-500">
              Form a new collaborative study group for peer learning.
            </DialogDescription>
          </DialogHeader>

          <div className="space-y-3 pt-2 text-xs">
            <div>
              <label className="font-bold text-slate-700 block mb-1">Group Name</label>
              <Input
                placeholder="e.g. Mathematics Prelim Squad"
                value={newGroupName}
                onChange={e => setNewGroupName(e.target.value)}
                className="text-xs"
              />
            </div>
            <div>
              <label className="font-bold text-slate-700 block mb-1">Subject</label>
              <select
                value={newGroupSubject}
                onChange={e => setNewGroupSubject(e.target.value)}
                className="w-full text-xs p-2 border rounded-md bg-white border-slate-200 font-medium"
              >
                <option value="Mathematics">Mathematics</option>
                <option value="Physical Sciences">Physical Sciences</option>
                <option value="Life Sciences">Life Sciences</option>
                <option value="Accounting">Accounting</option>
                <option value="English Home Language">English Home Language</option>
              </select>
            </div>
            <div>
              <label className="font-bold text-slate-700 block mb-1">Study Topic</label>
              <Input
                placeholder="e.g. Calculus Derivatives"
                value={newGroupTopic}
                onChange={e => setNewGroupTopic(e.target.value)}
                className="text-xs"
              />
            </div>
          </div>

          <DialogFooter className="pt-4">
            <Button variant="outline" size="sm" onClick={() => setIsCreateModalOpen(false)} className="text-xs">
              Cancel
            </Button>
            <Button size="sm" onClick={handleCreateGroup} className="bg-[#44208C] text-white text-xs font-bold">
              Create Group
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      {/* Modal: Join Group */}
      <Dialog open={isJoinModalOpen} onOpenChange={setIsJoinModalOpen}>
        <DialogContent className="sm:max-w-md bg-white p-6 font-sans">
          <DialogHeader>
            <DialogTitle className="text-lg font-bold text-[#11152B] flex items-center gap-2">
              <UserPlus className="h-5 w-5 text-[#44208C]" /> Join Group by Code
            </DialogTitle>
            <DialogDescription className="text-xs text-slate-500">
              Enter an 8-character group share code (e.g. MATH2024).
            </DialogDescription>
          </DialogHeader>

          <div className="space-y-3 pt-2 text-xs">
            <Input
              placeholder="e.g. MATH2024"
              value={joinCode}
              onChange={e => setJoinCode(e.target.value)}
              className="text-xs font-mono font-bold tracking-wide uppercase"
            />
          </div>

          <DialogFooter className="pt-4">
            <Button variant="outline" size="sm" onClick={() => setIsJoinModalOpen(false)} className="text-xs">
              Cancel
            </Button>
            <Button size="sm" onClick={handleJoinGroup} className="bg-[#44208C] text-white text-xs font-bold">
              Join Room
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      {/* Modal: Invite Classmate */}
      <Dialog open={isInviteModalOpen} onOpenChange={setIsInviteModalOpen}>
        <DialogContent className="sm:max-w-md bg-white p-6 font-sans">
          <DialogHeader>
            <DialogTitle className="text-lg font-bold text-[#11152B] flex items-center gap-2">
              <UserPlus className="h-5 w-5 text-[#44208C]" /> Invite Classmate
            </DialogTitle>
            <DialogDescription className="text-xs text-slate-500">
              Invite peers using their unique Learner Account Code (e.g. LW-LRN-8A7B6C5D4E3F).
            </DialogDescription>
          </DialogHeader>

          <div className="space-y-4 pt-2 text-xs">
            <div>
              <label className="font-bold text-slate-700 block mb-1">Enter Learner Account Code / ID</label>
              <div className="flex gap-2">
                <Input
                  placeholder="e.g. LW-LRN-8A7B6C5D4E3F"
                  value={inviteAccountCode}
                  onChange={e => setInviteAccountCode(e.target.value)}
                  className="text-xs font-mono font-bold uppercase flex-1"
                />
                <Button onClick={() => handleInviteClassmate()} className="bg-[#44208C] text-white font-bold text-xs shrink-0">
                  Send Invite
                </Button>
              </div>
            </div>

            <div className="space-y-2 pt-2 border-t">
              <label className="font-bold text-slate-700 block text-[11px] uppercase">Registered Peers Directory</label>
              <div className="space-y-1.5">
                {registeredClassmates.map((peer, idx) => (
                  <div
                    key={idx}
                    onClick={() => handleInviteClassmate(peer.accountCode)}
                    className="p-2 border rounded-lg hover:bg-purple-50 cursor-pointer flex items-center justify-between text-xs"
                  >
                    <div>
                      <div className="font-bold text-[#11152B]">{peer.name}</div>
                      <div className="text-[10px] text-slate-500 font-mono">{peer.accountCode}</div>
                    </div>
                    <Badge variant="outline" className="text-[10px] text-[#44208C] border-purple-300">Invite</Badge>
                  </div>
                ))}
              </div>
            </div>
          </div>
        </DialogContent>
      </Dialog>

      {/* Modal: Upload Material */}
      <Dialog open={isUploadModalOpen} onOpenChange={setIsUploadModalOpen}>
        <DialogContent className="sm:max-w-md bg-white p-6 font-sans">
          <DialogHeader>
            <DialogTitle className="text-lg font-bold text-[#11152B] flex items-center gap-2">
              <Upload className="h-5 w-5 text-[#44208C]" /> Upload Study Material
            </DialogTitle>
          </DialogHeader>

          <div className="space-y-3 pt-2 text-xs">
            <label className="font-bold text-slate-700 block mb-1">Document Title / File Name</label>
            <Input
              placeholder="e.g. Derivatives Exam Solutions.pdf"
              value={uploadFileName}
              onChange={e => setUploadFileName(e.target.value)}
              className="text-xs"
            />
          </div>

          <DialogFooter className="pt-4">
            <Button variant="outline" size="sm" onClick={() => setIsUploadModalOpen(false)} className="text-xs">
              Cancel
            </Button>
            <Button size="sm" onClick={handleUploadMaterial} className="bg-[#44208C] text-white text-xs font-bold">
              Upload File
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      {/* Modal: Generate Quiz */}
      <Dialog open={isQuizModalOpen} onOpenChange={setIsQuizModalOpen}>
        <DialogContent className="sm:max-w-lg bg-white p-6 font-sans max-h-[85vh] overflow-y-auto">
          <DialogHeader>
            <DialogTitle className="text-lg font-bold text-[#11152B] flex items-center gap-2">
              <BrainCircuit className="h-5 w-5 text-[#8C4BE8]" /> Practice Quiz: {activeGroup.topic}
            </DialogTitle>
            <DialogDescription className="text-xs text-slate-500">
              AI-generated CAPS practice questions for {activeGroup.subject}.
            </DialogDescription>
          </DialogHeader>

          <div className="space-y-4 pt-2 text-xs">
            {sampleQuizQuestions.map((q, qIdx) => (
              <div key={qIdx} className="p-3 border rounded-xl bg-slate-50 space-y-2">
                <div className="font-bold text-[#11152B]">Q{qIdx + 1}: {q.question}</div>
                <div className="space-y-1 pl-2">
                  {q.options.map((opt, oIdx) => (
                    <label key={oIdx} className="flex items-center gap-2 cursor-pointer font-medium text-slate-700">
                      <input
                        type="radio"
                        name={`q-${qIdx}`}
                        checked={selectedAnswers[qIdx] === oIdx}
                        onChange={() => setSelectedAnswers(prev => ({ ...prev, [qIdx]: oIdx }))}
                        className="accent-[#44208C]"
                      />
                      <span>{opt}</span>
                    </label>
                  ))}
                </div>
              </div>
            ))}

            {quizScore !== null && (
              <div className="p-3 border rounded-xl bg-purple-50 text-center font-bold text-sm text-[#44208C]">
                Score: {quizScore} / {sampleQuizQuestions.length} ({Math.round((quizScore / sampleQuizQuestions.length) * 100)}%)
              </div>
            )}
          </div>

          <DialogFooter className="pt-4">
            <Button variant="outline" size="sm" onClick={() => setIsQuizModalOpen(false)} className="text-xs">
              Close
            </Button>
            <Button size="sm" onClick={handleGradeQuiz} className="bg-[#8C4BE8] text-white text-xs font-bold">
              Grade Answers
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>
    </div>
  );
}
