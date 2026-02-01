import React from 'react';
import { Box, Typography, Paper, Alert, Snackbar } from '@mui/material';
import { MovieForm } from '../components/MovieForm';
import { useCreateMovie } from '../hooks/useMovies';
import { CreateMovieRequest } from '../types/movie';

interface AddMoviePageProps {
  onSuccess?: () => void;
}

export function AddMoviePage({ onSuccess }: AddMoviePageProps) {
  const [showSuccess, setShowSuccess] = React.useState(false);
  const createMovie = useCreateMovie();

  const handleSubmit = (movie: CreateMovieRequest) => {
    createMovie.mutate(movie, {
      onSuccess: () => {
        setShowSuccess(true);
        onSuccess?.();
      },
    });
  };

  const errorMessage = createMovie.error
    ? (createMovie.error as Error).message || 'Failed to add movie'
    : null;

  return (
    <Box>
      <Typography variant="h1" gutterBottom>
        Add Movie
      </Typography>

      <Paper sx={{ p: 3 }}>
        <MovieForm
          onSubmit={handleSubmit}
          isLoading={createMovie.isPending}
          error={errorMessage}
        />
      </Paper>

      <Snackbar
        open={showSuccess}
        autoHideDuration={3000}
        onClose={() => setShowSuccess(false)}
        anchorOrigin={{ vertical: 'bottom', horizontal: 'center' }}
      >
        <Alert severity="success" onClose={() => setShowSuccess(false)}>
          Movie added successfully!
        </Alert>
      </Snackbar>
    </Box>
  );
}

export default AddMoviePage;
