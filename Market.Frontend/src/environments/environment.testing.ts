// TESTING – a local environment that behaves like production (optimized build, without development
// helpers, e.g. without prefilled sign-in data), and runs on your computer:
//   npm run start:testing      (= ng serve --configuration testing)
// The backend is then started with the "https-testing" profile (Testing environment, database Market2026_Testing).
// Angular replaces environment.ts with this file (see "fileReplacements" in angular.json).
export const environment = {
  production: true,
  apiUrl: 'https://localhost:7100'
};
