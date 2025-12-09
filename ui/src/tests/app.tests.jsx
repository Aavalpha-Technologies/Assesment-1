import { render, screen, fireEvent } from '@testing-library/react';
import App from '../src/App';

test('updates input fields correctly', () => {
  render(<App />);

  const localInput = screen.getByLabelText(/Local Sales Count/i);

  fireEvent.change(localInput, { target: { value: '10' } });

  expect(localInput.value).toBe('10');
});
