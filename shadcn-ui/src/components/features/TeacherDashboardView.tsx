// Lamp of Wisdom™ — Dedicated Teacher Dashboard with Teacher Identity Code & Class Management

import React, { useState, useEffect } from 'react';
import { useSearchParams } from 'react-router-dom';
import { Card, CardContent, CardHeader, CardTitle, CardDescription } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Badge } from '@/components/ui/badge';
import { Avatar, AvatarFallback, AvatarImage } from '@/components/ui/avatar';
import { Input } from '@/components/ui/input';
import { Textarea } from '@/components/ui/textarea';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select';
import { Dialog, DialogContent, DialogHeader, DialogTitle, DialogDescription } from '@/components/ui/dialog';
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@/components/ui/tabs';
import { ShieldCheck, Copy, Share2, BookOpen, Users, FileText, CheckCircle2, Award, ArrowRight, Plus, Send, CheckSquare, Calendar, Megaphone } from 'lucide-react';
import { useAuth } from '@/contexts/AuthContext';
import { toast } from 'sonner';

interface ClassItem {
  id: string;
  name: string;
  grade: string;
  subject: string;
  learnerCount: number;
}

interface PublishedItem {
  id: string;
  type: 'lesson' | 'assignment' | 'announcement';
  title: string;
  className: string;
  content: string;
  date: string;
}

