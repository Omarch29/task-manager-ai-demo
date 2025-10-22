# TaskList Component

The `TaskList` component displays all tasks with real-time updates and handles loading, error, and empty states.

## Overview

The TaskList component fetches and displays tasks from the API while maintaining real-time synchronization through SignalR. It provides a responsive, accessible interface for viewing task information with proper state management.

## Props

```typescript
interface TaskListProps {
  refreshTrigger?: number;
}
```

### `refreshTrigger` (optional)
- **Type**: `number`
- **Description**: When this value changes, the component refetches tasks from the API
- **Usage**: Useful for triggering manual refreshes from parent components

## Features

- **Real-time Updates**: Automatic updates via SignalR when new tasks are added
- **Loading States**: Spinner and loading message during data fetching
- **Error Handling**: Error display with retry functionality
- **Empty State**: Friendly message when no tasks exist
- **Connection Status**: Visual indicator of SignalR connection status
- **Responsive Design**: Adapts to different screen sizes

## Usage Example

```tsx
import { TaskList } from '@/components/TaskList';
import { useState } from 'react';

function App() {
  const [refreshTrigger, setRefreshTrigger] = useState(0);

  const handleRefresh = () => {
    setRefreshTrigger(prev => prev + 1);
  };

  return (
    <div>
      <button onClick={handleRefresh}>Refresh Tasks</button>
      <TaskList refreshTrigger={refreshTrigger} />
    </div>
  );
}
```

## States

### Loading State
When `isLoading` is true:
- Displays animated spinner
- Shows "Loading tasks..." message
- Prevents user interaction

### Error State
When an error occurs:
- Displays error message in red-bordered card
- Shows "Try Again" button for retry
- Maintains error state until successful retry

### Empty State
When no tasks exist:
- Shows "No tasks yet" message
- Provides encouraging text to create first task
- Maintains consistent card layout

### Loaded State
When tasks are successfully loaded:
- Displays task count in header
- Shows connection status indicator
- Renders task cards with proper formatting

## Real-time Integration

The component integrates with SignalR for live updates:

```typescript
const { connection, isConnected } = useSignalR();

useEffect(() => {
  if (connection && isConnected) {
    const handleTaskAdded = (newTask: Task) => {
      setTasks(prevTasks => {
        // Prevent duplicates
        const exists = prevTasks.some(task => task.id === newTask.id);
        if (!exists) {
          return [...prevTasks, newTask];
        }
        return prevTasks;
      });
    };

    connection.on('TaskAdded', handleTaskAdded);
    connection.invoke('JoinTaskGroup');

    return () => {
      connection.off('TaskAdded', handleTaskAdded);
    };
  }
}, [connection, isConnected]);
```

## Task Display

Each task is rendered as a card with:

### Task Card Structure
- **Header**: Task title and creation date
- **Content**: Task description with proper text formatting
- **Styling**: Hover effects and consistent spacing

### Date Formatting
Creation dates are formatted for readability:
```typescript
const formatDate = (dateString: string) => {
  const date = new Date(dateString);
  return date.toLocaleDateString() + ' ' + date.toLocaleTimeString([], { 
    hour: '2-digit', 
    minute: '2-digit' 
  });
};
```

## Connection Status Indicator

When SignalR is connected:
- Green dot indicator
- "Live updates active" text
- Positioned in the header area

## API Integration

The component uses `ApiService.getAllTasks()` to fetch tasks:

```typescript
const fetchTasks = async () => {
  try {
    setError(null);
    const fetchedTasks = await ApiService.getAllTasks();
    setTasks(fetchedTasks);
  } catch (err) {
    setError(err.message);
  } finally {
    setIsLoading(false);
  }
};
```

## Error Handling

The component handles various error scenarios:

1. **Network Errors**: Connection failures with retry option
2. **API Errors**: Server-side errors with user-friendly messages
3. **SignalR Errors**: Connection issues logged to console

## Styling

Uses ShadCN UI components for consistent design:

- `Card`: Container for each task and error states
- `CardHeader`: Task title and metadata
- `CardContent`: Task description and content
- `CardDescription`: Timestamp and secondary information

## Accessibility

- Semantic HTML structure
- Proper heading hierarchy
- Screen reader friendly content
- Keyboard navigation support
- High contrast error states

## Performance Considerations

- Efficient re-rendering with proper dependency arrays
- Duplicate prevention in real-time updates
- Cleanup of SignalR event listeners
- Optimized date formatting

## Example Task Card

```tsx
<Card key={task.id} className="hover:shadow-md transition-shadow">
  <CardHeader className="pb-3">
    <CardTitle className="text-lg">{task.title}</CardTitle>
    <CardDescription className="text-xs">
      Created: {formatDate(task.createdAt)}
    </CardDescription>
  </CardHeader>
  <CardContent className="pt-0">
    <p className="text-sm text-muted-foreground leading-relaxed">
      {task.description}
    </p>
  </CardContent>
</Card>
```

## Integration with Other Components

The TaskList works seamlessly with:
- **TaskForm**: Receives real-time updates when new tasks are created
- **useSignalR**: Manages WebSocket connection for live updates
- **ApiService**: Handles HTTP requests for task data