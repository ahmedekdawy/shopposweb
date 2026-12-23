import { Component, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { Screen, Named, text } from '../shared/screen';
import { RouterLink } from '@angular/router';
@Component({
  imports: [ReactiveFormsModule, RouterLink],
  template: ` <form class="card" [formGroup]="form" (ngSubmit)="register()">
    <h2>{{ t('تسجيل محل', 'Register a shop') }}</h2>
    <label>{{ t('اسم المحل بالعربية', 'Arabic name') }}<input formControlName="nameAr" /></label>
    <label>{{ t('الاسم بالإنجليزية', 'English name') }}<input formControlName="nameEn" /></label>
    <label>{{ t('معرف المحل', 'Shop slug') }}<input formControlName="slug" dir="ltr" /></label>
    <label>{{ t('المحمول', 'Mobile') }}<input formControlName="mobile" type="tel" /></label>
    <label
      >{{ t('نوع المحل', 'Store type')
      }}<select formControlName="storeTypeId">
        <option value="">{{ t('اقتراح نوع جديد', 'Propose new type') }}</option>
        @for (type of types(); track type.id) {
          <option [value]="type.id">{{ label(type) }}</option>
        }
      </select></label
    >
    @if (!form.controls.storeTypeId.value) {
      <label>{{ t('النوع بالعربية', 'Arabic type') }}<input formControlName="typeAr" /></label>
      <label>{{ t('النوع بالإنجليزية', 'English type') }}<input formControlName="typeEn" /></label>
    }
    <label>{{ t('الاسم الكامل', 'Full name') }}<input formControlName="fullName" /></label>
    <label
      >{{ t('اسم المستخدم', 'Username')
      }}<input formControlName="userName" autocomplete="username" required
    /></label>
    <label
      >{{ t('كلمة المرور', 'Password')
      }}<input
        formControlName="password"
        type="password"
        autocomplete="new-password"
        required
        minlength="8"
    /></label>
    <button [disabled]="busy() || form.invalid">{{ t('إرسال الطلب', 'Apply') }}</button>
    <button type="button" (click)="status()" [disabled]="busy() || form.invalid">
      {{ t('تحقق بالاسم وكلمة المرور', 'Check status with username and password') }}
    </button>
    <div role="status">{{ notice() }}</div>
    <a routerLink="/login">{{ t('تسجيل الدخول', 'Sign in') }}</a>
  </form>`,
})
export class RegistrationComponent extends Screen {
  types = signal<Named[]>([]);
  form = new FormGroup({
    nameAr: text(),
    nameEn: text(),
    slug: text(),
    mobile: text(),
    storeTypeId: text(),
    typeAr: text(),
    typeEn: text(),
    fullName: text(),
    userName: text(),
    password: text(),
  });
  constructor() {
    super();
    void this.run(async () => this.types.set(await this.list('store-types')));
  }
  register() {
    return this.run(async () => {
      const { userName, fullName, password, typeAr, typeEn, storeTypeId, ...shop } =
        this.form.getRawValue();
      await this.send('POST', 'registrations', {
        ...shop,
        applicant: { userName, fullName, password },
        ...(storeTypeId ? { storeTypeId } : { proposedType: { nameAr: typeAr, nameEn: typeEn } }),
      });
      this.form.controls.password.reset();
      this.notice.set(this.t('طلبك قيد المراجعة', 'Application pending'));
    });
  }
  status() {
    return this.run(async () => {
      const { userName, password } = this.form.getRawValue();
      const r = await this.send<{ status: string; rejectionReason: string }>(
        'POST',
        'registrations/status',
        { userName, password },
      );
      this.notice.set(
        r.status === 'active'
          ? this.t('تمت الموافقة', 'Approved')
          : r.status === 'pending'
            ? this.t('قيد المراجعة', 'Pending')
            : this.t('مرفوض', 'Rejected') + ' ' + r.rejectionReason,
      );
    });
  }
}
