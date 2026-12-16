import React from 'react';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';
import { Progress } from '@/components/ui/progress';
import { StudyAnalytics, Challenge } from '@/lib/analytics';
import { BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer, LineChart, Line, PieChart, Pie, Cell } from 'recharts';
import { TrendingUp, TrendingDown, Clock, Target, Trophy, Calendar, Brain, Zap, Star, AlertCircle } from 'lucide-react';

interface AnalyticsDashboardProps {
  analytics: StudyAnalytics;
  userName: string;
}

export default function AnalyticsDashboard({ analytics, userName }: AnalyticsDashboardProps) {
  const {
    totalHoursThisWeek,
    totalHoursAllTime,
    averageSessionLength,
    longestStreak,
    currentStreak,
    topicsCompleted,
    totalTopics,
    strongTopics,
    weakTopics,
    weeklyProgress,
    upcomingChallenges
  } = analytics;

  const completionPercentage = totalTopics > 0 ? (topicsCompleted / totalTopics) * 100 : 0;

  const strengthData = [
    { name: 'Strong Topics', value: strongTopics.length, color: '#10B981' },
    { name: 'Weak Topics', value: weakTopics.length, color: '#EF4444' },
    { name: 'Average Topics', value: Math.max(0, totalTopics - strongTopics.length - weakTopics.length), color: '#F59E0B' }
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
          <p className="text-gray-600 mt-1">Track your progress and discover insights about your learning journey</p>
        </div>
        <div className="flex items-center gap-2">
          <Badge variant="outline" className="bg-blue-50 text-blue-700 border-blue-300">
            <Trophy className="h-3 w-3 mr-1" />
            {currentStreak} Day Streak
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
            <p className="text-xs text-blue-600 mt-2">
              {totalHoursThisWeek > 0 ? '+' : ''}{formatHours(totalHoursThisWeek - (weeklyProgress[weeklyProgress.length - 2]?.hoursStudied || 0))} from last week
            </p>
          </CardContent>
        </Card>

        <Card className="bg-gradient-to-br from-green-50 to-green-100 border-green-200">
          <CardContent className="p-4">
            <div className="flex items-center justify-between">
              <div>
                <p className="text-sm font-medium text-green-600">Topics Completed</p>
                <p className="text-2xl font-bold text-green-900">{topicsCompleted}/{totalTopics}</p>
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
                <p className="text-2xl font-bold text-purple-900">{currentStreak} days</p>
              </div>
              <Zap className="h-8 w-8 text-purple-500" />
            </div>
            <p className="text-xs text-purple-600 mt-2">
              Longest: {longestStreak} days
            </p>
          </CardContent>
        </Card>

        <Card className="bg-gradient-to-br from-orange-50 to-orange-100 border-orange-200">
          <CardContent className="p-4">
            <div className="flex items-center justify-between">
              <div>
                <p className="text-sm font-medium text-orange-600">Avg Session</p>
                <p className="text-2xl font-bold text-orange-900">{Math.round(averageSessionLength)}m</p>
              </div>
              <Brain className="h-8 w-8 text-orange-500" />
            </div>
            <p className="text-xs text-orange-600 mt-2">
              Total: {formatHours(totalHoursAllTime)}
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
              <BarChart data={weeklyProgress}>
                <CartesianGrid strokeDasharray="3 3" />
                <XAxis 
                  dataKey="week" 
                  tickFormatter={(value) => new Date(value).toLocaleDateString('en-US', { month: 'short', day: 'numeric' })}
                />
                <YAxis />
                <Tooltip 
                  labelFormatter={(value) => new Date(value).toLocaleDateString('en-US', { month: 'long', day: 'numeric' })}
                  formatter={(value: number, name: string) => {
                    if (name === 'hoursStudied') return [formatHours(value), 'Hours Studied'];
                    return [value, name];
                  }}
                />
                <Bar dataKey="hoursStudied" fill="#3B82F6" name="hoursStudied" />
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
              Strong Topics
            </CardTitle>
          </CardHeader>
          <CardContent className="space-y-3">
            {strongTopics.length > 0 ? (
              strongTopics.map((topic, index) => (
                <div key={index} className="flex items-center justify-between p-3 bg-green-50 rounded-lg border border-green-200">
                  <div className="flex-1">
                    <h4 className="font-medium text-green-900">{topic.topicName}</h4>
                    <p className="text-sm text-green-600">{topic.subject}</p>
                    <div className="flex items-center gap-2 mt-1">
                      <Badge variant="outline" className="text-xs bg-green-100 text-green-700">
                        {topic.score}% Score
                      </Badge>
                      <Badge variant="outline" className="text-xs bg-green-100 text-green-700">
                        {Math.round(topic.timeSpent)}m studied
                      </Badge>
                    </div>
                  </div>
                  <div className="text-right">
                    <Progress value={topic.completionRate * 100} className="w-16 h-2" />
                    <p className="text-xs text-green-600 mt-1">{Math.round(topic.completionRate * 100)}%</p>
                  </div>
                </div>
              ))
            ) : (
              <p className="text-gray-500 text-center py-4">Keep studying to identify your strong topics!</p>
            )}
          </CardContent>
        </Card>

        {/* Weak Topics */}
        <Card>
          <CardHeader>
            <CardTitle className="flex items-center gap-2 text-red-700">
              <TrendingDown className="h-5 w-5" />
              Areas for Improvement
            </CardTitle>
          </CardHeader>
          <CardContent className="space-y-3">
            {weakTopics.length > 0 ? (
              weakTopics.map((topic, index) => (
                <div key={index} className="flex items-center justify-between p-3 bg-red-50 rounded-lg border border-red-200">
                  <div className="flex-1">
                    <h4 className="font-medium text-red-900">{topic.topicName}</h4>
                    <p className="text-sm text-red-600">{topic.subject}</p>
                    <div className="flex items-center gap-2 mt-1">
                      <Badge variant="outline" className="text-xs bg-red-100 text-red-700">
                        {topic.score}% Score
                      </Badge>
                      <Badge variant="outline" className="text-xs bg-red-100 text-red-700">
                        {Math.round(topic.timeSpent)}m studied
                      </Badge>
                    </div>
                  </div>
                  <div className="text-right">
                    <Progress value={topic.completionRate * 100} className="w-16 h-2" />
                    <p className="text-xs text-red-600 mt-1">{Math.round(topic.completionRate * 100)}%</p>
                  </div>
                </div>
              ))
            ) : (
              <p className="text-gray-500 text-center py-4">Great job! No weak areas identified yet.</p>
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
        </CardHeader>
        <CardContent>
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
            {upcomingChallenges.map((challenge) => (
              <div key={challenge.id} className="p-4 border rounded-lg hover:shadow-md transition-shadow">
                <div className="flex items-start justify-between mb-2">
                  <h4 className="font-medium text-gray-900">{challenge.title}</h4>
                  <Badge variant="outline" className={getDifficultyColor(challenge.difficulty)}>
                    {challenge.difficulty}
                  </Badge>
                </div>
                <p className="text-sm text-gray-600 mb-3">{challenge.description}</p>
                <div className="space-y-2">
                  <div className="flex items-center gap-2 text-xs text-gray-500">
                    <Calendar className="h-3 w-3" />
                    Due: {new Date(challenge.dueDate).toLocaleDateString()}
                  </div>
                  <div className="flex items-center gap-2 text-xs text-gray-500">
                    <Clock className="h-3 w-3" />
                    Est. {challenge.estimatedTime} minutes
                  </div>
                  <div className="flex items-center gap-2 text-xs text-green-600">
                    <Trophy className="h-3 w-3" />
                    {challenge.reward}
                  </div>
                </div>
                <Button size="sm" className="w-full mt-3" variant="outline">
                  Start Challenge
                </Button>
              </div>
            ))}
          </div>
        </CardContent>
      </Card>
    </div>
  );
}