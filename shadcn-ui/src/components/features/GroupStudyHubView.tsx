import React, { useState, useEffect } from 'react';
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
  Share2,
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
  Mail,
  ShieldCheck,
  UserCheck,
  Link as LinkIcon
} from 'lucide-react';
import { toast } from 'sonner';
import { useAuth } from '@/contexts/AuthContext';

interface StudyGroup {
  id: string;
  name: string;
  subject: string;
  topic: string;
  phase: string;
  code: string;
  membersCount: number;
  status: 'Active' | 'Scheduled' | 'Archived';
  description: string;
}

interface ChatMessage {
  id: string;
  senderName: string;
  senderRole: 'student' | 'ai_tutor' | 'educator' | 'system';
  timestamp: string;
  content: string;
  likes: number;
  likedByMe?: boolean;
}

interface GroupMember {
  id: string;
  name: string;
  accountCode: string;
  role: string;
  status: 'Online' | 'Active' | 'Invited';
  avatarInitials: string;
}

export default function GroupStudyHubView() {
  const { user } = useAuth();
  const [searchParams] = useSearchParams();

  // Initial pre-seeded study groups matching the mockup
  const [groups, setGroups] = useState<StudyGroup[]>([
    {
      id: 'grp-1',
      name: 'Mathematics Study Group',
      subject: 'Mathematics',
      topic: 'Calculus - Derivatives',
      phase: 'studying',
      code: 'MATH2024',
      membersCount: 3,
      status: 'Active',
      description: 'Collaborative Grade 12 NSC Mathematics problem solving and derivatives practice.'
    },
    {
      id: 'grp-2',
      name: 'Physical Sciences Circle',
      subject: 'Physical Sciences',
      topic: "Newton's Laws of Motion",
      phase: 'reviewing',
      code: 'PHYS2024',
      membersCount: 5,
      status: 'Active',
      description: 'Grade 12 Physics exam preparation and vector mechanics calculations.'
    },
    {
      id: 'grp-3',
      name: 'Accounting Mastery Group',
      subject: 'Accounting',
      topic: 'Financial Statements Analysis',
      phase: 'practice',
      code: 'ACC2024',
      membersCount: 4,
      status: 'Active',
      description: 'Balance sheets, cash flow statements, and ledger reconciliations.'
    }
  ]);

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

  // Form states
  const [newGroupName, setNewGroupName] = useState('');
  const [newGroupSubject, setNewGroupSubject] = useState('Mathematics');
  const [newGroupTopic, setNewGroupTopic] = useState('');
  const [joinCode, setJoinCode] = useState('');

  // Learner invite state
  const [inviteAccountCode, setInviteAccountCode] = useState('');

  // Group Members state per active group
  const [members, setMembers] = useState<GroupMember[]>([
    {
      id: 'mem-1',
      name: 'Sarah M.',
      accountCode: 'LW-LRN-9F8A2B4C1D6E',
      role: 'Grade 12 Learner',
      status: 'Online',
      avatarInitials: 'S'
    },
    {
      id: 'mem-2',
      name: 'AI Tutor',
      accountCode: 'LW-SYS-AI-CO-PILOT',
      role: 'Lamp Automated Co-Pilot',
      status: 'Active',
      avatarInitials: 'AI'
    },
    {
      id: 'mem-3',
      name: user?.name || 'Lamp Student',
      accountCode: 'LW-LRN-7E6D5C4B3A21',
      role: 'Grade 12 Learner (You)',
      status: 'Active',
      avatarInitials: (user?.name?.charAt(0) || 'L').toUpperCase()
    }
  ]);

  // Sample registered classmates directory for account code resolution
  const registeredClassmates = [
    { name: 'Spho Mthembu', accountCode: 'LW-LRN-8A7B6C5D4E3F', grade: 'Grade 12 NSC' },
    { name: 'Akani Baloyi', accountCode: 'LW-LRN-3E2D1C0B9A8F', grade: 'Grade 12 IEB' },
    { name: 'Thabo Ndlovu', accountCode: 'LW-LRN-7F6E5D4C3B2A', grade: 'Grade 11 CAPS' },
    { name: 'Lamp Demo Learner', accountCode: 'LW-LRN-9F8A2B4C1D6E', grade: 'Grade 12 NSC' }
  ];

  // Active chat messages
  const [messages, setMessages] = useState<ChatMessage[]>([
    {
      id: 'msg-1',
      senderName: 'Sarah M.',
      senderRole: 'student',
      timestamp: '9:14:01 PM',
      content: "Hi everyone! I'm excited to learn derivatives together 🚀",
      likes: 2,
      likedByMe: true
    },
    {
      id: 'msg-2',
      senderName: 'AI Tutor',
      senderRole: 'ai_tutor',
      timestamp: '9:15:41 PM',
      content: 'Great! Let me explain derivatives step by step. A derivative represents the rate of change of a function with respect to a variable. For example, if f(x) = x², then its derivative f\'(x) = 2x using the power rule.',
      likes: 4
    }
  ]);

  const [inputMessage, setInputMessage] = useState('');

  // Check URL query parameters on load for direct invite links (?code=... or ?group=...)
  useEffect(() => {
    const codeParam = searchParams.get('code') || searchParams.get('group');
    if (codeParam) {
      const matched = groups.find(g => g.code.toLowerCase() === codeParam.trim().toLowerCase());
      if (matched) {
        setActiveGroupId(matched.id);
        toast.success(`Accessed "${matched.name}" via share link (Code: ${matched.code})!`);
      } else {
        toast.info(`Joining study session for share code ${codeParam.toUpperCase()}...`);
      }
    }
  }, [searchParams]);

  const activeGroup = groups.find(g => g.id === activeGroupId) || groups[0];

  // Filter groups by search query
  const filteredGroups = groups.filter(g => {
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

    const userMsg: ChatMessage = {
      id: `msg-${Date.now()}`,
      senderName: user?.name || 'Lamp Student',
      senderRole: 'student',
      timestamp: new Date().toLocaleTimeString([], { hour: '2-digit', minute: '2-digit', second: '2-digit' }),
      content: inputMessage,
      likes: 0
    };

    setMessages(prev => [...prev, userMsg]);
    const currentText = inputMessage;
    setInputMessage('');

    // Trigger AI Tutor automated assistance
    setTimeout(() => {
      const aiReply: ChatMessage = {
        id: `msg-ai-${Date.now()}`,
        senderName: 'AI Tutor',
        senderRole: 'ai_tutor',
        timestamp: new Date().toLocaleTimeString([], { hour: '2-digit', minute: '2-digit', second: '2-digit' }),
        content: `Excellent point on "${currentText.slice(0, 30)}..."! In CAPS ${activeGroup.subject}, mastering this concept involves applying first principles: f'(x) = lim(h→0) [f(x+h) - f(x)] / h. Shall we generate a practice quiz on this?`,
        likes: 1
      };
      setMessages(prev => [...prev, aiReply]);
    }, 1200);
  };

  const handleLikeMessage = (id: string) => {
    setMessages(prev =>
      prev.map(m => {
        if (m.id === id) {
          return {
            ...m,
            likes: m.likedByMe ? m.likes - 1 : m.likes + 1,
            likedByMe: !m.likedByMe
          };
        }
        return m;
      })
    );
  };

  const handleCreateGroup = () => {
    if (!newGroupName.trim() || !newGroupTopic.trim()) {
      toast.error('Please enter a group name and study topic.');
      return;
    }

    const created: StudyGroup = {
      id: `grp-${Date.now()}`,
      name: newGroupName,
      subject: newGroupSubject,
      topic: newGroupTopic,
      phase: 'studying',
      code: `${newGroupSubject.slice(0, 4).toUpperCase()}${Math.floor(1000 + Math.random() * 9000)}`,
      membersCount: 1,
      status: 'Active',
      description: `New study group for ${newGroupSubject} on ${newGroupTopic}.`
    };

    setGroups(prev => [created, ...prev]);
    setActiveGroupId(created.id);
    setIsCreateModalOpen(false);
    setNewGroupName('');
    setNewGroupTopic('');
    toast.success(`Study Group "${created.name}" created successfully! Share Code: ${created.code}`);
  };

  const handleJoinGroup = () => {
    if (!joinCode.trim()) {
      toast.error('Please enter a valid 8-character group share code.');
      return;
    }

    const matched = groups.find(g => g.code.toLowerCase() === joinCode.trim().toLowerCase());
    if (matched) {
      setActiveGroupId(matched.id);
      toast.success(`Successfully joined "${matched.name}"!`);
    } else {
      toast.success(`Connected to group session for code ${joinCode.toUpperCase()}!`);
    }

    setIsJoinModalOpen(false);
    setJoinCode('');
  };

  // Invite classmate by unique learner account code
  const handleInviteClassmate = (customCode?: string) => {
    const codeToUse = customCode || inviteAccountCode;
    if (!codeToUse.trim()) {
      toast.error('Please enter a unique Learner Account Code (e.g. LW-LRN-8A7B6C5D4E3F).');
      return;
    }

    const matchedPeer = registeredClassmates.find(c => c.accountCode.toLowerCase() === codeToUse.trim().toLowerCase());
    const invitedName = matchedPeer ? matchedPeer.name : `Learner (${codeToUse.trim().toUpperCase()})`;

    // Add to group member list
    const newMember: GroupMember = {
      id: `mem-${Date.now()}`,
      name: invitedName,
      accountCode: codeToUse.trim().toUpperCase(),
      role: matchedPeer ? matchedPeer.grade : 'Invited Classmate',
      status: 'Invited',
      avatarInitials: invitedName.charAt(0).toUpperCase()
    };

    setMembers(prev => [...prev, newMember]);

    // Update group member count
    setGroups(prev => prev.map(g => g.id === activeGroupId ? { ...g, membersCount: g.membersCount + 1 } : g));

    // Post system invitation message to group chat feed
    const inviteSysMsg: ChatMessage = {
      id: `sys-inv-${Date.now()}`,
      senderName: 'System Notice',
      senderRole: 'system',
      timestamp: new Date().toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' }),
      content: `📢 ${user?.name || 'Lamp Student'} invited ${invitedName} [${codeToUse.toUpperCase()}] to the study group!`,
      likes: 0
    };

    setMessages(prev => [...prev, inviteSysMsg]);
    setIsInviteModalOpen(false);
    setInviteAccountCode('');
    toast.success(`Invitation successfully dispatched to ${invitedName} [${codeToUse.toUpperCase()}]!`);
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
              <Tabs value={activeTab} onValueChange={(v) => setActiveTab(v as any)} className="w-full">
                <TabsList className="grid grid-cols-3 w-full bg-slate-100 p-1 rounded-lg">
                  <TabsTrigger value="groups" className="text-xs font-bold data-[state=active]:bg-white data-[state=active]:text-[#44208C]">
                    Groups
                  </TabsTrigger>
                  <TabsTrigger value="members" className="text-xs font-bold data-[state=active]:bg-white data-[state=active]:text-[#44208C]">
                    Members ({members.length})
                  </TabsTrigger>
                  <TabsTrigger value="materials" className="text-xs font-bold data-[state=active]:bg-white data-[state=active]:text-[#44208C]">
                    Materials
                  </TabsTrigger>
                </TabsList>
              </Tabs>

              {/* Group Study Search Bar */}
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
              {/* Primary Group Action Buttons */}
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

              {/* Tab Content: Filtered Groups List */}
              {activeTab === 'groups' && (
                <div className="space-y-2.5 pt-2 max-h-[420px] overflow-y-auto">
                  {filteredGroups.length === 0 ? (
                    <div className="text-center py-6 border rounded-xl bg-slate-50 space-y-2 text-xs">
                      <p className="text-slate-500 font-medium">No matching study groups found for "{groupSearchQuery}".</p>
                      <Button
                        size="sm"
                        variant="outline"
                        onClick={() => {
                          setJoinCode(groupSearchQuery);
                          setIsJoinModalOpen(true);
                        }}
                        className="text-xs text-[#44208C] border-purple-300"
                      >
                        Join Code "{groupSearchQuery.toUpperCase()}" Directly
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

              {/* Tab Content: Group Members List with Learner Account Codes */}
              {activeTab === 'members' && (
                <div className="space-y-2 pt-2">
                  <div className="flex items-center justify-between pb-2 border-b">
                    <span className="text-xs font-bold text-slate-700">Group Members ({members.length})</span>
                    <Button
                      size="sm"
                      variant="ghost"
                      onClick={() => setIsInviteModalOpen(true)}
                      className="text-xs text-[#44208C] font-bold p-1 h-auto flex items-center gap-1"
                    >
                      <UserPlus className="h-3.5 w-3.5" /> + Invite
                    </Button>
                  </div>

                  {members.map(mem => (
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
                        variant={mem.status === 'Online' || mem.status === 'Active' ? 'outline' : 'secondary'}
                        className={`text-[10px] ${
                          mem.status === 'Online'
                            ? 'bg-emerald-50 text-emerald-700 border-emerald-300'
                            : mem.status === 'Invited'
                            ? 'bg-amber-50 text-amber-700 border-amber-300'
                            : 'bg-purple-50 text-purple-700 border-purple-300'
                        }`}
                      >
                        {mem.status}
                      </Badge>
                    </div>
                  ))}
                </div>
              )}

              {/* Tab Content: Materials List */}
              {activeTab === 'materials' && (
                <div className="space-y-2 pt-2 text-xs">
                  <div className="p-3 border rounded-lg bg-slate-50 space-y-1">
                    <div className="font-bold text-[#11152B] flex items-center gap-1.5">
                      <FileText className="h-4 w-4 text-[#44208C]" /> Calculus Derivatives Notes.pdf
                    </div>
                    <p className="text-[10px] text-slate-500">Shared by Sarah M. • 1.2 MB</p>
                  </div>
                  <div className="p-3 border rounded-lg bg-slate-50 space-y-1">
                    <div className="font-bold text-[#11152B] flex items-center gap-1.5">
                      <BookOpen className="h-4 w-4 text-[#C9A34E]" /> Grade 12 NSC Prelim Paper 1.pdf
                    </div>
                    <p className="text-[10px] text-slate-500">CAPS Official Past Paper • 2.4 MB</p>
                  </div>
                </div>
              )}
            </CardContent>
          </Card>
        </div>

        {/* Right Column: Active Group Workspace & Chat Feed */}
        <div className="lg:col-span-8 space-y-4">
          <Card className="bg-white shadow-sm border-slate-200 flex flex-col h-[640px]">

            {/* Active Workspace Header */}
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

              {/* Workspace Action Buttons */}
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

            {/* Chat Messages Feed Area */}
            <CardContent className="p-4 flex-1 overflow-y-auto space-y-4 bg-slate-50/50">

              {/* Welcome Topic Banner */}
              <div className="p-4 bg-blue-50/80 border border-blue-200 rounded-xl text-xs text-blue-900 leading-relaxed font-medium flex items-center justify-between">
                <div>
                  Welcome to the <span className="font-bold">{activeGroup.name}</span>! Let's start with <span className="font-bold">{activeGroup.topic}</span>.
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

              {/* Rendered Messages */}
              {messages.map(msg => {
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

                    {/* Reactions */}
                    <div className="flex items-center gap-2 pt-0.5 pl-1">
                      <button
                        onClick={() => handleLikeMessage(msg.id)}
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

            {/* Message Input Footer */}
            <div className="p-3 border-t bg-white flex items-center gap-2">
              <Button variant="ghost" size="icon" className="text-slate-500 hover:text-slate-800 shrink-0">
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

      {/* Modal: Invite Classmate by Learner Account Code */}
      <Dialog open={isInviteModalOpen} onOpenChange={setIsInviteModalOpen}>
        <DialogContent className="sm:max-w-md bg-white p-6 font-sans">
          <DialogHeader>
            <DialogTitle className="text-lg font-bold text-[#11152B] flex items-center gap-2">
              <UserPlus className="h-5 w-5 text-[#44208C]" /> Invite Classmate
            </DialogTitle>
            <DialogDescription className="text-xs text-slate-500">
              Invite peers using their unique Learner Account Code (e.g. LW-LRN-8A7B6C5D4E3F) or registered email.
            </DialogDescription>
          </DialogHeader>

          <div className="space-y-4 pt-2 text-xs">
            <div>
              <label className="font-bold text-slate-700 block mb-1">
                Enter Learner Account Code / ID
              </label>
              <div className="flex gap-2">
                <Input
                  placeholder="e.g. LW-LRN-8A7B6C5D4E3F"
                  value={inviteAccountCode}
                  onChange={e => setInviteAccountCode(e.target.value)}
                  className="text-xs font-mono font-bold tracking-wide uppercase flex-1"
                />
                <Button onClick={() => handleInviteClassmate()} className="bg-[#44208C] text-white font-bold text-xs shrink-0">
                  Send Invite
                </Button>
              </div>
            </div>

            {/* Quick-Select Directory of Classmates */}
            <div className="space-y-2 pt-2 border-t">
              <label className="font-bold text-slate-700 block text-[11px] uppercase tracking-wider">
                Quick Invite Registered Peers
              </label>
              <div className="space-y-1.5 max-h-40 overflow-y-auto pr-1">
                {registeredClassmates.map((peer, idx) => (
                  <div
                    key={idx}
                    onClick={() => handleInviteClassmate(peer.accountCode)}
                    className="p-2 border rounded-lg bg-slate-50 hover:bg-purple-50 hover:border-purple-300 cursor-pointer transition-colors flex items-center justify-between"
                  >
                    <div>
                      <div className="font-bold text-[#11152B]">{peer.name}</div>
                      <div className="text-[10px] font-mono text-slate-500">{peer.accountCode} • {peer.grade}</div>
                    </div>
                    <Badge variant="outline" className="text-[10px] text-[#44208C] border-purple-300">
                      + Invite
                    </Badge>
                  </div>
                ))}
              </div>
            </div>
          </div>

          <DialogFooter className="pt-2">
            <Button variant="outline" size="sm" onClick={() => setIsInviteModalOpen(false)} className="text-xs">
              Close
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      {/* Modal: Create Group */}
      <Dialog open={isCreateModalOpen} onOpenChange={setIsCreateModalOpen}>
        <DialogContent className="sm:max-w-md bg-white p-6 font-sans">
          <DialogHeader>
            <DialogTitle className="text-lg font-bold text-[#11152B] flex items-center gap-2">
              <Users className="h-5 w-5 text-[#44208C]" /> Create New Study Group
            </DialogTitle>
            <DialogDescription className="text-xs text-slate-500">
              Set up a peer group session with an automated share code for your classmates.
            </DialogDescription>
          </DialogHeader>

          <div className="space-y-3 pt-2 text-xs">
            <div>
              <label className="font-bold text-slate-700 block mb-1">Group Title</label>
              <Input
                placeholder="e.g. Grade 12 Physical Sciences Prep"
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
              <label className="font-bold text-slate-700 block mb-1">Study Topic / Sub-Module</label>
              <Input
                placeholder="e.g. Organic Chemistry & Esters"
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
              Create Group Session
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      {/* Modal: Join Group */}
      <Dialog open={isJoinModalOpen} onOpenChange={setIsJoinModalOpen}>
        <DialogContent className="sm:max-w-md bg-white p-6 font-sans">
          <DialogHeader>
            <DialogTitle className="text-lg font-bold text-[#11152B] flex items-center gap-2">
              <UserPlus className="h-5 w-5 text-[#44208C]" /> Join Existing Group
            </DialogTitle>
            <DialogDescription className="text-xs text-slate-500">
              Enter the 8-character share code provided by your study leader or classmate.
            </DialogDescription>
          </DialogHeader>

          <div className="space-y-3 pt-2 text-xs">
            <div>
              <label className="font-bold text-slate-700 block mb-1">Group Share Code</label>
              <Input
                placeholder="e.g. MATH2024"
                value={joinCode}
                onChange={e => setJoinCode(e.target.value)}
                className="text-xs font-mono tracking-widest uppercase text-center text-sm font-bold"
              />
            </div>
          </div>

          <DialogFooter className="pt-4">
            <Button variant="outline" size="sm" onClick={() => setIsJoinModalOpen(false)} className="text-xs">
              Cancel
            </Button>
            <Button size="sm" onClick={handleJoinGroup} className="bg-[#44208C] text-white text-xs font-bold">
              Connect to Group
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      {/* Modal: Generate AI Group Quiz */}
      <Dialog open={isQuizModalOpen} onOpenChange={setIsQuizModalOpen}>
        <DialogContent className="sm:max-w-lg bg-white p-6 font-sans">
          <DialogHeader>
            <DialogTitle className="text-lg font-bold text-[#11152B] flex items-center gap-2">
              <Sparkles className="h-5 w-5 text-purple-600" /> Group Quiz: {activeGroup.topic}
            </DialogTitle>
            <DialogDescription className="text-xs text-slate-500">
              AI-generated group practice session for {activeGroup.subject}.
            </DialogDescription>
          </DialogHeader>

          <div className="space-y-4 pt-2 text-xs">
            <div className="p-3 bg-purple-50 border border-purple-200 rounded-lg">
              <div className="font-bold text-purple-900 mb-1">Question 1 of 3 (CAPS Standard)</div>
              <p className="text-slate-800 font-medium">
                Find the derivative of f(x) = 3x³ - 5x² + 2x - 7 with respect to x.
              </p>
            </div>

            <div className="space-y-2">
              <button
                onClick={() => {
                  toast.success('Correct answer! +15 Group Mastery Points');
                  setIsQuizModalOpen(false);
                }}
                className="w-full p-2.5 text-left border rounded-lg hover:bg-emerald-50 hover:border-emerald-300 font-medium transition-colors"
              >
                A) f'(x) = 9x² - 10x + 2
              </button>
              <button
                onClick={() => toast.error('Incorrect. Remember the power rule: d/dx(xⁿ) = n·xⁿ⁻¹')}
                className="w-full p-2.5 text-left border rounded-lg hover:bg-red-50 hover:border-red-300 font-medium transition-colors"
              >
                B) f'(x) = 3x² - 5x + 2
              </button>
              <button
                onClick={() => toast.error('Incorrect.')}
                className="w-full p-2.5 text-left border rounded-lg hover:bg-red-50 hover:border-red-300 font-medium transition-colors"
              >
                C) f'(x) = 9x³ - 10x² + 2
              </button>
            </div>
          </div>

          <DialogFooter className="pt-2">
            <Button variant="outline" size="sm" onClick={() => setIsQuizModalOpen(false)} className="text-xs">
              Close Quiz
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>
    </div>
  );
}
