import { useMemo } from 'react';
import { Link, useParams, useSearchParams } from 'react-router-dom';
import { AlertCircle, ArrowLeft, BookOpen, CheckCircle2, CircleHelp, Clock3, FileQuestion, Library, Lightbulb, Users } from 'lucide-react';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';
import { useLearnerOfficialSubjects } from '@/hooks/useLearnerOfficialSubjects';
import { subjectFeatureUrl, type LearnerOfficialSubject } from '@/lib/academicContext';

type WorkspaceFeature = {
  title: string;
  description: string;
  status: 'available' | 'local' | 'unavailable';
  href?: (subject: LearnerOfficialSubject) => string;
  icon: typeof BookOpen;
};

const FEATURES: WorkspaceFeature[] = [
  {
    title: 'AI Tutor',
    description: 'Ask questions with the verified subject, curriculum, grade and academic-year context.',
    status: 'available',
    href: (subject) => subjectFeatureUrl('/study-room', subject),
    icon: Lightbulb
  },
  {
    title: 'Photo Solver',
    description: 'Solve an uploaded problem after the server confirms this official subject enrolment.',
    status: 'available',
    href: (subject) => subjectFeatureUrl('/photo-solver', subject),
    icon: CircleHelp
  },
  {
    title: 'Study Schedule',
    description: 'The current planner uses local/demo entries and is not linked to this subject or academic evidence.',
    status: 'unavailable',
    icon: Clock3
  },
  {
    title: 'Curriculum & Topics',
    description: 'Verified topic and learning-outcome data is not yet available for this subject.',
    status: 'unavailable',
    icon: BookOpen
  },
  {
    title: 'Question Generator & Practice Tests',
    description: 'Unavailable until verified topic outcomes and durable practice records are connected.',
    status: 'unavailable',
    icon: FileQuestion
  },
  {
    title: 'Assessments & Academic Progress',
    description: 'No verified assessment evidence or subject-level progress records are connected.',
    status: 'unavailable',
    icon: CheckCircle2
  },
  {
    title: 'Digital Library',
    description: 'The current catalogue is not verified against publisher records and rental entitlements.',
    status: 'unavailable',
    icon: Library
  },
  {
    title: 'Group Study & Study Rooms',
    description: 'Subject-matched groups and durable membership are not yet available.',
    status: 'unavailable',
    icon: Users
  },
  {
    title: 'Live Classes',
    description: 'Verified class schedules and subject eligibility are not yet connected.',
    status: 'unavailable',
    icon: Users
  }
];

export default function LearnerSubjectWorkspace() {
  const { subjectId: routeSubjectId } = useParams();
  const [searchParams] = useSearchParams();
  const { subjects, isLoading, error } = useLearnerOfficialSubjects();

  const subject = useMemo(() => {
    const subjectId = routeSubjectId ?? searchParams.get('subjectId');
    const canonicalSubjectId = searchParams.get('canonicalSubjectId');
    const academicYearValue = searchParams.get('academicYear');
    const academicYear = academicYearValue === null ? null : Number(academicYearValue);
    if (!subjectId || !canonicalSubjectId || academicYear === null || !Number.isInteger(academicYear)) return null;
    return subjects.find((entry) =>
      entry.subjectId === subjectId &&
      entry.canonicalSubjectId === canonicalSubjectId &&
      entry.academicYear === academicYear
    ) ?? null;
  }, [routeSubjectId, searchParams, subjects]);

  if (isLoading) {
    return <main className="mx-auto max-w-5xl p-6 text-slate-600" role="status">Loading approved subject context…</main>;
  }

  if (error || !subject) {
    return (
      <main className="mx-auto max-w-3xl space-y-4 p-6">
        <Button asChild variant="outline"><Link to="/learner/dashboard"><ArrowLeft className="mr-2 h-4 w-4" />My subjects</Link></Button>
        <Card>
          <CardContent className="flex items-start gap-3 p-6">
            <AlertCircle className="mt-0.5 h-5 w-5 text-amber-700" />
            <div>
              <h1 className="font-bold text-slate-900">Subject workspace unavailable</h1>
              <p className="mt-1 text-sm text-slate-700">
                {error ?? 'This subject is not in your approved official enrolments for the selected academic year.'}
              </p>
            </div>
          </CardContent>
        </Card>
      </main>
    );
  }

  return (
    <main className="mx-auto max-w-6xl space-y-6 p-4 text-slate-900 sm:p-6">
      <Button asChild variant="outline"><Link to="/learner/dashboard"><ArrowLeft className="mr-2 h-4 w-4" />My subjects</Link></Button>
      <Card className="overflow-hidden border-0 bg-gradient-to-r from-[#44208C] to-[#2B1359] text-white">
        <CardHeader>
          <div className="flex flex-wrap items-start justify-between gap-4">
            <div>
              <CardDescription className="text-purple-200">Official subject workspace</CardDescription>
              <CardTitle className="mt-1 text-2xl sm:text-3xl">{subject.subjectName}</CardTitle>
              <p className="mt-2 text-sm text-purple-100">
                {subject.country} · {subject.educationSystem} · {subject.curriculum} {subject.curriculumVersion}
              </p>
            </div>
            <div className="flex flex-wrap gap-2">
              <Badge className="bg-white/15 text-white">Grade {subject.grade}</Badge>
              <Badge className="bg-white/15 text-white">{subject.phase}</Badge>
              <Badge className="bg-white/15 text-white">{subject.academicYear}</Badge>
            </div>
          </div>
        </CardHeader>
        <CardContent className="border-t border-white/15 pt-4 text-sm text-purple-100">
          Canonical subject ID: <code>{subject.canonicalSubjectId}</code>
          {subject.languageLevel && <span> · Language pathway: {subject.languageLevel}</span>}
        </CardContent>
      </Card>

      <p className="rounded-lg border border-amber-200 bg-amber-50 p-3 text-sm text-amber-950" role="status">
        Subject enrolment is verified. Progress, topics, assessments, library eligibility and recommendations are shown only when their authoritative data services are connected.
      </p>

      <section className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3" aria-label="Subject learning features">
        {FEATURES.map((feature) => {
          const Icon = feature.icon;
          const content = (
            <Card className={`h-full ${feature.href ? 'transition hover:border-purple-300 hover:shadow-md' : 'bg-slate-50'}`}>
              <CardHeader className="pb-3">
                <div className="flex items-start justify-between gap-2">
                  <Icon className="h-5 w-5 text-[#44208C]" />
                  <Badge variant={feature.status === 'available' ? 'default' : 'outline'}>
                    {feature.status === 'available' ? 'Available' : feature.status === 'local' ? 'Local draft' : 'Unavailable'}
                  </Badge>
                </div>
                <CardTitle className="pt-2 text-base">{feature.title}</CardTitle>
              </CardHeader>
              <CardContent>
                <p className="text-sm text-slate-600">{feature.description}</p>
                {feature.href && <span className="mt-3 inline-block text-sm font-semibold text-[#44208C]">Open feature →</span>}
              </CardContent>
            </Card>
          );
          return feature.href ? (
            <Link key={feature.title} to={feature.href(subject)} className="block rounded-xl focus-visible:outline focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-purple-700">
              {content}
            </Link>
          ) : <div key={feature.title}>{content}</div>;
        })}
      </section>
    </main>
  );
}
