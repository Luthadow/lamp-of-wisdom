import { FormEvent, useCallback, useEffect, useMemo, useState } from 'react';
import { Building2, Loader2, Plus, ShieldCheck, Trash2, Users, UserPlus } from 'lucide-react';
import { toast } from 'sonner';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';
import { Input } from '@/components/ui/input';
import { useAuth } from '@/contexts/AuthContext';
import { apiFetch, apiUrl } from '@/lib/api';
import LampOfWisdomLogo from '@/components/common/LampOfWisdomLogo';

const COUNTRY = 'South Africa';
const EDUCATION_SYSTEM = 'South African National Curriculum Statement (NCS)';
const CURRICULUM = 'CAPS';
const GRADES = Array.from({ length: 9 }, (_, index) => index + 4);

interface CurriculumSubject {
  subjectId: string;
  subjectName: string;
  grade: number;
  isSelectable: boolean;
  verificationStatus: string;
  effectiveFrom: string | null;
  effectiveTo: string | null;
  approvedForSelection: boolean;
}

interface TeachingAssignment {
  subjectId: string;
  subjectName: string;
  grade: number;
}

interface TeacherStaff {
  userId: string;
  displayName: string;
  email: string;
  assignments: TeachingAssignment[];
}

interface AssignmentFormRow {
  grade: string;
  subjectId: string;
}

async function responseMessage(response: Response, action: string): Promise<string> {
  const body = await response.json().catch(() => null) as { message?: string; title?: string } | null;
  return body?.message ?? body?.title ?? `${action} failed (${response.status}).`;
}

function isApprovedSubject(subject: CurriculumSubject, today: string): boolean {
  return subject.isSelectable &&
    subject.approvedForSelection &&
    subject.verificationStatus === 'APPROVED_FOR_USE' &&
    (!subject.effectiveFrom || subject.effectiveFrom <= today) &&
    (!subject.effectiveTo || subject.effectiveTo >= today);
}

