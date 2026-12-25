import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideTranslateService } from '@ngx-translate/core';
import { of } from 'rxjs';
import { vi } from 'vitest';
import { Session } from '../auth/session.service';
import { Api } from '../shared/api';
import { RegistrationComponent } from './registration.component';

async function setup() {
  const request = vi
    .fn()
    .mockReturnValue(of({ status: 'pending' }))
    .mockReturnValueOnce(of({ items: [{ id: '1', nameEn: 'Shop', nameAr: 'محل' }], total: 1 }));
  TestBed.configureTestingModule({
    providers: [
      provideRouter([]),
      provideTranslateService(),
      { provide: Session, useValue: {} },
      { provide: Api, useValue: { request } },
    ],
  });
  const fixture = TestBed.createComponent(RegistrationComponent);
  await fixture.whenStable();
  request.mockClear();
  const root: HTMLElement = fixture.nativeElement;
  const form = fixture.componentInstance.form;
  const [apply, status] = root.querySelectorAll('button');
  return { fixture, root, form, apply, status, request };
}

it('explains invalid input and submits after correction with an existing store type', async () => {
  const { fixture, root, form, apply, request } = await setup();
  form.patchValue({
    nameAr: 'محل',
    nameEn: 'Shop',
    slug: 'My Shop',
    mobile: '0123',
    fullName: 'Ali',
    userName: 'ali',
    password: 'short',
  });
  apply.click();
  await fixture.whenStable();
  expect(request).not.toHaveBeenCalled();
  expect(root.textContent).toContain('my-shop');
  expect(root.textContent).toContain('8');
  expect(root.querySelectorAll('small')).toHaveLength(3);
  form.patchValue({ slug: 'my-shop', password: '12345678', storeTypeId: '1' });
  fixture.detectChanges();
  apply.click();
  await fixture.whenStable();
  expect(request).toHaveBeenCalledWith(
    'POST',
    'registrations',
    expect.objectContaining({ storeTypeId: '1' }),
  );
  expect(root.querySelector('small')).toBeNull();
});

it('checks status using only credentials', async () => {
  const { fixture, root, form, status, request } = await setup();
  status.click();
  await fixture.whenStable();
  expect(root.querySelectorAll('small')).toHaveLength(2);
  expect(request).not.toHaveBeenCalled();
  const credentials = { userName: 'ali', password: '12345678' };
  form.patchValue(credentials);
  status.click();
  await fixture.whenStable();
  expect(request).toHaveBeenCalledWith('POST', 'registrations/status', credentials);
});

it('shows a short password error while typing and accepts a proposed type after correction', async () => {
  const { fixture, root, form, apply, request } = await setup();
  form.patchValue({
    nameAr: 'محل',
    nameEn: 'Shop',
    slug: 'my-shop',
    mobile: '0123',
    fullName: 'Ali',
    userName: 'ali',

    typeEn: 'Grocery',
  });
  const password = root.querySelector<HTMLInputElement>('input[type=password]')!;
  password.value = 'short';
  password.dispatchEvent(new Event('input'));
  await fixture.whenStable();
  expect(password.closest('label')?.querySelector('small')?.textContent).toContain('8');
  expect(apply.disabled).toBe(false);
  apply.click();
  expect(request).not.toHaveBeenCalled();
  password.value = '12345678';
  password.dispatchEvent(new Event('input'));
  apply.click();
  await fixture.whenStable();
  expect(request).toHaveBeenCalledWith(
    'POST',
    'registrations',
    expect.objectContaining({
      proposedType: { nameAr: null, nameEn: 'Grocery' },
    }),
  );
});

it.each(['محل', 'Shop'])('accepts just one shop name (%s) without a full name', async (name) => {
  const { fixture, form, apply, request } = await setup();
  form.patchValue({
    nameAr: ' ',
    nameEn: ' ',
    slug: 'shop',
    storeTypeId: '1',
    mobile: '0123',
    userName: 'ali',
    password: '12345678',
  });
  apply.click();
  await fixture.whenStable();
  expect(form.hasError('shopName')).toBe(true);
  expect(request).not.toHaveBeenCalled();
  form.patchValue(name === 'Shop' ? { nameEn: name } : { nameAr: name });
  apply.click();
  await fixture.whenStable();
  expect(request).toHaveBeenCalledWith('POST', 'registrations', {
    nameAr: name === 'Shop' ? null : name,
    nameEn: name === 'Shop' ? name : null,
    slug: 'shop',
    storeTypeId: '1',
    mobile: '0123',
    applicant: { userName: 'ali', fullName: null, password: '12345678' },
  });
});
