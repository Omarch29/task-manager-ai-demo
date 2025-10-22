# TaskForm Component

The `TaskForm` component provides a user interface for creating new tasks with validation and real-time feedback.

## Overview

The TaskForm is a controlled form component that handles task creation with comprehensive validation, loading states, and success/error feedback. It integrates with the API service to submit tasks and provides callbacks for parent components.

## Props

```typescript
interface TaskFormProps {
  onTaskCreated?: () => void;
}
```

### `onTaskCreated` (optional)
- **Type**: `() => void`
- **Description**: Callback function called after a task is successfully created
- **Usage**: Useful for triggering refreshes or other side effects in parent components

## Features

- **Form Validation**: Client-side validation for required fields
- **Loading States**: Visual feedback during form submission
- **Error Handling**: Display of validation and API errors
- **Success Feedback**: Confirmation message after successful task creation
- **Auto-clear**: Form fields are cleared after successful submission

## Usage Example

```tsx
import { TaskForm } from '@/components/TaskForm';

function App() {
  const handleTaskCreated = () => {
    console.log('New task created!');
    // Trigger any necessary updates
  };

  return (
    <div>
      <TaskForm onTaskCreated={handleTaskCreated} />
    </div>
  );
}
```

## Form Fields

### Title Field
- **Type**: Text input
- **Validation**: Required, cannot be empty or whitespace only
- **Placeholder**: "Enter task title"
- **Max Length**: No explicit limit (handled by backend)

### Description Field
- **Type**: Textarea
- **Validation**: Required, cannot be empty or whitespace only
- **Placeholder**: "Enter task description"
- **Rows**: 3 (expandable)

## States

### Loading State
When `isSubmitting` is true:
- Submit button shows "Creating..." text
- All form fields are disabled
- Submit button is disabled

### Error State
When validation or API errors occur:
- Error message displayed in red alert box
- Invalid fields get red border styling
- Form remains interactive for corrections

### Success State
When task is successfully created:
- Green success message displayed
- Form fields are cleared
- Success message auto-hides after 3 seconds

## Validation Rules

The component implements the following validation:

1. **Title Validation**:
   - Must not be empty
   - Whitespace-only strings are rejected
   - Trimmed before submission

2. **Description Validation**:
   - Must not be empty
   - Whitespace-only strings are rejected
   - Trimmed before submission

## API Integration

The component uses the `ApiService.createTask()` method to submit tasks:

```typescript
const taskData: CreateTaskRequest = {
  title: title.trim(),
  description: description.trim(),
};

await ApiService.createTask(taskData);
```

## Styling

The component uses ShadCN UI components for consistent styling:

- `Card`: Container with header and content sections
- `Input`: Styled text input with focus states
- `Textarea`: Multi-line text input
- `Button`: Primary action button with loading states

## Accessibility

- Proper form labels associated with inputs
- Keyboard navigation support
- Screen reader friendly error messages
- Focus management during loading states

## Error Handling

The component handles various error scenarios:

1. **Validation Errors**: Client-side validation with immediate feedback
2. **Network Errors**: API request failures with retry capability
3. **Server Errors**: Backend validation or processing errors

## Example Implementation

```tsx
export function TaskForm({ onTaskCreated }: TaskFormProps) {
  const [title, setTitle] = useState('');
  const [description, setDescription] = useState('');
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [success, setSuccess] = useState(false);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    
    // Validation logic
    const validationError = validateForm();
    if (validationError) {
      setError(validationError);
      return;
    }

    // API submission
    try {
      setIsSubmitting(true);
      await ApiService.createTask({
        title: title.trim(),
        description: description.trim(),
      });
      
      // Success handling
      setSuccess(true);
      setTitle('');
      setDescription('');
      onTaskCreated?.();
    } catch (err) {
      setError(err.message);
    } finally {
      setIsSubmitting(false);
    }
  };

  // Render form JSX...
}
```