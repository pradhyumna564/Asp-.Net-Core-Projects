import { ApplicationConfig, provideBrowserGlobalErrorListeners } from '@angular/core';
import { provideRouter, withComponentInputBinding, withInMemoryScrolling } from '@angular/router';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { routes } from './app.routes';
import { authInterceptor } from './core/interceptors/auth-interceptor';

// App-wide setup, used once by main.ts when the app starts.
export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideHttpClient(withInterceptors([authInterceptor])),       // every HTTP call passes through authInterceptor
    provideRouter(
      routes,
      withComponentInputBinding(),                                   // :id and ?returnUrl → component inputs
      withInMemoryScrolling({ scrollPositionRestoration: 'top' })    // new page opens at the top
    )
  ]
};
