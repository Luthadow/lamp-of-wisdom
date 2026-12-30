import { BookOpen, ClipboardList, Megaphone, School } from 'lucide-react';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';
import { useAuth } from '@/contexts/AuthContext';

const unavailableWorkflows = [
  {
    title: 'Classes and learner rosters',
    description: 'Teacher-specific class membership and roster APIs are not available yet.',
    icon: BookOpen
  },
  {
    title: 'Lessons and assignments',
    description: 'Persisted teacher lesson publishing, homework assignment, and learner delivery are not available yet.',
    icon: ClipboardList
  },
  {
    title: 'Announcements',
    description: 'A teacher-scoped announcement workflow with delivery and history is not available yet.',
    icon: Megaphone
  }
];

export default function TeacherDashboardView() {
  const { user } = useAuth();

  return (
    <div className="mx-auto max-w-5xl space-y-6 text-[#11152B]">
      <header className="rounded-2xl bg-gradient-to-r from-[#11152B] to-[#2B1359] p-6 text-white sm:p-8">
        <div className="flex items-center gap-3">
          <School className="h-8 w-8 text-[#C9A34E]" />
          <div>
            <p className="text-sm font-semibold text-amber-200">Educator workspace</p>
            <h1 className="text-2xl font-extrabold sm:text-3xl">{user?.name || 'Teacher'}</h1>
          </div>
        </div>
        <p className="mt-4 max-w-3xl text-sm text-slate-200">
          Teacher class management is not connected to a teacher-authorized backend workflow yet. This page does not show demo rosters or report unsaved work as published.
        </p>
      </header>

      {user?.school && (
        <p className="rounded-lg border border-slate-200 bg-white p-4 text-sm text-slate-700">
          School on your profile: <strong>{user.school}</strong>. This profile value does not verify an active school assignment.
        </p>
      )}

      <section className="grid gap-4 md:grid-cols-3" aria-label="Teacher workflow availability">
        {unavailableWorkflows.map(({ title, description, icon: Icon }) => (
          <Card key={title}>
            <CardHeader>
              <CardTitle className="flex items-center gap-2 text-base">
                <Icon className="h-5 w-5 text-[#44208C]" />
                {title}
              </CardTitle>
              <CardDescription>{description}</CardDescription>
            </CardHeader>
            <CardContent>
              <span className="rounded-full border border-amber-300 bg-amber-50 px-2.5 py-1 text-xs font-medium text-amber-900">
                Not available
              </span>
            </CardContent>
          </Card>
        ))}
      </section>
    </div>
  );
}
