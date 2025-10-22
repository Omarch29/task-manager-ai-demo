# Requirements Document

## Introduction

This feature adds the ability to mark tasks as completed in the Task Manager application. Users will be able to complete tasks through the frontend interface, view completed tasks separately, and filter tasks by completion date. The backend will provide endpoints to support task completion operations and querying completed tasks with date filtering capabilities.

## Glossary

- **Task_Manager_System**: The complete Task Manager application including backend API and frontend interface
- **Task_Entity**: A task item stored in the system with properties like title, description, creation date, and completion status
- **Completion_Status**: A boolean property indicating whether a task has been completed
- **Completion_Date**: The timestamp when a task was marked as completed
- **Date_Filter**: A mechanism to filter tasks based on their completion date within a specified range

## Requirements

### Requirement 1

**User Story:** As a user, I want to mark tasks as completed, so that I can track my progress and organize my work.

#### Acceptance Criteria

1. WHEN a user clicks a complete button on a task, THE Task_Manager_System SHALL update the task's completion status to true
2. WHEN a task is marked as completed, THE Task_Manager_System SHALL record the completion date timestamp
3. THE Task_Manager_System SHALL provide a REST API endpoint to update task completion status
4. WHEN a task is completed, THE Task_Manager_System SHALL broadcast the completion event to all connected clients via SignalR
5. THE Task_Manager_System SHALL persist the completion status and date in the database

### Requirement 2

**User Story:** As a user, I want to view a list of completed tasks, so that I can review what I have accomplished.

#### Acceptance Criteria

1. THE Task_Manager_System SHALL provide a REST API endpoint to retrieve completed tasks
2. WHEN retrieving completed tasks, THE Task_Manager_System SHALL return tasks with completion status true
3. THE Task_Manager_System SHALL include completion date in the completed task response
4. THE Task_Manager_System SHALL display completed tasks in a separate view in the frontend
5. WHEN a user clicks a "View Completed Tasks" button, THE Task_Manager_System SHALL navigate to the completed tasks view

### Requirement 3

**User Story:** As a user, I want to filter completed tasks by date, so that I can find tasks completed within a specific time period.

#### Acceptance Criteria

1. THE Task_Manager_System SHALL accept date range parameters in the completed tasks API endpoint
2. WHEN date filters are provided, THE Task_Manager_System SHALL return only completed tasks within the specified date range
3. THE Task_Manager_System SHALL provide date picker controls in the frontend for filtering
4. WHEN no date filter is specified, THE Task_Manager_System SHALL return all completed tasks
5. THE Task_Manager_System SHALL validate date range parameters and return appropriate error messages for invalid ranges

### Requirement 4

**User Story:** As a user, I want to see visual indicators for completed tasks, so that I can easily distinguish between completed and pending tasks.

#### Acceptance Criteria

1. THE Task_Manager_System SHALL display completed tasks with visual styling different from pending tasks
2. THE Task_Manager_System SHALL show completion date alongside completed tasks
3. WHEN viewing the main task list, THE Task_Manager_System SHALL exclude completed tasks by default
4. THE Task_Manager_System SHALL provide a toggle option to show or hide completed tasks in the main view
5. THE Task_Manager_System SHALL update the task display in real-time when completion status changes