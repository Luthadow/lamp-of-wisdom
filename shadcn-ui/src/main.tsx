import { createRoot } from 'react-dom/client';
import {
  Users,
  User,
  LayoutDashboard,
  BookOpen,
  ShieldCheck,
  Building2,
  School,
  Heart,
  Sparkles,
  Award,
  Mic,
  Camera,
  Upload,
  FileText,
  Target,
  Settings
} from 'lucide-react';
import App from './App.tsx';
import ErrorBoundary from '@/components/common/ErrorBoundary';
import './index.css';

// Global safeguard to guarantee Lucide icons are bound on window/globalThis before any component chunk mounts
if (typeof window !== 'undefined') {
  (window as any).Users = Users;
  (window as any).User = User;
  (globalThis as any).Users = Users;
  (globalThis as any).User = User;
}

createRoot(document.getElementById('root')!).render(
  <ErrorBoundary>
    <App />
  </ErrorBoundary>
);

