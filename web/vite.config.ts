import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

const API = 'https://localhost:7043';

export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    strictPort: true,
    proxy: {
      '/health': { target: API, changeOrigin: true, secure: false },
      '/swagger': { target: API, changeOrigin: true, secure: false },
      '/api': { target: API, changeOrigin: true, secure: false },
    },
  },
});
