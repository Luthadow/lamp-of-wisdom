import React, { useEffect, useState } from 'react';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select';
import { Checkbox } from '@/components/ui/checkbox';
import { Eye, EyeOff, Mail, Lock, User, ArrowLeft } from 'lucide-react';
import { Link, useNavigate, useSearchParams } from 'react-router-dom';
import { useAuth } from '@/contexts/AuthContext';
import { toast } from 'sonner';
import Logo from '@/components/ui/logo';
import { apiFetch, apiUrl } from '@/lib/api';

interface CurriculumSubjectRecord {
  subjectId: string;
  canonicalSubjectId: string;
  subjectName: string;
  category: string;
  classification: string;
  selectionGroup: string;
  languageLevel: string | null;
  isSelectable: boolean;
  verificationStatus: string;
  effectiveFrom: string | null;
  effectiveTo: string | null;
  approvedForSelection: boolean;
}

interface CurriculumJurisdiction {
  countryCode: string;
  countryName: string;
}

interface CurriculumFramework {
  frameworkId: string;
  frameworkCode: string;
  frameworkName: string;
  isInternational: boolean;
  verificationStatus: string;
  approvedForEnrollment: boolean;
  verificationNotes: string;
}

interface CurriculumStage {
  stageId: string;
  stageName: string;
  localGradeLabel: string;
  normalizedGrade: number | null;
  verificationStatus: string;
  approvedForEnrollment: boolean;
}

interface FrameworkCatalogue {
  officialEnrollmentAvailable: boolean;
  subjects: CurriculumSubjectRecord[];
}

async function readCatalogueFailure(response: Response): Promise<string> {
  const failure = await response.json().catch(() => null) as {
    message?: string;
    requestId?: string;
    RequestId?: string;
  } | null;
  const message = failure?.message ??
    `The official subject catalogue could not be loaded (HTTP ${response.status}).`;
  const requestId = failure?.requestId ?? failure?.RequestId;
  return requestId ? `${message} Reference: ${requestId}.` : message;
}

function curriculumRequestError(error: unknown, fallback: string): string {
  return error instanceof TypeError
    ? 'Could not reach the curriculum service. Check your connection and retry; no subjects were enrolled.'
    : error instanceof Error
      ? error.message
      : fallback;
}

