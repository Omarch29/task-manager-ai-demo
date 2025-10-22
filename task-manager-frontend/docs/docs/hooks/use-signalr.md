# useSignalR Hook

The `useSignalR` hook manages SignalR WebSocket connections for real-time communication with the backend.

## Overview

The useSignalR hook provides a robust, production-ready SignalR connection with automatic reconnection, error handling, and connection state management. It abstracts the complexity of WebSocket management and provides a clean interface for real-time features.

## Hook Signature

```typescript
const useSignalR = (events?: SignalREvents): UseSignalRReturn
```

## Parameters

### `events` (optional)
```typescript
interface SignalREvents {
  onTaskAdded?: (task: Task) => void;
}
```

- **Type**: `SignalREvents`
- **Description**: Event handlers for SignalR messages
- **Usage**: Define callbacks for specific SignalR events

## Return Value

```typescript
interface UseSignalRReturn {
  connection: HubConnection | null;
  connectionState: HubConnectionState;
  isConnected: boolean;
  error: string | null;
  reconnect: () => Promise<void>;
}
```

### Properties

#### `connection`
- **Type**: `HubConnection | null`
- **Description**: The active SignalR connection instance
- **Usage**: Use for invoking server methods or registering additional event handlers

#### `connectionState`
- **Type**: `HubConnectionState`
- **Description**: Current connection state (Disconnected, Connecting, Connected, Reconnecting)
- **Usage**: For detailed connection status monitoring

#### `isConnected`
- **Type**: `boolean`
- **Description**: Simplified connection status (true when Connected)
- **Usage**: For conditional rendering and feature availability

#### `error`
- **Type**: `string | null`
- **Description**: Current error message or null if no error
- **Usage**: Display connection errors to users

#### `reconnect`
- **Type**: `() => Promise<void>`
- **Description**: Manual reconnection function
- **Usage**: Allow users to manually retry connection

## Usage Examples

### Basic Usage

```tsx
import { useSignalR } from '@/hooks/useSignalR';

function TaskComponent() {
  const { connection, isConnected, error } = useSignalR();

  if (error) {
    return <div>Connection error: {error}</div>;
  }

  return (
    <div>
      Status: {isConnected ? 'Connected' : 'Disconnected'}
    </div>
  );
}
```

### With Event Handlers

```tsx
import { useSignalR } from '@/hooks/useSignalR';
import { useState } from 'react';

function TaskList() {
  const [tasks, setTasks] = useState<Task[]>([]);

  const { isConnected } = useSignalR({
    onTaskAdded: (newTask) => {
      setTasks(prev => [...prev, newTask]);
    }
  });

  return (
    <div>
      {isConnected && <span>🟢 Live updates active</span>}
      {tasks.map(task => (
        <div key={task.id}>{task.title}</div>
      ))}
    </div>
  );
}
```

### Manual Reconnection

```tsx
function ConnectionManager() {
  const { isConnected, error, reconnect } = useSignalR();

  const handleReconnect = async () => {
    try {
      await reconnect();
    } catch (err) {
      console.error('Reconnection failed:', err);
    }
  };

  if (!isConnected && error) {
    return (
      <div>
        <p>Connection lost: {error}</p>
        <button onClick={handleReconnect}>
          Reconnect
        </button>
      </div>
    );
  }

  return <div>Connected successfully!</div>;
}
```

## Features

### Automatic Reconnection

The hook implements intelligent reconnection logic:

```typescript
// Exponential backoff strategy
const delays = [2000, 4000, 8000, 16000, 30000];
const delay = delays[Math.min(retryCount, delays.length - 1)];
```

- **Initial Delay**: 2 seconds
- **Maximum Delay**: 30 seconds
- **Strategy**: Exponential backoff with maximum attempts
- **Auto-rejoin**: Automatically rejoins task groups after reconnection

### Connection State Management

The hook tracks detailed connection states:

