import { routes } from '../app.routes';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { provideTranslateService } from '@ngx-translate/core';
import { LanguageService } from '../i18n/language.service';
import { App } from '../app';
import { Session } from '../auth/session.service';

it('uses saved locale, clears private state offline and supports keyboard focus', async () => {
  TestBed.configureTestingModule({
    providers: [provideRouter(routes), provideHttpClient(), provideTranslateService()],
  });
  const fixture = TestBed.createComponent(App);
  const lang = TestBed.inject(LanguageService);
  const session = TestBed.inject(Session);
  session.profile.set({
    id: 'a',
    userName: 'test',
    fullName: 'Private',
    tenantId: 'a',
    language: 'en',
    grants: [],
  });
  await fixture.whenStable();
  expect(document.documentElement.dir).toBe('ltr');
  expect(lang.currency(10)).toContain('EGP');
  window.dispatchEvent(new KeyboardEvent('keydown', { key: 'l', altKey: true }));
  expect(document.activeElement?.tagName).toBe('SELECT');
  window.dispatchEvent(new Event('offline'));
  await fixture.whenStable();
  expect(session.profile()).toBeNull();
  expect(document.documentElement.dir).toBe('rtl');
});
