import { Component, signal } from '@angular/core';
import { FormGroup, ReactiveFormsModule } from '@angular/forms';
import { Screen, Named, text } from '../shared/screen';
import { RouterLink } from '@angular/router';
@Component({
  imports: [ReactiveFormsModule, RouterLink],
  template: ` <form class="card" [formGroup]="form" (ngSubmit)="register()">
    <h2>{{ t('تسجيل محل', 'Register a shop') }}</h2>
    <span>{{
      t(
        'أدخل اسم المحل بالعربية أو الإنجليزية على الأقل',
        'Enter the shop name in Arabic or English, or both'
      )
    }}</span>
    <label>{{ t('اسم المحل بالعربية', 'Arabic name') }}<input formControlName="nameAr" /></label>
    <label>{{ t('الاسم بالإنجليزية', 'English name') }}<input formControlName="nameEn" /></label>
    @if (
      form.hasError('shopName') && form.controls.nameAr.touched && form.controls.nameEn.touched
    ) {
      <small role="alert">{{
        t('أدخل اسم المحل بإحدى اللغتين', 'Enter at least one shop name')
      }}</small>
    }
    <label
      >{{ t('كود المحل', 'Shop code')
      }}<input formControlName="slug" dir="ltr" required pattern="[a-z0-9]+(-[a-z0-9]+)*" />
      @if (showError('slug')) {
        <small role="alert">{{
          t(
            'استخدم حروفاً إنجليزية صغيرة وأرقاماً مع شرطات بينها مثل my-shop',
            'Use lowercase letters or digits, with optional hyphens between groups, e.g. my-shop'
          )
        }}</small>
      }
    </label>
    <label
      >{{ t('المحمول', 'Mobile')
      }}<input formControlName="mobile" required [pattern]="nonBlank" type="tel" />
      @if (showError('mobile')) {
        <small role="alert">{{ t('هذا الحقل مطلوب', 'This field is required') }}</small>
      }
    </label>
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
      @if (
        form.hasError('storeType') &&
        form.controls.storeTypeId.touched &&
        form.controls.typeEn.touched
      ) {
        <small role="alert">{{
          t(
            'اختر نوع المحل أو أدخل نوعاً بالعربية أو الإنجليزية',
            'Select a store type or enter one in Arabic or English'
          )
        }}</small>
      }
    }
    <label
      >{{ t('الاسم الكامل (اختياري)', 'Full name (optional)') }}<input formControlName="fullName"
    /></label>
    <label
      >{{ t('اسم المستخدم', 'Username')
      }}<input formControlName="userName" required [pattern]="nonBlank" autocomplete="username" />
      @if (showError('userName')) {
        <small role="alert">{{ t('هذا الحقل مطلوب', 'This field is required') }}</small>
      }
    </label>
    <label
      >{{ t('كلمة المرور', 'Password')
      }}<input
        formControlName="password"
        type="password"
        autocomplete="new-password"
        required
        minlength="8"
        maxlength="1024"
      />
      @if (showError('password')) {
        <small role="alert">{{
          t('يجب أن تكون كلمة المرور من 8 إلى 1024 حرفاً', 'Password must be 8 to 1024 characters')
        }}</small>
      }
    </label>
    <button [disabled]="busy()">{{ t('إرسال الطلب', 'Apply') }}</button>
    <button type="button" (click)="status()" [disabled]="busy()">
      {{ t('تحقق بالاسم وكلمة المرور', 'Check status with username and password') }}
    </button>
    <div role="status">{{ notice() }}</div>
    <a routerLink="/login">{{ t('تسجيل الدخول', 'Sign in') }}</a>
  </form>`,
})
export class RegistrationComponent extends Screen {
  readonly nonBlank = /\S/;
  types = signal<Named[]>([]);
  form = new FormGroup(
    {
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
    },
    {
      validators: [
        (group) =>
          group.value.nameAr?.trim() || group.value.nameEn?.trim() ? null : { shopName: true },
        (group) =>
          group.value.storeTypeId || group.value.typeAr?.trim() || group.value.typeEn?.trim()
            ? null
            : { storeType: true },
      ],
    },
  );
  constructor() {
    super();
    void this.run(async () => this.types.set(await this.list('store-types')));
  }
  showError(field: keyof typeof this.form.controls) {
    const control = this.form.controls[field];
    return control.invalid && (control.touched || control.dirty);
  }

  private names(ar: string, en: string) {
    return { nameAr: ar.trim() || null, nameEn: en.trim() || null };
  }
  register() {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    return this.run(async () => {
      const { userName, fullName, password, typeAr, typeEn, storeTypeId, nameAr, nameEn, ...shop } =
        this.form.getRawValue();
      await this.send('POST', 'registrations', {
        ...shop,
        ...this.names(nameAr, nameEn),
        applicant: { userName, fullName: fullName.trim() || null, password },
        ...(storeTypeId ? { storeTypeId } : { proposedType: this.names(typeAr, typeEn) }),
      });
      this.form.controls.password.reset();
      this.notice.set(this.t('طلبك قيد المراجعة', 'Application pending'));
    });
  }
  status() {
    const { userName, password } = this.form.controls;
    if (userName.invalid || password.invalid) {
      userName.markAsTouched();
      password.markAsTouched();
      return;
    }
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
