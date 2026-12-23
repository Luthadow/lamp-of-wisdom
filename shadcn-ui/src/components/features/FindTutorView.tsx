import React, { useState } from 'react';
import { Card, CardContent, CardHeader, CardTitle, CardDescription } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Badge } from '@/components/ui/badge';
import { Avatar, AvatarFallback } from '@/components/ui/avatar';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select';
import { Dialog, DialogContent, DialogHeader, DialogTitle, DialogDescription } from '@/components/ui/dialog';
import {
  User,
  Search,
  Star,
  Calendar,
  Clock,
  Video,
  MessageSquare,
  ShieldCheck,
  CheckCircle2,
  Sparkles,
  ArrowLeft
} from 'lucide-react';
import { useNavigate } from 'react-router-dom';
import { toast } from 'sonner';

interface Tutor {
  id: string;
  name: string;
  title: string;
  subject: string;
  rating: number;
  reviewCount: number;
  hourlyRateZAR: number;
  languages: string[];
  avatarFallback: string;
  bio: string;
  isAvailableNow: boolean;
}

const EXPERT_TUTORS: Tutor[] = [
  {
    id: 'tutor_1',
    name: 'Prof. Sipho Dlamini',
    title: 'PhD in Applied Mathematics, Wits',
    subject: 'Mathematics',
    rating: 4.98,
    reviewCount: 142,
    hourlyRateZAR: 250,
    languages: ['English', 'isiZulu'],
    avatarFallback: 'SD',
    bio: 'Specialist in Grade 10-12 CAPS & IEB Differential Calculus, Analytical Geometry, and Olympiad problem-solving.',
    isAvailableNow: true
  },
  {
    id: 'tutor_2',
    name: 'Dr. Anika van der Merwe',
    title: 'Doctorate in Molecular Biology, UCT',
    subject: 'Life Sciences',
    rating: 4.95,
    reviewCount: 98,
    hourlyRateZAR: 220,
    languages: ['English', 'Afrikaans'],
    avatarFallback: 'AM',
    bio: 'Passionate about making genetics, DNA replication, and human physiology crystal clear for distinction candidates.',
    isAvailableNow: true
  },
  {
    id: 'tutor_3',
    name: 'Thabo Mokoena, CA(SA)',
    title: 'Senior Financial Auditor & Lecturer',
    subject: 'Accounting',
    rating: 4.91,
    reviewCount: 110,
    hourlyRateZAR: 200,
    languages: ['English', 'Sesotho'],
    avatarFallback: 'TM',
    bio: 'Expert in GAAP, company financial statements, cash flow statements, and inventory valuation.',
    isAvailableNow: false
  },
  {
    id: 'tutor_4',
    name: 'Melissa Roberts, M.Sc.',
    title: 'Physical Sciences Master Educator',
    subject: 'Physical Sciences',
    rating: 4.97,
    reviewCount: 165,
    hourlyRateZAR: 240,
    languages: ['English'],
    avatarFallback: 'MR',
    bio: 'Simplifying Newton\'s laws, organic chemistry reactions, and electromagnetism for IEB and NSC students.',
    isAvailableNow: true
  }
];

