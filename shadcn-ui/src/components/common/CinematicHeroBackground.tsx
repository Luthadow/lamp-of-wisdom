import React, { useEffect, useRef } from 'react';

interface CinematicHeroBackgroundProps {
  children?: React.ReactNode;
  posterUrl?: string;
  videoUrl?: string;
}

export default function CinematicHeroBackground({
  children,
  posterUrl = 'https://images.unsplash.com/photo-1523240795612-9a054b0db644?auto=format&fit=crop&w=1920&q=80',
  videoUrl = 'https://assets.mixkit.co/videos/preview/mixkit-group-of-young-students-studying-together-41549-large.mp4'
}: CinematicHeroBackgroundProps) {
  const videoRef = useRef<HTMLVideoElement | null>(null);
  const canvasRef = useRef<HTMLCanvasElement | null>(null);

  // Force Autoplay & Loop execution on mount
  useEffect(() => {
    if (videoRef.current) {
      videoRef.current.muted = true;
      videoRef.current.play().catch((err) => {
        console.warn('Hero video autoplay fallback:', err);
      });
    }
  }, [videoUrl]);

  // Floating 3D Mathematical & Educational Symbols
  useEffect(() => {
    const canvas = canvasRef.current;
    if (!canvas) return;
    const ctx = canvas.getContext('2d');
    if (!ctx) return;

    let animationFrameId: number;
    let width = (canvas.width = window.innerWidth);
    let height = (canvas.height = canvas.parentElement?.clientHeight || 600);

    const handleResize = () => {
      if (!canvas) return;
      width = canvas.width = window.innerWidth;
      height = canvas.height = canvas.parentElement?.clientHeight || 600;
    };

    window.addEventListener('resize', handleResize);

    const symbols = ['E = mc²', '∫ f(x)dx', 'π r²', '∑ aₙ', 'Δx / Δt', 'H₂O', 'α + β', '∇ × B', 'lim x→0'];
    const particles: Array<{
      x: number;
      y: number;
      text: string;
      speedY: number;
      speedX: number;
      opacity: number;
      size: number;
    }> = Array.from({ length: 28 }).map(() => ({
      x: Math.random() * width,
      y: Math.random() * height,
      text: symbols[Math.floor(Math.random() * symbols.length)],
      speedY: -0.2 - Math.random() * 0.4,
      speedX: (Math.random() - 0.5) * 0.3,
      opacity: 0.25 + Math.random() * 0.45,
      size: 14 + Math.floor(Math.random() * 12),
    }));

    const render = () => {
      ctx.clearRect(0, 0, width, height);

      particles.forEach((p) => {
        p.y += p.speedY;
        p.x += p.speedX;

        if (p.y < -20) {
          p.y = height + 20;
          p.x = Math.random() * width;
        }
        if (p.x < 0 || p.x > width) p.speedX *= -1;

        ctx.font = `700 ${p.size}px 'Inter', sans-serif`;
        ctx.fillStyle = `rgba(201, 163, 78, ${p.opacity})`; // Champagne Gold #C9A34E
        ctx.fillText(p.text, p.x, p.y);
      });

      animationFrameId = requestAnimationFrame(render);
    };

    render();

    return () => {
      window.removeEventListener('resize', handleResize);
      cancelAnimationFrame(animationFrameId);
    };
  }, []);

  return (
    <div className="relative w-full overflow-hidden bg-[#11152B] min-h-[540px] sm:min-h-[640px] flex items-center justify-center">
      {/* Background HTML5 Video */}
      <video
        ref={videoRef}
        autoPlay
        muted
        loop
        playsInline
        poster={posterUrl}
        className="absolute inset-0 w-full h-full object-cover opacity-60 transition-opacity duration-500"
      >
        <source src={videoUrl} type="video/mp4" />
      </video>

      {/* Floating 3D Educational Symbols Canvas */}
      <canvas ref={canvasRef} className="absolute inset-0 pointer-events-none z-10" />

      {/* Royal Purple & Midnight Navy Balanced Overlay */}
      <div className="absolute inset-0 bg-gradient-to-r from-[#11152B]/75 via-[#44208C]/65 to-[#11152B]/75 z-20 pointer-events-none" />

      {/* Hero Content Container */}
      <div className="relative z-30 w-full max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-12 sm:py-20 text-white">
        {children}
      </div>
    </div>
  );
}
