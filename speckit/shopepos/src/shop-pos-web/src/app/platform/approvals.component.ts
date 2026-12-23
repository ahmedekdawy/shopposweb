import { Component, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { Screen, Named, text } from '../shared/screen';
import { ActivatedRoute } from '@angular/router';
@Component({
  imports: [ReactiveFormsModule],
  template: ` <section class="card">
    <h2>{{ types ? t('أنواع المحلات', 'Store types') : t('طلبات المحلات', 'Applications') }}</h2>
    @if (types) {
      <label>{{ t('الاسم بالعربية', 'Arabic name') }}<input [formControl]="ar" /></label
      ><label>{{ t('الاسم بالإنجليزية', 'English name') }}<input [formControl]="en" /></label>
      <button (click)="create()">{{ t('إضافة', 'Add') }}</button>
    } @else {
      <label>{{ t('سبب الرفض', 'Rejection reason') }}<input [formControl]="reason" /></label>
    }
    @for (row of rows(); track row.id) {
      <article>
        <h3>{{ label(row) }}</h3>
        @if (row.status === 'pending') {
          <button (click)="decide(row.id, true)">{{ t('قبول', 'Approve') }}</button>
          <button [disabled]="!types && !reason.value.trim()" (click)="decide(row.id, false)">
            {{ t('رفض', 'Reject') }}
          </button>
        } @else {
          {{ row.status === 'rejected' ? t('مرفوض', 'Rejected') : t('مقبول', 'Approved') }}
        }
      </article>
    }
    <div role="alert">{{ notice() }}</div>
  </section>`,
})
export class ApprovalsComponent extends Screen {
  types = inject(ActivatedRoute).snapshot.data['types'] === true;
  path = this.types ? 'platform/store-types' : 'platform/tenants';
  rows = signal<(Named & { status: string })[]>([]);
  reason = text();
  ar = text();
  en = text();
  constructor() {
    super();
    void this.run(() => this.load());
  }
  async load() {
    this.rows.set(await this.list(this.path));
  }
  create() {
    return this.run(async () => {
      await this.send('POST', this.path, { nameAr: this.ar.value, nameEn: this.en.value });
      await this.load();
    });
  }
  decide(id: string, approve: boolean) {
    return this.run(async () => {
      const path = this.path + '/' + id;
      if (this.types) await this.send('PATCH', path, { status: approve ? 'approved' : 'rejected' });
      else await this.send('POST', path + '/decision', { approve, reason: this.reason.value });
      this.reason.reset();
      await this.load();
    });
  }
}
