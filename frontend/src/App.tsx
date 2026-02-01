import React, { useState } from 'react';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { ThemeProvider, CssBaseline, Container, AppBar, Toolbar, Typography, IconButton, Box } from '@mui/material';
import ArrowBackIcon from '@mui/icons-material/ArrowBack';
import theme from './theme';
import { MoviesPage } from './pages/MoviesPage';
import { AddMoviePage } from './pages/AddMoviePage';

const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      retry: 1,
      refetchOnWindowFocus: false,
    },
  },
});

type Page = 'movies' | 'add';

function App() {
  const [currentPage, setCurrentPage] = useState<Page>('movies');

  const navigateTo = (page: Page) => {
    setCurrentPage(page);
  };

  return (
    <QueryClientProvider client={queryClient}>
      <ThemeProvider theme={theme}>
        <CssBaseline />
        <Box sx={{ display: 'flex', flexDirection: 'column', minHeight: '100vh' }}>
          <AppBar position="static">
            <Toolbar>
              {currentPage !== 'movies' && (
                <IconButton
                  edge="start"
                  color="inherit"
                  onClick={() => navigateTo('movies')}
                  sx={{ mr: 2 }}
                  aria-label="back to movies"
                >
                  <ArrowBackIcon />
                </IconButton>
              )}
              <Typography variant="h6" component="h1" sx={{ flexGrow: 1 }}>
                Hardcopy
              </Typography>
            </Toolbar>
          </AppBar>

          <Container component="main" sx={{ py: 4, flexGrow: 1 }}>
            {currentPage === 'movies' && (
              <MoviesPage
                onAddMovie={() => navigateTo('add')}
                onMovieClick={(movie) => console.log('Movie clicked:', movie)}
              />
            )}
            {currentPage === 'add' && (
              <AddMoviePage onSuccess={() => navigateTo('movies')} />
            )}
          </Container>

          <Box component="footer" sx={{ py: 2, textAlign: 'center', bgcolor: 'grey.100' }}>
            <Typography variant="body2" color="text.secondary">
              Physical Media Collection Manager
            </Typography>
          </Box>
        </Box>
      </ThemeProvider>
    </QueryClientProvider>
  );
}

export default App;
