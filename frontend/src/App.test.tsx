import React from 'react';
import { render, screen } from '@testing-library/react';
import App from './App';

describe('App', () => {
  it('renders Hardcopy title in header', () => {
    render(<App />);
    const titleElement = screen.getByRole('heading', { name: /hardcopy/i });
    expect(titleElement).toBeInTheDocument();
  });

  it('renders My Movies heading', () => {
    render(<App />);
    const headingElement = screen.getByRole('heading', { name: /my movies/i });
    expect(headingElement).toBeInTheDocument();
  });

  it('renders Add Movie button', () => {
    render(<App />);
    const addButton = screen.getByTestId('add-movie-btn');
    expect(addButton).toBeInTheDocument();
  });

  it('renders footer with tagline', () => {
    render(<App />);
    const footerText = screen.getByText(/physical media collection manager/i);
    expect(footerText).toBeInTheDocument();
  });
});
