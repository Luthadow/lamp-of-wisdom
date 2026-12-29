import React, { createContext, useContext, useEffect, useState, ReactNode } from 'react';
import { apiFetch, apiUrl, refreshApiSession, setApiAccessToken, type ApiWorkspace } from '@/lib/api';

export interface User {
  id: string;
  name: string;
  email: string;
  role?: string;
  grade?: string | null;
  school?: string | null;
  subjects?: string[];
  avatar?: string;
  createdAt?: string;
  accountNumber?: string;
  activeRoleAssignmentId?: string;
  workspaces?: ApiWorkspace[];
}

export interface MfaChallenge {
  challengeToken: string;
  enrollmentRequired: boolean;
}

export interface MfaEnrollment {
  sharedKey: string;
  authenticatorUri: string;
}

export interface RegisterInput {
  name: string;
  email: string;
  password: string;
  grade: string;
  school?: string;
  countryCode: string;
  frameworkId: string;
  stageId?: string;
  academicYear?: number;
  subjectIds: string[];
  role?: 'learner' | 'parent_guardian' | 'teacher' | 'tutor' | 'principal';
  institutionName?: string;
  phoneNumber?: string;
  relationship?: string;
  linkedLearnerEmail?: string;
}

interface AuthContextType {
  user: User | null;
  authSessionVersion: number;
  loading: boolean;
  isLoading: boolean;
  login: (email: string, password: string, selectedRole?: string) => Promise<string>;
  register: {
    (userData: RegisterInput): Promise<{
      emailVerificationRequired: boolean;
      curriculumPathwayStatus: string;
    }>;
    (email: string, password: string, name?: string, grade?: string, subjects?: string[]): Promise<{
      emailVerificationRequired: boolean;
      curriculumPathwayStatus: string;
    }>;
  };
  logout: () => Promise<void>;
  mfaChallenge: MfaChallenge | null;
  mfaEnrollment: MfaEnrollment | null;
  verifyMfa: (code: string) => Promise<{ destination: string; recoveryCodes: string[] }>;
  activateWorkspace: (assignmentId: string) => Promise<string | null>;
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

function dashboardDestination(role?: string): string {
  switch ((role || 'learner').toLowerCase()) {
    case 'parent':
    case 'parent_guardian':
      return '/parent-connect';
    case 'teacher':
      return '/teacher/dashboard';
    case 'principal':
      return '/principal/dashboard';
    case 'tutor':
      return '/tutor/dashboard';
    case 'school_administrator':
      return '/school-admin';
    case 'district_admin':
    case 'district_user':
    case 'district_administrator':
    case 'education_governance_official':
      return '/governance';
    case 'owner':
    case 'super_admin':
    case 'admin':
    case 'platform_owner':
      return '/admin';
    case 'platform_operations':
    case 'platform_support':
      return '/settings';
    default:
      return '/learner/dashboard';
  }
}

async function responseError(response: Response, fallback: string): Promise<Error> {
  try {
    const body = await response.json() as {
      message?: string;
      title?: string;
      errors?: Record<string, string[]>;
    };
    const validationMessage = body.errors
      ? Object.values(body.errors).flat().join(' ')
      : undefined;
    return new Error(body.message || validationMessage || body.title || fallback);
  } catch (error) {
    if (error instanceof SyntaxError) {
      return new Error(fallback);
    }
    throw error;
  }
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<User | null>(null);
  const [authSessionVersion, setAuthSessionVersion] = useState(0);
  const [loading, setLoading] = useState(true);
  const [mfaChallenge, setMfaChallenge] = useState<MfaChallenge | null>(null);
  const [mfaEnrollment, setMfaEnrollment] = useState<MfaEnrollment | null>(null);

  useEffect(() => {
    try {
      localStorage.removeItem('lampofwisdom_accounts_v3');
      localStorage.removeItem('lampofwisdom_user_session');
    } catch (error) {
      console.warn('Unable to clear legacy local authentication data.', error);
    }

    let active = true;
    void refreshApiSession()
      .then((session) => {
        if (active && session) {
          setUser(session.user);
        }
      })
      .catch((error: unknown) => {
        if (active) {
          console.error('Unable to restore the server authentication session.', error);
          setApiAccessToken(null);
          setUser(null);
        }
      })
      .finally(() => {
        if (active) {
          setAuthSessionVersion(version => version + 1);
          setLoading(false);
        }
      });

    return () => {
      active = false;
    };
  }, []);

  const login = async (email: string, password: string, selectedRole?: string): Promise<string> => {
    if (!email.trim() || !password) {
      throw new Error('Please enter your email and password.');
    }

    setLoading(true);
    try {
      const response = await apiFetch(apiUrl('/api/v1/auth/login'), {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ email: email.trim(), password })
      });
      if (!response.ok) {
        throw await responseError(response, 'Sign in failed.');
      }

      if (response.status === 202) {
        const challenge = await response.json() as MfaChallenge;
        if (!challenge.challengeToken) {
          throw new Error('The authentication service returned an invalid MFA challenge.');
        }
        setMfaChallenge(challenge);
        setMfaEnrollment(null);
        if (challenge.enrollmentRequired) {
          const startResponse = await apiFetch(apiUrl('/api/v1/auth/mfa/enrollment/start'), {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ challengeToken: challenge.challengeToken })
          });
          if (!startResponse.ok) {
            throw await responseError(startResponse, 'Unable to start authenticator setup.');
          }
          setMfaEnrollment(await startResponse.json() as MfaEnrollment);
        }
        return '';
      }

      const session = await response.json();
      if (!session.accessToken || !session.user?.id || !session.user?.role) {
        throw new Error('The authentication service returned an invalid session.');
      }
      if (selectedRole && session.user.role.toLowerCase() !== selectedRole.toLowerCase()) {
        setApiAccessToken(null);
        setAuthSessionVersion(version => version + 1);
        setUser(null);
        await apiFetch(apiUrl('/api/v1/auth/logout'), { method: 'POST' });
        throw new Error('Your account is not authorized for the selected role.');
      }

      setApiAccessToken(session.accessToken);
      setUser(session.user);
      setAuthSessionVersion(version => version + 1);
      setMfaChallenge(null);
      setMfaEnrollment(null);
      return dashboardDestination(session.user.role);
    } finally {
      setLoading(false);
    }
  };

  const verifyMfa = async (code: string): Promise<{ destination: string; recoveryCodes: string[] }> => {
    if (!mfaChallenge) {
      throw new Error('There is no active MFA challenge.');
    }

    const enrollment = mfaChallenge.enrollmentRequired;
    const response = await apiFetch(apiUrl(enrollment
      ? '/api/v1/auth/mfa/enrollment/confirm'
      : '/api/v1/auth/mfa/verify'), {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ challengeToken: mfaChallenge.challengeToken, code })
    });
    if (!response.ok) {
      throw await responseError(response, 'MFA verification failed.');
    }

    const result = await response.json() as {
      accessToken?: string;
      user?: User;
      session?: { accessToken: string; user: User };
      recoveryCodes?: string[];
    };
    const session = result.session ?? result;
    if (!session.accessToken || !session.user?.id || !session.user?.role) {
      throw new Error('The authentication service returned an invalid session.');
    }

    setApiAccessToken(session.accessToken);
    setUser(session.user);
    setAuthSessionVersion(version => version + 1);
    setMfaChallenge(null);
    setMfaEnrollment(null);
    return {
      destination: dashboardDestination(session.user.role),
      recoveryCodes: result.recoveryCodes ?? []
    };
  };

  const activateWorkspace = async (assignmentId: string): Promise<string | null> => {
    const response = await apiFetch(apiUrl('/api/v1/auth/workspace/activate'), {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ assignmentId })
    });
    if (response.status === 428) {
      const challenge = await response.json() as MfaChallenge;
      setMfaChallenge(challenge);
      setMfaEnrollment(null);
      return null;
    }
    if (!response.ok) {
      throw await responseError(response, 'Unable to activate this workspace.');
    }

    const session = await response.json();
    if (!session.accessToken || !session.user?.id || !session.user?.role) {
      throw new Error('The authentication service returned an invalid session.');
    }
    setApiAccessToken(session.accessToken);
    setUser(session.user);
    setAuthSessionVersion(version => version + 1);
    return dashboardDestination(session.user.role);
  };

  const register = async (...args: [RegisterInput] | [string, string, string?, string?, string[]?]): Promise<{
    emailVerificationRequired: boolean;
    curriculumPathwayStatus: string;
  }> => {
    if (typeof args[0] === 'string') {
      throw new Error('Learner registration now requires the school-attendance country and actual curriculum framework. Use the curriculum-aware registration page.');
    }
    const input = args[0];
    const response = await apiFetch(apiUrl('/api/v1/auth/register'), {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({
        name: input.name,
        email: input.email,
        password: input.password,
        grade: input.grade,
        school: input.school,
        countryCode: input.countryCode,
        frameworkId: input.frameworkId,
        stageId: input.stageId,
        academicYear: input.academicYear ?? new Date().getFullYear(),
        subjectIds: input.subjectIds,
        role: input.role,
        institutionName: input.institutionName,
        phoneNumber: input.phoneNumber,
        relationship: input.relationship,
        linkedLearnerEmail: input.linkedLearnerEmail
      })
    });
    if (!response.ok) {
      throw await responseError(response, 'Registration failed.');
    }

    const registration = await response.json() as {
      userId?: string;
      message?: string;
      emailVerificationRequired?: boolean;
      curriculumPathwayStatus?: string;
    };
    return {
      emailVerificationRequired: Boolean(registration.emailVerificationRequired),
      curriculumPathwayStatus: registration.curriculumPathwayStatus ?? 'PENDING_VERIFICATION'
    };
  };

  const logout = async (): Promise<void> => {
    let logoutRequest: Promise<Response>;
    try {
      logoutRequest = apiFetch(apiUrl('/api/v1/auth/logout'), { method: 'POST' });
    } catch (error) {
      setApiAccessToken(null);
      setAuthSessionVersion(version => version + 1);
      setUser(null);
      setMfaChallenge(null);
      setMfaEnrollment(null);
      throw error;
    }

    setApiAccessToken(null);
    setAuthSessionVersion(version => version + 1);
    setUser(null);
    setMfaChallenge(null);
    setMfaEnrollment(null);

    const response = await logoutRequest;
    if (!response.ok && response.status !== 401) {
      throw await responseError(response, 'Server sign-out failed.');
    }
  };

  return (
    <AuthContext.Provider value={{
      user,
      authSessionVersion,
      loading,
      isLoading: loading,
      login,
      register,
      logout,
      mfaChallenge,
      mfaEnrollment,
      verifyMfa,
      activateWorkspace
    }}>
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error('useAuth must be used within an AuthProvider');
  }
  return context;
}
