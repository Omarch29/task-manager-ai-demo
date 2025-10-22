import { renderHook, waitFor } from '@testing-library/react'
import { vi } from 'vitest'
import { useSignalR } from '../useSignalR'

// Mock SignalR
const mockConnection = {
  start: vi.fn(),
  stop: vi.fn().mockResolvedValue(undefined),
  invoke: vi.fn(),
  on: vi.fn(),
  off: vi.fn(),
  onclose: vi.fn(),
  onreconnecting: vi.fn(),
  onreconnected: vi.fn(),
  state: 'Disconnected'
}

vi.mock('@microsoft/signalr', () => ({
  HubConnectionBuilder: vi.fn(() => ({
    withUrl: vi.fn().mockReturnThis(),
    withAutomaticReconnect: vi.fn().mockReturnThis(),
    build: vi.fn(() => mockConnection)
  })),
  HubConnectionState: {
    Connected: 'Connected',
    Disconnected: 'Disconnected',
    Connecting: 'Connecting',
    Reconnecting: 'Reconnecting'
  }
}))

describe('useSignalR', () => {
  beforeEach(() => {
    vi.clearAllMocks()
    mockConnection.state = 'Disconnected'
  })

  it('creates connection on mount', () => {
    const { result } = renderHook(() => useSignalR())
    
    // Verify that the hook returns the expected structure
    expect(result.current).toHaveProperty('connection')
    expect(result.current).toHaveProperty('isConnected')
  })

  it('starts connection on mount', async () => {
    mockConnection.start.mockResolvedValue(undefined)
    
    renderHook(() => useSignalR())
    
    await waitFor(() => {
      expect(mockConnection.start).toHaveBeenCalled()
    })
  })

  it('returns connection and connected state', async () => {
    mockConnection.start.mockResolvedValue(undefined)
    mockConnection.state = 'Connected'
    
    const { result } = renderHook(() => useSignalR())
    
    await waitFor(() => {
      expect(result.current.connection).toBe(mockConnection)
      expect(result.current.isConnected).toBe(true)
    })
  })

  it('handles connection errors gracefully', async () => {
    mockConnection.start.mockRejectedValue(new Error('Connection failed'))
    
    const consoleSpy = vi.spyOn(console, 'error').mockImplementation(() => {})
    
    const { result } = renderHook(() => useSignalR())
    
    await waitFor(() => {
      expect(result.current.isConnected).toBe(false)
      expect(consoleSpy).toHaveBeenCalledWith('Failed to start SignalR connection:', expect.any(Error))
    })
    
    consoleSpy.mockRestore()
  })

  it('stops connection on unmount', async () => {
    mockConnection.start.mockResolvedValue(undefined)
    mockConnection.state = 'Connected'
    
    const { unmount } = renderHook(() => useSignalR())
    
    await waitFor(() => {
      expect(mockConnection.start).toHaveBeenCalled()
    })
    
    unmount()
    
    expect(mockConnection.stop).toHaveBeenCalled()
  })

  it('sets up event listeners', async () => {
    mockConnection.start.mockResolvedValue(undefined)
    const onTaskAdded = vi.fn()
    
    renderHook(() => useSignalR({ onTaskAdded }))
    
    await waitFor(() => {
      expect(mockConnection.on).toHaveBeenCalledWith('TaskAdded', onTaskAdded)
    })
  })

  it('sets up TaskCompleted event listener when provided', async () => {
    mockConnection.start.mockResolvedValue(undefined)
    const onTaskCompleted = vi.fn()
    
    renderHook(() => useSignalR({ onTaskCompleted }))
    
    await waitFor(() => {
      expect(mockConnection.on).toHaveBeenCalledWith('TaskCompleted', onTaskCompleted)
    })
  })

  it('cleans up event listeners on unmount', async () => {
    mockConnection.start.mockResolvedValue(undefined)
    mockConnection.state = 'Connected'
    const onTaskAdded = vi.fn()
    
    const { unmount } = renderHook(() => useSignalR({ onTaskAdded }))
    
    await waitFor(() => {
      expect(mockConnection.start).toHaveBeenCalled()
    })
    
    unmount()
    
    expect(mockConnection.off).toHaveBeenCalledWith('TaskAdded')
  })

  it('cleans up TaskCompleted event listener on unmount when provided', async () => {
    mockConnection.start.mockResolvedValue(undefined)
    mockConnection.state = 'Connected'
    const onTaskCompleted = vi.fn()
    
    const { unmount } = renderHook(() => useSignalR({ onTaskCompleted }))
    
    await waitFor(() => {
      expect(mockConnection.start).toHaveBeenCalled()
    })
    
    unmount()
    
    expect(mockConnection.off).toHaveBeenCalledWith('TaskCompleted')
  })
})