# TypeScript Interfaces

This document describes all TypeScript interfaces and types used throughout the Task Manager Frontend application.

## Overview

The application uses TypeScript for type safety and better developer experience. All interfaces are centrally defined and exported from the `types` directory for consistency and reusability.

## Task-Related Types

### `Task`

Represents a complete task object as returned by the API.

```typescript
interface Task {
  id: number;
  title: string;
  description: string;
  createdAt: string;
}
```

#### Properties

##### `id`
- **Type**: `number`
- **Description**: Unique identifier assigned by the server
- **Example**: `1`, `42`, `1001`

##### `title`
- **Type**: `string`
- **Description**: Task title/name (required, non-empty)
- **Constraints**: Must not be empty or whitespace-only
- **Example**: `"Complete project documentation"`

##### `description`
- **Type**: `string`
- **Description**: Detailed task description (required, non-empty)
- **Constraints**: Must not be empty or whitespace-only
- **Example**: `"Write comprehensive documentation for all components"`

##### `createdAt`
- **Type**: `string`
- **Description**: ISO 8601 timestamp of task creation
- **Format**: `YYYY-MM-DDTHH:mm:ss.sssZ`
- **Example**: `"2023-10-21T14:30:00.000Z"`

#### Usage Examples

```typescript
// Component state
const [tasks, setTasks] = useState<Task[]>([]);

// Function parameter
function displayTask(task: Task) {
  console.log(`${task.title}: ${task.description}`);
}

// API response handling
const tasks: Task[] = await ApiService.getAllTasks();
```

### `CreateTaskRequest`

Represents the data structure for creating a new task.

```typescript
interface CreateTaskRequest {
  title: string;
  description: string;
}
```

#### Properties

##### `title`
- **Type**: `string`
- **Description**: Title for the new task
- **Validation**: Required, non-empty, trimmed before submission
- **Example**: `"Implement user authentication"`

##### `description`
- **Type**: `string`
- **Description**: Description for the new task
- **Validation**: Required, non-empty, trimmed before submission
- **Example**: `"Add login/logout functionality with JWT tokens"`

#### Usage Examples

```typescript
// Form submission
const taskData: CreateTaskRequest = {
  title: titleInput.trim(),
  description: descriptionInput.trim(),
};

// API call
const newTask = await ApiService.createTask(taskData);

// Validation
function validateTaskRequest(data: CreateTaskRequest): string | null {
  if (!data.title.trim()) return 'Title is required';
  if (!data.description.trim()) return 'Description is required';
  return null;
}
```

### `SummaryResponse`

Represents the response from the AI summarization endpoint.

```typescript
interface SummaryResponse {
  summary: string;
}
```

#### Properties

##### `summary`
- **Type**: `string`
- **Description**: AI-generated summary of all tasks
- **Content**: Natural language summary with insights and patterns
- **Example**: `"You have 5 active tasks focusing on documentation and testing. The main themes are project completion and quality assurance."`

#### Usage Examples

```typescript
// API response handling
const response: SummaryResponse = await apiClient.post('/tasks/summarize');
const summaryText: string = response.summary;

// Component state
const [summary, setSummary] = useState<string | null>(null);

// Display logic
if (summary) {
  return <div className="summary">{summary}</div>;
}
```

## Component Props Types

### `TaskFormProps`

Props interface for the TaskForm component.

```typescript
interface TaskFormProps {
  onTaskCreated?: () => void;
}
```

#### Properties

##### `onTaskCreated` (optional)
- **Type**: `() => void`
- **Description**: Callback function executed after successful task creation
- **Usage**: Trigger parent component updates or side effects

#### Usage Example

```typescript
function App() {
  const handleTaskCreated = () => {
    // Refresh task list or show notification
    setRefreshTrigger(prev => prev + 1);
  };

  return <TaskForm onTaskCreated={handleTaskCreated} />;
}
```

### `TaskListProps`

Props interface for the TaskList component.

```typescript
interface TaskListProps {
  refreshTrigger?: number;
}
```

#### Properties

##### `refreshTrigger` (optional)
- **Type**: `number`
- **Description**: When this value changes, triggers a task list refresh
- **Usage**: Manual refresh control from parent components

#### Usage Example

```typescript
function App() {
  const [refreshTrigger, setRefreshTrigger] = useState(0);

  const handleRefresh = () => {
    setRefreshTrigger(prev => prev + 1);
  };

  return (
    <div>
      <button onClick={handleRefresh}>Refresh</button>
      <TaskList refreshTrigger={refreshTrigger} />
    </div>
  );
}
```

### `TaskSummaryProps`

