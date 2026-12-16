import React, { useState } from 'react';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Badge } from '@/components/ui/badge';
import { 
  BookOpen, 
  Brain, 
  Camera, 
  FileText, 
  Mic, 
  Users, 
  Trophy, 
  Globe,
  ArrowRight,
  CheckCircle,
  Star,
  Zap
} from 'lucide-react';
import { useNavigate } from 'react-router-dom';
import Logo from '@/components/ui/logo';
import { useAuth } from '@/contexts/AuthContext';
import { toast } from 'sonner';

export default function LandingPage() {
  const navigate = useNavigate();
  const { login } = useAuth();
  const [activeFeature, setActiveFeature] = useState(0);

  const handleDemo = async () => {
    try {
      await login('demo@lampofwisdom.com', 'demo123');
      toast.success('Welcome to the Lamp Of Wisdom demo!');
      navigate('/dashboard', { replace: true });
    } catch (error) {
      toast.error(error instanceof Error ? error.message : 'Demo login failed.');
    }
  };

  const features = [
    {
      icon: Mic,
      title: 'AI Voice Tutors',
      description: 'Chat with Ralph & Melisa - your personal AI tutors available 24/7',
      color: 'from-purple-500 to-pink-500'
    },
    {
      icon: Camera,
      title: 'Photo Problem Solver',
      description: 'Upload math problems and get instant step-by-step solutions',
      color: 'from-orange-500 to-yellow-500'
    },
    {
      icon: FileText,
      title: 'Question Paper Generator',
      description: 'Create custom exams and tests with AI-powered question banks',
      color: 'from-blue-500 to-cyan-500'
    },
    {
      icon: Brain,
      title: 'Smart Study Room',
      description: 'Interactive learning sessions adapted to your pace and style',
      color: 'from-green-500 to-emerald-500'
    },
    {
      icon: Trophy,
      title: 'Gamified Learning',
      description: 'Earn XP, badges, and compete on leaderboards while studying',
      color: 'from-red-500 to-pink-500'
    },
    {
      icon: Globe,
      title: 'Global Curriculum',
      description: 'South African CAPS, Cambridge IGCSE, IB, and university content',
      color: 'from-indigo-500 to-purple-500'
    }
  ];

  const stats = [
    { number: '15+', label: 'Subjects Covered' },
    { number: '11', label: 'SA Languages' },
    { number: '100K+', label: 'Questions Generated' },
    { number: '24/7', label: 'AI Tutor Support' }
  ];

  const testimonials = [
    {
      name: 'Sarah M.',
      grade: 'Grade 11',
      text: 'The voice tutors helped me understand calculus in ways my teacher never could!',
      rating: 5
    },
    {
      name: 'Thabo K.',
      grade: 'Grade 9',
      text: 'Photo solver saved my homework! Just snap a picture and get detailed solutions.',
      rating: 5
    },
    {
      name: 'Aisha P.',
      grade: 'Grade 12',
      text: 'The gamification made studying addictive. I actually look forward to learning now!',
      rating: 5
    }
  ];

  return (
    <div className="min-h-screen bg-gradient-to-br from-blue-50 via-white to-purple-50">
      {/* Navigation */}
      <nav className="bg-white/80 backdrop-blur-md border-b sticky top-0 z-50">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
          <div className="flex items-center justify-between h-16">
            <Logo size="md" />
            <div className="flex items-center gap-4">
              <Button variant="ghost" onClick={() => navigate('/login')}>
                Sign In
              </Button>
              <Button onClick={() => navigate('/register')}>
                Get Started
              </Button>
            </div>
          </div>
        </div>
      </nav>

      {/* Hero Section */}
      <section className="py-20 px-4">
        <div className="max-w-7xl mx-auto text-center">
          <Badge className="mb-4 bg-gradient-to-r from-blue-600 to-purple-600">
            🚀 Now with AI Voice Tutors & Photo Solver
          </Badge>
          
          <h1 className="text-5xl md:text-7xl font-bold mb-6">
            <span className="bg-gradient-to-r from-blue-600 via-purple-600 to-green-600 bg-clip-text text-transparent">
              Lamp Of Wisdom
            </span>
          </h1>
          
          <p className="text-xl md:text-2xl text-muted-foreground mb-8 max-w-3xl mx-auto">
            The Ultimate AI Study Zone - Your smart learning companion for academic excellence
          </p>
          
          <p className="text-lg text-muted-foreground mb-10 max-w-2xl mx-auto">
            Illuminating minds, one lesson at a time with advanced AI tutoring, 
            photo problem solving, and gamified learning experiences.
          </p>

          <div className="flex flex-col sm:flex-row gap-4 justify-center mb-16">
            <Button 
              size="lg" 
              className="bg-gradient-to-r from-blue-600 to-purple-600 hover:from-blue-700 hover:to-purple-700"
              onClick={() => navigate('/register')}
            >
              Start Learning Free
              <ArrowRight className="ml-2 h-5 w-5" />
            </Button>
            <Button 
              size="lg" 
              variant="outline"
              onClick={handleDemo}
            >
              <Zap className="mr-2 h-5 w-5" />
              Try Demo
            </Button>
          </div>

          {/* Stats */}
          <div className="grid grid-cols-2 md:grid-cols-4 gap-8 max-w-4xl mx-auto">
            {stats.map((stat, index) => (
              <div key={index} className="text-center">
                <div className="text-3xl md:text-4xl font-bold text-blue-600 mb-2">
                  {stat.number}
                </div>
                <div className="text-sm text-muted-foreground">
                  {stat.label}
                </div>
              </div>
            ))}
          </div>
        </div>
      </section>

      {/* Features Section */}
      <section className="py-20 px-4 bg-white/50">
        <div className="max-w-7xl mx-auto">
          <div className="text-center mb-16">
            <h2 className="text-4xl font-bold mb-4">
              Powerful AI-Driven Features
            </h2>
            <p className="text-xl text-muted-foreground max-w-2xl mx-auto">
              Everything you need for academic success, powered by cutting-edge artificial intelligence
            </p>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-8">
            {features.map((feature, index) => (
              <Card 
                key={index}
                className="group hover:shadow-xl transition-all duration-300 cursor-pointer border-0 bg-white/80 backdrop-blur-sm"
                onMouseEnter={() => setActiveFeature(index)}
              >
                <CardHeader>
                  <div className={`w-12 h-12 rounded-lg bg-gradient-to-r ${feature.color} flex items-center justify-center mb-4 group-hover:scale-110 transition-transform`}>
                    <feature.icon className="h-6 w-6 text-white" />
                  </div>
                  <CardTitle className="text-xl group-hover:text-blue-600 transition-colors">
                    {feature.title}
                  </CardTitle>
                </CardHeader>
                <CardContent>
                  <p className="text-muted-foreground">
                    {feature.description}
                  </p>
                </CardContent>
              </Card>
            ))}
          </div>
        </div>
      </section>

      {/* Testimonials */}
      <section className="py-20 px-4">
        <div className="max-w-7xl mx-auto">
          <div className="text-center mb-16">
            <h2 className="text-4xl font-bold mb-4">
              Loved by Students Everywhere
            </h2>
            <p className="text-xl text-muted-foreground">
              See how Lamp Of Wisdom is transforming education
            </p>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-3 gap-8">
            {testimonials.map((testimonial, index) => (
              <Card key={index} className="bg-white/80 backdrop-blur-sm border-0">
                <CardContent className="p-6">
                  <div className="flex items-center mb-4">
                    {[...Array(testimonial.rating)].map((_, i) => (
                      <Star key={i} className="h-5 w-5 fill-yellow-400 text-yellow-400" />
                    ))}
                  </div>
                  <p className="text-muted-foreground mb-4 italic">
                    "{testimonial.text}"
                  </p>
                  <div>
                    <p className="font-semibold">{testimonial.name}</p>
                    <p className="text-sm text-muted-foreground">{testimonial.grade}</p>
                  </div>
                </CardContent>
              </Card>
            ))}
          </div>
        </div>
      </section>

      {/* CTA Section */}
      <section className="py-20 px-4 bg-gradient-to-r from-blue-600 to-purple-600">
        <div className="max-w-4xl mx-auto text-center text-white">
          <h2 className="text-4xl font-bold mb-4">
            Ready to Transform Your Learning?
          </h2>
          <p className="text-xl mb-8 opacity-90">
            Join thousands of students already excelling with Lamp Of Wisdom
          </p>
          
          <div className="flex flex-col sm:flex-row gap-4 justify-center">
            <Button 
              size="lg" 
              variant="secondary"
              onClick={() => navigate('/register')}
            >
              Start Free Today
              <ArrowRight className="ml-2 h-5 w-5" />
            </Button>
            <Button 
              size="lg" 
              variant="outline"
              className="border-white text-white hover:bg-white hover:text-blue-600"
              onClick={() => navigate('/login')}
            >
              Sign In
            </Button>
          </div>
        </div>
      </section>

      {/* Footer */}
      <footer className="bg-gray-900 text-white py-12 px-4">
        <div className="max-w-7xl mx-auto">
          <div className="grid grid-cols-1 md:grid-cols-4 gap-8">
            <div>
              <Logo size="md" className="mb-4" />
              <p className="text-gray-400">
                Illuminating minds, one lesson at a time.
              </p>
            </div>
            
            <div>
              <h3 className="font-semibold mb-4">Features</h3>
              <ul className="space-y-2 text-gray-400">
                <li>AI Voice Tutors</li>
                <li>Photo Problem Solver</li>
                <li>Question Generator</li>
                <li>Study Analytics</li>
              </ul>
            </div>
            
            <div>
              <h3 className="font-semibold mb-4">Subjects</h3>
              <ul className="space-y-2 text-gray-400">
                <li>Mathematics</li>
                <li>Sciences</li>
                <li>Languages</li>
                <li>Social Studies</li>
              </ul>
            </div>
            
            <div>
              <h3 className="font-semibold mb-4">Support</h3>
              <ul className="space-y-2 text-gray-400">
                <li>Help Center</li>
                <li>Contact Us</li>
                <li>Community</li>
                <li>Feedback</li>
              </ul>
            </div>
          </div>
          
          <div className="border-t border-gray-800 mt-8 pt-8 text-center text-gray-400">
            <p>&copy; 2024 Lamp Of Wisdom. All rights reserved.</p>
          </div>
        </div>
      </footer>
    </div>
  );
}