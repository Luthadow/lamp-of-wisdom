import React, { useState } from 'react';
import { Card, CardContent, CardHeader, CardTitle, CardDescription, CardFooter } from '@/components/ui/card';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { Switch } from '@/components/ui/switch';
import { Save, Plus, Edit2, ShieldCheck, Zap, Server } from 'lucide-react';
import { toast } from 'sonner';

interface PricingPlan {
  id: string;
  name: string;
  price: string;
  billingCycle: 'Monthly' | 'Annually';
  features: string[];
  isActive: boolean;
  icon: React.ElementType;
}

const initialPlans: PricingPlan[] = [
  {
    id: 'plan_basic',
    name: 'Basic Learner',
    price: '0.00',
    billingCycle: 'Monthly',
    features: ['Access to core subjects', 'Community forum access', 'Standard support'],
    isActive: true,
    icon: Zap
  },
  {
    id: 'plan_pro',
    name: 'Pro Learner',
    price: '29.99',
    billingCycle: 'Monthly',
    features: ['All Basic features', 'AI Tutor access (30 mins/mo)', 'Priority support', 'Unlimited practice tests'],
    isActive: true,
    icon: ShieldCheck
  },
  {
    id: 'plan_enterprise',
    name: 'School Enterprise',
    price: '199.99',
    billingCycle: 'Monthly',
    features: ['All Pro features', 'Custom branding', 'Dedicated account manager', 'SAML SSO', 'Analytics dashboard'],
    isActive: true,
    icon: Server
  }
];

export default function PlansPricing() {
  const [plans, setPlans] = useState<PricingPlan[]>(initialPlans);
  const [editingPlanId, setEditingPlanId] = useState<string | null>(null);

  // Temporary state for the plan being edited
  const [editPrice, setEditPrice] = useState('');
  const [editName, setEditName] = useState('');

  const handleEditClick = (plan: PricingPlan) => {
    setEditingPlanId(plan.id);
    setEditPrice(plan.price);
    setEditName(plan.name);
  };

  const handleSavePlan = (planId: string) => {
    setPlans(prev => prev.map(p => {
      if (p.id === planId) {
        return { ...p, name: editName, price: editPrice };
      }
      return p;
    }));
    setEditingPlanId(null);
    toast.success('Plan details updated successfully.');
  };

  const handleToggleActive = (planId: string, checked: boolean) => {
    setPlans(prev => prev.map(p => p.id === planId ? { ...p, isActive: checked } : p));
    toast.info(checked ? 'Plan activated.' : 'Plan deactivated.');
  };

  return (
    <div className="space-y-6 animate-in fade-in slide-in-from-bottom-4 duration-500">
      <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
        <div>
          <h2 className="text-2xl font-bold text-[#11152B]">Plans & Pricing</h2>
          <p className="text-sm text-slate-500">Manage subscription tiers, pricing, and features available to users.</p>
        </div>
        <Button className="bg-[#44208C] hover:bg-[#33186B] text-white">
          <Plus className="mr-2 h-4 w-4" />
          Create New Plan
        </Button>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
        {plans.map((plan) => {
          const Icon = plan.icon;
          const isEditing = editingPlanId === plan.id;

          return (
            <Card key={plan.id} className={`border-slate-200 shadow-sm relative overflow-hidden flex flex-col ${!plan.isActive ? 'opacity-70 grayscale-[0.5]' : ''}`}>
              {!plan.isActive && (
                <div className="absolute top-0 right-0 bg-slate-200 text-slate-600 text-[10px] font-bold px-3 py-1 rounded-bl-lg z-10">
                  INACTIVE
                </div>
              )}
              <CardHeader className="bg-slate-50/50 border-b border-slate-100 pb-4">
                <div className="flex items-center justify-between mb-2">
                  <div className="h-10 w-10 rounded-full bg-purple-100 flex items-center justify-center">
                    <Icon className="h-5 w-5 text-[#44208C]" />
                  </div>
                  <div className="flex items-center space-x-2">
                    <Switch
                      checked={plan.isActive}
                      onCheckedChange={(checked) => handleToggleActive(plan.id, checked)}
                      id={`active-${plan.id}`}
                    />
                  </div>
                </div>

                {isEditing ? (
                  <div className="space-y-3 mt-4">
                    <div className="space-y-1">
                      <Label className="text-xs text-slate-500">Plan Name</Label>
                      <Input
                        value={editName}
                        onChange={(e) => setEditName(e.target.value)}
                        className="h-8 text-sm bg-white"
                      />
                    </div>
                    <div className="space-y-1">
                      <Label className="text-xs text-slate-500">Price ($)</Label>
                      <Input
                        type="number"
                        step="0.01"
                        value={editPrice}
                        onChange={(e) => setEditPrice(e.target.value)}
                        className="h-8 text-sm bg-white"
                      />
                    </div>
                  </div>
                ) : (
                  <>
                    <CardTitle className="text-lg font-bold text-[#11152B] mt-2">{plan.name}</CardTitle>
                    <div className="flex items-baseline gap-1 mt-1">
                      <span className="text-2xl font-extrabold text-[#44208C]">${plan.price}</span>
                      <span className="text-xs text-slate-500">/ {plan.billingCycle.toLowerCase()}</span>
                    </div>
                  </>
                )}
              </CardHeader>
              <CardContent className="pt-6 flex-1">
                <p className="text-xs font-semibold text-slate-700 uppercase tracking-wider mb-4">Included Features</p>
                <ul className="space-y-3">
                  {plan.features.map((feature, idx) => (
                    <li key={idx} className="flex items-start">
                      <ShieldCheck className="h-4 w-4 text-emerald-500 mr-2 shrink-0 mt-0.5" />
                      <span className="text-sm text-slate-600">{feature}</span>
                    </li>
                  ))}
                </ul>
              </CardContent>
              <CardFooter className="bg-slate-50 border-t border-slate-100 p-4">
                {isEditing ? (
                  <div className="flex gap-2 w-full">
                    <Button
                      variant="outline"
                      className="w-full text-slate-600"
                      onClick={() => setEditingPlanId(null)}
                    >
                      Cancel
                    </Button>
                    <Button
                      className="w-full bg-[#44208C] hover:bg-[#33186B] text-white"
                      onClick={() => handleSavePlan(plan.id)}
                    >
                      <Save className="h-4 w-4 mr-2" />
                      Save
                    </Button>
                  </div>
                ) : (
                  <Button
                    variant="outline"
                    className="w-full text-[#44208C] border-purple-200 hover:bg-purple-50"
                    onClick={() => handleEditClick(plan)}
                  >
                    <Edit2 className="h-4 w-4 mr-2" />
                    Edit Plan Details
                  </Button>
                )}
              </CardFooter>
            </Card>
          );
        })}
      </div>
    </div>
  );
}
