import { render, screen, fireEvent } from '@testing-library/react';
import App from './App';
import { ToastContainer } from 'react-toastify';
import 'react-toastify/dist/ReactToastify.css';

describe('Commission Calculator', () => {
  test('renders the form correctly', () => {
    render(
      <>
        <App />
        <ToastContainer />
      </>
    );

    // Check form fields exist
    expect(screen.getByLabelText(/Local Sales Count/i)).toBeInTheDocument();
    expect(screen.getByLabelText(/Foreign Sales Count/i)).toBeInTheDocument();
    expect(screen.getByLabelText(/Average Sale Amount/i)).toBeInTheDocument();

    // Check submit button
    expect(screen.getByRole('button', { name: /Calculate Commission/i })).toBeInTheDocument();
  });

  test('shows error toast when input values are zero', () => {
    render(
      <>
        <App />
        <ToastContainer />
      </>
    );

    const localInput = screen.getByLabelText(/Local Sales Count/i);
    const foreignInput = screen.getByLabelText(/Foreign Sales Count/i);
    const amountInput = screen.getByLabelText(/Average Sale Amount/i);
    const submitButton = screen.getByRole('button', { name: /Calculate Commission/i });

    // Fill inputs with 0
    fireEvent.change(localInput, { target: { value: '0' } });
    fireEvent.change(foreignInput, { target: { value: '0' } });
    fireEvent.change(amountInput, { target: { value: '0' } });

    fireEvent.click(submitButton);

    // Check that the toast warning appears
    expect(screen.getByText(/All values must be greater than zero/i)).toBeInTheDocument();
  });
});
