import { useEffect, useMemo, useState } from 'react';
import { useSearchParams } from 'react-router-dom';
import { fetchLearnerOfficialSubjects, type LearnerOfficialSubject } from '@/lib/academicContext';

export function useLearnerOfficialSubjects() {
  const [subjects, setSubjects] = useState<LearnerOfficialSubject[]>([]);
  const [academicYear, setAcademicYear] = useState<number | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const controller = new AbortController();
    setIsLoading(true);
    setError(null);

    fetchLearnerOfficialSubjects(controller.signal)
      .then((result) => {
        setSubjects(result.subjects);
        setAcademicYear(result.academicYear);
      })
      .catch((cause: unknown) => {
        if (cause instanceof DOMException && cause.name === 'AbortError') return;
        setSubjects([]);
        setAcademicYear(null);
        setError(cause instanceof Error ? cause.message : 'Could not load approved subject enrolments.');
      })
      .finally(() => {
        if (!controller.signal.aborted) setIsLoading(false);
      });

    return () => controller.abort();
  }, []);

  return { subjects, academicYear, isLoading, error };
}

export function useCurrentLearnerSubject() {
  const [searchParams] = useSearchParams();
  const subjectId = searchParams.get('subjectId');
  const canonicalSubjectId = searchParams.get('canonicalSubjectId');
  const academicYearValue = searchParams.get('academicYear');
  const academicYear = academicYearValue === null ? null : Number(academicYearValue);
  const { subjects, isLoading, error } = useLearnerOfficialSubjects();

  const subject = useMemo(() => {
    if (!subjectId || !canonicalSubjectId || academicYear === null || !Number.isInteger(academicYear)) {
      return null;
    }
    return subjects.find((entry) =>
      entry.subjectId === subjectId &&
      entry.canonicalSubjectId === canonicalSubjectId &&
      entry.academicYear === academicYear
    ) ?? null;
  }, [academicYear, canonicalSubjectId, subjectId, subjects]);

  return {
    subject,
    isLoading,
    error,
    hasContextParameters: Boolean(subjectId || canonicalSubjectId || academicYearValue)
  };
}
