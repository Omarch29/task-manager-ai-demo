import { render, screen, waitFor } from '@testing-library/react'
import { vi } from 'vitest'
import { TaskList } from '../TaskList'

// Mock the API and SignalR hook
vi.mock('../../services/api', () => ({
  getTasks: vi.fn()
}))

vi.mock('../../hooks/useSignalR', () => ({
  useSignalR: vi.fn()
}))

const mockTasks = [
  {
    id: 1,
    title: 'Task 1',
    description: 'Description 1',
    createdAt: '2023-01-01T00:00:00Z'
  },
  {
    id: 2,
    title: 'Task 2',
    description: 'Description 2',
    createdAt: '2023-01-02T00:00:00Z'
  }
]

describe('TaskList', () => {
  beforeEach(() => {
    vi.clearAllMocks()
  })

  it('renders loading state initially', () => {
    const { getTasks } = require('../../services/api')
    const { useSignalR } = require('../../hooks/useSignalR')
    
    getTasks.mockImplementation(() => new Promise(() => {})) // Never resolves
    useSignalR.mockReturnValue({
      connection: null,
      isConnected: false
    })

    render(<TaskList refreshTrigger={0} />)
    
    expect(screen.getByText(/loading tasks/i)).toBeInTheDocument()
  })

  it('renders tasks when loaded', async () => {
    const { getTasks } = require('../../services/api')
    const { useSignalR } = require('../../hooks/useSignalR')
    
    getTasks.mockResolvedValue(mockTasks)
    useSignalR.mockReturnValue({
      connection: null,
      isConnected: false
    })

    render(<TaskList refreshTrigger={0} />)
    
    await waitFor(() => {
      expect(screen.getByText('Task 1')).toBeInTheDocument()
      expect(screen.getByText('Description 1')).toBeInTheDocument()
      expect(screen.getByText('Task 2')).toBeInTheDocument()
      expect(screen.getByText('Description 2')).toBeInTheDocument()
    })
  })

  it('renders empty state when no tasks', async () => {
    const { getTasks } = require('../../services/api')
    const { useSignalR } = require('../../hooks/useSignalR')
    
    getTasks.mockResolvedValue([])
    useSignalR.mockReturnValue({
      connection: null,
      isConnected: false
    })

    render(<TaskList refreshTrigger={0} />)
    
    await waitFor(() => {
      expect(screen.getByText(/no tasks yet/i)).toBeInTheDocument()
    })
  })

  it('shows error state when API fails', async () => {
    const { getTasks } = require('../../services/api')
    const { useSignalR } = require('../../hooks/useSignalR')
    
    getTasks.mockRejectedValue(new Error('API Error'))
    useSignalR.mockReturnValue({
      connection: null,
      isConnected: false
    })

    render(<TaskList refreshTrigger={0} />)
    
    await waitFor(() => {
      expect(screen.getByText(/error loading tasks/i)).toBeInTheDocument()
    })
  })

  it('refetches tasks when refreshTrigger changes', async () => {
    const { getTasks } = require('../../services/api')
    const { useSignalR } = require('../../hooks/useSignalR')
    
    getTasks.mockResolvedValue(mockTasks)
    useSignalR.mockReturnValue({
      connection: null,
      isConnected: false
    })

    const { rerender } = render(<TaskList refreshTrigger={0} />)
    
    await waitFor(() => {
      expect(getTasks).toHaveBeenCalledTimes(1)
    })

    rerender(<TaskList refreshTrigger={1} />)
    
    await waitFor(() => {
      expect(getTasks).toHaveBeenCalledTimes(2)
    })
  })

  it('shows SignalR connection status', async () => {
    const { getTasks } = require('../../services/api')
    const { useSignalR } = require('../../hooks/useSignalR')
    
    getTasks.mockResolvedValue(mockTasks)
    useSignalR.mockReturnValue({
      connection: {},
      isConnected: true
    })

    render(<TaskList refreshTrigger={0} />)
    
    await waitFor(() => {
      expect(screen.getByText(/real-time updates: connected/i)).toBeInTheDocument()
    })
  })
})