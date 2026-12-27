import React, { useEffect, useState } from 'react';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select';
import { Checkbox } from '@/components/ui/checkbox';
import { Eye, EyeOff, Mail, Lock, User, ArrowLeft } from 'lucide-react';
import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '@/contexts/AuthContext';
import { toast } from 'sonner';
import Logo from '@/components/ui/logo';
import { apiFetch, apiUrl } from '@/lib/api';

const GRADES = [
  'Grade 4', 'Grade 5', 'Grade 6', 'Grade 7', 'Grade 8', 'Grade 9',
  'Grade 10', 'Grade 11', 'Grade 12'
];

interface CurriculumSubjectRecord {
  subjectId: string;
  subjectName: string;
  category: string;
  phase: string;
  grade: number;
  isSelectable: boolean;
  verificationStatus: string;
  effectiveFrom: string | null;
  effectiveTo: string | null;
  approvedForSelection: boolean;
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

export default function Register() {
  const [showPassword, setShowPassword] = useState(false);
  const [showConfirmPassword, setShowConfirmPassword] = useState(false);
  const [isLoading, setIsLoading] = useState(false);
  const [isLoadingSubjects, setIsLoadingSubjects] = useState(false);
  const [subjectCatalogue, setSubjectCatalogue] = useState<CurriculumSubjectRecord[]>([]);
  const [subjectCatalogueError, setSubjectCatalogueError] = useState('');
  const [formData, setFormData] = useState({
    name: '',
    email: '',
    password: '',
    confirmPassword: '',
    grade: '',
    school: '',
    subjectIds: [] as string[],
    agreeToTerms: false
  });

  const { register } = useAuth();
  const navigate = useNavigate();
  const gradeNumber = Number(formData.grade.replace('Grade ', ''));
  const today = new Date().toISOString().slice(0, 10);
  const approvedSubjects = subjectCatalogue.filter(subject =>
    subject.isSelectable &&
    subject.approvedForSelection &&
    subject.verificationStatus === 'APPROVED_FOR_USE' &&
    (!subject.effectiveFrom || subject.effectiveFrom <= today) &&
    (!subject.effectiveTo || subject.effectiveTo >= today)
  );

  useEffect(() => {
    let active = true;

    if (!gradeNumber) {
      setSubjectCatalogue([]);
      setSubjectCatalogueError('');
      setIsLoadingSubjects(false);
      return () => { active = false; };
    }

    setIsLoadingSubjects(true);
    setSubjectCatalogueError('');
    const catalogueQuery = new URLSearchParams({
      country: 'South Africa',
      educationSystem: 'South African National Curriculum Statement (NCS)',
      curriculum: 'CAPS',
      grade: String(gradeNumber)
    });
    apiFetch(apiUrl(`/api/v1/academic/subjects?${catalogueQuery.toString()}`))
      .then(async response => {
        if (!response.ok) {
          throw new Error(await readCatalogueFailure(response));
        }
        return await response.json() as CurriculumSubjectRecord[];
      })
      .then(records => {
        if (active) setSubjectCatalogue(records);
      })
      .catch(error => {
        if (active) {
          setSubjectCatalogue([]);
          setSubjectCatalogueError(
            error instanceof TypeError
              ? 'Could not reach the official CAPS catalogue. Check your connection and retry; no subjects were enrolled.'
              : error instanceof Error
                ? error.message
                : 'The official CAPS catalogue is unavailable. Retry later; no subjects were enrolled.'
          );
        }
      })
      .finally(() => {
        if (active) setIsLoadingSubjects(false);
      });

    return () => { active = false; };
  }, [gradeNumber]);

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

    if (!formData.grade || formData.subjectIds.length === 0) {
      toast.error('Select your grade and all required official subjects before registering.');
      return;
    }

    if (approvedSubjects.length === 0) {
      toast.error("Official subject enrolment is unavailable until this grade's CAPS catalogue is verified.");
      return;
    }

    setIsLoading(true);

    try {
      const registration = await register({
        name: formData.name,
        email: formData.email,
        password: formData.password,
        grade: formData.grade,
        school: formData.school,
        country: 'South Africa',
        educationSystem: 'South African National Curriculum Statement (NCS)',
        curriculum: 'CAPS',
        academicYear: new Date().getFullYear(),
        subjectIds: formData.subjectIds
      });

      if (registration.emailVerificationRequired) {
        toast.success('Account created. Check your email to verify it before signing in.');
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
              Create a learner account
            </CardTitle>
            <p className="text-xs text-slate-500 mt-1">
              New public accounts are learner accounts. Additional roles require platform approval.
            </p>
            <div className="mx-auto mt-4 max-w-2xl rounded-lg border border-blue-100 bg-blue-50 p-3 text-left text-xs text-slate-700">
              <h2 className="font-bold text-blue-950">How staff roles are enrolled</h2>
              <ul className="mt-2 space-y-1">
                <li><strong>Teacher:</strong> create and verify an account; your principal or school administrator enrolls you in the school.</li>
                <li><strong>Tutor:</strong> create an account, sign in, then submit an application from the Tutor Application page.</li>
                <li><strong>Principal / school administrator:</strong> there is no public signup; request an approved institution workspace from the platform administrator.</li>
              </ul>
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

              <div className="space-y-4 p-4 bg-purple-50/50 border border-purple-100 rounded-lg">
                  <h4 className="font-bold text-xs text-[#44208C] uppercase tracking-wider">Learner Academic Setup</h4>
                  <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                    <div className="space-y-2">
                      <Label htmlFor="grade">Grade Level *</Label>
                      <Select value={formData.grade} onValueChange={(value) => setFormData(prev => ({ ...prev, grade: value, subjectIds: [] }))}>
                        <SelectTrigger>
                          <SelectValue placeholder="Select grade level" />
                        </SelectTrigger>
                        <SelectContent>
                          {GRADES.map(grade => (
                            <SelectItem key={grade} value={grade}>{grade}</SelectItem>
                          ))}
                        </SelectContent>
                      </Select>
                    </div>

                    <div className="space-y-2">
                      <Label htmlFor="school">School / Institution</Label>
                      <Input
                        id="school"
                        placeholder="e.g. Parktown Boys' High"
                        value={formData.school}
                        onChange={(e) => setFormData(prev => ({ ...prev, school: e.target.value }))}
                      />
                    </div>
                  </div>

                  <div className="space-y-2">
                    <Label>Official enrolled subjects *</Label>
                    <p className="text-xs text-slate-600">
                      Subject choices are loaded from the CAPS catalogue for your selected grade. Only verified and approved subjects can be enrolled.
                    </p>
                    {isLoadingSubjects && <p className="text-sm text-slate-500">Loading grade-specific CAPS subjects...</p>}
                    {subjectCatalogueError && <p role="alert" className="text-sm text-red-700">{subjectCatalogueError}</p>}
                    {!isLoadingSubjects && !subjectCatalogueError && gradeNumber > 0 && approvedSubjects.length === 0 && (
                      <p role="status" className="text-sm text-amber-800">
                        The Grade {gradeNumber} catalogue contains provisional records awaiting DBE verification. They cannot be selected for official enrolment yet.
                      </p>
                    )}
                    <div className="grid grid-cols-2 md:grid-cols-3 gap-2 max-h-36 overflow-y-auto p-3 bg-white border rounded-lg">
                      {approvedSubjects.map(subject => (
                        <div key={subject.subjectId} className="flex items-center space-x-2">
                          <Checkbox
                            id={subject.subjectId}
                            checked={formData.subjectIds.includes(subject.subjectId)}
                            onCheckedChange={(checked) => handleSubjectToggle(subject.subjectId, !!checked)}
                          />
                          <Label htmlFor={subject.subjectId} className="text-xs cursor-pointer">
                            {subject.subjectName}
                          </Label>
                        </div>
                      ))}
                    </div>
                  </div>
              </div>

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
                {isLoading ? 'Creating Account...' : 'Create learner account'}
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
