import { Component, HostListener, inject, signal } from '@angular/core';
import { RouterOutlet, Router } from '@angular/router';
import { Screen } from '../shared/screen';
import { InstallService } from './install.service';

@Component({
  selector: 'shop-shell',
  imports: [RouterOutlet],
  template: `
    @if (!online()) {
      <p role="alert">
        {{ t('أنت غير متصل. أعد الاتصال لتسجيل الدخول.', 'Offline. Reconnect to sign in.') }}
      </p>
    } @else {
      @if (install.available()) {
        <button (click)="install.install()">{{ t('تثبيت التطبيق', 'Install app') }}</button>
      }
      @if (install.update()) {
        <button (click)="install.reload()">{{ t('تحديث التطبيق', 'Update app') }}</button>
      }
      @if (session.profile()) {
        <nav>
          <button (click)="tour.set(!tour())">{{ t('جولة سريعة', 'Quick tour') }}</button>
          <button (click)="session.logout()">{{ t('خروج', 'Sign out') }}</button>
        </nav>
        @if (tour()) {
          <aside>
            {{
              t(
                'اختر صفحة من القائمة حسب صلاحياتك. استخدم Alt+L لتغيير اللغة وAlt+H للرئيسية وF1 للمساعدة.',
                'Choose an authorized page. Use Alt+L for language, Alt+H for home and F1 for help.'
              )
            }}
          </aside>
        }
      }
      <router-outlet />
    }
  `,
  styles: 'nav, aside, p { margin: 1rem 5vw;display:flex;gap:.75rem;flex-wrap:wrap }',
})
export class ShellComponent extends Screen {
  readonly install = inject(InstallService);
  private router = inject(Router);
  readonly online = signal(navigator.onLine);
  readonly tour = signal(false);
  @HostListener('window:offline') offline() {
    this.online.set(false);
    this.session.clear();
  }
  @HostListener('window:online') reconnect() {
    this.online.set(true);
  }
  @HostListener('window:keydown', ['$event']) key(e: KeyboardEvent) {
    if (e.altKey && e.key.toLowerCase() === 'l') {
      e.preventDefault();
      document.querySelector<HTMLSelectElement>('header select')?.focus();
    }
    if (e.altKey && e.key.toLowerCase() === 'h') void this.router.navigateByUrl('/');
    if (e.key === 'F1') {
      e.preventDefault();
      void this.router.navigateByUrl('/support');
    }
  }
}
