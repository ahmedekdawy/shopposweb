import { inject, signal } from '@angular/core';
import { FormControl } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { firstValueFrom } from 'rxjs';
import { Session } from '../auth/session.service';
import { Api } from './api';

export interface Named {
  id: string;
  nameAr: string | null;
  nameEn: string | null;
}
export function text(value = '') {
  return new FormControl(value, { nonNullable: true });
}
export abstract class Screen {
  readonly session = inject(Session);
  private readonly lang = inject(TranslateService);
  private readonly api = inject(Api);
  readonly notice = signal('');
  readonly busy = signal(false);
  t(ar: string, en: string) {
    return this.lang.currentLang() === 'ar' ? ar : en;
  }
  label(row: Named) {
    return this.t(row.nameAr || row.nameEn || '', row.nameEn || row.nameAr || '');
  }
  send<T = void>(method: string, path: string, body?: unknown) {
    return firstValueFrom(this.api.request<T>(method, path, body));
  }
  async list<T>(path: string) {
    const all: T[] = [];
    for (let page = 1; ; page++) {
      const data = await this.send<{ items: T[]; total: number }>(
        'GET',
        path + (path.includes('?') ? '&' : '?') + 'page=' + page + '&pageSize=100',
      );
      all.push(...data.items);
      if (!data.items.length || all.length >= data.total) return all;
    }
  }
  async run(action: () => Promise<void>) {
    if (this.busy()) return;
    this.busy.set(true);
    this.notice.set('');
    try {
      await action();
    } catch (e: any) {
      this.notice.set(
        e.error?.code === 'last_admin'
          ? this.t('عيّن مدير نظام آخر أولاً', 'Assign another active Admin first')
          : e.error?.title || this.t('تعذر إتمام الطلب', 'Request failed'),
      );
    } finally {
      this.busy.set(false);
    }
  }
}
