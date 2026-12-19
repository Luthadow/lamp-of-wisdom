// Lamp of Wisdom™ — Multi-Role Login Page with Role Selector & Unified Staging Password

import React, { useState } from 'react';
import { Card, CardContent, CardHeader, CardTitle, CardDescription } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { Badge } from '@/components/ui/badge';
import { Eye, EyeOff, Mail, Lock, ArrowLeft, User, BookOpen, GraduationCap, Building2, ShieldCheck, Sparkles } from 'lucide-react';
import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '@/contexts/AuthContext';
import { toast } from 'sonner';
import Logo from '@/components/ui/logo';

type RoleType = 'parent' | 'learner' | 'teacher' | 'principal' | 'tutor' | 'owner';

interface RoleOption {
  id: RoleType;
  title: string;
  description: string;
  icon: React.ElementType;
  demoEmail: string;
  badgeColor: string;
}

const ROLES: RoleOption[] = [
  {
    id: 'parent',
    title: 'Parent / Guardian',
    description: 'Monitor child academic progress',
    icon: User,
    demoEmail: 'demo.parent@lampofwisdom.com',
    badgeColor: 'bg-amber-100 text-amber-800 border-amber-300'
  },
  {
    id: 'learner',
    title: 'Learner / Scholar',
    description: 'Access AI tutoring, quizzes & books',
    icon: GraduationCap,
    demoEmail: 'demo.learner@lampofwisdom.com',
    badgeColor: 'bg-purple-100 text-[#44208C] border-purple-300'
  },
  {
    id: 'teacher',
    title: 'Teacher / Educator',
    description: 'Manage classes, gradebooks & roster',
    icon: BookOpen,
    demoEmail: 'demo.teacher@lampofwisdom.com',
    badgeColor: 'bg-blue-100 text-blue-800 border-blue-300'
  },
  {
    id: 'principal',
    title: 'Principal / School Admin',
    description: 'Institutional oversight & reporting',
    icon: Building2,
    demoEmail: 'demo.principal@lampofwisdom.com',
    badgeColor: 'bg-emerald-100 text-emerald-800 border-emerald-300'
  },
  {
    id: 'tutor',
    title: 'Live Tutor',
    description: 'Host WebRTC live tutoring sessions',
    icon: Sparkles,
    demoEmail: 'demo.tutor@lampofwisdom.com',
    badgeColor: 'bg-indigo-100 text-indigo-800 border-indigo-300'
  },
  {
    id: 'owner',
    title: 'Super Admin / Owner',
    description: 'Executive command & platform governance',
    icon: ShieldCheck,
    demoEmail: 'owner@lampofwisdom.com',
    badgeColor: 'bg-red-100 text-red-800 border-red-300'
  }
];

const UNIFIED_PASSWORD = 'Rluthando@1234';

