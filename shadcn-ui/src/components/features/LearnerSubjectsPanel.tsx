import { AlertCircle, ArrowRight, BookOpen, LoaderCircle } from 'lucide-react';
import { useNavigate } from 'react-router-dom';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';
import { useLearnerOfficialSubjects } from '@/hooks/useLearnerOfficialSubjects';
import { subjectWorkspaceUrl } from '@/lib/academicContext';
import { useEffect, useState } from 'react';
import { useAuth } from '@/contexts/AuthContext';
import { apiFetch, apiUrl } from '@/lib/api';

export default function LearnerSubjectsPanel() {
  const navigate = useNavigate();
  const { user } = useAuth();
  const { subjects, academicYear, isLoading, error } = useLearnerOfficialSubjects();
  const [profileStatus, setProfileStatus] = useState<string>('LEARNER_SELECTED');
  const [profileLoaded, setProfileLoaded] = useState(false);

  useEffect(() => {
    if (!user?.id) return;
    let active = true;
    apiFetch(apiUrl(`/api/v1/academic/learner/profile/${encodeURIComponent(user.id)}?academicYear=${academicYear ?? new Date().getFullYear()}`))
      .then(async response => {
        if (!response.ok) return null;
        return await response.json() as { profileStatus?: string };
      })
      .then(profile => {
        if (active && profile?.profileStatus) setProfileStatus(profile.profileStatus);
      })
      .finally(() => {
        if (active) setProfileLoaded(true);
      });
    return () => { active = false; };
  }, [academicYear, user?.id]);

  const profileLabel = profileStatus === 'OFFICIALLY_ENROLLED'
    ? 'Officially enrolled'
    : profileStatus === 'SCHOOL_CONFIRMED'
      ? 'School confirmed'
      : 'Learner selected · Pending confirmation';

  return (
    <Card className="bg-white border-slate-200 shadow-xs rounded-2xl">
      <CardHeader className="border-b border-slate-100 pb-4">
        <div className="flex items-start justify-between gap-3">
          <div>
            <CardTitle className="text-lg font-extrabold text-[#11152B]">My academic subjects</CardTitle>
            <CardDescription className="text-xs text-slate-500">
              Academic year {academicYear ?? '—'}.
            </CardDescription>
          </div>
          {profileLoaded && (
            <Badge variant={profileStatus === 'OFFICIALLY_ENROLLED' ? 'default' : 'outline'}>
              {profileLabel}
            </Badge>
          )}
        </div>
        <Button
          type="button"
          variant="outline"
          className="mt-3"
          onClick={() => navigate('/register?mode=manage')}
        >
          Manage my subjects
        </Button>
      </CardHeader>
      <CardContent className="p-5">
        {isLoading ? (
          <div className="flex items-center gap-2 text-sm text-slate-600" role="status">
            <LoaderCircle className="h-4 w-4 animate-spin" /> Loading verified enrolments…
          </div>
        ) : error ? (
          <div className="flex items-start gap-2 rounded-lg border border-red-200 bg-red-50 p-3 text-sm text-red-900" role="alert">
            <AlertCircle className="mt-0.5 h-4 w-4 shrink-0" />
            <span>{error}</span>
          </div>
        ) : subjects.length === 0 ? (
          <p className="rounded-lg border border-amber-200 bg-amber-50 p-3 text-sm text-amber-950" role="status">
            No approved official subject enrolments are available for this academic year. Subjects are not inferred from grade or sample data.
          </p>
        ) : (
          <div className="grid gap-3 sm:grid-cols-2">
            {subjects.map((subject) => (
              <article key={`${subject.subjectId}:${subject.academicYear}`} className="rounded-xl border border-slate-200 p-4">
                <div className="flex items-start justify-between gap-3">
                  <div>
                    <h3 className="font-bold text-slate-900">{subject.subjectName}</h3>
                    <p className="mt-1 text-xs text-slate-600">
                      {subject.curriculum} · Grade {subject.grade} · {subject.academicYear}
                    </p>
                  </div>
                  <BookOpen className="h-5 w-5 shrink-0 text-[#44208C]" />
                </div>
                <div className="mt-3 flex flex-wrap gap-2">
                  <Badge variant="outline">{subject.phase}</Badge>
                  {subject.languageLevel && <Badge variant="outline">{subject.languageLevel}</Badge>}
                  <Badge variant="outline">Progress not yet recorded</Badge>
                </div>
                <Button
                  className="mt-4 w-full bg-[#44208C] text-white hover:bg-[#33186B]"
                  onClick={() => navigate(subjectWorkspaceUrl(subject))}
                >
                  Open subject workspace <ArrowRight className="ml-2 h-4 w-4" />
                </Button>
              </article>
            ))}
          </div>
        )}
      </CardContent>
    </Card>
  );
}
