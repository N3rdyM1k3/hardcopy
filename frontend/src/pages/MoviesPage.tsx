import React, { useState } from 'react';
import {
  Box,
  Typography,
  TextField,
  InputAdornment,
  Button,
  Stack,
} from '@mui/material';
import SearchIcon from '@mui/icons-material/Search';
import AddIcon from '@mui/icons-material/Add';
import { MovieList } from '../components/MovieList';
import { useMovies } from '../hooks/useMovies';
import { MovieFilterParams, MovieListItem } from '../types/movie';

interface MoviesPageProps {
  onAddMovie?: () => void;
  onMovieClick?: (movie: MovieListItem) => void;
}

export function MoviesPage({ onAddMovie, onMovieClick }: MoviesPageProps) {
  const [filters, setFilters] = useState<MovieFilterParams>({
    page: 1,
    pageSize: 12,
  });
  const [searchInput, setSearchInput] = useState('');

  const { data, isLoading, error } = useMovies(filters);

  const handleSearch = () => {
    setFilters((prev) => ({
      ...prev,
      titleSearch: searchInput.trim() || undefined,
      page: 1,
    }));
  };

  const handleSearchKeyPress = (e: React.KeyboardEvent) => {
    if (e.key === 'Enter') {
      handleSearch();
    }
  };

  const handlePageChange = (page: number) => {
    setFilters((prev) => ({ ...prev, page }));
  };

  return (
    <Box>
      <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 3 }}>
        <Typography variant="h1">My Movies</Typography>
        <Button
          variant="contained"
          startIcon={<AddIcon />}
          onClick={onAddMovie}
          data-testid="add-movie-btn"
        >
          Add Movie
        </Button>
      </Box>

      <Stack direction="row" spacing={2} sx={{ mb: 3 }}>
        <TextField
          placeholder="Search movies..."
          value={searchInput}
          onChange={(e) => setSearchInput(e.target.value)}
          onKeyPress={handleSearchKeyPress}
          size="small"
          sx={{ minWidth: 300 }}
          InputProps={{
            startAdornment: (
              <InputAdornment position="start">
                <SearchIcon />
              </InputAdornment>
            ),
          }}
          inputProps={{ 'data-testid': 'search-input' }}
        />
        <Button variant="outlined" onClick={handleSearch}>
          Search
        </Button>
      </Stack>

      <MovieList
        data={data}
        isLoading={isLoading}
        error={error as Error | null}
        onMovieClick={onMovieClick}
        onPageChange={handlePageChange}
      />
    </Box>
  );
}

export default MoviesPage;
