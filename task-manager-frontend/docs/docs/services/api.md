# API Service

The `ApiService` class provides a centralized HTTP client for communicating with the Task Manager backend API.

## Overview

The ApiService is a static class that encapsulates all HTTP API interactions using Axios. It provides type-safe methods for task operations, error handling, and response processing with consistent error management across the application.

## Configuration

### Base Configuration

```typescript
const API_BASE_URL = 'http://localhost:5000/api';

const apiClient = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
});
```

### Response Interceptor

```typescript
apiClient.interceptors.response.use(
  (response: AxiosResponse) => response,
  (error) => {
    console.error('API Error:', error.response?.data || error.message);
    return Promise.reject(error);
  }
);
```

## Methods

### `getAllTasks()`

Retrieves all tasks from the server.

```typescript
static async getAllTasks(): Promise<Task[]>
```

#### Returns
- **Type**: `Promise<Task[]>`
- **Description**: Array of all tasks in the system

#### Usage Example

```typescript
import { ApiService } from '@/services/api';

async function loadTasks() {
  try {
    const tasks = await ApiService.getAllTasks();
    console.log('Loaded tasks:', tasks);
  } catch (error) {
    console.error('Failed to load tasks:', error);
  }
}
```

#### Error Handling
- Throws generic "Failed to fetch tasks" message
- Logs detailed error information to console
- Preserves original error for debugging

### `createTask()`

Creates a new task on the server.

```typescript
static async createTask(taskData: CreateTaskRequest): Promise<Task>
```

#### Parameters

##### `taskData`
- **Type**: `CreateTaskRequest`
- **Description**: Task data for creation

```typescript
interface CreateTaskRequest {
  title: string;
  description: string;
}
```

#### Returns
- **Type**: `Promise<Task>`
- **Description**: The created task with server-assigned ID and timestamp

#### Usage Example

```typescript
import { ApiService } from '@/services/api';

async function createNewTask() {
  try {
    const newTask = await ApiService.createTask({
      title: 'Complete documentation',
      description: 'Write comprehensive API documentation'
    });
    console.log('Created task:', newTask);
  } catch (error) {
    console.error('Failed to create task:', error);
  }
}
```

#### Error Handling
- Validates request data on client side
- Handles server validation errors
- Throws generic "Failed to create task" message

### `getSummary()`

Requests an AI-generated summary of all tasks.

```typescript
static async getSummary(): Promise<string>
```

#### Returns
- **Type**: `Promise<string>`
- **Description**: AI-generated summary text

#### Usage Example

```typescript
import { ApiService } from '@/services/api';

async function generateTaskSummary() {
  try {
    const summary = await ApiService.getSummary();
    console.log('AI Summary:', summary);
  } catch (error) {
    console.error('Failed to generate summary:', error);
  }
}
```

#### Error Handling
- Handles AI service unavailability
- Manages timeout scenarios
- Throws generic "Failed to generate summary" message

## Error Handling Strategy

### Client-Side Error Processing

All methods follow a consistent error handling pattern:

```typescript
try {
  const response = await apiClient.get<Task[]>('/tasks');
  return response.data;
} catch (error) {
  console.error('Failed to fetch tasks:', error);
  throw new Error('Failed to fetch tasks');
}
```

### Error Types

1. **Network Errors**: Connection failures, timeouts
2. **HTTP Errors**: 4xx and 5xx status codes
3. **Validation Errors**: Invalid request data
4. **Server Errors**: Backend processing failures

### Error Logging

The response interceptor logs all errors:
- Detailed error information for debugging
- Response data when available
- Fallback to error message

## Type Safety

### Request Types

```typescript
interface CreateTaskRequest {
  title: string;
  description: string;
}
```

### Response Types

```typescript
interface Task {
  id: number;
  title: string;
  description: string;
  createdAt: string;
}

interface SummaryResponse {
  summary: string;
}
```

## Usage Patterns

### Component Integration

```typescript
import { ApiService } from '@/services/api';
import { useState, useEffect } from 'react';

function TaskComponent() {
  const [tasks, setTasks] = useState<Task[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const loadTasks = async () => {
      try {
        setError(null);
        const fetchedTasks = await ApiService.getAllTasks();
        setTasks(fetchedTasks);
      } catch (err) {
        setError(err.message);
      } finally {
        setLoading(false);
      }
    };

    loadTasks();
  }, []);

  // Component render logic...
}
```

### Form Submission

```typescript
const handleSubmit = async (formData: CreateTaskRequest) => {
  try {
    setSubmitting(true);
    const newTask = await ApiService.createTask(formData);
    onTaskCreated?.(newTask);
  } catch (error) {
    setError(error.message);
  } finally {
    setSubmitting(false);
  }
};
```

## API Endpoints

### Task Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/tasks` | Retrieve all tasks |
| POST | `/api/tasks` | Create a new task |
| POST | `/api/tasks/summarize` | Generate AI summary |

### Request/Response Examples

#### Get All Tasks

**Request:**
```http
GET /api/tasks
Content-Type: application/json
```

**Response:**
```json
[
  {
    "id": 1,
    "title": "Complete project",
    "description": "Finish the task management system",
    "createdAt": "2023-10-21T10:30:00Z"
  }
]
```

#### Create Task

**Request:**
```http
POST /api/tasks
Content-Type: application/json

{
  "title": "New task",
  "description": "Task description"
}
```

**Response:**
```json
{
  "id": 2,
  "title": "New task",
  "description": "Task description",
  "createdAt": "2023-10-21T11:00:00Z"
}
```

#### Get Summary

**Request:**
```http
POST /api/tasks/summarize
Content-Type: application/json
```

**Response:**
```json
{
  "summary": "You have 5 tasks focusing on project completion and documentation..."
}
```

## Configuration Options

### Environment-Specific URLs

```typescript
const API_BASE_URL = process.env.NODE_ENV === 'production' 
  ? 'https://api.taskmanager.com/api'
  : 'http://localhost:5000/api';
```

### Custom Headers

```typescript
const apiClient = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
    'X-Client-Version': '1.0.0',
  },
  timeout: 10000, // 10 second timeout
});
```

## Testing

### Mock Implementation

```typescript
// For testing purposes
export const MockApiService = {
  getAllTasks: jest.fn().mockResolvedValue([]),
  createTask: jest.fn().mockResolvedValue({ id: 1, title: 'Test', description: 'Test', createdAt: new Date().toISOString() }),
  getSummary: jest.fn().mockResolvedValue('Test summary'),
};
```

### Error Simulation

```typescript
// Simulate network error
MockApiService.getAllTasks.mockRejectedValue(new Error('Network error'));

// Simulate validation error
MockApiService.createTask.mockRejectedValue(new Error('Validation failed'));
```

## Best Practices

1. **Always handle errors** in components using the service
2. **Use TypeScript interfaces** for request/response data
3. **Implement loading states** during API calls
4. **Log errors appropriately** for debugging
5. **Consider retry logic** for transient failures
6. **Validate data** before sending requests
7. **Use consistent error messages** across the application

## Extension Points

### Adding New Endpoints

```typescript
static async updateTask(id: number, updates: Partial<CreateTaskRequest>): Promise<Task> {
  try {
    const response = await apiClient.put<Task>(`/tasks/${id}`, updates);
    return response.data;
  } catch (error) {
    console.error('Failed to update task:', error);
    throw new Error('Failed to update task');
  }
}
```

### Adding Authentication

```typescript
// Add token to requests
apiClient.interceptors.request.use((config) => {
  const token = localStorage.getItem('authToken');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});
```