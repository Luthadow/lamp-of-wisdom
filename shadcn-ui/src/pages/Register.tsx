import React, { useState } from 'react';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select';
import { Checkbox } from '@/components/ui/checkbox';
import { Eye, EyeOff, Mail, Lock, User, ArrowLeft, GraduationCap, School, ShieldCheck, Heart, BookOpen, Building2 } from 'lucide-react';
import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '@/contexts/AuthContext';
import { toast } from 'sonner';
import Logo from '@/components/ui/logo';

const ROLES = [
  { id: 'learner', title: 'Learner / Student', description: 'Access AI Voice Tutors, Exams, Photo Solver & Study Rooms', icon: GraduationCap },
  { id: 'parent', title: 'Parent / Guardian', description: 'Monitor children academic progress, attendance & mastery', icon: Heart },
  { id: 'teacher', title: 'Teacher', description: 'Class management, lesson plans & AI material approval', icon: BookOpen },
  { id: 'tutor', title: 'Independent Tutor', description: 'LiveKit live classrooms & professional session tutoring', icon: ShieldCheck },
  { id: 'principal', title: 'School Principal / Admin', description: 'Institutional management, staff & grade enrolment', icon: Building2 },
  { id: 'district_user', title: 'District & Governance User', description: 'School performance analytics & district oversight', icon: School },
];

const GRADES = [
  'Grade 4', 'Grade 5', 'Grade 6', 'Grade 7', 'Grade 8', 'Grade 9',
  'Grade 10', 'Grade 11', 'Grade 12', 'University', 'Other'
];

const SUBJECTS = [
  'Mathematics', 'Physical Sciences', 'Life Sciences', 'English',
  'Afrikaans', 'History', 'Geography', 'Accounting', 'Business Studies',
  'Economics', 'Information Technology', 'Life Orientation'
];