- **Disconnected**: No active connection
- **Connecting**: Attempting to establish connection
- **Connected**: Successfully connected and ready
- **Reconnecting**: Attempting to restore lost connection

### Error Handling

Comprehensive error handling for:

1. **Initial Connection Failures**: Network issues, server unavailable
2. **Connection Drops**: Network interruptions, server restarts
3. **Reconnection Failures**: Persistent connectivity issues
4. **Hub Method Failures**: Server-side errors

### Group Management

Automatic management of SignalR groups:

```typescript
// Automatically joins task group on connection
await connection.invoke('JoinTaskGroup');

// Rejoins after reconnection
connection.onreconnected(() => {
  connection.invoke('JoinTaskGroup');
});
```

## Configuration

### SignalR URL

```typescript
const SIGNALR_URL = 'http://localhost:5000/taskHub';
```

### Reconnection Settings

```typescript
const maxReconnectAttempts = 5;

// Retry delays in milliseconds
const retryDelays = [2000, 4000, 8000, 16000, 30000];
```

## Connection Lifecycle

### 1. Initialization
- Creates HubConnection with automatic reconnect
- Sets up event handlers for connection state changes
- Configures exponential backoff for retries

### 2. Connection Attempt
- Attempts to start the connection
- Joins the task group for receiving updates
- Updates connection state and error status

### 3. Active Connection
- Processes incoming SignalR messages
- Maintains connection health
- Handles server-initiated events

### 4. Connection Loss
- Detects connection drops
- Initiates automatic reconnection
- Provides user feedback about connection status

### 5. Cleanup
- Stops connection on component unmount
- Clears reconnection timers
- Removes event listeners

## Event Handling

### Built-in Events

The hook handles these SignalR events automatically:

- **onclose**: Connection closed (planned or unplanned)
- **onreconnecting**: Attempting to reconnect
- **onreconnected**: Successfully reconnected

### Custom Events

Register custom event handlers through the events parameter:

```typescript
const events = {
  onTaskAdded: (task: Task) => {
    // Handle new task
  },
  // Add more custom events as needed
};

const { connection } = useSignalR(events);
```

## Error Recovery

### Automatic Recovery
- Exponential backoff prevents server overload
- Maximum retry attempts prevent infinite loops
- Connection state feedback keeps users informed

### Manual Recovery
- `reconnect()` function for user-initiated retries
- Resets retry counters on successful connection
- Provides feedback on recovery attempts

## Performance Considerations

### Memory Management
- Proper cleanup of event listeners
- Timeout clearing on unmount
- Connection disposal on component destruction

### Network Efficiency
- Intelligent retry timing
- Group-based message filtering
- Minimal connection overhead

## Debugging

### Console Logging
The hook provides detailed console logging:

```typescript
console.log('SignalR connected successfully');
console.log('SignalR reconnecting:', error);
console.error('Failed to start SignalR connection:', error);
```

### Connection State Monitoring
Use the returned values for debugging:

```typescript
const { connectionState, error, isConnected } = useSignalR();

console.log('State:', connectionState);
console.log('Error:', error);
console.log('Connected:', isConnected);
```

## Integration with Components

### TaskList Integration

```typescript
// In TaskList component
const { connection, isConnected } = useSignalR();

useEffect(() => {
  if (connection && isConnected) {
    const handleTaskAdded = (newTask: Task) => {
      setTasks(prev => {
        const exists = prev.some(task => task.id === newTask.id);
        return exists ? prev : [...prev, newTask];
      });
    };

    connection.on('TaskAdded', handleTaskAdded);
    return () => connection.off('TaskAdded', handleTaskAdded);
  }
}, [connection, isConnected]);
```

## Best Practices

1. **Always check connection state** before invoking server methods
2. **Handle connection errors gracefully** with user-friendly messages
3. **Prevent duplicate event handlers** by properly cleaning up
4. **Use the isConnected boolean** for simple connection checks
5. **Implement fallback behavior** when real-time features are unavailable