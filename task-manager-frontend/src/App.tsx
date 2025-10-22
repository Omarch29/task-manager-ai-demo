import { useState } from 'react';
import { TaskForm, TaskList, TaskSummary, CompletedTasksList } from './components';
import { ConnectionStatus } from './components/ConnectionStatus';
import { Button } from './components/ui/button';

type ViewMode = 'main' | 'completed';

function App() {
  const [refreshTrigger, setRefreshTrigger] = useState(0);
  const [currentView, setCurrentView] = useState<ViewMode>('main');

  const handleTaskCreated = () => {
    // Trigger a refresh of the task list
    setRefreshTrigger(prev => prev + 1);
  };

  const apiBaseUrl = import.meta.env.VITE_API_BASE_URL || 'https://localhost:7001/api';

  const renderBreadcrumb = () => {
    if (currentView === 'main') {
      return (
        <nav className="flex items-center space-x-2 text-sm text-muted-foreground mb-6">
          <span className="font-medium text-foreground">Tasks</span>
        </nav>
      );
    }

    return (
      <nav className="flex items-center space-x-2 text-sm text-muted-foreground mb-6">
        <button
          onClick={() => setCurrentView('main')}
          className="hover:text-foreground transition-colors"
        >
          Tasks
        </button>
        <span>/</span>
        <span className="font-medium text-foreground">Completed Tasks</span>
      </nav>
    );
  };

  const renderMainView = () => (
    <>
      <div className="flex justify-between items-center mb-6">
        <div>
          <h2 className="text-2xl font-semibold text-foreground">Active Tasks</h2>
          <p className="text-muted-foreground">Manage your current tasks</p>
        </div>
        <Button
          onClick={() => setCurrentView('completed')}
          variant="outline"
          className="flex items-center space-x-2"
        >
          <svg 
            className="w-4 h-4" 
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
          <span>View Completed Tasks</span>
        </Button>
      </div>

      <div className="grid gap-8 lg:grid-cols-2">
        {/* Left Column - Task Form and Summary */}
        <div className="space-y-6">
          <TaskForm onTaskCreated={handleTaskCreated} />
          <TaskSummary />
        </div>

        {/* Right Column - Task List */}
        <div>
          <TaskList refreshTrigger={refreshTrigger} />
        </div>
      </div>
    </>
  );

  const renderCompletedView = () => (
    <>
      <div className="flex justify-between items-center mb-6">
        <div>
          <h2 className="text-2xl font-semibold text-foreground">Completed Tasks</h2>
          <p className="text-muted-foreground">Review your accomplished tasks</p>
        </div>
        <Button
          onClick={() => setCurrentView('main')}
          variant="outline"
          className="flex items-center space-x-2"
        >
          <svg 
            className="w-4 h-4" 
            fill="none" 
            stroke="currentColor" 
            viewBox="0 0 24 24"
            aria-hidden="true"
          >
            <path 
              strokeLinecap="round" 
              strokeLinejoin="round" 
              strokeWidth={2} 
              d="M10 19l-7-7m0 0l7-7m-7 7h18" 
            />
          </svg>
          <span>Back to Tasks</span>
        </Button>
      </div>

      <div className="flex justify-center">
        <CompletedTasksList refreshTrigger={refreshTrigger} />
      </div>
    </>
  );

  return (
    <div className="min-h-screen bg-background">
      <div className="container mx-auto p-4 max-w-6xl">
        <header className="text-center mb-8">
          <h1 className="text-4xl font-bold text-foreground mb-2">
            Real-Time Task Manager
          </h1>
          <p className="text-muted-foreground">
            Create, view, and manage tasks with live updates and AI summaries
          </p>
        </header>

        <ConnectionStatus apiBaseUrl={apiBaseUrl} />

        {renderBreadcrumb()}

        {currentView === 'main' ? renderMainView() : renderCompletedView()}

        <footer className="mt-12 text-center text-sm text-muted-foreground">
          <p>Built with React, SignalR, and .NET Core</p>
        </footer>
      </div>
    </div>
  );
}

export default App