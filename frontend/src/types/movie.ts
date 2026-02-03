export interface MovieArtists {
  actors: string[];
  directors: string[];
  writers: string[];
}

export interface Movie {
  id: string;
  title: string;
  releaseYear?: number;
  runtime?: number;
  imageUrl?: string;
  description?: string;
  artists?: MovieArtists;
  genre: string[];
  additionalDetails?: Record<string, unknown>;
  dateAdded: string;
  dateModified?: string;
}

export interface MovieListItem {
  id: string;
  title: string;
  releaseYear?: number;
  runtime?: number;
  imageUrl?: string;
  genre: string[];
  dateAdded: string;
}

export interface CreateMovieRequest {
  title: string;
  releaseYear?: number;
  runtime?: number;
  imageUrl?: string;
  description?: string;
  artists?: MovieArtists;
  genre?: string[];
  additionalDetails?: Record<string, unknown>;
}

export interface UpdateMovieRequest {
  title: string;
  releaseYear?: number;
  runtime?: number;
  imageUrl?: string;
  description?: string;
  artists?: MovieArtists;
  genre?: string[];
  additionalDetails?: Record<string, unknown>;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
  hasNextPage: boolean;
  hasPreviousPage: boolean;
}

export interface MovieFilterParams {
  page?: number;
  pageSize?: number;
  titleSearch?: string;
  yearFrom?: number;
  yearTo?: number;
  runtimeMin?: number;
  runtimeMax?: number;
  genres?: string[];
  artists?: string[];
  artistMatchAll?: boolean;
  sortBy?: 'title' | 'year' | 'runtime' | 'dateAdded';
  sortDescending?: boolean;
}
