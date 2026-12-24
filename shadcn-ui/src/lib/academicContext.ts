import { apiFetch, apiUrl } from '@/lib/api';

export interface LearnerOfficialSubject {
  subjectId: string;
  canonicalSubjectId: string;
  subjectName: string;
  country: string;
  educationSystem: string;
  curriculum: string;
  curriculumVersion: string;
  policyVersion: string;
  phase: string;
  grade: number;
  languageLevel: string | null;
  academicYear: number;
}

export interface LearnerOfficialSubjectsResponse {
  academicYear: number;
  subjects: LearnerOfficialSubject[];
}

function isLearnerOfficialSubject(value: unknown): value is LearnerOfficialSubject {
  if (!value || typeof value !== 'object') return false;
  const subject = value as Record<string, unknown>;
  return typeof subject.subjectId === 'string' &&
    typeof subject.canonicalSubjectId === 'string' &&
    typeof subject.subjectName === 'string' &&
    typeof subject.country === 'string' &&
    typeof subject.educationSystem === 'string' &&
    typeof subject.curriculum === 'string' &&
    typeof subject.curriculumVersion === 'string' &&
    typeof subject.policyVersion === 'string' &&
    typeof subject.phase === 'string' &&
    typeof subject.grade === 'number' &&
    (typeof subject.languageLevel === 'string' || subject.languageLevel === null) &&
    typeof subject.academicYear === 'number';
}

export async function fetchLearnerOfficialSubjects(
  signal?: AbortSignal
): Promise<LearnerOfficialSubjectsResponse> {
  const response = await apiFetch(apiUrl('/api/v1/academic/learner/subjects'), { signal });
  if (!response.ok) {
    throw new Error(`Could not load approved subject enrolments (${response.status}).`);
  }

  const payload: unknown = await response.json();
  if (!payload || typeof payload !== 'object') {
    throw new Error('The subject service returned an invalid response.');
  }

  const result = payload as Record<string, unknown>;
  if (typeof result.academicYear !== 'number' ||
      !Array.isArray(result.subjects) ||
      !result.subjects.every(isLearnerOfficialSubject)) {
    throw new Error('The subject service returned an invalid response.');
  }

  return {
    academicYear: result.academicYear,
    subjects: result.subjects
  };
}

export function subjectWorkspaceUrl(subject: LearnerOfficialSubject): string {
  const query = new URLSearchParams({
    subjectId: subject.subjectId,
    canonicalSubjectId: subject.canonicalSubjectId,
    academicYear: String(subject.academicYear)
  });
  return `/learner/subjects/${encodeURIComponent(subject.subjectId)}?${query.toString()}`;
}

export function subjectFeatureUrl(path: string, subject: LearnerOfficialSubject): string {
  const query = new URLSearchParams({
    subjectId: subject.subjectId,
    canonicalSubjectId: subject.canonicalSubjectId,
    academicYear: String(subject.academicYear)
  });
  return `${path}?${query.toString()}`;
}
