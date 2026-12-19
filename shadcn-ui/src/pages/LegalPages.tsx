import React from 'react';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { ArrowLeft, ShieldCheck, FileText, Lock } from 'lucide-react';
import { useNavigate } from 'react-router-dom';
import LampOfWisdomLogo from '@/components/common/LampOfWisdomLogo';

export function TermsPage() {
  const navigate = useNavigate();

  return (
    <div className="min-h-screen bg-[#F8F6F1] p-4 sm:p-6 text-[#11152B] font-sans">
      <div className="max-w-4xl mx-auto space-y-6">
        <Button variant="ghost" onClick={() => navigate(-1)} className="text-[#44208C]">
          <ArrowLeft className="h-4 w-4 mr-2" /> Back
        </Button>

        <Card className="bg-white border-slate-200 shadow-md">
          <CardHeader className="bg-[#11152B] text-white rounded-t-xl border-b-2 border-[#C9A34E]">
            <div className="flex items-center gap-3">
              <LampOfWisdomLogo height={36} variant="light-text" />
              <div>
                <CardTitle className="text-xl font-bold text-white">Terms of Service</CardTitle>
                <p className="text-xs text-slate-300">Nkanyezi Tech Solutions — Lamp of Wisdom™ Master Terms</p>
              </div>
            </div>
          </CardHeader>
          <CardContent className="p-6 space-y-4 text-xs leading-relaxed text-slate-700">
            <h3 className="font-bold text-sm text-[#11152B]">1. Commercial & Academic Terms</h3>
            <p>
              Welcome to <strong>Lamp of Wisdom™</strong>, a platform owned and operated by Nkanyezi Tech Solutions. By creating an account or accessing our services, you agree to comply with these Terms of Service.
            </p>

            <h3 className="font-bold text-sm text-[#11152B]">2. Intellectual Property & Digital Content Rights</h3>
            <p>
              All curriculum documents, past exam papers, AI Socratic tutoring frameworks, and digital textbooks are protected by copyright laws. Direct downloading of encrypted library content or unauthorized redistribution of exam materials is strictly prohibited.
            </p>

            <h3 className="font-bold text-sm text-[#11152B]">3. Tutor & Educational Disclaimers</h3>
            <p>
              Independent tutors and educators operating on the platform are responsible for their own tax affairs and statutory compliance. AI Tutors (Ralph & Melisa) provide step-by-step Socratic guidance aligned with CAPS, IEB, and international frameworks.
            </p>
          </CardContent>
        </Card>
      </div>
    </div>
  );
}

export function PrivacyPage() {
  const navigate = useNavigate();

  return (
    <div className="min-h-screen bg-[#F8F6F1] p-4 sm:p-6 text-[#11152B] font-sans">
      <div className="max-w-4xl mx-auto space-y-6">
        <Button variant="ghost" onClick={() => navigate(-1)} className="text-[#44208C]">
          <ArrowLeft className="h-4 w-4 mr-2" /> Back
        </Button>

        <Card className="bg-white border-slate-200 shadow-md">
          <CardHeader className="bg-[#11152B] text-white rounded-t-xl border-b-2 border-[#C9A34E]">
            <div className="flex items-center gap-3">
              <LampOfWisdomLogo height={36} variant="light-text" />
              <div>
                <CardTitle className="text-xl font-bold text-white">POPIA Privacy Policy</CardTitle>
                <p className="text-xs text-slate-300">Protection of Personal Information Act & Child Safeguarding Disclosures</p>
              </div>
            </div>
          </CardHeader>
          <CardContent className="p-6 space-y-4 text-xs leading-relaxed text-slate-700">
            <h3 className="font-bold text-sm text-[#11152B]">1. Data Protection & POPIA Compliance</h3>
            <p>
              Nkanyezi Tech Solutions is committed to protecting the privacy of learners, parents, teachers, and school administrators in accordance with the South African Protection of Personal Information Act (POPIA).
            </p>

            <h3 className="font-bold text-sm text-[#11152B]">2. Child Safety & Guardian Consent</h3>
            <p>
              Learner account data for minors is linked with parent/guardian consent. Personal data is never sold or transferred to third-party advertisers. All AI voice transcripts and photo problem scans are processed securely for learning intelligence only.
            </p>
          </CardContent>
        </Card>
      </div>
    </div>
  );
}
