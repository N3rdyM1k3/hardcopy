import axios from 'axios';
import {
  Movie,
  MovieListItem,
  CreateMovieRequest,
  UpdateMovieRequest,
  PagedResult,
  MovieFilterParams,
} from '../types/movie';

const API_BASE_URL = process.env.REACT_APP_API_URL || 'https://localhost:7001';

const apiClient = axios.create({
  baseURL: `${API_BASE_URL}/api/v1`,
  headers: {
    'Content-Type': 'application/json',
  },
});

export const movieApi = {
  getAll: async (params: MovieFilterParams = {}): Promise<PagedResult<MovieListItem>> => {
    const queryParams = new URLSearchParams();

    if (params.page) queryParams.append('page', params.page.toString());
    if (params.pageSize) queryParams.append('pageSize', params.pageSize.toString());
    if (params.titleSearch) queryParams.append('titleSearch', params.titleSearch);
    if (params.yearFrom) queryParams.append('yearFrom', params.yearFrom.toString());
    if (params.yearTo) queryParams.append('yearTo', params.yearTo.toString());
    if (params.runtimeMin) queryParams.append('runtimeMin', params.runtimeMin.toString());
    if (params.runtimeMax) queryParams.append('runtimeMax', params.runtimeMax.toString());
    if (params.genres) params.genres.forEach(g => queryParams.append('genres', g));
    if (params.artists) params.artists.forEach(a => queryParams.append('artists', a));
    if (params.artistMatchAll !== undefined) queryParams.append('artistMatchAll', params.artistMatchAll.toString());
    if (params.sortBy) queryParams.append('sortBy', params.sortBy);
    if (params.sortDescending !== undefined) queryParams.append('sortDescending', params.sortDescending.toString());

    const response = await apiClient.get<PagedResult<MovieListItem>>(`/movies?${queryParams}`);
    return response.data;
  },

  getById: async (id: string): Promise<Movie> => {
    const response = await apiClient.get<Movie>(`/movies/${id}`);
    return response.data;
  },

  create: async (movie: CreateMovieRequest): Promise<Movie> => {
    const response = await apiClient.post<Movie>('/movies', movie);
    return response.data;
  },

  update: async (id: string, movie: UpdateMovieRequest): Promise<Movie> => {
    const response = await apiClient.put<Movie>(`/movies/${id}`, movie);
    return response.data;
  },

  delete: async (id: string): Promise<void> => {
    await apiClient.delete(`/movies/${id}`);
  },

  getGenres: async (): Promise<string[]> => {
    const response = await apiClient.get<string[]>('/movies/genres');
    return response.data;
  },

  getArtists: async (): Promise<string[]> => {
    const response = await apiClient.get<string[]>('/movies/artists');
    return response.data;
  },
};

export default movieApi;
