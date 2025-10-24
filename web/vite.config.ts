import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";

const API = "http://localhost:5249";

export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    strictPort: true,
    proxy: {
      "/health": { target: API, changeOrigin: true },
      "/swagger": { target: API, changeOrigin: true },
      // '/api': { target: API, changeOrigin: true }
    },
  },
});
