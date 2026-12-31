import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

// The proxy keeps the API on the same origin, so no CORS setup is needed.
// /api goes to the gateway (docker compose, or the native Gateway on :5000).
export default defineConfig({
  plugins: [react()],
  server: {
    port: 3000,
    strictPort: true,
    proxy: { '/api': 'http://localhost:5000' },
  },
});