export default function Login() {
  const [selectedRole, setSelectedRole] = useState<RoleType>('learner');
  const [showPassword, setShowPassword] = useState(false);
  const [isLoading, setIsLoading] = useState(false);
  const [formData, setFormData] = useState({
    email: 'demo.learner@lampofwisdom.com',
    password: UNIFIED_PASSWORD
  });

  const { login } = useAuth();
  const navigate = useNavigate();

  const handleSelectRole = (role: RoleOption) => {
    setSelectedRole(role.id);
    setFormData({
      email: role.demoEmail,
      password: UNIFIED_PASSWORD
    });
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();

    if (!formData.email || !formData.password) {
      toast.error('Please fill in all fields');
      return;
    }

    setIsLoading(true);

    try {
      const destination = await login(formData.email, formData.password, selectedRole);
      toast.success('Successfully authenticated! Redirecting to dashboard...');
      navigate(destination, { replace: true });
    } catch (error) {
      toast.error(error instanceof Error ? error.message : 'Login failed. Please try again.');
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <div className="min-h-screen bg-[#F8F6F1] flex items-center justify-center p-4 sm:p-6 font-sans text-[#11152B]">
      <div className="w-full max-w-2xl space-y-6">
        <Button
          variant="ghost"
          className="mb-2 text-slate-700 hover:text-[#44208C]"
          onClick={() => navigate('/')}
        >
          <ArrowLeft className="h-4 w-4 mr-2" />
          Back to Home
        </Button>

        <Card className="bg-white border-slate-200 shadow-xl rounded-2xl overflow-hidden">
          <CardHeader className="text-center pb-4 border-b border-slate-100 bg-slate-50/50">
            <div className="flex justify-center mb-3">
              <Logo size="lg" />
            </div>
            <CardTitle className="text-2xl font-extrabold text-[#11152B]">
              Sign In to Lamp of Wisdom™
            </CardTitle>
            <CardDescription className="text-xs text-slate-600">
              Select your role below. Unified Staging Password: <span className="font-mono font-bold text-amber-700">Rluthando@1234</span>
            </CardDescription>
          </CardHeader>

          <CardContent className="p-6 sm:p-8 space-y-6">
            {/* Role Selector Grid (6 Roles) */}
            <div className="space-y-2">
              <Label className="text-xs font-bold uppercase tracking-wider text-slate-500">
                1. Select Role & Staging Account
              </Label>
              <div className="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-3 gap-3">
                {ROLES.map((role) => {
                  const Icon = role.icon;
                  const isSelected = selectedRole === role.id;
                  return (
                    <button
                      key={role.id}
                      type="button"
                      onClick={() => handleSelectRole(role)}
                      className={`flex flex-col items-start p-3 rounded-xl border text-left transition-all duration-150 ${
                        isSelected
                          ? 'border-[#44208C] bg-purple-50/80 shadow-sm ring-2 ring-[#44208C]/20'
                          : 'border-slate-200 bg-white hover:border-slate-300 hover:bg-slate-50'
                      }`}
                    >
                      <div className="flex items-center justify-between w-full mb-1.5">
                        <div className={`p-2 rounded-lg ${isSelected ? 'bg-[#44208C] text-white' : 'bg-slate-100 text-slate-700'}`}>
                          <Icon className="h-4 w-4" />
                        </div>
                        <Badge className={`text-[10px] font-bold ${role.badgeColor}`}>
                          {role.id.toUpperCase()}
                        </Badge>
                      </div>
                      <span className="text-xs font-extrabold text-[#11152B]">{role.title}</span>
                      <span className="text-[10px] text-slate-500 line-clamp-1 mt-0.5">{role.description}</span>
                    </button>
                  );
                })}
              </div>
            </div>

            {/* Login Form */}
            <form onSubmit={handleSubmit} className="space-y-4 pt-2 border-t border-slate-100">
              <Label className="text-xs font-bold uppercase tracking-wider text-slate-500">
                2. Enter Staging Credentials (Password: Rluthando@1234)
              </Label>
              <div className="space-y-2">
                <Label htmlFor="email" className="text-xs font-semibold">Email Address</Label>
                <div className="relative">
                  <Mail className="absolute left-3 top-3 h-4 w-4 text-slate-400" />
                  <Input
                    id="email"
                    type="email"
                    placeholder="Enter email"
                    className="pl-10 text-xs"
                    value={formData.email}
                    onChange={(e) => setFormData(prev => ({ ...prev, email: e.target.value }))}
                    required
                  />
                </div>
              </div>

              <div className="space-y-2">
                <Label htmlFor="password" classname="text-xs font-semibold">Password</Label>
                <div className="relative">
                  <Lock className="absolute left-3 top-3 h-4 w-4 text-slate-400" />
                  <Input
                    id="password"
                    type={showPassword ? 'text' : 'password'}
                    placeholder="Enter password"
                    className="pl-10 pr-10 text-xs"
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

              <Button
                type="submit"
                className="w-full bg-[#44208C] hover:bg-[#33186B] text-white font-extrabold text-sm py-2.5 rounded-xl shadow-md transition-all"
                disabled={isLoading}
              >
                {isLoading ? 'Authenticating...' : `Sign In as ${ROLES.find(r => r.id === selectedRole)?.title}`}
              </Button>
            </form>

            <div className="text-center pt-2">
              <span className="text-xs text-slate-500">
                Don't have an account?{' '}
                <Link to="/register" className="text-[#44208C] font-bold hover:underline">
                  Register here
                </Link>
              </span>
            </div>
          </CardContent>
        </Card>
      </div>
    </div>
  );
}
