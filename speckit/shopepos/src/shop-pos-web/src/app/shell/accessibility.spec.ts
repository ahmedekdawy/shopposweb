import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { provideTranslateService } from '@ngx-translate/core';
import { App } from '../app';
import { routes } from '../app.routes';
import { Router } from '@angular/router';

it('retains typed text and translates the password error when switching direction', async () => {
  TestBed.configureTestingModule({
    providers: [provideRouter(routes), provideHttpClient(), provideTranslateService()],
  });
  const fixture = TestBed.createComponent(App);
  await TestBed.inject(Router).navigateByUrl('/login');
  await fixture.whenStable();
  const root: HTMLElement = fixture.nativeElement;
  const password = root.querySelector<HTMLInputElement>('input[type=password]')!;
  password.focus();
  password.value = 'short';
  password.dispatchEvent(new Event('input'));
  password.blur();
  await fixture.whenStable();
  expect(root.querySelector('small')?.textContent).toContain('ثمانية');
  for (const input of root.querySelectorAll('input,select'))
    expect(input.closest('label')).toBeTruthy();
  const language = root.querySelector('select')!;
  language.value = 'en';
  language.dispatchEvent(new Event('change'));
  await fixture.whenStable();
  expect(document.documentElement.dir).toBe('ltr');
  expect(password.value).toBe('short');
  expect(root.querySelector('small')?.textContent).toContain('eight');
});
