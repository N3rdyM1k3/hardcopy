import React from 'react';
import { render, screen } from '@testing-library/react';
import App from './App';

test('renders Hardcopy title', () => {
  render(<App />);
  const titleElement = screen.getByText(/Hardcopy/i);
  expect(titleElement).toBeInTheDocument();
});
