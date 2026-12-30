import { ArrowLeft, CalendarDays, UserRoundSearch } from 'lucide-react';
import { useNavigate } from 'react-router-dom';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';
import LearnerClassroomPanel from '@/components/features/LearnerClassroomPanel';

export default function FindTutorView() {
  const navigate = useNavigate();

  return (
    <div className="space-y-6 text-[#11152B]">
      <header className="flex flex-col justify-between gap-4 rounded-xl border-b-4 border-[#C9A34E] bg-[#11152B] p-6 text-white shadow-xl md:flex-row md:items-center">
        <div className="space-y-2">
          <Button
            variant="ghost"
            size="sm"
            onClick={() => navigate('/learner/dashboard')}
            className="h-auto p-0 text-xs text-white hover:bg-slate-800"
          >
            <ArrowLeft className="mr-1 h-4 w-4 text-[#C9A34E]" /> Learner dashboard
          </Button>
          <div className="flex items-center gap-2">
            <UserRoundSearch className="h-6 w-6 text-[#C9A34E]" />
            <h1 className="text-xl font-extrabold md:text-2xl">Tutor connections</h1>
          </div>
          <p className="max-w-2xl text-sm text-slate-300">
            Tutor profiles and one-to-one bookings are not connected to an authoritative backend workflow yet.
            No sample tutors or simulated booking confirmations are shown here.
          </p>
        </div>
        <Badge variant="outline" className="w-fit border-amber-300 text-amber-200">
          Directory and booking unavailable
        </Badge>
      </header>

      <Card>
        <CardHeader>
          <CardTitle className="flex items-center gap-2 text-base">
            <CalendarDays className="h-5 w-5 text-[#44208C]" />
            Available server-backed option
          </CardTitle>
          <CardDescription>
            You can review tutor invitations and scheduled classes linked to your verified subject enrolments and assignments.
          </CardDescription>
        </CardHeader>
        <CardContent className="text-sm text-slate-600">
          Tutor discovery, profile verification, availability, pricing, and one-to-one scheduling require a separate persisted workflow.
          The classroom panel below only shows invitations and classes returned for your authenticated account.
        </CardContent>
      </Card>

      <LearnerClassroomPanel />
    </div>
  );
}
