import React, { useState, useEffect } from 'react';
import { Card, CardContent, CardHeader, CardTitle, CardDescription, CardFooter } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Badge } from '@/components/ui/badge';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select';
import { ShoppingCart, ShieldCheck, AlertCircle, RefreshCw } from 'lucide-react';
import { customSubscriptionEngine, CustomPremiumCartQuantities, OFFICIAL_UNIT_ADDON_CATALOGUE } from '@/lib/customSubscriptionEngine';
import { SubscriptionTier } from '@/lib/commercialEngine';
import LampOfWisdomLogo from '@/components/common/LampOfWisdomLogo';
import { toast } from 'sonner';

const CART_STORAGE_KEY = 'lampofwisdom_custom_cart';

export default function CustomPremiumCart() {
  const [selectedPlan, setSelectedPlan] = useState<SubscriptionTier | 'custom_premium'>('premium');
  const [quantities, setQuantities] = useState<CustomPremiumCartQuantities>(() => {
    try {
      const saved = localStorage.getItem(CART_STORAGE_KEY);
      return saved ? JSON.parse(saved) : customSubscriptionEngine.getDefaultReferenceCartQuantities();
    } catch {
      return customSubscriptionEngine.getDefaultReferenceCartQuantities();
    }
  });

  // Persist cart to localStorage across refreshes
  useEffect(() => {
    try {
      localStorage.setItem(CART_STORAGE_KEY, JSON.stringify(quantities));
    } catch {
      // Ignore storage errors
    }
  }, [quantities]);

  const baseTier: SubscriptionTier = selectedPlan === 'custom_premium' ? 'premium' : selectedPlan;
  const cartSummary = customSubscriptionEngine.calculateCustomPremiumCart(quantities, baseTier);
  const isEssential = selectedPlan === 'essential';

  // VAT calculations (15/115 rule for VAT-inclusive total)
  const vatAmount = Number((cartSummary.finalMonthlyTotalZAR * (15 / 115)).toFixed(2));
  const netAmount = Number((cartSummary.finalMonthlyTotalZAR - vatAmount).toFixed(2));

  const handleQuantityChange = (key: keyof CustomPremiumCartQuantities, val: number) => {
    const sanitizedVal = Math.max(0, isNaN(val) ? 0 : val);
    setQuantities(prev => ({ ...prev, [key]: sanitizedVal }));
  };

  const handleResetToReference = () => {
    setSelectedPlan('custom_premium');
    setQuantities(customSubscriptionEngine.getDefaultReferenceCartQuantities());
    toast.info('Cart reset to official reconciled reference Custom Premium configuration (R1,184/mo).');
  };

  return (
    <div className="space-y-6 text-[#11152B] font-sans">
      {/* Header */}
      <div className="flex flex-col md:flex-row items-start md:items-center justify-between gap-4 border-b pb-4 border-slate-200">
        <div className="space-y-1">
          <div className="flex items-center gap-2">
            <LampOfWisdomLogo height={36} />
            <Badge className="bg-[#44208C] text-white">Commercial Customisation</Badge>
            <Badge variant="outline" className="text-amber-800 bg-amber-50 border-amber-300 font-semibold">
              Backend-Authoritative Pricing
            </Badge>
          </div>
          <h2 className="text-2xl font-extrabold text-[#11152B]">
            Unified Subscription Customisation & Add-On Shopping Cart
          </h2>
          <p className="text-xs text-slate-600">
            Build your personalized learning subscription. Prices include 15% South African VAT.
          </p>
        </div>
        <Button variant="outline" size="sm" onClick={handleResetToReference} className="border-slate-300 text-xs">
          <RefreshCw className="h-3.5 w-3.5 mr-1.5 text-[#44208C]" />
          Reconciled R1,184 Reference Cart
        </Button>
      </div>

      {/* Plan Selector & Commercial Restriction Notice */}
      <Card className="border border-slate-200 bg-white">
        <CardContent className="p-4 flex flex-col sm:flex-row items-start sm:items-center justify-between gap-4">
          <div className="space-y-1">
            <label className="text-xs font-bold text-[#11152B] uppercase tracking-wider">Select Base Subscription Plan</label>
            <Select
              value={selectedPlan}
              onValueChange={(value) => {
                if (value === 'essential' || value === 'plus' || value === 'premium' || value === 'custom_premium') {
                  setSelectedPlan(value);
                }
              }}
            >
              <SelectTrigger className="w-64 font-bold text-[#44208C]">
                <SelectValue placeholder="Select Base Plan" />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="essential">Lamp Essential (R149/mo - 0 AI Voice Mins)</SelectItem>
                <SelectItem value="plus">Lamp Plus (R249/mo - 15 AI Voice Mins)</SelectItem>
                <SelectItem value="premium">Lamp Premium (R349/mo - 30 AI Voice Mins)</SelectItem>
                <SelectItem value="custom_premium">Lamp Custom Premium (R349/mo Base + Add-Ons)</SelectItem>
              </SelectContent>
            </Select>
          </div>

          {isEssential && (
            <div className="p-3 bg-amber-50 border border-amber-200 rounded-lg flex items-center gap-2 text-xs text-amber-900">
              <AlertCircle className="h-4 w-4 text-amber-700 flex-shrink-0" />
              <span>
                <strong>Essential Commercial Restriction:</strong> Standalone Voice AI and Photo Solver are restricted on Essential (R149). Upgrade to Plus or Premium to enable these add-ons.
              </span>
            </div>
          )}
        </CardContent>
      </Card>

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        {/* Quantity Controls List */}
        <div className="lg:col-span-2 space-y-4">
          {/* Base Plan Detail Card */}
          <Card className="border-l-4 border-l-[#44208C] bg-white">
            <CardHeader className="py-3">
              <div className="flex items-center justify-between">
                <div>
                  <CardTitle className="text-base font-bold text-[#11152B]">
                    Base Subscription: {cartSummary.baseTierPriceZAR === 149 ? 'Lamp Essential' : cartSummary.baseTierPriceZAR === 249 ? 'Lamp Plus' : 'Lamp Premium'}
                  </CardTitle>
                  <CardDescription className="text-xs">
                    Included Allowance: {cartSummary.baseTierPriceZAR === 149 ? '0' : cartSummary.baseTierPriceZAR === 249 ? '15' : '30'} AI Voice Minutes/month included.
                  </CardDescription>
                </div>
                <div className="text-lg font-extrabold text-[#44208C]">
                  R{cartSummary.baseTierPriceZAR.toFixed(2)} / mo
                </div>
              </div>
            </CardHeader>
          </Card>

          {/* Add-On Items List */}
          <Card className="bg-white border border-slate-200">
            <CardHeader className="py-3 border-b border-slate-100">
              <CardTitle className="text-sm font-bold text-[#11152B]">
                Universal Add-on Catalogue (Backend Authoritative Unit Prices)
              </CardTitle>
            </CardHeader>
            <CardContent className="divide-y divide-slate-100 p-0">
              {/* Exam Papers */}
              <div className="p-4 flex items-center justify-between gap-4">
                <div>
                  <div className="font-bold text-sm text-[#11152B]">{OFFICIAL_UNIT_ADDON_CATALOGUE.exam_papers.name}</div>
                  <div className="text-xs text-slate-500">R{OFFICIAL_UNIT_ADDON_CATALOGUE.exam_papers.unitPriceZAR.toFixed(2)} {OFFICIAL_UNIT_ADDON_CATALOGUE.exam_papers.unitLabel}</div>
                </div>
                <div className="flex items-center gap-3">
                  <Input
                    type="number"
                    min="0"
                    className="w-20 text-center font-bold text-sm"
                    value={quantities.examPapersQty}
                    onChange={e => handleQuantityChange('examPapersQty', parseInt(e.target.value))}
                  />
                  <div className="w-24 text-right font-bold text-sm text-[#11152B]">
                    R{(quantities.examPapersQty * OFFICIAL_UNIT_ADDON_CATALOGUE.exam_papers.unitPriceZAR).toFixed(2)}
                  </div>
                </div>
              </div>

              {/* Live Tutor Classes */}
              <div className="p-4 flex items-center justify-between gap-4">
                <div>
                  <div className="font-bold text-sm text-[#11152B]">{OFFICIAL_UNIT_ADDON_CATALOGUE.live_tutor_classes.name}</div>
                  <div className="text-xs text-slate-500">R{OFFICIAL_UNIT_ADDON_CATALOGUE.live_tutor_classes.unitPriceZAR.toFixed(2)} {OFFICIAL_UNIT_ADDON_CATALOGUE.live_tutor_classes.unitLabel}</div>
                </div>
                <div className="flex items-center gap-3">
                  <Input
                    type="number"
                    min="0"
                    className="w-20 text-center font-bold text-sm"
                    value={quantities.tutorClassesQty}
                    onChange={e => handleQuantityChange('tutorClassesQty', parseInt(e.target.value))}
                  />
                  <div className="w-24 text-right font-bold text-sm text-[#11152B]">
                    R{(quantities.tutorClassesQty * OFFICIAL_UNIT_ADDON_CATALOGUE.live_tutor_classes.unitPriceZAR).toFixed(2)}
                  </div>
                </div>
              </div>

              {/* AI Voice Minutes */}
              <div className={`p-4 flex items-center justify-between gap-4 ${isEssential ? 'opacity-50 bg-slate-50' : ''}`}>
                <div>
                  <div className="font-bold text-sm text-[#11152B] flex items-center gap-2">
                    {OFFICIAL_UNIT_ADDON_CATALOGUE.ai_voice_tutor.name}
                    {isEssential && <Badge variant="outline" className="text-[10px] text-amber-700 bg-amber-50">Restricted on Essential</Badge>}
                  </div>
                  <div className="text-xs text-slate-500">
                    R{OFFICIAL_UNIT_ADDON_CATALOGUE.ai_voice_tutor.unitPriceZAR.toFixed(2)} {OFFICIAL_UNIT_ADDON_CATALOGUE.ai_voice_tutor.unitLabel} (Preserved separately from included minutes)
                  </div>
                </div>
                <div className="flex items-center gap-3">
                  <Input
                    type="number"
                    min="0"
                    disabled={isEssential}
                    className="w-20 text-center font-bold text-sm"
                    value={isEssential ? 0 : quantities.voiceMinutesQty}
                    onChange={e => handleQuantityChange('voiceMinutesQty', parseInt(e.target.value))}
                  />
                  <div className="w-24 text-right font-bold text-sm text-[#11152B]">
                    R{((isEssential ? 0 : quantities.voiceMinutesQty) * OFFICIAL_UNIT_ADDON_CATALOGUE.ai_voice_tutor.unitPriceZAR).toFixed(2)}
                  </div>
                </div>
              </div>

              {/* Photo Solver */}
              <div className={`p-4 flex items-center justify-between gap-4 ${isEssential ? 'opacity-50 bg-slate-50' : ''}`}>
                <div>
                  <div className="font-bold text-sm text-[#11152B] flex items-center gap-2">
                    {OFFICIAL_UNIT_ADDON_CATALOGUE.photo_solver.name}
                    {isEssential && <Badge variant="outline" className="text-[10px] text-amber-700 bg-amber-50">Restricted on Essential</Badge>}
                  </div>
                  <div className="text-xs text-slate-500">R{OFFICIAL_UNIT_ADDON_CATALOGUE.photo_solver.unitPriceZAR.toFixed(2)} {OFFICIAL_UNIT_ADDON_CATALOGUE.photo_solver.unitLabel}</div>
                </div>
                <div className="flex items-center gap-3">
                  <Input
                    type="number"
                    min="0"
                    disabled={isEssential}
                    className="w-20 text-center font-bold text-sm"
                    value={isEssential ? 0 : quantities.photoScansQty}
                    onChange={e => handleQuantityChange('photoScansQty', parseInt(e.target.value))}
                  />
                  <div className="w-24 text-right font-bold text-sm text-[#11152B]">
                    R{((isEssential ? 0 : quantities.photoScansQty) * OFFICIAL_UNIT_ADDON_CATALOGUE.photo_solver.unitPriceZAR).toFixed(2)}
                  </div>
                </div>
              </div>

              {/* Practice Question Sets */}
              <div className="p-4 flex items-center justify-between gap-4">
                <div>
                  <div className="font-bold text-sm text-[#11152B]">{OFFICIAL_UNIT_ADDON_CATALOGUE.practice_sets.name}</div>
                  <div className="text-xs text-slate-500">R{OFFICIAL_UNIT_ADDON_CATALOGUE.practice_sets.unitPriceZAR.toFixed(2)} {OFFICIAL_UNIT_ADDON_CATALOGUE.practice_sets.unitLabel}</div>
                </div>
                <div className="flex items-center gap-3">
                  <Input
                    type="number"
                    min="0"
                    className="w-20 text-center font-bold text-sm"
                    value={quantities.practiceSetsQty}
                    onChange={e => handleQuantityChange('practiceSetsQty', parseInt(e.target.value))}
                  />
                  <div className="w-24 text-right font-bold text-sm text-[#11152B]">
                    R{(quantities.practiceSetsQty * OFFICIAL_UNIT_ADDON_CATALOGUE.practice_sets.unitPriceZAR).toFixed(2)}
                  </div>
                </div>
              </div>

              {/* AI Tutor Sessions */}
              <div className="p-4 flex items-center justify-between gap-4">
                <div>
                  <div className="font-bold text-sm text-[#11152B]">{OFFICIAL_UNIT_ADDON_CATALOGUE.ai_text_tutoring.name}</div>
                  <div className="text-xs text-slate-500">R{OFFICIAL_UNIT_ADDON_CATALOGUE.ai_text_tutoring.unitPriceZAR.toFixed(2)} {OFFICIAL_UNIT_ADDON_CATALOGUE.ai_text_tutoring.unitLabel}</div>
                </div>
                <div className="flex items-center gap-3">
                  <Input
                    type="number"
                    min="0"
                    className="w-20 text-center font-bold text-sm"
                    value={quantities.aiTextSessionsQty}
                    onChange={e => handleQuantityChange('aiTextSessionsQty', parseInt(e.target.value))}
                  />
                  <div className="w-24 text-right font-bold text-sm text-[#11152B]">
                    R{(quantities.aiTextSessionsQty * OFFICIAL_UNIT_ADDON_CATALOGUE.ai_text_tutoring.unitPriceZAR).toFixed(2)}
                  </div>
                </div>
              </div>
            </CardContent>
          </Card>
        </div>

        {/* Live Cart Order Summary & VAT Breakdown */}
        <div className="space-y-4">
          <Card className="bg-white border-2 border-[#44208C]">
            <CardHeader className="bg-[#44208C] text-white py-4">
              <CardTitle className="text-lg flex items-center gap-2">
                <ShoppingCart className="h-5 w-5 text-[#C9A34E]" />
                Cart Order Summary
              </CardTitle>
            </CardHeader>
            <CardContent className="space-y-3 pt-4 text-xs">
              <div className="flex justify-between text-slate-600">
                <span>Base Subscription ({selectedPlan.toUpperCase()})</span>
                <span className="font-bold">R{cartSummary.baseTierPriceZAR.toFixed(2)}</span>
              </div>

              <div className="flex justify-between text-slate-600">
                <span>Included Voice Minutes</span>
                <span className="font-bold">{cartSummary.baseTierPriceZAR === 149 ? '0' : cartSummary.baseTierPriceZAR === 249 ? '15' : '30'} mins/mo</span>
              </div>

              <div className="flex justify-between text-slate-600">
                <span>Add-ons Subtotal</span>
                <span className="font-bold">R{cartSummary.totalAddOnsSubtotalZAR.toFixed(2)}</span>
              </div>

              <div className="border-t pt-2 space-y-1">
                <div className="flex justify-between text-slate-500 text-[11px]">
                  <span>Net Amount (Excl. VAT)</span>
                  <span>R{netAmount.toFixed(2)}</span>
                </div>
                <div className="flex justify-between text-slate-500 text-[11px]">
                  <span>15% South African VAT (15/115)</span>
                  <span>R{vatAmount.toFixed(2)}</span>
                </div>
              </div>

              <div className="border-t pt-3 flex justify-between items-center text-sm font-extrabold text-[#11152B]">
                <span>Total Monthly Recurring</span>
                <span className="text-[#44208C] text-xl">R{cartSummary.finalMonthlyTotalZAR.toFixed(2)}</span>
              </div>
              <p className="text-[10px] text-slate-400">All prices are 15% VAT inclusive.</p>
            </CardContent>

            <CardFooter className="flex flex-col gap-2 pt-0">
              <Button
                className="w-full bg-[#44208C] hover:bg-[#33186B] text-white font-bold"
                onClick={() => toast.success(`Order summary ready: Total R${cartSummary.finalMonthlyTotalZAR.toFixed(2)}/mo (VAT R${vatAmount.toFixed(2)})`)}
              >
                Proceed to Checkout Summary
              </Button>

              <div className="flex items-center justify-center gap-1 text-[10px] text-slate-500">
                <ShieldCheck className="h-3 w-3 text-emerald-600" />
                Launch Gate Safeguard: Live Payments Blocked
              </div>
            </CardFooter>
          </Card>
        </div>
      </div>
    </div>
  );
}
