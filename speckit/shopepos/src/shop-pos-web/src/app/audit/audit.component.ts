import { Component, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { Screen, Named, text } from '../shared/screen';
import { JsonPipe } from '@angular/common';
interface Event {
  id: string;
  actorId: string;
  action: string;
  createdAt: string;
  oldValues: unknown;
  newValues: unknown;
}
@Component({
  imports: [ReactiveFormsModule, JsonPipe],
  template: ` <section class="card">
    <h2>{{ t('سجل التدقيق', 'Audit log') }}</h2>
    <form [formGroup]="filters" (ngSubmit)="search()">
      <label>{{ t('معرف المستخدم', 'Actor ID') }}<input formControlName="actor" /></label>
      <label>{{ t('الإجراء', 'Action') }}<input formControlName="action" /></label>
      <label>{{ t('من', 'From') }}<input type="datetime-local" formControlName="from" /></label>
      <label>{{ t('إلى', 'Until') }}<input type="datetime-local" formControlName="to" /></label>
      <button>{{ t('بحث', 'Search') }}</button>
    </form>
    <div role="alert">{{ notice() }}</div>
    @for (item of events(); track item.id) {
      <details>
        <summary>{{ item.action }} · {{ item.createdAt }}</summary>
        {{ item.actorId }}
        <h3>{{ t('قبل', 'Before') }}</h3>
        <pre>{{ item.oldValues | json }}</pre>
        <h3>{{ t('بعد', 'After') }}</h3>
        <pre>{{ item.newValues | json }}</pre>
      </details>
    } @empty {
      @if (!busy() && !notice()) {
        {{ t('لا توجد نتائج', 'No results') }}
      }
    }
    <button [disabled]="page() === 1" (click)="search(page() - 1)">
      {{ t('السابق', 'Previous') }}
    </button>
    <button [disabled]="page() * 20 >= total()" (click)="search(page() + 1)">
      {{ t('التالي', 'Next') }}
    </button>
  </section>`,
  styles:
    'pre{white-space:pre-wrap;overflow-wrap:anywhere}details{min-width:0;overflow-wrap:anywhere}',
})
export class AuditComponent extends Screen {
  filters = new FormGroup({ action: text(), actor: text(), from: text(), to: text() });
  events = signal<Event[]>([]);
  page = signal(1);
  total = signal(0);
  constructor() {
    super();
    void this.search();
  }
  search(page = 1) {
    return this.run(async () => {
      const params = new URLSearchParams({ page: String(page), pageSize: '20' });
      for (const [key, val] of Object.entries(this.filters.getRawValue()))
        if (val) params.set(key, ['from', 'to'].includes(key) ? new Date(val).toISOString() : val);
      this.events.set([]);
      const data = await this.send<{ items: Event[]; total: number }>('GET', 'audit?' + params);
      this.page.set(page);
      this.total.set(data.total);
      this.events.set(data.items);
    });
  }
}