export default function SchoolAdminPortal() {
  const { user } = useAuth();
  const [staff, setStaff] = useState<TeacherStaff[]>([]);
  const [isLoadingStaff, setIsLoadingStaff] = useState(true);
  const [staffError, setStaffError] = useState('');
  const [teacherEmail, setTeacherEmail] = useState('');
  const [assignmentRows, setAssignmentRows] = useState<AssignmentFormRow[]>([{ grade: '', subjectId: '' }]);
  const [catalogues, setCatalogues] = useState<Record<number, CurriculumSubject[]>>({});
  const [catalogueError, setCatalogueError] = useState('');
  const [loadingGrades, setLoadingGrades] = useState<number[]>([]);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const today = new Date().toISOString().slice(0, 10);
  const selectedGrades = useMemo(
    () => [...new Set(assignmentRows.map(row => Number(row.grade)).filter(Number.isInteger).filter(grade => grade >= 4 && grade <= 12))],
    [assignmentRows]
  );

  const loadStaff = useCallback(async (signal?: AbortSignal) => {
    setIsLoadingStaff(true);
    setStaffError('');
    try {
      const response = await apiFetch(apiUrl('/api/v1/school/staff'), { signal });
      if (!response.ok) throw new Error(await responseMessage(response, 'Loading the school staff roster'));
      setStaff(await response.json() as TeacherStaff[]);
    } catch (error) {
      if (signal?.aborted) return;
      const message = error instanceof Error ? error.message : 'The school staff roster could not be loaded.';
      setStaff([]);
      setStaffError(message);
    } finally {
      if (!signal?.aborted) setIsLoadingStaff(false);
    }
  }, []);

  useEffect(() => {
    const controller = new AbortController();
    void loadStaff(controller.signal);
    return () => controller.abort();
  }, [loadStaff]);

  useEffect(() => {
    let active = true;
    const missingGrades = selectedGrades.filter(grade => !(grade in catalogues));
    if (missingGrades.length === 0) {
      setLoadingGrades([]);
      return () => { active = false; };
    }

    setLoadingGrades(missingGrades);
    setCatalogueError('');
    void Promise.all(missingGrades.map(async grade => {
      const query = new URLSearchParams({
        country: COUNTRY,
        educationSystem: EDUCATION_SYSTEM,
        curriculum: CURRICULUM,
        grade: String(grade)
      });
      const response = await apiFetch(apiUrl(`/api/v1/academic/subjects?${query.toString()}`));
      if (!response.ok) throw new Error(await responseMessage(response, `Loading Grade ${grade} subjects`));
      return [grade, await response.json() as CurriculumSubject[]] as const;
    }))
      .then(results => {
        if (!active) return;
        setCatalogues(current => ({
          ...current,
          ...Object.fromEntries(results)
        }));
      })
      .catch(error => {
        if (active) setCatalogueError(error instanceof Error ? error.message : 'The approved subject catalogue could not be loaded.');
      })
      .finally(() => {
        if (active) setLoadingGrades([]);
      });

    return () => { active = false; };
  }, [selectedGrades, catalogues]);

  const updateAssignment = (index: number, patch: Partial<AssignmentFormRow>) => {
    setAssignmentRows(rows => rows.map((row, rowIndex) => rowIndex === index
      ? { ...row, ...patch, ...(patch.grade !== undefined ? { subjectId: '' } : {}) }
      : row));
  };

  const enrollTeacher = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    if (!teacherEmail.trim()) {
      toast.error('Enter the email address of the teacher’s verified Lamp of Wisdom account.');
      return;
    }

    const assignments = assignmentRows.map(row => ({
      subjectId: row.subjectId,
      grade: Number(row.grade)
    }));
    if (assignments.length === 0 || assignments.some(item => !item.subjectId || !Number.isInteger(item.grade))) {
      toast.error('Select an approved subject and grade for each teaching assignment.');
      return;
    }

    setIsSubmitting(true);
    try {
      const response = await apiFetch(apiUrl('/api/v1/school/staff/enroll'), {
        method: 'POST',
        headers: { 'Content-Type': 'application/json', Accept: 'application/json' },
        body: JSON.stringify({
          teacherEmail: teacherEmail.trim(),
          country: COUNTRY,
          educationSystem: EDUCATION_SYSTEM,
          curriculum: CURRICULUM,
          assignments
        })
      });
      if (!response.ok) throw new Error(await responseMessage(response, 'Enrolling the teacher'));
      const enrolled = await response.json() as TeacherStaff;
      setStaff(current => [enrolled, ...current.filter(item => item.userId !== enrolled.userId)]);
      setTeacherEmail('');
      setAssignmentRows([{ grade: '', subjectId: '' }]);
      toast.success(`${enrolled.displayName} is enrolled with this school.`);
    } catch (error) {
      toast.error(error instanceof Error ? error.message : 'Teacher enrolment failed. No enrolment was confirmed.');
    } finally {
      setIsSubmitting(false);
    }
  };

  return (
    <main className="mx-auto max-w-6xl space-y-6 p-4 text-[#11152B] sm:p-6">
      <header className="flex flex-col justify-between gap-4 border-b border-slate-200 pb-4 md:flex-row md:items-center">
        <div className="space-y-2">
          <div className="flex flex-wrap items-center gap-2">
            <LampOfWisdomLogo height={40} />
            <Badge className="bg-blue-700 text-white">School administration</Badge>
            <Badge variant="outline" className="border-blue-400 bg-blue-50 text-blue-900">
              <ShieldCheck className="mr-1 h-3 w-3" /> Authorised enrolment
            </Badge>
          </div>
          <h1 className="text-2xl font-extrabold sm:text-3xl">School staff</h1>
          <p className="text-sm text-slate-600">
            Enrol a teacher who already has a verified account and assign only approved curriculum subjects.
          </p>
        </div>
        <div className="flex items-center gap-3 rounded-xl border border-slate-200 bg-white p-3">
          <Building2 className="h-5 w-5 text-blue-700" />
          <div>
            <span className="block text-sm font-bold">{user?.school || 'Authorised institution'}</span>
            <span className="text-xs text-slate-500">Principal / school administrator workspace</span>
          </div>
        </div>
      </header>

      <section className="grid gap-6 lg:grid-cols-3">
        <Card className="h-fit border-slate-200 lg:col-span-1">
          <CardHeader className="border-b border-blue-100 bg-blue-50/70">
            <CardTitle className="flex items-center gap-2 text-base text-blue-950">
              <UserPlus className="h-4 w-4" /> Enrol an existing teacher
            </CardTitle>
            <CardDescription>
              Teachers must create and verify their own account first. This form grants the school-scoped teacher role; it does not create a public account.
            </CardDescription>
          </CardHeader>
          <CardContent className="pt-5">
            <form onSubmit={event => void enrollTeacher(event)} className="space-y-4">
              <label className="block space-y-1 text-sm font-medium" htmlFor="teacher-email">
                Teacher account email
                <Input
                  id="teacher-email"
                  type="email"
                  autoComplete="email"
                  required
                  maxLength={320}
                  value={teacherEmail}
                  onChange={event => setTeacherEmail(event.target.value)}
                  placeholder="teacher@example.org"
                />
              </label>

              <div className="space-y-3">
                <div className="flex items-center justify-between">
                  <h2 className="text-sm font-semibold">Approved subject and grade assignments</h2>
                  <Button
                    type="button"
                    variant="outline"
                    size="sm"
                    onClick={() => setAssignmentRows(rows => [...rows, { grade: '', subjectId: '' }])}
                  >
                    <Plus className="mr-1 h-4 w-4" /> Add
                  </Button>
                </div>

                {assignmentRows.map((row, index) => {
                  const grade = Number(row.grade);
                  const subjects = (catalogues[grade] ?? []).filter(subject => isApprovedSubject(subject, today));
                  return (
                    <div className="grid gap-2 rounded-md border p-3" key={index}>
                      <label className="space-y-1 text-xs font-semibold">
                        Grade
                        <select
                          className="h-10 w-full rounded-md border bg-background px-3 text-sm"
                          value={row.grade}
                          onChange={event => updateAssignment(index, { grade: event.target.value })}
                          required
                        >
                          <option value="">Select grade</option>
                          {GRADES.map(item => <option key={item} value={item}>Grade {item}</option>)}
                        </select>
                      </label>
                      <label className="space-y-1 text-xs font-semibold">
                        Official subject
                        <select
                          className="h-10 w-full rounded-md border bg-background px-3 text-sm"
                          value={row.subjectId}
                          onChange={event => updateAssignment(index, { subjectId: event.target.value })}
                          disabled={!row.grade || loadingGrades.includes(grade) || subjects.length === 0}
                          required
                        >
                          <option value="">
                            {!row.grade ? 'Select a grade first' : loadingGrades.includes(grade) ? 'Loading subjects...' : 'No approved subjects available'}
                          </option>
                          {subjects.map(subject => (
                            <option key={subject.subjectId} value={subject.subjectId}>{subject.subjectName}</option>
                          ))}
                        </select>
                      </label>
                      {assignmentRows.length > 1 && (
                        <Button
                          type="button"
                          variant="ghost"
                          size="sm"
                          className="justify-self-end text-red-700"
                          onClick={() => setAssignmentRows(rows => rows.filter((_, rowIndex) => rowIndex !== index))}
                          aria-label={`Remove assignment ${index + 1}`}
                        >
                          <Trash2 className="mr-1 h-4 w-4" /> Remove
                        </Button>
                      )}
                    </div>
                  );
                })}
                {catalogueError && <p role="alert" className="text-sm text-red-700">{catalogueError}</p>}
              </div>

              <Button type="submit" className="w-full bg-[#44208C] text-white hover:bg-[#33186B]" disabled={isSubmitting}>
                {isSubmitting ? <Loader2 className="mr-2 h-4 w-4 animate-spin" /> : <UserPlus className="mr-2 h-4 w-4" />}
                Enrol teacher
              </Button>
            </form>
          </CardContent>
        </Card>

        <Card className="border-slate-200 lg:col-span-2">
          <CardHeader className="flex-row items-center justify-between border-b border-slate-100">
            <div>
              <CardTitle className="flex items-center gap-2 text-base">
                <Users className="h-4 w-4" /> Authoritative teaching staff ({staff.length})
              </CardTitle>
              <CardDescription>Roster is loaded from this institution’s authorised database records.</CardDescription>
            </div>
            <Button type="button" variant="outline" size="sm" onClick={() => void loadStaff()}>
              Refresh
            </Button>
          </CardHeader>
          <CardContent className="space-y-3 pt-5">
            {isLoadingStaff && (
              <p className="flex items-center gap-2 text-sm text-slate-600"><Loader2 className="h-4 w-4 animate-spin" /> Loading staff records...</p>
            )}
            {!isLoadingStaff && staffError && (
              <p role="alert" className="rounded-md border border-red-200 bg-red-50 p-3 text-sm text-red-800">{staffError}</p>
            )}
            {!isLoadingStaff && !staffError && staff.length === 0 && (
              <p className="rounded-md border border-slate-200 bg-slate-50 p-3 text-sm text-slate-600">
                No active teacher memberships are recorded for this institution yet.
              </p>
            )}
            {!isLoadingStaff && !staffError && staff.map(teacher => (
              <article key={teacher.userId} className="rounded-xl border bg-slate-50 p-4">
                <div className="flex flex-wrap items-start justify-between gap-2">
                  <div>
                    <h3 className="font-semibold">{teacher.displayName}</h3>
                    <p className="text-sm text-slate-600">{teacher.email}</p>
                  </div>
                  <Badge variant="outline" className="border-green-300 bg-green-50 text-green-800">Active</Badge>
                </div>
                <ul className="mt-3 flex flex-wrap gap-2">
                  {teacher.assignments.map(assignment => (
                    <li key={`${assignment.grade}:${assignment.subjectId}`}>
                      <Badge variant="secondary">Grade {assignment.grade} · {assignment.subjectName}</Badge>
                    </li>
                  ))}
                  {teacher.assignments.length === 0 && (
                    <li className="text-xs text-slate-500">No subject/grade assignments recorded.</li>
                  )}
                </ul>
              </article>
            ))}
          </CardContent>
        </Card>
      </section>
    </main>
  );
}
