// Lamp of Wisdom™ — Principal School Command Centre & Oversight Dashboard

import React, { useState } from 'react';
import { useSearchParams } from 'react-router-dom';
import { Card, CardContent, CardHeader, CardTitle, CardDescription } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Textarea } from '@/components/ui/textarea';
import { Badge } from '@/components/ui/badge';
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@/components/ui/tabs';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select';
import { Dialog, DialogContent, DialogHeader, DialogTitle, DialogDescription } from '@/components/ui/dialog';
import { Building2, ShieldCheck, Users, BookOpen, UserPlus, CheckCircle2, AlertCircle, Award, Search, ArrowRight, Plus, Target, TrendingUp } from 'lucide-react';
import { useAuth } from '@/contexts/AuthContext';
import { toast } from 'sonner';

interface TeacherStaff {
  id: string;
  name: string;
  code: string;
  subject: string;
  classesAssigned: number;
  status: 'Verified' | 'Pending';
}

interface EnrolledLearner {
  id: string;
  name: string;
  code: string;
  grade: string;
  termAverage: number;
  status: 'Active' | 'Review';
}

interface AcademicIntervention {
  id: string;
  title: string;
  grade: string;
  subject: string;
  teacher: string;
  status: 'Active' | 'Under Review' | 'Completed';
}

