import React, { createContext, useContext, useEffect, useState, ReactNode } from 'react';
import { apiFetch, apiUrl, refreshApiSession, setApiAccessToken } from '@/lib/api';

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
}

export interface RegisterInput {
  name: string;
  email: string;
  password: string;
  grade: string;
  school?: string;
  subjects?: string[];
  role?: string;
}

interface AuthContextType {
  user: User | null;
  loading: boolean;
  isLoading: boolean;
  login: (email: string, password: string, selectedRole?: string) => Promise<string>;
  register: {
    (userData: RegisterInput): Promise<void>;
    (email: string, password: string, name?: string, grade?: string, subjects?: string[]): Promise<void>;
  };
  logout: () => Promise<void>;
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

function dashboardDestination(role?: string): string {
  switch ((role || 'learner').toLowerCase()) {
    case 'parent':
      return '/parent-connect';
    case 'teacher':
      return '/teacher/dashboard';
    case 'principal':
      return '/principal/dashboard';
    case 'tutor':
      return '/tutor/dashboard';
    case 'district_admin':
    case 'district_user':
      return '/governance';
    case 'owner':
    case 'super_admin':
    case 'admin':
      return '/admin';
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
  const [loading, setLoading] = useState(true);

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

      const session = await response.json();
      if (!session.accessToken || !session.user?.id || !session.user?.role) {
        throw new Error('The authentication service returned an invalid session.');
      }
      if (selectedRole && session.user.role.toLowerCase() !== selectedRole.toLowerCase()) {
        setApiAccessToken(null);
        await apiFetch(apiUrl('/api/v1/auth/logout'), { method: 'POST' });
        throw new Error('Your account is not authorized for the selected role.');
      }

      setApiAccessToken(session.accessToken);
      setUser(session.user);
      return dashboardDestination(session.user.role);
    } finally {
      setLoading(false);
    }
  };

  const register = async (...args: [RegisterInput] | [string, string, string?, string?, string[]?]): Promise<void> => {
    const input: RegisterInput = typeof args[0] === 'string'
      ? {
          email: args[0],
          password: args[1],
          name: args[2] ?? '',
          grade: args[3] ?? '',
          subjects: args[4]
        }
      : args[0];

    const response = await apiFetch(apiUrl('/api/v1/auth/register'), {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({
        name: input.name,
        email: input.email,
        password: input.password,
        grade: input.grade,
        school: input.school,
        subjects: input.subjects ?? []
      })
    });
    if (!response.ok) {
      throw await responseError(response, 'Registration failed.');
    }

    const registration = await response.json() as {
      userId?: string;
      message?: string;
      emailVerificationRequired?: boolean;
    };
    if (registration.emailVerificationRequired) {
      return;
    }
  };

  const logout = async (): Promise<void> => {
    try {
      const response = await apiFetch(apiUrl('/api/v1/auth/logout'), { method: 'POST' });
      if (!response.ok && response.status !== 401) {
        throw await responseError(response, 'Server sign-out failed.');
      }
    } finally {
      setApiAccessToken(null);
      setUser(null);
    }
  };

  return (
    <AuthContext.Provider value={{ user, loading, isLoading: loading, login, register, logout }}>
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
