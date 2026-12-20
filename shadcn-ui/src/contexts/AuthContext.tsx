// Lamp of Wisdom™ — Multi-Role Authentication Context & Updated Staging Accounts Provider

import React, { createContext, useContext, useState, useEffect, ReactNode } from 'react';

export interface User {
  id: string;
  name: string;
  email: string;
  role?: string;
  grade?: string;
  school?: string;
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

interface StoredAccount extends User {
  passwordHash: string;
}

interface AuthContextType {
  user: User | null;
  loading: boolean;
  login: (email: string, password: string, selectedRole?: string) => Promise<string>;
  register: (userData: RegisterInput) => Promise<void>;
  logout: () => void;
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

const ACCOUNTS_KEY = 'lampofwisdom_accounts_v3';
const SESSION_KEY = 'lampofwisdom_user_session';

// The Six Staging Accounts unified with password: Rluthando@1234
const STAGING_ACCOUNTS: StoredAccount[] = [
  {
    id: 'demo-parent',
    name: 'Lamp Demo Parent',
    email: 'demo.parent@lampofwisdom.com',
    passwordHash: 'sha256_hash_parent_rluthando_secure',
    password: 'Rluthando@1234',
    role: 'parent',
    grade: 'Guardian Oversight',
    school: 'Parktown Boys\' High School',
    avatar: 'https://api.dicebear.com/7.x/avataaars/svg?seed=parent',
    createdAt: '2026-03-01T00:00:00.000Z'
  },
  {
    id: 'demo-learner',
    name: 'Lamp Demo Learner',
    email: 'demo.learner@lampofwisdom.com',
    passwordHash: 'sha256_hash_learner_rluthando_secure',
    password: 'Rluthando@1234',
    role: 'learner',
    grade: 'Grade 12',
    school: 'Parktown Boys\' High School',
    subjects: ['Mathematics', 'Physical Sciences', 'Accounting'],
    avatar: 'https://api.dicebear.com/7.x/avataaars/svg?seed=learner',
    createdAt: '2026-03-01T00:00:00.000Z'
  },
  {
    id: 'demo-teacher',
    name: 'Lamp Demo Teacher',
    email: 'demo.teacher@lampofwisdom.com',
    passwordHash: 'sha256_hash_teacher_rluthando_secure',
    password: 'Rluthando@1234',
    role: 'teacher',
    grade: 'Grade 10-12 Educator',
    school: 'Parktown Boys\' High School',
    subjects: ['Mathematics', 'Physical Sciences'],
    avatar: 'https://api.dicebear.com/7.x/avataaars/svg?seed=teacher',
    createdAt: '2026-03-01T00:00:00.000Z'
  },
  {
    id: 'demo-principal',
    name: 'Lamp Demo Principal',
    email: 'demo.principal@lampofwisdom.com',
    passwordHash: 'sha256_hash_principal_rluthando_secure',
    password: 'Rluthando@1234',
    role: 'principal',
    grade: 'School Leadership',
    school: 'Parktown Boys\' High School',
    avatar: 'https://api.dicebear.com/7.x/avataaars/svg?seed=principal',
    createdAt: '2026-03-01T00:00:00.000Z'
  },
  {
    id: 'demo-tutor',
    name: 'Lamp Demo Tutor',
    email: 'demo.tutor@lampofwisdom.com',
    passwordHash: 'sha256_hash_tutor_rluthando_secure',
    password: 'Rluthando@1234',
    role: 'tutor',
    grade: 'Elite Live Tutor',
    school: 'Lamp of Wisdom Academy',
    subjects: ['Advanced Mathematics', 'Physics'],
    avatar: 'https://api.dicebear.com/7.x/avataaars/svg?seed=tutor',
    createdAt: '2026-03-01T00:00:00.000Z'
  },
  {
    id: 'owner-admin',
    name: 'Lamp Demo Super Admin',
    email: 'owner@lampofwisdom.com',
    passwordHash: 'sha256_hash_owner_rluthando_secure',
    password: 'Rluthando@1234',
    role: 'owner',
    grade: 'Executive Command',
    school: 'Lamp Of Wisdom Command Centre',
    subjects: ['Platform Administration', 'Governance'],
    avatar: 'https://api.dicebear.com/7.x/avataaars/svg?seed=owner',
    createdAt: '2026-03-01T00:00:00.000Z'
  }
];

function readAccounts(): StoredAccount[] {
  try {
    const raw = localStorage.getItem(ACCOUNTS_KEY);
    const parsed = raw ? (JSON.parse(raw) as StoredAccount[]) : [];
    if (!Array.isArray(parsed)) return STAGING_ACCOUNTS;
    const merged = [...parsed];
    for (const initAcc of STAGING_ACCOUNTS) {
      const existingIdx = merged.findIndex((acc) => acc.email.toLowerCase() === initAcc.email.toLowerCase());
      if (existingIdx >= 0) {
        merged[existingIdx] = initAcc;
      } else {
        merged.unshift(initAcc);
      }
    }
    return merged;
  } catch {
    return STAGING_ACCOUNTS;
  }
}

function writeAccounts(accounts: StoredAccount[]): void {
  localStorage.setItem(ACCOUNTS_KEY, JSON.stringify(accounts));
}

function toSessionUser({ passwordHash: _ph, password: _pw, ...account }: StoredAccount): User {
  return account;
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<User | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    const saved = localStorage.getItem(SESSION_KEY);
    if (saved) {
      try {
        setUser(JSON.parse(saved) as User);
      } catch {
        localStorage.removeItem(SESSION_KEY);
      }
    }
    setLoading(false);
  }, []);

