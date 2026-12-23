import React, { useState } from 'react';
import { Card, CardContent, CardHeader, CardTitle, CardDescription } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Badge } from '@/components/ui/badge';
import { Input } from '@/components/ui/input';
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@/components/ui/tabs';
import { Building2, Users, School, GraduationCap, ShieldCheck, CheckCircle2, FileText, UserPlus, BarChart3, Award } from 'lucide-react';
import { useAuth } from '@/contexts/AuthContext';
import LampOfWisdomLogo from '@/components/common/LampOfWisdomLogo';
import { toast } from 'sonner';

interface TeacherStaff {
  id: string;
  name: string;
  email: string;
  subject: string;
  grades: string[];
  status: 'ACTIVE' | 'PENDING';
}

const INITIAL_STAFF: TeacherStaff[] = [
  { id: 'tch_01', name: 'Dr. M. Khumalo', email: 'khumalo@school.ac.za', subject: 'Mathematics', grades: ['Grade 11', 'Grade 12'], status: 'ACTIVE' },
  { id: 'tch_02', name: 'Mrs. S. Botha', email: 'botha@school.ac.za', subject: 'Physical Sciences', grades: ['Grade 10', 'Grade 11', 'Grade 12'], status: 'ACTIVE' },
  { id: 'tch_03', name: 'Mr. J. Smith', email: 'smith@school.ac.za', subject: 'English Home Language', grades: ['Grade 8', 'Grade 9', 'Grade 10'], status: 'ACTIVE' }
];

