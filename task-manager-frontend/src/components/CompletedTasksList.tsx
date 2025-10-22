import { useEffect, useState } from 'react';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { ApiService } from '@/services/api';
import { useSignalR } from '@/hooks/useSignalR';
import { DateRangeFilter } from '@/components/DateRangeFilter';
import { Task, CompletedTasksFilter } from '@/types/task';

interface CompletedTasksListProps {
  refreshTrigger?: number;
}

export function CompletedTasksList({ refreshTrigger }: CompletedTasksListProps) {
  const [tasks, setTasks] = useState<Task[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [filter, setFilter] = useState<CompletedTasksFilter>({});
  const [isFiltering, setIsFiltering] = useState(false);
  
  // Use SignalR hook for real-time updates
  const { connection, isConnected } = useSignalR();

  const fetchCompletedTasks = async (currentFilter: CompletedTasksFilter = {}) => {
    try {
      setError(null);
      setIsFiltering(Object.keys(currentFilter).some(key => currentFilter[key as keyof CompletedTasksFilter]));
      
      const fetchedTasks = await ApiService.getCompletedTasks(currentFilter);
      
      // Sort tasks by completion date in descending order (most recently completed first)
      const sortedTasks = fetchedTasks.sort((a, b) => {
        const dateA = new Date(a.completedAt || a.createdAt).getTime();
        const dateB = new Date(b.completedAt || b.createdAt).getTime();
        return dateB - dateA;
      });
      
      setTasks(sortedTasks);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to fetch completed tasks');
    } finally {
      setIsLoading(false);
    }
  };

  // Initial load and refresh trigger
  useEffect(() => {
    fetchCompletedTasks(filter);
  }, [refreshTrigger]);

  // Set up SignalR event listeners for real-time updates
  useEffect(() => {
    if (connection && isConnected) {
      // Listen for task completion events
      const handleTaskCompleted = (completedTask: Task) => {
        setTasks(prevTasks => {
          // Check if task already exists to avoid duplicates
          const exists = prevTasks.some(task => task.id === completedTask.id);
          if (!exists) {
            // Add new completed task and maintain sort order
            const updatedTasks = [completedTask, ...prevTasks];
            return updatedTasks.sort((a, b) => {
              const dateA = new Date(a.completedAt || a.createdAt).getTime();
              const dateB = new Date(b.completedAt || b.createdAt).getTime();
              return dateB - dateA;
            });
          }
          return prevTasks;
        });
      };

      // Register event listeners
      connection.on('TaskCompleted', handleTaskCompleted);

      // Join the task updates group
      connection.invoke('JoinTaskGroup').catch(err => {
        console.error('Failed to join task group:', err);
      });

      // Cleanup function
      return () => {
        connection.off('TaskCompleted', handleTaskCompleted);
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



  const handleFilterChange = (fromDate?: string, toDate?: string) => {
    const newFilter: CompletedTasksFilter = {};
    if (fromDate) newFilter.fromDate = fromDate;
    if (toDate) newFilter.toDate = toDate;
    setFilter(newFilter);
  };

  const applyFilter = () => {
    setIsLoading(true);
    fetchCompletedTasks(filter);
  };

  const clearFilter = () => {
    const clearedFilter = {};
    setFilter(clearedFilter);
    setIsLoading(true);
    fetchCompletedTasks(clearedFilter);
  };



  if (isLoading) {
    return (
      <div className="w-full max-w-2xl mx-auto">
        <div className="text-center py-8">
          <div className="animate-spin rounded-full h-8 w-8 border-b-2 border-primary mx-auto"></div>
          <p className="mt-2 text-muted-foreground">Loading completed tasks...</p>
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
              <Button 
                onClick={() => fetchCompletedTasks(filter)}
                variant="outline"
              >
                Try Again
              </Button>
            </div>
          </CardContent>
        </Card>
      </div>
    );
  }

  return (
    <div className="w-full max-w-2xl mx-auto space-y-4">
      {/* Header */}
      <Card>
        <CardHeader className="pb-4">
          <div className="flex items-center justify-between">
            <CardTitle className="text-xl">Completed Tasks ({tasks.length})</CardTitle>
            {isConnected && (
              <div className="flex items-center text-sm text-green-600">
                <div className="w-2 h-2 bg-green-500 rounded-full mr-2"></div>
                Live updates active
              </div>
            )}
          </div>
          {isFiltering && (
            <p className="text-sm text-muted-foreground">
              Showing filtered results
            </p>
          )}
        </CardHeader>
      </Card>

      {/* Date Range Filter */}
      <DateRangeFilter
        fromDate={filter.fromDate}
        toDate={filter.toDate}
        onFilterChange={handleFilterChange}
        onApplyFilter={applyFilter}
        onClearFilter={clearFilter}
        isLoading={isLoading}
        title="Filter by Completion Date"
      />

      {/* Tasks list */}
      {tasks.length === 0 ? (
        <Card>
          <CardContent className="pt-6">
            <div className="text-center py-8">
              <p className="text-muted-foreground text-lg">
                {isFiltering ? 'No completed tasks found for the selected date range' : 'No completed tasks yet'}
              </p>
              <p className="text-sm text-muted-foreground mt-2">
                {isFiltering 
                  ? 'Try adjusting your date filter or clear the filter to see all completed tasks.'
                  : 'Complete some tasks to see them here!'
                }
              </p>
            </div>
          </CardContent>
        </Card>
      ) : (
        <div className="space-y-3">
          {tasks.map((task) => {
            const createdDateInfo = formatDate(task.createdAt);
            const completedDateInfo = task.completedAt ? formatDate(task.completedAt) : null;
            
            return (
              <Card 
                key={task.id} 
                className="task-card task-completed task-card-completed"
              >
                <CardHeader className="pb-3">
                  <div className="flex items-start justify-between">
                    <div className="flex-1">
                      <CardTitle className="text-lg task-completed-title">
                        {task.title}
                      </CardTitle>
                      <div className="space-y-1">
                        <div className="creation-date">
                          <svg 
                            className="w-3 h-3 inline mr-1 opacity-60" 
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
                          <span className="font-medium">Created {createdDateInfo.relativeTime}</span>
                          <span className="ml-2 opacity-75" title={createdDateInfo.fullDate}>
                            ({createdDateInfo.fullDate})
                          </span>
                        </div>
                        {completedDateInfo && (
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
                  </div>
                </CardHeader>
                <CardContent className="pt-0">
                  <p className="text-sm leading-relaxed task-completed-description">
                    {task.description}
                  </p>
                </CardContent>
              </Card>
            );
          })}
        </div>
      )}
    </div>
  );
}