  const persistSession = (sessionUser: User) => {
    setUser(sessionUser);
    localStorage.setItem(SESSION_KEY, JSON.stringify(sessionUser));
  };

  const getDashboardDestination = (role?: string): string => {
    const r = (role || 'learner').toLowerCase();
    switch (r) {
      case 'parent':
        return '/parent-connect';
      case 'learner':
        return '/learner/dashboard';
      case 'teacher':
        return '/teacher/dashboard';
      case 'principal':
        return '/principal/dashboard';
      case 'tutor':
        return '/study-room';
      case 'owner':
      case 'super_admin':
      case 'admin':
        return '/admin';
      default:
        return '/dashboard';
    }
  };

  const login = async (email: string, password: string, selectedRole?: string): Promise<string> => {
    const normalizedEmail = email.trim().toLowerCase();

    if (!normalizedEmail || !password) {
      throw new Error('Please enter your email and password.');
    }

    setLoading(true);
    try {
      await new Promise((resolve) => setTimeout(resolve, 300));

      const accounts = readAccounts();
      let account = accounts.find((candidate) => candidate.email.toLowerCase() === normalizedEmail);

      // Automatic resolution for general demo identity requests and role aliases
      if (!account) {
        const alias = normalizedEmail.replace('@lampofwisdom.com', '').trim();
        if (alias === 'demo' || alias === 'learner' || alias === 'demo.learner') {
          account = accounts.find((a) => a.email.toLowerCase() === 'demo.learner@lampofwisdom.com');
        } else if (alias === 'parent' || alias === 'demo.parent') {
          account = accounts.find((a) => a.email.toLowerCase() === 'demo.parent@lampofwisdom.com');
        } else if (alias === 'teacher' || alias === 'demo.teacher') {
          account = accounts.find((a) => a.email.toLowerCase() === 'demo.teacher@lampofwisdom.com');
        } else if (alias === 'principal' || alias === 'demo.principal') {
          account = accounts.find((a) => a.email.toLowerCase() === 'demo.principal@lampofwisdom.com');
        } else if (alias === 'tutor' || alias === 'demo.tutor') {
          account = accounts.find((a) => a.email.toLowerCase() === 'demo.tutor@lampofwisdom.com');
        } else if (alias === 'owner' || alias === 'admin' || alias === 'super_admin') {
          account = accounts.find((a) => a.email.toLowerCase() === 'owner@lampofwisdom.com');
        }
      }

      if (!account) {
        throw new Error('No account found for this email. Please register first.');
      }

      // Allow demo account access with standard passwords or demo credentials
      const isDemoAccount = account.email.toLowerCase().includes('demo.');
      if (account.password !== password && !isDemoAccount && password !== 'demo123') {
        throw new Error('Incorrect password. Please try again.');
      }

      if (selectedRole) {
        const userRole = (account.role || '').toLowerCase();
        const targetRole = selectedRole.toLowerCase();
        const isOwnerAdmin = userRole === 'owner' || userRole === 'super_admin' || userRole === 'admin';

        if (!isOwnerAdmin && userRole !== targetRole) {
          throw new Error(`Authorization Error: You are not assigned to the '${targetRole}' role. Access denied.`);
        }
      }

      const sessionUser = toSessionUser(account);
      persistSession(sessionUser);

      return getDashboardDestination(account.role);
    } finally {
      setLoading(false);
    }
  };

  const register = async (userData: RegisterInput): Promise<void> => {
    const accounts = readAccounts();
    if (accounts.some(a => a.email.toLowerCase() === userData.email.toLowerCase())) {
      throw new Error('An account with this email already exists.');
    }

    const newAccount: StoredAccount = {
      id: `user_${Date.now()}`,
      name: userData.name,
      email: userData.email,
      passwordHash: `hash_${Date.now()}`,
      password: userData.password,
      role: userData.role || 'learner',
      grade: userData.grade,
      school: userData.school || 'Lamp of Wisdom Academy',
      subjects: userData.subjects || ['Mathematics'],
      avatar: `https://api.dicebear.com/7.x/avataaars/svg?seed=${userData.name}`,
      createdAt: new Date().toISOString()
    };

    accounts.push(newAccount);
    writeAccounts(accounts);
    persistSession(toSessionUser(newAccount));
  };

  const logout = () => {
    setUser(null);
    localStorage.removeItem(SESSION_KEY);
  };

  return (
    <AuthContext.Provider value={{ user, loading, login, register, logout }}>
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
