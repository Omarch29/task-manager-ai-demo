import { render, screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { vi } from 'vitest'
import { TaskCompletionButton } from '../TaskCompletionButton'
import { Task } from '../../types/task'

// Mock the API
vi.mock('../../services/api', () => ({
  ApiService: {
    completeTask: vi.fn()
  }
}))

describe('TaskCompletionButton', () => {
  const mockTask: Task = {
    id: 1,
    title: 'Test Task',
    description: 'Test Description',
    createdAt: '2023-01-01T00:00:00Z',
    isCompleted: false
  }

  const mockCompletedTask: Task = {
    ...mockTask,
    isCompleted: true,
    completedAt: '2023-01-01T01:00:00Z'
  }

  const mockOnTaskCompleted = vi.fn()
  const mockOnError = vi.fn()

  beforeEach(() => {
    vi.clearAllMocks()
  })

  it('renders complete button for incomplete task', () => {
    render(<TaskCompletionButton task={mockTask} />)
    
    expect(screen.getByRole('button', { name: /complete/i })).toBeInTheDocument()
    expect(screen.getByText('Complete')).toBeInTheDocument()
  })

  it('renders completed status for completed task', () => {
    render(<TaskCompletionButton task={mockCompletedTask} />)
    
    expect(screen.queryByRole('button')).not.toBeInTheDocument()
    expect(screen.getByText('Completed')).toBeInTheDocument()
  })

  it('shows loading state during completion', async () => {
    const { ApiService } = await import('../../services/api')
    vi.mocked(ApiService.completeTask).mockImplementation(() => 
      new Promise(resolve => setTimeout(() => resolve(mockCompletedTask), 100))
    )

    const user = userEvent.setup()
    render(<TaskCompletionButton task={mockTask} />)
    
    const completeButton = screen.getByRole('button', { name: /complete/i })
    await user.click(completeButton)
    
    expect(screen.getByText('Completing...')).toBeInTheDocument()
    expect(completeButton).toBeDisabled()
  })

  it('calls onTaskCompleted when task is completed successfully', async () => {
    const { ApiService } = await import('../../services/api')
    vi.mocked(ApiService.completeTask).mockResolvedValue(mockCompletedTask)

    const user = userEvent.setup()
    render(
      <TaskCompletionButton 
        task={mockTask} 
        onTaskCompleted={mockOnTaskCompleted}
      />
    )
    
    const completeButton = screen.getByRole('button', { name: /complete/i })
    await user.click(completeButton)
    
    await waitFor(() => {
      expect(ApiService.completeTask).toHaveBeenCalledWith(mockTask.id)
      expect(mockOnTaskCompleted).toHaveBeenCalledWith(mockCompletedTask)
    })
  })

  it('shows error message when completion fails', async () => {
    const { ApiService } = await import('../../services/api')
    const errorMessage = 'Task not found'
    vi.mocked(ApiService.completeTask).mockRejectedValue(new Error(errorMessage))

    const user = userEvent.setup()
    render(
      <TaskCompletionButton 
        task={mockTask} 
        onError={mockOnError}
      />
    )
    
    const completeButton = screen.getByRole('button', { name: /complete/i })
    await user.click(completeButton)
    
    await waitFor(() => {
      expect(screen.getByText(errorMessage)).toBeInTheDocument()
      expect(mockOnError).toHaveBeenCalledWith(errorMessage)
    })
  })

  it('prevents multiple completion attempts', async () => {
    const { ApiService } = await import('../../services/api')
    vi.mocked(ApiService.completeTask).mockImplementation(() => 
      new Promise(resolve => setTimeout(() => resolve(mockCompletedTask), 100))
    )

    const user = userEvent.setup()
    render(<TaskCompletionButton task={mockTask} />)
    
    const completeButton = screen.getByRole('button', { name: /complete/i })
    
    // Click multiple times rapidly
    await user.click(completeButton)
    await user.click(completeButton)
    await user.click(completeButton)
    
    // Should only be called once
    expect(ApiService.completeTask).toHaveBeenCalledTimes(1)
  })
})