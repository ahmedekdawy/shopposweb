import { HttpClient, HttpInterceptorFn } from '@angular/common/http';
import { DOCUMENT, Injectable, inject } from '@angular/core';
import { FormControl, Validators } from '@angular/forms';
import { throwError } from 'rxjs';

export const requiredText = () =>
  new FormControl('', { nonNullable: true, validators: Validators.required });
export const privateApi: HttpInterceptorFn = (request, next) => {
  if (!request.url.startsWith('/api/v1/')) return next(request);
  const document = inject(DOCUMENT);
  if (!navigator.onLine) return throwError(() => new Error('offline'));
  return next(
    request.clone({
      cache: 'no-store',
      setHeaders: { 'Accept-Language': document.documentElement.lang || 'ar', 'ngsw-bypass': '1' },
    }),
  );
};

@Injectable({ providedIn: 'root' })
export class Api {
  private readonly http = inject(HttpClient);
  request<T>(method: string, path: string, body?: unknown) {
    return this.http.request<T>(method, '/api/v1/' + path, { body });
  }
}
