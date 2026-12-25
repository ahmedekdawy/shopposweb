import { HttpInterceptorFn } from '@angular/common/http';
import { Injectable, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, firstValueFrom, from, switchMap, throwError } from 'rxjs';
import { Api } from '../shared/api';

export interface Profile {
  shop?: { nameAr: string | null; nameEn: string | null; logoFileId?: string };
  vapidPublicKey?: string;
  id: string;
  tenantId: string | null;
  fullName: string | null;
  userName: string;
  language: 'ar' | 'en';
  grants: { code: string }[];
}
export interface MenuItem {
  route: string;
  titleAr: string;
  titleEn: string;
  children: MenuItem[];
}
interface Token {
  accessToken: string;
}
interface Challenge {
  challenge: string;
}

@Injectable({ providedIn: 'root' })
export class Session {
  private readonly api = inject(Api);
  private readonly router = inject(Router);
  private token = '';
  private rotation?: Promise<void>;
  readonly profile = signal<Profile | null>(null);
  readonly menu = signal<MenuItem[]>([]);
  readonly denied = signal(false);

  allows(code: string) {
    return this.profile()?.grants.some((g) => g.code === code) ?? false;
  }
  get bearer() {
    return this.token;
  }
  async login(userName: string, password: string, platform: boolean) {
    const result = await firstValueFrom(
      this.api.request<Token | Challenge>('POST', platform ? 'platform/auth/login' : 'auth/login', {
        userName,
        password,
      }),
    );
    if ('challenge' in result) return result.challenge;
    this.token = result.accessToken;
    await this.load();
    await this.router.navigateByUrl('/');
    return '';
  }
  async load() {
    const token = this.token;
    const profile = await firstValueFrom(this.api.request<Profile>('GET', 'me'));
    const menu = await firstValueFrom(this.api.request<MenuItem[]>('GET', 'me/menu'));
    if (token === this.token) {
      this.profile.set(profile);
      this.menu.set(menu);
    }
  }
  private proof() {
    return (
      document.cookie
        .split('; ')
        .find((c) => c.startsWith('csrf='))
        ?.slice(5) ?? ''
    );
  }
  private async exchange(action: string) {
    const response = await fetch('/api/v1/auth/' + action, {
      method: 'POST',
      cache: 'no-store',
      headers: { 'X-CSRF': this.proof(), 'ngsw-bypass': '1' },
    });
    if (!response.ok) throw new Error('Session ended');
    if (action === 'refresh') this.token = ((await response.json()) as Token).accessToken;
  }
  refresh() {
    return (this.rotation ??= this.exchange('refresh')
      .catch((e) => {
        this.clear();
        throw e;
      })
      .finally(() => (this.rotation = undefined)));
  }
  async restore() {
    if (this.profile()) return true;
    if (!navigator.onLine || !this.proof()) return false;
    try {
      await this.refresh();
      await this.load();
      return true;
    } catch {
      this.clear();
      return false;
    }
  }
  async logout() {
    try {
      await this.rotation;
      await this.exchange('logout');
      localStorage.removeItem('deviceId');
      const sw = await navigator.serviceWorker?.getRegistration();
      await (await sw?.pushManager?.getSubscription())?.unsubscribe();
    } finally {
      document.cookie = 'csrf=; Max-Age=0; Path=/; Secure; SameSite=Lax';
      this.clear();
    }
  }
  clear() {
    this.token = '';
    this.profile.set(null);
    this.menu.set([]);
    this.denied.set(false);
    void this.router.navigateByUrl('/login');
  }
}

export const sessionInterceptor: HttpInterceptorFn = (r, next) => {
  if (!r.url.startsWith('/api/v1/') || r.url.includes('/auth/') || r.url.includes('/registrations'))
    return next(r);
  const session = inject(Session);
  if (!session.bearer) return next(r);
  const send = () => next(r.clone({ setHeaders: { Authorization: 'Bearer ' + session.bearer } }));
  return send().pipe(
    catchError((e) => {
      if (e.status === 401)
        return from(session.refresh()).pipe(
          switchMap(send),
          catchError((error) => {
            if (error.status === 401) session.clear();
            return throwError(() => error);
          }),
        );
      if (e.status === 403) {
        session.denied.set(true);
        if (!r.url.includes('/me')) void session.load().catch(() => session.clear());
      }
      return throwError(() => e);
    }),
  );
};