Props interface for the TaskSummary component.

```typescript
interface TaskSummaryProps {
  className?: string;
}
```

#### Properties

##### `className` (optional)
- **Type**: `string`
- **Description**: Additional CSS classes for styling
- **Usage**: Custom styling and layout adjustments

#### Usage Example

```typescript
<TaskSummary className="max-w-2xl mx-auto mt-8" />
```

## Hook Return Types

### `UseSignalRReturn`

Return type for the useSignalR hook.

```typescript
interface UseSignalRReturn {
  connection: HubConnection | null;
  connectionState: HubConnectionState;
  isConnected: boolean;
  error: string | null;
  reconnect: () => Promise<void>;
}
```

#### Properties

##### `connection`
- **Type**: `HubConnection | null`
- **Description**: Active SignalR connection instance
- **Usage**: Invoke server methods or register event handlers

##### `connectionState`
- **Type**: `HubConnectionState`
- **Description**: Detailed connection state from SignalR
- **Values**: `Disconnected`, `Connecting`, `Connected`, `Reconnecting`

##### `isConnected`
- **Type**: `boolean`
- **Description**: Simplified connection status
- **Usage**: Conditional rendering and feature availability

##### `error`
- **Type**: `string | null`
- **Description**: Current error message or null
- **Usage**: Display connection errors to users

##### `reconnect`
- **Type**: `() => Promise<void>`
- **Description**: Manual reconnection function
- **Usage**: User-initiated connection retry

### `SignalREvents`

Event handlers for SignalR messages.

```typescript
interface SignalREvents {
  onTaskAdded?: (task: Task) => void;
}
```

#### Properties

##### `onTaskAdded` (optional)
- **Type**: `(task: Task) => void`
- **Description**: Handler for new task notifications
- **Usage**: Update local state when tasks are added by other clients

#### Usage Example

```typescript
const { isConnected } = useSignalR({
  onTaskAdded: (newTask) => {
    setTasks(prev => [...prev, newTask]);
  }
});
```

## Utility Types

### Form State Types

```typescript
// Form validation result
type ValidationResult = string | null;

// Loading states
type LoadingState = 'idle' | 'loading' | 'success' | 'error';

// Connection status
type ConnectionStatus = 'connected' | 'disconnected' | 'connecting' | 'reconnecting';
```

### Event Handler Types

```typescript
// Form event handlers
type FormSubmitHandler = (e: React.FormEvent) => void;
type InputChangeHandler = (e: React.ChangeEvent<HTMLInputElement>) => void;
type TextareaChangeHandler = (e: React.ChangeEvent<HTMLTextAreaElement>) => void;

// Button click handlers
type ButtonClickHandler = () => void;
type AsyncButtonClickHandler = () => Promise<void>;
```

## Type Guards

### Task Type Guard

```typescript
function isTask(obj: any): obj is Task {
  return (
    typeof obj === 'object' &&
    obj !== null &&
    typeof obj.id === 'number' &&
    typeof obj.title === 'string' &&
    typeof obj.description === 'string' &&
    typeof obj.createdAt === 'string'
  );
}
```

### Usage Example

```typescript
function processApiResponse(data: unknown) {
  if (Array.isArray(data) && data.every(isTask)) {
    // data is now typed as Task[]
    setTasks(data);
  } else {
    throw new Error('Invalid task data received');
  }
}
```

## Best Practices

### Interface Naming

- Use PascalCase for interface names
- Add descriptive suffixes (`Props`, `Request`, `Response`, `Return`)
- Keep names concise but descriptive

### Property Definitions

- Use optional properties (`?`) sparingly and intentionally
- Provide clear descriptions for all properties
- Include examples in documentation

### Type Safety

- Always type component props and state
- Use type guards for runtime validation
- Prefer interfaces over types for object shapes

### Documentation

- Document all public interfaces
- Include usage examples
- Explain constraints and validation rules

## Import/Export Patterns

### Centralized Exports

```typescript
// types/index.ts
export type { Task, CreateTaskRequest, SummaryResponse } from './task';
export type { TaskFormProps, TaskListProps, TaskSummaryProps } from './components';
export type { UseSignalRReturn, SignalREvents } from './hooks';
```

### Component Imports

```typescript
// In components
import type { Task, CreateTaskRequest } from '@/types/task';
import type { TaskFormProps } from '@/types/components';
```

### Service Imports

```typescript
// In services
import type { Task, CreateTaskRequest, SummaryResponse } from '@/types/task';
```

This type system ensures consistency, prevents runtime errors, and provides excellent developer experience with IntelliSense and compile-time checking.