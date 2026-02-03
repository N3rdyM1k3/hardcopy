import React from 'react';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import './App.css';

const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      retry: 1,
      refetchOnWindowFocus: false,
    },
  },
});

function App() {
  return (
    <QueryClientProvider client={queryClient}>
      <div className="App">
        <header className="App-header">
          <h1>Hardcopy</h1>
          <p>Physical Media Collection Manager</p>
        </header>
        <main>
          {/* Movie collection components will be added here */}
        </main>
      </div>
    </QueryClientProvider>
  );
}

export default App;
