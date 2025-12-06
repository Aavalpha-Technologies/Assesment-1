import { render, screen, fireEvent, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import App from './App';

describe('Commission Calculator App', () => {
  beforeEach(() => {
    global.fetch = jest.fn();
  });

  afterEach(() => {
    jest.clearAllMocks();
  });

  describe('Rendering', () => {
    test('renders the app with header title', () => {
      render(<App />);
      const titleElement = screen.getByRole('heading', { name: /Avalpha Technologies/i, level: 1 });
      expect(titleElement).toBeInTheDocument();
    });

    test('renders the subtitle', () => {
      render(<App />);
      const subtitleElement = screen.getByText('Commission Calculator');
      expect(subtitleElement).toBeInTheDocument();
    });

    test('renders all input fields', () => {
      render(<App />);
      expect(screen.getByLabelText(/Local Sales Count/i)).toBeInTheDocument();
      expect(screen.getByLabelText(/Foreign Sales Count/i)).toBeInTheDocument();
      expect(screen.getByLabelText(/Average Sale Amount/i)).toBeInTheDocument();
    });

    test('renders the calculate button', () => {
      render(<App />);
      expect(screen.getByRole('button', { name: /Calculate Commission/i })).toBeInTheDocument();
    });

    test('renders results section with both company cards', () => {
      render(<App />);
      expect(screen.getByText('Commission Results')).toBeInTheDocument();
      expect(screen.getByText('Competitor')).toBeInTheDocument();
    });
  });

  describe('Form Input Handling', () => {
    test('updates local sales count input', async () => {
      render(<App />);
      const input = screen.getByLabelText(/Local Sales Count/i);
      
      await userEvent.type(input, '10');
      expect(input.value).toBe('10');
    });

    test('updates foreign sales count input', async () => {
      render(<App />);
      const input = screen.getByLabelText(/Foreign Sales Count/i);
      
      await userEvent.type(input, '5');
      expect(input.value).toBe('5');
    });

    test('updates average sale amount input', async () => {
      render(<App />);
      const input = screen.getByLabelText(/Average Sale Amount/i);
      
      await userEvent.type(input, '100');
      expect(input.value).toBe('100');
    });
  });

  describe('Form Submission and Validation', () => {
    test('submits form with valid inputs and displays results', async () => {
      global.fetch.mockResolvedValueOnce({
        ok: true,
        json: async () => ({
          avalphaTechnologiesCommissionAmount: 550,
          competitorCommissionAmount: 95.5
        })
      });

      render(<App />);

      await userEvent.type(screen.getByLabelText(/Local Sales Count/i), '10');
      await userEvent.type(screen.getByLabelText(/Foreign Sales Count/i), '10');
      await userEvent.type(screen.getByLabelText(/Average Sale Amount/i), '100');

      const submitButton = screen.getByRole('button', { name: /Calculate Commission/i });
      await userEvent.click(submitButton);

      await waitFor(() => {
        expect(screen.getByText('£550.00')).toBeInTheDocument();
        expect(screen.getByText('£95.50')).toBeInTheDocument();
      });
    });

    test('displays error message when API call fails', async () => {
      global.fetch.mockResolvedValueOnce({
        ok: false,
        json: async () => ({ error: 'Invalid input' })
      });

      render(<App />);

      await userEvent.type(screen.getByLabelText(/Local Sales Count/i), '10');
      await userEvent.type(screen.getByLabelText(/Foreign Sales Count/i), '10');
      await userEvent.type(screen.getByLabelText(/Average Sale Amount/i), '100');

      const submitButton = screen.getByRole('button', { name: /Calculate Commission/i });
      await userEvent.click(submitButton);

      await waitFor(() => {
        expect(screen.getByText('Invalid input')).toBeInTheDocument();
      });
    });

    test('displays error when inputs are missing', async () => {
      render(<App />);

      const submitButton = screen.getByRole('button', { name: /Calculate Commission/i });
      await userEvent.click(submitButton);

      // Since HTML5 validation will prevent submission, we test it differently
      const localInput = screen.getByLabelText(/Local Sales Count/i);
      expect(localInput.required).toBe(true);
    });

    test('shows loading state during submission', async () => {
      let resolveFunc;
      global.fetch.mockReturnValueOnce(
        new Promise(resolve => { resolveFunc = resolve; })
      );

      render(<App />);

      await userEvent.type(screen.getByLabelText(/Local Sales Count/i), '10');
      await userEvent.type(screen.getByLabelText(/Foreign Sales Count/i), '10');
      await userEvent.type(screen.getByLabelText(/Average Sale Amount/i), '100');

      const submitButton = screen.getByRole('button', { name: /Calculate Commission/i });
      
      await userEvent.click(submitButton);

      await waitFor(() => {
        expect(screen.getByRole('button', { name: /Calculating/i })).toBeDisabled();
      });

      resolveFunc({
        ok: true,
        json: async () => ({
          avalphaTechnologiesCommissionAmount: 550,
          competitorCommissionAmount: 95.5
        })
      });

      await waitFor(() => {
        expect(screen.getByRole('button', { name: /Calculate Commission/i })).not.toBeDisabled();
      });
    });
  });

  describe('Results Display', () => {
    test('displays advantage indicator when results are available', async () => {
      global.fetch.mockResolvedValueOnce({
        ok: true,
        json: async () => ({
          avalphaTechnologiesCommissionAmount: 550,
          competitorCommissionAmount: 95.5
        })
      });

      render(<App />);

      await userEvent.type(screen.getByLabelText(/Local Sales Count/i), '10');
      await userEvent.type(screen.getByLabelText(/Foreign Sales Count/i), '10');
      await userEvent.type(screen.getByLabelText(/Average Sale Amount/i), '100');

      const submitButton = screen.getByRole('button', { name: /Calculate Commission/i });
      await userEvent.click(submitButton);

      await waitFor(() => {
        expect(screen.getByText(/Avalpha Technologies advantage/i)).toBeInTheDocument();
      });
    });

    test('formats currency values correctly', async () => {
      global.fetch.mockResolvedValueOnce({
        ok: true,
        json: async () => ({
          avalphaTechnologiesCommissionAmount: 100.50,
          competitorCommissionAmount: 10.25
        })
      });

      render(<App />);

      await userEvent.type(screen.getByLabelText(/Local Sales Count/i), '5');
      await userEvent.type(screen.getByLabelText(/Foreign Sales Count/i), '5');
      await userEvent.type(screen.getByLabelText(/Average Sale Amount/i), '50');

      const submitButton = screen.getByRole('button', { name: /Calculate Commission/i });
      await userEvent.click(submitButton);

      await waitFor(() => {
        expect(screen.getByText('£100.50')).toBeInTheDocument();
        expect(screen.getByText('£10.25')).toBeInTheDocument();
      });
    });
  });

  describe('Error Handling', () => {
    test('displays error when network request fails', async () => {
      global.fetch.mockRejectedValueOnce(new Error('Network error'));

      render(<App />);

      await userEvent.type(screen.getByLabelText(/Local Sales Count/i), '10');
      await userEvent.type(screen.getByLabelText(/Foreign Sales Count/i), '10');
      await userEvent.type(screen.getByLabelText(/Average Sale Amount/i), '100');

      const submitButton = screen.getByRole('button', { name: /Calculate Commission/i });
      await userEvent.click(submitButton);

      await waitFor(() => {
        expect(screen.getByText(/Error connecting to backend/i)).toBeInTheDocument();
      });
    });

    test('error message clears on new submission', async () => {
      global.fetch
        .mockRejectedValueOnce(new Error('Network error'))
        .mockResolvedValueOnce({
          ok: true,
          json: async () => ({
            avalphaTechnologiesCommissionAmount: 550,
            competitorCommissionAmount: 95.5
          })
        });

      render(<App />);

      await userEvent.type(screen.getByLabelText(/Local Sales Count/i), '10');
      await userEvent.type(screen.getByLabelText(/Foreign Sales Count/i), '10');
      await userEvent.type(screen.getByLabelText(/Average Sale Amount/i), '100');

      let submitButton = screen.getByRole('button', { name: /Calculate Commission/i });
      await userEvent.click(submitButton);

      await waitFor(() => {
        expect(screen.getByText(/Error connecting to backend/i)).toBeInTheDocument();
      });

      const localInput = screen.getByLabelText(/Local Sales Count/i);
      await userEvent.clear(localInput);
      const foreignInput = screen.getByLabelText(/Foreign Sales Count/i);
      await userEvent.clear(foreignInput);
      const avgInput = screen.getByLabelText(/Average Sale Amount/i);
      await userEvent.clear(avgInput);

      await userEvent.type(localInput, '10');
      await userEvent.type(foreignInput, '10');
      await userEvent.type(avgInput, '100');

      submitButton = screen.getByRole('button', { name: /Calculate Commission/i });
      await userEvent.click(submitButton);

      await waitFor(() => {
        expect(screen.queryByText(/Error connecting to backend/i)).not.toBeInTheDocument();
        expect(screen.getByText('£550.00')).toBeInTheDocument();
      });
    });
  });
});