export default function Register() {
  const [showPassword, setShowPassword] = useState(false);
  const [showConfirmPassword, setShowConfirmPassword] = useState(false);
  const [isLoading, setIsLoading] = useState(false);
  const [countries, setCountries] = useState<CurriculumJurisdiction[]>([]);
  const [frameworks, setFrameworks] = useState<CurriculumFramework[]>([]);
  const [stages, setStages] = useState<CurriculumStage[]>([]);
  const [catalogue, setCatalogue] = useState<FrameworkCatalogue | null>(null);
  const [isLoadingCurriculum, setIsLoadingCurriculum] = useState(false);
  const [curriculumError, setCurriculumError] = useState('');
  const [formData, setFormData] = useState({
    role: 'learner' as 'learner' | 'parent_guardian' | 'teacher' | 'tutor' | 'principal',
    name: '',
    email: '',
    password: '',
    confirmPassword: '',
    phoneNumber: '',
    institutionName: '',
    relationship: '',
    linkedLearnerEmail: '',
    countryCode: '',
    frameworkId: '',
    stageId: '',
    localGradeLabel: '',
    academicYear: new Date().getFullYear(),
    school: '',
    institutionId: '',
    subjectIds: [] as string[],
    agreeToTerms: false
  });

  const { register, user } = useAuth();
  const navigate = useNavigate();
  const [searchParams] = useSearchParams();
  const isManagingSubjects = searchParams.get('mode') === 'manage';
  const today = new Date().toISOString().slice(0, 10);
  const selectedFramework = frameworks.find(framework => framework.frameworkId === formData.frameworkId);
  const approvedSubjects = (catalogue?.subjects ?? []).filter(subject =>
    subject.isSelectable &&
    subject.selectionGroup !== 'fet_second_additional_language' &&
    subject.approvedForSelection &&
    subject.verificationStatus === 'APPROVED_FOR_USE' &&
    (!subject.effectiveFrom || subject.effectiveFrom <= today) &&
    (!subject.effectiveTo || subject.effectiveTo >= today)
  );

  useEffect(() => {
    if (!isManagingSubjects || !user?.id) return;
    let active = true;
    apiFetch(apiUrl(`/api/v1/academic/learner/profile/${encodeURIComponent(user.id)}?academicYear=${new Date().getFullYear()}`))
      .then(async response => {
        if (!response.ok) return null;
        return await response.json() as {
          countryCode?: string;
          frameworkId?: string;
          stageId?: string | null;
          grade?: string;
          academicYear?: number;
          institutionId?: string | null;
          institutionName?: string | null;
          academicPathway?: string;
          subjectIds?: string[];
        };
      })
      .then(profile => {
        if (!active || !profile) return;
        setFormData(prev => ({
          ...prev,
          role: 'learner',
          countryCode: profile.countryCode ?? '',
          frameworkId: profile.frameworkId ?? '',
          stageId: profile.stageId ?? '',
          localGradeLabel: profile.grade ?? '',
          academicYear: profile.academicYear ?? new Date().getFullYear(),
          school: profile.institutionName ?? '',
          institutionId: profile.institutionId ?? '',
          subjectIds: profile.subjectIds ?? []
        }));
      })
      .catch(() => undefined);
    return () => { active = false; };
  }, [isManagingSubjects, user?.id]);

  useEffect(() => {
    let active = true;
    setIsLoadingCurriculum(true);
    apiFetch(apiUrl('/api/v1/academic/curricula/countries'))
      .then(async response => {
        if (!response.ok) throw new Error(await readCatalogueFailure(response));
        return await response.json() as CurriculumJurisdiction[];
      })
      .then(records => { if (active) setCountries(records); })
      .catch(error => {
        if (active) setCurriculumError(curriculumRequestError(error, 'The school-attendance country directory is unavailable.'));
      })
      .finally(() => { if (active) setIsLoadingCurriculum(false); });
    return () => { active = false; };
  }, []);

  useEffect(() => {
    let active = true;
    setFrameworks([]);
    setStages([]);
    setCatalogue(null);
    if (!formData.countryCode) return () => { active = false; };

    setIsLoadingCurriculum(true);
    setCurriculumError('');
    const query = new URLSearchParams({ countryCode: formData.countryCode });
    apiFetch(apiUrl(`/api/v1/academic/curricula/frameworks?${query.toString()}`))
      .then(async response => {
        if (!response.ok) throw new Error(await readCatalogueFailure(response));
        return await response.json() as CurriculumFramework[];
      })
      .then(records => { if (active) setFrameworks(records); })
      .catch(error => {
        if (active) setCurriculumError(curriculumRequestError(error, 'Curriculum frameworks could not be loaded.'));
      })
      .finally(() => { if (active) setIsLoadingCurriculum(false); });
    return () => { active = false; };
  }, [formData.countryCode]);

  useEffect(() => {
    let active = true;
    setStages([]);
    setCatalogue(null);
    if (!formData.frameworkId) return () => { active = false; };

    setIsLoadingCurriculum(true);
    setCurriculumError('');
    apiFetch(apiUrl(`/api/v1/academic/curricula/frameworks/${encodeURIComponent(formData.frameworkId)}/stages`))
      .then(async response => {
        if (!response.ok) throw new Error(await readCatalogueFailure(response));
        return await response.json() as CurriculumStage[];
      })
      .then(records => { if (active) setStages(records); })
      .catch(error => {
        if (active) setCurriculumError(curriculumRequestError(error, 'Curriculum stages could not be loaded.'));
      })
      .finally(() => { if (active) setIsLoadingCurriculum(false); });
    return () => { active = false; };
  }, [formData.frameworkId]);

  useEffect(() => {
    let active = true;
    setCatalogue(null);
    if (!formData.frameworkId || !formData.stageId) return () => { active = false; };

    setIsLoadingCurriculum(true);
    setCurriculumError('');
    apiFetch(apiUrl(`/api/v1/academic/curricula/frameworks/${encodeURIComponent(formData.frameworkId)}/stages/${encodeURIComponent(formData.stageId)}/subjects`))
      .then(async response => {
        if (!response.ok) throw new Error(await readCatalogueFailure(response));
        return await response.json() as FrameworkCatalogue;
      })
      .then(result => { if (active) setCatalogue(result); })
      .catch(error => {
        if (active) setCurriculumError(curriculumRequestError(error, 'The curriculum catalogue could not be loaded.'));
      })
      .finally(() => { if (active) setIsLoadingCurriculum(false); });
    return () => { active = false; };
  }, [formData.frameworkId, formData.stageId]);

  const handleSubjectToggle = (subject: string, checked: boolean) => {
    setFormData(prev => ({
      ...prev,
      subjectIds: checked
        ? [...prev.subjectIds, subject]
        : prev.subjectIds.filter(id => id !== subject)
    }));
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();

    if (!formData.name || !formData.email || !formData.password) {
      toast.error('Please fill in all required fields');
      return;
    }

    if (formData.password !== formData.confirmPassword) {
      toast.error('Passwords do not match');
      return;
    }

    if (formData.password.length < 12) {
      toast.error('Password must be at least 12 characters');
      return;
    }

    if (!formData.agreeToTerms) {
      toast.error('Please agree to the terms and conditions');
      return;
    }

    if (formData.role !== 'learner' && formData.role !== 'parent_guardian' &&
        formData.role !== 'teacher' && formData.role !== 'tutor' && formData.role !== 'principal') {
      toast.error('Select a valid account type.');
      return;
    }

    if ((formData.role === 'teacher' || formData.role === 'principal') && !formData.institutionName.trim()) {
      toast.error('Enter the institution or school name.');
      return;
    }

    if (formData.role === 'parent_guardian' && !formData.relationship.trim()) {
      toast.error('Select your relationship to the learner.');
      return;
    }

    if (formData.role !== 'learner') {
      setIsLoading(true);
      try {
        await register({
          name: formData.name,
          email: formData.email,
          password: formData.password,
          grade: formData.role,
          school: formData.institutionName || undefined,
          countryCode: '',
          frameworkId: '',
          subjectIds: [],
          role: formData.role,
          institutionName: formData.institutionName,
          phoneNumber: formData.phoneNumber,
          relationship: formData.relationship,
          linkedLearnerEmail: formData.linkedLearnerEmail
        });
        toast.success('Account created. Check your email to verify it before signing in.');
        navigate('/login', { replace: true });
      } catch (error) {
        toast.error(error instanceof Error ? error.message : 'Registration failed. Please try again.');
      } finally {
        setIsLoading(false);
      }
      return;
    }

    if (isManagingSubjects && user?.id) {
      if (!formData.countryCode || !formData.frameworkId || !formData.localGradeLabel.trim()) {
        toast.error('Select the school-attendance country, curriculum and grade.');
        return;
      }
      if (stages.length > 0 && !formData.stageId) {
        toast.error('Select the learner’s grade or stage.');
        return;
      }

      setIsLoading(true);
      try {
        const selectedSubjects = (catalogue?.subjects ?? []).filter(subject =>
          formData.subjectIds.includes(subject.subjectId));
        const homeLanguage = selectedSubjects.find(subject => subject.languageLevel === 'Home Language');
        const firstAdditional = selectedSubjects.find(subject => subject.languageLevel === 'First Additional Language');
        const hasTechnicalMathematics = selectedSubjects.some(subject =>
          subject.canonicalSubjectId === 'caps.za.ncs.technical_mathematics');
        const response = await apiFetch(apiUrl('/api/v1/academic/learner/profile/save'), {
          method: 'POST',
          headers: { 'Content-Type': 'application/json' },
          body: JSON.stringify({
            learnerId: user.id,
            country: '',
            countryCode: formData.countryCode,
            curriculum: selectedFramework?.frameworkCode ?? 'CAPS',
            frameworkId: formData.frameworkId,
            grade: formData.localGradeLabel,
            stageId: formData.stageId || null,
            academicYear: formData.academicYear,
            academicPathway: hasTechnicalMathematics ? 'TECHNICAL' : 'ACADEMIC',
            institutionId: formData.institutionId || null,
            institutionName: formData.school || null,
            selectedSubjects: selectedSubjects.map(subject => subject.subjectName),
            subjectIds: formData.subjectIds,
            homeLanguage: homeLanguage?.subjectName ?? '',
            firstAdditionalLanguage: firstAdditional?.subjectName ?? '',
            homeLanguageSubjectId: homeLanguage?.subjectId ?? null,
            firstAdditionalLanguageSubjectId: firstAdditional?.subjectId ?? null,
            preferredCommunicationLanguage: 'English'
          })
        });
        if (!response.ok) {
          const body = await response.json().catch(() => null) as { message?: string } | null;
          throw new Error(body?.message ?? 'Unable to submit the academic subject selection.');
        }
        toast.success('Subject selection submitted. It is pending school/official confirmation.');
        navigate('/learner/dashboard', { replace: true });
      } catch (error) {
        toast.error(error instanceof Error ? error.message : 'Unable to submit the subject selection.');
      } finally {
        setIsLoading(false);
      }
      return;
    }

    if (!formData.countryCode || !formData.frameworkId || !formData.localGradeLabel.trim()) {
      toast.error('Select the school-attendance country and actual curriculum framework, then enter your local grade or stage.');
      return;
    }

    if (stages.length > 0 && !formData.stageId) {
      toast.error('Select the learner’s local grade or stage from this framework.');
      return;
    }

    if (catalogue?.officialEnrollmentAvailable) {
      const selectedStage = stages.find(stage => stage.stageId === formData.stageId);
      const gradeMatch = formData.localGradeLabel.match(/\d+/);
      const grade = selectedStage?.normalizedGrade ?? (gradeMatch ? Number(gradeMatch[0]) : null);
      const selectedSubjects = (catalogue.subjects ?? []).filter(subject =>
        formData.subjectIds.includes(subject.subjectId));
      const countGroup = (group: string) =>
        selectedSubjects.filter(subject => subject.selectionGroup === group).length;

      if (grade !== null && grade >= 4 && grade <= 6) {
        if (formData.subjectIds.length !== 6 ||
            countGroup('home_language') !== 1 ||
            countGroup('first_additional_language') !== 1 ||
            countGroup('intermediate_core') !== 4) {
          toast.error('Grades 4-6 require exactly six subjects: one Home Language, one First Additional Language, Mathematics, Natural Sciences and Technology, Social Sciences and Life Skills.');
          return;
        }
      } else if (grade !== null && grade >= 7 && grade <= 9) {
        if (formData.subjectIds.length !== 9 ||
            countGroup('home_language') !== 1 ||
            countGroup('first_additional_language') !== 1 ||
            countGroup('senior_core') !== 7) {
          toast.error('Grades 7-9 require exactly nine subjects: one Home Language, one First Additional Language and the seven prescribed Senior Phase subjects.');
          return;
        }
      } else if (grade !== null && grade >= 10 && grade <= 12) {
        if (formData.subjectIds.length !== 7 ||
            countGroup('fet_home_language') !== 1 ||
            countGroup('fet_first_additional_language') !== 1 ||
            countGroup('fet_life_orientation') !== 1 ||
            countGroup('fet_mathematics_choice') !== 1 ||
            countGroup('fet_elective') !== 3) {
          toast.error('Grades 10-12 require exactly seven subjects: two languages, one Mathematics pathway, Life Orientation and three approved electives.');
          return;
        }
        const mathematicalLiteracy = selectedSubjects.some(subject =>
          subject.canonicalSubjectId === 'caps.za.ncs.mathematical_literacy');
        const technicalMathematics = selectedSubjects.some(subject =>
          subject.canonicalSubjectId === 'caps.za.ncs.technical_mathematics');
        if (mathematicalLiteracy && technicalMathematics) {
          toast.error('Mathematical Literacy and Technical Mathematics cannot be combined.');
          return;
        }
      } else if (formData.subjectIds.length === 0) {
        toast.error('Select the verified official subjects for this grade before registering.');
        return;
      }
    }

    if (!catalogue?.officialEnrollmentAvailable && formData.subjectIds.length > 0) {
      toast.error('This framework or stage is not approved for official subject enrolment yet.');
      return;
    }

    setIsLoading(true);

    try {
      const registration = await register({
        name: formData.name,
        email: formData.email,
        password: formData.password,
        grade: formData.localGradeLabel.trim(),
        school: formData.school,
        countryCode: formData.countryCode,
        frameworkId: formData.frameworkId,
        stageId: formData.stageId || undefined,
        academicYear: formData.academicYear,
        subjectIds: formData.subjectIds
      });

      if (registration.emailVerificationRequired) {
        toast.success(registration.curriculumPathwayStatus === 'ACTIVE'
          ? 'Account created with verified curriculum enrolments. Check your email to verify it before signing in.'
          : 'Account created. This curriculum pathway is awaiting verification; no official subjects were enrolled. Check your email to verify it.');
        navigate('/login', { replace: true });
      } else {
        toast.success(`Welcome to Lamp of Wisdom™, ${formData.name}!`);
        navigate('/login', { replace: true });
      }
    } catch (error) {
      toast.error(error instanceof Error ? error.message : 'Registration failed. Please try again.');
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <div className="min-h-screen bg-[#F8F6F1] flex items-center justify-center p-4 text-[#11152B]">
      <div className="w-full max-w-3xl py-8">
        <Button
          variant="ghost"
          className="mb-6 text-[#44208C] hover:bg-purple-100"
          onClick={() => navigate('/')}
        >
          <ArrowLeft className="h-4 w-4 mr-2" />
          Back to Home
        </Button>

        <Card className="bg-white border border-slate-200 shadow-xl">
          <CardHeader className="text-center pb-6 border-b border-slate-100">
            <div className="flex justify-center mb-2">
              <Logo size="lg" />
            </div>
            <CardTitle className="text-2xl font-extrabold text-[#11152B]">
              {isManagingSubjects ? 'Manage learner academic profile' : 'Create an account'}
            </CardTitle>
            <p className="text-xs text-slate-500 mt-1">
              Choose the role that matches how you use Lamp of Wisdom.
            </p>
            <div className="mx-auto mt-4 grid max-w-2xl grid-cols-2 gap-2 md:grid-cols-5">
              {[
                ['learner', 'Learner'],
                ['parent_guardian', 'Parent'],
                ['teacher', 'Teacher'],
                ['tutor', 'Tutor'],
                ['principal', 'Principal']
              ].map(([role, label]) => (
                <Button
                  key={role}
                  type="button"
                  variant={formData.role === role ? 'default' : 'outline'}
                  className={formData.role === role ? 'bg-[#44208C] text-white' : ''}
                  onClick={() => setFormData(prev => ({ ...prev, role: role as typeof prev.role }))}
                >
                  {label}
                </Button>
              ))}
            </div>
          </CardHeader>

          <CardContent className="space-y-6 pt-6">
            <form onSubmit={handleSubmit} className="space-y-5">
              <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                <div className="space-y-2">
                  <Label htmlFor="name">Full Name *</Label>
                  <div className="relative">
                    <User className="absolute left-3 top-3 h-4 w-4 text-slate-400" />
                    <Input
                      id="name"
                      type="text"
                      placeholder="Enter your full name"
                      className="pl-10"
                      value={formData.name}
                      onChange={(e) => setFormData(prev => ({ ...prev, name: e.target.value }))}
                      required
                    />
                  </div>
                </div>

                <div className="space-y-2">
                  <Label htmlFor="email">Email Address *</Label>
                  <div className="relative">
                    <Mail className="absolute left-3 top-3 h-4 w-4 text-slate-400" />
                    <Input
                      id="email"
                      type="email"
                      placeholder="Enter your email address"
                      className="pl-10"
                      value={formData.email}
                      onChange={(e) => setFormData(prev => ({ ...prev, email: e.target.value }))}
                      required
                    />
                  </div>
                </div>
              </div>

              <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                <div className="space-y-2">
                  <Label htmlFor="password">Password *</Label>
                  <div className="relative">
                    <Lock className="absolute left-3 top-3 h-4 w-4 text-slate-400" />
                    <Input
                      id="password"
                      type={showPassword ? 'text' : 'password'}
                      placeholder="At least 12 characters"
                      className="pl-10 pr-10"
                      value={formData.password}
                      onChange={(e) => setFormData(prev => ({ ...prev, password: e.target.value }))}
                      required
                    />
                    <Button
                      type="button"
                      variant="ghost"
                      size="sm"
                      className="absolute right-0 top-0 h-full px-3 hover:bg-transparent"
                      onClick={() => setShowPassword(!showPassword)}
                    >
                      {showPassword ? (
                        <EyeOff className="h-4 w-4 text-slate-400" />
                      ) : (
                        <Eye className="h-4 w-4 text-slate-400" />
                      )}
                    </Button>
                  </div>
                </div>

                <div className="space-y-2">
                  <Label htmlFor="confirmPassword">Confirm Password *</Label>
                  <div className="relative">
                    <Lock className="absolute left-3 top-3 h-4 w-4 text-slate-400" />
                    <Input
                      id="confirmPassword"
                      type={showConfirmPassword ? 'text' : 'password'}
                      placeholder="Confirm password"
                      className="pl-10 pr-10"
                      value={formData.confirmPassword}
                      onChange={(e) => setFormData(prev => ({ ...prev, confirmPassword: e.target.value }))}
                      required
                    />
                    <Button
                      type="button"
                      variant="ghost"
                      size="sm"
                      className="absolute right-0 top-0 h-full px-3 hover:bg-transparent"
                      onClick={() => setShowConfirmPassword(!showConfirmPassword)}
                    >
                      {showConfirmPassword ? (
                        <EyeOff className="h-4 w-4 text-slate-400" />
                      ) : (
                        <Eye className="h-4 w-4 text-slate-400" />
                      )}
                    </Button>
                  </div>
                </div>
              </div>

              {formData.role === 'learner' && (
                <div className="space-y-4 rounded-lg border border-purple-100 bg-purple-50/50 p-4">
                  <h4 className="font-bold text-xs text-[#44208C] uppercase tracking-wider">Learner Academic Setup</h4>
                  <p className="text-xs text-slate-600">
                    Choose the country where the learner attends school. Residence, nationality, browser location and language do not determine curriculum.
                  </p>
                  <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                    <div className="space-y-2">
                      <Label htmlFor="country">School-attendance country *</Label>
                      <Select
                        value={formData.countryCode}
                        onValueChange={(countryCode) => setFormData(prev => ({
                          ...prev, countryCode, frameworkId: '', stageId: '', localGradeLabel: '', subjectIds: []
                        }))}
                      >
                        <SelectTrigger id="country"><SelectValue placeholder="Select country" /></SelectTrigger>
                        <SelectContent>
                          {countries.map(country => (
                            <SelectItem key={country.countryCode} value={country.countryCode}>{country.countryName}</SelectItem>
                          ))}
                        </SelectContent>
                      </Select>
                    </div>
                    <div className="space-y-2">
                      <Label htmlFor="framework">Curriculum framework *</Label>
                      <Select
                        value={formData.frameworkId}
                        onValueChange={(frameworkId) => setFormData(prev => ({
                          ...prev, frameworkId, stageId: '', localGradeLabel: '', subjectIds: []
                        }))}
                        disabled={!formData.countryCode || isLoadingCurriculum}
                      >
                        <SelectTrigger id="framework"><SelectValue placeholder="Select the learner’s actual programme" /></SelectTrigger>
                        <SelectContent>
                          {frameworks.map(framework => (
                            <SelectItem key={framework.frameworkId} value={framework.frameworkId}>
                              {framework.frameworkName}{framework.isInternational ? ' (international)' : ''}
                            </SelectItem>
                          ))}
                        </SelectContent>
                      </Select>
                    </div>
                  </div>

                  {formData.countryCode && !isLoadingCurriculum && frameworks.length === 0 && !curriculumError && (
                    <p role="status" className="text-sm text-amber-800">
                      No curriculum framework is currently listed for this school-attendance country. Contact your school or platform support.
                    </p>
                  )}
                  {selectedFramework && (
                    <div className="rounded-md border border-amber-200 bg-amber-50 p-3 text-sm text-amber-950">
                      <strong>{selectedFramework.approvedForEnrollment && selectedFramework.verificationStatus === 'APPROVED_FOR_USE' ? 'Framework verified' : 'Framework awaiting verification'}</strong>
                      <p className="mt-1 text-xs">{selectedFramework.verificationNotes}</p>
                    </div>
                  )}

                  <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                    {stages.length > 0 && (
                      <div className="space-y-2">
                        <Label htmlFor="stage">Local grade / education stage *</Label>
                        <Select
                          value={formData.stageId}
                          onValueChange={(stageId) => {
                            const stage = stages.find(item => item.stageId === stageId);
                            setFormData(prev => ({ ...prev, stageId, localGradeLabel: stage?.localGradeLabel ?? '', subjectIds: [] }));
                          }}
                        >
                          <SelectTrigger id="stage"><SelectValue placeholder="Select local grade or stage" /></SelectTrigger>
                          <SelectContent>
                            {stages.map(stage => (
                              <SelectItem key={stage.stageId} value={stage.stageId}>{stage.localGradeLabel} — {stage.stageName}</SelectItem>
                            ))}
                          </SelectContent>
                        </Select>
                      </div>
                    )}
                    {stages.length === 0 && formData.frameworkId && (
                      <div className="space-y-2">
                        <Label htmlFor="grade">Local grade / class / year *</Label>
                        <Input
                          id="grade"
                          placeholder="Enter the learner’s local grade or class"
                          value={formData.localGradeLabel}
                          onChange={event => setFormData(prev => ({ ...prev, localGradeLabel: event.target.value }))}
                          required
                        />
                      </div>
                    )}
                    <div className="space-y-2">
                      <Label htmlFor="school">School / Institution name</Label>
                      <Input id="school" placeholder="School name, if applicable" value={formData.school} onChange={event => setFormData(prev => ({ ...prev, school: event.target.value }))} />
                    </div>
                    <div className="space-y-2">
                      <Label htmlFor="academicYear">Academic year *</Label>
                      <Input id="academicYear" type="number" min={2000} max={2100} value={formData.academicYear} onChange={event => setFormData(prev => ({ ...prev, academicYear: Number(event.target.value) }))} required />
                    </div>
                  </div>

                  <div className="space-y-2">
                    <Label>
                      Official enrolled subjects
                      {formData.localGradeLabel && (
                        <span className="ml-2 text-[#44208C]">
                          ({formData.subjectIds.length} selected
                          {(() => {
                            const match = formData.localGradeLabel.match(/\d+/);
                            const grade = match ? Number(match[0]) : null;
                            return grade !== null && grade >= 4 && grade <= 6
                              ? ' / 6 required'
                              : grade !== null && grade >= 7 && grade <= 9
                                ? ' / 9 required'
                                : grade !== null && grade >= 10 && grade <= 12
                                  ? ' / 7 required'
                                  : '';
                          })()})
                        </span>
                      )}
                    </Label>
                    {isLoadingCurriculum && <p className="text-sm text-slate-500">Loading curriculum choices...</p>}
                    {curriculumError && <p role="alert" className="text-sm text-red-700">{curriculumError}</p>}
                    {catalogue?.officialEnrollmentAvailable && approvedSubjects.length > 0 && (
                      <div className="grid grid-cols-2 md:grid-cols-3 gap-2 max-h-36 overflow-y-auto p-3 bg-white border rounded-lg">
                        {approvedSubjects.map(subject => (
                          <div key={subject.subjectId} className="flex items-center space-x-2">
                            <Checkbox id={subject.subjectId} checked={formData.subjectIds.includes(subject.subjectId)} onCheckedChange={checked => handleSubjectToggle(subject.subjectId, !!checked)} />
                            <Label htmlFor={subject.subjectId} className="text-xs cursor-pointer">{subject.subjectName}</Label>
                          </div>
                        ))}
                      </div>
                    )}
                  </div>
                </div>
              )}

              {formData.role !== 'learner' && (
                <div className="space-y-4 rounded-lg border border-blue-100 bg-blue-50/60 p-4">
                  <h4 className="text-xs font-bold uppercase tracking-wider text-[#44208C]">
                    {formData.role === 'parent_guardian' && 'Parent / Guardian setup'}
                    {formData.role === 'teacher' && 'Teacher institution setup'}
                    {formData.role === 'tutor' && 'Tutor application setup'}
                    {formData.role === 'principal' && 'Principal / Institution request'}
                  </h4>
                  {(formData.role === 'teacher' || formData.role === 'principal') && (
                    <div className="space-y-2">
                      <Label htmlFor="institutionName">School / Institution name *</Label>
                      <Input id="institutionName" value={formData.institutionName} onChange={event => setFormData(prev => ({ ...prev, institutionName: event.target.value }))} placeholder="Enter the institution name" required />
                    </div>
                  )}
                  {formData.role === 'parent_guardian' && (
                    <div className="grid grid-cols-1 gap-4 md:grid-cols-2">
                      <div className="space-y-2">
                        <Label htmlFor="relationship">Relationship *</Label>
                        <Select value={formData.relationship} onValueChange={relationship => setFormData(prev => ({ ...prev, relationship }))}>
                          <SelectTrigger id="relationship"><SelectValue placeholder="Select relationship" /></SelectTrigger>
                          <SelectContent>
                            <SelectItem value="Parent">Parent</SelectItem>
                            <SelectItem value="Guardian">Guardian</SelectItem>
                            <SelectItem value="Caregiver">Caregiver</SelectItem>
                          </SelectContent>
                        </Select>
                      </div>
                      <div className="space-y-2">
                        <Label htmlFor="linkedLearnerEmail">Learner email (optional)</Label>
                        <Input id="linkedLearnerEmail" type="email" value={formData.linkedLearnerEmail} onChange={event => setFormData(prev => ({ ...prev, linkedLearnerEmail: event.target.value }))} placeholder="learner@example.com" />
                      </div>
                    </div>
                  )}
                  <div className="space-y-2">
                    <Label htmlFor="phoneNumber">Phone number (optional)</Label>
                    <Input id="phoneNumber" value={formData.phoneNumber} onChange={event => setFormData(prev => ({ ...prev, phoneNumber: event.target.value }))} placeholder="+27 ..." />
                  </div>
                  <p className="text-xs text-slate-600">
                    {formData.role === 'parent_guardian' && 'After email verification, sign in and request a verified learner link.'}
                    {formData.role === 'teacher' && 'Your principal or school administrator must enroll and approve this account for the institution.'}
                    {formData.role === 'tutor' && 'After email verification, sign in and submit the tutor application for identity, qualification, and safeguarding review.'}
                    {formData.role === 'principal' && 'Platform approval is required before a principal workspace can become active.'}
                  </p>
                </div>
              )}

              <div className="flex items-center space-x-2 pt-2">
                <Checkbox
                  id="terms"
                  checked={formData.agreeToTerms}
                  onCheckedChange={(checked) => setFormData(prev => ({ ...prev, agreeToTerms: !!checked }))}
                />
                <Label htmlFor="terms" className="text-xs text-slate-600">
                  I agree to the{' '}
                  <Link to="/terms" className="text-[#44208C] hover:underline font-bold">
                    Terms of Service
                  </Link>
                  {' '}and{' '}
                  <Link to="/privacy" className="text-[#44208C] hover:underline font-bold">
                    POPIA Privacy Policy
                  </Link>
                </Label>
              </div>

              <Button
                type="submit"
                className="w-full bg-[#44208C] hover:bg-[#33186B] text-white font-bold py-3 shadow-md"
                disabled={isLoading}
              >
                {isLoading
                  ? 'Creating Account...'
                  : isManagingSubjects
                    ? 'Submit subject selection'
                    : formData.role === 'learner'
                    ? 'Create learner account'
                    : formData.role === 'parent_guardian'
                      ? 'Create parent / guardian account'
                      : formData.role === 'teacher'
                        ? 'Request teacher enrolment'
                        : formData.role === 'tutor'
                          ? 'Create tutor account'
                          : 'Request principal workspace'}
              </Button>
            </form>

            <div className="text-center pt-2">
              <p className="text-xs text-slate-500">
                Already have an account?{' '}
                <Link
                  to="/login"
                  className="text-[#44208C] hover:underline font-bold"
                >
                  Sign in
                </Link>
              </p>
            </div>
          </CardContent>
        </Card>
      </div>
    </div>
  );
}
