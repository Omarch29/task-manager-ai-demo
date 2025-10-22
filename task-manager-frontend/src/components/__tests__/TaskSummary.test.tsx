import { render, screen, fireEvent, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { vi } from 'vitest'
import { TaskSummary } from '../TaskSummary'

// Mock the API
vi.mock('../../services/api', () => ({
  summarizeTasks: vi.fn()
}))

describe('TaskSummary', () => {
  beforeEach(() => {
    vi.clearAllMocks()
  })

  it('renders generate summary button', () => {
    render(<TaskSummary />)
    
    expect(screen.getByRole('button', { name: /generate ai summary/i })).toBeInTheDocument()
  })

  it('shows loading state when generating summary', async () => {
    const { summarizeTasks } = require('../../services/api')
    summarizeTasks.mockImplementation(() => new Promise(() => {})) // Never resolves

    const user = userEvent.setup()
    render(<TaskSummary />)
    
    const button = screen.getByRole('button', { name: /generate ai summary/i })
    await user.click(button)
    
    expect(screen.getByText(/generating summary/i)).toBeInTheDocument()
    expect(button).toBeDisabled()
  })

  it('displays summary when generation succeeds', async () => {
    const { summarizeTasks } = require('../../services/api')
    const mockSummary = 'You have 3 tasks. Most recent task is about testing.'
    summarizeTasks.mockResolvedValue({ summary: mockSummary })

    const user = userEvent.setup()
    render(<TaskSummary />)
    
    const button = screen.getByRole('button', { name: /generate ai summary/i })
    await user.click(button)
    
    await waitFor(() => {
      expect(screen.getByText(mockSummary)).toBeInTheDocument()
    })
  })

  it('shows error message when generation fails', async () => {
    const { summarizeTasks } = require('../../services/api')
    summarizeTasks.mockRejectedValue(new Error('API Error'))

    const user = userEvent.setup()
    render(<TaskSummary />)
    
    const button = screen.getByRole('button', { name: /generate ai summary/i })
    await user.click(button)
    
    await waitFor(() => {
      expect(screen.getByText(/failed to generate summary/i)).toBeInTheDocument()
    })
  })

  it('allows retrying after error', async () => {
    const { summarizeTasks } = require('../../services/api')
    summarizeTasks.mockRejectedValueOnce(new Error('API Error'))
    summarizeTasks.mockResolvedValueOnce({ summary: 'Success on retry' })

    const user = userEvent.setup()
    render(<TaskSummary />)
    
    const button = screen.getByRole('button', { name: /generate ai summary/i })
    
    // First attempt fails
    await user.click(button)
    await waitFor(() => {
      expect(screen.getByText(/failed to generate summary/i)).toBeInTheDocument()
    })
    
    // Second attempt succeeds
    await user.click(button)
    await waitFor(() => {
      expect(screen.getByText('Success on retry')).toBeInTheDocument()
    })
  })

  it('clears previous summary when generating new one', async () => {
    const { summarizeTasks } = require('../../services/api')
    summarizeTasks.mockResolvedValueOnce({ summary: 'First summary' })
    summarizeTasks.mockImplementation(() => new Promise(() => {})) // Second call never resolves

    const user = userEvent.setup()
    render(<TaskSummary />)
    
    const button = screen.getByRole('button', { name: /generate ai summary/i })
    
    // Generate first summary
    await user.click(button)
    await waitFor(() => {
      expect(screen.getByText('First summary')).toBeInTheDocument()
    })
    
    // Start generating second summary
    await user.click(button)
    
    // First summary should be cleared and loading should show
    expect(screen.queryByText('First summary')).not.toBeInTheDocument()
    expect(screen.getByText(/generating summary/i)).toBeInTheDocument()
  })
})