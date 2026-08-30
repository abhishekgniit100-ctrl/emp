import { HttpInterceptorFn } from '@angular/common/http';

/** Send session cookies with every API request. */
export const authInterceptor: HttpInterceptorFn = (req, next) =>
  next(req.clone({ withCredentials: true }));