export default function FindTutorView() {
  const navigate = useNavigate();
  const [searchQuery, setSearchQuery] = useState('');
  const [selectedSubject, setSelectedSubject] = useState('All');
  const [selectedTutor, setSelectedTutor] = useState<Tutor | null>(null);
  const [isBookingModalOpen, setIsBookingModalOpen] = useState(false);
  const [bookingDate, setBookingDate] = useState('Tomorrow at 15:00');

  const filteredTutors = EXPERT_TUTORS.filter(t => {
    const matchesSearch = t.name.toLowerCase().includes(searchQuery.toLowerCase()) || t.subject.toLowerCase().includes(searchQuery.toLowerCase()) || t.bio.toLowerCase().includes(searchQuery.toLowerCase());
    const matchesSubject = selectedSubject === 'All' || t.subject === selectedSubject;
    return matchesSearch && matchesSubject;
  });

  const handleBookSession = () => {
    if (!selectedTutor) return;
    toast.success(`Successfully booked 1-on-1 tutoring session with ${selectedTutor.name} for ${bookingDate}!`);
    setIsBookingModalOpen(false);
    setSelectedTutor(null);
  };

  return (
    <div className="space-y-6 text-[#11152B] font-sans">
      {/* Top Banner */}
      <div className="bg-[#11152B] text-white p-6 rounded-xl border-b-4 border-[#C9A34E] shadow-xl flex flex-col md:flex-row items-start md:items-center justify-between gap-4">
        <div className="space-y-1">
          <div className="flex items-center gap-2">
            <Button variant="ghost" size="sm" onClick={() => navigate('/dashboard')} className="text-white hover:bg-slate-800 text-xs p-0">
              <ArrowLeft className="h-4 w-4 mr-1 text-[#C9A34E]" /> Dashboard
            </Button>
            <Badge className="bg-[#44208C] text-[#C9A34E] border border-[#C9A34E]/30 text-[10px] uppercase font-bold">
              EXPERT MENTORSHIP
            </Badge>
          </div>
          <h1 className="text-xl md:text-2xl font-extrabold text-white flex items-center gap-2">
            <User className="h-6 w-6 text-[#C9A34E]" />
            Find a Verified Expert Tutor
          </h1>
          <p className="text-xs text-slate-300">
            Connect 1-on-1 with verified South African subject matter experts, teachers, and university professors.
          </p>
        </div>
        <Button
          variant="outline"
          onClick={() => navigate('/tutor/apply')}
          className="border-white/40 bg-white/10 text-white hover:bg-white/20"
        >
          Become a tutor
        </Button>
      </div>

      {/* Search & Filter Bar */}
      <div className="flex flex-col md:flex-row gap-4 items-center justify-between bg-white p-4 rounded-xl border border-slate-200 shadow-sm">
        <div className="relative flex-1 w-full">
          <Search className="absolute left-3 top-3 h-4 w-4 text-slate-400" />
          <Input
            placeholder="Search by tutor name, subject, or specialization..."
            value={searchQuery}
            onChange={e => setSearchQuery(e.target.value)}
            className="pl-9 text-xs bg-slate-50 border-slate-200"
          />
        </div>
        <div className="w-full md:w-48 shrink-0">
          <Select value={selectedSubject} onValueChange={setSelectedSubject}>
            <SelectTrigger className="bg-slate-50 border-slate-200 text-xs"><SelectValue placeholder="Filter Subject" /></SelectTrigger>
            <SelectContent>
              <SelectItem value="All">All Subjects</SelectItem>
              <SelectItem value="Mathematics">Mathematics</SelectItem>
              <SelectItem value="Physical Sciences">Physical Sciences</SelectItem>
              <SelectItem value="Life Sciences">Life Sciences</SelectItem>
              <SelectItem value="Accounting">Accounting</SelectItem>
            </SelectContent>
          </Select>
        </div>
      </div>

      {/* Tutors Grid */}
      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-2 gap-6">
        {filteredTutors.map(tutor => (
          <Card key={tutor.id} className="bg-white border-slate-200 shadow-md hover:shadow-lg transition flex flex-col justify-between">
            <CardHeader className="p-5 pb-3">
              <div className="flex items-start gap-4">
                <Avatar className="h-14 w-14 border-2 border-[#44208C]">
                  <AvatarFallback className="bg-[#44208C] text-white font-bold text-sm">
                    {tutor.avatarFallback}
                  </AvatarFallback>
                </Avatar>
                <div className="space-y-1 flex-1">
                  <div className="flex items-center justify-between">
                    <h3 className="text-sm font-extrabold text-[#11152B]">{tutor.name}</h3>
                    {tutor.isAvailableNow ? (
                      <Badge className="bg-emerald-100 text-emerald-700 text-[10px] font-bold">Online Now</Badge>
                    ) : (
                      <Badge variant="outline" className="text-slate-500 text-[10px]">Scheduled</Badge>
                    )}
                  </div>
                  <p className="text-xs text-[#44208C] font-semibold">{tutor.title}</p>
                  <div className="flex items-center gap-2 text-xs text-amber-600 font-bold">
                    <Star className="h-3.5 w-3.5 fill-current" />
                    <span>{tutor.rating}</span>
                    <span className="text-slate-400 font-normal">({tutor.reviewCount} reviews)</span>
                  </div>
                </div>
              </div>
            </CardHeader>

            <CardContent className="p-5 pt-0 space-y-4">
              <p className="text-xs text-slate-600 leading-relaxed">{tutor.bio}</p>

              <div className="flex flex-wrap gap-1.5">
                <Badge className="bg-purple-50 text-purple-900 border-purple-200 text-[10px]">{tutor.subject}</Badge>
                {tutor.languages.map(lang => (
                  <Badge key={lang} variant="outline" className="text-[10px]">{lang}</Badge>
                ))}
              </div>

              <div className="pt-3 border-t border-slate-100 flex items-center justify-between">
                <div>
                  <span className="text-xs text-slate-500 block">Rate</span>
                  <span className="text-sm font-black text-[#11152B]">R{tutor.hourlyRateZAR} <span className="text-xs font-normal text-slate-500">/ hr</span></span>
                </div>
                <div className="flex gap-2">
                  <Button
                    size="sm"
                    variant="outline"
                    onClick={() => {
                      setSelectedTutor(tutor);
                      setIsBookingModalOpen(true);
                    }}
                    className="border-purple-200 text-[#44208C] text-xs h-8"
                  >
                    <Calendar className="h-3 w-3 mr-1" /> Book Session
                  </Button>
                  <Button
                    size="sm"
                    onClick={() => navigate('/voice-chat')}
                    className="bg-[#44208C] hover:bg-[#33186B] text-white text-xs h-8"
                  >
                    <MessageSquare className="h-3 w-3 mr-1 text-[#C9A34E]" /> Chat Now
                  </Button>
                </div>
              </div>
            </CardContent>
          </Card>
        ))}
      </div>

      {/* Booking Dialog */}
      <Dialog open={isBookingModalOpen} onOpenChange={setIsBookingModalOpen}>
        <DialogContent className="max-w-md bg-white text-[#11152B]">
          <DialogHeader>
            <DialogTitle className="text-base font-extrabold flex items-center gap-2">
              <Calendar className="h-5 w-5 text-[#C9A34E]" /> Book 1-on-1 Session with {selectedTutor?.name}
            </DialogTitle>
            <DialogDescription className="text-xs text-slate-600">
              Select your preferred time slot for video mentoring and doubt resolution.
            </DialogDescription>
          </DialogHeader>

          <div className="space-y-4 pt-2 text-xs">
            <div className="p-3 bg-purple-50 rounded-lg border border-purple-100 space-y-1">
              <div className="font-bold text-[#44208C]">{selectedTutor?.title}</div>
              <div className="text-slate-600">Subject: {selectedTutor?.subject} • Rate: R{selectedTutor?.hourlyRateZAR}/hr</div>
            </div>

            <div className="space-y-1">
              <label className="font-bold text-slate-700">Preferred Date & Time</label>
              <Select value={bookingDate} onValueChange={setBookingDate}>
                <SelectTrigger className="bg-slate-50 border-slate-200 text-xs"><SelectValue /></SelectTrigger>
                <SelectContent>
                  <SelectItem value="Today at 17:00">Today at 17:00</SelectItem>
                  <SelectItem value="Tomorrow at 15:00">Tomorrow at 15:00</SelectItem>
                  <SelectItem value="Saturday at 10:00">Saturday at 10:00</SelectItem>
                  <SelectItem value="Sunday at 14:00">Sunday at 14:00</SelectItem>
                </SelectContent>
              </Select>
            </div>

            <Button onClick={handleBookSession} className="w-full bg-[#44208C] hover:bg-[#33186B] text-white font-bold text-xs py-2.5">
              Confirm & Book Tutoring Session
            </Button>
          </div>
        </DialogContent>
      </Dialog>
    </div>
  );
}
