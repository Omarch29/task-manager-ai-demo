import { useEffect, useState } from 'react';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { ApiService } from '@/services/api';
import { useSignalR } from '@/hooks/useSignalR';
import { TaskCompletionButton } from './TaskCompletionButton';
import { Task } from '@/types/task';

interface TaskListProps {
  refreshTrigger?: number;
  showCompleted?: boolean;
}

export function TaskList({ refreshTrigger, showCompleted = false }: TaskListProps) {
  const [tasks, setTasks] = useState<Task[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [internalShowCompleted, setInternalShowCompleted] = useState(showCompleted);
  
  // Use SignalR hook for real-time updates
  const { connection, isConnected } = useSignalR();

  const fetchTasks = async () => {
    try {
      setError(null);
      const fetchedTasks = await ApiService.getAllTasks();
      // Filter tasks based on completion status
      const filteredTasks = internalShowCompleted 
        ? fetchedTasks.filter(task => task.isCompleted)
        : fetchedTasks.filter(task => !task.isCompleted);
      
      // Sort tasks by creation date in descending order (newest first)
      const sortedTasks = filteredTasks.sort((a, b) => 
        new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime()
      );
      setTasks(sortedTasks);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to fetch tasks');
    } finally {
      setIsLoading(false);
    }
  };

  // Initial load and refresh trigger
  useEffect(() => {
    fetchTasks();
  }, [refreshTrigger, internalShowCompleted]);

  // Set up SignalR event listeners for real-time updates
  useEffect(() => {
    if (connection && isConnected) {
      // Listen for new tasks added by other clients
      const handleTaskAdded = (newTask: Task) => {
        setTasks(prevTasks => {
          // Only add if it matches our current filter (completed/pending)
          const shouldInclude = internalShowCompleted ? newTask.isCompleted : !newTask.isCompleted;
          if (!shouldInclude) return prevTasks;
          
          // Check if task already exists to avoid duplicates
          const exists = prevTasks.some(task => task.id === newTask.id);
          if (!exists) {
            // Add new task at the beginning (newest first) and maintain sort order
            const updatedTasks = [newTask, ...prevTasks];
            return updatedTasks.sort((a, b) => 
              new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime()
            );
          }
          return prevTasks;
        });
      };

      // Listen for task completion events
      const handleTaskCompleted = (completedTask: Task) => {
        setTasks(prevTasks => {
          // Update the task in the list or remove it based on current filter
          return prevTasks.map(task => {
            if (task.id === completedTask.id) {
              // If showing completed tasks, update the task
              if (internalShowCompleted) {
                return completedTask;
              }
              // If showing pending tasks, this task should be removed
              return null;
            }
            return task;
          }).filter((task): task is Task => task !== null);
        });
      };

      // Register event listeners
      connection.on('TaskAdded', handleTaskAdded);
      connection.on('TaskCompleted', handleTaskCompleted);

      // Join the task updates group
      connection.invoke('JoinTaskGroup').catch(err => {
        console.error('Failed to join task group:', err);
      });

      // Cleanup function
      return () => {
        connection.off('TaskAdded', handleTaskAdded);
        connection.off('TaskCompleted', handleTaskCompleted);
      };
    }
  }, [connection, isConnected, internalShowCompleted]);

  const formatDate = (dateString: string) => {
    const date = new Date(dateString);
    const now = new Date();
    const diffInMinutes = Math.floor((now.getTime() - date.getTime()) / (1000 * 60));
    const diffInHours = Math.floor(diffInMinutes / 60);
    const diffInDays = Math.floor(diffInHours / 24);

    let relativeTime = '';
    if (diffInMinutes < 1) {
      relativeTime = 'Just now';
    } else if (diffInMinutes < 60) {
      relativeTime = `${diffInMinutes}m ago`;
    } else if (diffInHours < 24) {
      relativeTime = `${diffInHours}h ago`;
    } else if (diffInDays < 7) {
      relativeTime = `${diffInDays}d ago`;
    } else {
      relativeTime = date.toLocaleDateString();
    }

    const fullDate = date.toLocaleDateString() + ' ' + date.toLocaleTimeString([], { 
      hour: '2-digit', 
      minute: '2-digit' 
    });

    return { relativeTime, fullDate };
  };

  const handleTaskCompleted = (completedTask: Task) => {
    setTasks(prevTasks => {
      // If showing pending tasks, remove the completed task
      if (!internalShowCompleted) {
        return prevTasks.filter(task => task.id !== completedTask.id);
      }
      // If showing completed tasks, update the task
      return prevTasks.map(task => 
        task.id === completedTask.id ? completedTask : task
      );
    });
  };

  const handleCompletionError = (error: string) => {
    // You could show a toast notification here
    console.error('Task completion error:', error);
  };

  const toggleShowCompleted = () => {
    setInternalShowCompleted(!internalShowCompleted);
  };

  if (isLoading) {
    return (
      <div className="w-full max-w-2xl mx-auto">
        <div className="text-center py-8">
          <div className="animate-spin rounded-full h-8 w-8 border-b-2 border-primary mx-auto"></div>
          <p className="mt-2 text-muted-foreground">Loading tasks...</p>
        </div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="w-full max-w-2xl mx-auto">
        <Card className="border-red-200">
          <CardContent className="pt-6">
            <div className="text-center">
              <p className="text-red-600 mb-4">{error}</p>
              <button 
                onClick={fetchTasks}
                className="px-4 py-2 bg-primary text-primary-foreground rounded-md hover:bg-primary/90"
              >
                Try Again
              </button>
            </div>
          </CardContent>
        </Card>
      </div>
    );
  }

  if (tasks.length === 0) {
    const emptyMessage = internalShowCompleted 
      ? "No completed tasks yet"
      : "No pending tasks";
    const emptySubMessage = internalShowCompleted
      ? "Complete some tasks to see them here!"
      : "Create your first task to get started!";

    return (
      <div className="w-full max-w-2xl mx-auto">
        <Card>
          <CardContent className="pt-6">
            <div className="text-center py-8">
              <p className="text-muted-foreground text-lg">{emptyMessage}</p>
              <p className="text-sm text-muted-foreground mt-2">
                {emptySubMessage}
              </p>
            </div>
          </CardContent>
        </Card>
      </div>
    );
  }

  return (
    <div className="w-full max-w-2xl mx-auto space-y-4">
      <div className="flex items-center justify-between">
        <div>
          <h2 className="text-xl font-semibold">
            {internalShowCompleted ? 'Completed Tasks' : 'Tasks'} ({tasks.length})
          </h2>
          <p className="text-xs text-muted-foreground mt-1">Newest first</p>
        </div>
        <div className="flex items-center gap-4">
          <Button
            variant="outline"
            size="sm"
            onClick={toggleShowCompleted}
            className="text-xs"
          >
            {internalShowCompleted ? 'Show Pending' : 'Show Completed'}
          </Button>
          {isConnected && (
            <div className="flex items-center text-sm text-green-600">
              <div className="w-2 h-2 bg-green-500 rounded-full mr-2"></div>
              Live updates active
            </div>
          )}
        </div>
      </div>
      
      <div className="space-y-3">
        {tasks.map((task) => {
          const dateInfo = formatDate(task.createdAt);
          const completedDateInfo = task.completedAt ? formatDate(task.completedAt) : null;
          
          return (
            <Card 
              key={task.id} 
              className={`task-card ${
                task.isCompleted 
                  ? 'task-completed task-card-completed' 
                  : 'task-pending task-card-pending'
              }`}
            >
              <CardHeader className="pb-3">
                <div className="flex items-start justify-between">
                  <div className="flex-1">
                    <CardTitle className={`text-lg ${
                      task.isCompleted 
                        ? 'task-completed-title' 
                        : 'task-pending-title'
                    }`}>
                      {task.title}
                    </CardTitle>
                    <div className="space-y-1">
                      <div className="creation-date">
                        <span className="font-medium text-primary">Created {dateInfo.relativeTime}</span>
                        <span className="ml-2" title={dateInfo.fullDate}>
                          ({dateInfo.fullDate})
                        </span>
                      </div>
                      {task.isCompleted && completedDateInfo && (
                        <div className="completion-date">
                          <svg 
                            className="w-3 h-3 inline mr-1" 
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
                          <span className="font-medium">Completed {completedDateInfo.relativeTime}</span>
                          <span className="ml-1 opacity-75" title={completedDateInfo.fullDate}>
                            ({completedDateInfo.fullDate})
                          </span>
                        </div>
                      )}
                    </div>
                  </div>
                  {!internalShowCompleted && !task.isCompleted && (
                    <div className="ml-4 flex-shrink-0">
                      <TaskCompletionButton
                        task={task}
                        onTaskCompleted={handleTaskCompleted}
                        onError={handleCompletionError}
                        size="sm"
                        variant="outline"
                      />
                    </div>
                  )}
                  {task.isCompleted && (
                    <div className="ml-4 flex-shrink-0">
                      <div className="status-badge status-badge-completed completion-indicator completion-indicator-completed">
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
                    </div>
                  )}
                  {!task.isCompleted && internalShowCompleted === false && (
                    <div className="ml-4 flex-shrink-0">
                      <div className="status-badge status-badge-pending completion-indicator completion-indicator-pending">
                        <svg 
                          className="w-3 h-3 mr-1" 
                          fill="none" 
                          stroke="currentColor" 
                          viewBox="0 0 24 24"
                          aria-hidden="true"
                        >
                          <path 
                            strokeLinecap="round" 
                            strokeLinejoin="round" 
                            strokeWidth={2} 
                            d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z" 
                          />
                        </svg>
                        Pending
                      </div>
                    </div>
                  )}
                </div>
              </CardHeader>
              <CardContent className="pt-0">
                <p className={`text-sm leading-relaxed ${
                  task.isCompleted 
                    ? 'task-completed-description' 
                    : 'task-pending-description'
                }`}>
                  {task.description}
                </p>
              </CardContent>
            </Card>
          );
        })}
      </div>
    </div>
  );
}