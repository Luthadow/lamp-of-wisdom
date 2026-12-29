import { FormEvent, useEffect, useRef, useState } from 'react';
import { Link, useLocation, useNavigate } from 'react-router-dom';
import { ArrowLeft, Mail } from 'lucide-react';
import { toast } from 'sonner';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import Logo from '@/components/ui/logo';
import { apiFetch, apiUrl } from '@/lib/api';

type AccountEmailActionMode = 'verify' | 'reset' | 'request-reset';

export default function AccountEmailAction({ mode }: { mode: AccountEmailActionMode }) {
  const location = useLocation();
  const navigate = useNavigate();
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [confirmation, setConfirmation] = useState('');
  const [status, setStatus] = useState<'idle' | 'loading' | 'success' | 'error'>('idle');
  const [message, setMessage] = useState('');
  const submittedVerification = useRef(false);
  const token = new URLSearchParams(location.hash.slice(1)).get('token') ?? '';

  useEffect(() => {
    if (mode !== 'verify' || submittedVerification.current) return;
    submittedVerification.current = true;
    if (!token) {
      setStatus('error');
      setMessage('This verification link is missing its one-time token. Request another verification email.');
      return;
    }

    void submitToken('/api/v1/auth/email-verification/confirm', { token }, 'Your email is verified. Your account is active.');
  }, [mode, token]);

  const submitToken = async (
    endpoint: string,
    body: Record<string, string>,
    successMessage: string
  ) => {
    setStatus('loading');
    setMessage('');
    try {
      const response = await apiFetch(apiUrl(endpoint), {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(body)
      });
      if (!response.ok) {
        throw new Error(response.status === 400
          ? 'This link is invalid, expired, or has already been used.'
          : `The request failed with HTTP ${response.status}.`);
      }

      setStatus('success');
      setMessage(successMessage);
    } catch (error) {
      setStatus('error');
      setMessage(error instanceof Error ? error.message : 'The request could not be completed.');
    }
  };

  const submitRequest = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    if (mode === 'reset' && !token) {
      setStatus('error');
      setMessage('This password-reset link is missing its one-time token. Request another email.');
      return;
    }
    if (mode === 'reset' && password !== confirmation) {
      setStatus('error');
      setMessage('The passwords do not match.');
      return;
    }

    if (mode === 'request-reset') {
      await submitToken(
        '/api/v1/auth/password-recovery/request',
        { email },
        'If the account exists, password recovery instructions have been queued.'
      );
      return;
    }

    await submitToken(
      '/api/v1/auth/password-recovery/confirm',
      { token, newPassword: password },
      'Your password has been reset. You can now sign in.'
    );
  };

  const isFormMode = mode !== 'verify';
  const title = mode === 'verify'
    ? 'Verify your email'
    : mode === 'reset'
      ? 'Reset your password'
      : 'Password recovery';

  return (
    <div className="flex min-h-screen items-center justify-center bg-[#F8F6F1] p-4 text-[#11152B]">
      <div className="w-full max-w-lg space-y-5">
        <Button variant="ghost" onClick={() => navigate('/login')}>
          <ArrowLeft className="mr-2 h-4 w-4" /> Back to sign in
        </Button>
        <Card className="border-slate-200 bg-white shadow-xl">
          <CardHeader className="border-b border-slate-100 text-center">
            <div className="mb-2 flex justify-center"><Logo size="lg" /></div>
            <CardTitle>{title}</CardTitle>
            <CardDescription>
              {mode === 'verify'
                ? 'Confirming the secure, single-use verification link.'
                : mode === 'reset'
                  ? 'Choose a new password for your account.'
                  : 'Enter your account email. If it exists, recovery instructions will be sent.'}
            </CardDescription>
          </CardHeader>
          <CardContent className="space-y-4 p-6">
            {isFormMode && status !== 'success' && (
              <form className="space-y-4" onSubmit={(event) => void submitRequest(event)}>
                {mode === 'request-reset' ? (
                  <div className="space-y-2">
                    <Label htmlFor="recovery-email">Email address</Label>
                    <div className="relative">
                      <Mail className="absolute left-3 top-3 h-4 w-4 text-slate-400" />
                      <Input
                        id="recovery-email"
                        type="email"
                        autoComplete="email"
                        className="pl-10"
                        value={email}
                        onChange={(event) => setEmail(event.target.value)}
                        required
                      />
                    </div>
                  </div>
                ) : (
                  <>
                    <div className="space-y-2">
                      <Label htmlFor="new-password">New password</Label>
                      <Input
                        id="new-password"
                        type="password"
                        autoComplete="new-password"
                        minLength={12}
                        maxLength={128}
                        value={password}
                        onChange={(event) => setPassword(event.target.value)}
                        required
                      />
                      <p className="text-xs text-slate-500">Use at least 12 characters.</p>
                    </div>
                    <div className="space-y-2">
                      <Label htmlFor="confirm-password">Confirm password</Label>
                      <Input
                        id="confirm-password"
                        type="password"
                        autoComplete="new-password"
                        minLength={12}
                        maxLength={128}
                        value={confirmation}
                        onChange={(event) => setConfirmation(event.target.value)}
                        required
                      />
                    </div>
                  </>
                )}
                <Button type="submit" className="w-full bg-[#44208C] hover:bg-[#33186B]" disabled={status === 'loading'}>
                  {status === 'loading'
                    ? 'Please wait...'
                    : mode === 'reset'
                      ? 'Save new password'
                      : 'Send recovery email'}
                </Button>
              </form>
            )}

            {status !== 'idle' && message && (
              <div
                role={status === 'error' ? 'alert' : 'status'}
                className={`rounded-md border p-3 text-sm ${
                  status === 'error'
                    ? 'border-red-300 bg-red-50 text-red-800'
                    : status === 'success'
                      ? 'border-emerald-300 bg-emerald-50 text-emerald-800'
                      : 'border-slate-200 bg-slate-50 text-slate-700'
                }`}
              >
                {message}
              </div>
            )}

            {status === 'success' && (
              <Button asChild className="w-full bg-[#44208C] hover:bg-[#33186B]">
                <Link to="/login">Continue to sign in</Link>
              </Button>
            )}
            {mode === 'verify' && status === 'error' && (
              <Button asChild variant="outline" className="w-full">
                <Link to="/login">Return to sign in</Link>
              </Button>
            )}
            {mode === 'reset' && status === 'error' && (
              <p className="text-center text-sm">
                <Link className="font-semibold text-[#44208C] underline" to="/forgot-password">
                  Request a new reset link
                </Link>
              </p>
            )}
            {mode === 'request-reset' && status === 'success' && (
              <p className="text-center text-xs text-slate-500">For security, the response does not reveal whether the account exists.</p>
            )}
          </CardContent>
        </Card>
      </div>
    </div>
  );
}
