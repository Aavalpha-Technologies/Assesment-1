import { render, screen, fireEvent, waitFor } from '@testing-library/react';
import App from './App';
import * as commission from './apis/commission';

jest.mock('./apis/commission');

describe('Commission Calculator', () => {
  beforeEach(() => {
    jest.clearAllMocks();
  });

  test('renders form inputs and submit button', () => {
    render(<App />);
    expect(screen.getByLabelText(/local sales count/i)).toBeInTheDocument();
    expect(screen.getByLabelText(/foreign sales count/i)).toBeInTheDocument();
    expect(screen.getByLabelText(/average sale amount/i)).toBeInTheDocument();
    expect(screen.getByRole('button', { name: /calculate commission/i })).toBeInTheDocument();
  });


  test('shows error when API response is missing required fields', async () => {
    commission.calculate.mockResolvedValue({});

    render(<App />);
    
    fireEvent.change(screen.getByLabelText(/local sales count/i), { target: { value: '10' } });
    fireEvent.change(screen.getByLabelText(/foreign sales count/i), { target: { value: '5' } });
    fireEvent.change(screen.getByLabelText(/average sale amount/i), { target: { value: '100' } });
    fireEvent.click(screen.getByRole('button', { name: /calculate commission/i }));

    await waitFor(() => {
      expect(screen.getByText('Invalid response format from server')).toBeInTheDocument();
    });
  });
});