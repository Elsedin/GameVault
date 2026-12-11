// DEVELOPMENT – used for `ng serve` and `ng build --configuration development`.
// Angular replaces environment.ts with this file (see "fileReplacements" in angular.json).
// Do not import it directly – in code always import 'environments/environment'.
export const environment = {
  production: false,
  // Market.API locally; if you run the backend on HTTP only: http://localhost:5100
  apiUrl: 'https://localhost:7100'
};
