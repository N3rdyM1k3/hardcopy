import React from 'react';
import {
  Card,
  CardContent,
  CardMedia,
  Typography,
  Chip,
  Box,
  CardActionArea,
} from '@mui/material';
import { MovieListItem } from '../types/movie';

interface MovieCardProps {
  movie: MovieListItem;
  onClick?: (movie: MovieListItem) => void;
}

const DEFAULT_IMAGE = 'https://via.placeholder.com/300x450?text=No+Image';

export function MovieCard({ movie, onClick }: MovieCardProps) {
  const handleClick = () => {
    onClick?.(movie);
  };

  return (
    <Card sx={{ height: '100%', display: 'flex', flexDirection: 'column' }}>
      <CardActionArea onClick={handleClick} sx={{ flexGrow: 1 }}>
        <CardMedia
          component="img"
          height="200"
          image={movie.imageUrl || DEFAULT_IMAGE}
          alt={movie.title}
          sx={{ objectFit: 'cover' }}
        />
        <CardContent>
          <Typography variant="h6" component="h2" noWrap title={movie.title}>
            {movie.title}
          </Typography>

          <Box sx={{ display: 'flex', gap: 1, mt: 1, flexWrap: 'wrap' }}>
            {movie.releaseYear && (
              <Typography variant="body2" color="text.secondary">
                {movie.releaseYear}
              </Typography>
            )}
            {movie.runtime && (
              <Typography variant="body2" color="text.secondary">
                • {movie.runtime} min
              </Typography>
            )}
          </Box>

          {movie.genre.length > 0 && (
            <Box sx={{ mt: 1, display: 'flex', flexWrap: 'wrap', gap: 0.5 }}>
              {movie.genre.slice(0, 3).map((genre) => (
                <Chip key={genre} label={genre} size="small" />
              ))}
              {movie.genre.length > 3 && (
                <Chip label={`+${movie.genre.length - 3}`} size="small" variant="outlined" />
              )}
            </Box>
          )}
        </CardContent>
      </CardActionArea>
    </Card>
  );
}

export default MovieCard;
