import { useState } from 'react';
import { TaskForm, TaskList, TaskSummary } from './components';
import { ConnectionStatus } from './components/ConnectionStatus';

function App() {
  const [refreshTrigger, setRefreshTrigger] = useState(0);

  const handleTaskCreated = () => {
    // Trigger a refresh of the task list
    setRefreshTrigger(prev => prev + 1);
  };

  const apiBaseUrl = import.meta.env.VITE_API_BASE_URL || 'https://localhost:7001/api';

  return (
    <div className="min-h-screen bg-background">
      <div className="container mx-auto p-4 max-w-4xl">
        <header className="text-center mb-8">
          <h1 className="text-4xl font-bold text-foreground mb-2">
            Real-Time Task Manager
          </h1>
          <p className="text-muted-foreground">
            Create, view, and manage tasks with live updates and AI summaries
          </p>
        </header>

        <ConnectionStatus apiBaseUrl={apiBaseUrl} />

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

        <footer className="mt-12 text-center text-sm text-muted-foreground">
          <p>Built with React, SignalR, and .NET Core</p>
        </footer>
      </div>
    </div>
  );
}

export default App