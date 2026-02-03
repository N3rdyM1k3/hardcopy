import { http, HttpResponse } from 'msw';
import { Movie, MovieListItem, PagedResult } from '../types/movie';

const API_BASE_URL = process.env.REACT_APP_API_URL || 'https://localhost:7001';

// Mock data
const mockMovies: Movie[] = [
  {
    id: '550e8400-e29b-41d4-a716-446655440001',
    title: 'The Matrix',
    releaseYear: 1999,
    runtime: 136,
    imageUrl: 'https://example.com/matrix.jpg',
    description: 'A computer hacker learns about the true nature of reality.',
    artists: {
      actors: ['Keanu Reeves', 'Laurence Fishburne', 'Carrie-Anne Moss'],
      directors: ['Lana Wachowski', 'Lilly Wachowski'],
      writers: ['Lana Wachowski', 'Lilly Wachowski'],
    },
    genre: ['Action', 'Sci-Fi'],
    additionalDetails: { imdbID: 'tt0133093' },
    dateAdded: '2024-01-15T10:30:00Z',
  },
  {
    id: '550e8400-e29b-41d4-a716-446655440002',
    title: 'Inception',
    releaseYear: 2010,
    runtime: 148,
    imageUrl: 'https://example.com/inception.jpg',
    description: 'A thief who steals corporate secrets through dream-sharing technology.',
    artists: {
      actors: ['Leonardo DiCaprio', 'Joseph Gordon-Levitt', 'Ellen Page'],
      directors: ['Christopher Nolan'],
      writers: ['Christopher Nolan'],
    },
    genre: ['Action', 'Sci-Fi', 'Thriller'],
    additionalDetails: { imdbID: 'tt1375666' },
    dateAdded: '2024-01-16T14:20:00Z',
  },
];

export const handlers = [
  // GET /api/v1/movies - List movies
  http.get(`${API_BASE_URL}/api/v1/movies`, ({ request }) => {
    const url = new URL(request.url);
    const page = parseInt(url.searchParams.get('page') || '1');
    const pageSize = parseInt(url.searchParams.get('pageSize') || '20');
    const titleSearch = url.searchParams.get('titleSearch');

    let filteredMovies = [...mockMovies];

    if (titleSearch) {
      filteredMovies = filteredMovies.filter(m =>
        m.title.toLowerCase().includes(titleSearch.toLowerCase())
      );
    }

    const totalCount = filteredMovies.length;
    const startIndex = (page - 1) * pageSize;
    const items: MovieListItem[] = filteredMovies
      .slice(startIndex, startIndex + pageSize)
      .map(m => ({
        id: m.id,
        title: m.title,
        releaseYear: m.releaseYear,
        runtime: m.runtime,
        imageUrl: m.imageUrl,
        genre: m.genre,
        dateAdded: m.dateAdded,
      }));

    const result: PagedResult<MovieListItem> = {
      items,
      totalCount,
      page,
      pageSize,
      totalPages: Math.ceil(totalCount / pageSize),
      hasNextPage: page < Math.ceil(totalCount / pageSize),
      hasPreviousPage: page > 1,
    };

    return HttpResponse.json(result);
  }),

  // GET /api/v1/movies/:id - Get movie by ID
  http.get(`${API_BASE_URL}/api/v1/movies/:id`, ({ params }) => {
    const { id } = params;
    const movie = mockMovies.find(m => m.id === id);

    if (!movie) {
      return new HttpResponse(null, { status: 404 });
    }

    return HttpResponse.json(movie);
  }),

  // POST /api/v1/movies - Create movie
  http.post(`${API_BASE_URL}/api/v1/movies`, async ({ request }) => {
    const body = await request.json() as Partial<Movie>;
    const newMovie: Movie = {
      id: crypto.randomUUID(),
      title: body.title || '',
      releaseYear: body.releaseYear,
      runtime: body.runtime,
      imageUrl: body.imageUrl,
      description: body.description,
      artists: body.artists,
      genre: body.genre || [],
      additionalDetails: body.additionalDetails,
      dateAdded: new Date().toISOString(),
    };

    mockMovies.push(newMovie);
    return HttpResponse.json(newMovie, { status: 201 });
  }),

  // PUT /api/v1/movies/:id - Update movie
  http.put(`${API_BASE_URL}/api/v1/movies/:id`, async ({ params, request }) => {
    const { id } = params;
    const movieIndex = mockMovies.findIndex(m => m.id === id);

    if (movieIndex === -1) {
      return new HttpResponse(null, { status: 404 });
    }

    const body = await request.json() as Partial<Movie>;
    mockMovies[movieIndex] = {
      ...mockMovies[movieIndex],
      ...body,
      dateModified: new Date().toISOString(),
    };

    return HttpResponse.json(mockMovies[movieIndex]);
  }),

  // DELETE /api/v1/movies/:id - Delete movie
  http.delete(`${API_BASE_URL}/api/v1/movies/:id`, ({ params }) => {
    const { id } = params;
    const movieIndex = mockMovies.findIndex(m => m.id === id);

    if (movieIndex === -1) {
      return new HttpResponse(null, { status: 404 });
    }

    mockMovies.splice(movieIndex, 1);
    return new HttpResponse(null, { status: 204 });
  }),

  // GET /api/v1/movies/genres - Get distinct genres
  http.get(`${API_BASE_URL}/api/v1/movies/genres`, () => {
    const genres = [...new Set(mockMovies.flatMap(m => m.genre))].sort();
    return HttpResponse.json(genres);
  }),

  // GET /api/v1/movies/artists - Get distinct artists
  http.get(`${API_BASE_URL}/api/v1/movies/artists`, () => {
    const artists = [...new Set(
      mockMovies.flatMap(m => [
        ...(m.artists?.actors || []),
        ...(m.artists?.directors || []),
        ...(m.artists?.writers || []),
      ])
    )].sort();
    return HttpResponse.json(artists);
  }),
];
