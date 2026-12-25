import { RouterLink } from '@angular/router';
import { Session } from './auth/session.service';
import { HttpClient } from '@angular/common/http';
import { LanguageService } from './i18n/language.service';
import { ShellComponent } from './shell/shell.component';
import { Component, effect, inject, computed, signal } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';

import { TranslatePipe, TranslateService } from '@ngx-translate/core';

@Component({
  selector: 'app-root',
  imports: [RouterLink, ShellComponent, ReactiveFormsModule, TranslatePipe],
  templateUrl: './app.html',
  styleUrl: './app.scss',
})
export class App {
  readonly session = inject(Session);
  private readonly http = inject(HttpClient);
  readonly logo = signal('');
  readonly initials = computed(() => {
    const shop = this.session.profile()?.shop;
    return (
      (this.i18n.currentLang() === 'en'
        ? shop?.nameEn || shop?.nameAr
        : shop?.nameAr || shop?.nameEn
      )
        ?.split(/\s+/)
        .map((w) => w[0])
        .slice(0, 2)
        .join('') ?? ''
    );
  });
  private readonly loadLogo = effect((cleanup) => {
    const id = this.session.profile()?.shop?.logoFileId;
    this.logo.set('');
    if (!id || !this.session.allows('tenant_profile.manage')) return;
    const request = this.http
      .get('/api/v1/uploads/' + id + '/content?size=64', { responseType: 'blob' })
      .subscribe({
        next: (blob) => this.logo.set(URL.createObjectURL(blob)),
        error: () => this.logo.set(''),
      });
    cleanup(() => {
      request.unsubscribe();
      if (this.logo()) URL.revokeObjectURL(this.logo());
    });
  });
  private readonly locale = inject(LanguageService);
  private readonly i18n = inject(TranslateService);
  readonly language = new FormControl<'ar' | 'en'>('ar', { nonNullable: true });

  constructor() {
    this.i18n.setTranslation('ar', {
      shops: 'المحلات',
      types: 'أنواع المحلات',
      tickets: 'تذاكر الدعم',
      help: 'المساعدة',
      register: 'تسجيل محل',
      login: 'تسجيل الدخول',
      logout: 'تسجيل الخروج',
      username: 'اسم المستخدم',
      password: 'كلمة المرور',
      platform: 'إدارة المنصة',
      change: 'تغيير كلمة المرور',
      newPassword: 'كلمة مرور جديدة',
      minimum: 'استخدم ثمانية أحرف على الأقل',
      changed: 'تم التغيير. سجل الدخول مجددًا',
      failed: 'تعذر تسجيل الدخول. تحقق من البيانات وحاول مرة أخرى',
      back: 'رجوع',
      denied: 'غير مسموح بالدخول',
      welcome: 'مرحبًا بك',
      title: 'نقاط البيع',
      language: 'اللغة',
    });
    this.i18n.setTranslation('en', {
      shops: 'Shops',
      types: 'Store types',
      tickets: 'Support tickets',
      help: 'Help',
      register: 'Register a shop',
      login: 'Sign in',
      logout: 'Sign out',
      username: 'Username',
      password: 'Password',
      platform: 'Platform staff',
      change: 'Change password',
      newPassword: 'New password',
      minimum: 'Use at least eight characters',
      changed: 'Password changed. Sign in again.',
      failed: 'Sign-in failed. Check your details and try again.',
      back: 'Back',
      denied: 'Access denied',
      welcome: 'Welcome',
      title: 'Shop POS',
      language: 'Language',
    });
    effect(() =>
      this.language.setValue(this.i18n.currentLang() === 'en' ? 'en' : 'ar', { emitEvent: false }),
    );
  }
  switchLanguage() {
    this.locale.select(this.language.value, true);
  }
}
