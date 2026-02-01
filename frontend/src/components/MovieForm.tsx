import React, { useState } from 'react';
import {
  Box,
  TextField,
  Button,
  Typography,
  Chip,
  Stack,
  Alert,
  CircularProgress,
} from '@mui/material';
import { CreateMovieRequest, MovieArtists } from '../types/movie';

interface MovieFormProps {
  onSubmit: (movie: CreateMovieRequest) => void;
  isLoading?: boolean;
  error?: string | null;
  initialValues?: Partial<CreateMovieRequest>;
  submitLabel?: string;
}

export function MovieForm({
  onSubmit,
  isLoading = false,
  error = null,
  initialValues = {},
  submitLabel = 'Add Movie',
}: MovieFormProps) {
  const [title, setTitle] = useState(initialValues.title || '');
  const [releaseYear, setReleaseYear] = useState(
    initialValues.releaseYear?.toString() || ''
  );
  const [runtime, setRuntime] = useState(initialValues.runtime?.toString() || '');
  const [imageUrl, setImageUrl] = useState(initialValues.imageUrl || '');
  const [description, setDescription] = useState(initialValues.description || '');

  // Genre management
  const [genres, setGenres] = useState<string[]>(initialValues.genre || []);
  const [genreInput, setGenreInput] = useState('');

  // Artists management
  const [actors, setActors] = useState<string[]>(initialValues.artists?.actors || []);
  const [actorInput, setActorInput] = useState('');
  const [directors, setDirectors] = useState<string[]>(initialValues.artists?.directors || []);
  const [directorInput, setDirectorInput] = useState('');
  const [writers, setWriters] = useState<string[]>(initialValues.artists?.writers || []);
  const [writerInput, setWriterInput] = useState('');

  const [validationErrors, setValidationErrors] = useState<Record<string, string>>({});

  const validate = (): boolean => {
    const errors: Record<string, string> = {};

    if (!title.trim()) {
      errors.title = 'Title is required';
    } else if (title.length > 500) {
      errors.title = 'Title must not exceed 500 characters';
    }

    if (releaseYear) {
      const year = parseInt(releaseYear, 10);
      if (isNaN(year) || year < 1800 || year > 2100) {
        errors.releaseYear = 'Year must be between 1800 and 2100';
      }
    }

    if (runtime) {
      const mins = parseInt(runtime, 10);
      if (isNaN(mins) || mins < 1 || mins > 2000) {
        errors.runtime = 'Runtime must be between 1 and 2000 minutes';
      }
    }

    if (imageUrl && imageUrl.length > 2048) {
      errors.imageUrl = 'Image URL must not exceed 2048 characters';
    }

    if (description && description.length > 4000) {
      errors.description = 'Description must not exceed 4000 characters';
    }

    setValidationErrors(errors);
    return Object.keys(errors).length === 0;
  };

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();

    if (!validate()) {
      return;
    }

    const artists: MovieArtists | undefined =
      actors.length > 0 || directors.length > 0 || writers.length > 0
        ? { actors, directors, writers }
        : undefined;

    const movie: CreateMovieRequest = {
      title: title.trim(),
      releaseYear: releaseYear ? parseInt(releaseYear, 10) : undefined,
      runtime: runtime ? parseInt(runtime, 10) : undefined,
      imageUrl: imageUrl.trim() || undefined,
      description: description.trim() || undefined,
      genre: genres.length > 0 ? genres : undefined,
      artists,
    };

    onSubmit(movie);
  };

  const addGenre = () => {
    const genre = genreInput.trim();
    if (genre && !genres.includes(genre)) {
      setGenres([...genres, genre]);
      setGenreInput('');
    }
  };

  const removeGenre = (genreToRemove: string) => {
    setGenres(genres.filter((g) => g !== genreToRemove));
  };

  const addArtist = (
    input: string,
    setInput: (val: string) => void,
    list: string[],
    setList: (val: string[]) => void
  ) => {
    const name = input.trim();
    if (name && !list.includes(name)) {
      setList([...list, name]);
      setInput('');
    }
  };

  const removeArtist = (
    name: string,
    list: string[],
    setList: (val: string[]) => void
  ) => {
    setList(list.filter((a) => a !== name));
  };

  const handleKeyPress = (
    e: React.KeyboardEvent,
    addFn: () => void
  ) => {
    if (e.key === 'Enter') {
      e.preventDefault();
      addFn();
    }
  };

  return (
    <Box component="form" onSubmit={handleSubmit} sx={{ maxWidth: 600 }}>
      {error && (
        <Alert severity="error" sx={{ mb: 2 }}>
          {error}
        </Alert>
      )}

      <TextField
        label="Title"
        value={title}
        onChange={(e) => setTitle(e.target.value)}
        error={!!validationErrors.title}
        helperText={validationErrors.title}
        fullWidth
        required
        margin="normal"
        disabled={isLoading}
        inputProps={{ 'data-testid': 'movie-title-input' }}
      />

      <Stack direction="row" spacing={2}>
        <TextField
          label="Release Year"
          value={releaseYear}
          onChange={(e) => setReleaseYear(e.target.value)}
          error={!!validationErrors.releaseYear}
          helperText={validationErrors.releaseYear}
          type="number"
          margin="normal"
          disabled={isLoading}
          inputProps={{ 'data-testid': 'movie-year-input' }}
        />

        <TextField
          label="Runtime (minutes)"
          value={runtime}
          onChange={(e) => setRuntime(e.target.value)}
          error={!!validationErrors.runtime}
          helperText={validationErrors.runtime}
          type="number"
          margin="normal"
          disabled={isLoading}
          inputProps={{ 'data-testid': 'movie-runtime-input' }}
        />
      </Stack>

      <TextField
        label="Image URL"
        value={imageUrl}
        onChange={(e) => setImageUrl(e.target.value)}
        error={!!validationErrors.imageUrl}
        helperText={validationErrors.imageUrl}
        fullWidth
        margin="normal"
        disabled={isLoading}
        inputProps={{ 'data-testid': 'movie-imageurl-input' }}
      />

      <TextField
        label="Description"
        value={description}
        onChange={(e) => setDescription(e.target.value)}
        error={!!validationErrors.description}
        helperText={validationErrors.description}
        fullWidth
        multiline
        rows={3}
        margin="normal"
        disabled={isLoading}
        inputProps={{ 'data-testid': 'movie-description-input' }}
      />

      {/* Genres */}
      <Typography variant="subtitle2" sx={{ mt: 2 }}>
        Genres
      </Typography>
      <Stack direction="row" spacing={1} alignItems="center">
        <TextField
          label="Add genre"
          value={genreInput}
          onChange={(e) => setGenreInput(e.target.value)}
          onKeyPress={(e) => handleKeyPress(e, addGenre)}
          size="small"
          disabled={isLoading}
          inputProps={{ 'data-testid': 'movie-genre-input' }}
        />
        <Button
          onClick={addGenre}
          variant="outlined"
          size="small"
          disabled={isLoading}
          data-testid="add-genre-btn"
        >
          Add
        </Button>
      </Stack>
      <Box sx={{ mt: 1, display: 'flex', flexWrap: 'wrap', gap: 0.5 }}>
        {genres.map((genre) => (
          <Chip
            key={genre}
            label={genre}
            onDelete={() => removeGenre(genre)}
            size="small"
            disabled={isLoading}
          />
        ))}
      </Box>

      {/* Actors */}
      <Typography variant="subtitle2" sx={{ mt: 2 }}>
        Actors
      </Typography>
      <Stack direction="row" spacing={1} alignItems="center">
        <TextField
          label="Add actor"
          value={actorInput}
          onChange={(e) => setActorInput(e.target.value)}
          onKeyPress={(e) =>
            handleKeyPress(e, () =>
              addArtist(actorInput, setActorInput, actors, setActors)
            )
          }
          size="small"
          disabled={isLoading}
          inputProps={{ 'data-testid': 'movie-actor-input' }}
        />
        <Button
          onClick={() => addArtist(actorInput, setActorInput, actors, setActors)}
          variant="outlined"
          size="small"
          disabled={isLoading}
          data-testid="add-actor-btn"
        >
          Add
        </Button>
      </Stack>
      <Box sx={{ mt: 1, display: 'flex', flexWrap: 'wrap', gap: 0.5 }}>
        {actors.map((actor) => (
          <Chip
            key={actor}
            label={actor}
            onDelete={() => removeArtist(actor, actors, setActors)}
            size="small"
            disabled={isLoading}
          />
        ))}
      </Box>

      {/* Directors */}
      <Typography variant="subtitle2" sx={{ mt: 2 }}>
        Directors
      </Typography>
      <Stack direction="row" spacing={1} alignItems="center">
        <TextField
          label="Add director"
          value={directorInput}
          onChange={(e) => setDirectorInput(e.target.value)}
          onKeyPress={(e) =>
            handleKeyPress(e, () =>
              addArtist(directorInput, setDirectorInput, directors, setDirectors)
            )
          }
          size="small"
          disabled={isLoading}
          inputProps={{ 'data-testid': 'movie-director-input' }}
        />
        <Button
          onClick={() =>
            addArtist(directorInput, setDirectorInput, directors, setDirectors)
          }
          variant="outlined"
          size="small"
          disabled={isLoading}
          data-testid="add-director-btn"
        >
          Add
        </Button>
      </Stack>
      <Box sx={{ mt: 1, display: 'flex', flexWrap: 'wrap', gap: 0.5 }}>
        {directors.map((director) => (
          <Chip
            key={director}
            label={director}
            onDelete={() => removeArtist(director, directors, setDirectors)}
            size="small"
            disabled={isLoading}
          />
        ))}
      </Box>

      {/* Writers */}
      <Typography variant="subtitle2" sx={{ mt: 2 }}>
        Writers
      </Typography>
      <Stack direction="row" spacing={1} alignItems="center">
        <TextField
          label="Add writer"
          value={writerInput}
          onChange={(e) => setWriterInput(e.target.value)}
          onKeyPress={(e) =>
            handleKeyPress(e, () =>
              addArtist(writerInput, setWriterInput, writers, setWriters)
            )
          }
          size="small"
          disabled={isLoading}
          inputProps={{ 'data-testid': 'movie-writer-input' }}
        />
        <Button
          onClick={() =>
            addArtist(writerInput, setWriterInput, writers, setWriters)
          }
          variant="outlined"
          size="small"
          disabled={isLoading}
          data-testid="add-writer-btn"
        >
          Add
        </Button>
      </Stack>
      <Box sx={{ mt: 1, display: 'flex', flexWrap: 'wrap', gap: 0.5 }}>
        {writers.map((writer) => (
          <Chip
            key={writer}
            label={writer}
            onDelete={() => removeArtist(writer, writers, setWriters)}
            size="small"
            disabled={isLoading}
          />
        ))}
      </Box>

      <Button
        type="submit"
        variant="contained"
        color="primary"
        sx={{ mt: 3 }}
        disabled={isLoading}
        data-testid="submit-movie-btn"
      >
        {isLoading ? <CircularProgress size={24} /> : submitLabel}
      </Button>
    </Box>
  );
}

export default MovieForm;
