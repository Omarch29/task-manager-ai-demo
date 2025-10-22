import { useState } from 'react';
import { Button } from '@/components/ui/button';
import { ApiService } from '@/services/api';
import { Task } from '@/types/task';

interface TaskCompletionButtonProps {
  task: Task;
  onTaskCompleted?: (completedTask: Task) => void;
  onError?: (error: string) => void;
  size?: 'default' | 'sm' | 'lg' | 'icon';
  variant?: 'default' | 'outline' | 'secondary' | 'ghost';
  className?: string;
}

export function TaskCompletionButton({ 
  task, 
  onTaskCompleted, 
  onError,
  size = 'sm',
  variant = 'outline',
  className 
}: TaskCompletionButtonProps) {
  const [isCompleting, setIsCompleting] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [isCompleted, setIsCompleted] = useState(task.isCompleted);

  const handleComplete = async () => {
    if (isCompleted || isCompleting) {
      return;
    }

    setIsCompleting(true);
    setError(null);

    try {
      const completedTask = await ApiService.completeTask(task.id);
      setIsCompleted(true);
      onTaskCompleted?.(completedTask);
    } catch (err) {
      const errorMessage = err instanceof Error ? err.message : 'Failed to complete task';
      setError(errorMessage);
      onError?.(errorMessage);
      
      // Clear error after 5 seconds
      setTimeout(() => setError(null), 5000);
    } finally {
      setIsCompleting(false);
    }
  };

  // Don't render button if task is already completed
  if (isCompleted) {
    return (
      <div className="status-badge status-badge-completed completion-indicator completion-indicator-completed completion-celebration">
        <svg 
          className="w-3 h-3 mr-1" 
          fill="currentColor" 
          viewBox="0 0 20 20"
          aria-hidden="true"
        >
          <path 
            fillRule="evenodd" 
            d="M16.707 5.293a1 1 0 010 1.414l-8 8a1 1 0 01-1.414 0l-4-4a1 1 0 011.414-1.414L8 12.586l7.293-7.293a1 1 0 011.414 0z" 
            clipRule="evenodd" 
          />
        </svg>
        Completed
      </div>
    );
  }

  return (
    <div className="flex flex-col items-start">
      <Button
        onClick={handleComplete}
        disabled={isCompleting}
        size={size}
        variant={variant}
        className={`completion-button ${
          variant === 'outline' ? 'completion-button-outline' : 'completion-button-primary'
        } ${isCompleting ? 'completion-button-loading' : ''} ${className || ''}`}
        title={isCompleting ? 'Completing task...' : 'Mark task as completed'}
      >
        {isCompleting ? (
          <div className="flex items-center completion-progress">
            <svg 
              className="animate-spin -ml-1 mr-2 h-4 w-4" 
              fill="none" 
              viewBox="0 0 24 24"
              aria-hidden="true"
            >
              <circle 
                className="opacity-25" 
                cx="12" 
                cy="12" 
                r="10" 
                stroke="currentColor" 
                strokeWidth="4"
              />
              <path 
                className="opacity-75" 
                fill="currentColor" 
                d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z"
              />
            </svg>
            <span className="completion-animation">Completing...</span>
          </div>
        ) : (
          <div className="flex items-center">
            <svg 
              className="w-4 h-4 mr-1 transition-transform group-hover:scale-110" 
              fill="none" 
              stroke="currentColor" 
              viewBox="0 0 24 24"
              aria-hidden="true"
            >
              <path 
                strokeLinecap="round" 
                strokeLinejoin="round" 
                strokeWidth={2} 
                d="M5 13l4 4L19 7" 
              />
            </svg>
            <span>Complete</span>
          </div>
        )}
      </Button>
      
      {error && (
        <div className="text-xs text-red-600 mt-1 max-w-xs">
          {error}
        </div>
      )}
    </div>
  );
}