export default function TeacherDashboardView() {
  const { user } = useAuth();
  const [searchParams, setSearchParams] = useSearchParams();
  const requestedTab = searchParams.get('tab');
  const [teacherCode, setTeacherCode] = useState('LW-TCH-4C8B1E9F0A3D');
  const [isCopied, setIsCopied] = useState(false);

  const [activeTab, setActiveTab] = useState<'overview' | 'classes' | 'lessons' | 'assignments' | 'announcements'>(
    requestedTab === 'classes' || requestedTab === 'lessons' || requestedTab === 'assignments' || requestedTab === 'announcements'
      ? requestedTab
      : 'overview'
  );

  // Classes state
  const [classes, setClasses] = useState<ClassItem[]>([
    { id: 'c1', name: 'Mathematics P1 & P2 (Set A)', grade: 'Grade 12', subject: 'Mathematics', learnerCount: 38 },
    { id: 'c2', name: 'Core Mathematics (Class 10B)', grade: 'Grade 10', subject: 'Mathematics', learnerCount: 34 }
  ]);

  const [publishedItems, setPublishedItems] = useState<PublishedItem[]>([
    { id: 'p1', type: 'lesson', title: 'Calculus Derivatives & Chain Rule Masterclass', className: 'Mathematics P1 & P2 (Set A)', content: 'Covering fundamental limit rules and composite derivatives.', date: 'Today, 10:00 AM' },
    { id: 'p2', type: 'assignment', title: 'Calculus Optimization Problem Set 3', className: 'Mathematics P1 & P2 (Set A)', content: 'Solve optimization word problems regarding perimeter and area constraints.', date: 'Due Friday' }
  ]);

  // Modals state
  const [isClassModalOpen, setIsClassModalOpen] = useState(false);
  const [newClassName, setNewClassName] = useState('');
  const [newClassGrade, setNewClassGrade] = useState('Grade 12');
  const [newClassSubject, setNewClassSubject] = useState('Mathematics');

  const [isPublishModalOpen, setIsPublishModalOpen] = useState(false);
  const [publishType, setPublishType] = useState<'lesson' | 'assignment' | 'announcement'>('lesson');
  const [publishTitle, setPublishTitle] = useState('');
  const [publishContent, setPublishContent] = useState('');
  const [publishClassId, setPublishClassId] = useState('');

  useEffect(() => {
    if (user?.email) {
      const hash = user.email.split('').reduce((acc, char) => acc + char.charCodeAt(0), 0);
      setTeacherCode(`LW-TCH-${hash.toString(16).toUpperCase().padStart(12, '0')}`);
    }
  }, [user]);

  useEffect(() => {
    if (requestedTab === 'overview' || requestedTab === 'classes' || requestedTab === 'lessons' ||
        requestedTab === 'assignments' || requestedTab === 'announcements') {
      setActiveTab(requestedTab);
    }
  }, [requestedTab]);

  const handleCopyCode = async () => {
    try {
      await navigator.clipboard.writeText(teacherCode);
      setIsCopied(true);
      toast.success('Preview teacher code copied to clipboard.');
      setTimeout(() => setIsCopied(false), 2500);
    } catch (error) {
      console.error('Unable to copy the preview teacher code.', error);
      toast.error('Unable to copy the preview teacher code.');
    }
  };

  const handleCreateClass = () => {
    if (!newClassName.trim()) {
      toast.error('Please enter a class name.');
      return;
    }
    const newClass: ClassItem = {
      id: `c_${Date.now()}`,
      name: newClassName,
      grade: newClassGrade,
      subject: newClassSubject,
      learnerCount: 0
    };
    setClasses([...classes, newClass]);
    setIsClassModalOpen(false);
    setNewClassName('');
    toast.info(`Class added to this preview only; it has not been saved: ${newClassName}`);
  };

  const handlePublishItem = () => {
    if (!publishTitle.trim() || !publishContent.trim()) {
      toast.error('Please fill in title and content.');
      return;
    }
    const targetClass = classes.find(c => c.id === publishClassId);
    if (!targetClass) {
      toast.error('Select a class before creating a preview item.');
      return;
    }
    const newItem: PublishedItem = {
      id: `p_${Date.now()}`,
      type: publishType,
      title: publishTitle,
      className: targetClass.name,
      content: publishContent,
      date: 'Just now'
    };
    setPublishedItems([newItem, ...publishedItems]);
    setIsPublishModalOpen(false);
    setPublishTitle('');
    setPublishContent('');
    toast.info(`${publishType} added to this preview only; it was not delivered to learners.`);
  };

  return (
    <div className="space-y-6 text-[#11152B] font-sans">
      {/* Teacher Identity Banner */}
      <Card className="bg-gradient-to-r from-[#11152B] to-[#2B1359] text-white border-0 shadow-lg rounded-2xl overflow-hidden relative">
        <div className="absolute right-0 top-0 bottom-0 w-1/3 bg-[radial-gradient(circle_at_top_right,rgba(201,163,78,0.2),transparent_50%)] pointer-events-none" />
        <CardContent className="p-6 sm:p-8 flex flex-col md:flex-row items-start md:items-center justify-between gap-6 relative z-10">
          <div className="flex items-center gap-4 sm:gap-6">
            <Avatar className="h-20 w-20 sm:h-24 sm:w-24 border-4 border-[#C9A34E] shadow-md bg-white">
              <AvatarImage src={`https://api.dicebear.com/7.x/avataaars/svg?seed=${user?.name || 'Teacher'}`} />
              <AvatarFallback className="text-2xl font-bold bg-[#11152B] text-white">
                {user?.name?.substring(0, 2).toUpperCase() || 'LW'}
              </AvatarFallback>
            </Avatar>
            <div className="space-y-1.5">
              <div className="flex items-center gap-2">
                <Badge className="bg-amber-100 text-amber-900 font-extrabold text-xs">Preview data</Badge>
                <Badge variant="outline" className="border-slate-500 text-slate-200 text-xs">
                  Educator status unavailable
                </Badge>
              </div>
              <h1 className="text-2xl sm:text-3xl font-extrabold tracking-tight">
                Educator Portal • {user?.name || 'Teacher'}
              </h1>
              <p className="text-slate-300 text-xs sm:text-sm">
                Manage assigned classes, learner gradebooks, assessments, and school relationships.
              </p>
            </div>
          </div>

          {/* Teacher Identity Code Box */}
          <div className="bg-white/10 backdrop-blur-md p-4 rounded-xl border border-white/20 shadow-inner flex flex-col items-center sm:items-start gap-2 w-full md:w-auto">
            <span className="text-[11px] font-bold uppercase tracking-wider text-slate-300 flex items-center gap-1">
              <ShieldCheck className="h-3.5 w-3.5 text-[#C9A34E]" />
              Preview Teacher Code
            </span>
            <div className="flex items-center gap-2 bg-black/30 px-3 py-2 rounded-lg border border-white/10 w-full justify-between">
              <span className="font-mono font-extrabold text-sm sm:text-base text-amber-300 tracking-wider">
                {teacherCode}
              </span>
              <Button
                size="sm"
                variant="ghost"
                className="h-7 w-7 p-0 text-white hover:bg-white/20"
                onClick={handleCopyCode}
                title={isCopied ? 'Copied' : 'Copy preview code'}
                aria-label={isCopied ? 'Preview code copied' : 'Copy preview code'}
              >
                <Copy className="h-4 w-4" />
              </Button>
            </div>
            <span className="text-[10px] text-slate-300 italic">
              Teacher-to-school linking is not connected.
            </span>
          </div>
        </CardContent>
      </Card>

      {/* Quick Stats Grid */}
      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
        <Card className="bg-white border-slate-200 shadow-xs rounded-xl">
          <CardContent className="p-5 flex items-center justify-between">
            <div className="space-y-1">
              <p className="text-xs font-bold text-slate-500 uppercase">Assigned Classes</p>
              <p className="text-2xl font-extrabold text-[#44208C]">{classes.length} Classes</p>
              <p className="text-[11px] text-slate-600 font-semibold">Active Subject Rosters</p>
            </div>
            <div className="p-3 bg-purple-50 rounded-xl text-[#44208C]">
              <BookOpen className="h-6 w-6" />
            </div>
          </CardContent>
        </Card>

        <Card className="bg-white border-slate-200 shadow-xs rounded-xl">
          <CardContent className="p-5 flex items-center justify-between">
            <div className="space-y-1">
              <p className="text-xs font-bold text-slate-500 uppercase">Total Learners</p>
              <p className="text-2xl font-extrabold text-[#11152B]">
                {classes.reduce((acc, c) => acc + c.learnerCount, 0)} Learners
              </p>
              <p className="text-[11px] text-slate-500 font-semibold">Attendance data unavailable</p>
            </div>
            <div className="p-3 bg-blue-50 rounded-xl text-blue-700">
              <Users className="h-6 w-6" />
            </div>
          </CardContent>
        </Card>

        <Card className="bg-white border-slate-200 shadow-xs rounded-xl">
          <CardContent className="p-5 flex items-center justify-between">
            <div className="space-y-1">
              <p className="text-xs font-bold text-slate-500 uppercase">Pending Submissions</p>
              <p className="text-2xl font-extrabold text-amber-700">—</p>
              <p className="text-[11px] text-slate-600 font-semibold">Awaiting teacher grading</p>
            </div>
            <div className="p-3 bg-amber-50 rounded-xl text-amber-700">
              <FileText className="h-6 w-6" />
            </div>
          </CardContent>
        </Card>

        <Card className="bg-white border-slate-200 shadow-xs rounded-xl">
          <CardContent className="p-5 flex items-center justify-between">
            <div className="space-y-1">
              <p className="text-xs font-bold text-slate-500 uppercase">School Status</p>
              <p className="text-xl font-extrabold text-slate-600">{user?.school ? 'Unverified' : 'Not linked'}</p>
              <p className="text-[11px] text-slate-600 font-semibold">{user?.school || 'School affiliation unavailable'}</p>
            </div>
            <div className="p-3 bg-emerald-50 rounded-xl text-emerald-700">
              <ShieldCheck className="h-6 w-6" />
            </div>
          </CardContent>
        </Card>
      </div>

      <p className="rounded-lg border border-amber-200 bg-amber-50 p-3 text-xs text-amber-950" role="status">
        Preview data: classes and published items below are stored only in this page session. Nothing is persisted or delivered to learners.
      </p>

      {/* Teacher Action Tabs */}
      <Tabs
        value={activeTab}
        onValueChange={(value) => {
          if (value === 'overview' || value === 'classes' || value === 'lessons' || value === 'assignments' || value === 'announcements') {
            setActiveTab(value);
            setSearchParams(value === 'overview' ? {} : { tab: value }, { replace: true });
          }
        }}
        className="space-y-6"
      >
        <TabsList className="bg-slate-100 p-1 rounded-xl border border-slate-200 grid grid-cols-2 md:grid-cols-5 gap-2">
          <TabsTrigger value="overview" className="data-[state=active]:bg-[#44208C] data-[state=active]:text-white font-bold text-xs py-2.5">Overview</TabsTrigger>
          <TabsTrigger value="classes" className="data-[state=active]:bg-[#44208C] data-[state=active]:text-white font-bold text-xs py-2.5">Classes & Roster</TabsTrigger>
          <TabsTrigger value="lessons" className="data-[state=active]:bg-[#44208C] data-[state=active]:text-white font-bold text-xs py-2.5">Publish Lesson</TabsTrigger>
          <TabsTrigger value="assignments" className="data-[state=active]:bg-[#44208C] data-[state=active]:text-white font-bold text-xs py-2.5">Assign Homework</TabsTrigger>
          <TabsTrigger value="announcements" className="data-[state=active]:bg-[#44208C] data-[state=active]:text-white font-bold text-xs py-2.5">Announcements</TabsTrigger>
        </TabsList>

        <TabsContent value="overview" className="space-y-6">
          <Card className="bg-white border-slate-200 shadow-xs rounded-2xl">
            <CardHeader className="border-b border-slate-100 pb-4 flex flex-row items-center justify-between">
              <div>
                <CardTitle className="text-lg font-extrabold text-[#11152B]">My Classes & Teaching Roster</CardTitle>
                <CardDescription className="text-xs text-slate-500">Preview subject classes and learner rosters.</CardDescription>
              </div>
              <div className="flex gap-2">
                <Button size="sm" onClick={() => setIsClassModalOpen(true)} className="bg-[#44208C] hover:bg-[#33186B] text-white font-bold text-xs">
                  <Plus className="h-4 w-4 mr-1.5" /> Create New Class
                </Button>
                <Button size="sm" onClick={() => { setPublishType('lesson'); setIsPublishModalOpen(true); }} className="bg-[#C9A34E] hover:bg-[#b8923f] text-[#11152B] font-extrabold text-xs">
                  <Send className="h-4 w-4 mr-1.5" /> Publish to Learners
                </Button>
              </div>
            </CardHeader>
            <CardContent className="p-6 space-y-6">
              <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                {classes.map(c => (
                  <div key={c.id} className="p-4 bg-slate-50 rounded-xl border border-slate-200 flex items-center justify-between">
                    <div className="space-y-1">
                      <Badge className="bg-[#44208C] text-white text-[10px]">{c.grade}</Badge>
                      <h3 className="text-sm font-extrabold text-[#11152B]">{c.name}</h3>
                      <p className="text-xs text-slate-500">{c.learnerCount} Enrolled Learners • {c.subject}</p>
                    </div>
                    <Button
                      size="sm"
                      variant="outline"
                      onClick={() => {
                        setActiveTab('classes');
                        setSearchParams({ tab: 'classes' }, { replace: true });
                      }}
                      className="border-slate-300 text-slate-700 text-xs font-bold"
                    >
                      View Roster <ArrowRight className="ml-1.5 h-3.5 w-3.5" />
                    </Button>
                  </div>
                ))}
              </div>

              <div className="pt-4 border-t space-y-3">
                <h3 className="text-sm font-extrabold text-[#11152B]">Recently Published to Learners</h3>
                <div className="space-y-2">
                  {publishedItems.map(item => (
                    <div key={item.id} className="p-3 bg-purple-50/50 border border-purple-100 rounded-xl flex items-center justify-between text-xs">
                      <div>
                        <div className="flex items-center gap-2">
                          <Badge className="bg-[#44208C] text-white text-[9px] uppercase">{item.type}</Badge>
                          <span className="font-bold text-[#11152B]">{item.title}</span>
                        </div>
                        <p className="text-[11px] text-slate-500 mt-1">{item.className} • {item.date}</p>
                      </div>
                      <Badge variant="outline" className="text-[10px]">Preview only</Badge>
                    </div>
                  ))}
                </div>
              </div>
            </CardContent>
          </Card>
        </TabsContent>

        <TabsContent value="classes">
          <Card className="bg-white border-slate-200 shadow-xs rounded-2xl p-6 space-y-4">
            <div className="flex justify-between items-center">
              <div>
                <h3 className="text-base font-extrabold text-[#11152B]">Class Management & Student Rosters</h3>
                <p className="text-xs text-slate-500">Create classes and manage assigned students.</p>
              </div>
              <Button size="sm" onClick={() => setIsClassModalOpen(true)} className="bg-[#44208C] text-white text-xs font-bold">
                <Plus className="h-4 w-4 mr-1" /> Create Class
              </Button>
            </div>
            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              {classes.map(c => (
                <div key={c.id} className="p-4 border rounded-xl bg-slate-50 space-y-2">
                  <div className="flex justify-between">
                    <Badge className="bg-[#44208C] text-white text-[10px]">{c.grade}</Badge>
                    <span className="text-xs text-slate-500 font-semibold">{c.learnerCount} Learners</span>
                  </div>
                  <h4 className="font-bold text-sm text-[#11152B]">{c.name}</h4>
                  <p className="text-xs text-slate-600">Subject: {c.subject}</p>
                </div>
              ))}
            </div>
          </Card>
        </TabsContent>

        <TabsContent value="lessons">
          <Card className="bg-white border-slate-200 shadow-xs rounded-2xl p-6 space-y-4">
            <div>
              <h3 className="text-base font-extrabold text-[#11152B]">Publish Lesson to Learner Dashboards</h3>
              <p className="text-xs text-slate-500">Create a local preview; content is not saved or delivered to learners.</p>
            </div>
            <Button onClick={() => { setPublishType('lesson'); setIsPublishModalOpen(true); }} className="bg-[#44208C] text-white text-xs font-bold">
              <Send className="h-4 w-4 mr-1.5" /> Publish New Lesson
            </Button>
          </Card>
        </TabsContent>

        <TabsContent value="assignments">
          <Card className="bg-white border-slate-200 shadow-xs rounded-2xl p-6 space-y-4">
            <div>
              <h3 className="text-base font-extrabold text-[#11152B]">Assign Homework & Assignments</h3>
              <p className="text-xs text-slate-500">Assign task problem sets with due dates directly to learner task lists.</p>
            </div>
            <Button onClick={() => { setPublishType('assignment'); setIsPublishModalOpen(true); }} className="bg-[#44208C] text-white text-xs font-bold">
              <CheckSquare className="h-4 w-4 mr-1.5" /> Create & Assign Homework
            </Button>
          </Card>
        </TabsContent>

        <TabsContent value="announcements">
          <Card className="bg-white border-slate-200 shadow-xs rounded-2xl p-6 space-y-4">
            <div>
              <h3 className="text-base font-extrabold text-[#11152B]">Broadcast Class Announcements</h3>
              <p className="text-xs text-slate-500">Send urgent notices and reminders to class rosters.</p>
            </div>
            <Button onClick={() => { setPublishType('announcement'); setIsPublishModalOpen(true); }} className="bg-[#44208C] text-white text-xs font-bold">
              <Megaphone className="h-4 w-4 mr-1.5" /> Send Announcement
            </Button>
          </Card>
        </TabsContent>
      </Tabs>

      {/* Create Class Modal */}
      <Dialog open={isClassModalOpen} onOpenChange={setIsClassModalOpen}>
        <DialogContent className="max-w-md bg-white text-[#11152B]">
          <DialogHeader>
            <DialogTitle className="text-base font-extrabold">Create New Teaching Class</DialogTitle>
            <DialogDescription className="text-xs text-slate-600">Enter class name, grade, and subject.</DialogDescription>
          </DialogHeader>
          <div className="space-y-4 pt-2 text-xs">
            <div className="space-y-1">
              <label className="font-bold text-slate-700">Class Name</label>
              <Input value={newClassName} onChange={e => setNewClassName(e.target.value)} placeholder="e.g. Grade 12 Advanced Math" className="text-xs" />
            </div>
            <div className="space-y-1">
              <label className="font-bold text-slate-700">Grade</label>
              <Select value={newClassGrade} onValueChange={setNewClassGrade}>
                <SelectTrigger className="text-xs"><SelectValue /></SelectTrigger>
                <SelectContent>
                  <SelectItem value="Grade 10">Grade 10</SelectItem>
                  <SelectItem value="Grade 11">Grade 11</SelectItem>
                  <SelectItem value="Grade 12">Grade 12</SelectItem>
                </SelectContent>
              </Select>
            </div>
            <div className="space-y-1">
              <label className="font-bold text-slate-700">Subject</label>
              <Input value={newClassSubject} onChange={e => setNewClassSubject(e.target.value)} className="text-xs" />
            </div>
            <Button onClick={handleCreateClass} className="w-full bg-[#44208C] text-white text-xs font-bold py-2.5">
              Create Class Roster
            </Button>
          </div>
        </DialogContent>
      </Dialog>

      {/* Publish Modal */}
      <Dialog open={isPublishModalOpen} onOpenChange={setIsPublishModalOpen}>
        <DialogContent className="max-w-md bg-white text-[#11152B]">
          <DialogHeader>
            <DialogTitle className="text-base font-extrabold capitalize">Publish {publishType} to Learners</DialogTitle>
            <DialogDescription className="text-xs text-slate-600">This only appears in this page session; it is not delivered to learner accounts.</DialogDescription>
          </DialogHeader>
          <div className="space-y-4 pt-2 text-xs">
            <div className="space-y-1">
              <label className="font-bold text-slate-700">Target Class</label>
              <Select value={publishClassId} onValueChange={setPublishClassId}>
                <SelectTrigger className="text-xs"><SelectValue placeholder="Select target class" /></SelectTrigger>
                <SelectContent>
                  {classes.map(c => <SelectItem key={c.id} value={c.id}>{c.name}</SelectItem>)}
                </SelectContent>
              </Select>
            </div>
            <div className="space-y-1">
              <label className="font-bold text-slate-700">Title</label>
              <Input value={publishTitle} onChange={e => setPublishTitle(e.target.value)} placeholder="Enter title..." className="text-xs" />
            </div>
            <div className="space-y-1">
              <label className="font-bold text-slate-700">Content / Instructions</label>
              <Textarea value={publishContent} onChange={e => setPublishContent(e.target.value)} placeholder="Enter content or assignment instructions..." className="text-xs min-h-[100px]" />
            </div>
            <Button onClick={handlePublishItem} className="w-full bg-[#44208C] text-white text-xs font-bold py-2.5">
              Publish & Deliver to Learners
            </Button>
          </div>
        </DialogContent>
      </Dialog>
    </div>
  );
}
