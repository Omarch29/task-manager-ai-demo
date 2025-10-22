import { render, screen, waitFor } from '@testing-library/react'
import { vi } from 'vitest'
import { TaskList } from '../TaskList'
import { ApiService } from '../../services/api'
import { useSignalR } from '../../hooks/useSignalR'

// Mock the API and SignalR hook
vi.mock('../../services/api', () => ({
  ApiService: {
    getAllTasks: vi.fn()
  }
}))

vi.mock('../../hooks/useSignalR', () => ({
  useSignalR: vi.fn()
}))

vi.mock('../TaskCompletionButton', () => ({
  TaskCompletionButton: ({ task, onTaskCompleted }: any) => (
    <button 
      data-testid={`complete-task-${task.id}`}
      onClick={() => onTaskCompleted?.({ ...task, isCompleted: true, completedAt: new Date().toISOString() })}
    >
      Complete Task
    </button>
  )
}))

const mockApiService = vi.mocked(ApiService)
const mockUseSignalR = vi.mocked(useSignalR)

const mockPendingTasks = [
  {
    id: 1,
    title: 'Task 1',
    description: 'Description 1',
    createdAt: '2023-01-01T00:00:00Z',
    isCompleted: false,
    completedAt: undefined
  },
  {
    id: 2,
    title: 'Task 2',
    description: 'Description 2',
    createdAt: '2023-01-02T00:00:00Z',
    isCompleted: false,
    completedAt: undefined
  }
]

const mockCompletedTasks = [
  {
    id: 3,
    title: 'Completed Task 1',
    description: 'Completed Description 1',
    createdAt: '2023-01-01T00:00:00Z',
    isCompleted: true,
    completedAt: '2023-01-01T12:00:00Z'
  }
]

const mockAllTasks = [...mockPendingTasks, ...mockCompletedTasks]

describe('TaskList', () => {
  beforeEach(() => {
    vi.clearAllMocks()
  })

  it('renders loading state initially', () => {
    mockApiService.getAllTasks.mockImplementation(() => new Promise(() => {})) // Never resolves
    mockUseSignalR.mockReturnValue({
      connection: null,
      connectionState: 0,
      isConnected: false,
      error: null,
      reconnect: vi.fn()
    })

    render(<TaskList refreshTrigger={0} />)
    
    expect(screen.getByText(/loading tasks/i)).toBeInTheDocument()
  })

  it('renders pending tasks when loaded', async () => {
    mockApiService.getAllTasks.mockResolvedValue(mockAllTasks)
    mockUseSignalR.mockReturnValue({
      connection: null,
      connectionState: 0,
      isConnected: false,
      error: null,
      reconnect: vi.fn()
    })

    render(<TaskList refreshTrigger={0} />)
    
    await waitFor(() => {
      expect(screen.getByText('Task 1')).toBeInTheDocument()
      expect(screen.getByText('Description 1')).toBeInTheDocument()
      expect(screen.getByText('Task 2')).toBeInTheDocument()
      expect(screen.getByText('Description 2')).toBeInTheDocument()
      // Should not show completed tasks by default
      expect(screen.queryByText('Completed Task 1')).not.toBeInTheDocument()
    })
  })

  it('renders empty state when no pending tasks', async () => {
    mockApiService.getAllTasks.mockResolvedValue([])
    mockUseSignalR.mockReturnValue({
      connection: null,
      connectionState: 0,
      isConnected: false,
      error: null,
      reconnect: vi.fn()
    })

    render(<TaskList refreshTrigger={0} />)
    
    await waitFor(() => {
      expect(screen.getByText(/no pending tasks/i)).toBeInTheDocument()
    })
  })

  it('shows error state when API fails', async () => {
    mockApiService.getAllTasks.mockRejectedValue(new Error('API Error'))
    mockUseSignalR.mockReturnValue({
      connection: null,
      connectionState: 0,
      isConnected: false,
      error: null,
      reconnect: vi.fn()
    })

    render(<TaskList refreshTrigger={0} />)
    
    await waitFor(() => {
      expect(screen.getByText(/API Error/i)).toBeInTheDocument()
    })
  })

  it('refetches tasks when refreshTrigger changes', async () => {
    mockApiService.getAllTasks.mockResolvedValue(mockPendingTasks)
    mockUseSignalR.mockReturnValue({
      connection: null,
      connectionState: 0,
      isConnected: false,
      error: null,
      reconnect: vi.fn()
    })

    const { rerender } = render(<TaskList refreshTrigger={0} />)
    
    await waitFor(() => {
      expect(mockApiService.getAllTasks).toHaveBeenCalledTimes(1)
    })

    rerender(<TaskList refreshTrigger={1} />)
    
    await waitFor(() => {
      expect(mockApiService.getAllTasks).toHaveBeenCalledTimes(2)
    })
  })

  it('shows SignalR connection status', async () => {
    mockApiService.getAllTasks.mockResolvedValue(mockPendingTasks)
    mockUseSignalR.mockReturnValue({
      connection: {
        on: vi.fn(),
        off: vi.fn(),
        invoke: vi.fn().mockResolvedValue(undefined)
      } as any,
      connectionState: 1,
      isConnected: true,
      error: null,
      reconnect: vi.fn()
    })

    render(<TaskList refreshTrigger={0} />)
    
    await waitFor(() => {
      expect(screen.getByText(/live updates active/i)).toBeInTheDocument()
    })
  })

  it('shows completion buttons for pending tasks', async () => {
    mockApiService.getAllTasks.mockResolvedValue(mockAllTasks)
    mockUseSignalR.mockReturnValue({
      connection: null,
      connectionState: 0,
      isConnected: false,
      error: null,
      reconnect: vi.fn()
    })

    render(<TaskList refreshTrigger={0} />)
    
    await waitFor(() => {
      expect(screen.getByTestId('complete-task-1')).toBeInTheDocument()
      expect(screen.getByTestId('complete-task-2')).toBeInTheDocument()
    })
  })

  it('toggles between pending and completed tasks', async () => {
    mockApiService.getAllTasks.mockResolvedValue(mockAllTasks)
    mockUseSignalR.mockReturnValue({
      connection: null,
      connectionState: 0,
      isConnected: false,
      error: null,
      reconnect: vi.fn()
    })

    render(<TaskList refreshTrigger={0} />)
    
    // Initially shows pending tasks
    await waitFor(() => {
      expect(screen.getByText('Task 1')).toBeInTheDocument()
      expect(screen.queryByText('Completed Task 1')).not.toBeInTheDocument()
    })

    // Click toggle button
    const toggleButton = screen.getByText('Show Completed')
    toggleButton.click()

    // Now shows completed tasks
    await waitFor(() => {
      expect(screen.getByText('Completed Task 1')).toBeInTheDocument()
      expect(screen.queryByText('Task 1')).not.toBeInTheDocument()
    })
  })

  it('shows completed tasks with proper styling', async () => {
    mockApiService.getAllTasks.mockResolvedValue(mockAllTasks)
    mockUseSignalR.mockReturnValue({
      connection: null,
      connectionState: 0,
      isConnected: false,
      error: null,
      reconnect: vi.fn()
    })

    render(<TaskList refreshTrigger={0} showCompleted={true} />)
    
    await waitFor(() => {
      expect(screen.getByText('Completed Task 1')).toBeInTheDocument()
      expect(screen.getByText('Completed')).toBeInTheDocument()
    })
  })
})