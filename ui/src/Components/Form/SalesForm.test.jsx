// Tell ESLint that vi, describe, test are globals
/* eslint-env vitest */

import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import SalesForm from './SalesForm';

describe('SalesForm Component', () => {
  test('renders all input fields and submit button', () => {
    render(<SalesForm onSubmit={() => {}} isLoading={false} />);

    expect(screen.getByLabelText(/Local Sales Count/i)).toBeInTheDocument();
    expect(screen.getByLabelText(/Foreign Sales Count/i)).toBeInTheDocument();
    expect(screen.getByLabelText(/Average Sale Amount/i)).toBeInTheDocument();
    expect(screen.getByRole('button', { name: /Calculate Commission/i })).toBeInTheDocument();
  });

  test('submits form with correct values', async () => {
    const handleSubmit = vi.fn(); // Mock function to test callback
    render(<SalesForm onSubmit={handleSubmit} isLoading={false} />);

    // Simulate typing in inputs
    await userEvent.type(screen.getByLabelText(/Local Sales Count/i), '5');
    await userEvent.type(screen.getByLabelText(/Foreign Sales Count/i), '3');
    await userEvent.type(screen.getByLabelText(/Average Sale Amount/i), '100.5');

    // Simulate clicking submit
    await userEvent.click(screen.getByRole('button', { name: /Calculate Commission/i }));

    // Assert that onSubmit was called once with correct numeric values
    expect(handleSubmit).toHaveBeenCalledTimes(1);
    expect(handleSubmit).toHaveBeenCalledWith({
      localSalesCount: 5,
      foreignSalesCount: 3,
      averageSaleAmount: 100.5
    });
  });

  test('disables button when loading', () => {
    render(<SalesForm onSubmit={() => {}} isLoading={true} />);
    const button = screen.getByRole('button', { name: /Calculating/i });
    expect(button).toBeDisabled();
  });
});
