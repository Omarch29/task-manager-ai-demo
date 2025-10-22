# Design Document

## Overview

This design extends the existing Task Manager application to support task completion functionality. The solution follows the established Clean Architecture pattern with Domain, Application, Infrastructure, and API layers. The design includes backend API endpoints for completing tasks and retrieving completed tasks with date filtering, plus frontend components for task completion interactions.

## Architecture

### Backend Architecture

The solution extends the existing CQRS pattern with MediatR:

- **Domain Layer**: Extend TaskItem entity with completion properties
- **Application Layer**: Add new commands and queries for task completion operations
- **Infrastructure Layer**: Update repository with completion-related methods
- **API Layer**: Add new endpoints for task completion and completed task retrieval

### Frontend Architecture

The solution extends the existing React components:

- **Components**: Enhance TaskList with completion buttons, add CompletedTasksList component
- **Services**: Extend API service with completion endpoints
- **Types**: Update Task interface with completion properties
- **Hooks**: Extend useSignalR to handle completion events

## Components and Interfaces

### Backend Components

#### Domain Layer Updates

**TaskItem Entity Extensions:**
```csharp
public class TaskItem
{
    // Existing properties...
    public bool IsCompleted { get; private set; }
    public DateTime? CompletedAt { get; private set; }
    
    // New methods
    public void Complete()
    public bool CanBeCompleted()
}
```

#### Application Layer Components

**Commands:**
- `CompleteTaskCommand` - Marks a task as completed
- `CompleteTaskCommandHandler` - Handles task completion logic

**Queries:**
- `GetCompletedTasksQuery` - Retrieves completed tasks with optional date filtering
- `GetCompletedTasksQueryHandler` - Handles completed tasks retrieval

**DTOs:**
- Update `TaskDto` to include completion properties
- `CompletedTasksFilterDto` - For date range filtering
- `CompleteTaskDto` - For completion requests

#### Infrastructure Layer Updates

**Repository Extensions:**
```csharp
public interface ITaskRepository
{
    // Existing methods...
    Task<TaskItem> UpdateAsync(TaskItem task);
    Task<IEnumerable<TaskItem>> GetCompletedTasksAsync(DateTime? fromDate = null, DateTime? toDate = null);
}
```

#### API Layer Components

**New Endpoints:**
- `PUT /api/tasks/{id}/complete` - Complete a specific task
- `GET /api/tasks/completed` - Get completed tasks with optional date filtering

### Frontend Components

#### Component Updates

**TaskList Component:**
- Add completion button to each task item
- Handle completion click events
- Update task display based on completion status

**New Components:**
- `CompletedTasksList` - Display completed tasks with date filtering
- `DateRangeFilter` - Date picker component for filtering
- `TaskCompletionButton` - Reusable completion button component

#### Service Updates

**API Service Extensions:**
```typescript
export interface TaskService {
  // Existing methods...
  completeTask(taskId: number): Promise<Task>;
  getCompletedTasks(fromDate?: string, toDate?: string): Promise<Task[]>;
}
```

#### Type Updates

**Task Interface Extensions:**
```typescript
export interface Task {
  // Existing properties...
  isCompleted: boolean;
  completedAt?: string;
}

export interface CompletedTasksFilter {
  fromDate?: string;
  toDate?: string;
}
```

## Data Models

### Database Schema Updates

The existing TaskItem table will be extended with:

```sql
ALTER TABLE Tasks ADD COLUMN IsCompleted BOOLEAN DEFAULT FALSE;
ALTER TABLE Tasks ADD COLUMN CompletedAt DATETIME NULL;
```

### Entity Framework Migration

A new migration will be created to add the completion fields to the TaskItem entity configuration.

## Error Handling

### Backend Error Scenarios

1. **Task Not Found**: Return 404 when attempting to complete non-existent task
2. **Already Completed**: Return 400 when attempting to complete already completed task
3. **Invalid Date Range**: Return 400 for invalid date filter parameters
4. **Database Errors**: Return 500 for persistence failures

### Frontend Error Handling

1. **Network Errors**: Display user-friendly error messages
2. **Validation Errors**: Show inline validation feedback
3. **Loading States**: Provide visual feedback during operations
4. **Retry Mechanisms**: Allow users to retry failed operations

## Testing Strategy

### Backend Testing

**Unit Tests:**
- TaskItem completion methods
- Command and query handlers
- Repository completion methods
- Validation logic

**Integration Tests:**
- API endpoint functionality
- Database operations
- SignalR hub notifications
- End-to-end completion workflow

### Frontend Testing

**Component Tests:**
- Task completion button interactions
- Completed tasks list rendering
- Date filter functionality
- Error state handling

**Integration Tests:**
- API service completion calls
- SignalR completion event handling
- User workflow testing

## Real-time Updates

### SignalR Integration

The existing TaskHub will be extended to broadcast completion events:

**New Hub Methods:**
- `TaskCompleted` - Broadcast when a task is completed
- `JoinCompletedTasksGroup` - Subscribe to completed tasks updates

**Event Flow:**
1. User completes task via API
2. Backend processes completion
3. SignalR broadcasts completion event
4. All connected clients update their UI

## Security Considerations

### API Security

- Validate task ownership (if user authentication is added later)
- Sanitize date filter inputs
- Rate limiting on completion endpoints
- Input validation for all parameters

### Frontend Security

- Validate completion actions client-side
- Sanitize date inputs
- Prevent double-completion attempts
- Secure API communication

## Performance Considerations

### Backend Optimizations

- Index completion status and date fields
- Efficient date range queries
- Pagination for large completed task lists
- Caching strategies for frequently accessed data

### Frontend Optimizations

- Lazy loading of completed tasks
- Debounced date filter updates
- Optimistic UI updates
- Efficient re-rendering strategies

## Migration Strategy

### Database Migration

1. Create Entity Framework migration for completion fields
2. Set default values for existing tasks (IsCompleted = false)
3. Update database indexes for performance

### API Versioning

- Maintain backward compatibility
- Version new endpoints appropriately
- Update API documentation

### Frontend Migration

- Progressive enhancement approach
- Feature flags for gradual rollout
- Backward compatibility with existing task data