export default function SchoolAdminPortal() {
  const { user } = useAuth();
  const [staff, setStaff] = useState<TeacherStaff[]>(INITIAL_STAFF);
  const [newTeacherName, setNewTeacherName] = useState('');
  const [newTeacherEmail, setNewTeacherEmail] = useState('');
  const [newTeacherSubject, setNewTeacherSubject] = useState('Mathematics');

  const handleAddTeacher = (e: React.FormEvent) => {
    e.preventDefault();
    if (!newTeacherName.trim() || !newTeacherEmail.trim()) {
      toast.error('Please enter teacher name and valid email.');
      return;
    }

    const created: TeacherStaff = {
      id: `tch_${Date.now()}`,
      name: newTeacherName.trim(),
      email: newTeacherEmail.trim(),
      subject: newTeacherSubject,
      grades: ['Grade 10', 'Grade 11'],
      status: 'ACTIVE'
    };

    setStaff(prev => [created, ...prev]);
    setNewTeacherName('');
    setNewTeacherEmail('');
    toast.info(`${created.name} was added to this page preview only; the educator was not registered with the school.`);
  };

  return (
    <div className="space-y-6 text-[#11152B] font-sans">
      {/* Header */}
      <div className="flex flex-col md:flex-row items-start md:items-center justify-between gap-4 border-b border-slate-200 pb-4">
        <div className="space-y-1">
          <div className="flex items-center gap-2">
            <LampOfWisdomLogo height={40} />
            <Badge className="bg-blue-700 text-white">School Command Centre • Preview</Badge>
            <Badge variant="outline" className="border-blue-400 text-blue-900 bg-blue-50 font-bold">
              Institutional Governance
            </Badge>
          </div>
          <h1 className="text-2xl sm:text-3xl font-extrabold text-[#11152B]">
            Principal & School Administration Command Centre
          </h1>
          <p className="text-xs text-slate-600">
            Institutional management, educator staff enrolment, grade progression & CAPS/IEB pass-rate analytics.
          </p>
        </div>

        <div className="flex items-center gap-2 bg-white p-2 rounded-xl border border-slate-200 shadow-xs">
          <Building2 className="h-5 w-5 text-blue-700 ml-2" />
          <div className="pr-2 text-right">
            <span className="text-xs font-bold text-[#11152B] block">{user?.school || 'School profile not configured'}</span>
            <span className="text-[10px] text-slate-500">School Admin Portal</span>
          </div>
        </div>
      </div>

      <p className="rounded-lg border border-amber-200 bg-amber-50 p-3 text-xs text-amber-950" role="status">
        Preview data: roster entries and statistics are examples. Staff registration is not connected to school records.
      </p>

      {/* KPI Stats */}
      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
        <Card className="bg-white border-l-4 border-l-blue-700 shadow-sm">
          <CardContent className="p-4">
            <div className="flex justify-between items-center">
              <div>
                <p className="text-slate-500 text-[11px] uppercase font-bold">Total Enrolled Learners</p>
                <p className="text-3xl font-extrabold text-[#11152B]">1,240</p>
              </div>
              <GraduationCap className="h-8 w-8 text-blue-700" />
            </div>
            <p className="text-[11px] text-slate-500 mt-2">Grades 8 – 12 CAPS & IEB</p>
          </CardContent>
        </Card>

        <Card className="bg-white border-l-4 border-l-[#44208C] shadow-sm">
          <CardContent className="p-4">
            <div className="flex justify-between items-center">
              <div>
                <p className="text-slate-500 text-[11px] uppercase font-bold">Active Teaching Staff</p>
                <p className="text-3xl font-extrabold text-[#11152B]">{staff.length + 42}</p>
              </div>
              <Users className="h-8 w-8 text-[#44208C]" />
            </div>
            <p className="text-[11px] text-slate-500 mt-2">Preview entries only</p>
          </CardContent>
        </Card>

        <Card className="bg-white border-l-4 border-l-emerald-600 shadow-sm">
          <CardContent className="p-4">
            <div className="flex justify-between items-center">
              <div>
                <p className="text-slate-500 text-[11px] uppercase font-bold">Matric Pass Target</p>
                <p className="text-3xl font-extrabold text-emerald-900">98.4%</p>
              </div>
              <Award className="h-8 w-8 text-emerald-600" />
            </div>
            <p className="text-[11px] text-emerald-700 mt-2">Bachelor Pass Rate: 84.2%</p>
          </CardContent>
        </Card>

        <Card className="bg-white border-l-4 border-l-amber-500 shadow-sm">
          <CardContent className="p-4">
            <div className="flex justify-between items-center">
              <div>
                <p className="text-slate-500 text-[11px] uppercase font-bold">AI Learning Adoption</p>
                <p className="text-3xl font-extrabold text-amber-900">91.5%</p>
              </div>
              <BarChart3 className="h-8 w-8 text-amber-600" />
            </div>
            <p className="text-[11px] text-slate-500 mt-2">Active Study Session Utilization</p>
          </CardContent>
        </Card>
      </div>

      {/* Main Tabs */}
      <Tabs defaultValue="staff" className="w-full">
        <TabsList className="grid grid-cols-3 bg-white border border-slate-200 p-1 rounded-xl shadow-xs">
          <TabsTrigger value="staff" className="text-xs font-bold data-[state=active]:bg-[#44208C] data-[state=active]:text-white">
            Staff & Educator Roster
          </TabsTrigger>
          <TabsTrigger value="grades" className="text-xs font-bold data-[state=active]:bg-[#44208C] data-[state=active]:text-white">
            Grade Enrolment & Progression
          </TabsTrigger>
          <TabsTrigger value="analytics" className="text-xs font-bold data-[state=active]:bg-[#44208C] data-[state=active]:text-white">
            Institutional Performance
          </TabsTrigger>
        </TabsList>

        <TabsContent value="staff" className="space-y-6 pt-4">
          <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
            {/* Add Staff Form */}
            <Card className="bg-white border-slate-200 shadow-sm">
              <CardHeader className="bg-blue-50/70 pb-3 border-b border-blue-100">
                <CardTitle className="text-sm font-bold text-blue-950 flex items-center gap-2">
                  <UserPlus className="h-4 w-4 text-blue-700" />
                  Enrol Educator Staff
                </CardTitle>
                <CardDescription className="text-xs text-slate-600">
                  Add verified teachers to access class management & AI paper approvals.
                </CardDescription>
              </CardHeader>
              <CardContent className="p-4 pt-4">
                <form onSubmit={handleAddTeacher} className="space-y-3 text-xs">
                  <div className="space-y-1">
                    <label className="font-bold text-slate-700">Educator Full Name</label>
                    <Input
                      type="email"
                      placeholder="e.g. Mrs. A. Naidoo"
                      value={newTeacherName}
                      onChange={e => setNewTeacherName(e.target.value)}
                      className="text-xs bg-slate-50"
                    />
                  </div>
                  <div className="space-y-1">
                    <label className="font-bold text-slate-700">School Email Address</label>
                    <Input
                      type="email"
                      placeholder="e.g. naidoo@school.ac.za"
                      value={newTeacherEmail}
                      onChange={e => setNewTeacherEmail(e.target.value)}
                      className="text-xs bg-slate-50"
                    />
                  </div>
                  <div className="space-y-1">
                    <label className="font-bold text-slate-700">Primary Subject Department</label>
                    <select
                      className="w-full p-2 border rounded bg-slate-50 text-xs"
                      value={newTeacherSubject}
                      onChange={e => setNewTeacherSubject(e.target.value)}
                    >
                      <option value="Mathematics">Mathematics</option>
                      <option value="Physical Sciences">Physical Sciences</option>
                      <option value="Life Sciences">Life Sciences</option>
                      <option value="English Home Language">English Home Language</option>
                      <option value="Accounting">Accounting</option>
                    </select>
                  </div>
                  <Button type="submit" className="w-full bg-[#44208C] hover:bg-[#33186B] text-white font-bold text-xs">
                    Register Staff Member
                  </Button>
                </form>
              </CardContent>
            </Card>

            {/* Staff List */}
            <Card className="lg:col-span-2 bg-white border-slate-200 shadow-sm">
              <CardHeader className="pb-3 border-b border-slate-100">
                <CardTitle className="text-sm font-bold text-[#11152B] flex items-center justify-between">
                  <span>Registered Teaching Staff ({staff.length})</span>
                  <ShieldCheck className="h-4 w-4 text-green-600" />
                </CardTitle>
              </CardHeader>
              <CardContent className="p-4 space-y-3">
                {staff.map((t) => (
                  <div key={t.id} className="p-3 border rounded-xl flex items-center justify-between bg-slate-50 text-xs">
                    <div>
                      <p className="font-bold text-[#11152B] text-sm">{t.name}</p>
                      <p className="text-slate-500">{t.email} • {t.subject}</p>
                      <div className="flex gap-1 mt-1">
                        {t.grades.map(g => (
                          <Badge key={g} variant="outline" className="text-[10px] bg-white border-slate-300">{g}</Badge>
                        ))}
                      </div>
                    </div>
                    <Badge variant="outline" className="font-bold text-[10px]">PREVIEW ONLY</Badge>
                  </div>
                ))}
              </CardContent>
            </Card>
          </div>
        </TabsContent>

        <TabsContent value="grades" className="pt-4">
          <Card className="bg-white border-slate-200 shadow-sm">
            <CardHeader className="pb-3 border-b border-slate-100">
              <CardTitle className="text-sm font-bold text-[#11152B]">Institutional Grade Enrolment & Progression</CardTitle>
            </CardHeader>
            <CardContent className="p-4 text-xs space-y-3">
              <div className="grid grid-cols-1 sm:grid-cols-3 gap-4">
                <div className="p-4 border rounded-xl bg-purple-50/50 space-y-1">
                  <div className="font-bold text-sm text-[#44208C]">Grade 12 (Matric)</div>
                  <p className="text-slate-600">260 Learners Enrolled • 7 Subject Streams</p>
                </div>
                <div className="p-4 border rounded-xl bg-purple-50/50 space-y-1">
                  <div className="font-bold text-sm text-[#44208C]">Grade 11</div>
                  <p className="text-slate-600">285 Learners Enrolled • 8 Subject Streams</p>
                </div>
                <div className="p-4 border rounded-xl bg-purple-50/50 space-y-1">
                  <div className="font-bold text-sm text-[#44208C]">Grade 10</div>
                  <p className="text-slate-600">310 Learners Enrolled • 8 Subject Streams</p>
                </div>
              </div>
            </CardContent>
          </Card>
        </TabsContent>

        <TabsContent value="analytics" className="pt-4">
          <Card className="bg-white border-slate-200 shadow-sm">
            <CardHeader className="pb-3 border-b border-slate-100">
              <CardTitle className="text-sm font-bold text-[#11152B]">Academic Performance & Pass-Rate Analytics</CardTitle>
            </CardHeader>
            <CardContent className="p-4 text-xs space-y-3">
              <p className="text-slate-600">Comprehensive school-wide performance report generated for Term 1.</p>
              <div className="p-3 bg-emerald-50 border border-emerald-200 rounded-lg text-emerald-950 font-bold">
                Compliance status is unavailable; no authoritative determination is configured.
              </div>
            </CardContent>
          </Card>
        </TabsContent>
      </Tabs>
    </div>
  );
}
