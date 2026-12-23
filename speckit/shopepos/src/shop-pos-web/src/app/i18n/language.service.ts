import { Injectable, inject, DOCUMENT, effect } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { Session } from '../auth/session.service';
import { Api } from '../shared/api';
@Injectable({ providedIn: 'root' })
export class LanguageService {
  private readonly doc = inject(DOCUMENT);
  private readonly i18n = inject(TranslateService);
  private readonly session = inject(Session);
  private readonly api = inject(Api);
  constructor() {
    effect(() => this.select(this.session.profile()?.language ?? 'ar'));
  }
  select(language: 'ar' | 'en', save = false) {
    const html = this.doc.documentElement;
    html.lang = language;
    html.dir = language === 'ar' ? 'rtl' : 'ltr';
    this.i18n.use(language);
    if (save && this.session.profile()) {
      this.api.request('PUT', 'me/language', { language }).subscribe({
        next: () => this.session.profile.update((p) => (p ? { ...p, language } : null)),
        error: () => this.select(this.session.profile()?.language ?? 'ar'),
      });
    }
  }
  get locale() {
    return this.i18n.currentLang() === 'ar' ? 'ar-EG' : 'en-GB';
  }
  currency(value: number) {
    return new Intl.NumberFormat(this.locale, { style: 'currency', currency: 'EGP' }).format(value);
  }
  date(value: string) {
    return new Date(value).toLocaleString(this.locale);
  }
  number(value: number) {
    return new Intl.NumberFormat(this.locale).format(value);
  }
}
