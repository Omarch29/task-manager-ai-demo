import { render, screen, fireEvent, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { vi } from 'vitest'
import { TaskForm } from '../TaskForm'

// Mock the API
vi.mock('../../services/api', () => ({
  createTask: vi.fn()
}))

describe('TaskForm', () => {
  const mockOnTaskCreated = vi.fn()

  beforeEach(() => {
    vi.clearAllMocks()
  })

  it('renders form fields correctly', () => {
    render(<TaskForm onTaskCreated={mockOnTaskCreated} />)
    
    expect(screen.getByLabelText(/title/i)).toBeInTheDocument()
    expect(screen.getByLabelText(/description/i)).toBeInTheDocument()
    expect(screen.getByRole('button', { name: /create task/i })).toBeInTheDocument()
  })

  it('shows validation errors for empty fields', async () => {
    const user = userEvent.setup()
    render(<TaskForm onTaskCreated={mockOnTaskCreated} />)
    
    const submitButton = screen.getByRole('button', { name: /create task/i })
    await user.click(submitButton)
    
    await waitFor(() => {
      expect(screen.getByText(/title is required/i)).toBeInTheDocument()
      expect(screen.getByText(/description is required/i)).toBeInTheDocument()
    })
  })

  it('submits form with valid data', async () => {
    const { createTask } = await import('../../services/api')
    vi.mocked(createTask).mockResolvedValue({
      id: 1,
      title: 'Test Task',
      description: 'Test Description',
      createdAt: new Date().toISOString(),
      isCompleted: false,
      completedAt: undefined
    })

    const user = userEvent.setup()
    render(<TaskForm onTaskCreated={mockOnTaskCreated} />)
    
    const titleInput = screen.getByLabelText(/title/i)
    const descriptionInput = screen.getByLabelText(/description/i)
    const submitButton = screen.getByRole('button', { name: /create task/i })
    
    await user.type(titleInput, 'Test Task')
    await user.type(descriptionInput, 'Test Description')
    await user.click(submitButton)
    
    await waitFor(() => {
      expect(createTask).toHaveBeenCalledWith({
        title: 'Test Task',
        description: 'Test Description'
      })
      expect(mockOnTaskCreated).toHaveBeenCalled()
    })
  })

  it('shows loading state during submission', async () => {
    const { createTask } = await import('../../services/api')
    vi.mocked(createTask).mockImplementation(() => new Promise(resolve => setTimeout(resolve, 100)))

    const user = userEvent.setup()
    render(<TaskForm onTaskCreated={mockOnTaskCreated} />)
    
    const titleInput = screen.getByLabelText(/title/i)
    const descriptionInput = screen.getByLabelText(/description/i)
    const submitButton = screen.getByRole('button', { name: /create task/i })
    
    await user.type(titleInput, 'Test Task')
    await user.type(descriptionInput, 'Test Description')
    await user.click(submitButton)
    
    expect(screen.getByText(/creating/i)).toBeInTheDocument()
    expect(submitButton).toBeDisabled()
  })

  it('clears form after successful submission', async () => {
    const { createTask } = await import('../../services/api')
    vi.mocked(createTask).mockResolvedValue({
      id: 1,
      title: 'Test Task',
      description: 'Test Description',
      createdAt: new Date().toISOString(),
      isCompleted: false,
      completedAt: undefined
    })

    const user = userEvent.setup()
    render(<TaskForm onTaskCreated={mockOnTaskCreated} />)
    
    const titleInput = screen.getByLabelText(/title/i) as HTMLInputElement
    const descriptionInput = screen.getByLabelText(/description/i) as HTMLTextAreaElement
    const submitButton = screen.getByRole('button', { name: /create task/i })
    
    await user.type(titleInput, 'Test Task')
    await user.type(descriptionInput, 'Test Description')
    await user.click(submitButton)
    
    await waitFor(() => {
      expect(titleInput.value).toBe('')
      expect(descriptionInput.value).toBe('')
    })
  })
})