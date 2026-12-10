
import { HttpInterceptorFn } from '@angular/common/http';
import { inject, PLATFORM_ID } from '@angular/core';
import { isPlatformBrowser } from '@angular/common';

export const authInterceptor: HttpInterceptorFn = (req, next) => {

  const platformId = inject(PLATFORM_ID);

  console.log('AUTH INTERCEPTOR RUNNING:', req.url);

  // Do not access localStorage during server-side rendering.
  if (!isPlatformBrowser(platformId)) {
    console.log('Server-side request: localStorage unavailable.');
    return next(req);
  }

  const token = localStorage.getItem('kemis_token');

  console.log('TOKEN FOUND:', !!token);

  if (!token) {
    console.warn('No authentication token found.');
    return next(req);
  }

  const authRequest = req.clone({
    setHeaders: {
      Authorization: `Bearer ${token}`
    }
  });

  console.log('AUTHORIZATION HEADER ATTACHED');

  return next(authRequest);
};
