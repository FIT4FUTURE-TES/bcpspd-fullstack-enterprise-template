import { defineConfig } from 'cypress';

export default defineConfig({
  e2e: {
    // Base URL of the running Angular dev server or Docker stack
    baseUrl: 'http://localhost:4200',

    specPattern: 'cypress/e2e/**/*.cy.ts',
    supportFile: 'cypress/support/e2e.ts',

    // Viewport matching a typical desktop
    viewportWidth: 1280,
    viewportHeight: 800,

    // How long to wait for commands/assertions before failing
    defaultCommandTimeout: 8000,

    // Video recording is useful in CI; disable locally for speed
    video: false,
    screenshotOnRunFailure: true,
  },
});
