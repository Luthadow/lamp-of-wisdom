import React from 'react';

interface LampOfWisdomLogoProps {
  className?: string;
  variant?: 'full' | 'icon-only' | 'light-text';
  height?: number | string;
  width?: number | string;
}

export default function LampOfWisdomLogo({
  className = '',
  variant = 'full',
  height = 50,
  width
}: LampOfWisdomLogoProps) {
  const textColor = variant === 'light-text' ? '#FFFFFF' : '#0B2240';
  const calculatedWidth = width || (variant === 'icon-only' ? height : undefined);

  return (
    <div className={`inline-flex items-center select-none ${className}`}>
      <svg
        viewBox={variant === 'icon-only' ? "0 0 160 160" : "0 0 540 180"}
        height={height}
        width={calculatedWidth}
        fill="none"
        xmlns="http://www.w3.org/2000/svg"
        aria-label="Lamp of Wisdom Study Platform Logo"
      >
        {/* Flame Symbol */}
        <g id="Flame">
          <path
            d="M 80 15 C 85 45, 115 55, 115 80 C 115 105, 95 120, 80 120 C 65 120, 45 105, 45 80 C 45 55, 75 45, 80 15 Z"
            fill="#F5A623"
          />
          <path
            d="M 80 35 C 83 55, 100 65, 100 82 C 100 98, 88 108, 80 108 C 72 108, 60 98, 60 82 C 60 65, 77 55, 80 35 Z"
            fill="#FFAE00"
          />
          <path
            d="M 80 50 C 82 65, 92 72, 92 85 C 92 95, 84 102, 80 102 C 76 102, 68 95, 68 85 C 68 72, 78 65, 80 50 Z"
            fill="#FFF"
            opacity="0.85"
          />
        </g>

        {/* Open Book Base */}
        <g id="OpenBook">
          <path
            d="M 20 105 C 45 92, 75 92, 80 108 C 85 92, 115 92, 140 105 L 140 138 C 115 125, 85 125, 80 138 C 75 125, 45 125, 20 138 Z"
            fill="#0B2240"
          />
        </g>

        {variant !== 'icon-only' && (
          <>
            {/* Vertical Divider Line */}
            <line x1="165" y1="25" x2="165" y2="145" stroke={textColor} strokeWidth="4" strokeLinecap="round" />

            {/* Title Text: LAMP OF WISDOM */}
            <text x="185" y="70" fontFamily="'Inter', 'Arial Black', sans-serif" fontWeight="900" fontSize="42" fill={textColor} letterSpacing="1">
              LAMP OF
            </text>
            <text x="185" y="118" fontFamily="'Inter', 'Arial Black', sans-serif" fontWeight="900" fontSize="42" fill={textColor} letterSpacing="1">
              WISDOM
            </text>

            {/* Subtitle Lines & Text */}
            <line x1="185" y1="148" x2="265" y2="148" stroke="#F5A623" strokeWidth="3" strokeLinecap="round" />
            <text x="278" y="152" fontFamily="'Inter', sans-serif" fontWeight="800" fontSize="15" fill={textColor} letterSpacing="4">
              STUDY PLATFORM
            </text>
            <line x1="455" y1="148" x2="535" y2="148" stroke="#F5A623" strokeWidth="3" strokeLinecap="round" />
          </>
        )}
      </svg>
    </div>
  );
}
