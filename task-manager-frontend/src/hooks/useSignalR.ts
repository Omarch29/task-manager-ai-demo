import { useEffect, useState, useCallback, useRef } from 'react';
import { HubConnection, HubConnectionBuilder, HubConnectionState } from '@microsoft/signalr';
import { Task } from '../types/task';

interface UseSignalRReturn {
  connection: HubConnection | null;
  connectionState: HubConnectionState;
  isConnected: boolean;
  error: string | null;
  reconnect: () => Promise<void>;
}

interface SignalREvents {
  onTaskAdded?: (task: Task) => void;
  onTaskCompleted?: (task: Task) => void;
}

const SIGNALR_URL = import.meta.env.VITE_SIGNALR_URL || 'https://localhost:7001/taskHub';

export const useSignalR = (events: SignalREvents = {}): UseSignalRReturn => {
  const [connection, setConnection] = useState<HubConnection | null>(null);
  const [connectionState, setConnectionState] = useState<HubConnectionState>(HubConnectionState.Disconnected);
  const [error, setError] = useState<string | null>(null);
  const reconnectTimeoutRef = useRef<NodeJS.Timeout>();
  const reconnectAttemptsRef = useRef(0);
  const maxReconnectAttempts = 5;

  const createConnection = useCallback(() => {
    const newConnection = new HubConnectionBuilder()
      .withUrl(SIGNALR_URL)
      .withAutomaticReconnect({
        nextRetryDelayInMilliseconds: (retryContext: any) => {
          // Exponential backoff: 2s, 4s, 8s, 16s, 30s
          const delays = [2000, 4000, 8000, 16000, 30000];
          return delays[Math.min(retryContext.previousRetryCount, delays.length - 1)];
        }
      })
      .build();

    // Connection state change handlers
    newConnection.onclose((error?: Error) => {
      console.log('SignalR connection closed:', error);
      setConnectionState(HubConnectionState.Disconnected);
      setError(error?.message || 'Connection closed');
      
      // Attempt manual reconnection if not already reconnecting
      if (reconnectAttemptsRef.current < maxReconnectAttempts) {
        scheduleReconnect(newConnection);
      }
    });

    newConnection.onreconnecting((error?: Error) => {
      console.log('SignalR reconnecting:', error);
      setConnectionState(HubConnectionState.Reconnecting);
      setError('Reconnecting...');
    });

    newConnection.onreconnected((connectionId?: string) => {
      console.log('SignalR reconnected:', connectionId);
      setConnectionState(HubConnectionState.Connected);
      setError(null);
      reconnectAttemptsRef.current = 0;
      
      // Rejoin the task group after reconnection
      newConnection.invoke('JoinTaskGroup').catch((err: any) => {
        console.error('Failed to rejoin task group:', err);
      });
    });

    return newConnection;
  }, []);

  const scheduleReconnect = useCallback((conn: HubConnection) => {
    if (reconnectTimeoutRef.current) {
      clearTimeout(reconnectTimeoutRef.current);
    }

    const delay = Math.min(1000 * Math.pow(2, reconnectAttemptsRef.current), 30000);
    
    reconnectTimeoutRef.current = setTimeout(async () => {
      try {
        reconnectAttemptsRef.current++;
        console.log(`Attempting manual reconnection (${reconnectAttemptsRef.current}/${maxReconnectAttempts})`);
        
        if (conn.state === HubConnectionState.Disconnected) {
          await conn.start();
          await conn.invoke('JoinTaskGroup');
          setConnectionState(HubConnectionState.Connected);
          setError(null);
          reconnectAttemptsRef.current = 0;
        }
      } catch (error) {
        console.error('Manual reconnection failed:', error);
        setError(`Reconnection failed: ${error}`);
        
        if (reconnectAttemptsRef.current < maxReconnectAttempts) {
          scheduleReconnect(conn);
        } else {
          setError('Max reconnection attempts reached. Please refresh the page.');
        }
      }
    }, delay);
  }, []);

  const startConnection = useCallback(async (conn: HubConnection) => {
    try {
      setConnectionState(HubConnectionState.Connecting);
      setError(null);
      
      await conn.start();
      await conn.invoke('JoinTaskGroup');
      
      setConnectionState(HubConnectionState.Connected);
      setError(null);
      reconnectAttemptsRef.current = 0;
      
      console.log('SignalR connected successfully');
    } catch (error) {
      console.error('Failed to start SignalR connection:', error);
      setConnectionState(HubConnectionState.Disconnected);
      setError(`Connection failed: ${error}`);
      
      // Schedule reconnection attempt
      scheduleReconnect(conn);
    }
  }, [scheduleReconnect]);

  const reconnect = useCallback(async () => {
    if (connection) {
      reconnectAttemptsRef.current = 0;
      await startConnection(connection);
    }
  }, [connection, startConnection]);

  useEffect(() => {
    const newConnection = createConnection();
    setConnection(newConnection);

    // Set up event listeners
    if (events.onTaskAdded) {
      newConnection.on('TaskAdded', events.onTaskAdded);
    }
    
    if (events.onTaskCompleted) {
      newConnection.on('TaskCompleted', events.onTaskCompleted);
    }

    // Start the connection
    startConnection(newConnection);

    return () => {
      // Clean up event listeners
      if (events.onTaskAdded) {
        newConnection.off('TaskAdded');
      }
      
      if (events.onTaskCompleted) {
        newConnection.off('TaskCompleted');
      }
      
      // Clean up connection
      if (reconnectTimeoutRef.current) {
        clearTimeout(reconnectTimeoutRef.current);
      }
      
      if (newConnection.state !== HubConnectionState.Disconnected) {
        newConnection.stop().catch((error: any) => {
          console.error('Error stopping SignalR connection:', error);
        });
      }
    };
  }, [createConnection, startConnection, events.onTaskAdded, events.onTaskCompleted]);

  const isConnected = connectionState === HubConnectionState.Connected;

  return {
    connection,
    connectionState,
    isConnected,
    error,
    reconnect,
  };
};