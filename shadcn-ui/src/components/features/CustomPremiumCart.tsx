import React, { useState } from 'react';
import { Card, CardContent, CardHeader, CardTitle, CardDescription, CardFooter } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Badge } from '@/components/ui/badge';
import { ShoppingCart, Sparkles, Check, Info, ShieldCheck } from 'lucide-react';
import { customSubscriptionEngine, CustomPremiumCartQuantities, OFFICIAL_UNIT_ADDON_CATALOGUE } from '@/lib/customSubscriptionEngine';
import { BRAND_CONFIG } from '@/lib/brandConfig';
import { toast } from 'sonner';

export default function CustomPremiumCart() {
  const [quantities, setQuantities] = useState<CustomPremiumCartQuantities>(
    customSubscriptionEngine.getDefaultReferenceCartQuantities()
  );

  const cartSummary = customSubscriptionEngine.calculateCustomPremiumCart(quantities, 'premium');

  const handleQuantityChange = (key: keyof CustomPremiumCartQuantities, val: number) => {
    const sanitizedVal = Math.max(0, isNaN(val) ? 0 : val);
    setQuantities(prev => ({ ...prev, [key]: sanitizedVal }));
  };

  const handleResetToReference = () => {
    setQuantities(customSubscriptionEngine.getDefaultReferenceCartQuantities());
    toast.info('Cart reset to official reference Custom Premium configuration.');
  };

  return (
    <div className="max-w-4xl mx-auto p-6 space-y-6 bg-[#F8F6F1] rounded-xl text-[#25213A]">
      <div className="flex flex-col md:flex-row items-start md:items-center justify-between gap-4 border-b pb-4 border-slate-200">
        <div>
          <div className="flex items-center gap-2">
            <Badge className="bg-[#44208C] text-white">Custom Premium Builder</Badge>
            <Badge variant="outline" className="text-amber-700 bg-amber-50 border-amber-300">
              Official Product Owner Pricing
            </Badge>
          </div>
          <h2 className="text-2xl font-extrabold text-[#11152B] mt-2">
            Dynamic Custom Subscription Builder
          </h2>
          <p className="text-xs text-slate-600">
            Customize your additional learning benefits. Base Premium (R349/mo) includes baseline allowances.
          </p>
        </div>
        <Button variant="outline" size="sm" onClick={handleResetToReference}>
          Reset Reference Cart
        </Button>
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        {/* Quantity Controls List */}
        <div className="lg:col-span-2 space-y-4">
          {/* Base Premium Included Card */}
          <Card className="border-l-4 border-l-[#44208C] bg-white">
            <CardHeader className="py-3">
              <div className="flex items-center justify-between">
                <div>
                  <CardTitle className="text-base font-bold text-[#11152B]">
                    Base Subscription: Lamp Premium
                  </CardTitle>
                  <CardDescription className="text-xs">
                    Includes 60 exam papers, 8 live credits, 30 voice mins, 25 photo scans, 200 practice sets.
                  </CardDescription>
                </div>
                <div className="text-lg font-extrabold text-[#44208C]">R349.00 / mo</div>
              </div>
            </CardHeader>
          </Card>

          {/* Unit Items Inputs */}
          <Card className="bg-white">
            <CardHeader className="py-3 border-b">
              <CardTitle className="text-sm font-bold text-[#11152B]">
                Add-on Item Selection (Unit Prices)
              </CardTitle>
            </CardHeader>
            <CardContent className="divide-y p-0">
              {/* Exam Papers */}
              <div className="p-4 flex items-center justify-between gap-4">
                <div>
                  <div className="font-semibold text-sm">Examination Papers & Memos</div>
                  <div className="text-xs text-slate-500">R12.00 per paper</div>
                </div>
                <div className="flex items-center gap-3">
                  <Input
                    type="number"
                    min="0"
                    className="w-20 text-center text-sm font-semibold"
                    value={quantities.examPapersQty}
                    onChange={e => handleQuantityChange('examPapersQty', parseInt(e.target.value))}
                  />
                  <div className="w-24 text-right font-bold text-sm text-[#11152B]">
                    R{(quantities.examPapersQty * 12).toFixed(2)}
                  </div>
                </div>
              </div>

              {/* Live Tutor Classes */}
              <div className="p-4 flex items-center justify-between gap-4">
                <div>
                  <div className="font-semibold text-sm">Live Group Tutor Classes</div>
                  <div className="text-xs text-slate-500">R45.00 per class credit</div>
                </div>
                <div className="flex items-center gap-3">
                  <Input
                    type="number"
                    min="0"
                    className="w-20 text-center text-sm font-semibold"
                    value={quantities.tutorClassesQty}
                    onChange={e => handleQuantityChange('tutorClassesQty', parseInt(e.target.value))}
                  />
                  <div className="w-24 text-right font-bold text-sm text-[#11152B]">
                    R{(quantities.tutorClassesQty * 45).toFixed(2)}
                  </div>
                </div>
              </div>

              {/* AI Voice Tutor */}
              <div className="p-4 flex items-center justify-between gap-4">
                <div>
                  <div className="font-semibold text-sm">AI Voice Tutor Minutes</div>
                  <div className="text-xs text-slate-500">R1.50 per minute</div>
                </div>
                <div className="flex items-center gap-3">
                  <Input
                    type="number"
                    min="0"
                    className="w-20 text-center text-sm font-semibold"
                    value={quantities.voiceMinutesQty}
                    onChange={e => handleQuantityChange('voiceMinutesQty', parseInt(e.target.value))}
                  />
                  <div className="w-24 text-right font-bold text-sm text-[#11152B]">
                    R{(quantities.voiceMinutesQty * 1.5).toFixed(2)}
                  </div>
                </div>
              </div>

              {/* Photo Solver */}
              <div className="p-4 flex items-center justify-between gap-4">
                <div>
                  <div className="font-semibold text-sm">Photo Solver Scans</div>
                  <div className="text-xs text-slate-500">R2.00 per scan</div>
                </div>
                <div className="flex items-center gap-3">
                  <Input
                    type="number"
                    min="0"
                    className="w-20 text-center text-sm font-semibold"
                    value={quantities.photoScansQty}
                    onChange={e => handleQuantityChange('photoScansQty', parseInt(e.target.value))}
                  />
                  <div className="w-24 text-right font-bold text-sm text-[#11152B]">
                    R{(quantities.photoScansQty * 2).toFixed(2)}
                  </div>
                </div>
              </div>

              {/* Practice Sets */}
              <div className="p-4 flex items-center justify-between gap-4">
                <div>
                  <div className="font-semibold text-sm">Practice Question Sets</div>
                  <div className="text-xs text-slate-500">R8.00 per set</div>
                </div>
                <div className="flex items-center gap-3">
                  <Input
                    type="number"
                    min="0"
                    className="w-20 text-center text-sm font-semibold"
                    value={quantities.practiceSetsQty}
                    onChange={e => handleQuantityChange('practiceSetsQty', parseInt(e.target.value))}
                  />
                  <div className="w-24 text-right font-bold text-sm text-[#11152B]">
                    R{(quantities.practiceSetsQty * 8).toFixed(2)}
                  </div>
                </div>
              </div>

              {/* AI Text Tutoring */}
              <div className="p-4 flex items-center justify-between gap-4">
                <div>
                  <div className="font-semibold text-sm">AI Text Tutoring Sessions</div>
                  <div className="text-xs text-slate-500">R5.00 per session</div>
                </div>
                <div className="flex items-center gap-3">
                  <Input
                    type="number"
                    min="0"
                    className="w-20 text-center text-sm font-semibold"
                    value={quantities.aiTextSessionsQty}
                    onChange={e => handleQuantityChange('aiTextSessionsQty', parseInt(e.target.value))}
                  />
                  <div className="w-24 text-right font-bold text-sm text-[#11152B]">
                    R{(quantities.aiTextSessionsQty * 5).toFixed(2)}
                  </div>
                </div>
              </div>
            </CardContent>
          </Card>
        </div>

        {/* Live Cart Order Summary */}
        <div className="space-y-4">
          <Card className="bg-white border-2 border-[#44208C]">
            <CardHeader className="bg-[#44208C] text-white py-4">
              <CardTitle className="text-lg flex items-center gap-2">
                <ShoppingCart className="h-5 w-5 text-[#C9A34E]" />
                Cart Summary
              </CardTitle>
            </CardHeader>
            <CardContent className="space-y-3 pt-4 text-xs">
              <div className="flex justify-between text-slate-600">
                <span>Lamp Premium Base</span>
                <span className="font-semibold">R349.00</span>
              </div>
              <div className="flex justify-between text-slate-600">
                <span>Add-ons Subtotal</span>
                <span className="font-semibold">R{cartSummary.totalAddOnsSubtotalZAR.toFixed(2)}</span>
              </div>
              <div className="border-t pt-3 flex justify-between items-center text-sm font-extrabold text-[#11152B]">
                <span>Total Monthly Recurring</span>
                <span className="text-[#44208C] text-lg">R{cartSummary.finalMonthlyTotalZAR.toFixed(2)}</span>
              </div>
              <p className="text-[10px] text-slate-400">Includes 15% VAT & payment processing fees.</p>
            </CardContent>
            <CardFooter className="flex flex-col gap-2 pt-0">
              <Button
                className="w-full bg-[#44208C] hover:bg-[#33186B] text-white font-bold"
                onClick={() => toast.success(`Quotation created for Custom Premium at R${cartSummary.finalMonthlyTotalZAR.toFixed(2)}/mo`)}
              >
                Request Custom Quotation
              </Button>
              <div className="flex items-center justify-center gap-1 text-[10px] text-slate-500">
                <ShieldCheck className="h-3 w-3 text-emerald-600" />
                Launch Gate Safeguard: Payment Activation Blocked
              </div>
            </CardFooter>
          </Card>
        </div>
      </div>
    </div>
  );
}
