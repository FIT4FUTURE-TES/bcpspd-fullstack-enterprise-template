/** @type {import('tailwindcss').Config} */
module.exports = {
  // CRITICAL: The content array tells Tailwind where your HTML/TS files are located.
  // Tailwind scans these files to find utility classes and only generates the CSS
  // for the classes you actually use (tree-shaking for CSS).
  content: [
    './src/**/*.{html,ts}',
  ],
  theme: {
    extend: {
      // Define your primary brand colors for consistent, enterprise styling
      colors: {
        // Primary brand colors (e.g., used for buttons, backgrounds, logos)
        'primary-brand': '#4338CA', // A strong indigo color
        'primary-dark': '#3730A3',  // A darker variant for hover/active states
        'primary-light': '#6366F1', // A lighter variant for accents

        // Accent colors for status/feedback
        'accent-success': '#10B981', // Emerald green for success messages
        'accent-warning': '#F59E0B', // Amber for warnings
        'accent-danger': '#EF4444',  // Red for errors/danger
      },
      // You can add custom typography or spacing here if needed
    },
  },
  plugins: [],
}
