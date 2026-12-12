import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { environment } from '../../../environments/environment';
import { AccountService } from '../services/account-service';

// Runs for EVERY request made with HttpClient, before it leaves the browser.
// If we have a token and the request goes to our API, add "Authorization: Bearer <token>".
// This is what makes [Authorize] endpoints (like GET api/account) work.
export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const token = inject(AccountService).getToken();

  if (token && req.url.startsWith(environment.apiUrl)) {
    // Requests are immutable, so we clone it with the extra header.
    req = req.clone({ setHeaders: { Authorization: `Bearer ${token}` } });
  }

  return next(req);   // hand the (possibly changed) request to the next step → the network
};
