import React, { createContext, useContext, useState, useEffect, ReactNode } from 'react';

export interface User {
  id: string;
  name: string;
  email: string;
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

const ACCOUNTS_KEY = 'lampofwisdom_accounts';
const SESSION_KEY = 'lampofwisdom_user';

const DEMO_ACCOUNT: StoredAccount = {
  id: 'demo-user',
  name: 'Demo Student',
  email: 'demo@lampofwisdom.com',
  password: 'demo123',
  grade: 'Grade 11',
  school: 'Lamp Of Wisdom Demo School',
  subjects: ['Mathematics', 'Physical Sciences'],
  avatar: 'https://api.dicebear.com/7.x/avataaars/svg?seed=demo',
  createdAt: '2024-01-01T00:00:00.000Z',
};

const AuthContext = createContext<AuthContextType | undefined>(undefined);

/** Read the persisted account list, always including the built-in demo account. */
function readAccounts(): StoredAccount[] {
  try {
    const raw = localStorage.getItem(ACCOUNTS_KEY);
    const parsed = raw ? (JSON.parse(raw) as StoredAccount[]) : [];
    if (!Array.isArray(parsed)) return [DEMO_ACCOUNT];
    return parsed.some((account) => account.email === DEMO_ACCOUNT.email)
      ? parsed
      : [DEMO_ACCOUNT, ...parsed];
  } catch {
    return [DEMO_ACCOUNT];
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
        grade: userData.grade,
        school: userData.school,
        subjects: userData.subjects ?? [],
        avatar: `https://api.dicebear.com/7.x/avataaars/svg?seed=${encodeURIComponent(normalizedEmail)}`,
        createdAt: new Date().toISOString(),
      };

      writeAccounts([...accounts, account]);
      // Registering signs the new learner straight in, so the dashboard is reachable immediately.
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