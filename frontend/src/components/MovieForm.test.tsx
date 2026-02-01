import React from 'react';
import { render, screen, fireEvent, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MovieForm } from './MovieForm';

describe('MovieForm', () => {
  const mockOnSubmit = jest.fn();

  beforeEach(() => {
    mockOnSubmit.mockClear();
  });

  it('renders all form fields', () => {
    render(<MovieForm onSubmit={mockOnSubmit} />);

    expect(screen.getByLabelText(/title/i)).toBeInTheDocument();
    expect(screen.getByLabelText(/release year/i)).toBeInTheDocument();
    expect(screen.getByLabelText(/runtime/i)).toBeInTheDocument();
    expect(screen.getByLabelText(/image url/i)).toBeInTheDocument();
    expect(screen.getByLabelText(/description/i)).toBeInTheDocument();
    expect(screen.getByTestId('submit-movie-btn')).toBeInTheDocument();
  });

  it('shows validation error when title is empty', async () => {
    render(<MovieForm onSubmit={mockOnSubmit} />);

    fireEvent.click(screen.getByTestId('submit-movie-btn'));

    await waitFor(() => {
      expect(screen.getByText(/title is required/i)).toBeInTheDocument();
    });
    expect(mockOnSubmit).not.toHaveBeenCalled();
  });

  it('submits form with valid title only', async () => {
    render(<MovieForm onSubmit={mockOnSubmit} />);

    fireEvent.change(screen.getByTestId('movie-title-input'), { target: { value: 'The Matrix' } });
    fireEvent.click(screen.getByTestId('submit-movie-btn'));

    await waitFor(() => {
      expect(mockOnSubmit).toHaveBeenCalledWith({
        title: 'The Matrix',
        releaseYear: undefined,
        runtime: undefined,
        imageUrl: undefined,
        description: undefined,
        genre: undefined,
        artists: undefined,
      });
    });
  });

  it('submits form with all fields filled', async () => {
    render(<MovieForm onSubmit={mockOnSubmit} />);

    // Use fireEvent.change for faster input in tests
    fireEvent.change(screen.getByTestId('movie-title-input'), { target: { value: 'The Matrix' } });
    fireEvent.change(screen.getByTestId('movie-year-input'), { target: { value: '1999' } });
    fireEvent.change(screen.getByTestId('movie-runtime-input'), { target: { value: '136' } });
    fireEvent.change(screen.getByTestId('movie-imageurl-input'), { target: { value: 'https://example.com/matrix.jpg' } });
    fireEvent.change(screen.getByTestId('movie-description-input'), { target: { value: 'A computer hacker learns about the true nature of reality.' } });

    fireEvent.click(screen.getByTestId('submit-movie-btn'));

    await waitFor(() => {
      expect(mockOnSubmit).toHaveBeenCalledWith({
        title: 'The Matrix',
        releaseYear: 1999,
        runtime: 136,
        imageUrl: 'https://example.com/matrix.jpg',
        description: 'A computer hacker learns about the true nature of reality.',
        genre: undefined,
        artists: undefined,
      });
    });
  });

  it('validates release year range', async () => {
    render(<MovieForm onSubmit={mockOnSubmit} />);

    fireEvent.change(screen.getByTestId('movie-title-input'), { target: { value: 'Test Movie' } });
    fireEvent.change(screen.getByTestId('movie-year-input'), { target: { value: '1700' } });

    fireEvent.click(screen.getByTestId('submit-movie-btn'));

    await waitFor(() => {
      expect(screen.getByText(/year must be between 1800 and 2100/i)).toBeInTheDocument();
    });
    expect(mockOnSubmit).not.toHaveBeenCalled();
  });

  it('validates runtime range', async () => {
    render(<MovieForm onSubmit={mockOnSubmit} />);

    fireEvent.change(screen.getByTestId('movie-title-input'), { target: { value: 'Test Movie' } });
    fireEvent.change(screen.getByTestId('movie-runtime-input'), { target: { value: '0' } });

    fireEvent.click(screen.getByTestId('submit-movie-btn'));

    await waitFor(() => {
      expect(screen.getByText(/runtime must be between 1 and 2000/i)).toBeInTheDocument();
    });
    expect(mockOnSubmit).not.toHaveBeenCalled();
  });

  it('allows adding genres', async () => {
    render(<MovieForm onSubmit={mockOnSubmit} />);

    fireEvent.change(screen.getByTestId('movie-title-input'), { target: { value: 'The Matrix' } });
    fireEvent.change(screen.getByTestId('movie-genre-input'), { target: { value: 'Action' } });
    fireEvent.click(screen.getByTestId('add-genre-btn'));

    fireEvent.change(screen.getByTestId('movie-genre-input'), { target: { value: 'Sci-Fi' } });
    fireEvent.click(screen.getByTestId('add-genre-btn'));

    expect(screen.getByText('Action')).toBeInTheDocument();
    expect(screen.getByText('Sci-Fi')).toBeInTheDocument();

    fireEvent.click(screen.getByTestId('submit-movie-btn'));

    await waitFor(() => {
      expect(mockOnSubmit).toHaveBeenCalledWith(
        expect.objectContaining({
          title: 'The Matrix',
          genre: ['Action', 'Sci-Fi'],
        })
      );
    });
  });

  it('allows adding actors', async () => {
    render(<MovieForm onSubmit={mockOnSubmit} />);

    fireEvent.change(screen.getByTestId('movie-title-input'), { target: { value: 'The Matrix' } });
    fireEvent.change(screen.getByTestId('movie-actor-input'), { target: { value: 'Keanu Reeves' } });
    fireEvent.click(screen.getByTestId('add-actor-btn'));

    expect(screen.getByText('Keanu Reeves')).toBeInTheDocument();

    fireEvent.click(screen.getByTestId('submit-movie-btn'));

    await waitFor(() => {
      expect(mockOnSubmit).toHaveBeenCalledWith(
        expect.objectContaining({
          title: 'The Matrix',
          artists: {
            actors: ['Keanu Reeves'],
            directors: [],
            writers: [],
          },
        })
      );
    });
  });

  it('disables form when loading', () => {
    render(<MovieForm onSubmit={mockOnSubmit} isLoading />);

    expect(screen.getByTestId('movie-title-input')).toBeDisabled();
    expect(screen.getByTestId('movie-year-input')).toBeDisabled();
    expect(screen.getByTestId('submit-movie-btn')).toBeDisabled();
  });

  it('displays error message', () => {
    render(<MovieForm onSubmit={mockOnSubmit} error="Failed to save movie" />);

    expect(screen.getByText('Failed to save movie')).toBeInTheDocument();
  });

  it('uses custom submit label', () => {
    render(<MovieForm onSubmit={mockOnSubmit} submitLabel="Save Changes" />);

    expect(screen.getByText('Save Changes')).toBeInTheDocument();
  });

  it('populates initial values', () => {
    render(
      <MovieForm
        onSubmit={mockOnSubmit}
        initialValues={{
          title: 'Existing Movie',
          releaseYear: 2020,
          runtime: 120,
        }}
      />
    );

    expect(screen.getByTestId('movie-title-input')).toHaveValue('Existing Movie');
    expect(screen.getByTestId('movie-year-input')).toHaveValue(2020);
    expect(screen.getByTestId('movie-runtime-input')).toHaveValue(120);
  });
});
