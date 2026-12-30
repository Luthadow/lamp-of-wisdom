import React from 'react';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';
import { Progress } from '@/components/ui/progress';
import { AnalyticsData } from '@/lib/analytics';
import { BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer, LineChart, Line, PieChart, Pie, Cell } from 'recharts';
import { TrendingUp, TrendingDown, Clock, Target, Trophy, Calendar, Brain, Zap, Star, AlertCircle } from 'lucide-react';
import { useNavigate } from 'react-router-dom';

interface AnalyticsDashboardProps {
  analytics: AnalyticsData;
  userName: string;
}

export default function AnalyticsDashboard({ analytics, userName }: AnalyticsDashboardProps) {
  const navigate = useNavigate();
  const totalHoursThisWeek = analytics.weeklyProgress.reduce((total, day) => total + day.hours, 0);
  const completedTopics = analytics.topicStrengths.filter(topic => topic.strength >= 100);
  const startedTopics = analytics.topicStrengths.filter(topic => topic.strength < 60);
  const inProgressTopics = Math.max(0, analytics.topicStrengths.length - completedTopics.length - startedTopics.length);

  const completionPercentage = analytics.totalTopics > 0
    ? (analytics.completedTopics / analytics.totalTopics) * 100
    : 0;

  const strengthData = [
    { name: 'Completed', value: completedTopics.length, color: '#10B981' },
    { name: 'Started', value: startedTopics.length, color: '#EF4444' },
    { name: 'In Progress', value: inProgressTopics, color: '#F59E0B' }
  ];

  const getDifficultyColor = (difficulty: string) => {
    switch (difficulty) {
      case 'easy': return 'bg-green-100 text-green-700 border-green-300';
      case 'medium': return 'bg-yellow-100 text-yellow-700 border-yellow-300';
      case 'hard': return 'bg-red-100 text-red-700 border-red-300';
      default: return 'bg-gray-100 text-gray-700 border-gray-300';
    }
  };

  const formatHours = (hours: number) => {
    if (hours < 1) {
      return `${Math.round(hours * 60)}m`;
    }
    return `${hours.toFixed(1)}h`;
  };

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex items-center justify-between">
        <div>
          <h2 className="text-3xl font-bold bg-gradient-to-r from-blue-600 to-indigo-600 bg-clip-text text-transparent">
            {userName}'s Learning Analytics
          </h2>
          <p className="text-gray-600 mt-1">Activity-based summaries from study records saved in this browser.</p>
        </div>
        <div className="flex items-center gap-2">
          <Badge variant="outline" className="bg-blue-50 text-blue-700 border-blue-300">
            <Trophy className="h-3 w-3 mr-1" />
            {analytics.currentStreak} Day Streak
          </Badge>
        </div>
      </div>

      {/* Key Metrics */}
      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
        <Card className="bg-gradient-to-br from-blue-50 to-blue-100 border-blue-200">
          <CardContent className="p-4">
            <div className="flex items-center justify-between">
              <div>
                <p className="text-sm font-medium text-blue-600">This Week</p>
                <p className="text-2xl font-bold text-blue-900">{formatHours(totalHoursThisWeek)}</p>
              </div>
              <Clock className="h-8 w-8 text-blue-500" />
            </div>
            <p className="text-xs text-blue-600 mt-2">Recorded over the last 7 days</p>
          </CardContent>
        </Card>

        <Card className="bg-gradient-to-br from-green-50 to-green-100 border-green-200">
          <CardContent className="p-4">
            <div className="flex items-center justify-between">
              <div>
                <p className="text-sm font-medium text-green-600">Topics Completed</p>
                <p className="text-2xl font-bold text-green-900">{analytics.completedTopics}/{analytics.totalTopics}</p>
              </div>
              <Target className="h-8 w-8 text-green-500" />
            </div>
            <Progress value={completionPercentage} className="mt-2 h-2" />
            <p className="text-xs text-green-600 mt-1">{completionPercentage.toFixed(1)}% Complete</p>
          </CardContent>
        </Card>

        <Card className="bg-gradient-to-br from-purple-50 to-purple-100 border-purple-200">
          <CardContent className="p-4">
            <div className="flex items-center justify-between">
              <div>
                <p className="text-sm font-medium text-purple-600">Current Streak</p>
                <p className="text-2xl font-bold text-purple-900">{analytics.currentStreak} days</p>
              </div>
              <Zap className="h-8 w-8 text-purple-500" />
            </div>
            <p className="text-xs text-purple-600 mt-2">
              Longest: {analytics.longestStreak} days
            </p>
          </CardContent>
        </Card>

        <Card className="bg-gradient-to-br from-orange-50 to-orange-100 border-orange-200">
          <CardContent className="p-4">
            <div className="flex items-center justify-between">
              <div>
                <p className="text-sm font-medium text-orange-600">Avg Session</p>
                <p className="text-2xl font-bold text-orange-900">{analytics.averageSessionMinutes}m</p>
              </div>
              <Brain className="h-8 w-8 text-orange-500" />
            </div>
            <p className="text-xs text-orange-600 mt-2">
              Total: {formatHours(analytics.totalStudyHours)}
            </p>
          </CardContent>
        </Card>
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
        {/* Weekly Progress Chart */}
        <Card>
          <CardHeader>
            <CardTitle className="flex items-center gap-2">
              <TrendingUp className="h-5 w-5 text-blue-600" />
              Weekly Progress
            </CardTitle>
          </CardHeader>
          <CardContent>
            <ResponsiveContainer width="100%" height={300}>
              <BarChart data={analytics.weeklyProgress}>
                <CartesianGrid strokeDasharray="3 3" />
                <XAxis 
                  dataKey="day"
                />
                <YAxis />
                <Tooltip 
                  labelFormatter={(value) => value}
                  formatter={(value: number, name: string) => {
                    if (name === 'hours') return [formatHours(value), 'Hours Studied'];
                    return [value, name];
                  }}
                />
                <Bar dataKey="hours" fill="#3B82F6" name="hours" />
              </BarChart>
            </ResponsiveContainer>
          </CardContent>
        </Card>

        {/* Topic Strengths Distribution */}
        <Card>
          <CardHeader>
            <CardTitle className="flex items-center gap-2">
              <Star className="h-5 w-5 text-yellow-600" />
              Topic Strengths
            </CardTitle>
          </CardHeader>
          <CardContent>
            <ResponsiveContainer width="100%" height={300}>
              <PieChart>
                <Pie
                  data={strengthData}
                  cx="50%"
                  cy="50%"
                  innerRadius={60}
                  outerRadius={100}
                  paddingAngle={5}
                  dataKey="value"
                >
                  {strengthData.map((entry, index) => (
                    <Cell key={`cell-${index}`} fill={entry.color} />
                  ))}
                </Pie>
                <Tooltip />
              </PieChart>
            </ResponsiveContainer>
            <div className="flex justify-center gap-4 mt-4">
              {strengthData.map((item, index) => (
                <div key={index} className="flex items-center gap-2">
                  <div className="w-3 h-3 rounded-full" style={{ backgroundColor: item.color }}></div>
                  <span className="text-sm">{item.name}: {item.value}</span>
                </div>
              ))}
            </div>
          </CardContent>
        </Card>
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
        {/* Strong Topics */}
        <Card>
          <CardHeader>
            <CardTitle className="flex items-center gap-2 text-green-700">
              <TrendingUp className="h-5 w-5" />
              Completed Topics
            </CardTitle>
          </CardHeader>
          <CardContent className="space-y-3">
            {completedTopics.length > 0 ? (
              completedTopics.map((topic, index) => (
                <div key={index} className="flex items-center justify-between p-3 bg-green-50 rounded-lg border border-green-200">
                  <div className="flex-1">
                    <h4 className="font-medium text-green-900">{topic.topic}</h4>
                    <div className="flex items-center gap-2 mt-1">
                      <Badge variant="outline" className="text-xs bg-green-100 text-green-700">
                        {topic.strength}% logged progress
                      </Badge>
                      <Badge variant="outline" className="text-xs bg-green-100 text-green-700">
                        {topic.sessions} sessions
                      </Badge>
                    </div>
                  </div>
                  <div className="text-right">
                    <Progress value={topic.strength} className="w-16 h-2" />
                    <p className="text-xs text-green-600 mt-1">{topic.strength}%</p>
                  </div>
                </div>
              ))
            ) : (
              <p className="text-gray-500 text-center py-4">No topics are fully completed in browser-local progress yet.</p>
            )}
          </CardContent>
        </Card>

        {/* Weak Topics */}
        <Card>
          <CardHeader>
            <CardTitle className="flex items-center gap-2 text-red-700">
              <TrendingDown className="h-5 w-5" />
              Started Topics
            </CardTitle>
          </CardHeader>
          <CardContent className="space-y-3">
            {startedTopics.length > 0 ? (
              startedTopics.map((topic, index) => (
                <div key={index} className="flex items-center justify-between p-3 bg-red-50 rounded-lg border border-red-200">
                  <div className="flex-1">
                    <h4 className="font-medium text-red-900">{topic.topic}</h4>
                    <div className="flex items-center gap-2 mt-1">
                      <Badge variant="outline" className="text-xs bg-red-100 text-red-700">
                        {topic.strength}% logged progress
                      </Badge>
                      <Badge variant="outline" className="text-xs bg-red-100 text-red-700">
                        {topic.sessions} sessions
                      </Badge>
                    </div>
                  </div>
                  <div className="text-right">
                    <Progress value={topic.strength} className="w-16 h-2" />
                    <p className="text-xs text-red-600 mt-1">{topic.strength}%</p>
                  </div>
                </div>
              ))
            ) : (
              <p className="text-gray-500 text-center py-4">No recently started topics are available in browser-local progress.</p>
            )}
          </CardContent>
        </Card>
      </div>

      {/* Upcoming Challenges */}
      <Card>
        <CardHeader>
          <CardTitle className="flex items-center gap-2">
            <Calendar className="h-5 w-5 text-purple-600" />
            Upcoming Challenges
          </CardTitle>
          <p className="text-sm text-slate-500">
            Suggestions are based on browser-local study activity; no separate challenge is created or tracked.
          </p>
        </CardHeader>
        <CardContent>
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
            {analytics.challenges.map((challenge) => (
              <div key={challenge.id} className="p-4 border rounded-lg hover:shadow-md transition-shadow">
                <div className="flex items-start justify-between mb-2">
                  <h4 className="font-medium text-gray-900">{challenge.title}</h4>
                  <Badge variant="outline" className={getDifficultyColor(challenge.difficulty)}>
                    {challenge.difficulty}
                  </Badge>
                </div>
                <p className="text-sm text-gray-600 mb-3">{challenge.description}</p>
                <div className="space-y-2">
                </div>
                <Button
                  size="sm"
                  className="w-full mt-3"
                  variant="outline"
                  onClick={() => navigate('/study-room')}
                >
                  Study in the Study Room
                </Button>
              </div>
            ))}
            {analytics.challenges.length === 0 && (
              <p className="text-sm text-gray-500">No personalized challenges are available yet.</p>
            )}
          </div>
        </CardContent>
      </Card>
    </div>
  );
}