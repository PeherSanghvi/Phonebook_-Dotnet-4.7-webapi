/** @type {import('tailwindcss').Config} */
export default {
  content: [
    './index.html',
    './src/**/*.{vue,js,ts,jsx,tsx}',
  ],
  theme: {
    extend: {
      colors: {
        primary: {
          DEFAULT: '#0F6E56', // Deep teal
        },
        secondary: {
          DEFAULT: '#D85A30', // Warm coral
        },
        background: '#FAF9F6', // Warm off-white
      }
    },
  },
  plugins: [],
}
