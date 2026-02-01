import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { movieApi } from '../services/movieApi';
import { CreateMovieRequest, MovieFilterParams, UpdateMovieRequest } from '../types/movie';

export const movieKeys = {
  all: ['movies'] as const,
  lists: () => [...movieKeys.all, 'list'] as const,
  list: (filters: MovieFilterParams) => [...movieKeys.lists(), filters] as const,
  details: () => [...movieKeys.all, 'detail'] as const,
  detail: (id: string) => [...movieKeys.details(), id] as const,
  genres: () => [...movieKeys.all, 'genres'] as const,
  artists: () => [...movieKeys.all, 'artists'] as const,
};

export function useMovies(params: MovieFilterParams = {}) {
  return useQuery({
    queryKey: movieKeys.list(params),
    queryFn: () => movieApi.getAll(params),
  });
}

export function useMovie(id: string) {
  return useQuery({
    queryKey: movieKeys.detail(id),
    queryFn: () => movieApi.getById(id),
    enabled: !!id,
  });
}

export function useCreateMovie() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (movie: CreateMovieRequest) => movieApi.create(movie),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: movieKeys.lists() });
      queryClient.invalidateQueries({ queryKey: movieKeys.genres() });
      queryClient.invalidateQueries({ queryKey: movieKeys.artists() });
    },
  });
}

export function useUpdateMovie() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, movie }: { id: string; movie: UpdateMovieRequest }) =>
      movieApi.update(id, movie),
    onSuccess: (data) => {
      queryClient.invalidateQueries({ queryKey: movieKeys.lists() });
      queryClient.setQueryData(movieKeys.detail(data.id), data);
    },
  });
}

export function useDeleteMovie() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (id: string) => movieApi.delete(id),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: movieKeys.lists() });
    },
  });
}

export function useGenres() {
  return useQuery({
    queryKey: movieKeys.genres(),
    queryFn: () => movieApi.getGenres(),
  });
}

export function useArtists() {
  return useQuery({
    queryKey: movieKeys.artists(),
    queryFn: () => movieApi.getArtists(),
  });
}
