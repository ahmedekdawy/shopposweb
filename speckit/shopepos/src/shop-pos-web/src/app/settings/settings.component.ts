import { UploadsComponent } from '../files/uploads.component';
import { Component, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { Screen, Named, text } from '../shared/screen';
import { ActivatedRoute } from '@angular/router';
@Component({
  imports: [ReactiveFormsModule, UploadsComponent],
  template: ` <section class="card">
    @if (shop) {
      <h2>{{ t('إعدادات المحل', 'Shop settings') }}</h2>
      <form [formGroup]="settings" (ngSubmit)="save('settings', settings.getRawValue())">
        <label
          >{{ t('اللغة الافتراضية', 'Default language')
          }}<select formControlName="language">
            <option value="ar">العربية</option>
            <option value="en">English</option>
          </select></label
        >
        <label
          >{{ t('نسبة الضريبة', 'Tax %')
          }}<input formControlName="tax" type="number" min="0" max="100"
        /></label>
        <label
          >{{ t('حد الرفع بالبايت', 'Upload bytes')
          }}<input formControlName="uploadBytes" type="number"
        /></label>
        <label
          >{{ t('حد الشعار بالبايت', 'Logo bytes')
          }}<input formControlName="logoBytes" type="number"
        /></label>
        <button [disabled]="settings.invalid || busy()">{{ t('حفظ', 'Save') }}</button>
      </form>
    } @else {
      <h2>{{ t('ملف المحل', 'Shop profile') }}</h2>
      @if (session.allows('tenant_profile.manage')) {
        <shop-uploads purpose="logo" />
        <form [formGroup]="profile" (ngSubmit)="save('tenant/profile', profile.getRawValue())">
          <label
            >{{ t('اسم المحل بالعربية', 'Arabic name') }}<input formControlName="nameAr"
          /></label>
          <label
            >{{ t('الاسم بالإنجليزية', 'English name') }}<input formControlName="nameEn"
          /></label>
          <label
            >{{ t('الوصف بالعربية', 'Arabic description')
            }}<textarea formControlName="descriptionAr"></textarea>
          </label>
          <label
            >{{ t('الوصف بالإنجليزية', 'English description')
            }}<textarea formControlName="descriptionEn"></textarea>
          </label>
          <label>{{ t('العنوان', 'Address') }}<input formControlName="address" /></label>
          <label>{{ t('المحمول', 'Mobile') }}<input formControlName="mobile" required /></label>
          <label>WhatsApp<input formControlName="whatsappNumber" /></label>
          <label
            >{{ t('خط العرض', 'Latitude')
            }}<input type="number" min="-90" max="90" formControlName="latitude"
          /></label>
          <label
            >{{ t('خط الطول', 'Longitude')
            }}<input type="number" min="-180" max="180" formControlName="longitude"
          /></label>
          @if (profile.hasError('shopName')) {
            <small role="alert">{{
              t('أدخل اسم المحل بإحدى اللغتين', 'Enter at least one shop name')
            }}</small>
          }
          <button [disabled]="busy() || profile.invalid">
            {{ t('حفظ الملف', 'Save profile') }}
          </button>
        </form>
      }
      @if (session.allows('sharing.manage')) {
        <form [formGroup]="sharing" (ngSubmit)="save('tenant/sharing', sharing.getRawValue())">
          <label class="inline"
            ><input type="checkbox" formControlName="publishProfile" />{{
              t('نشر الملف', 'Publish profile')
            }}</label
          >
          <label class="inline"
            ><input type="checkbox" formControlName="shareItemsToLanding" />{{
              t('مشاركة الأصناف', 'Share items')
            }}</label
          >
          <label
            >{{ t('الحقول المسموح بنشرها', 'Publishable fields')
            }}<select multiple formControlName="publishedFields">
              <option value="name">{{ t('الاسم', 'Name') }}</option>
              <option value="description">{{ t('الوصف', 'Description') }}</option>
              <option value="mobile">{{ t('المحمول', 'Mobile') }}</option>
              <option value="address">{{ t('العنوان', 'Address') }}</option>
              <option value="whatsappNumber">WhatsApp</option>
              <option value="coordinates">{{ t('الموقع', 'Location') }}</option>
            </select></label
          >
          <button [disabled]="busy()">
            {{ t('حفظ خيارات المشاركة', 'Save sharing preferences') }}
          </button>
        </form>
      }
    }
    <div role="status">{{ notice() }}</div>
  </section>`,
})
export class SettingsComponent extends Screen {
  shop = inject(ActivatedRoute).snapshot.routeConfig?.path === 'settings';
  settings = new FormGroup({
    language: text('ar'),
    tax: new FormControl(0),
    uploadBytes: new FormControl(20971520),
    logoBytes: new FormControl(2097152),
  });
  profile = new FormGroup(
    {
      nameAr: text(),
      nameEn: text(),
      descriptionAr: text(),
      descriptionEn: text(),
      mobile: text(),
      address: text(),
      whatsappNumber: text(),
      latitude: new FormControl<number | null>(null),
      longitude: new FormControl<number | null>(null),
    },
    {
      validators: (group) =>
        group.value.nameAr?.trim() || group.value.nameEn?.trim() ? null : { shopName: true },
    },
  );
  sharing = new FormGroup({
    publishProfile: new FormControl(false),
    shareItemsToLanding: new FormControl(false),
    publishedFields: new FormControl<string[]>([]),
  });
  constructor() {
    super();
    void this.run(async () => {
      if (this.shop) this.settings.patchValue(await this.send('GET', 'settings'));
      else if (this.session.allows('tenant_profile.manage')) {
        const data = await this.send<typeof this.profile.value & typeof this.sharing.value>(
          'GET',
          'tenant/profile',
        );
        this.profile.patchValue(data);
        this.sharing.patchValue(data);
      }
    });
  }
  save(path: string, body: unknown) {
    return this.run(async () => {
      await this.send('PUT', path, body);
      this.notice.set(this.t('تم الحفظ', 'Saved'));
    });
  }
}
