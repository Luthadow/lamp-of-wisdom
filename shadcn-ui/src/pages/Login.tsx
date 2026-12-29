// Lamp of Wisdom™ — Multi-Role Login Page with Role Selector & Unified Staging Password

import React, { useState } from 'react';
import { Card, CardContent, CardHeader, CardTitle, CardDescription } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { Eye, EyeOff, Mail, Lock, ArrowLeft } from 'lucide-react';
import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '@/contexts/AuthContext';
import { toast } from 'sonner';
import Logo from '@/components/ui/logo';

export default function Login() {
  const [showPassword, setShowPassword] = useState(false);
  const [isLoading, setIsLoading] = useState(false);
  const [isMfaLoading, setIsMfaLoading] = useState(false);
  const [mfaCode, setMfaCode] = useState('');
  const [recoveryCodes, setRecoveryCodes] = useState<string[]>([]);
  const [recoveryDestination, setRecoveryDestination] = useState('');
  const [formData, setFormData] = useState({
    email: '',
    password: ''
  });

  const { login, mfaChallenge, mfaEnrollment, verifyMfa } = useAuth();
  const navigate = useNavigate();

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();

    if (!formData.email || !formData.password) {
      toast.error('Please fill in all fields');
      return;
    }

    setIsLoading(true);

    try {
      const destination = await login(formData.email, formData.password);
      if (destination) {
        toast.success('Successfully authenticated! Redirecting to dashboard...');
        navigate(destination, { replace: true });
      }
    } catch (error) {
      toast.error(error instanceof Error ? error.message : 'Login failed. Please try again.');
    } finally {
      setIsLoading(false);
    }
  };

  const handleMfaSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setIsMfaLoading(true);
    try {
      const result = await verifyMfa(mfaCode);
      if (result.recoveryCodes.length > 0) {
        setRecoveryCodes(result.recoveryCodes);
        setRecoveryDestination(result.destination);
      } else {
        navigate(result.destination, { replace: true });
      }
    } catch (error) {
      toast.error(error instanceof Error ? error.message : 'MFA verification failed.');
    } finally {
      setIsMfaLoading(false);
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
              Sign in with your account credentials. Your role is assigned by the platform.
            </CardDescription>
          </CardHeader>

          <CardContent className="p-6 sm:p-8 space-y-6">
            {!mfaChallenge && <form onSubmit={handleSubmit} className="space-y-4 pt-2 border-t border-slate-100">
              <Label className="text-xs font-bold uppercase tracking-wider text-slate-500">
                Account credentials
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
                <Label htmlFor="password" className="text-xs font-semibold">Password</Label>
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

              <div className="text-right">
                <Link to="/forgot-password" className="text-xs font-semibold text-[#44208C] hover:underline">
                  Forgot your password?
                </Link>
              </div>

              <Button
                type="submit"
                className="w-full bg-[#44208C] hover:bg-[#33186B] text-white font-extrabold text-sm py-2.5 rounded-xl shadow-md transition-all"
                disabled={isLoading}
              >
                {isLoading ? 'Authenticating...' : 'Sign In'}
              </Button>
            </form>}

            {mfaChallenge && recoveryCodes.length === 0 && (
              <form onSubmit={handleMfaSubmit} className="space-y-4 pt-4 border-t border-slate-100">
                <div className="space-y-1">
                  <h2 className="font-bold text-[#11152B]">
                    {mfaChallenge.enrollmentRequired ? 'Set up an authenticator' : 'Verify your identity'}
                  </h2>
                  <p className="text-sm text-slate-600">
                    {mfaChallenge.enrollmentRequired
                      ? 'Add Lamp of Wisdom to an authenticator app with the setup key, then enter the six-digit code.'
                      : 'Enter the current six-digit code from your authenticator app or a recovery code.'}
                  </p>
                </div>
                {mfaEnrollment && (
                  <div className="space-y-2 rounded-lg border bg-slate-50 p-3 text-sm">
                    <Label htmlFor="authenticator-key">Authenticator setup key</Label>
                    <code id="authenticator-key" className="block break-all select-all font-mono">
                      {mfaEnrollment.sharedKey}
                    </code>
                    <a className="text-[#44208C] underline" href={mfaEnrollment.authenticatorUri}>
                      Open authenticator app
                    </a>
                  </div>
                )}
                <div className="space-y-2">
                  <Label htmlFor="mfa-code">Authenticator or recovery code</Label>
                  <Input
                    id="mfa-code"
                    inputMode="numeric"
                    autoComplete="one-time-code"
                    value={mfaCode}
                    onChange={(event) => setMfaCode(event.target.value)}
                    required
                    disabled={isMfaLoading}
                  />
                </div>
                <Button type="submit" className="w-full bg-[#44208C] hover:bg-[#33186B] text-white" disabled={isMfaLoading}>
                  {isMfaLoading ? 'Verifying...' : 'Verify and continue'}
                </Button>
              </form>
            )}

            {recoveryCodes.length > 0 && (
              <div className="space-y-4 rounded-lg border border-amber-300 bg-amber-50 p-4">
                <div>
                  <h2 className="font-bold text-[#11152B]">Save your recovery codes</h2>
                  <p className="text-sm text-slate-700">Each code can be used once if you lose access to your authenticator.</p>
                </div>
                <div className="grid grid-cols-2 gap-2 font-mono text-sm">
                  {recoveryCodes.map((code) => <code key={code}>{code}</code>)}
                </div>
                <Button
                  type="button"
                  className="w-full bg-[#44208C] text-white"
                  onClick={() => navigate(recoveryDestination, { replace: true })}
                >
                  Continue
                </Button>
              </div>
            )}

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
