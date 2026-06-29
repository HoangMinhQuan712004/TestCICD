import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'
import path from 'path'

// https://vitejs.dev/config/
export default defineConfig({
  plugins: [vue()],
  resolve: {
    alias: {
      '@': path.resolve(__dirname, './src'),
    },
  },
  server: {
    proxy: {
      // Giúp frontend gọi backend mà không vướng CORS:
      // fetch('/api/...') -> http://localhost:5016/api/...
      '/api': {
        target: 'http://localhost:5016',
        changeOrigin: true,
        secure: false,
      },
    },
  },
})
