import React, { Component, ErrorInfo, ReactNode } from 'react';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { AlertTriangle, RefreshCw, Home } from 'lucide-react';
import LampOfWisdomLogo from './LampOfWisdomLogo';

interface Props {
  children: ReactNode;
}

interface State {
  hasError: boolean;
  error: Error | null;
}

export default class ErrorBoundary extends Component<Props, State> {
  public state: State = {
    hasError: false,
    error: null,
  };

  public static getDerivedStateFromError(error: Error): State {
    return { hasError: true, error };
  }

  public componentDidCatch(error: Error, errorInfo: ErrorInfo) {
    console.error('Lamp of Wisdom ErrorBoundary caught an exception:', error, errorInfo);
  }

  private handleReload = () => {
    window.location.reload();
  };

  private handleGoHome = () => {
    window.location.href = '/';
  };

  public render() {
    if (this.state.hasError) {
      return (
        <div className="min-h-screen bg-[#F8F6F1] flex items-center justify-center p-4 text-[#11152B]">
          <Card className="max-w-md w-full bg-white border border-slate-200 shadow-xl text-center">
            <CardHeader className="pb-4 border-b border-slate-100">
              <div className="flex justify-center mb-2">
                <LampOfWisdomLogo height={48} />
              </div>
              <CardTitle className="text-xl font-bold text-[#11152B] flex items-center justify-center gap-2">
                <AlertTriangle className="h-5 w-5 text-amber-600" />
                Application Recovery Screen
              </CardTitle>
            </CardHeader>
            <CardContent className="space-y-4 pt-4 text-xs">
              <p className="text-slate-600 leading-relaxed">
                An unexpected interface error occurred. The system has safely contained the exception to protect your session data.
              </p>
              {this.state.error && (
                <div className="p-3 bg-slate-50 border rounded text-left text-[11px] font-mono text-slate-700 overflow-x-auto">
                  {this.state.error.message}
                </div>
              )}
              <div className="flex items-center gap-3 pt-2">
                <Button onClick={this.handleReload} className="flex-1 bg-[#44208C] hover:bg-[#33186B] text-white font-bold text-xs">
                  <RefreshCw className="h-3.5 w-3.5 mr-1.5" />
                  Reload Application
                </Button>
                <Button onClick={this.handleGoHome} variant="outline" className="flex-1 border-slate-300 text-xs">
                  <Home className="h-3.5 w-3.5 mr-1.5" />
                  Return Home
                </Button>
              </div>
            </CardContent>
          </Card>
        </div>
      );
    }

    return this.props.children;
  }
}
