import React, { useState } from 'react';
import { AlertCircle, Calculator, TrendingUp } from 'lucide-react';
import './App.css';

// This is a demo showing the React frontend implementation
// For the complete solution, see the backend code artifacts

const API_BASE_URL = 'https://localhost:5232/api'; // Configure as needed

interface CommissionRequest {
  localSalesCount: number;
  foreignSalesCount: number;
  averageSaleAmount: number;
}

interface CommissionBreakdown {
  local: number;
  foreign: number;
  total: number;
}

interface CommissionResponse {
  avalphaCommission: CommissionBreakdown;
  competitorCommission: CommissionBreakdown;
  savings: number;
  savingsPercentage: number;
}

interface ValidationError {
  field: string;
  message: string;
}

export default function App() {
  const [formData, setFormData] = useState<CommissionRequest>({
    localSalesCount: 0,
    foreignSalesCount: 0,
    averageSaleAmount: 0,
  });

  const [result, setResult] = useState<CommissionResponse | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [validationErrors, setValidationErrors] = useState<ValidationError[]>([]);

  const validateInputs = (): boolean => {
    const errors: ValidationError[] = [];

    if (formData.localSalesCount < 0) {
      errors.push({ field: 'localSalesCount', message: 'Local sales count cannot be negative' });
    }
    if (formData.localSalesCount > 1000000) {
      errors.push({ field: 'localSalesCount', message: 'Local sales count exceeds maximum (1,000,000)' });
    }

    if (formData.foreignSalesCount < 0) {
      errors.push({ field: 'foreignSalesCount', message: 'Foreign sales count cannot be negative' });
    }
    if (formData.foreignSalesCount > 1000000) {
      errors.push({ field: 'foreignSalesCount', message: 'Foreign sales count exceeds maximum (1,000,000)' });
    }

    if (formData.averageSaleAmount < 0) {
      errors.push({ field: 'averageSaleAmount', message: 'Average sale amount cannot be negative' });
    }
    if (formData.averageSaleAmount > 1000000) {
      errors.push({ field: 'averageSaleAmount', message: 'Average sale amount exceeds maximum (£1,000,000)' });
    }

    if (formData.localSalesCount === 0 && formData.foreignSalesCount === 0) {
      errors.push({ field: 'general', message: 'At least one sales count must be greater than 0' });
    }

    setValidationErrors(errors);
    return errors.length === 0;
  };

  const handleSubmit = async () => {
    if (!validateInputs()) {
      return;
    }

    setLoading(true);
    setError(null);
    setResult(null);

    try {
      const response = await fetch(`${API_BASE_URL}/commission/calculate`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify(formData),
      });

      if (!response.ok) {
        const errorData = await response.json().catch(() => null);
        throw new Error(errorData?.message || `Server error: ${response.status}`);
      }

      const data: CommissionResponse = await response.json();
      setResult(data);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to calculate commission. Please check your connection and try again.');
    } finally {
      setLoading(false);
    }
  };

  const handleInputChange = (field: keyof CommissionRequest, value: string) => {
    const numValue = parseFloat(value) || 0;
    setFormData(prev => ({ ...prev, [field]: numValue }));
    setValidationErrors([]);
  };

  const formatCurrency = (amount: number): string => {
    return new Intl.NumberFormat('en-GB', {
      style: 'currency',
      currency: 'GBP',
      minimumFractionDigits: 2,
      maximumFractionDigits: 2,
    }).format(amount);
  };

  const getFieldError = (field: string): string | undefined => {
    return validationErrors.find(e => e.field === field)?.message;
  };

  // Use React.createElement instead of JSX
  return React.createElement('div', { className: 'app-container' },
    React.createElement('div', { className: 'main-content' },
      // Header Section
      React.createElement('div', { className: 'header-section' },
        React.createElement('div', { className: 'header-icon' },
          React.createElement(Calculator, { className: 'icon-calculator' })
        ),
        React.createElement('h1', { className: 'title' }, 'Commission Calculator'),
        React.createElement('p', { className: 'subtitle' }, 'Compare Avalpha Technologies vs Competitor commissions')
      ),

      // Calculator Card
      React.createElement('div', { className: 'calculator-card' },
        React.createElement('div', { className: 'form-container' },
          // Local Sales Count
          React.createElement('div', { className: 'form-field' },
            React.createElement('label', { className: 'form-label' }, 'Local Sales Count'),
            React.createElement('input', {
              type: 'number',
              min: '0',
              step: '1',
              value: formData.localSalesCount || '',
              onChange: (e) => handleInputChange('localSalesCount', e.target.value),
              className: `form-input ${getFieldError('localSalesCount') ? 'input-error' : ''}`,
              placeholder: 'Enter number of local sales'
            }),
            getFieldError('localSalesCount') && React.createElement('p', { className: 'error-message' }, getFieldError('localSalesCount'))
          ),

          // Foreign Sales Count
          React.createElement('div', { className: 'form-field' },
            React.createElement('label', { className: 'form-label' }, 'Foreign Sales Count'),
            React.createElement('input', {
              type: 'number',
              min: '0',
              step: '1',
              value: formData.foreignSalesCount || '',
              onChange: (e) => handleInputChange('foreignSalesCount', e.target.value),
              className: `form-input ${getFieldError('foreignSalesCount') ? 'input-error' : ''}`,
              placeholder: 'Enter number of foreign sales'
            }),
            getFieldError('foreignSalesCount') && React.createElement('p', { className: 'error-message' }, getFieldError('foreignSalesCount'))
          ),

          // Average Sale Amount
          React.createElement('div', { className: 'form-field' },
            React.createElement('label', { className: 'form-label' }, 'Average Sale Amount (£)'),
            React.createElement('input', {
              type: 'number',
              min: '0',
              step: '0.01',
              value: formData.averageSaleAmount || '',
              onChange: (e) => handleInputChange('averageSaleAmount', e.target.value),
              className: `form-input ${getFieldError('averageSaleAmount') ? 'input-error' : ''}`,
              placeholder: 'Enter average sale amount'
            }),
            getFieldError('averageSaleAmount') && React.createElement('p', { className: 'error-message' }, getFieldError('averageSaleAmount'))
          ),

          // General Error
          getFieldError('general') && React.createElement('div', { className: 'error-banner' },
            React.createElement(AlertCircle, { className: 'error-icon' }),
            React.createElement('p', { className: 'error-text' }, getFieldError('general'))
          ),

          // API Error
          error && React.createElement('div', { className: 'error-banner' },
            React.createElement(AlertCircle, { className: 'error-icon' }),
            React.createElement('p', { className: 'error-text' }, error)
          ),

          // Submit Button
          React.createElement('button', {
            onClick: handleSubmit,
            disabled: loading,
            className: 'submit-button'
          }, loading ? 'Calculating...' : 'Calculate Commission')
        )
      ),

      // Results Section
      result && React.createElement('div', { className: 'results-section' },
        React.createElement('div', { className: 'results-grid' },
          // Avalpha Technologies Card
          React.createElement('div', { className: 'result-card' },
            React.createElement('h3', { className: 'result-title' }, 'Avalpha Technologies'),
            React.createElement('div', { className: 'commission-details' },
              React.createElement('div', { className: 'commission-row' },
                React.createElement('span', { className: 'commission-label' }, 'Local Commission (20%):'),
                React.createElement('span', { className: 'commission-value' }, formatCurrency(result.avalphaCommission.local))
              ),
              React.createElement('div', { className: 'commission-row' },
                React.createElement('span', { className: 'commission-label' }, 'Foreign Commission (35%):'),
                React.createElement('span', { className: 'commission-value' }, formatCurrency(result.avalphaCommission.foreign))
              ),
              React.createElement('div', { className: 'commission-total' },
                React.createElement('span', { className: 'total-label' }, 'Total:'),
                React.createElement('span', { className: 'total-value' }, formatCurrency(result.avalphaCommission.total))
              )
            )
          ),

          // Competitor Card
          React.createElement('div', { className: 'result-card' },
            React.createElement('h3', { className: 'result-title' }, 'Competitor'),
            React.createElement('div', { className: 'commission-details' },
              React.createElement('div', { className: 'commission-row' },
                React.createElement('span', { className: 'commission-label' }, 'Local Commission (2%):'),
                React.createElement('span', { className: 'commission-value' }, formatCurrency(result.competitorCommission.local))
              ),
              React.createElement('div', { className: 'commission-row' },
                React.createElement('span', { className: 'commission-label' }, 'Foreign Commission (7.55%):'),
                React.createElement('span', { className: 'commission-value' }, formatCurrency(result.competitorCommission.foreign))
              ),
              React.createElement('div', { className: 'commission-total' },
                React.createElement('span', { className: 'total-label' }, 'Total:'),
                React.createElement('span', { className: 'total-value-competitor' }, formatCurrency(result.competitorCommission.total))
              )
            )
          )
        ),

        // Savings Card
        React.createElement('div', { className: 'savings-card' },
          React.createElement('div', { className: 'savings-header' },
            React.createElement(TrendingUp, { className: 'savings-icon' }),
            React.createElement('h3', { className: 'savings-title' }, 'Your Savings with Competitor')
          ),
          React.createElement('div', { className: 'savings-amount' },
            React.createElement('span', { className: 'savings-value' }, formatCurrency(result.savings)),
            React.createElement('span', { className: 'savings-percentage' }, `(${result.savingsPercentage.toFixed(2)}% less)`)
          )
        )
      ),

      // Info Card
      React.createElement('div', { className: 'info-card' },
        React.createElement('h3', { className: 'info-title' }, 'Commission Rates:'),
        React.createElement('div', { className: 'info-grid' },
          React.createElement('div', null,
            React.createElement('p', { className: 'info-company' }, 'Avalpha Technologies:'),
            React.createElement('p', { className: 'info-rate' }, '• Local: 20%'),
            React.createElement('p', { className: 'info-rate' }, '• Foreign: 35%')
          ),
          React.createElement('div', null,
            React.createElement('p', { className: 'info-company' }, 'Competitor:'),
            React.createElement('p', { className: 'info-rate' }, '• Local: 2%'),
            React.createElement('p', { className: 'info-rate' }, '• Foreign: 7.55%')
          )
        )
      )
    )
  );
}