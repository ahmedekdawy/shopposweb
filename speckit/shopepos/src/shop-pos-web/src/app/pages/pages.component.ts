import { Component, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { Screen, Named, text } from '../shared/screen';
interface Page {
  id: string;
  route: string;
  titleAr: string;
  titleEn: string;
  parentId: string | null;
  requiredPermissionId: string | null;
  sortOrder: number;
  isActive: boolean;
  icon: string | null;
}
@Component({
  imports: [ReactiveFormsModule],
  template: ` <form class="card" (ngSubmit)="save()" [formGroup]="form">
    <h2>{{ t('الصفحات', 'Pages') }}</h2>
    @for (row of rows(); track row.page.id) {
      <details [formGroup]="row.fields">
        <summary>{{ row.page.route }}</summary>
        <label
          >{{ t('العنوان بالعربية', 'Arabic title') }}<input formControlName="titleAr" required
        /></label>
        <label
          >{{ t('العنوان بالإنجليزية', 'English title') }}<input formControlName="titleEn" required
        /></label>
        <label
          >{{ t('الترتيب', 'Order') }}<input formControlName="sortOrder" type="number" required
        /></label>
        <label
          >{{ t('الصفحة الرئيسية', 'Parent')
          }}<select formControlName="parentId">
            <option [ngValue]="null">—</option>
            @for (other of rows(); track other.page.id) {
              @if (other !== row) {
                <option [value]="other.page.id">{{ other.page.route }}</option>
              }
            }
          </select></label
        >
        @if (row.page.requiredPermissionId) {
          <label
            >{{ t('الصلاحية', 'Permission')
            }}<select formControlName="requiredPermissionId">
              @for (p of permissions(); track p.id) {
                <option [value]="p.id">{{ label(p) }}</option>
              }
            </select></label
          >
        }
        <label class="inline"
          ><input type="checkbox" formControlName="isActive" />{{ t('نشطة', 'Active') }}</label
        >
      </details>
    }
    <div role="alert">{{ notice() }}</div>
    <button [disabled]="busy()">{{ t('حفظ', 'Save') }}</button>
  </form>`,
})
export class PagesComponent extends Screen {
  form = new FormGroup({});
  permissions = signal<Named[]>([]);
  rows = signal<ReturnType<PagesComponent['row']>[]>([]);
  row(page: Page) {
    return {
      page,
      fields: new FormGroup({
        titleAr: text(page.titleAr),
        titleEn: text(page.titleEn),
        parentId: new FormControl(page.parentId),
        requiredPermissionId: new FormControl(page.requiredPermissionId),
        sortOrder: new FormControl(page.sortOrder),
        isActive: new FormControl(page.isActive),
      }),
    };
  }
  constructor() {
    super();
    void this.run(async () => {
      this.rows.set((await this.list<Page>('pages')).map((p) => this.row(p)));
      if (this.session.allows('roles.view')) this.permissions.set(await this.list('permissions'));
    });
  }
  save() {
    return this.run(async () => {
      const pages = this.rows().map((x) => ({ ...x.page, ...x.fields.getRawValue() }));
      await this.send('PUT', 'pages', { pages });
      await this.session.load();
      this.notice.set(this.t('تم الحفظ', 'Saved'));
    });
  }
}
