import { provideHttpClient } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideTranslateService } from '@ngx-translate/core';
import { App } from './app';

it('renders Arabic first and switches direction with the language selector', async () => {
  TestBed.configureTestingModule({
    providers: [provideHttpClient(), provideRouter([]), provideTranslateService()],
  });
  const fixture = TestBed.createComponent(App);
  await fixture.whenStable();
  const root: HTMLElement = fixture.nativeElement;
  expect(root.querySelector('h1')?.textContent).toBe('نقاط البيع');
  expect(document.documentElement.dir).toBe('rtl');
  const select = root.querySelector('select')!;
  select.value = 'en';
  select.dispatchEvent(new Event('change'));
  await fixture.whenStable();
  expect(document.documentElement.lang).toBe('en');
  expect(document.documentElement.dir).toBe('ltr');
  expect(root.querySelector('h1')?.textContent).toBe('Shop POS');
});
