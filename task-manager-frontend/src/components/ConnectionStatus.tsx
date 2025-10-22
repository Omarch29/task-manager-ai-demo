import { useState, useEffect } from 'react';
import { Card, CardContent } from '@/components/ui/card';

interface ConnectionStatusProps {
  apiBaseUrl: string;
}

export function ConnectionStatus({ apiBaseUrl }: ConnectionStatusProps) {
  const [status, setStatus] = useState<'checking' | 'connected' | 'error'>('checking');
  const [errorMessage, setErrorMessage] = useState<string>('');

  useEffect(() => {
    const checkConnection = async () => {
      try {
        setStatus('checking');
        const response = await fetch(`${apiBaseUrl}/tasks`, {
          method: 'GET',
          headers: {
            'Content-Type': 'application/json',
          },
        });

        if (response.ok) {
          setStatus('connected');
          setErrorMessage('');
        } else {
          setStatus('error');
          setErrorMessage(`HTTP ${response.status}: ${response.statusText}`);
        }
      } catch (error: any) {
        setStatus('error');
        const baseUrl = apiBaseUrl.replace('/api', '');
        setErrorMessage(
          `Could not connect to backend server at ${baseUrl}. ` +
          `Please ensure: 1) Backend is running on port 7001, or 2) Create/update task-manager-frontend/.env file with correct VITE_API_BASE_URL`
        );
      }
    };

    checkConnection();
  }, [apiBaseUrl]);

  if (status === 'connected') {
    return null; // Don't show anything when connected
  }

  return (
    <Card className={`mb-4 ${status === 'error' ? 'border-red-200 bg-red-50' : 'border-yellow-200 bg-yellow-50'}`}>
      <CardContent className="pt-4">
        <div className="flex items-center space-x-2">
          {status === 'checking' && (
            <>
              <div className="animate-spin rounded-full h-4 w-4 border-b-2 border-yellow-600"></div>
              <span className="text-yellow-800">Checking backend connection...</span>
            </>
          )}
          {status === 'error' && (
            <>
              <div className="w-4 h-4 bg-red-500 rounded-full"></div>
              <div className="flex-1">
                <p className="text-red-800 font-medium">Backend Connection Error</p>
                <p className="text-red-700 text-sm mt-1">{errorMessage}</p>
                <p className="text-red-600 text-xs mt-2">
                  Current API URL: <code className="bg-red-100 px-1 rounded">{apiBaseUrl}</code>
                </p>
              </div>
            </>
          )}
        </div>
      </CardContent>
    </Card>
  );
}