import React, { useState } from 'react';
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@/components/ui/tabs';
import SubscriptionPlans from '@/components/features/SubscriptionPlans';
import CustomPremiumCart from '@/components/features/CustomPremiumCart';
import { useSearchParams } from 'react-router-dom';

export default function SubscriptionCheckoutPage() {
  const [searchParams] = useSearchParams();
  const initialTab = searchParams.get('tab') === 'cart' ? 'cart' : 'plans';
  const [activeTab, setActiveTab] = useState(initialTab);

  return (
    <div className="space-y-6 text-[#11152B] font-sans">
      <Tabs value={activeTab} onValueChange={setActiveTab} className="w-full">
          <div className="flex justify-center mb-6">
            <TabsList className="grid grid-cols-2 w-full max-w-md bg-white border border-slate-200 p-1 rounded-xl shadow-xs">
              <TabsTrigger value="plans" className="text-xs font-bold data-[state=active]:bg-[#44208C] data-[state=active]:text-white">
                Standard Commercial Plans
              </TabsTrigger>
              <TabsTrigger value="cart" className="text-xs font-bold data-[state=active]:bg-[#44208C] data-[state=active]:text-white">
                Custom Cart & Add-Ons
              </TabsTrigger>
            </TabsList>
          </div>

          <TabsContent value="plans">
            <SubscriptionPlans />
          </TabsContent>

          <TabsContent value="cart">
            <CustomPremiumCart />
          </TabsContent>
        </Tabs>
    </div>
  );
}
