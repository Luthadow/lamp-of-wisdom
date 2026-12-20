import React from 'react';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Badge } from '@/components/ui/badge';
import { 
  BookOpen, 
  Camera,
  FileText, 
  Mic, 
  Users, 
  ArrowRight,
  CheckCircle,
  Building2,
  Heart,
  School,
  Sparkles
} from 'lucide-react';
import { useNavigate } from 'react-router-dom';
import Logo from '@/components/ui/logo';
import LampOfWisdomLogo from '@/components/common/LampOfWisdomLogo';
import { useAuth } from '@/contexts/AuthContext';
import { toast } from 'sonner';
import CinematicHeroBackground from '@/components/common/CinematicHeroBackground';

export default function LandingPage() {
  const navigate = useNavigate();
  const { login } = useAuth();

  const handleDemo = async () => {
    try {
      const destination = await login('demo.learner@lampofwisdom.com', 'Rluthando@1234');
      toast.success('Welcome to the Lamp of Wisdom™ demonstration session!');
      navigate(destination || '/learner/dashboard', { replace: true });
    } catch (error) {
      toast.error(error instanceof Error ? error.message : 'Demo sign in failed.');
    }
  };

  const workspaces = [
    {
      title: 'Learner Universe',
      role: 'Learners & Students',
      description: 'AI Voice Tutors (Ralph & Melisa), Photo Solver, Exam Generators & APS Pathways',
      icon: BookOpen,
      action: () => navigate('/register?role=learner'),
      color: 'border-l-4 border-l-[#44208C]',
      badge: 'LEARNER PORTAL'
    },
    {
      title: 'Parent Connect',
      role: 'Parents & Guardians',
      description: 'Learner linking via Account Number, academic mastery tracking & guardian oversight',
      icon: Heart,
      action: () => navigate('/register?role=parent'),
      color: 'border-l-4 border-l-amber-500',
      badge: 'GUARDIAN PORTAL'
    },
    {
      title: 'Teacher Studio',
      role: 'Educators & Content Creators',
      description: 'Class management, lesson plans & AI material approval (DRAFT → APPROVED → PUBLISHED)',
      icon: Users,
      action: () => navigate('/register?role=teacher'),
      color: 'border-l-4 border-l-indigo-600',
      badge: 'EDUCATOR PORTAL'
    },
    {
      title: 'Live Classrooms & Tutors',
      role: 'Tutors & Live Broadcasters',
      description: 'LiveKit Cloud WebSockets SFU classrooms, 400-learner room capacity & R6/R7/R8 payout rules',
      icon: Mic,
      action: () => navigate('/register?role=tutor'),
      color: 'border-l-4 border-l-purple-600',
      badge: 'LIVE CLASSROOMS'
    },
    {
      title: 'School Command Centre',
      role: 'Principals & School Admins',
      description: 'Institutional management, staff & grade enrolment, academic calendars & mastery intelligence',
      icon: Building2,
      action: () => navigate('/register?role=principal'),
      color: 'border-l-4 border-l-blue-600',
      badge: 'SCHOOL PORTAL'
    },
    {
      title: 'District & Governance',
      role: 'District & Governance Officials',
      description: 'School performance analytics, district intelligence & privacy-preserving governance reports',
      icon: School,
      action: () => navigate('/register?role=district_user'),
      color: 'border-l-4 border-l-slate-700',
      badge: 'DISTRICT PORTAL'
    }
  ];

  const plans = [
    {
      name: 'Lamp Essential',
      price: 'R149',
      period: '/month',
      description: 'Core CAPS/IEB study tools, exam generator & mastery tracking',
      features: ['CAPS / IEB / Cambridge Subjects', 'Exam & Memorandum Generator', 'Smart Study Room Access', 'Mastery Progress Tracking'],
      popular: false
    },
    {
      name: 'Lamp Plus',
      price: 'R249',
      period: '/month',
      description: 'Complete AI learning ecosystem with Ralph & Melisa Voice Tutors',
      features: ['All Essential Features', 'Ralph (Male Voice) AI Tutor', 'Melisa (Female Voice) AI Tutor', 'Photo Solver Vision Scans', 'APS Simulator & Career Guidance'],
      popular: true
    },
    {
      name: 'Lamp Premium',
      price: 'R349',
      period: '/month',
      description: 'Full Premium learning ecosystem, LiveKit classrooms & Custom Cart Add-ons',
      features: ['All Plus Features', '30 Included AI Voice Minutes/mo', 'LiveKit Cloud Classrooms', 'Custom Cart Add-On Eligibility', 'Priority Academic Support'],
      popular: false
    }
  ];

  return (
    <div className="min-h-screen bg-[#F8F6F1] text-[#11152B] overflow-x-hidden">
      {/* Navigation Bar */}
      <nav className="bg-white border-b border-slate-200 sticky top-0 z-50 shadow-sm">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
          <div className="flex items-center justify-between h-16">
            <Logo size="md" />

            <div className="flex items-center gap-2 sm:gap-3">
              <Button
                variant="outline"
                size="sm"
                onClick={() => navigate('/login')}
                className="border-slate-300 text-xs sm:text-sm px-2.5 sm:px-4"
              >
                Sign In
              </Button>
              <Button
                size="sm"
                onClick={() => navigate('/register')}
                className="bg-[#44208C] hover:bg-[#33186B] text-white font-bold text-xs sm:text-sm px-3 sm:px-5"
              >
                Get Started
              </Button>
            </div>
          </div>
        </div>
      </nav>

      {/* Cinematic 3D Hero Video Background Section */}
      <CinematicHeroBackground>
        <div className="text-center space-y-4 sm:space-y-6 flex flex-col items-center">
          {/* Big Visible Official Lamp of Wisdom Logo in Hero Center */}
          <div className="mb-2 transition-transform hover:scale-105 duration-300 drop-shadow-xl">
            <LampOfWisdomLogo height={95} variant="light-text" />
          </div>

          <div className="inline-flex items-center gap-2 bg-[#C9A34E]/20 border border-[#C9A34E]/40 text-[#C9A34E] px-4 py-1.5 rounded-full text-xs font-extrabold uppercase tracking-widest backdrop-blur-md shadow-lg">
            <Sparkles className="h-4 w-4 text-[#C9A34E]" />
            The Future of Intelligent Learning
          </div>

          <h1 className="text-3xl sm:text-5xl lg:text-6xl font-extrabold text-white tracking-tight leading-tight max-w-4xl mx-auto drop-shadow-md">
            Prestige & Excellence in <br className="hidden sm:block" />
            <span className="text-[#C9A34E]">AI-Powered Education</span>
          </h1>

          <p className="text-xs sm:text-base text-slate-200 max-w-2xl mx-auto leading-relaxed drop-shadow-sm">
            An integrated, AI-driven, internationally competitive education platform connecting learners, parents, teachers, tutors, school principals, and district officials.
          </p>

          <div className="flex flex-col sm:flex-row items-center justify-center gap-3 sm:gap-4 pt-2 w-full max-w-md mx-auto sm:max-w-none">
            <Button
              size="lg"
              onClick={() => navigate('/register')}
              className="bg-[#C9A34E] hover:bg-amber-600 text-[#11152B] font-extrabold w-full sm:w-auto px-6 sm:px-8 py-5 sm:py-6 text-sm sm:text-base shadow-xl"
            >
              Create Account & Enroll <ArrowRight className="ml-2 h-4 w-4 sm:h-5 sm:w-5 text-[#11152B]" />
            </Button>
            <Button
              size="lg"
              variant="outline"
              onClick={handleDemo}
              className="border-white/40 bg-white/10 hover:bg-white/20 text-white font-bold w-full sm:w-auto px-6 sm:px-8 py-5 sm:py-6 text-sm sm:text-base backdrop-blur-sm"
            >
              Explore Interactive Demo
            </Button>
          </div>
        </div>
      </CinematicHeroBackground>

      {/* Multi-Role Workspace Portals */}
      <section className="py-8 sm:py-12 px-4 max-w-7xl mx-auto space-y-6">
        <div className="text-center space-y-2">
          <h2 className="text-2xl sm:text-3xl font-extrabold text-[#11152B]">
            Unified Operational Workspaces
          </h2>
          <p className="text-xs sm:text-sm text-slate-600 max-w-xl mx-auto">
            Select your role to access your dedicated Lamp of Wisdom™ workspace portal
          </p>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4 sm:gap-6">
          {workspaces.map((ws, index) => (
            <Card
              key={index}
              className={`bg-white shadow-sm hover:shadow-md transition-all duration-200 cursor-pointer border border-slate-200 ${ws.color}`}
              onClick={ws.action}
            >
              <CardHeader className="pb-3 p-4 sm:p-6">
                <div className="flex items-center justify-between mb-2">
                  <div className="p-2.5 sm:p-3 bg-purple-50 text-[#44208C] rounded-lg">
                    <ws.icon className="h-5 w-5 sm:h-6 sm:w-6" />
                  </div>
                  <Badge variant="secondary" className="text-[10px] font-bold uppercase bg-slate-100">
                    {ws.badge}
                  </Badge>
                </div>
                <CardTitle className="text-lg sm:text-xl font-bold text-[#11152B]">{ws.title}</CardTitle>
                <p className="text-xs font-semibold text-[#44208C]">{ws.role}</p>
              </CardHeader>
              <CardContent className="space-y-4 p-4 sm:p-6 pt-0 sm:pt-0">
                <p className="text-xs text-slate-600 leading-relaxed">{ws.description}</p>
                <Button variant="ghost" size="sm" className="w-full justify-between text-[#44208C] hover:bg-purple-50 font-bold text-xs">
                  Enter Portal <ArrowRight className="h-3.5 w-3.5" />
                </Button>
              </CardContent>
            </Card>
          ))}
        </div>
      </section>

      {/* Subscription Plans */}
      <section className="py-8 sm:py-12 px-4 max-w-7xl mx-auto space-y-6">
        <div className="text-center space-y-2">
          <Badge className="bg-[#44208C] text-white">Commercial Subscriptions</Badge>
          <h2 className="text-2xl sm:text-3xl font-extrabold text-[#11152B]">
            Transparent Individual & Institutional Plans
          </h2>
          <p className="text-xs sm:text-sm text-slate-600 max-w-xl mx-auto">
            All prices are 15% South African VAT inclusive. Annual billing receives a 5% discount.
          </p>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
          {plans.map((plan, index) => (
            <Card key={index} className={`bg-white border-2 ${plan.popular ? 'border-[#44208C] shadow-lg relative' : 'border-slate-200 shadow-sm'}`}>
              {plan.popular && (
                <div className="absolute -top-3 left-1/2 -translate-x-1/2 bg-[#C9A34E] text-[#11152B] text-[10px] font-extrabold px-3 py-0.5 rounded-full uppercase tracking-wider">
                  MOST POPULAR
                </div>
              )}
              <CardHeader className="text-center pb-4 p-5">
                <CardTitle className="text-lg sm:text-xl font-bold text-[#11152B]">{plan.name}</CardTitle>
                <div className="flex items-baseline justify-center gap-1 mt-2">
                  <span className="text-3xl sm:text-4xl font-extrabold text-[#44208C]">{plan.price}</span>
                  <span className="text-xs text-slate-500">{plan.period}</span>
                </div>
                <p className="text-xs text-slate-500 mt-2">{plan.description}</p>
              </CardHeader>
              <CardContent className="space-y-4 p-5 pt-0">
                <ul className="space-y-2 text-xs">
                  {plan.features.map((feat, fIdx) => (
                    <li key={fIdx} className="flex items-center gap-2 text-slate-700">
                      <CheckCircle className="h-4 w-4 text-[#C9A34E] flex-shrink-0" />
                      <span>{feat}</span>
                    </li>
                  ))}
                </ul>
                <Button
                  onClick={() => navigate('/register')}
                  className={`w-full font-bold text-xs sm:text-sm ${plan.popular ? 'bg-[#44208C] hover:bg-[#33186B] text-white' : 'bg-slate-900 hover:bg-slate-800 text-white'}`}
                >
                  Select {plan.name}
                </Button>
              </CardContent>
            </Card>
          ))}
        </div>
      </section>

      {/* Footer */}
      <footer className="bg-[#11152B] text-white border-t border-slate-800 py-8 px-4">
        <div className="max-w-7xl mx-auto flex flex-col md:flex-row items-center justify-between gap-6">
          <div className="space-y-2 text-center md:text-left">
            <Logo size="md" variant="light-text" />
            <p className="text-xs text-slate-400">
              Lamp of Wisdom™ — Unified Intelligent Learning Ecosystem. All rights reserved.
            </p>
          </div>
          <div className="flex items-center gap-6 text-xs text-slate-300">
            <button onClick={() => navigate('/login')} className="hover:text-white">Sign In</button>
            <button onClick={() => navigate('/register')} className="hover:text-white">Register</button>
          </div>
        </div>
      </footer>
    </div>
  );
}
