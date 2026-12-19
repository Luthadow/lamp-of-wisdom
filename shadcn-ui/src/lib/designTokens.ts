// Lamp of Wisdom™ — Prestige & Excellence Enterprise Design System Tokens

export const DESIGN_TOKENS = {
  colors: {
    royalPurple: '#44208C',
    champagneGold: '#C9A34E',
    midnightNavy: '#11152B',
    warmIvory: '#F8F6F1',
    royalLavender: '#7351B8',
    softLilac: '#E8E3F0',
    pureWhite: '#FFFFFF',
    primaryText: '#25213A',
    secondaryText: '#777386',
    success: '#18865B',
    warning: '#D69A2D',
    error: '#C94350'
  },
  typography: {
    fontFamily: 'Inter, system-ui, -apple-system, sans-serif',
    weights: {
      regular: 400,
      medium: 500,
      semibold: 600,
      bold: 700,
      extrabold: 800
    }
  },
  spacing: {
    xs: '0.25rem',
    sm: '0.5rem',
    md: '1rem',
    lg: '1.5rem',
    xl: '2rem',
    xxl: '3rem'
  },
  borderRadius: {
    sm: '0.375rem',
    md: '0.5rem',
    lg: '0.75rem',
    full: '9999px'
  },
  shadows: {
    sm: '0 1px 2px 0 rgba(17, 21, 43, 0.05)',
    md: '0 4px 6px -1px rgba(17, 21, 43, 0.1), 0 2px 4px -1px rgba(17, 21, 43, 0.06)',
    lg: '0 10px 15px -3px rgba(17, 21, 43, 0.1), 0 4px 6px -2px rgba(17, 21, 43, 0.05)',
    prestigeGold: '0 4px 14px 0 rgba(201, 163, 78, 0.39)'
  }
};

export const LAYOUT_TOKENS = {
  headerHeight: '4rem', // 64px (h-16)
  headerHeightPx: 64,
  sidebarWidth: '16rem', // 256px (w-64)
  sidebarWidthPx: 256,
  zIndex: {
    sidebarBackdrop: 40,
    sidebar: 40,
    header: 50,
    modal: 50,
    toast: 100
  },
  contentPadding: {
    mobile: 'p-4',
    tablet: 'sm:p-6',
    desktop: 'md:p-8'
  },
  scrollPaddingTop: 'scroll-pt-20'
};