export default function Register() {
  const [showPassword, setShowPassword] = useState(false);
  const [showConfirmPassword, setShowConfirmPassword] = useState(false);
  const [isLoading, setIsLoading] = useState(false);
  const [selectedRole, setSelectedRole] = useState('learner');
  const [formData, setFormData] = useState({
    name: '',
    email: '',
    password: '',
    confirmPassword: '',
    grade: 'Grade 11',
    school: '',
    childAccountNumber: '',
    institutionName: '',
    subjects: [] as string[],
    agreeToTerms: false
  });

  const { register } = useAuth();
  const navigate = useNavigate();

  const handleSubjectToggle = (subject: string, checked: boolean) => {
    setFormData(prev => ({
      ...prev,
      subjects: checked
        ? [...prev.subjects, subject]
        : prev.subjects.filter(s => s !== subject)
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

    if (formData.password.length < 6) {
      toast.error('Password must be at least 6 characters');
      return;
    }

    if (!formData.agreeToTerms) {
      toast.error('Please agree to the terms and conditions');
      return;
    }

    setIsLoading(true);

    try {
      await register({
        name: formData.name,
        email: formData.email,
        password: formData.password,
        grade: formData.grade,
        school: formData.school || formData.institutionName,
        subjects: formData.subjects,
        role: selectedRole
      });

      toast.success(`Welcome to Lamp of Wisdom™, ${formData.name}!`);

      // Role-aware redirect
      if (selectedRole === 'parent') {
        navigate('/parent-connect', { replace: true });
      } else if (selectedRole === 'teacher') {
        navigate('/content-manager', { replace: true });
      } else if (selectedRole === 'tutor') {
        navigate('/study-room', { replace: true });
      } else if (selectedRole === 'principal') {
        navigate('/school-admin', { replace: true });
      } else if (selectedRole === 'district_user') {
        navigate('/governance', { replace: true });
      } else {
        navigate('/dashboard', { replace: true });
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
              Multi-Role Identity & Account Registration
            </CardTitle>
            <p className="text-xs text-slate-500 mt-1">
              Select your role to join the Lamp of Wisdom™ Unified Education Ecosystem
            </p>
          </CardHeader>

          <CardContent className="space-y-6 pt-6">
            <form onSubmit={handleSubmit} className="space-y-5">
              {/* Role Selection Grid */}
              <div className="space-y-2">
                <Label className="font-bold text-[#11152B]">Select Account Role *</Label>
                <div className="grid grid-cols-1 md:grid-cols-2 gap-3">
                  {ROLES.map((role) => (
                    <div
                      key={role.id}
                      onClick={() => setSelectedRole(role.id)}
                      className={`p-3 rounded-lg border-2 cursor-pointer transition-all flex items-start gap-3 ${
                        selectedRole === role.id
                          ? 'border-[#44208C] bg-purple-50/60 shadow-sm'
                          : 'border-slate-200 hover:border-slate-300 bg-white'
                      }`}
                    >
                      <div className={`p-2 rounded-lg ${selectedRole === role.id ? 'bg-[#44208C] text-white' : 'bg-slate-100 text-slate-600'}`}>
                        <role.icon className="h-5 w-5" />
                      </div>
                      <div className="space-y-0.5">
                        <p className="font-bold text-sm text-[#11152B]">{role.title}</p>
                        <p className="text-[11px] text-slate-500 leading-tight">{role.description}</p>
                      </div>
                    </div>
                  ))}
                </div>
              </div>

              {/* Standard Credentials */}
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
                      placeholder="Create password"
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

              {/* Role Specific Fields */}
              {selectedRole === 'learner' && (
                <div className="space-y-4 p-4 bg-purple-50/50 border border-purple-100 rounded-lg">
                  <h4 className="font-bold text-xs text-[#44208C] uppercase tracking-wider">Learner Academic Setup</h4>
                  <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                    <div className="space-y-2">
                      <Label htmlFor="grade">Grade Level *</Label>
                      <Select value={formData.grade} onValueChange={(value) => setFormData(prev => ({ ...prev, grade: value }))}>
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
                    <Label>Subjects of Interest</Label>
                    <div className="grid grid-cols-2 md:grid-cols-3 gap-2 max-h-36 overflow-y-auto p-3 bg-white border rounded-lg">
                      {SUBJECTS.map(subject => (
                        <div key={subject} className="flex items-center space-x-2">
                          <Checkbox
                            id={subject}
                            checked={formData.subjects.includes(subject)}
                            onCheckedChange={(checked) => handleSubjectToggle(subject, !!checked)}
                          />
                          <Label htmlFor={subject} className="text-xs cursor-pointer">
                            {subject}
                          </Label>
                        </div>
                      ))}
                    </div>
                  </div>
                </div>
              )}

              {selectedRole === 'tutor' && (
                <div className="space-y-3 p-4 bg-amber-50/70 border border-amber-300 rounded-lg text-xs text-[#11152B]">
                  <div className="flex items-center gap-2 font-bold text-amber-900 border-b border-amber-200 pb-2">
                    <ShieldCheck className="h-4 w-4 text-amber-700" />
                    Nkanyezi Tech Solutions — Tutor Tax Responsibility & Statutory Compliance Disclosure
                  </div>
                  <p className="text-slate-700 leading-relaxed text-[11px]">
                    <strong>Independent Tax Obligations:</strong> Each tutor is independently responsible for their own tax affairs and statutory compliance (Income Tax, VAT, Provisional Tax) arising from income earned through Lamp of Wisdom™, a product of Nkanyezi Tech Solutions.
                  </p>
                  <p className="text-slate-700 leading-relaxed text-[11px]">
                    Nkanyezi Tech Solutions does not manage, administer, or pay tutors' personal or business taxes on their behalf unless required by applicable law.
                  </p>
                </div>
              )}

              {selectedRole === 'parent' && (
                <div className="space-y-3 p-4 bg-amber-50/50 border border-amber-200 rounded-lg">
                  <h4 className="font-bold text-xs text-amber-900 uppercase tracking-wider">Parent / Guardian Learner Linking</h4>
                  <div className="space-y-2">
                    <Label htmlFor="childAccountNumber">Child's Lamp Account Number (Optional)</Label>
                    <Input
                      id="childAccountNumber"
                      placeholder="e.g. LRN-2026-9981"
                      value={formData.childAccountNumber}
                      onChange={(e) => setFormData(prev => ({ ...prev, childAccountNumber: e.target.value }))}
                    />
                    <p className="text-[11px] text-slate-500">
                      Enter your child's Lamp Account Number to link accounts immediately. You can also link children anytime from Parent Connect.
                    </p>
                  </div>
                </div>
              )}

              {(selectedRole === 'teacher' || selectedRole === 'principal' || selectedRole === 'tutor' || selectedRole === 'district_user') && (
                <div className="space-y-3 p-4 bg-blue-50/50 border border-blue-200 rounded-lg">
                  <h4 className="font-bold text-xs text-blue-900 uppercase tracking-wider">Institutional & Professional Details</h4>
                  <div className="space-y-2">
                    <Label htmlFor="institutionName">School / Institution / District Name *</Label>
                    <Input
                      id="institutionName"
                      placeholder="Enter institution or school name"
                      value={formData.institutionName}
                      onChange={(e) => setFormData(prev => ({ ...prev, institutionName: e.target.value }))}
                    />
                  </div>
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
                {isLoading ? 'Creating Account...' : `Register as ${ROLES.find(r => r.id === selectedRole)?.title}`}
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
