import { createRoot } from 'react-dom/client';
import App from './App.tsx';
import ErrorBoundary from '@/components/common/ErrorBoundary';
import { API_CONFIGURATION_ERROR } from '@/lib/api';
import './index.css';

const root = document.getElementById('root');
if (!root) {
  throw new Error('The application root element is missing.');
}

createRoot(root).render(
  API_CONFIGURATION_ERROR ? (
    <main className="flex min-h-screen items-center justify-center bg-slate-50 p-6">
      <section className="max-w-xl rounded-lg border border-amber-300 bg-white p-6 shadow-sm" role="alert">
        <h1 className="text-lg font-bold text-slate-900">Service configuration required</h1>
        <p className="mt-3 text-sm text-slate-700">{API_CONFIGURATION_ERROR}</p>
        <p className="mt-3 text-sm text-slate-700">
          No API requests were sent. Contact the platform administrator to configure the matching backend environment.
        </p>
      </section>
    </main>
  ) : (
    <ErrorBoundary>
      <App />
    </ErrorBoundary>
  )
);

