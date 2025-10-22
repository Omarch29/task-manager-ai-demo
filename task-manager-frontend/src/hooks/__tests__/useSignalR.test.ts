import { renderHook, waitFor } from '@testing-library/react'
import { vi } from 'vitest'
import { useSignalR } from '../useSignalR'

// Mock SignalR
const mockConnection = {
  start: vi.fn(),
  stop: vi.fn(),
  invoke: vi.fn(),
  on: vi.fn(),
  off: vi.fn(),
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
    Connecting: 'Connecting'
  }
}))

describe('useSignalR', () => {
  beforeEach(() => {
    vi.clearAllMocks()
    mockConnection.state = 'Disconnected'
  })

  it('creates connection on mount', () => {
    renderHook(() => useSignalR())
    
    const { HubConnectionBuilder } = require('@microsoft/signalr')
    expect(HubConnectionBuilder).toHaveBeenCalled()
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
      expect(consoleSpy).toHaveBeenCalledWith('SignalR connection error:', expect.any(Error))
    })
    
    consoleSpy.mockRestore()
  })

  it('stops connection on unmount', async () => {
    mockConnection.start.mockResolvedValue(undefined)
    mockConnection.stop.mockResolvedValue(undefined)
    
    const { unmount } = renderHook(() => useSignalR())
    
    await waitFor(() => {
      expect(mockConnection.start).toHaveBeenCalled()
    })
    
    unmount()
    
    expect(mockConnection.stop).toHaveBeenCalled()
  })

  it('sets up event listeners', async () => {
    mockConnection.start.mockResolvedValue(undefined)
    
    renderHook(() => useSignalR())
    
    await waitFor(() => {
      expect(mockConnection.on).toHaveBeenCalledWith('TaskAdded', expect.any(Function))
    })
  })

  it('cleans up event listeners on unmount', async () => {
    mockConnection.start.mockResolvedValue(undefined)
    mockConnection.stop.mockResolvedValue(undefined)
    
    const { unmount } = renderHook(() => useSignalR())
    
    await waitFor(() => {
      expect(mockConnection.start).toHaveBeenCalled()
    })
    
    unmount()
    
    expect(mockConnection.off).toHaveBeenCalledWith('TaskAdded')
  })
})