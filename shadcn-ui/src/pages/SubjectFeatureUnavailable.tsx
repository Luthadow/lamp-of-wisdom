import { AlertCircle, ArrowLeft } from 'lucide-react';
import { Link, useLocation } from 'react-router-dom';
import { Alert, AlertDescription, AlertTitle } from '@/components/ui/alert';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';
import { useCurrentLearnerSubject } from '@/hooks/useLearnerOfficialSubjects';
import { subjectWorkspaceUrl } from '@/lib/academicContext';

const FEATURE_STATUS: Record<string, { title: string; reason: string }> = {
  '/question-generator': {
    title: 'Question Generator & Practice Tests',
    reason: 'Generation is unavailable until verified topic outcomes and durable practice-paper records are connected.'
  },
  '/study-schedule': {
    title: 'Subject Study Schedule',
    reason: 'The current planner is based on local/demo data and is not connected to this subject, verified assessments or mastery evidence.'
  },
  '/group-study': {
    title: 'Subject Group Study',
    reason: 'Verified subject groups, membership, and durable collaboration records are not connected.'
  },
  '/live-classes': {
    title: 'Subject Live Classes',
    reason: 'Verified class schedules, learner eligibility, and live streaming are not connected.'
  }
};

export default function SubjectFeatureUnavailable() {
  const { pathname } = useLocation();
  const { subject, isLoading, error, hasContextParameters } = useCurrentLearnerSubject();
  const feature = FEATURE_STATUS[pathname] ?? {
    title: 'Academic feature',
    reason: 'This feature is not connected to verified subject data yet.'
  };

  if (isLoading) return <main className="p-6 text-slate-600" role="status">Checking approved subject context…</main>;

  if (error || !subject) {
    return (
      <main className="mx-auto max-w-3xl space-y-4 p-6">
        <Alert variant="destructive">
          <AlertTitle>{hasContextParameters ? 'Subject context could not be verified' : 'Choose an enrolled subject first'}</AlertTitle>
          <AlertDescription>{error ?? 'Open this feature from an approved subject workspace. Subject IDs in a URL are not authorization.'}</AlertDescription>
        </Alert>
        <Button asChild variant="outline"><Link to="/learner/dashboard">My enrolled subjects</Link></Button>
      </main>
    );
  }

  return (
    <main className="mx-auto max-w-3xl space-y-5 p-4 sm:p-6">
      <Button asChild variant="outline"><Link to={subjectWorkspaceUrl(subject)}><ArrowLeft className="mr-2 h-4 w-4" />Back to {subject.subjectName}</Link></Button>
      <Card>
        <CardHeader>
          <CardDescription>{subject.curriculum} · Grade {subject.grade} · {subject.academicYear}</CardDescription>
          <CardTitle>{feature.title}</CardTitle>
        </CardHeader>
        <CardContent>
          <Alert>
            <AlertCircle className="h-4 w-4" />
            <AlertTitle>Unavailable for this subject</AlertTitle>
            <AlertDescription>{feature.reason}</AlertDescription>
          </Alert>
          <p className="mt-4 text-xs text-slate-500">
            Verified subject: {subject.subjectName} · canonical ID {subject.canonicalSubjectId}
          </p>
        </CardContent>
      </Card>
    </main>
  );
}
