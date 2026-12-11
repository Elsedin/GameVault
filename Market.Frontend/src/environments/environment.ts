// PRODUCTION – this file is used by `ng build` (the default "production" configuration).
//
// For `ng serve` (the "development" configuration) Angular replaces it at build time with
// environment.development.ts, and for `npm run start:testing` (the "testing" configuration) with
// environment.testing.ts (see "fileReplacements" in angular.json).
//
// Production is not run locally: before release, set apiUrl below.
//
// In code ALWAYS import only this file, never .development/.testing directly:
//   import { environment } from '../../environments/environment';
//
// All three files must have the same fields.
export const environment = {
  production: true,
  // TODO: before deploy, set the real production API address
  apiUrl: 'https://api.example.com'
};