export default function PrincipalDashboardView() {
  const { user } = useAuth();
  const [searchParams, setSearchParams] = useSearchParams();
  const requestedTab = searchParams.get('tab');
  const [activeTab, setActiveTab] = useState<'overview' | 'teachers' | 'learners' | 'academic' | 'interventions'>(
    requestedTab === 'teachers' || requestedTab === 'learners' || requestedTab === 'academic' || requestedTab === 'interventions'
      ? requestedTab
      : 'overview'
  );

  React.useEffect(() => {
    if (requestedTab === 'overview' || requestedTab === 'teachers' || requestedTab === 'learners' ||
        requestedTab === 'academic' || requestedTab === 'interventions') {
      setActiveTab(requestedTab);
    }
  }, [requestedTab]);

  const [teacherCodeInput, setTeacherCodeInput] = useState('');
  const [learnerCodeInput, setLearnerCodeInput] = useState('');
  const [isLinkingTeacher, setIsLinkingTeacher] = useState(false);
  const [isLinkingLearner, setIsLinkingLearner] = useState(false);

  // Teachers roster
  const [teachers, setTeachers] = useState<TeacherStaff[]>([
    { id: 't1', name: 'Prof. Sipho Dlamini', code: 'LW-TCH-4C8B1E9F0A3D', subject: 'Mathematics', classesAssigned: 4, status: 'Verified' },
    { id: 't2', name: 'Melissa Roberts, M.Sc.', code: 'LW-TCH-7F9C2A4B8E11', subject: 'Physical Sciences', classesAssigned: 3, status: 'Verified' },
    { id: 't3', name: 'Thabo Mokoena, CA(SA)', code: 'LW-TCH-9A3B5C7D2F48', subject: 'Accounting', classesAssigned: 2, status: 'Pending' }
  ]);

  // Learners roster
  const [learners, setLearners] = useState<EnrolledLearner[]>([
    { id: 'l1', name: 'Sipho Ndlovu', code: 'LW-LRN-9F8A2B4C1D6E', grade: 'Grade 11', termAverage: 74, status: 'Active' },
    { id: 'l2', name: 'Lerato Khumalo', code: 'LW-LRN-3E2F1C6B5A9D', grade: 'Grade 12', termAverage: 82, status: 'Active' },
    { id: 'l3', name: 'Jaco van der Merwe', code: 'LW-LRN-8D7C6B5A4F3E', grade: 'Grade 10', termAverage: 65, status: 'Review' }
  ]);

  // Interventions
  const [interventions, setInterventions] = useState<AcademicIntervention[]>([
    { id: 'i1', title: 'Grade 10 Calculus & Functions Remedial Support', grade: 'Grade 10', subject: 'Mathematics', teacher: 'Prof. Sipho Dlamini', status: 'Active' },
    { id: 'i2', title: 'Physical Sciences Newton Laws Extra Practical Classes', grade: 'Grade 11', subject: 'Physical Sciences', teacher: 'Melissa Roberts', status: 'Under Review' }
  ]);

  const [isInterventionModalOpen, setIsInterventionModalOpen] = useState(false);
  const [intTitle, setIntTitle] = useState('');
  const [intGrade, setIntGrade] = useState('Grade 10');
  const [intSubject, setIntSubject] = useState('Mathematics');

  const handleLinkTeacher = (e: React.FormEvent) => {
    e.preventDefault();
    if (!teacherCodeInput.trim()) {
      toast.error('Please enter a valid Teacher Identification Code');
      return;
    }
    const code = teacherCodeInput.trim().toUpperCase();
    setIsLinkingTeacher(true);
    setTimeout(() => {
      setIsLinkingTeacher(false);
      setTeacherCodeInput('');
      const newStaff: TeacherStaff = {
        id: `t_${Date.now()}`,
        name: `Educator (${code})`,
        code,
        subject: 'General STEM',
        classesAssigned: 1,
        status: 'Verified'
      };
      setTeachers([newStaff, ...teachers]);
      toast.info('Teacher was added to this preview only; no school relationship was created.');
    }, 600);
  };

  const handleLinkLearner = (e: React.FormEvent) => {
    e.preventDefault();
    if (!learnerCodeInput.trim()) {
      toast.error('Please enter a valid Learner Identification Code');
      return;
    }
    const code = learnerCodeInput.trim().toUpperCase();
    setIsLinkingLearner(true);
    setTimeout(() => {
      setIsLinkingLearner(false);
      setLearnerCodeInput('');
      const newLearner: EnrolledLearner = {
        id: `l_${Date.now()}`,
        name: `Student (${code})`,
        code,
        grade: 'Grade 11',
        termAverage: 70,
        status: 'Active'
      };
      setLearners([newLearner, ...learners]);
      toast.info('Learner was added to this preview only; no enrolment was recorded.');
    }, 600);
  };

  const handleCreateIntervention = () => {
    if (!intTitle.trim()) {
      toast.error('Please enter an intervention title.');
      return;
    }
    const newInt: AcademicIntervention = {
      id: `i_${Date.now()}`,
      title: intTitle,
      grade: intGrade,
      subject: intSubject,
      teacher: 'Assigned Faculty',
      status: 'Active'
    };
    setInterventions([newInt, ...interventions]);
    setIsInterventionModalOpen(false);
    setIntTitle('');
    toast.info('Intervention was added to this preview only; it was not saved.');
  };

  return (
    <div className="space-y-6 text-[#11152B] font-sans">
      {/* Principal Header Banner */}
      <Card className="bg-gradient-to-r from-[#44208C] to-[#11152B] text-white border-0 shadow-lg rounded-2xl overflow-hidden relative">
        <div className="absolute right-0 top-0 bottom-0 w-1/3 bg-[radial-gradient(circle_at_top_right,rgba(201,163,78,0.2),transparent_50%)] pointer-events-none" />
        <CardContent className="p-6 sm:p-8 flex flex-col md:flex-row items-start md:items-center justify-between gap-6 relative z-10">
          <div className="space-y-2">
            <div className="flex items-center gap-2">
              <Badge className="bg-[#C9A34E] text-[#11152B] font-extrabold text-xs">
                Principal School Command Centre
              </Badge>
              <Badge variant="outline" className="border-purple-300 text-purple-100 text-xs">
                {user?.school || 'School profile not configured'}
              </Badge>
            </div>
            <h1 className="text-2xl sm:text-3xl font-extrabold tracking-tight">
              Institutional Oversight • {user?.name || 'Principal'}
            </h1>
            <p className="text-purple-200 text-xs sm:text-sm">
              Manage school-wide teachers, learner enrolments, academic oversight, and institutional reporting.
            </p>
          </div>

          <div className="bg-white/10 backdrop-blur-md p-4 rounded-xl border border-white/20 shadow-inner flex flex-col gap-2">
            <span className="text-[11px] font-bold uppercase tracking-wider text-[#C9A34E] flex items-center gap-1">
              <Building2 className="h-3.5 w-3.5" /> School Tenant ID
            </span>
            <span className="font-mono font-extrabold text-sm text-white">
              School tenant ID unavailable
            </span>
          </div>
        </CardContent>
      </Card>

      <p className="rounded-lg border border-amber-200 bg-amber-50 p-3 text-xs text-amber-950" role="status">
        Preview data: school rosters, statistics, and interventions are examples. Actions update this page session only and are not saved to school records.
      </p>

      {/* Quick Stats Grid */}
      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
        <Card className="bg-white border-slate-200 shadow-xs rounded-xl">
          <CardContent className="p-5 flex items-center justify-between">
            <div className="space-y-1">
              <p className="text-xs font-bold text-slate-500 uppercase">Total Enrolled Learners</p>
              <p className="text-2xl font-extrabold text-[#44208C]">{840 + learners.length}</p>
              <p className="text-[11px] text-emerald-600 font-semibold flex items-center gap-1">
                <CheckCircle2 className="h-3 w-3" /> Active enrolments
              </p>
            </div>
            <div className="p-3 bg-purple-50 rounded-xl text-[#44208C]">
              <Users className="h-6 w-6" />
            </div>
          </CardContent>
        </Card>

        <Card className="bg-white border-slate-200 shadow-xs rounded-xl">
          <CardContent className="p-5 flex items-center justify-between">
            <div className="space-y-1">
              <p className="text-xs font-bold text-slate-500 uppercase">Verified Teachers</p>
              <p className="text-2xl font-extrabold text-[#11152B]">{teachers.length + 45} Staff</p>
              <p className="text-[11px] text-slate-600 font-semibold">SACE Verified</p>
            </div>
            <div className="p-3 bg-amber-50 rounded-xl text-amber-700">
              <ShieldCheck className="h-6 w-6" />
            </div>
          </CardContent>
        </Card>

        <Card className="bg-white border-slate-200 shadow-xs rounded-xl">
          <CardContent className="p-5 flex items-center justify-between">
            <div className="space-y-1">
              <p className="text-xs font-bold text-slate-500 uppercase">Active Classes</p>
              <p className="text-2xl font-extrabold text-[#44208C]">24 Classes</p>
              <p className="text-[11px] text-purple-600 font-semibold">Grades 8 through 12</p>
            </div>
            <div className="p-3 bg-indigo-50 rounded-xl text-indigo-700">
              <BookOpen className="h-6 w-6" />
            </div>
          </CardContent>
        </Card>

        <Card className="bg-white border-slate-200 shadow-xs rounded-xl">
          <CardContent className="p-5 flex items-center justify-between">
            <div className="space-y-1">
              <p className="text-xs font-bold text-slate-500 uppercase">School Average</p>
              <p className="text-2xl font-extrabold text-emerald-700">76.4%</p>
              <p className="text-[11px] text-emerald-600 font-semibold">+2.1% vs last term</p>
            </div>
            <div className="p-3 bg-emerald-50 rounded-xl text-emerald-700">
              <Award className="h-6 w-6" />
            </div>
          </CardContent>
        </Card>
      </div>

      {/* Principal Action Tabs */}
      <Tabs
        value={activeTab}
        onValueChange={(value) => {
          if (value === 'overview' || value === 'teachers' || value === 'learners' || value === 'academic' || value === 'interventions') {
            setActiveTab(value);
            setSearchParams(value === 'overview' ? {} : { tab: value }, { replace: true });
          }
        }}
        className="space-y-6"
      >
        <TabsList className="bg-slate-100 p-1 rounded-xl border border-slate-200 grid grid-cols-2 md:grid-cols-5 gap-2">
          <TabsTrigger value="overview" className="data-[state=active]:bg-[#44208C] data-[state=active]:text-white font-bold text-xs py-2.5">Overview</TabsTrigger>
          <TabsTrigger value="teachers" className="data-[state=active]:bg-[#44208C] data-[state=active]:text-white font-bold text-xs py-2.5">Teacher Directory</TabsTrigger>
          <TabsTrigger value="learners" className="data-[state=active]:bg-[#44208C] data-[state=active]:text-white font-bold text-xs py-2.5">Learner Enrolment</TabsTrigger>
          <TabsTrigger value="academic" className="data-[state=active]:bg-[#44208C] data-[state=active]:text-white font-bold text-xs py-2.5">Academic Intelligence</TabsTrigger>
          <TabsTrigger value="interventions" className="data-[state=active]:bg-[#44208C] data-[state=active]:text-white font-bold text-xs py-2.5">Interventions</TabsTrigger>
        </TabsList>

        <TabsContent value="overview" className="space-y-6">
          <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
            {/* Link Teacher Card */}
            <Card className="bg-white border-slate-200 shadow-xs rounded-2xl">
              <CardHeader className="border-b border-slate-100 pb-4">
                <CardTitle className="text-base font-extrabold text-[#11152B] flex items-center gap-2">
                  <UserPlus className="h-5 w-5 text-[#44208C]" /> Add Teacher to School
                </CardTitle>
                <CardDescription className="text-xs text-slate-500">
                  Enter a teacher's secure identification code (e.g. LW-TCH-...) to link them to your institution.
                </CardDescription>
              </CardHeader>
              <CardContent className="p-6">
                <form onSubmit={handleLinkTeacher} className="space-y-4">
                  <div className="space-y-2">
                    <label className="text-xs font-bold text-slate-700">Teacher Identification Code</label>
                    <Input
                      placeholder="LW-TCH-XXXXXXXXXXXX"
                      value={teacherCodeInput}
                      onChange={(e) => setTeacherCodeInput(e.target.value)}
                      className="font-mono uppercase text-xs"
                    />
                  </div>
                  <Button type="submit" disabled={isLinkingTeacher} className="w-full bg-[#44208C] hover:bg-[#33186B] text-white font-bold text-xs">
                    {isLinkingTeacher ? 'Linking Teacher...' : 'Initiate Teacher Relationship'}
                  </Button>
                </form>
              </CardContent>
            </Card>

            {/* Link Learner Card */}
            <Card className="bg-white border-slate-200 shadow-xs rounded-2xl">
              <CardHeader className="border-b border-slate-100 pb-4">
                <CardTitle className="text-base font-extrabold text-[#11152B] flex items-center gap-2">
                  <UserPlus className="h-5 w-5 text-[#C9A34E]" /> Enrol Learner to School
                </CardTitle>
                <CardDescription className="text-xs text-slate-500">
                  Enter a learner's secure identification code (e.g. LW-LRN-...) to officially enrol them.
                </CardDescription>
              </CardHeader>
              <CardContent className="p-6">
                <form onSubmit={handleLinkLearner} className="space-y-4">
                  <div className="space-y-2">
                    <label className="text-xs font-bold text-slate-700">Learner Identification Code</label>
                    <Input
                      placeholder="LW-LRN-XXXXXXXXXXXX"
                      value={learnerCodeInput}
                      onChange={(e) => setLearnerCodeInput(e.target.value)}
                      className="font-mono uppercase text-xs"
                    />
                  </div>
                  <Button type="submit" disabled={isLinkingLearner} className="w-full bg-[#11152B] hover:bg-slate-900 text-white font-bold text-xs">
                    {isLinkingLearner ? 'Enrolling Learner...' : 'Enrol Learner & Verify Enrolment'}
                  </Button>
                </form>
              </CardContent>
            </Card>
          </div>
        </TabsContent>

        <TabsContent value="teachers">
          <Card className="bg-white border-slate-200 shadow-xs rounded-2xl p-6 space-y-4">
            <div className="flex justify-between items-center">
              <div>
                <h3 className="text-base font-extrabold text-[#11152B]">Verified Teacher Directory</h3>
                <p className="text-xs text-slate-500">Manage educators in the local preview.</p>
              </div>
              <Button size="sm" onClick={() => setActiveTab('overview')} className="bg-[#44208C] text-white text-xs font-bold">
                <UserPlus className="h-4 w-4 mr-1" /> Link New Teacher
              </Button>
            </div>
            <div className="space-y-2">
              {teachers.map(t => (
                <div key={t.id} className="p-3 border rounded-xl bg-slate-50 flex items-center justify-between text-xs">
                  <div>
                    <h4 className="font-bold text-[#11152B]">{t.name}</h4>
                    <p className="text-slate-500 font-mono text-[11px]">{t.code} • {t.subject} • {t.classesAssigned} classes</p>
                  </div>
                  <Badge className={t.status === 'Verified' ? 'bg-emerald-600 text-white text-[10px]' : 'bg-amber-600 text-white text-[10px]'}>
                    {t.status}
                  </Badge>
                </div>
              ))}
            </div>
          </Card>
        </TabsContent>

        <TabsContent value="learners">
          <Card className="bg-white border-slate-200 shadow-xs rounded-2xl p-6 space-y-4">
            <div className="flex justify-between items-center">
              <div>
                <h3 className="text-base font-extrabold text-[#11152B]">Enrolled Learner Directory</h3>
                <p className="text-xs text-slate-500">Monitor student standing across grades and classes.</p>
              </div>
              <Button size="sm" onClick={() => setActiveTab('overview')} className="bg-[#11152B] text-white text-xs font-bold">
                <UserPlus className="h-4 w-4 mr-1" /> Enrol New Learner
              </Button>
            </div>
            <div className="space-y-2">
              {learners.map(l => (
                <div key={l.id} className="p-3 border rounded-xl bg-slate-50 flex items-center justify-between text-xs">
                  <div>
                    <h4 className="font-bold text-[#11152B]">{l.name}</h4>
                    <p className="text-slate-500 font-mono text-[11px]">{l.code} • {l.grade} • Term Avg: {l.termAverage}%</p>
                  </div>
                  <Badge className={l.status === 'Active' ? 'bg-purple-600 text-white text-[10px]' : 'bg-amber-600 text-white text-[10px]'}>
                    {l.status}
                  </Badge>
                </div>
              ))}
            </div>
          </Card>
        </TabsContent>

        <TabsContent value="academic">
          <Card className="bg-white border-slate-200 shadow-xs rounded-2xl p-6 space-y-4">
            <div>
              <h3 className="text-base font-extrabold text-[#11152B]">School-Wide Academic Intelligence & Analytics</h3>
              <p className="text-xs text-slate-500">Department of Education CAPS / IEB institutional performance overview.</p>
            </div>
            <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
              <div className="p-4 border rounded-xl bg-slate-50 space-y-1">
                <span className="text-xs font-bold text-slate-500 uppercase">Grade 12 Average</span>
                <p className="text-2xl font-black text-[#44208C]">79.2%</p>
                <p className="text-[11px] text-emerald-600">Distinction Rate: 28%</p>
              </div>
              <div className="p-4 border rounded-xl bg-slate-50 space-y-1">
                <span className="text-xs font-bold text-slate-500 uppercase">Grade 11 Average</span>
                <p className="text-2xl font-black text-[#11152B]">75.8%</p>
                <p className="text-[11px] text-emerald-600">Distinction Rate: 22%</p>
              </div>
              <div className="p-4 border rounded-xl bg-slate-50 space-y-1">
                <span className="text-xs font-bold text-slate-500 uppercase">Grade 10 Average</span>
                <p className="text-2xl font-black text-amber-700">71.4%</p>
                <p className="text-[11px] text-amber-600">Intervention required in Math</p>
              </div>
            </div>
          </Card>
        </TabsContent>

        <TabsContent value="interventions">
          <Card className="bg-white border-slate-200 shadow-xs rounded-2xl p-6 space-y-4">
            <div className="flex justify-between items-center">
              <div>
                <h3 className="text-base font-extrabold text-[#11152B]">Academic Improvement Programmes & Interventions</h3>
                <p className="text-xs text-slate-500">Track and assign targeted remedial support for classes and students.</p>
              </div>
              <Button size="sm" onClick={() => setIsInterventionModalOpen(true)} className="bg-[#44208C] text-white text-xs font-bold">
                <Plus className="h-4 w-4 mr-1" /> Create Intervention
              </Button>
            </div>
            <div className="space-y-2">
              {interventions.map(i => (
                <div key={i.id} className="p-3 border rounded-xl bg-purple-50/40 flex items-center justify-between text-xs">
                  <div>
                    <h4 className="font-bold text-[#11152B]">{i.title}</h4>
                    <p className="text-slate-600 text-[11px] mt-0.5">{i.grade} • {i.subject} • Lead: {i.teacher}</p>
                  </div>
                  <Badge className="bg-purple-700 text-white text-[10px]">{i.status}</Badge>
                </div>
              ))}
            </div>
          </Card>
        </TabsContent>
      </Tabs>

      {/* Create Intervention Modal */}
      <Dialog open={isInterventionModalOpen} onOpenChange={setIsInterventionModalOpen}>
        <DialogContent className="max-w-md bg-white text-[#11152B]">
          <DialogHeader>
            <DialogTitle className="text-base font-extrabold">Create Academic Intervention</DialogTitle>
            <DialogDescription className="text-xs text-slate-600">Define remedial support programme for a grade or subject.</DialogDescription>
          </DialogHeader>
          <div className="space-y-4 pt-2 text-xs">
            <div className="space-y-1">
              <label className="font-bold text-slate-700">Intervention Title</label>
              <Input value={intTitle} onChange={e => setIntTitle(e.target.value)} placeholder="e.g. Grade 10 Geometry Masterclass" className="text-xs" />
            </div>
            <div className="space-y-1">
              <label className="font-bold text-slate-700">Grade</label>
              <Select value={intGrade} onValueChange={setIntGrade}>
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
              <Input value={intSubject} onChange={e => setIntSubject(e.target.value)} className="text-xs" />
            </div>
            <Button onClick={handleCreateIntervention} className="w-full bg-[#44208C] text-white text-xs font-bold py-2.5">
              Launch Intervention Programme
            </Button>
          </div>
        </DialogContent>
      </Dialog>
    </div>
  );
}
