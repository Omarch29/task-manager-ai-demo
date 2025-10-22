import { useEffect, useState } from 'react';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';
import { ApiService } from '@/services/api';
import { useSignalR } from '@/hooks/useSignalR';
import { Task } from '@/types/task';

interface TaskListProps {
  refreshTrigger?: number;
}

export function TaskList({ refreshTrigger }: TaskListProps) {
  const [tasks, setTasks] = useState<Task[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  
  // Use SignalR hook for real-time updates
  const { connection, isConnected } = useSignalR();

  const fetchTasks = async () => {
    try {
      setError(null);
      const fetchedTasks = await ApiService.getAllTasks();
      // Sort tasks by creation date in descending order (newest first)
      const sortedTasks = fetchedTasks.sort((a, b) => 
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
  }, [refreshTrigger]);

  // Set up SignalR event listeners for real-time updates
  useEffect(() => {
    if (connection && isConnected) {
      // Listen for new tasks added by other clients
      const handleTaskAdded = (newTask: Task) => {
        setTasks(prevTasks => {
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

      // Register event listener
      connection.on('TaskAdded', handleTaskAdded);

      // Join the task updates group
      connection.invoke('JoinTaskGroup').catch(err => {
        console.error('Failed to join task group:', err);
      });

      // Cleanup function
      return () => {
        connection.off('TaskAdded', handleTaskAdded);
      };
    }
  }, [connection, isConnected]);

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
    return (
      <div className="w-full max-w-2xl mx-auto">
        <Card>
          <CardContent className="pt-6">
            <div className="text-center py-8">
              <p className="text-muted-foreground text-lg">No tasks yet</p>
              <p className="text-sm text-muted-foreground mt-2">
                Create your first task to get started!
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
          <h2 className="text-xl font-semibold">Tasks ({tasks.length})</h2>
          <p className="text-xs text-muted-foreground mt-1">Newest first</p>
        </div>
        {isConnected && (
          <div className="flex items-center text-sm text-green-600">
            <div className="w-2 h-2 bg-green-500 rounded-full mr-2"></div>
            Live updates active
          </div>
        )}
      </div>
      
      <div className="space-y-3">
        {tasks.map((task) => {
          const dateInfo = formatDate(task.createdAt);
          return (
            <Card key={task.id} className="hover:shadow-md transition-shadow">
              <CardHeader className="pb-3">
                <CardTitle className="text-lg">{task.title}</CardTitle>
                <CardDescription className="text-xs">
                  <span className="font-medium text-primary">{dateInfo.relativeTime}</span>
                  <span className="text-muted-foreground ml-2" title={dateInfo.fullDate}>
                    ({dateInfo.fullDate})
                  </span>
                </CardDescription>
              </CardHeader>
              <CardContent className="pt-0">
                <p className="text-sm text-muted-foreground leading-relaxed">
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