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
  password: string;
}

interface AuthContextType {
  user: User | null;
  loading: boolean;
  login: (email: string, password: string) => Promise<void>;
  register: (userData: RegisterInput) => Promise<void>;
  logout: () => void;
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

const ACCOUNTS_KEY = 'lampofwisdom_accounts';
const SESSION_KEY = 'lampofwisdom_user';

const DEMO_ACCOUNT: StoredAccount = {
  id: 'demo-user',
  name: 'Demo Student',
  email: 'demo@lampofwisdom.com',
  password: 'demo123',
  role: 'learner',
  grade: 'Grade 11',
  school: 'Lamp Of Wisdom Demo School',
  subjects: ['Mathematics', 'Physical Sciences'],
  avatar: 'https://api.dicebear.com/7.x/avataaars/svg?seed=demo',
  createdAt: '2024-01-01T00:00:00.000Z',
};

const SUPER_ADMIN_ACCOUNT: StoredAccount = {
  id: 'owner-admin',
  name: 'Lamp Of Wisdom Owner (Super Admin)',
  email: 'owner@lampofwisdom.com',
  password: 'LampOwner#2026!Secure',
  role: 'owner',
  grade: 'Executive Command',
  school: 'Lamp Of Wisdom Command Centre',
  subjects: ['Platform Administration', 'Governance'],
  avatar: 'https://api.dicebear.com/7.x/avataaars/svg?seed=owner',
  createdAt: '2024-01-01T00:00:00.000Z',
};

const OWNER_RAPHAEL_ACCOUNT: StoredAccount = {
  id: 'owner-raphael',
  name: 'Platform Owner (Raphael)',
  email: 'sogoniraphael@gmail.com',
  password: 'LampOwner#2026!Secure',
  role: 'owner',
  grade: 'Executive Command',
  school: 'Lamp Of Wisdom Command Centre',
  subjects: ['Platform Administration', 'Governance'],
  avatar: 'https://api.dicebear.com/7.x/avataaars/svg?seed=raphael',
  createdAt: '2024-01-01T00:00:00.000Z',
};

const OWNER_NKATSO_ACCOUNT: StoredAccount = {
  id: 'owner-nkatso',
  name: 'Platform Owner (Nkatso)',
  email: 'nkatso98@gmail.com',
  password: 'LampOwner#2026!Secure',
  role: 'owner',
  grade: 'Executive Command',
  school: 'Lamp Of Wisdom Command Centre',
  subjects: ['Platform Administration', 'Governance'],
  avatar: 'https://api.dicebear.com/7.x/avataaars/svg?seed=nkatso',
  createdAt: '2024-01-01T00:00:00.000Z',
};

const INITIAL_ACCOUNTS = [DEMO_ACCOUNT, SUPER_ADMIN_ACCOUNT, OWNER_RAPHAEL_ACCOUNT, OWNER_NKATSO_ACCOUNT];

/** Read the persisted account list, always including built-in accounts. */
function readAccounts(): StoredAccount[] {
  try {
    const raw = localStorage.getItem(ACCOUNTS_KEY);
    const parsed = raw ? (JSON.parse(raw) as StoredAccount[]) : [];
    if (!Array.isArray(parsed)) return INITIAL_ACCOUNTS;
    const merged = [...parsed];
    for (const initAcc of INITIAL_ACCOUNTS) {
      if (!merged.some((acc) => acc.email.toLowerCase() === initAcc.email.toLowerCase())) {
        merged.unshift(initAcc);
      }
    }
    return merged;
  } catch {
    return INITIAL_ACCOUNTS;
  }
}

function writeAccounts(accounts: StoredAccount[]): void {
  localStorage.setItem(ACCOUNTS_KEY, JSON.stringify(accounts));
}

/** Never expose the password hash/plain value on the session object. */
function toSessionUser({ password: _password, ...account }: StoredAccount): User {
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

  const login = async (email: string, password: string): Promise<void> => {
    const normalizedEmail = email.trim().toLowerCase();

    if (!normalizedEmail || !password) {
      throw new Error('Please enter your email and password.');
    }

    setLoading(true);
    try {
      await new Promise((resolve) => setTimeout(resolve, 600));

      const account = readAccounts().find(
        (candidate) => candidate.email.toLowerCase() === normalizedEmail,
      );

      if (!account) {
        throw new Error('No account found for this email. Please register first.');
      }

      if (account.password !== password) {
        throw new Error('Incorrect password. Please try again.');
      }

      persistSession(toSessionUser(account));
    } finally {
      setLoading(false);
    }
  };

  const register = async (userData: RegisterInput): Promise<void> => {
    const normalizedEmail = userData.email.trim().toLowerCase();

    if (!userData.name.trim() || !normalizedEmail || !userData.password) {
      throw new Error('Please fill in all required fields.');
    }

    if (userData.password.length < 6) {
      throw new Error('Password must be at least 6 characters.');
    }

    setLoading(true);
    try {
      await new Promise((resolve) => setTimeout(resolve, 900));

      const accounts = readAccounts();
      if (accounts.some((account) => account.email.toLowerCase() === normalizedEmail)) {
        throw new Error('An account with this email already exists. Please sign in.');
      }

      const account: StoredAccount = {
        id: `user-${Date.now()}`,
        name: userData.name.trim(),
        email: normalizedEmail,
        password: userData.password,
        role: userData.role ?? 'learner',
        grade: userData.grade,
        school: userData.school,
        subjects: userData.subjects ?? [],
        avatar: `https://api.dicebear.com/7.x/avataaars/svg?seed=${encodeURIComponent(normalizedEmail)}`,
        createdAt: new Date().toISOString(),
      };

      writeAccounts([...accounts, account]);
      persistSession(toSessionUser(account));
    } finally {
      setLoading(false);
    }
  };

  const logout = () => {
    setUser(null);
    localStorage.removeItem(SESSION_KEY);
  };

  const value: AuthContextType = { user, loading, login, register, logout };

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth() {
  const context = useContext(AuthContext);
  if (context === undefined) {
    throw new Error('useAuth must be used within an AuthProvider');
  }
  return context;
}
