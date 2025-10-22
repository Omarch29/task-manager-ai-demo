# Implementation Plan

- [x] 1. Update Domain Layer with completion functionality

  - Extend TaskItem entity with IsCompleted and CompletedAt properties
  - Add MarkAsCompleted() method with validation logic
  - Add CanBeCompleted() method for business rule validation
  - _Requirements: 1.1, 1.2, 1.5_

- [x] 2. Create database migration for completion fields

  - Generate Entity Framework migration for new completion properties
  - Configure entity mapping for IsCompleted and CompletedAt fields
  - Apply migration to add database columns with appropriate defaults
  - _Requirements: 1.5_

- [x] 3. Extend repository interface and implementation

  - Add UpdateAsync method to ITaskRepository interface
  - Add GetCompletedTasksAsync method with date filtering parameters
  - Implement repository methods in TaskRepository class
  - _Requirements: 2.1, 2.2, 3.1, 3.2_

- [x] 4. Create task completion command and handler

  - Implement CompleteTaskCommand with task ID parameter
  - Create CompleteTaskCommandHandler with validation and persistence logic
  - Add command validation to ensure task exists and can be completed
  - _Requirements: 1.1, 1.2, 1.3_

- [x] 5. Create completed tasks query and handler

  - Implement GetCompletedTasksQuery with optional date filter parameters
  - Create GetCompletedTasksQueryHandler to retrieve filtered completed tasks
  - Add date range validation logic
  - _Requirements: 2.1, 2.2, 2.3, 3.1, 3.2, 3.4, 3.5_

- [x] 6. Update DTOs for completion functionality

  - Extend TaskDto record with IsCompleted and CompletedAt properties
  - Create CompletedTasksFilterDto for date range filtering
  - Update AutoMapper profile to map completion properties
  - _Requirements: 2.3, 4.2_

- [x] 7. Add API endpoints for task completion

  - Create PUT /api/tasks/{id}/complete endpoint
  - Create GET /api/tasks/completed endpoint with date filtering
  - Add proper HTTP status codes and error handling
  - Update API documentation and Swagger annotations
  - _Requirements: 1.3, 2.1, 3.1, 3.5_

- [x] 8. Extend SignalR hub for completion events

  - Add TaskCompleted event broadcasting in TaskHub
  - Update task completion handler to broadcast completion events
  - Add group management for completed tasks subscriptions
  - _Requirements: 1.4_

- [x] 9. Update frontend task types and interfaces

  - Extend Task interface with isCompleted and completedAt properties
  - Create CompletedTasksFilter interface for date filtering
  - Update CreateTaskRequest and other related types as needed
  - _Requirements: 4.1, 4.2_

- [x] 10. Extend API service with completion methods

  - Add completeTask method to API service
  - Add getCompletedTasks method with date filtering parameters
  - Implement proper error handling and response typing
  - _Requirements: 1.1, 2.1, 3.1_

- [x] 11. Create task completion button component

  - Implement TaskCompletionButton component with loading states
  - Add click handler for task completion
  - Include visual feedback and error handling
  - _Requirements: 1.1, 4.1_

- [x] 12. Update TaskList component for completion functionality

  - Add completion buttons to each task item
  - Implement completion click handlers
  - Add visual styling for completed vs pending tasks
  - Update component to exclude completed tasks by default
  - _Requirements: 1.1, 4.1, 4.3, 4.4_

- [x] 13. Create CompletedTasksList component

  - Implement component to display completed tasks
  - Add date filtering controls with date pickers
  - Include completion date display for each task
  - Add loading and error states
  - _Requirements: 2.4, 2.5, 3.3, 4.2_

- [x] 14. Create date range filter component

  - Implement DateRangeFilter component with date pickers
  - Add validation for date ranges
  - Include clear/reset functionality
  - Add proper accessibility attributes
  - _Requirements: 3.3, 3.5_

- [x] 15. Add navigation for completed tasks view

  - Create "View Completed Tasks" button in main interface
  - Implement navigation between main tasks and completed tasks views
  - Add breadcrumb or back navigation
  - _Requirements: 2.5_

- [x] 16. Extend useSignalR hook for completion events

  - Add TaskCompleted event listener
  - Update task state when completion events are received
  - Handle real-time UI updates for task completion
  - _Requirements: 1.4, 4.5_

- [x] 17. Update main App component with completion features

  - Integrate completed tasks view into main application
  - Add routing or view switching logic
  - Update state management for completion functionality
  - _Requirements: 2.4, 2.5_

- [x] 18. Add visual styling for completion states

  - Create CSS styles for completed vs pending tasks
  - Add completion date formatting and display
  - Implement visual indicators for completion status
  - Add hover and interaction states for completion buttons
  - _Requirements: 4.1, 4.2, 4.5_

- [x] 19. Write unit tests for backend completion functionality

  - Test TaskItem completion methods and validation
  - Test CompleteTaskCommandHandler logic
  - Test GetCompletedTasksQueryHandler with date filtering
  - Test repository completion methods
  - _Requirements: 1.1, 1.2, 2.1, 3.1_

- [x] 20. Write integration tests for completion API endpoints

  - Test PUT /api/tasks/{id}/complete endpoint
  - Test GET /api/tasks/completed endpoint with various filters
  - Test SignalR completion event broadcasting
  - Test error scenarios and edge cases
  - _Requirements: 1.3, 2.1, 3.1, 1.4_

- [x] 21. Write frontend component tests for completion features
  - Test TaskCompletionButton component interactions
  - Test CompletedTasksList component rendering and filtering
  - Test DateRangeFilter component validation
  - Test useSignalR hook completion event handling
  - _Requirements: 1.1, 2.4, 3.3, 1.4_
