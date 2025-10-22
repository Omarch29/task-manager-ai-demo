import { useState } from 'react';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { ApiService } from '@/services/api';

interface TaskSummaryProps {
  className?: string;
}

export function TaskSummary({ className }: TaskSummaryProps) {
  const [summary, setSummary] = useState<string | null>(null);
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const generateSummary = async () => {
    setIsLoading(true);
    setError(null);
    setSummary(null);

    try {
      const generatedSummary = await ApiService.getSummary();
      setSummary(generatedSummary);
    } catch (err) {
      const errorMessage = err instanceof Error ? err.message : 'Failed to generate summary';
      setError(errorMessage);
      
      // If AI service fails, provide fallback message
      if (errorMessage.includes('AI') || errorMessage.includes('service')) {
        setSummary('AI summarization service is currently unavailable. Please try again later or contact support if the issue persists.');
      }
    } finally {
      setIsLoading(false);
    }
  };

  const clearSummary = () => {
    setSummary(null);
    setError(null);
  };

  return (
    <Card className={className}>
      <CardHeader>
        <CardTitle className="flex items-center justify-between">
          <span>Task Summary</span>
          <div className="flex gap-2">
            {summary && (
              <Button 
                variant="outline" 
                size="sm" 
                onClick={clearSummary}
                disabled={isLoading}
              >
                Clear
              </Button>
            )}
            <Button 
              size="sm" 
              onClick={generateSummary}
              disabled={isLoading}
            >
              {isLoading ? 'Generating...' : 'Generate AI Summary'}
            </Button>
          </div>
        </CardTitle>
      </CardHeader>
      <CardContent>
        {isLoading && (
          <div className="flex items-center justify-center py-8">
            <div className="animate-spin rounded-full h-6 w-6 border-b-2 border-primary mr-3"></div>
            <span className="text-muted-foreground">
              AI is analyzing your tasks...
            </span>
          </div>
        )}

        {error && !summary && (
          <div className="bg-red-50 border border-red-200 rounded-md p-4">
            <div className="flex items-start">
              <div className="flex-shrink-0">
                <svg className="h-5 w-5 text-red-400" viewBox="0 0 20 20" fill="currentColor">
                  <path fillRule="evenodd" d="M10 18a8 8 0 100-16 8 8 0 000 16zM8.707 7.293a1 1 0 00-1.414 1.414L8.586 10l-1.293 1.293a1 1 0 101.414 1.414L10 11.414l1.293 1.293a1 1 0 001.414-1.414L11.414 10l1.293-1.293a1 1 0 00-1.414-1.414L10 8.586 8.707 7.293z" clipRule="evenodd" />
                </svg>
              </div>
              <div className="ml-3">
                <h3 className="text-sm font-medium text-red-800">
                  Summary Generation Failed
                </h3>
                <p className="mt-1 text-sm text-red-700">
                  {error}
                </p>
                <div className="mt-3">
                  <Button 
                    variant="outline" 
                    size="sm" 
                    onClick={generateSummary}
                    className="text-red-700 border-red-300 hover:bg-red-50"
                  >
                    Try Again
                  </Button>
                </div>
              </div>
            </div>
          </div>
        )}

        {summary && (
          <div className="bg-blue-50 border border-blue-200 rounded-md p-4">
            <div className="flex items-start">
              <div className="flex-shrink-0">
                <svg className="h-5 w-5 text-blue-400" viewBox="0 0 20 20" fill="currentColor">
                  <path fillRule="evenodd" d="M18 10a8 8 0 11-16 0 8 8 0 0116 0zm-7-4a1 1 0 11-2 0 1 1 0 012 0zM9 9a1 1 0 000 2v3a1 1 0 001 1h1a1 1 0 100-2v-3a1 1 0 00-1-1H9z" clipRule="evenodd" />
                </svg>
              </div>
              <div className="ml-3 flex-1">
                <h3 className="text-sm font-medium text-blue-800">
                  AI Summary
                </h3>
                <div className="mt-2 text-sm text-blue-700">
                  <p className="leading-relaxed whitespace-pre-wrap">
                    {summary}
                  </p>
                </div>
              </div>
            </div>
          </div>
        )}

        {!isLoading && !error && !summary && (
          <div className="text-center py-6">
            <p className="text-muted-foreground mb-4">
              Generate an AI-powered summary of all your tasks to get a quick overview of your work.
            </p>
            <p className="text-xs text-muted-foreground">
              The AI will analyze task titles and descriptions to provide insights and patterns.
            </p>
          </div>
        )}
      </CardContent>
    </Card>
  );
}