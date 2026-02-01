import React from 'react';
import {
  Box,
  Grid,
  Typography,
  CircularProgress,
  Alert,
  Pagination,
} from '@mui/material';
import { MovieCard } from './MovieCard';
import { MovieListItem, PagedResult } from '../types/movie';

interface MovieListProps {
  data?: PagedResult<MovieListItem>;
  isLoading?: boolean;
  error?: Error | null;
  onMovieClick?: (movie: MovieListItem) => void;
  onPageChange?: (page: number) => void;
}

export function MovieList({
  data,
  isLoading = false,
  error = null,
  onMovieClick,
  onPageChange,
}: MovieListProps) {
  if (isLoading) {
    return (
      <Box sx={{ display: 'flex', justifyContent: 'center', py: 4 }}>
        <CircularProgress />
      </Box>
    );
  }

  if (error) {
    return (
      <Alert severity="error">
        Failed to load movies: {error.message || 'Unknown error'}
      </Alert>
    );
  }

  if (!data || data.items.length === 0) {
    return (
      <Box sx={{ textAlign: 'center', py: 4 }}>
        <Typography variant="body1" color="text.secondary">
          No movies found. Add your first movie to get started!
        </Typography>
      </Box>
    );
  }

  const handlePageChange = (_event: React.ChangeEvent<unknown>, page: number) => {
    onPageChange?.(page);
  };

  return (
    <Box>
      <Typography variant="body2" color="text.secondary" sx={{ mb: 2 }}>
        Showing {data.items.length} of {data.totalCount} movies
      </Typography>

      <Grid container spacing={3}>
        {data.items.map((movie) => (
          <Grid item xs={12} sm={6} md={4} lg={3} key={movie.id}>
            <MovieCard movie={movie} onClick={onMovieClick} />
          </Grid>
        ))}
      </Grid>

      {data.totalPages > 1 && (
        <Box sx={{ display: 'flex', justifyContent: 'center', mt: 4 }}>
          <Pagination
            count={data.totalPages}
            page={data.page}
            onChange={handlePageChange}
            color="primary"
          />
        </Box>
      )}
    </Box>
  );
}

export default MovieList;
