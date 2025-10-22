# TaskSummary Component

The `TaskSummary` component provides AI-powered summarization of all tasks with error handling and fallback mechanisms.

## Overview

The TaskSummary component integrates with the AI summarization service to generate intelligent summaries of all tasks in the system. It provides a user-friendly interface with loading states, error handling, and fallback logic when the AI service is unavailable.

## Props

```typescript
interface TaskSummaryProps {
  className?: string;
}
```

### `className` (optional)
- **Type**: `string`
- **Description**: Additional CSS classes to apply to the component container
- **Usage**: For custom styling or layout adjustments

## Features

- **AI Integration**: Connects to backend AI summarization service
- **Loading States**: Visual feedback during summary generation
- **Error Handling**: Graceful handling of AI service failures
- **Fallback Logic**: Alternative messaging when AI is unavailable
- **Clear Functionality**: Option to clear generated summaries
- **Responsive Design**: Adapts to different screen sizes

## Usage Example

```tsx
import { TaskSummary } from '@/components/TaskSummary';

function App() {
  return (
    <div className="container mx-auto p-4">
      <TaskSummary className="mb-6" />
    </div>
  );
}
```

## States

### Initial State
When no summary has been generated:
- Shows descriptive text about AI summarization
- Displays "Generate AI Summary" button
- Provides usage instructions

### Loading State
When `isLoading` is true:
- Shows animated spinner
- Displays "AI is analyzing your tasks..." message
- Disables all interactive elements

### Success State
When summary is successfully generated:
- Displays AI-generated summary in blue alert box
- Shows "Clear" and "Generate AI Summary" buttons
- Formats summary text with proper line breaks

### Error State
When AI service fails:
- Displays error message in red alert box
- Shows "Try Again" button for retry
- May show fallback summary if appropriate

## AI Integration

The component uses the API service to request summaries:

```typescript
const generateSummary = async () => {
  setIsLoading(true);
  setError(null);
  setSummary(null);

  try {
    const generatedSummary = await ApiService.getSummary();
    setSummary(generatedSummary);
  } catch (err) {
    const errorMessage = err.message;
    setError(errorMessage);
    
    // Fallback logic for AI service failures
    if (errorMessage.includes('AI') || errorMessage.includes('service')) {
      setSummary('AI summarization service is currently unavailable...');
    }
  } finally {
    setIsLoading(false);
  }
};
```

## Button Actions

### Generate Summary Button
- **Primary Action**: Triggers AI summary generation
- **Loading State**: Shows "Generating..." text when active
- **Disabled**: During loading or when already generating

### Clear Button
- **Secondary Action**: Clears current summary and error states
- **Visibility**: Only shown when summary exists
- **Styling**: Outline variant for secondary importance

## Error Handling

The component handles multiple error scenarios:

1. **Network Errors**: Connection failures to the backend
2. **AI Service Errors**: When the AI service is unavailable
3. **Timeout Errors**: When requests take too long
4. **Invalid Response**: When AI returns unexpected data

### Error Display

```tsx
{error && !summary && (
  <div className="bg-red-50 border border-red-200 rounded-md p-4">
    <div className="flex items-start">
      <div className="flex-shrink-0">
        <svg className="h-5 w-5 text-red-400" viewBox="0 0 20 20">
          {/* Error icon */}
        </svg>
      </div>
      <div className="ml-3">
        <h3 className="text-sm font-medium text-red-800">
          Summary Generation Failed
        </h3>
        <p className="mt-1 text-sm text-red-700">{error}</p>
        <Button onClick={generateSummary} className="mt-3">
          Try Again
        </Button>
      </div>
    </div>
  </div>
)}
```

## Summary Display

When a summary is successfully generated:

```tsx
{summary && (
  <div className="bg-blue-50 border border-blue-200 rounded-md p-4">
    <div className="flex items-start">
      <div className="flex-shrink-0">
        <svg className="h-5 w-5 text-blue-400" viewBox="0 0 20 20">
          {/* Info icon */}
        </svg>
      </div>
      <div className="ml-3 flex-1">
        <h3 className="text-sm font-medium text-blue-800">
          AI Summary
        </h3>
        <div className="mt-2 text-sm text-blue-700">
          <p className="leading-relaxed whitespace-pre-wrap">
            {summary}
          </p>
        </div>
      </div>
    </div>
  </div>
)}
```

## Styling

The component uses ShadCN UI components:

- `Card`: Main container with header and content
- `CardHeader`: Title and action buttons
- `CardContent`: Summary display and loading states
- `Button`: Primary and secondary actions
- Custom alert boxes for success and error states

## Accessibility

- Semantic HTML structure with proper headings
- Screen reader friendly status messages
- Keyboard navigation for all interactive elements
- High contrast colors for error and success states
- Descriptive button labels and ARIA attributes

## Loading Animation

The loading state includes:
- Spinning animation using CSS transforms
- Descriptive text for screen readers
- Proper centering and spacing
- Consistent with other loading states in the app

## API Service Integration

The component relies on the `ApiService.getSummary()` method:

```typescript
// In ApiService
static async getSummary(): Promise<string> {
  try {
    const response = await apiClient.post<SummaryResponse>('/tasks/summarize');
    return response.data.summary;
  } catch (error) {
    throw new Error('Failed to generate summary');
  }
}
```

## Fallback Mechanisms

When the AI service is unavailable:
1. Error message explains the situation
2. Fallback summary may be provided
3. User can retry when service is restored
4. No data loss or application crashes

## Performance Considerations

- Debounced API calls to prevent spam
- Proper cleanup of async operations
- Efficient re-rendering with state management
- Memory leak prevention with component unmounting

## Integration Examples

### With Task Management Flow

```tsx
function TaskManager() {
  return (
    <div className="space-y-6">
      <TaskForm onTaskCreated={() => {/* refresh logic */}} />
      <TaskList />
      <TaskSummary className="mt-8" />
    </div>
  );
}
```

### Custom Styling

```tsx
<TaskSummary className="max-w-2xl mx-auto shadow-lg" />
```