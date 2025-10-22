import React, { useState, useEffect } from 'react';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';

export interface DateRangeFilterProps {
  fromDate?: string;
  toDate?: string;
  onFilterChange: (fromDate?: string, toDate?: string) => void;
  onApplyFilter: () => void;
  onClearFilter: () => void;
  isLoading?: boolean;
  className?: string;
  title?: string;
}

export interface DateRangeValidation {
  isValid: boolean;
  errors: string[];
}

export function DateRangeFilter({
  fromDate,
  toDate,
  onFilterChange,
  onApplyFilter,
  onClearFilter,
  isLoading = false,
  className = '',
  title = 'Date Filter'
}: DateRangeFilterProps) {
  const [localFromDate, setLocalFromDate] = useState(fromDate || '');
  const [localToDate, setLocalToDate] = useState(toDate || '');
  const [validation, setValidation] = useState<DateRangeValidation>({ isValid: true, errors: [] });

  // Update local state when props change
  useEffect(() => {
    setLocalFromDate(fromDate || '');
    setLocalToDate(toDate || '');
  }, [fromDate, toDate]);

  // Validate date range
  const validateDateRange = (from: string, to: string): DateRangeValidation => {
    const errors: string[] = [];
    let isValid = true;

    if (from && to) {
      const fromDate = new Date(from);
      const toDate = new Date(to);
      const today = new Date();
      today.setHours(23, 59, 59, 999); // End of today

      // Check if from date is after to date
      if (fromDate > toDate) {
        errors.push('From date cannot be after to date');
        isValid = false;
      }

      // Check if dates are in the future
      if (fromDate > today) {
        errors.push('From date cannot be in the future');
        isValid = false;
      }

      if (toDate > today) {
        errors.push('To date cannot be in the future');
        isValid = false;
      }

      // Check if date range is too large (more than 1 year)
      const oneYearInMs = 365 * 24 * 60 * 60 * 1000;
      if (toDate.getTime() - fromDate.getTime() > oneYearInMs) {
        errors.push('Date range cannot exceed one year');
        isValid = false;
      }
    }

    // Individual date validation
    if (from) {
      const fromDate = new Date(from);
      const today = new Date();
      today.setHours(23, 59, 59, 999);

      if (fromDate > today) {
        errors.push('From date cannot be in the future');
        isValid = false;
      }
    }

    if (to) {
      const toDate = new Date(to);
      const today = new Date();
      today.setHours(23, 59, 59, 999);

      if (toDate > today) {
        errors.push('To date cannot be in the future');
        isValid = false;
      }
    }

    return { isValid, errors };
  };

  // Handle from date change
  const handleFromDateChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const newFromDate = e.target.value;
    setLocalFromDate(newFromDate);
    
    const newValidation = validateDateRange(newFromDate, localToDate);
    setValidation(newValidation);
    
    onFilterChange(newFromDate || undefined, localToDate || undefined);
  };

  // Handle to date change
  const handleToDateChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const newToDate = e.target.value;
    setLocalToDate(newToDate);
    
    const newValidation = validateDateRange(localFromDate, newToDate);
    setValidation(newValidation);
    
    onFilterChange(localFromDate || undefined, newToDate || undefined);
  };

  // Handle apply filter
  const handleApplyFilter = () => {
    if (validation.isValid) {
      onApplyFilter();
    }
  };

  // Handle clear filter
  const handleClearFilter = () => {
    setLocalFromDate('');
    setLocalToDate('');
    setValidation({ isValid: true, errors: [] });
    onClearFilter();
  };

  // Check if filter has values
  const hasActiveFilter = localFromDate || localToDate;
  const canApplyFilter = hasActiveFilter && validation.isValid;

  // Get today's date in YYYY-MM-DD format for max attribute
  const today = new Date().toISOString().split('T')[0];

  return (
    <Card className={className}>
      <CardHeader className="pb-4">
        <CardTitle className="text-lg">{title}</CardTitle>
      </CardHeader>
      <CardContent className="space-y-4">
        {/* Date inputs */}
        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          <div className="space-y-2">
            <label 
              htmlFor="date-filter-from" 
              className="text-sm font-medium text-muted-foreground"
            >
              From Date
            </label>
            <Input
              id="date-filter-from"
              type="date"
              value={localFromDate}
              onChange={handleFromDateChange}
              max={today}
              className={`text-sm ${!validation.isValid && localFromDate ? 'border-red-500 focus-visible:ring-red-500' : ''}`}
              aria-describedby={!validation.isValid ? 'date-filter-errors' : undefined}
              aria-invalid={!validation.isValid}
              disabled={isLoading}
            />
          </div>
          <div className="space-y-2">
            <label 
              htmlFor="date-filter-to" 
              className="text-sm font-medium text-muted-foreground"
            >
              To Date
            </label>
            <Input
              id="date-filter-to"
              type="date"
              value={localToDate}
              onChange={handleToDateChange}
              max={today}
              min={localFromDate || undefined}
              className={`text-sm ${!validation.isValid && localToDate ? 'border-red-500 focus-visible:ring-red-500' : ''}`}
              aria-describedby={!validation.isValid ? 'date-filter-errors' : undefined}
              aria-invalid={!validation.isValid}
              disabled={isLoading}
            />
          </div>
        </div>

        {/* Validation errors */}
        {!validation.isValid && validation.errors.length > 0 && (
          <div 
            id="date-filter-errors" 
            className="text-sm text-red-600 space-y-1"
            role="alert"
            aria-live="polite"
          >
            {validation.errors.map((error, index) => (
              <div key={index} className="flex items-center">
                <svg 
                  className="w-4 h-4 mr-2 flex-shrink-0" 
                  fill="currentColor" 
                  viewBox="0 0 20 20"
                  aria-hidden="true"
                >
                  <path 
                    fillRule="evenodd" 
                    d="M18 10a8 8 0 11-16 0 8 8 0 0116 0zm-7 4a1 1 0 11-2 0 1 1 0 012 0zm-1-9a1 1 0 00-1 1v4a1 1 0 102 0V6a1 1 0 00-1-1z" 
                    clipRule="evenodd" 
                  />
                </svg>
                {error}
              </div>
            ))}
          </div>
        )}

        {/* Action buttons */}
        <div className="flex items-center gap-2 pt-2">
          <Button
            onClick={handleApplyFilter}
            size="sm"
            disabled={!canApplyFilter || isLoading}
            aria-describedby={!validation.isValid ? 'date-filter-errors' : undefined}
          >
            {isLoading ? (
              <>
                <div className="animate-spin rounded-full h-4 w-4 border-b-2 border-white mr-2"></div>
                Applying...
              </>
            ) : (
              'Apply Filter'
            )}
          </Button>
          
          {hasActiveFilter && (
            <Button
              onClick={handleClearFilter}
              variant="outline"
              size="sm"
              disabled={isLoading}
            >
              Clear Filter
            </Button>
          )}

          {/* Filter status indicator */}
          {hasActiveFilter && validation.isValid && (
            <span className="text-sm text-muted-foreground ml-2">
              {localFromDate && localToDate 
                ? `${localFromDate} to ${localToDate}`
                : localFromDate 
                  ? `From ${localFromDate}`
                  : `Until ${localToDate}`
              }
            </span>
          )}
        </div>

        {/* Accessibility helper text */}
        <div className="text-xs text-muted-foreground">
          <p>Use the date pickers to filter results by completion date. Both dates are optional.</p>
        </div>
      </CardContent>
    </Card>
  );
}