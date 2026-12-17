import React from 'react';
import LampOfWisdomLogo from '@/components/common/LampOfWisdomLogo';

interface LogoProps {
  size?: 'sm' | 'md' | 'lg';
  className?: string;
  variant?: 'full' | 'icon-only' | 'light-text';
}

export default function Logo({ size = 'md', className = '', variant = 'full' }: LogoProps) {
  const heightMap = {
    sm: 36,
    md: 44,
    lg: 56,
  };

  return (
    <div className={`flex items-center ${className}`}>
      <LampOfWisdomLogo height={heightMap[size]} variant={variant} />
    </div>
  );
}
