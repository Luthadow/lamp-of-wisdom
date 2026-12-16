import React, { useState } from 'react';
import { Card, CardContent, CardHeader, CardTitle, CardDescription, CardFooter } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Badge } from '@/components/ui/badge';
import { Check, Sparkles, Shield, Zap, BookOpen, Mic, Camera, Award } from 'lucide-react';
import { SUBSCRIPTION_CATALOGUE, commercialEngine, SubscriptionTier, BillingFrequency } from '@/lib/commercialEngine';
import LampOfWisdomLogo from '@/components/common/LampOfWisdomLogo';
import { toast } from 'sonner';

export default function SubscriptionPlans() {
  const [frequency, setFrequency] = useState<BillingFrequency>('monthly');

  const handleSelectPlan = (tier: SubscriptionTier) => {
    const plan = SUBSCRIPTION_CATALOGUE[tier];
    const contribution = commercialEngine.calculateContribution(tier, frequency);
    toast.success(`Selected ${plan.name} (${frequency}). Contribution margin verified (R${contribution.netContribution}).`);
  };

  return (
    <div className="space-y-8 max-w-6xl mx-auto p-6 bg-[#F8F6F1] rounded-xl text-[#25213A]">
      {/* Header */}
      <div className="text-center space-y-3">
        <LampOfWisdomLogo height={65} className="mx-auto" />
        <div className="pt-2">
          <Badge className="bg-[#44208C] text-white px-3 py-1 text-xs font-semibold uppercase tracking-wider">
            Commercial Subscription Catalogue
          </Badge>
        </div>
        <h1 className="text-3xl font-extrabold text-[#11152B]">
          Choose Your Academic Subscription
        </h1>
        <p className="text-slate-600 text-sm max-w-2xl mx-auto">
          Unlock advanced AI tutoring, verified live classes, question paper generators, and curriculum-aligned study tools tailored for South African and international curricula.
        </p>

        {/* Billing Toggle */}
        <div className="flex items-center justify-center gap-4 pt-4">
          <span className={`text-sm font-medium ${frequency === 'monthly' ? 'text-[#44208C] font-bold' : 'text-slate-500'}`}>
            Monthly Billing
          </span>
          <button
            onClick={() => setFrequency(frequency === 'monthly' ? 'annual' : 'monthly')}
            className="relative inline-flex h-6 w-11 items-center rounded-full bg-[#44208C] transition-colors focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring focus-visible:ring-offset-2"
          >
            <span
              className={`inline-block h-4 w-4 transform rounded-full bg-white transition-transform ${
                frequency === 'annual' ? 'translate-x-6' : 'translate-x-1'
              }`}
            />
          </button>
          <span className={`text-sm font-medium flex items-center gap-1.5 ${frequency === 'annual' ? 'text-[#44208C] font-bold' : 'text-slate-500'}`}>
            Annual Billing
            <Badge variant="outline" className="text-emerald-700 border-emerald-300 bg-emerald-50 text-xs font-semibold">
              Save 5%
            </Badge>
          </span>
        </div>
      </div>

      {/* Pricing Cards Grid */}
      <div className="grid grid-cols-1 md:grid-cols-3 gap-8 pt-4">
        {(Object.keys(SUBSCRIPTION_CATALOGUE) as SubscriptionTier[]).map((tierKey) => {
          const plan = SUBSCRIPTION_CATALOGUE[tierKey];
          const contribution = commercialEngine.calculateContribution(tierKey, frequency);
          const displayPrice = frequency === 'monthly' ? plan.monthlyPriceZAR : Math.round(plan.annualPriceZAR / 12);

          return (
            <Card
              key={tierKey}
              className={`relative flex flex-col justify-between border-2 bg-white transition-all hover:shadow-xl ${
                tierKey === 'plus' ? 'border-[#44208C] shadow-lg scale-105' : 'border-slate-200'
              }`}
            >
              {tierKey === 'plus' && (
                <div className="absolute -top-3 left-1/2 transform -translate-x-1/2">
                  <Badge className="bg-[#44208C] text-white px-3 py-1 text-xs font-bold uppercase tracking-wider">
                    Most Popular
                  </Badge>
                </div>
              )}

              <CardHeader className="text-center pb-6">
                <CardTitle className="text-2xl font-bold text-[#11152B]">{plan.name}</CardTitle>
                <CardDescription className="text-xs text-slate-500 mt-1">
                  {tierKey === 'essential' && 'Essential academic tools for solid progress'}
                  {tierKey === 'plus' && 'Advanced learning & thorough exam preparation'}
                  {tierKey === 'premium' && 'The ultimate comprehensive learning experience'}
                </CardDescription>

                <div className="mt-6 flex items-baseline justify-center gap-1">
                  <span className="text-5xl font-extrabold text-[#11152B]">R{displayPrice}</span>
                  <span className="text-sm font-medium text-slate-500">/ month</span>
                </div>
                <p className="text-xs text-slate-500 mt-1">
                  {frequency === 'annual' ? `Billed annually (R${plan.annualPriceZAR.toLocaleString()}/yr)` : 'Billed monthly'} • VAT inclusive
                </p>
              </CardHeader>

              <CardContent className="space-y-4 flex-1 text-xs">
                <div className="space-y-2.5 text-slate-700">
                  <div className="flex items-center gap-2">
                    <Check className="h-4 w-4 text-emerald-600 shrink-0" />
                    <span>Up to <strong>{plan.maxSubjects} active subjects</strong></span>
                  </div>
                  <div className="flex items-center gap-2">
                    <Zap className="h-4 w-4 text-emerald-600 shrink-0" />
                    <span><strong>{plan.totalAISessions} AI Tutoring sessions</strong> ({plan.aiSessionsPerSubject}/subject)</span>
                  </div>
                  <div className="flex items-center gap-2">
                    <Mic className="h-4 w-4 text-emerald-600 shrink-0" />
                    <span><strong>{plan.aiVoiceMinutes} minutes</strong> AI Voice Tutor</span>
                  </div>
                  <div className="flex items-center gap-2">
                    <BookOpen className="h-4 w-4 text-emerald-600 shrink-0" />
                    <span><strong>{plan.totalExamPapers} Exam Papers</strong> with Memos</span>
                  </div>
                  <div className="flex items-center gap-2">
                    <Camera className="h-4 w-4 text-emerald-600 shrink-0" />
                    <span><strong>{plan.photoSolverRequests} Photo Solver</strong> requests</span>
                  </div>
                  <div className="flex items-center gap-2">
                    <Award className="h-4 w-4 text-emerald-600 shrink-0" />
                    <span><strong>{plan.competitionEntries} Competition entries</strong></span>
                  </div>
                  <div className="flex items-center gap-2">
                    <Shield className="h-4 w-4 text-emerald-600 shrink-0" />
                    <span><strong>{plan.liveClassCredits} Verified Live Tutor</strong> credits/mo</span>
                  </div>
                </div>

                {/* Contribution Audit badge */}
                <div className="pt-4 border-t text-[11px] text-slate-500 flex justify-between items-center">
                  <span>Contribution Target:</span>
                  <Badge variant="outline" className="text-emerald-700 bg-emerald-50 border-emerald-300">
                    R{contribution.netContribution} net / mo ✓
                  </Badge>
                </div>
              </CardContent>

              <CardFooter className="pt-4">
                <Button
                  onClick={() => handleSelectPlan(tierKey)}
                  className={`w-full font-bold py-5 ${
                    tierKey === 'plus' ? 'bg-[#44208C] hover:bg-[#33186B] text-white' : 'variant-outline'
                  }`}
                  variant={tierKey === 'plus' ? 'default' : 'outline'}
                >
                  Get {plan.name}
                </Button>
              </CardFooter>
            </Card>
          );
        })}
      </div>
    </div>
  );
}
