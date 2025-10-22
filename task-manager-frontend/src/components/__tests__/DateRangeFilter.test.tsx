import { render, screen, fireEvent, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { DateRangeFilter } from '../DateRangeFilter';

describe('DateRangeFilter', () => {
  const mockOnFilterChange = vi.fn();
  const mockOnApplyFilter = vi.fn();
  const mockOnClearFilter = vi.fn();

  beforeEach(() => {
    vi.clearAllMocks();
  });

  it('renders with default title', () => {
    render(
      <DateRangeFilter
        onFilterChange={mockOnFilterChange}
        onApplyFilter={mockOnApplyFilter}
        onClearFilter={mockOnClearFilter}
      />
    );

    expect(screen.getByText('Date Filter')).toBeInTheDocument();
    expect(screen.getByLabelText('From Date')).toBeInTheDocument();
    expect(screen.getByLabelText('To Date')).toBeInTheDocument();
  });

  it('renders with custom title', () => {
    render(
      <DateRangeFilter
        title="Custom Filter Title"
        onFilterChange={mockOnFilterChange}
        onApplyFilter={mockOnApplyFilter}
        onClearFilter={mockOnClearFilter}
      />
    );

    expect(screen.getByText('Custom Filter Title')).toBeInTheDocument();
  });

  it('calls onFilterChange when dates are changed', async () => {
    const user = userEvent.setup();
    
    render(
      <DateRangeFilter
        onFilterChange={mockOnFilterChange}
        onApplyFilter={mockOnApplyFilter}
        onClearFilter={mockOnClearFilter}
      />
    );

    const fromDateInput = screen.getByLabelText('From Date');
    const toDateInput = screen.getByLabelText('To Date');

    await user.type(fromDateInput, '2023-01-01');
    expect(mockOnFilterChange).toHaveBeenCalledWith('2023-01-01', undefined);

    await user.type(toDateInput, '2023-01-31');
    expect(mockOnFilterChange).toHaveBeenCalledWith('2023-01-01', '2023-01-31');
  });

  it('shows Apply Filter button when dates are provided', async () => {
    const user = userEvent.setup();
    
    render(
      <DateRangeFilter
        fromDate="2023-01-01"
        onFilterChange={mockOnFilterChange}
        onApplyFilter={mockOnApplyFilter}
        onClearFilter={mockOnClearFilter}
      />
    );

    const applyButton = screen.getByText('Apply Filter');
    expect(applyButton).toBeEnabled();

    await user.click(applyButton);
    expect(mockOnApplyFilter).toHaveBeenCalled();
  });

  it('shows Clear Filter button when dates are provided', async () => {
    const user = userEvent.setup();
    
    render(
      <DateRangeFilter
        fromDate="2023-01-01"
        toDate="2023-01-31"
        onFilterChange={mockOnFilterChange}
        onApplyFilter={mockOnApplyFilter}
        onClearFilter={mockOnClearFilter}
      />
    );

    const clearButton = screen.getByText('Clear Filter');
    expect(clearButton).toBeInTheDocument();

    await user.click(clearButton);
    expect(mockOnClearFilter).toHaveBeenCalled();
  });

  it('validates date ranges and shows errors', async () => {
    const user = userEvent.setup();
    
    render(
      <DateRangeFilter
        onFilterChange={mockOnFilterChange}
        onApplyFilter={mockOnApplyFilter}
        onClearFilter={mockOnClearFilter}
      />
    );

    const fromDateInput = screen.getByLabelText('From Date');
    const toDateInput = screen.getByLabelText('To Date');

    // Set from date after to date (invalid range)
    await user.type(fromDateInput, '2023-01-31');
    await user.type(toDateInput, '2023-01-01');

    await waitFor(() => {
      expect(screen.getByText('From date cannot be after to date')).toBeInTheDocument();
    });

    const applyButton = screen.getByText('Apply Filter');
    expect(applyButton).toBeDisabled();
  });

  it('shows loading state', () => {
    render(
      <DateRangeFilter
        fromDate="2023-01-01"
        isLoading={true}
        onFilterChange={mockOnFilterChange}
        onApplyFilter={mockOnApplyFilter}
        onClearFilter={mockOnClearFilter}
      />
    );

    expect(screen.getByText('Applying...')).toBeInTheDocument();
    expect(screen.getByLabelText('From Date')).toBeDisabled();
    expect(screen.getByLabelText('To Date')).toBeDisabled();
  });

  it('shows filter status when dates are selected', () => {
    render(
      <DateRangeFilter
        fromDate="2023-01-01"
        toDate="2023-01-31"
        onFilterChange={mockOnFilterChange}
        onApplyFilter={mockOnApplyFilter}
        onClearFilter={mockOnClearFilter}
      />
    );

    expect(screen.getByText('2023-01-01 to 2023-01-31')).toBeInTheDocument();
  });

  it('has proper accessibility attributes', () => {
    render(
      <DateRangeFilter
        onFilterChange={mockOnFilterChange}
        onApplyFilter={mockOnApplyFilter}
        onClearFilter={mockOnClearFilter}
      />
    );

    const fromDateInput = screen.getByLabelText('From Date');
    const toDateInput = screen.getByLabelText('To Date');

    expect(fromDateInput).toHaveAttribute('type', 'date');
    expect(toDateInput).toHaveAttribute('type', 'date');
    expect(fromDateInput).toHaveAttribute('id', 'date-filter-from');
    expect(toDateInput).toHaveAttribute('id', 'date-filter-to');
  });
});